using System.Net;
using System.Text;
using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Ingestion.Pdf;

using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Tests.Ingestion.Pdf;

public class MinerUPdfConverterTests
{
    /// <summary>
    /// Captures the outgoing request and returns a canned <c>/file_parse</c> response.
    /// </summary>
    private sealed class StubHandler(HttpResponseMessage response) : HttpMessageHandler
    {
        public HttpRequestMessage? Captured { get; private set; }
        public string? CapturedBody { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Captured = request;
            if (request.Content is not null)
                CapturedBody = await request.Content.ReadAsStringAsync(cancellationToken);
            return response;
        }
    }

    /// <summary>
    /// Builds a MinerU <c>/file_parse</c> response whose single result carries
    /// <paramref name="contentListJson"/> as the JSON-encoded <c>content_list</c> string.
    /// </summary>
    private static HttpResponseMessage FileParseResponse(string contentListJson, HttpStatusCode status = HttpStatusCode.OK)
    {
        var payload = new
        {
            results = new Dictionary<string, object>
            {
                ["book"] = new { content_list = contentListJson },
            },
        };
        return new HttpResponseMessage(status)
        {
            Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json"),
        };
    }

    private static (MinerUPdfConverter Sut, StubHandler Handler) BuildSut(HttpResponseMessage response)
    {
        var handler = new StubHandler(response);
        var factory = Substitute.For<IHttpClientFactory>();
        factory.CreateClient(Arg.Any<string>()).Returns(_ => new HttpClient(handler));

        var sut = new MinerUPdfConverter(
            factory,
            Options.Create(new MinerUOptions { ServiceUrl = "http://mineru:8000" }),
            NullLogger<MinerUPdfConverter>.Instance);

        return (sut, handler);
    }

    private static async Task<string> WriteTempPdfAsync()
    {
        var pdfPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".pdf");
        await File.WriteAllBytesAsync(pdfPath, [0x25, 0x50, 0x44, 0x46]); // %PDF
        return pdfPath;
    }

    [Fact]
    public async Task Maps_text_level_to_section_header_text_to_text_and_drops_others()
    {
        const string contentList = """
        [
          {"type":"text","text":"BARBARIAN","text_level":2,"page_idx":0},
          {"type":"text","text":"A fierce warrior.","page_idx":0},
          {"type":"image","text":"","page_idx":0},
          {"type":"table","text":"garbled table","page_idx":1},
          {"type":"text","text":"RAGE","text_level":2,"page_idx":1}
        ]
        """;

        var (sut, handler) = BuildSut(FileParseResponse(contentList));
        var pdfPath = await WriteTempPdfAsync();

        try
        {
            var doc = await sut.ConvertAsync(pdfPath, TestContext.Current.CancellationToken);

            // The converter POSTs to /file_parse.
            handler.Captured.Should().NotBeNull();
            handler.Captured!.Method.Should().Be(HttpMethod.Post);
            handler.Captured.RequestUri!.AbsoluteUri.Should().Be("http://mineru:8000/file_parse");

            // 2 headings + 1 text; image + table dropped.
            doc.Items.Should().HaveCount(3);
            doc.Items[0].Should().BeEquivalentTo(new PdfStructureItem("section_header", "BARBARIAN", 1, 2));
            doc.Items[1].Should().BeEquivalentTo(new PdfStructureItem("text", "A fierce warrior.", 1, null));
            doc.Items[2].Should().BeEquivalentTo(new PdfStructureItem("section_header", "RAGE", 2, 2)); // page_idx 1 -> page 2
        }
        finally
        {
            File.Delete(pdfPath);
        }
    }

    [Fact]
    public async Task Requests_table_structure_recognition_from_mineru()
    {
        // mineru-table-extraction: MinerU only emits table blocks when asked; verified live that
        // table_enable=true makes it return a table block with clean table_body HTML.
        var (sut, handler) = BuildSut(FileParseResponse("[]"));
        var pdfPath = await WriteTempPdfAsync();
        try
        {
            await sut.ConvertAsync(pdfPath, TestContext.Current.CancellationToken);
            handler.CapturedBody.Should().NotBeNull();
            handler.CapturedBody!.Should().Contain("table_enable");
            handler.CapturedBody.Should().MatchRegex(@"table_enable[\s\S]{0,80}true");
        }
        finally { File.Delete(pdfPath); }
    }

    [Fact]
    public async Task Preserves_a_table_block_that_has_table_body_as_a_table_item_with_html()
    {
        // mineru-table-extraction: a table WITH table_body is preserved (a table WITHOUT one is still
        // dropped, as the test above asserts).
        const string contentList = """
        [
          {"type":"text","text":"DRAGONBORN","text_level":2,"page_idx":33},
          {"type":"table","table_caption":["Draconic Ancestry"],
           "table_body":"<table><tr><td>Dragon</td><td>Damage Type</td></tr><tr><td>Black</td><td>Acid</td></tr></table>",
           "page_idx":33}
        ]
        """;

        var (sut, _) = BuildSut(FileParseResponse(contentList));
        var pdfPath = await WriteTempPdfAsync();
        try
        {
            var doc = await sut.ConvertAsync(pdfPath, TestContext.Current.CancellationToken);

            var table = doc.Items.Should().ContainSingle(i => i.Type == "table").Subject;
            table.Text.Should().Be("Draconic Ancestry"); // caption
            table.PageNumber.Should().Be(34);             // page_idx 33 -> page 34
            table.Html.Should().Contain("<td>Black</td>");
        }
        finally { File.Delete(pdfPath); }
    }

    [Fact]
    public async Task Throws_when_service_returns_non_success_status()
    {
        var (sut, _) = BuildSut(FileParseResponse("[]", HttpStatusCode.InternalServerError));
        var pdfPath = await WriteTempPdfAsync();

        try
        {
            await sut.Invoking(s => s.ConvertAsync(pdfPath))
                .Should().ThrowAsync<HttpRequestException>();
        }
        finally
        {
            File.Delete(pdfPath);
        }
    }

    [Fact]
    public async Task Recovers_spell_names_not_tagged_as_headings_via_casting_time_anchor()
    {
        // Spell names are NOT headings (text_level null) — the level/school line is followed by "Casting Time:".
        // Both layouts: name merged with level/school, and a real OCR-style level token.
        const string contentList = """
        [
          {"type":"text","text":"SPELL DESCRIPTIONS","text_level":2,"page_idx":0},
          {"type":"text","text":"ACID SPLASH Conjuration cantrip","page_idx":0},
          {"type":"text","text":"Casting Time: 1 action","page_idx":0},
          {"type":"text","text":"You hurl a bubble of acid.","page_idx":0},
          {"type":"text","text":"ALTER SELF 2nd-leveI transmutation","page_idx":1},
          {"type":"text","text":"Casting Time: 1 action","page_idx":1},
          {"type":"text","text":"You assume a different form.","page_idx":1}
        ]
        """;

        var (sut, _) = BuildSut(FileParseResponse(contentList));
        var pdfPath = await WriteTempPdfAsync();

        try
        {
            var doc = await sut.ConvertAsync(pdfPath, TestContext.Current.CancellationToken);
            var headings = doc.Items.Where(i => i.Type == "section_header").Select(i => i.Text).ToList();

            headings.Should().Contain("ACID SPLASH");   // merged name+school, cut at the school word
            headings.Should().Contain("ALTER SELF");     // merged name+level, cut at the first digit (OCR "2nd-leveI")
        }
        finally
        {
            File.Delete(pdfPath);
        }
    }

    [Fact]
    public async Task Cleans_spell_name_from_heading_when_level_school_suffix_is_present()
    {
        // Headings that carry a merged level/school suffix are cleaned to just the spell name.
        // A heading with no level/school token is emitted unchanged.
        const string contentList = """
        [
          {"type":"text","text":"PRESTIDIGITATIONTransmutation cantrip","text_level":2,"page_idx":0},
          {"type":"text","text":"GUIDING BOLT Ist-level evocation","text_level":2,"page_idx":0},
          {"type":"text","text":"PART 3 | SPELLS","text_level":1,"page_idx":1}
        ]
        """;

        var (sut, _) = BuildSut(FileParseResponse(contentList));
        var pdfPath = await WriteTempPdfAsync();

        try
        {
            var doc = await sut.ConvertAsync(pdfPath, TestContext.Current.CancellationToken);
            var headings = doc.Items
                .Where(i => i.Type == "section_header")
                .Select(i => i.Text)
                .ToList();

            headings.Should().Contain("PRESTIDIGITATION");                     // stripped at "Transmutation"
            headings.Should().Contain("GUIDING BOLT");                          // stripped at "Ist" OCR token
            headings.Should().Contain("PART 3 | SPELLS");                       // no level/school — unchanged
            headings.Should().NotContain("PRESTIDIGITATIONTransmutation cantrip");
            headings.Should().NotContain("GUIDING BOLT Ist-level evocation");
        }
        finally
        {
            File.Delete(pdfPath);
        }
    }

    [Fact]
    public async Task School_word_in_spell_name_is_not_overcut_on_cantrip_suffix()
    {
        // Regression: spells whose NAME contains a school word (MINOR ILLUSION, PROGRAMMED ILLUSION)
        // must NOT be trimmed at the first occurrence of that school word.
        // Only the trailing "<school> cantrip" or "<Nth-level> <school>" suffix should be stripped.
        const string contentList = """
        [
          {"type":"text","text":"MINOR ILLUSION Illusion cantrip",        "text_level":2,"page_idx":0},
          {"type":"text","text":"PROGRAMMED ILLUSION Illusion cantrip",   "text_level":2,"page_idx":0},
          {"type":"text","text":"PRESTIDIGITATION Transmutation cantrip", "text_level":2,"page_idx":0},
          {"type":"text","text":"SHIELD OF FAITH 1st-level abjuration",  "text_level":2,"page_idx":1},
          {"type":"text","text":"ALTER SELF 2nd-level transmutation",     "text_level":2,"page_idx":1}
        ]
        """;

        var (sut, _) = BuildSut(FileParseResponse(contentList));
        var pdfPath = await WriteTempPdfAsync();

        try
        {
            var doc = await sut.ConvertAsync(pdfPath, TestContext.Current.CancellationToken);
            var headings = doc.Items
                .Where(i => i.Type == "section_header")
                .Select(i => i.Text)
                .ToList();

            // Cantrips whose names contain a school word — must keep the full name
            headings.Should().Contain("MINOR ILLUSION", "school word in name must not be cut");
            headings.Should().Contain("PROGRAMMED ILLUSION", "school word in name must not be cut");
            headings.Should().Contain("PRESTIDIGITATION", "no school word in name, cut at suffix school");

            // Leveled spells — cut at first digit (unchanged behaviour)
            headings.Should().Contain("SHIELD OF FAITH", "cut at '1' digit, not at 'abjuration'");
            headings.Should().Contain("ALTER SELF", "cut at '2' digit, not at 'transmutation'");

            // Raw merged text must not survive
            headings.Should().NotContain("MINOR ILLUSION Illusion cantrip");
            headings.Should().NotContain("PROGRAMMED ILLUSION Illusion cantrip");
            headings.Should().NotContain("MINOR", "must not over-cut the name to only first word");
            headings.Should().NotContain("PROGRAMMED", "must not over-cut the name to only first word");
        }
        finally
        {
            File.Delete(pdfPath);
        }
    }

    [Fact]
    public async Task Race_traits_heading_renames_x_traits_to_x_when_bare_name_not_already_emitted()
    {
        // RENAME strategy: "GNOME TRAITS" with no preceding bare "GNOME" heading
        // → the converter emits a section_header "GNOME" in place of "GNOME TRAITS"
        //   so the body that follows belongs to the "GNOME" section.
        //   "GNOME TRAITS" must NOT appear as a separate heading.
        //
        // When a bare race title WAS already emitted ("DWARF"), "DWARF TRAITS" is kept
        // unchanged (it becomes a subsection). "DWARF" must not be duplicated.
        const string contentList = """
        [
          {"type":"text","text":"GNOME TRAITS","text_level":2,"page_idx":0},
          {"type":"text","text":"Gnomes are small, quick folk.",  "page_idx":0},
          {"type":"text","text":"DWARF","text_level":2,"page_idx":1},
          {"type":"text","text":"Bold and hardy.",               "page_idx":1},
          {"type":"text","text":"DWARF TRAITS","text_level":2,"page_idx":1}
        ]
        """;

        var (sut, _) = BuildSut(FileParseResponse(contentList));
        var pdfPath = await WriteTempPdfAsync();

        try
        {
            var doc = await sut.ConvertAsync(pdfPath, TestContext.Current.CancellationToken);
            var headings = doc.Items
                .Where(i => i.Type == "section_header")
                .Select(i => i.Text)
                .ToList();

            // "GNOME TRAITS" is renamed to "GNOME" — the race section now owns the body below it
            headings.Should().Contain("GNOME", "the race name is emitted in place of 'GNOME TRAITS'");
            headings.Should().NotContain("GNOME TRAITS", "rename replaces the TRAITS heading — no separate 'GNOME TRAITS'");

            // "DWARF" already exists → "DWARF TRAITS" is kept unchanged, no duplicate "DWARF"
            headings.Count(h => h == "DWARF").Should().Be(1, "DWARF must not be duplicated by the TRAITS fallback");
            headings.Should().Contain("DWARF TRAITS", "the TRAITS subsection is emitted when bare name was already seen");
        }
        finally
        {
            File.Delete(pdfPath);
        }
    }

    // ── Stat-line demotion (Fix: recover Mordenkainen's and similar spells) ──────────

    [Theory]
    [InlineData("Casting Time: 1 action")]
    [InlineData("Range: 60 feet")]
    [InlineData("Components: V, S, M")]
    [InlineData("Duration: Concentration, up to 1 minute")]
    [InlineData("At Higher Levels: When you cast this spell...")]
    [InlineData("Ritual")]
    [InlineData("Concentration")]
    public async Task Stat_line_heading_demotes_to_text(string statLineText)
    {
        // A heading whose text begins with a spell stat label is a MinerU mis-tag.
        // The converter must emit it as a plain 'text' item, not a 'section_header'.
        var contentList = $$"""
        [
          {"type":"text","text":"{{statLineText}}","text_level":2,"page_idx":0}
        ]
        """;

        var (sut, _) = BuildSut(FileParseResponse(contentList));
        var pdfPath = await WriteTempPdfAsync();
        try
        {
            var doc = await sut.ConvertAsync(pdfPath, TestContext.Current.CancellationToken);

            doc.Items.Should().ContainSingle("the one stat-line heading must produce exactly one item");
            doc.Items[0].Type.Should().Be("text", "a mis-tagged stat line must be demoted to text");
            doc.Items[0].Text.Should().Be(statLineText);
        }
        finally
        {
            File.Delete(pdfPath);
        }
    }

    [Fact]
    public async Task Mordenkainen_sword_sequence_attributes_body_to_spell_section()
    {
        // Regression: MinerU mis-tags "Casting Time:" and "Range:" as headings in Mordenkainen's spells.
        // After stat-line demotion the spell-name heading keeps ownership of the body.
        const string contentList = """
        [
          {"type":"text","text":"MORDENKAINEN'S SWORD","text_level":2,"page_idx":0},
          {"type":"text","text":"Casting Time: 1 action","text_level":2,"page_idx":0},
          {"type":"text","text":"Range: 60 feet","text_level":2,"page_idx":0},
          {"type":"text","text":"You make an area of force that hovers near a creature within range.","page_idx":0}
        ]
        """;

        var (sut, _) = BuildSut(FileParseResponse(contentList));
        var pdfPath = await WriteTempPdfAsync();
        try
        {
            var doc = await sut.ConvertAsync(pdfPath, TestContext.Current.CancellationToken);

            var headings = doc.Items.Where(i => i.Type == "section_header").ToList();
            headings.Should().ContainSingle("only the spell name must be a section_header");
            headings[0].Text.Should().Be("MORDENKAINEN'S SWORD");

            // Stat lines and body all end up as text items under the spell-name section.
            var texts = doc.Items.Where(i => i.Type == "text").ToList();
            texts.Should().HaveCount(3, "Casting Time, Range, and the body paragraph are all text");
            texts.Should().Contain(t => t.Text == "Casting Time: 1 action");
            texts.Should().Contain(t => t.Text == "Range: 60 feet");
        }
        finally
        {
            File.Delete(pdfPath);
        }
    }

    [Theory]
    [InlineData("FIREBALL")]
    [InlineData("DWARF TRAITS")]
    [InlineData("MORDENKAINEN'S SWORD")]
    public async Task Real_spell_and_race_headings_are_not_demoted(string headingText)
    {
        // Headings that do NOT begin with a spell stat label must remain section_headers.
        var contentList = $$"""
        [
          {"type":"text","text":"{{headingText}}","text_level":2,"page_idx":0}
        ]
        """;

        var (sut, _) = BuildSut(FileParseResponse(contentList));
        var pdfPath = await WriteTempPdfAsync();
        try
        {
            var doc = await sut.ConvertAsync(pdfPath, TestContext.Current.CancellationToken);

            // All these headings may be renamed (GNOME TRAITS → GNOME) but must stay as section_header.
            doc.Items.Should().ContainSingle();
            doc.Items[0].Type.Should().Be("section_header",
                $"'{headingText}' is a real heading and must not be demoted to text");
        }
        finally
        {
            File.Delete(pdfPath);
        }
    }

    // ── Single-block stat-header splitter ────────────────────────────────────────────

    [Fact]
    public async Task SingleBlock_multiline_glued_stat_header_emits_synthetic_section_header()
    {
        // Spell whose entire stat header is a single multi-line text block (no separate
        // level/school block or Casting Time block). The separate-block splitter never fires;
        // the new single-block path must promote the spell name to a section_header.
        const string contentList = """
        [
          {"type":"text","text":"CLOUD OF DAGGERS\n2nd-level conjuration\nCasting Time: 1 action\nRange: 60 feet","page_idx":0}
        ]
        """;

        var (sut, _) = BuildSut(FileParseResponse(contentList));
        var pdfPath = await WriteTempPdfAsync();
        try
        {
            var doc = await sut.ConvertAsync(pdfPath, TestContext.Current.CancellationToken);
            var headings = doc.Items.Where(i => i.Type == "section_header").Select(i => i.Text).ToList();

            headings.Should().Contain("CLOUD OF DAGGERS",
                "the spell name must be promoted to a synthetic section_header");
            doc.Items.Should().Contain(i => i.Type == "text" && i.Text.Contains("2nd-level conjuration"),
                "the stat block itself must still be emitted as a text item");
        }
        finally
        {
            File.Delete(pdfPath);
        }
    }

    [Fact]
    public async Task SingleBlock_space_glued_stat_header_emits_synthetic_section_header()
    {
        // Space-glued variant: name + level/school + Casting Time all on a single line with
        // no newlines. StripLevelSchool cuts at the first digit ("1" in "1st-level").
        const string contentList = """
        [
          {"type":"text","text":"DISGUISE SELF 1st-level illusion Casting Time: 1 action Range: Self","page_idx":0}
        ]
        """;

        var (sut, _) = BuildSut(FileParseResponse(contentList));
        var pdfPath = await WriteTempPdfAsync();
        try
        {
            var doc = await sut.ConvertAsync(pdfPath, TestContext.Current.CancellationToken);
            var headings = doc.Items.Where(i => i.Type == "section_header").Select(i => i.Text).ToList();

            headings.Should().Contain("DISGUISE SELF",
                "spell name must be extracted and promoted from the space-glued single-line block");
        }
        finally
        {
            File.Delete(pdfPath);
        }
    }

    [Fact]
    public async Task SingleBlock_slash_name_stat_header_keeps_slash_in_promoted_name()
    {
        // Slash in spell name (BLINDNESS/DEAFNESS) must be preserved. StripLevelSchool cuts
        // at the first digit ("2" in "2nd-level"), so the slash in the name is untouched.
        const string contentList = """
        [
          {"type":"text","text":"BLINDNESS/DEAFNESS\n2nd-level necromancy\nCasting Time: 1 action","page_idx":0}
        ]
        """;

        var (sut, _) = BuildSut(FileParseResponse(contentList));
        var pdfPath = await WriteTempPdfAsync();
        try
        {
            var doc = await sut.ConvertAsync(pdfPath, TestContext.Current.CancellationToken);
            var headings = doc.Items.Where(i => i.Type == "section_header").Select(i => i.Text).ToList();

            headings.Should().Contain("BLINDNESS/DEAFNESS",
                "slash must be preserved — StripLevelSchool cuts at the digit, not at punctuation");
        }
        finally
        {
            File.Delete(pdfPath);
        }
    }

    [Fact]
    public async Task SingleBlock_prose_mentioning_casting_time_is_not_promoted()
    {
        // A prose block that mentions "casting time" mid-sentence has no level/school token
        // in its first ~60 chars, so the first-60-char guard must prevent false promotion.
        const string contentList = """
        [
          {"type":"text","text":"you spend your action; the casting time is unaffected by this effect","page_idx":0}
        ]
        """;

        var (sut, _) = BuildSut(FileParseResponse(contentList));
        var pdfPath = await WriteTempPdfAsync();
        try
        {
            var doc = await sut.ConvertAsync(pdfPath, TestContext.Current.CancellationToken);

            doc.Items.Should().NotContain(i => i.Type == "section_header",
                "a prose block with no leading spell-header structure must not emit a synthetic section_header");
        }
        finally
        {
            File.Delete(pdfPath);
        }
    }

    // ── Bare-header promotion (no Casting-Time anchor) ───────────────────────────────

    [Fact]
    public async Task BareHeader_GreaterRestoration_emits_synthetic_section_header()
    {
        // A text block whose entire content is a bare spell header (no Casting Time line)
        // must produce a synthetic section_header for the spell name.
        const string contentList = """
        [
          {"type":"text","text":"GREATER RESTORATION 5th-level abjuration","page_idx":0},
          {"type":"text","text":"Components: V, S, M","page_idx":0}
        ]
        """;

        var (sut, _) = BuildSut(FileParseResponse(contentList));
        var pdfPath = await WriteTempPdfAsync();
        try
        {
            var doc = await sut.ConvertAsync(pdfPath, TestContext.Current.CancellationToken);
            var headings = doc.Items.Where(i => i.Type == "section_header").Select(i => i.Text).ToList();

            headings.Should().Contain("GREATER RESTORATION",
                "the bare spell-header block with OCR-dropped Casting Time must be promoted");
        }
        finally
        {
            File.Delete(pdfPath);
        }
    }

    [Fact]
    public async Task BareHeader_ShieldOfFaith_emits_synthetic_section_header()
    {
        // Same pattern: 1st-level abjuration bare header with no Casting Time following.
        const string contentList = """
        [
          {"type":"text","text":"SHIELD OF FAITH 1st-level abjuration","page_idx":0},
          {"type":"text","text":"Components: V, S, M","page_idx":0}
        ]
        """;

        var (sut, _) = BuildSut(FileParseResponse(contentList));
        var pdfPath = await WriteTempPdfAsync();
        try
        {
            var doc = await sut.ConvertAsync(pdfPath, TestContext.Current.CancellationToken);
            var headings = doc.Items.Where(i => i.Type == "section_header").Select(i => i.Text).ToList();

            headings.Should().Contain("SHIELD OF FAITH",
                "the bare 1st-level abjuration header with OCR-dropped Casting Time must be promoted");
        }
        finally
        {
            File.Delete(pdfPath);
        }
    }

    [Fact]
    public async Task BareHeader_LevelFirstSpellListRow_is_not_promoted()
    {
        // A spell-list row starting with the level token ("5TH LEVEL …") must NOT be
        // promoted: StripLevelSchool returns "" (text starts with a digit → cut at index 0).
        const string contentList = """
        [
          {"type":"text","text":"5TH LEVEL Banishing Smite Circle of Power Destructive Smite","page_idx":0}
        ]
        """;

        var (sut, _) = BuildSut(FileParseResponse(contentList));
        var pdfPath = await WriteTempPdfAsync();
        try
        {
            var doc = await sut.ConvertAsync(pdfPath, TestContext.Current.CancellationToken);

            doc.Items.Should().NotContain(i => i.Type == "section_header",
                "a level-first spell-list row produces an empty name from StripLevelSchool and must not be promoted");
        }
        finally
        {
            File.Delete(pdfPath);
        }
    }

    [Fact]
    public async Task BareHeader_LongProseLine_is_not_promoted()
    {
        // A prose block whose first line exceeds 55 chars must not be promoted even if it
        // happens to contain a school word mid-sentence.
        const string contentList = """
        [
          {"type":"text","text":"This spell draws on the conjuration school of magic and its effects are widely debated.","page_idx":0}
        ]
        """;

        var (sut, _) = BuildSut(FileParseResponse(contentList));
        var pdfPath = await WriteTempPdfAsync();
        try
        {
            var doc = await sut.ConvertAsync(pdfPath, TestContext.Current.CancellationToken);

            doc.Items.Should().NotContain(i => i.Type == "section_header",
                "a long prose line (>55 chars) containing a school word must not be promoted to a section_header");
        }
        finally
        {
            File.Delete(pdfPath);
        }
    }
}