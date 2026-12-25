# Canonical data gaps

Written by `Tools/GapAudit`; run it again instead of editing this file. Nothing was filled: filling a gap is a later decision, per field.

- Left out of our book files: `dragonborn-slice`, `system-reference-document`. Declined entities are not compared.
- Feature use counts and prose are not compared.
- **same**: we hold this value. **added**: the source holds it and we do not. **differs**: we hold another value; which side is right was not checked.
- **elsewhere**: we hold it in a list of the book file. **removed**: a review set our field to nothing.
- **our book prints ours**: of the entries that differ, those whose value stands in the text of our book (hit points, armour class, challenge rating, spell school).
- **charges**: only where the source's own text speaks of charges. Any other count of uses is **uses**, how often a day or in all.

## Licences

| source | licence |
| --- | --- |
| Foundry dnd5e | content CC-BY-4.0, credit required; code MIT |
| Aurora elements | no licence stated; facts only |
| MPMB imports (safety-orange) | no licence stated; facts only |
| MPMB record sheet | GPL-3.0, facts only |

## Foundry dnd5e

Licence: content CC-BY-4.0, credit required; code MIT.

### Foundry dnd5e: matching

A matched entry counts under our type, the others under the source's.

| type | matched | unmatched | ambiguous |
| --- | --- | --- | --- |
| Class | 24 | 0 | 0 |
| Subclass | 12 | 0 | 0 |
| Race | 14 | 4 | 0 |
| Background | 5 | 0 | 0 |
| Feat | 17 | 0 | 0 |
| Spell | 621 | 37 | 0 |
| Weapon | 76 | 0 | 0 |
| Armor | 19 | 7 | 0 |
| Item | 245 | 128 | 2 |
| MagicItem | 444 | 480 | 0 |
| Monster | 570 | 55 | 81 |

### Foundry dnd5e: fields

This source gives a value for 419 magic items: an estimate by rarity, not a price a book prints, so it is not compared.

| type | field | same | added | differs | of those, our book prints ours | elsewhere | removed | samples added | samples differing |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| MagicItem | uses | 0 | 137 | 0 | 0 | 0 | 0 | Armor of Invulnerability [2024] = 1 per dawn; Bag of Beans = 12; Bag of Beans [2024] = 12 | - |
| MagicItem | charges | 1 | 94 | 0 | 0 | 0 | 0 | Cloak of Invisibility [2024] = 3; Cube of Force = 36; Cube of Force [2024] = 10 | - |
| MagicItem | recharge | 0 | 77 | 1 | 0 | 0 | 0 | Cloak of Invisibility [2024] = dawn; Cube of Force = restLong; Cube of Force [2024] = dawn | Gem of Seeing: ours dawn, theirs restLong |
| Monster | cr | 564 | 1 | 0 | 0 | 0 | 0 | Giant Fly = 0 | - |
| MagicItem | rarity | 427 | 0 | 6 | 0 | 0 | 0 | - | Crystal Ball: ours varies, theirs very rare; Mirror of Life Trapping: ours very rare, theirs uncommon; Periapt of Wound Closure: ours uncommon, theirs rare |
| Item | weight | 191 | 0 | 4 | 0 | 0 | 0 | - | Bagpipes [2024]: ours 6, theirs 1; Herbalism Kit [2024]: ours 3, theirs 8; Iron Spikes [2024]: ours 5, theirs 0.5 |
| Spell | school | 618 | 0 | 3 | 3 | 0 | 0 | - | Mass Cure Wounds: ours C, theirs V (our book prints it so); Mass Heal: ours C, theirs V (our book prints it so); Revivify: ours C, theirs N (our book prints it so) |
| Item | value | 240 | 0 | 1 | 0 | 0 | 0 | - | Lantern, hooded: ours 500, theirs 1000 |
| Monster | cha | 569 | 0 | 1 | 0 | 0 | 0 | - | Ancient White Dragon [2024]: ours 14, theirs 18 |
| Monster | hp | 564 | 0 | 1 | 1 | 0 | 0 | - | Balor [2024]: ours 300 (24d12 + 144), theirs 287 (23d12 + 138) (our book prints it so) |
| Class | hd | 24 | 0 | 0 | 0 | 0 | 0 | - | - |
| Spell | level | 621 | 0 | 0 | 0 | 0 | 0 | - | - |
| Weapon | value | 75 | 0 | 0 | 0 | 0 | 0 | - | - |
| Weapon | weight | 73 | 0 | 0 | 0 | 0 | 0 | - | - |
| Armor | value | 19 | 0 | 0 | 0 | 0 | 0 | - | - |
| Armor | weight | 19 | 0 | 0 | 0 | 0 | 0 | - | - |
| MagicItem | reqAttune | 242 | 0 | 0 | 0 | 0 | 0 | - | - |
| Monster | con | 570 | 0 | 0 | 0 | 0 | 0 | - | - |
| Monster | dex | 570 | 0 | 0 | 0 | 0 | 0 | - | - |
| Monster | int | 570 | 0 | 0 | 0 | 0 | 0 | - | - |
| Monster | str | 570 | 0 | 0 | 0 | 0 | 0 | - | - |
| Monster | wis | 570 | 0 | 0 | 0 | 0 | 0 | - | - |

### Foundry dnd5e: fields this source is unreliable for

Check every one on the page before using it.

- MagicItem weight: many magic items carry a filler or the weight of the base item, not a printed weight.
- Monster ac: the number is set for the system's own sum, not copied from the page.

| type | field | same | added | differs | of those, our book prints ours | elsewhere | removed | samples added | samples differing |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| MagicItem | weight | 175 | 2 | 33 | 0 | 0 | 0 | Carpet of Flying [2024] = 5; Dwarven Plate [2024] = 65 | Bag of Beans: ours 0.5, theirs 3.5; Bag of Devouring [2024]: ours 15, theirs 5; Bowl of Commanding Water Elementals [2024]: ours 3, theirs 1 |
| Monster | ac | 427 | 0 | 4 | 1 | 0 | 0 | - | Draconic Spirit [2024]: ours (long), theirs \[14\]; Giant Insect [2024]: ours (long), theirs \[11\]; Otherworldly Steed [2024]: ours (long), theirs \[10\] |

### Foundry dnd5e: read, not compared

Keys of the source that have no field of ours here, and values left out with the reason, with the number of entries that hold them.

| type | keys (entries) |
| --- | --- |
| Class | advancement (24), identifier (24), levels (24), primaryAbility (24), spellcasting (24), startingEquipment (24), wealth (24), hitDiceUsed (12), properties (12) |
| Subclass | advancement (12), classIdentifier (12), identifier (12), spellcasting (12) |
| Race | advancement (18), identifier (18), movement (18), senses (18), type (18) |
| Background | advancement (5), identifier (5), startingEquipment (5), wealth (4) |
| Feat | activities (17), enchant (17), identifier (17), prerequisites (17), properties (17), requirements (17), type (17), uses (17), advancement (11), cover (2), crewed (2) |
| Spell | activation (658), activities (658), duration (658), identifier (658), materials (658), properties (658), range (658), target (658), uses (658), preparation (586), method (72), prepared (72) |
| Weapon | activities (76), ammunition (76), armor (76), attuned (76), container (76), cover (76), crewed (76), damage (76), equipped (76), hp (76), identified (76), identifier (76), magicalBonus (76), proficient (76), properties (76), quantity (76), range (76), type (76), unidentified (76), mastery (53) |
| Armor | activities (26), armor (26), attuned (26), container (26), cover (26), crewed (26), equipped (26), hp (26), identified (26), identifier (26), proficient (26), properties (26), quantity (26), speed (26), strength (26), type (26), unidentified (26) |
| Item | container (375), identified (375), identifier (375), properties (375), quantity (375), unidentified (375), type (321), attuned (284), equipped (284), activities (230), proficient (131), damage (110), magicalBonus (110), ability (73), bonus (73), chatFlavor (73), armor (58), cover (58), crewed (58), hp (58), capacity (54), currency (54), strength (47), speed (36), weight of an equipment pack without its contents (14), ammunition (11), range (11), mastery (6), rarities (2) |
| MagicItem | container (924), identified (924), identifier (924), properties (924), quantity (924), unidentified (924), attuned (923), equipped (923), type (916), activities (915), armor (700), cover (688), crewed (688), hp (688), proficient (688), damage (522), magicalBonus (522), strength (388), ammunition (300), range (300), speed (187), mastery (163), weight of a magic item of a tenth of a pound or less (filler) (94), capacity (13), currency (13), rarities (3) |
| Monster | attributes.attunement (706), attributes.concentration (706), attributes.death (706), attributes.exhaustion (706), attributes.hd (706), attributes.init (706), attributes.movement (706), attributes.senses (706), attributes.spellcasting (706), bonuses (706), currency (706), details.alignment (706), details.biography (706), details.bond (706), details.flaw (706), details.ideal (706), details.race (706), details.type (706), resources (706), skills (706), spells (706), tools (706), traits.ci (706), traits.di (706), traits.dm (706), traits.dr (706), traits.dv (706), traits.languages (706), traits.size (706), identifier (664), attributes.loyalty (382), attributes.price (382), attributes.spell (382), details.habitat (382), details.treasure (382), traits.important (382), details.environment (324), details.spellLevel (324), hit points without dice (a stand-in of a summoned creature) (50), rolls (6), armour class that leaves out the carried shield (2) |

Left unread:

- copy of an item inside a container: 119
- document of another kind in a read folder: 391
- entry without a CC-BY-4.0 licence: 35

Never opened (folders and lists of the source that hold things we did not look at):

- folder classfeatures: 275
- folder content24: 54
- folder effects: 238
- folder heroes: 12
- folder monsterfeatures: 252
- folder monsterfeatures24: 395
- folder rules: 20
- folder subclasses: 12
- folder tables: 31
- folder tables24: 50

### Foundry dnd5e: why entries did not match

| type | entries | reason |
| --- | --- | --- |
| Race | 3 | we have the name under another type |
| Race | 1 | singular or plural of a name we have |
| Spell | 27 | we have the name with its maker's name in front |
| Spell | 8 | no name of ours like it |
| Spell | 2 | we have the name only in the other edition |
| Armor | 7 | we have the name only in the other edition |
| Item | 79 | no name of ours like it |
| Item | 27 | we have the name only in the other edition |
| Item | 13 | we have the name under another type |
| Item | 6 | singular or plural of a name we have |
| Item | 3 | we have the name with its maker's name in front |
| Item | 2 | two or more of our entities have the name (two books print it) and the source's book does not decide |
| MagicItem | 350 | no name of ours like it |
| MagicItem | 120 | a +N variant of something we have |
| MagicItem | 5 | we have the name with its maker's name in front |
| MagicItem | 4 | we have the name only in the other edition |
| MagicItem | 1 | singular or plural of a name we have |
| Monster | 81 | two or more of our entities have the name (two books print it) and the source's book does not decide |
| Monster | 40 | no name of ours like it |
| Monster | 11 | we have the name under another type |
| Monster | 3 | we have the name with its maker's name in front |
| Monster | 1 | we have the name only in the other edition |

### Foundry dnd5e: unmatched

We have no entity of this name, type and edition.

- **Race** (4): High Elf; Hill Dwarf; Lightfoot Halfling; Rock Gnome
- **Spell** (17): Acid Arrow; Arcane Hand; Arcane Sword; Arcanist's Magic Aura; Black Tentacles; Faithful Hound; Floating Disk; Freezing Sphere; Hideous Laughter; Instant Summons; Irresistible Dance; Magnificent Mansion; Private Sanctum; Resilient Sphere; Secret Chest; Telepathic Bond; Tiny Hut
- **Spell [2024]** (20): Acid Arrow; Arcane Hand; Arcane Sword; Arcanist's Magic Aura; Black Tentacles; Faithful Hound; Floating Disk; Freezing Sphere; Hideous Laughter; Instant Summons; Irresistible Dance; Locate Object; Magnificent Mansion; Private Sanctum; Resilient Sphere; Secret Chest; Sorcerous Burst; Sunbeam; Telepathic Bond; Tiny Hut
- **Armor** (7): Half Plate Armor; Hide Armor; Leather Armor; Padded Armor; Plate Armor; Splint Armor; Studded Leather Armor
- **Item** (65): Alchemist's Fire; Alms Box; Antitoxin; Arrow; Bag of Sand; Ball Bearings; Basic Poison; Block of Incense; Blowgun Needle; Book of Lore; Caltrops; Canvas; Censer; Chalk; Chess Set; Chicken; Cinnamon; Cloves; Copper; Cotton; Cow; Crossbow Bolt; Feed; Flask; Flask of Holy Water; Flour; Ginger; Goat; Gold; Hempen Rope (50 ft.); Ink Bottle; Iron; Iron Spike; Jug; Linen; Map Case; Ox; Paper; Parchment; Pepper; Perfume; Pig; Pitcher; Platinum; Playing Cards Set; Pole; Prayer Book; Prayer Wheel; Rations; Saffron; Salt; Scroll Case; Sheep; Silk; Silk Rope (50 ft.); Silver; Sling Bullet; Small Knife; Stick of Incense; String, 10 ft.; Tankard; Trinket; Truth Serum; Vestments; Wheat
- **Item [2024]** (63): Activate Folding Boat; Arrows; Assassin's Blood; Balance; Bolts; Bullets, Firearm; Bullets, Sling; Burnt Othur Fumes; Collapsing Roof; Comet; Crawler Mucus; Dice; Donjon; Dragonchess; Essence of Ether; Euryale; Falling Net; Fates; Feather Token; Fire-Casting Statue; Flames; Fool; Gem; Handy Haversack; Hidden Pit; Jester; Key; Knight; Malice; Midnight Tears; Moon; Needles; Oil of Taggit; Pale Tincture; Poisoned Darts; Poisoned Needle; Potion of Healing; Purple Worm Poison; Puzzle; Ring; Rogue; Rolling Stone; Ruin; Sage; Scroll; Serpent Venom; Skull; Spell Scroll, Cantrip; Spell Scroll, Level 1; Spider's Sting; Spiked Pit; Star; Sun; Talons; Three-dragon ante; Throne; Torpor; Truth Serum; Void; Water (Pint); Water, fresh (Pint); Water, salt (Pint); Wyvern Poison
- **MagicItem** (401): Adamantine Breastplate; Adamantine Chain Mail; Adamantine Chain Shirt; Adamantine Half Plate Armor; Adamantine Plate Armor; Adamantine Ring Mail; Adamantine Scale Mail; Adamantine Splint Armor; Apparatus of the Crab; Arrow +1; Arrow +2; Arrow +3; Bag of Tricks (Grey); Bag of Tricks (Rust); Bag of Tricks (Tan); Battleaxe +1; Battleaxe +2; Battleaxe +3; Belt of Cloud Giant Strength; Belt of Fire Giant Strength; Belt of Frost Giant Strength; Belt of Hill Giant Strength; Belt of Stone Giant Strength; Belt of Storm Giant Strength; Berserker Battleaxe; Berserker Greataxe; Berserker Handaxe; Blowgun +1; Blowgun +2; Blowgun +3; Bolt of Slaying; Book of Shadows; Brass Horn of Valhalla; Breastplate +1; Breastplate +2; Breastplate +3; Breastplate Armor of Resistance; Bronze Horn of Valhalla; Carpet of Flying (3x5); Carpet of Flying (4x6); Carpet of Flying (5x7); Carpet of Flying (6x9); Chain Mail +1; Chain Mail +2; Chain Mail +3; Chain Mail Armor of Resistance; Chain Shirt +1; Chain Shirt +2; Chain Shirt +3; Chain Shirt Armor of Resistance; Club +1; Club +2; Club +3; Crossbow Bolt +1; Crossbow Bolt +2; Crossbow Bolt +3; Crystal Ball of Mind Reading; Crystal Ball of Telepathy; Crystal Ball of True Seeing; Dagger +1; Dagger +2; Dagger +3; Dancing Greatsword; Dancing Longsword; Dancing Rapier; Dancing Scimitar; Dancing Shortsword; Dart +1; Dart +2; Dart +3; Defender Greatsword; Defender Longsword; Defender Rapier; Defender Scimitar; Defender Shortsword; Dragon Slayer Greatsword; Dragon Slayer Longsword; Dragon Slayer Rapier; Dragon Slayer Scimitar; Dragon Slayer Shortsword; Efficient Quiver; Elemental Gem of Air; Elemental Gem of Earth; Elemental Gem of Fire; Elemental Gem of Water; Feather Token Anchor; Feather Token Bird; Feather Token Fan; Feather Token Swan Boat; Feather Token Tree; Feather Token Whip; Figurine of Wondrous Power (Bronze Griffon); Figurine of Wondrous Power (Ebony Fly); Figurine of Wondrous Power (Golden Lions); Figurine of Wondrous Power (Ivory Goat of Terror); Figurine of Wondrous Power (Ivory Goat of Travail); Figurine of Wondrous Power (Ivory Goat of Traveling); Figurine of Wondrous Power (Marble Elephant); Figurine of Wondrous Power (Obsidian Steed); Figurine of Wondrous Power (Onyx Dog); Figurine of Wondrous Power (Serpentine Owl); Figurine of Wondrous Power (Silver Raven); Flail +1; Flail +2; Flail +3; Flame Tongue Greatsword; Flame Tongue Longsword; Flame Tongue Rapier; Flame Tongue Scimitar; Flame Tongue Shortsword; Frost Brand Greatsword; Frost Brand Longsword; Frost Brand Rapier; Frost Brand Scimitar; Frost Brand Shortsword; Giant Slayer Battleaxe; Giant Slayer Greataxe; Giant Slayer Greatsword; Giant Slayer Handaxe; Giant Slayer Longsword; Giant Slayer Rapier; Giant Slayer Scimitar; Giant Slayer Shortsword; Glaive +1; Glaive +2; Glaive +3; Greataxe +1; Greataxe +2; Greataxe +3; Greatclub +1; Greatclub +2; Greatclub +3; Greatsword +1; Greatsword +2; Greatsword +3; Greatsword of Life Stealing; Greatsword of Sharpness; Greatsword of Wounding; Halberd +1; Halberd +2; Halberd +3; Half Plate Armor +1; Half Plate Armor +2; Half Plate Armor +3; Half Plate Armor of Resistance; Hand Crossbow +1; Hand Crossbow +2; Hand Crossbow +3; Handaxe +1; Handaxe +2; Handaxe +3; Handy Haversack; Heavy Crossbow +1; Heavy Crossbow +2; Heavy Crossbow +3; Hide Armor +1; Hide Armor +2; Hide Armor +3; Hide Armor of Resistance; Holy Avenger Greatsword; Holy Avenger Longsword; Holy Avenger Rapier; Holy Avenger Scimitar; Holy Avenger Shortsword; Instant Fortress; Ioun Stone of Absorption; Ioun Stone of Agility; Ioun Stone of Awareness; Ioun Stone of Fortitude; Ioun Stone of Greater Absorption; Ioun Stone of Insight; Ioun Stone of Intellect; Ioun Stone of Leadership; Ioun Stone of Mastery; Ioun Stone of Protection; Ioun Stone of Regeneration; Ioun Stone of Reserve; Ioun Stone of Strength; Ioun Stone of Sustenance; Iron Bands of Binding; Iron Horn of Valhalla; Javelin +1; Javelin +2; Javelin +3; Lance +1; Lance +2; Lance +3; Leather Armor +1; Leather Armor +2; Leather Armor +3; Leather Armor of Resistance; Light Crossbow +1; Light Crossbow +2; Light Crossbow +3; Light Hammer +1; Light Hammer +2; Light Hammer +3; Longbow +1; Longbow +2; Longbow +3; Longsword +1; Longsword +2; Longsword +3; Longsword of Life Stealing; Longsword of Sharpness; Longsword of Wounding; Luck Blade Greatsword; Luck Blade Longsword; Luck Blade Rapier; Luck Blade Scimitar; Luck Blade Shortsword; Mace +1; Mace +2; Mace +3; Marvelous Pigments; Maul +1; Maul +2; Maul +3; Mithral Breastplate; Mithral Chain Mail; Mithral Chain Shirt; Mithral Half Plate Armor; Mithral Plate Armor; Mithral Ring Mail; Mithral Scale Mail; Mithral Splint Armor; Morningstar +1; Morningstar +2; Morningstar +3; Net +1; Net +2; Net +3; Nine Lives Stealer Greatsword; Nine Lives Stealer Longsword; Nine Lives Stealer Rapier; Nine Lives Stealer Scimitar; Nine Lives Stealer Shortsword; Padded Armor +1; Padded Armor +2; Padded Armor +3; Padded Armor of Resistance; Pike +1; Pike +2; Pike +3; Plate Armor +1; Plate Armor +2; Plate Armor +3; Plate Armor of Resistance; Potion of Acid Resistance; Potion of Cloud Giant Strength; Potion of Cold Resistance; Potion of Fire Giant Strength; Potion of Fire Resistance; Potion of Force Resistance; Potion of Frost Giant Strength; Potion of Greater Healing; Potion of Hill Giant Strength; Potion of Lightning Resistance; Potion of Necrotic Resistance; Potion of Poison Resistance; Potion of Psychic Resistance; Potion of Radiant Resistance; Potion of Stone Giant Strength; Potion of Storm Giant Strength; Potion of Superior Healing; Potion of Supreme Healing; Potion of Thunder Resistance; Quarterstaff +1; Quarterstaff +2; Quarterstaff +3; Rapier +1; Rapier +2; Rapier +3; Rapier of Life Stealing; Rapier of Wounding; Restorative Ointment; Ring Mail +1; Ring Mail +2; Ring Mail +3; Ring Mail Armor of Resistance; Ring of Acid Resistance; Ring of Air Elemental Command; Ring of Cold Resistance; Ring of Earth Elemental Command; Ring of Fire Elemental Command; Ring of Fire Resistance; Ring of Force Resistance; Ring of Lightning Resistance; Ring of Necrotic Resistance; Ring of Poison Resistance; Ring of Psychic Resistance; Ring of Radiant Resistance; Ring of Thunder Resistance; Ring of Water Elemental Command; Scale Mail +1; Scale Mail +2; Scale Mail +3; Scale Mail Armor of Resistance; Scimitar +1; Scimitar +2; Scimitar +3; Scimitar of Life Stealing; Scimitar of Sharpness; Scimitar of Wounding; Shield +1; Shield +2; Shield +3; Shortbow +1; Shortbow +2; Shortbow +3; Shortsword +1; Shortsword +2; Shortsword +3; Shortsword of Life Stealing; Shortsword of Wounding; Sickle +1; Sickle +2; Sickle +3; Silver Horn of Valhalla; Sling +1; Sling +2; Sling +3; Sling Bullet +1; Sling Bullet +2; Sling Bullet +3; Sling Bullet of Slaying; Spear +1; Spear +2; Spear +3; Spell Scroll 1st Level; Spell Scroll 2nd Level; Spell Scroll 3rd Level; Spell Scroll 4th Level; Spell Scroll 5th Level; Spell Scroll 6th Level; Spell Scroll 7th Level; Spell Scroll 8th Level; Spell Scroll 9th Level; Spell Scroll Cantrip; Splint Armor +1; Splint Armor +2; Splint Armor +3; Splint Armor of Resistance; Studded Leather Armor +1; Studded Leather Armor +2; Studded Leather Armor +3; Studded Leather Armor of Resistance; Trident +1; Trident +2; Trident +3; Vicious Battleaxe; Vicious Blowgun; Vicious Club; Vicious Dagger; Vicious Dart; Vicious Flail; Vicious Glaive; Vicious Greataxe; Vicious Greatclub; Vicious Greatsword; Vicious Halberd; Vicious Hand Crossbow; Vicious Handaxe; Vicious Heavy Crossbow; Vicious Javelin; Vicious Lance; Vicious Light Crossbow; Vicious Light Hammer; Vicious Longbow; Vicious Longsword; Vicious Mace; Vicious Maul; Vicious Morningstar; Vicious Pike; Vicious Quarterstaff; Vicious Rapier; Vicious Scimitar; Vicious Shortbow; Vicious Shortsword; Vicious Sickle; Vicious Sling; Vicious Spear; Vicious Trident; Vicious War Pick; Vicious Warhammer; Vicious Whip; Vorpal Greatsword; Vorpal Longsword; Vorpal Scimitar; Wand of the War Mage +1; Wand of the War Mage +2; Wand of the War Mage +3; War Pick +1; War Pick +2; War Pick +3; Warhammer +1; Warhammer +2; Warhammer +3; Whip +1; Whip +2; Whip +3
- **MagicItem [2024]** (79): Air Ring of Elemental Command; Apparatus of the Crab; Belt of Giant Strength (cloud); Belt of Giant Strength (fire); Belt of Giant Strength (frost); Belt of Giant Strength (hill); Belt of Giant Strength (stone); Belt of Giant Strength (storm); Brass Horn of Valhalla; Bronze Griffon; Bronze Horn of Valhalla; Clawed Gauntlet; Dancing Sword; Dragon Orb; Earth Ring of Elemental Command; Ebony Fly; Efficient Quiver; Elemental Gem (Blue Sapphire); Elemental Gem (Emerald); Elemental Gem (Red Corundum); Elemental Gem (Yellow Diamond); Feather Token (Anchor); Feather Token (Bird); Feather Token (Fan); Feather Token (Swan Boat); Feather Token (Tree); Feather Token (Whip); Fire Ring of Elemental Command; Golden Lions; Gray Bag of Tricks; Instant Fortress; Ioun Stone of Absorption; Ioun Stone of Agility; Ioun Stone of Awareness; Ioun Stone of Fortitude; Ioun Stone of Greater Absorption; Ioun Stone of Insight; Ioun Stone of Intellect; Ioun Stone of Leadership; Ioun Stone of Mastery; Ioun Stone of Protection; Ioun Stone of Regeneration; Ioun Stone of Reserve; Ioun Stone of Strength; Ioun Stone of Sustenance; Iron Bands; Iron Horn of Valhalla; Ivory Goats; Marble Elephant; Marvelous Pigments; Mysterious Deck; Obsidian Steed; Onyx Dog; Potion of Giant Strength (Cloud); Potion of Giant Strength (Fire); Potion of Giant Strength (Frost); Potion of Giant Strength (Hill); Potion of Giant Strength (Stone); Potion of Giant Strength (Storm); Potion of Healing; Potion of Healing (Greater); Potion of Healing (Superior); Potion of Healing (Supreme); Rust Bag of Tricks; Serpentine Owl; Silver Horn of Valhalla; Silver Raven; Spell Scroll, 1st Level; Spell Scroll, 2nd Level; Spell Scroll, 3rd Level; Spell Scroll, 4th Level; Spell Scroll, 5th Level; Spell Scroll, 6th Level; Spell Scroll, 7th Level; Spell Scroll, 8th Level; Spell Scroll, 9th Level; Spell Scroll, Cantrip; Tan Bag of Tricks; Water Ring of Elemental Command
- **Monster** (13): Deep Gnome; Giant Rat (Diseased); Guardian of Faith; Huge Animated Object; Large Animated Object; Medium Animated Object; Small Animated Object; Spiritual Weapon; Swarm of Beetles; Swarm of Centipedes; Swarm of Spiders; Swarm of Wasps; Tiny Animated Object
- **Monster [2024]** (41): Arcane Eye; Arcane Hand; Arcane Sword; Carpet of Flying (3 by 5 ft.); Carpet of Flying (4 by 6 ft.); Carpet of Flying (5 by 7 ft.); Carpet of Flying (6 by 9 ft.); Celestial Steed; Conjured Air Elemental; Conjured Animals; Conjured Earth Elemental; Conjured Fey; Conjured Fire Elemental; Conjured Water Elemental; Dancing Light (Medium); Dancing Light (Tiny); Dancing Sword; Duplicate; Faithful Hound; Fey Steed; Fiend Steed; Flaming Sphere; Floating Disk; Floating Whip; Goat of Traveling; Guardian of Faith; Huge Animated Object; Illusory Creature; Illusory Object; Illusory Phenomenon; Invisible Sensor; Large Animated Object; Light; Mage Hand; Medium Animated Object; Phantom Steed; Secret Chest; Small Animated Object; Spiritual Weapon; Tiny Animated Object; Unseen Servant

### Foundry dnd5e: ambiguous

We have several and nothing says which.

- **Item** (2): Shawm; Spyglass
- **Monster** (30): Bat; Black Bear; Boar; Brown Bear; Cat; Constrictor Snake; Crocodile; Dire Wolf; Frog; Giant Eagle; Giant Spider; Imp; Lion; Mastiff; Mule; Owl; Panther; Poisonous Snake; Pseudodragon; Quasit; Rat; Raven; Reef Shark; Riding Horse; Skeleton; Sprite; Tiger; Warhorse; Wolf; Zombie
- **Monster [2024]** (51): Ape; Badger; Bat; Black Bear; Boar; Brown Bear; Camel; Cat; Constrictor Snake; Crab; Crocodile; Dire Wolf; Draft Horse; Elephant; Elk; Frog; Giant Badger; Giant Crab; Giant Goat; Giant Seahorse; Giant Spider; Giant Weasel; Goat; Hawk; Imp; Lion; Lizard; Mastiff; Mule; Octopus; Owl; Panther; Pony; Pseudodragon; Quasit; Rat; Raven; Reef Shark; Riding Horse; Scorpion; Skeleton; Sphinx of Wonder; Spider; Sprite; Tiger; Vampire Familiar; Venomous Snake; Warhorse; Weasel; Wolf; Zombie

## Aurora elements

Licence: no licence stated; facts only.

### Aurora elements: matching

A matched entry counts under our type, the others under the source's.

| type | matched | unmatched | ambiguous |
| --- | --- | --- | --- |
| Class | 26 | 0 | 0 |
| Subclass | 173 | 2 | 0 |
| Race | 70 | 16 | 15 |
| Subrace | 28 | 18 | 4 |
| Background | 64 | 43 | 0 |
| Feat | 188 | 19 | 0 |
| Spell | 896 | 27 | 44 |
| Weapon | 86 | 9 | 0 |
| Armor | 20 | 7 | 0 |
| Item | 423 | 448 | 0 |
| MagicItem | 776 | 1024 | 1 |
| Monster | 128 | 20 | 0 |

### Aurora elements: fields

This source gives a value for 309 magic items: an estimate by rarity, not a price a book prints, so it is not compared.

| type | field | same | added | differs | of those, our book prints ours | elsewhere | removed | samples added | samples differing |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| MagicItem | charges | 3 | 122 | 0 | 0 | 0 | 0 | Alchemical Compendium = 3; Astromancy Archive = 3; Atlas of Endless Horizons = 3 | - |
| MagicItem | weight | 223 | 14 | 14 | 0 | 0 | 0 | Baba Yaga's Mortar and Pestle = 4; Cauldron of Rebirth = 1; Daern's Instant Fortress [2024] = 1 | Bag of Devouring [2024]: ours 15, theirs 5; Bead of Force [2024]: ours 0.5, theirs 0.0625; Duplicitous Manuscript: ours 3, theirs 1 |
| Item | value | 374 | 12 | 27 | 0 | 0 | 0 | Birdpipes = 1200; Glaur = 300; Hand Drum = 300 | Black pearl: ours 50000, theirs 5000; Blue spinel: ours 50000, theirs 5000; Chrysoberyl: ours 10000, theirs 5000 |
| MagicItem | reqAttune | 406 | 3 | 0 | 0 | 0 | 0 | Armblade = true; Dragonlance = true; Hammer of Thunderbolts = true | - |
| Monster | cr | 114 | 2 | 0 | 0 | 0 | 0 | Steel Defender = 1; Wildfire Spirit = 1/4 | - |
| MagicItem | uses | 0 | 1 | 0 | 0 | 0 | 0 | Chime of Opening [2024] = 10 | - |
| MagicItem | rarity | 760 | 0 | 7 | 0 | 0 | 0 | - | Barrier Tattoo: ours varies, theirs uncommon; Crystal Ball: ours varies, theirs very rare; Feywild Shard: ours uncommon, theirs rare |
| Spell | school | 892 | 0 | 3 | 3 | 0 | 0 | - | Mass Cure Wounds: ours C, theirs V (our book prints it so); Mass Heal: ours C, theirs V (our book prints it so); Revivify: ours C, theirs N (our book prints it so) |
| Spell | concentration | 652 | 0 | 2 | 0 | 0 | 0 | - | Clairvoyance [2024]: ours false, theirs true; Summon Celestial [2024]: ours false, theirs true |
| Monster | ac | 117 | 0 | 1 | 1 | 0 | 0 | - | Skeleton [2024]: ours \[13\], theirs \[14\] (our book prints it so) |
| Class | hd | 26 | 0 | 0 | 0 | 0 | 0 | - | - |
| Spell | level | 895 | 0 | 0 | 0 | 0 | 0 | - | - |
| Spell | ritual | 509 | 0 | 0 | 0 | 0 | 0 | - | - |
| Weapon | value | 78 | 0 | 0 | 0 | 0 | 0 | - | - |
| Weapon | weight | 84 | 0 | 0 | 0 | 0 | 0 | - | - |
| Armor | value | 20 | 0 | 0 | 0 | 0 | 0 | - | - |
| Armor | weight | 20 | 0 | 0 | 0 | 0 | 0 | - | - |
| Monster | cha | 125 | 0 | 0 | 0 | 0 | 0 | - | - |
| Monster | con | 125 | 0 | 0 | 0 | 0 | 0 | - | - |
| Monster | dex | 125 | 0 | 0 | 0 | 0 | 0 | - | - |
| Monster | hp | 114 | 0 | 0 | 0 | 0 | 0 | - | - |
| Monster | int | 125 | 0 | 0 | 0 | 0 | 0 | - | - |
| Monster | str | 125 | 0 | 0 | 0 | 0 | 0 | - | - |
| Monster | wis | 125 | 0 | 0 | 0 | 0 | 0 | - | - |

### Aurora elements: fields this source is unreliable for

Check every one on the page before using it.

- Item weight: some entries carry one figure given to a whole group.

| type | field | same | added | differs | of those, our book prints ours | elsewhere | removed | samples added | samples differing |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Item | weight | 251 | 10 | 3 | 0 | 0 | 0 | Birdpipes = 2; Glaur = 2; Hand Drum = 3 | Burglar's Pack [2024]: ours 47.5, theirs 42; Vial: ours 0, theirs 1; Vial [2024]: ours 0, theirs 1 |

### Aurora elements: read, not compared

Keys of the source that have no field of ours here, and values left out with the reason, with the number of entries that hold them.

| type | keys (entries) |
| --- | --- |
| Class | short (26) |
| Subclass | override (1) |
| Race | names (41), names-format (41), height (27), weight (27) |
| Subrace | height (5), weight (5) |
| Background | short (107) |
| Feat | keywords (1) |
| Spell | duration (967), range (967), time (967), hasVerbalComponent (953), hasSomaticComponent (913), keywords (894), hasMaterialComponent (790), materialComponent (781), sourceUrl (2) |
| Weapon | category (95), damage (95), proficiency (95), slot (95), range (55), reload (16), versatile (15) |
| Armor | armor (27), armorClass (27), category (27), proficiency (27), slot (27), stealth (15), strength (6), type (2) |
| Item | category (871), stackable (479), keywords (347), valuable (262), type (198), slot (153), proficiency (87), inventory-hidden (54), cost (32), weight (29), container (21) |
| MagicItem | category (1801), type (1799), keywords (1126), slot (750), weapon (291), enhancement (257), stackable (204), name-format (178), armor (155), cursed (12), rarity (11), charges (5), range (4), stash (3), equippable (2), stealth (2), proficiency (1), strength (1), supports (1) |
| Monster | alignment (148), languages (148), size (148), speed (148), type (148), actions (146), senses (120), traits (109), skills (90), proficiency (61), immunities (16), conditionImmunities (15), resistances (15), hp (13), saves (12), challenge (11), reactions (11), ac (9), condition immunities (3), damage immunities (3), vulnerabilities (3), damage resistances (1) |

Left unread:

- element of a type that is not read: 5616
- element without a name or a book: 35
- pack weight that is the same for every pack of its book (filler): 7

Never opened (folders and lists of the source that hold things we did not look at):

- folder unearthed-arcana: 92

### Aurora elements: why entries did not match

| type | entries | reason |
| --- | --- | --- |
| Subclass | 2 | no name of ours like it |
| Race | 15 | two or more of our entities have the name (two books print it) and the source's book does not decide |
| Race | 9 | no name of ours like it |
| Race | 4 | we have the name under another type |
| Race | 3 | the words of a name we have, in another order |
| Subrace | 12 | no name of ours like it |
| Subrace | 4 | two or more of our entities have the name (two books print it) and the source's book does not decide |
| Subrace | 4 | we have the name under another type |
| Subrace | 2 | singular or plural of a name we have |
| Background | 42 | no name of ours like it |
| Background | 1 | we have the name under another type |
| Feat | 17 | no name of ours like it |
| Feat | 2 | we have the name only in the other edition |
| Spell | 44 | two or more of our entities have the name (two books print it) and the source's book does not decide |
| Spell | 22 | no name of ours like it |
| Spell | 3 | we have the name only in the other edition |
| Spell | 2 | we have the name under another type |
| Weapon | 5 | we have the name only in the other edition |
| Weapon | 4 | no name of ours like it |
| Armor | 7 | we have the name only in the other edition |
| Item | 332 | no name of ours like it |
| Item | 84 | we have the name only in the other edition |
| Item | 30 | we have the name under another type |
| Item | 2 | singular or plural of a name we have |
| MagicItem | 901 | no name of ours like it |
| MagicItem | 56 | we have the name under another type |
| MagicItem | 51 | a +N variant of something we have |
| MagicItem | 15 | we have the name only in the other edition |
| MagicItem | 1 | singular or plural of a name we have |
| MagicItem | 1 | two or more of our entities have the name (two books print it) and the source's book does not decide |
| Monster | 20 | no name of ours like it |

### Aurora elements: unmatched

We have no entity of this name, type and edition.

- **Subclass** (2): Circle of the Dreams; Lunar Sorcery
- **Race** (16): Astral Elf; Autognome; Dragonborn (Chromatic); Dragonborn (Gem); Dragonborn (Metallic); Giff; Goblin (Dankwood); Grung; Hadozee; Kender; Leonin; Locathah; Plasmoid; Thri-Kreen; Verdan; Yuan-Ti Pureblood
- **Subrace** (18): Air Genasi; Dark Elf; Earth Genasi; Feral Tiefling; Fire Genasi; Ghostwise Halfling; Lightfoot Halfling; Stout Halfling; Tiefling (Asmodeus); Tiefling (Baalzebub); Tiefling (Dispater); Tiefling (Fierna); Tiefling (Glasya); Tiefling (Levistus); Tiefling (Mammon); Tiefling (Mephistopheles); Tiefling (Zariel); Water Genasi
- **Background** (42): Anthropologist; Archaeologist; Astral Drifter; Athlete; Black Fist Double Agent; Caravan Specialist; Celebrity Adventurer’s Scion; Cormanthor Refugee; Custom Background; Dragon Casualty; Earthspur Miner; Faceless; Failed Merchant; Feylost; Fisher; Gambler; Gate Urchin; Gate Warden; Harborfolk; Hillsfar Merchant; Hillsfar Smuggler; Iron Route Bandit; Knight of Solamnia; Mage of High Sorcery; Marine; Mulmaster Aristocrat; Phlan Insurgent; Phlan Refugee; Plaintiff; Planar Philosopher; Rewarded; Rival Intern; Ruined; Secret Identity; Shade Fanatic; Shipwright; Smuggler; Stojanow Prisoner; Ticklebelly Nomad; Trade Sheriff; Wildspacer; Witchlight Hand
- **Background [2024]** (1): Custom Background
- **Feat** (17): Adept of the Black Robes; Adept of the Red Robes; Adept of the White Robes; Agent of Order; Baleful Scion; Cartomancer; Cohort of Chaos; Divinely Favored; Initiate of High Sorcery; Knight of the Crown; Knight of the Rose; Knight of the Sword; Outlands Envoy; Planar Wanderer; Righteous Heritor; Scion of the Outer Planes; Squire of Solamnia
- **Feat [2024]** (2): Blessed Warrior; Druidic Warrior
- **Spell** (23): Air Bubble; Antagonize; Create Magen; Create Spelljamming Helm; Diminishing Repose; Distort Value; Fast Friends; Flock of Familiars; Frost Fingers; Galder’s Speedy Courier; Galder’s Tower; Gate Seal; Gift of Gab; Incite Greed; Jim’s Glowing Coin; Jim’s Magic Missile; Mass Aquatic Transposition; Motivational Speech; Spirit of Death; Spray of Cards; Summon Elemental; Tasha’s Mind Whip; Warp Sense
- **Spell [2024]** (4): Locate Object; Sorcerous Burst; Sunbeam; Tasha’s Hideous Laughter
- **Weapon** (1): Hoopak
- **Weapon [2024]** (8): Antimatter Rifle; Automatic Rifle; Hunting Rifle; Laser Pistol; Laser Rifle; Revolver; Semiautomatic Pistol; Shotgun
- **Armor [2024]** (7): Half Plate; Hide; Leather; Padded; Plate; Splint; Studded Leather
- **Item** (264): Adamantine Bar; Adjustable Stilts; Airship; Alchemist Flask; Amphora; Antigravity Belt; Arrow; Assassin’s Blood; Axe Beak; Azorius Senate Guild Insignia; Backpack Parachute; Barbarian, LV03: Primal Knowledge; Barbarian, LV07: Instinctive Pounce; Bard, LV01: Additional Bard Spells; Bard, LV02: Magical Inspiration; Bard, LV04: Bardic Versatility; Barking Box; Basic Fishing Equipment; Battle Balloon; Bejeweled Drinking Horn; Biza's Breath; Black Ghost Orchid Seed; Black Velvet Mask; Blessing of Bloody Might; Blessing of Lonely Genius; Blessing of Unearned Riches; Blowgun Needle; Boilerdrak; Bombard; Bonus Feats; Boros Legion Guild Insignia; Bottle Stopper Cork; Box of Animal Figurines; Brass Mug; Bronze Discus; Bullet; Burnt Othur Fumes; Carrion Crawler Mucus; Chalk; Charm of Balance; Charm of Euryale; Charm of Many Things; Charm of Ruin; Charm of the Comet; Charm of the Creeping Hand; Charm of the Donjon; Charm of the Eldritch Eye; Charm of the Fates; Charm of the Flames; Charm of the Fool; Charm of the Gem; Charm of the Jester; Charm of the Key; Charm of the Knight; Charm of the Moon; Charm of the Puzzle; Charm of the Rogue; Charm of the Sage; Charm of the Skull; Charm of the Star; Charm of the Sun; Charm of the Talons; Charm of the Throne; Charm of the Void; Child's Sarcophagus; Cleric, LV01: Additional Cleric Spells; Cleric, LV02: Harness Divine Power; Cleric, LV04: Cantrip Versatility; Cleric, LV08: Blessed Strikes; Clothing, Cold Weather; Companion Selection; Copper Chalice; Copper Tankard; Crampons; Crossbow Bolt; Cult of Rakdos Guild Insignia; Cuthras Silver Vineyard Premium Red Wine; Damselfly Ship; Decorative Pearl Bead; Decorative Rapier; Dogsled; Donkey; Drow Poison; Druid, LV01: Additional Druid Spells; Druid, LV02: Wild Companion; Druid, LV04: Cantrip Versatility; Dyolet Fruit; Eberron Dragonshard; Echoing Soul; Electrum 50-Zib Coin; Electrum Dagger; Electrum Pendant; Embroidered Glove Set; Embroidered Handkerchief; Engraved Bone Dice; Errenath Family Private Wish Red Wine; Essence of Ether; Eye Patch; Familiar Selection; Fargab; Feat Unlocker; Fighter, LV04: Martial Versatility; Fine Gold Chain Set; Flying Fish Ship; Funerary Mask, Clay; Funerary Mask, Gold; Gathered Whispers; Gilded Scroll Case; Gnomeflinger; Gold 5-Zib Coin; Gold Bird Cage; Gold Bracelet; Gold Circlet; Gold Cup; Gold Dragon Comb; Gold Idol; Gold Jewelry Box; Gold Locket; Gold Ring; Gold Statuette; Gold Whirlpool Ring; Golgari Swarm Guild Insignia; Grenade, Concussion; Grenade, Sleep; Gruul Clans Guild Insignia; Hammerhead Ship; Harp of Exotic Wood; House Dimir Guild Insignia; Intricate Crystal Rod; Ivana's Whisper; Ivory Statuette; Izzet League Guild Insignia; Jade Game Board; Jade Storm Giant Statuette; Khyber Dragonshard; Lamprey Ship; Leather Ball; Lionett Vineyard Purple Cinder Red Wine; Living Shadow; Living Ship; Lycanthropy; Malice; Masterpiece Painting; Matchless Pipe; Mechanical Beholder; Midnight Tears; Miniature Netherese Skycoach; Mist Walker; Monk, LV02: Dedicated Weapon; Monk, LV03: Ki-Fueled Attack; Monk, LV04: Quickened Healing; Monk, LV05: Focused Aim; Monster Hunter’s Pack; Mule; Mummy's Golden Mask; Narycrash; Nautiloid; Needler Pistol; Nightspider; Nimblewright Detector; Obsidian Statuette; Oil of Taggit; Orestes’s Amulet; Orestes’s Armband; Orestes’s Clasp; Orzhov Syndicate Guild Insignia; Ostraka; Oveso Family Dark Red; Paladin, LV02: Additional Paladin Spells; Paladin, LV03: Harness Divine Power; Paladin, LV04: Martial Versatility; Pale Tincture; Paralysis Pistol; Pearl Necklace; Platinum Bracelet; Poison, Basic (vial); Powered Armor; Pride Silk (1 square yard); Pride Silk Outfit; Purple Worm Poison; Ranger, LV01: Deft Explorer; Ranger, LV01: Favored Foe; Ranger, LV02: Additional Ranger Spells; Ranger, LV02: Spellcasting Focus; Ranger, LV03: Primal Awareness; Ranger, LV03: Primal Companion; Ranger, LV04: Martial Versatility; Ranger, LV10: Nature's Veil; Robot Controller; Rogue, LV03: Steady Aim; Rustlecall’s Evening Dream Plum Wine; Scorpion Ship; Second Skin; Selesnya Conclave Guild Insignia; Serpent Venom; Sheriff’s Insignia; Shrike Ship; Siberys Dragonshard; Signet Ring, House Cannith; Signet Ring, House Deneith; Signet Ring, House Ghallanda; Signet Ring, House Jorasco; Signet Ring, House Kundarak; Signet Ring, House Lyrandar; Signet Ring, House Medani; Signet Ring, House Orien; Signet Ring, House Phiarlan; Signet Ring, House Sivis; Signet Ring, House Tharashk; Signet Ring, House Thuranni; Signet Ring, House Vadalis; Silk Robe; Silk and Velvet Mantle; Silver Burial Mask; Silver Chalice; Silver Necklace; Silver-Plated Longsword; Simic Combine Guild Insignia; Sled Dog; Sling Bullet; Sling Bullets of Althemone; Small Mirror; Snowshoes; Solvia Groves Diamond Plum Wine; Solvia Groves Sunset White Wine; Sorcerer, LV01: Additional Sorcerer Spells; Sorcerer, LV04: Sorcerous Versatility; Sorcerer, LV05: Magical Guidance; Space Galleon; Spider-Shaped Brooch; Squid Ship; Star Map; Star Moth; Stassman’s Thistle Branch Dark Blood Red Wine; Stassman’s Truscan Sunrise White Wine; String (10 feet); Symbiotic Being; Talisman; Tangler Grenade; The Incantations of Iriolarthas; Tome of Strahd; Torpor; Touch of Death; Truth Serum; Turquoise Stone; Turtle Ship; Tyrant Ship; Undamaged Remorhaz Egg; Venatrix; Vial of Frigid Woe; Vial of Quicksilver; Vial of Stardust; Wagner & Waltz Emerald Embrace Green Wine; Warlock, LV01: Additional Warlock Spells; Warlock, LV04: Eldritch Versatility; Wasp Ship; Watchers; Well-Made Tapestry; Whistle-Stick; White Ghost Orchid Seed; Wizard, LV01: Additional Wizard Spells; Wizard, LV03: Cantrip Formulas; Wooden Stake; Wyvern Poison
- **Item [2024]** (177): Alexandrite; Amber; Amethyst; Aquamarine; Assassin’s Blood; Azurite; Background Equipment Pack (Acolyte); Background Equipment Pack (Artisan); Background Equipment Pack (Charlatan); Background Equipment Pack (Criminal); Background Equipment Pack (Entertainer); Background Equipment Pack (Farmer); Background Equipment Pack (Guard); Background Equipment Pack (Guide); Background Equipment Pack (Hermit); Background Equipment Pack (Merchant); Background Equipment Pack (Noble); Background Equipment Pack (Sage); Background Equipment Pack (Sailor); Background Equipment Pack (Scribe); Background Equipment Pack (Soldier); Background Equipment Pack (Wayfarer); Banded Agate; Barding; Bejeweled Gold Bracelet; Bejeweled Ivory Drinking Horn; Black Opal; Black Pearl; Black Sapphire; Black Velvet Mask; Bloodstone; Blue Quartz; Blue Sapphire; Blue Spinel; Bottle Stopper Cork; Box of Turquoise Animal Figurines; Brass Mug with Jade Inlay; Bronze Crown; Bullets, Sling; Bundle of Sheet Music; Burnt Othur Fumes; Canvas; Carnelian; Carrion Crawler Mucus; Carved Bone Statuette; Carved Ivory Statuette; Carved Wooden Harp with Ivory Inlay and Zircon Gems; Ceremonial Gold Armor; Chalcedony; Chicken; Chrysoberyl; Chrysoprase; Cinnamon; Citrine; Class Equipment Pack (Barbarian); Class Equipment Pack (Bard); Class Equipment Pack (Cleric); Class Equipment Pack (Druid); Class Equipment Pack (Fighter, Option A); Class Equipment Pack (Fighter, Option B); Class Equipment Pack (Monk); Class Equipment Pack (Paladin); Class Equipment Pack (Ranger); Class Equipment Pack (Rogue); Class Equipment Pack (Sorcerer); Class Equipment Pack (Warlock); Class Equipment Pack (Wizard); Cloth-of-gold Vestments; Cloves; Copper; Copper Chalice; Coral; Cotton Cloth; Cow; Diamond; Electrum Casted Dragonborn Skull; Embroidered Glove Set; Embroidered Silk Handkerchief; Embroidered Silk and Velvet Mantle; Emerald; Energy Cell; Essence of Ether; Eye Agate; Feat Unlocker; Fine Gold Chain Set; Fire Opal; Flour; Garnet; Ginger; Goat; Gold; Gold Bar (5-pound); Gold Bird Cage; Gold Bracelet; Gold Circlet; Gold Comb; Gold Cup; Gold Idol; Gold Jewelry Box; Gold Locket; Gold Music Box; Gold Nesting Dolls; Gold Ring; Gold Statuette; Handheld Mirror; Hematite; Iron; Jacinth; Jade; Jade Game Board; Jasper; Jet; Jeweled Anklet; Jeweled Eye Patch; Lapis Lazuli; Linen; Lolth’s Sting; Malachite; Malice; Midnight Tears; Moonstone; Moss Agate; Obsidian; Obsidian Statuette; Oil of Taggit; Old Masterpiece Painting; Onyx; Opal; Ox; Painted Gold War Mask; Pair of Engraved Bone Dice; Pale Tincture; Pearl; Pearl Necklace; Pepper; Peridot; Pig; Platinum; Platinum Bracelet; Playing Cards Set; Potion of Healing; Purple Worm Poison; Quartz; Rhodochrosite; Ruby; Saffron; Salt; Sardonyx; Serpent Venom; Sheep; Silk; Silk Vestments with Gold Embroidery; Silver; Silver Bar (2-pound); Silver Bar (5-pound); Silver Chalice; Silver Ewer; Silver Necklace with a Gemstone Pendant; Silver and Gold Brooch; Spell Scroll, Cantrip; Spell Scroll, Level 1; Spinel; Star Map; Star Rose Quartz; Star Ruby; Star Sapphire; Tiger Eye; Topaz; Torpor; Tourmaline; Truth Serum; Turquoise; Well-Made Tapestry; Wheat; Wyvern Poison; Yellow Sapphire; Zircon
- **MagicItem** (779): Abracadabrus; Absorbing Tattoo, Acid; Absorbing Tattoo, Cold; Absorbing Tattoo, Fire; Absorbing Tattoo, Force; Absorbing Tattoo, Lightning; Absorbing Tattoo, Necrotic; Absorbing Tattoo, Poison; Absorbing Tattoo, Psychic; Absorbing Tattoo, Radiant; Absorbing Tattoo, Thunder; Akmon, Hammer of Purphoros; Alchemy Jug (Blue); Alchemy Jug (Orange); All-Purpose Tool, +1; All-Purpose Tool, +2; All-Purpose Tool, +3; Ammunition, +1; Ammunition, +2; Ammunition, +3; Amulet of Protection from Turning; Amulet of the Devout, +1; Amulet of the Devout, +2; Amulet of the Devout, +3; Anstruth Harp; Antimagic Armor; Anvilwrought; Arcane Firearm, Rod; Arcane Firearm, Staff; Arcane Firearm, Wand; Arcane Grimoire, +1; Arcane Grimoire, +2; Arcane Grimoire, +3; Arcane Propulsion Armor; Armor of Fungal Spores; Armor of Magical Strength; Armor of Resistance, Acid; Armor of Resistance, Cold; Armor of Resistance, Fire; Armor of Resistance, Force; Armor of Resistance, Lightning; Armor of Resistance, Necrotic; Armor of Resistance, Poison; Armor of Resistance, Psychic; Armor of Resistance, Radiant; Armor of Resistance, Thunder; Armor of Weightlessness; Armor of the Fallen; Armor, +1; Armor, +2; Armor, +3; Azorius Charm; Azorius Guild Signet; Azorius Keyrune; Azuredge; Badge of the Watch; Bag of Tricks, Gray; Bag of Tricks, Rust; Bag of Tricks, Tan; Balance of Harmony; Baleful Talon; Balloon Pack; Banner of the Krig Rune; Battle Standard of Infernal Power; Belt of Cloud Giant Strength; Belt of Fire Giant Strength; Belt of Frost Giant Strength; Belt of Hill Giant Strength; Belt of Stone Giant Strength; Belt of Storm Giant Strength; Black Crystal Tablet; Black Dragon Mask; Blackstaff; Blade of Avernus; Blade of Broken Mirrors (Awakened); Blade of Broken Mirrors (Dormant); Blade of Broken Mirrors (Exalted); Blast Scepter; Blasted Goggles; Blessing of Dumathoin; Blessing of Farsight; Blessing of Health; Blessing of Magic Resistance; Blessing of Protection; Blessing of Resilience; Blessing of Understanding; Blessing of Valhalla; Blessing of Weapon Enhancement; Blessing of Wound Closure; Blessing of the Solipsistic Mind; Blod Stone; Blood Spear; Bloodrage Greataxe; Bloodseeker Ammunition; Bloodwell Vial, +1; Bloodwell Vial, +2; Bloodwell Vial, +3; Blue Dragon Mask; Bobbing Lily Pad; Boomerang Shield; Boon of Combat Prowess; Boon of Dimensional Travel; Boon of Fate; Boon of Fortitude; Boon of High Magic; Boon of Immortality; Boon of Invincibility; Boon of Irresistible Offense; Boon of Luck; Boon of Magic Resistance; Boon of Peerless Aim; Boon of Perfect Health; Boon of Planar Travel; Boon of Quick Casting; Boon of Recovery; Boon of Resilience; Boon of Skill Proficiency; Boon of Speed; Boon of Spell Mastery; Boon of Spell Recall; Boon of Truesight; Boon of Undetectability; Boon of the Fire Soul; Boon of the Night Spirit; Boon of the Stormborn; Boon of the Unfettered; Boots of the Winding Path; Boros Charm; Boros Guild Signet; Boros Keyrune; Bottled Breath; Bow of Conflagration; Bow of Melodies; Bracelet of Rock Magic; Bracer of Flying Daggers; Bracers of Celerity; Breastplate of Balance; Canaith Mandolin; Cape of Enlargement; Card Sharp's Deck; Cauldron of Plenty; Charm of Air Bubbles; Charm of Animal Conjuring; Charm of Biting Cold; Charm of Bounty; Charm of Cold Resistance; Charm of Darkvision; Charm of Feather Falling; Charm of Heroism; Charm of Instant Tools; Charm of Plant Command; Charm of Restoration; Charm of Snowball Strike; Charm of Vitality; Charm of the Ice Troll; Charm of the Slayer; Charm of the Snow Walker; Charm of the Stumblenoodle; Charm of the Traveler's Haven; Charred Wand of Magic Missiles; Chest of Preserving; Chime of Exile; Chromatic Rose (Black); Chromatic Rose (Blue); Chromatic Rose (Green); Chromatic Rose (Red); Chromatic Rose (White); Chronolometer; Circlet of Human Perfection; Claw of the Wyrm Rune; Claws of the Umber Hulk; Cli Lyre; Clockwork Armor; Conch of Teleportation; Constantori's Portrait; Cracked Driftglobe; Crown of Lies; Crown of Whirling Comets; Crystal Ball of Mind Reading; Crystal Ball of Telepathy; Crystal Ball of True Seeing; Cursed Luckstone; Dagger of Blindsight; Dagger of Guitar Solos; Danoth’s Visor (Awakened); Danoth’s Visor (Dormant); Danoth’s Visor (Exalted); Daoud's Wondrous Lanthorn; Dawnbringer; Deck of Dimensions; Deck of Many More Things; Deck of Miscellany; Deck of Oracles; Deck of Wild Cards; Deck of Wonder; Dekella, Bident of Thassa; Demon Skin; Devastation Orb; Dimensional Loop; Dimir Charm; Dimir Guild Signet; Dimir Keyrune; Dodecahedron of Doom; Donjon's Sundering Sphere; Doss Lute; Draakhorn; Draconic Familiar; Draconic Rebirth; Draconic Senses; Dragon Scale Mail, Black; Dragon Scale Mail, Blue; Dragon Scale Mail, Brass; Dragon Scale Mail, Bronze; Dragon Scale Mail, Copper; Dragon Scale Mail, Gold; Dragon Scale Mail, Green; Dragon Scale Mail, Red; Dragon Scale Mail, Silver; Dragon Scale Mail, White; Dragon Vessel (Ascendant); Dragon Vessel (Slumbering); Dragon Vessel (Stirring); Dragon Vessel (Wakened); Dragon's Wrath Weapon (Ascendant); Dragon's Wrath Weapon (Slumbering); Dragon's Wrath Weapon (Stirring); Dragon's Wrath Weapon (Wakened); Dragon-Touched Focus (Ascendant); Dragon-Touched Focus (Slumbering); Dragon-Touched Focus (Stirring); Dragon-Touched Focus (Wakened); Dragonguard; Dragonhide Belt +1; Dragonhide Belt +2; Dragonhide Belt +3; Dragonstaff of Ahghairon; Dragontooth Dagger; Dried Leech; Drown; Dust of Corrosion; Eagle Whistle; Earring of Message; Echo of Dragonsight; Eldritch Staff; Elemental Essence Shard, Air; Elemental Essence Shard, Earth; Elemental Essence Shard, Fire; Elemental Essence Shard, Water; Elemental Gem, Air; Elemental Gem, Earth; Elemental Gem, Fire; Elemental Gem, Water; Elven Thrower; End Crystal; Ender Pearl; Enhanced Arcane Rod, +1; Enhanced Arcane Rod, +2; Enhanced Arcane Staff, +1; Enhanced Arcane Staff, +2; Enhanced Arcane Wand, +1; Enhanced Arcane Wand, +2; Ephixis, Bow of Nylea; Euryale's Aegis; Experimental Elixir, Boldness; Experimental Elixir, Flight; Experimental Elixir, Healing; Experimental Elixir, Resilience; Experimental Elixir, Swiftness; Experimental Elixir, Transformation; Eye of Vecna; Eyes of Nyx; Fabulist Gem; Falkir’s Helm of Pigheadedness; Fane-Eater; Far Gear; Fate Cutter Shears; Fate Dealer's Deck +1; Fate Dealer's Deck +2; Fate Dealer's Deck +3; Feather of Diatryma Summoning; Feywrought Armor; Figurine of Wondrous Power, Bronze Griffon; Figurine of Wondrous Power, Ebony Fly; Figurine of Wondrous Power, Golden Lions; Figurine of Wondrous Power, Ivory Goats; Figurine of Wondrous Power, Marble Elephant; Figurine of Wondrous Power, Obsidian Steed; Figurine of Wondrous Power, Onyx Dog; Figurine of Wondrous Power, Serpentine Owl; Figurine of Wondrous Power, Silver Raven; Fish Suit; Flayer Slayer; Flying Chariot; Flying Citadel Helm; Fochlucan Bandore; Fool's Blade; Forcebreaker Weapon; Fragment of Abhorrence; Fragment of Attachment; Fragment of Deception; Fragment of Despondence; Fragment of Intransigence; Fragment of Loathing; Fragment of Melancholy; Fragment of Pity; Fragment of Rancor; Frightful Presence; Gauntlets of Flaming Fury; Gavel of the Venn Rune; Glimmering Moonbow; Gloomwrought Armor; Gloves of Soul Catching; Golgari Charm; Golgari Guild Signet; Golgari Keyrune; Grasping Whip; Green Dragon Mask; Grimoire Infinitus (Awakened); Grimoire Infinitus (Dormant); Grimoire Infinitus (Exalted); Grovelthrash (Awakened); Grovelthrash (Dormant); Grovelthrash (Exalted); Gruul Charm; Gruul Guild Signet; Gruul Keyrune; Guardian Arcane Armor; Gulthias Staff; Gurt’s Greataxe; Hammer of Runic Focus; Hammock of Worlds; Hand of Vecna; Hazirawn; Hell Hound Cloak; Hellfire Weapon; Helm of Awareness; Helm of Devil Command; Helm of Disjunction; Helm of Underwater Action; Helm of the Gods; Helm of the Scavenger; Heretic; Heroic Destiny; Hew; Hide of the Feral Guardian (Awakened); Hide of the Feral Guardian (Dormant); Hide of the Feral Guardian (Exalted); Hither-Thither Staff; Hollow One; Holy Symbol of Ravenkind; Hook of Fisher's Delight; Horizon Puzzle Cube; Horn of Beckoning Death; Horn of Valhalla, Brass; Horn of Valhalla, Bronze; Horn of Valhalla, Iron; Horn of Valhalla, Silver; Horn of the Endless Maze; Horned Ring; House of Cards; Icon of Ravenloft; Iconoclast; Iggwilv's Cauldron; Iggwilv’s Horn; Infernal Puzzle Box; Infiltrator Arcane Armor; Infiltrator’s Key (Awakened); Infiltrator’s Key (Dormant); Infiltrator’s Key (Exalted); Ingot of the Skold Rune; Inscrutable; Insignia of Claws; Inspired Cocoa Mug; Ioun Stone, Absorption; Ioun Stone, Agility; Ioun Stone, Awareness; Ioun Stone, Fortitude; Ioun Stone, Greater Absorption; Ioun Stone, Insight; Ioun Stone, Intellect; Ioun Stone, Leadership; Ioun Stone, Mastery; Ioun Stone, Protection; Ioun Stone, Regeneration; Ioun Stone, Reserve; Ioun Stone, Strength; Ioun Stone, Sustenance; Ironfang; Izzet Charm; Izzet Guild Signet; Izzet Keyrune; Jade Serpent Staff Piece; Jester's Mask; Jewel of Three Prayers (Awakened); Jewel of Three Prayers (Dormant); Jewel of Three Prayers (Exalted); Kagonesti Forest Shroud; Khrusor, Spear of Heliod; Knave’s Eye Patch; Korolnor Scepter; Lantern of Tracking; Lash of Shadows (Awakened); Lash of Shadows (Dormant); Lash of Shadows (Exalted); Lesser Hammock of Worlds; Lifelong Companion; Lightbringer; Loadstone; Lord’s Amulet; Lord’s Ensemble; Lord’s Helm; Lord’s Robe; Lost Crown of Besilmer; Lost Sword; Luminous War Pick; Mac-Fuirmidh Cittern; Mace of the Black Crown (Awakened); Mace of the Black Crown (Dormant); Mace of the Black Crown (Exalted); Maddgoth’s Helm; Manual of Clay Golems; Manual of Flesh Golems; Manual of Iron Golems; Manual of Stone Golems; Mask of the Dragon Queen; Mastix, Whip of Erebos; Matalotok; Medal of Muscle; Medal of the Conch; Medal of the Horizonback; Medal of the Maze; Medal of the Meat Pie; Medal of the Wetlands; Medal of the Wit; Mimir; Mind Crystal (Careful); Mind Crystal (Distant); Mind Crystal (Empowered); Mind Crystal (Extended); Mind Crystal (Heightened); Mind Crystal (Quickened); Mind Crystal (Subtle); Mind Flayer Skull; Mind Sharpener; Mind Sharpener Robe; Mindblasting Cap; Mindguard Crown; Mirror of Reflected Pasts; Mirror of the Past; Molten Bronze Skin; Moon Sickle, +1; Moon Sickle, +2; Moon Sickle, +3; Mudslick Tower; Navigation Orb; Nepenthe; Nether Scroll of Azumar; Netherese Ghost Stories; Netherese Ring of Protection; Night Caller; Nightbringer; Nyxborn; Obsidian Flint Dragon Plate; Ollamh Harp; Opal of the Ild Rune; Oracle; Orb of Gonging; Orb of Shielding, Fernian Basalt; Orb of Shielding, Irian Quartz; Orb of Shielding, Kythrian Skarn; Orb of Shielding, Lamannian Flint; Orb of Shielding, Mabaran Obsidian; Orb of Shielding, Risian Shale; Orb of Shielding, Shavarran Chert; Orb of Shielding, Xorian Marble; Orb of the Stein Rune; Orc Stone; Orcsplitter; Orcus Figurine; Orestes’s Clay Burial Mask; Ornithopter of Flying; Orrery of the Wanderer; Orzhov Charm; Orzhov Guild Signet; Orzhov Keyrune; Outer Essense Shard, Chaotic; Outer Essense Shard, Evil; Outer Essense Shard, Good; Outer Essense Shard, Lawful; Paper Bird; Pearl of Undead Detection; Pennant of the Vind Rune; Perfected Guardian Arcane Armor; Perfected Infiltrator Arcane Armor; Pious; Pipe of Remembrance; Piwafwi; Piwafwi of Fire Resistance; Pixie Dust; Plate of Knight's Fellowship; Portal Compass; Potion of Advantage; Potion of Aqueous Form; Potion of Cloud Giant Strength; Potion of Fire Giant Strength; Potion of Frost Giant Strength; Potion of Giant Size; Potion of Greater Healing; Potion of Hill Giant Strength; Potion of Mind Control, Beast; Potion of Mind Control, Humanoid; Potion of Mind Control, Monster; Potion of Polychromy; Potion of Psionic Fortitude; Potion of Resistance, Acid; Potion of Resistance, Cold; Potion of Resistance, Fire; Potion of Resistance, Force; Potion of Resistance, Lightning; Potion of Resistance, Necrotic; Potion of Resistance, Poison; Potion of Resistance, Psychic; Potion of Resistance, Radiant; Potion of Resistance, Thunder; Potion of Stone Giant Strength; Potion of Storm Giant Strength; Potion of Superior Healing; Potion of Supreme Healing; Prehistoric Figurine of Wondrous Power (Carnelian Triceratops); Prehistoric Figurine of Wondrous Power (Jasper Tyrannosaurus Rex); Prehistoric Figurine of Wondrous Power (Kyanite Pteranodon); Prehistoric Figurine of Wondrous Power (Pyrite Plesiosaurus); Pressure Capsule; Professor Orb; Professor Skant; Propeller Helm; Psi Crystal; Psionic Reach; Pyxis of Pandemonium; Quadrix Primer; Radiance; Radiant Weapon; Rakdos Charm; Rakdos Guild Signet; Rakdos Keyrune; Red Dragon Mask; Red Wizard Blade; Repeating Shot; Repulsion Shield; Returning Weapon; Rhythm-Maker’s Drum, +1; Rhythm-Maker’s Drum, +2; Rhythm-Maker’s Drum, +3; Ring of Air Elemental Command; Ring of Earth Elemental Command; Ring of Fire Elemental Command; Ring of Puzzler's Wit; Ring of Red Fury; Ring of Resistance, Acid; Ring of Resistance, Cold; Ring of Resistance, Fire; Ring of Resistance, Force; Ring of Resistance, Lightning; Ring of Resistance, Necrotic; Ring of Resistance, Poison; Ring of Resistance, Psychic; Ring of Resistance, Radiant; Ring of Resistance, Thunder; Ring of Truth Telling; Ring of Water Elemental Command; Ring of the Orator; Robe of Serpents; Robe of Summer; Rod of Hellish Flames; Rod of Seven Parts; Rod of Seven Parts (Fifth Piece); Rod of Seven Parts (First Piece); Rod of Seven Parts (Fourth Piece); Rod of Seven Parts (Second Piece); Rod of Seven Parts (Seventh Piece); Rod of Seven Parts (Sixth Piece); Rod of Seven Parts (Third Piece); Rod of the Pact Keeper, +1; Rod of the Pact Keeper, +2; Rod of the Pact Keeper, +3; Rod of the Vonindod; Rogue's Mantle; Rotor of Return; Ruidium Armor; Ruidium Shield; Ruidium Weapon; Ruinous Flail; Ruin’s Wake (Awakened); Ruin’s Wake (Dormant); Ruin’s Wake (Exalted); Sage's Signet (Bear); Sage's Signet (Hart); Sage's Signet (Lion); Sage's Signet (Serpent); Sage's Signet (Songbird); Sage's Signet (Wolf); Saint Markovia’s Thighbone; Scaled Ornament (Ascendant); Scaled Ornament (Slumbering); Scaled Ornament (Stirring); Scaled Ornament (Wakened); Scaled Toughness; Scissors of Shadow Snipping; Scroll of Protection, Aberrations; Scroll of Protection, Beasts; Scroll of Protection, Celestials; Scroll of Protection, Elementals; Scroll of Protection, Fey; Scroll of Protection, Fiends; Scroll of Protection, Plants; Scroll of Protection, Undead; Scroll of Tarrasque Summoning; Scroll of the Comet; Seeker Dart; Sekolahian Worshiping Statuette; Selesnya Charm; Selesnya Guild Signet; Selesnya Keyrune; Sensory Stone; Serpent Scale Armor; Serpent's Fang; Shard Solitaire (Black Sapphire); Shard Solitaire (Diamond); Shard Solitaire (Jacinth); Shard Solitaire (Rainbow Pearl); Shard Solitaire (Ruby); Shard of Xeluan; Shard of the Ise Rune; Shatterspike; Shield Guardian Amulet; Shield of the Hidden Lord; Shield of the Silver Dragon; Shield of the Tortoise; Shield of the Uven Rune; Shield, +1; Shield, +2; Shield, +3; Shrieking Greaves; Silken Spite (Awakened); Silken Spite (Dormant); Silken Spite (Exalted); Simic Charm; Simic Guild Signet; Simic Keyrune; Siren Song Lyre; Skull Helm; Sling of Giant Felling; Smokepowder; Snicker-Snack; Soul Coin; Spear of Backbiting; Spell Gem, Amber; Spell Gem, Bloodstone; Spell Gem, Diamond; Spell Gem, Jade; Spell Gem, Lapis Lazuli; Spell Gem, Obsidian; Spell Gem, Quartz; Spell Gem, Ruby; Spell Gem, Star Ruby; Spell Gem, Topaz; Spell Scroll, 1st Level; Spell Scroll, 2nd Level; Spell Scroll, 3rd Level; Spell Scroll, 4th Level; Spell Scroll, 5th Level; Spell Scroll, 6th Level; Spell Scroll, 7th Level; Spell Scroll, 8th Level; Spell Scroll, 9th Level; Spell Scroll, Cantrip; Spell-Refueling Ring; Spelljamming Helm; Spellwrought Tattoo (1st-level); Spellwrought Tattoo (2nd-level); Spellwrought Tattoo (3rd-level); Spellwrought Tattoo (4th-level); Spellwrought Tattoo (5th-level); Spellwrought Tattoo (Cantrip); Spider Staff; Spindle of Fate; Staff of Defense; Staff of Fate; Staff of Ruling; Starshot Crossbow; Statuette of Augury; Steel; Stone of Golorr; Stone of Good Luck; Stone of Ill Luck; Stonemaker War Pick; Stonespeaker Crystal; Stonky's Ring; Storm Boomerang; Stormgirdle (Awakened); Stormgirdle (Dormant); Stormgirdle (Exalted); Sun Staff; Sunsword; Sword of Zariel; Sword of the Planes; Tablet of Reawakening; Talarith; Tasha’s Creeping Keelboat; Tearulai; Teleportation Tablet; Teleporter Ring; Telescopic Transporter; The Bloody End (Awakened); The Bloody End (Dormant); The Bloody End (Exalted); The Codicil of White; Thermal Cube; Tidecaller Trident; Timepiece of Travel; Tinderstrike; Tongue of the Dragon; Transmuter’s Stone, Acid Resistance; Transmuter’s Stone, Cold Resistance; Transmuter’s Stone, Darkvision; Transmuter’s Stone, Fire Resistance; Transmuter’s Stone, Lightning Resistance; Transmuter’s Stone, Saving Throw; Transmuter’s Stone, Speed; Transmuter’s Stone, Thunder Resistance; Treebane; Two-Birds Sling; Unscarred; Vanrak’s Mithral Shirt; Verminshroud (Awakened); Verminshroud (Dormant); Verminshroud (Exalted); Vlagomir's Spark; Vlagomir's Spark, Strength 19; Vlagomir's Spark, Strength 20; Vlagomir's Spark, Strength 21; Voidwalker Armor; Wand of Entangle; Wand of Viscid Globs; Wand of Winter; Wand of the War Mage +1; Wand of the War Mage +2; Wand of the War Mage +3; Warrior's Passkey; Watchful Helm; Way of the Dragon; Waythe; Weapon of Nyx; Weapon of Throne's Command; Weapon, +1; Weapon, +2; Weapon, +3; Weird Tank; Wheel of Stars; White Dragon Mask; Wildspace Orrery; Will of the Talon (Awakened); Will of the Talon (Dormant); Will of the Talon (Exalted); Windvane; Winged Ammunition; Wingwear; Witchlight Vane; Witchlight Watch; Woodcutter's Axe; Wraps of Unarmed Prowess +1; Wraps of Unarmed Prowess +2; Wraps of Unarmed Prowess +3; Wreath of the Prism (Awakened); Wreath of the Prism (Dormant); Wreath of the Prism (Exalted); Wyllow’s Staff of Flowers; Wyrmskull Throne; Ythryn Mythallar
- **MagicItem [2024]** (238): Adamantine Ammunition; Ammunition of Aberration Slaying; Ammunition of Beast Slaying; Ammunition of Celestial Slaying; Ammunition of Construct Slaying; Ammunition of Dragon Slaying; Ammunition of Elemental Slaying; Ammunition of Fey Slaying; Ammunition of Fiend Slaying; Ammunition of Giant Slaying; Ammunition of Humanoid Slaying; Ammunition of Monstrosity Slaying; Ammunition of Ooze Slaying; Ammunition of Plant Slaying; Ammunition of Undead Slaying; Ammunition, +1; Ammunition, +2; Ammunition, +3; Arcane Study Charm; Armor of Resistance (Acid); Armor of Resistance (Cold); Armor of Resistance (Fire); Armor of Resistance (Force); Armor of Resistance (Lightning); Armor of Resistance (Necrotic); Armor of Resistance (Poison); Armor of Resistance (Psychic); Armor of Resistance (Radiant); Armor of Resistance (Thunder); Armor of Vulnerability (Bludgeoning); Armor of Vulnerability (Piercing); Armor of Vulnerability (Slashing); Armor, +1; Armor, +2; Armor, +3; Bag of Tricks (Gray); Bag of Tricks (Rust); Bag of Tricks (Tan); Belt of Giant Strength (Cloud); Belt of Giant Strength (Fire); Belt of Giant Strength (Frost); Belt of Giant Strength (Hill); Belt of Giant Strength (Stone); Belt of Giant Strength (Storm); Blessing of Health; Blessing of Magic Resistance; Blessing of Protection; Blessing of Understanding; Blessing of Valhalla; Blessing of Weapon Enhancement; Blessing of Wound Closure; Charm of Animal Conjuring; Charm of Darkvision; Charm of Feather Falling; Charm of Heroism; Charm of Restoration; Charm of Vitality; Charm of the Slayer; Dancing Sword; Dragon Scale Mail (Black); Dragon Scale Mail (Blue); Dragon Scale Mail (Brass); Dragon Scale Mail (Bronze); Dragon Scale Mail (Copper); Dragon Scale Mail (Gold); Dragon Scale Mail (Green); Dragon Scale Mail (Red); Dragon Scale Mail (Silver); Dragon Scale Mail (White); Dwarven Half Plate; Efreeti Chain Mail; Efreeti Chain Shirt; Elemental Gem (Blue Sapphire); Elemental Gem (Emerald); Elemental Gem (Red Corundum); Elemental Gem (Yellow Diamond); Elven Chain Mail; Elven Chain Shirt; Enspelled Armor (Cantrip); Enspelled Armor (Level 1); Enspelled Armor (Level 2); Enspelled Armor (Level 3); Enspelled Armor (Level 4); Enspelled Armor (Level 5); Enspelled Armor (Level 6); Enspelled Armor (Level 7); Enspelled Armor (Level 8); Enspelled Staff (Cantrip); Enspelled Staff (Level 1); Enspelled Staff (Level 2); Enspelled Staff (Level 3); Enspelled Staff (Level 4); Enspelled Staff (Level 5); Enspelled Staff (Level 6); Enspelled Staff (Level 7); Enspelled Staff (Level 8); Enspelled Weapon (Cantrip); Enspelled Weapon (Level 1); Enspelled Weapon (Level 2); Enspelled Weapon (Level 3); Enspelled Weapon (Level 4); Enspelled Weapon (Level 5); Enspelled Weapon (Level 6); Enspelled Weapon (Level 7); Enspelled Weapon (Level 8); Eye of Vecna; Figurine of Wondrous Power (Bronze Griffon); Figurine of Wondrous Power (Ebony Fly); Figurine of Wondrous Power (Golden Lions); Figurine of Wondrous Power (Ivory Goats); Figurine of Wondrous Power (Marble Elephant); Figurine of Wondrous Power (Obsidian Steed); Figurine of Wondrous Power (Onyx Dog); Figurine of Wondrous Power (Serpentine Owl); Figurine of Wondrous Power (Silver Raven); Half Plate Armor of Etherealness; Hand of Vecna; Horn of Valhalla (Brass); Horn of Valhalla (Bronze); Horn of Valhalla (Iron); Horn of Valhalla (Silver); Instrument of the Bards (Anstruth Harp); Instrument of the Bards (Canaith Mandolin); Instrument of the Bards (Cli Lyre); Instrument of the Bards (Doss Lute); Instrument of the Bards (Fochlucan Bandore); Instrument of the Bards (Mac-Fuirmidh Cittern); Instrument of the Bards (Ollamh Harp); Ioun Stone (Absorption); Ioun Stone (Agility); Ioun Stone (Awareness); Ioun Stone (Fortitude); Ioun Stone (Greater Absorption); Ioun Stone (Insight); Ioun Stone (Intellect); Ioun Stone (Leadership); Ioun Stone (Mastery); Ioun Stone (Protection); Ioun Stone (Regeneration); Ioun Stone (Reserve); Ioun Stone (Strength); Ioun Stone (Sustenance); Manual of Clay Golems; Manual of Flesh Golems; Manual of Iron Golems; Manual of Stone Golems; Moonblade; Observatory Charm; Potion of Cloud Giant Strength; Potion of Fire Giant Strength; Potion of Frost Giant Strength; Potion of Greater Healing; Potion of Healing; Potion of Hill Giant Strength; Potion of Resistance (Acid); Potion of Resistance (Cold); Potion of Resistance (Fire); Potion of Resistance (Force); Potion of Resistance (Lightning); Potion of Resistance (Necrotic); Potion of Resistance (Poison); Potion of Resistance (Psychic); Potion of Resistance (Radiant); Potion of Resistance (Thunder); Potion of Stone Giant Strength; Potion of Storm Giant Strength; Potion of Superior Healing; Potion of Supreme Healing; Quaal’s Feather Token (Anchor); Quaal’s Feather Token (Bird); Quaal’s Feather Token (Fan); Quaal’s Feather Token (Swan Boat); Quaal’s Feather Token (Tree); Quaal’s Feather Token (Whip); Reliquary Charm; Ring of Elemental Command (Air); Ring of Elemental Command (Earth); Ring of Elemental Command (Fire); Ring of Elemental Command (Water); Ring of Resistance (Acid); Ring of Resistance (Cold); Ring of Resistance (Fire); Ring of Resistance (Force); Ring of Resistance (Lightning); Ring of Resistance (Necrotic); Ring of Resistance (Poison); Ring of Resistance (Psychic); Ring of Resistance (Radiant); Ring of Resistance (Thunder); Rod of the Pact Keeper (+1); Rod of the Pact Keeper (+2); Rod of the Pact Keeper (+3); Sanctuary Charm; Sanctum Charm; Scroll of Protection (Aberrations); Scroll of Protection (Beasts); Scroll of Protection (Celestials); Scroll of Protection (Constructs); Scroll of Protection (Dragons); Scroll of Protection (Elementals); Scroll of Protection (Fey); Scroll of Protection (Fiends); Scroll of Protection (Giants); Scroll of Protection (Humanoids); Scroll of Protection (Monstrosities); Scroll of Protection (Oozes); Scroll of Protection (Plants); Scroll of Protection (Undead); Scroll of Titan Summoning (Animal Lord); Scroll of Titan Summoning (Blob of Annihilation); Scroll of Titan Summoning (Colossus); Scroll of Titan Summoning (Elemental Cataclysm); Scroll of Titan Summoning (Empyrean); Scroll of Titan Summoning (Kraken); Scroll of Titan Summoning (Tarrasque); Shield (+1); Shield (+2); Shield (+3); Spell Scroll (Cantrip); Spell Scroll (Level 1); Spell Scroll (Level 2); Spell Scroll (Level 3); Spell Scroll (Level 4); Spell Scroll (Level 5); Spell Scroll (Level 6); Spell Scroll (Level 7); Spell Scroll (Level 8); Spell Scroll (Level 9); Stone of Good Luck; Wand of the War Mage +1; Wand of the War Mage +2; Wand of the War Mage +3; Weapon, +1; Weapon, +2; Weapon, +3; Wraps of Unarmed Power, +1; Wraps of Unarmed Power, +2; Wraps of Unarmed Power, +3
- **Monster** (20): Abyssal Chicken; Arctic Stink Squirrel; Birdsquirrel; Boontu Monkey; Chwinga Astronaut; Chwinga Squidling; Cranium Rat Squeaker; Gelatinous Ice Cube; Giant Rat (Diseased); Harrow Hawk; Jammer Leech; Puppeteer Parasite; Snowy Owlbear Cub; Space Guppy; Space Hamster; Space Mollymawk; Space Swine; Sunfly; Vargouille Reflection; Wolf of the Overworld

### Aurora elements: ambiguous

We have several and nothing says which.

- **Race** (14): Aarakocra; Aasimar; Bugbear; Firbolg; Genasi; Goblin; Goliath; Hobgoblin; Kenku; Kobold; Lizardfolk; Orc; Tabaxi; Tortle
- **Subrace** (4): Air Genasi; Earth Genasi; Fire Genasi; Water Genasi
- **Spell** (43): Abi-Dalzim’s Horrid Wilting; Absorb Elements; Aganazzar’s Scorcher; Beast Bond; Bones of the Earth; Catapult; Control Flames; Control Winds; Create Bonfire; Dust Devil; Earth Tremor; Earthbind; Elemental Bane; Erupting Earth; Flame Arrows; Frostbite; Gust; Ice Knife; Immolation; Investiture of Flame; Investiture of Ice; Investiture of Stone; Investiture of Wind; Maelstrom; Magic Stone; Maximilian’s Earthen Grasp; Melf’s Minute Meteors; Mold Earth; Primordial Ward; Pyrotechnics; Shape Water; Skywrite; Snilloc’s Snowball Swarm; Storm Sphere; Thunderclap; Tidal Wave; Transmute Rock; Vitriolic Sphere; Wall of Sand; Wall of Water; Warding Wind; Watery Sphere; Whirlwind
- **MagicItem** (1): Infernal Tack

## MPMB imports (safety-orange)

Licence: no licence stated; facts only.

### MPMB imports (safety-orange): matching

A matched entry counts under our type, the others under the source's.

| type | matched | unmatched | ambiguous |
| --- | --- | --- | --- |
| Class | 1 | 7 | 0 |
| Spell | 236 | 49 | 0 |
| Weapon | 11 | 39 | 0 |
| Item | 13 | 22 | 0 |
| MagicItem | 320 | 355 | 0 |
| Monster | 45 | 45 | 2 |

### MPMB imports (safety-orange): fields

| type | field | same | added | differs | of those, our book prints ours | elsewhere | removed | samples added | samples differing |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| MagicItem | weight | 109 | 39 | 2 | 0 | 0 | 0 | Amulet of the Devout = 1; Arcane Grimoire = 3; Cauldron of Rebirth [2024] = 10 | Rope of Mending: ours 5, theirs 10; Veteran's Cane: ours 3, theirs 4 |
| Monster | cr | 43 | 1 | 1 | 1 | 0 | 0 | Tiny Servant = 0 | Stench Kow: ours 1/2, theirs 1/4 (our book prints it so) |
| Item | rarity | 0 | 1 | 0 | 0 | 0 | 0 | Dynamite Stick [2024] = rare | - |
| MagicItem | rarity | 299 | 0 | 3 | 0 | 0 | 0 | - | Battering Shield: ours rare, theirs uncommon; Platinum Scarf: ours legendary, theirs very rare; Ventilating Lungs: ours rare, theirs very rare |
| Monster | con | 42 | 0 | 3 | 0 | 0 | 0 | - | Deep Rothé: ours 14, theirs 12; Ox: ours 14, theirs 12; Stench Kow: ours 14, theirs 12 |
| Class | hd | 1 | 0 | 0 | 0 | 0 | 0 | - | - |
| Spell | level | 236 | 0 | 0 | 0 | 0 | 0 | - | - |
| Spell | school | 236 | 0 | 0 | 0 | 0 | 0 | - | - |
| Weapon | weight | 11 | 0 | 0 | 0 | 0 | 0 | - | - |
| Item | weight | 6 | 0 | 0 | 0 | 0 | 0 | - | - |
| Monster | ac | 45 | 0 | 0 | 0 | 0 | 0 | - | - |
| Monster | cha | 45 | 0 | 0 | 0 | 0 | 0 | - | - |
| Monster | dex | 45 | 0 | 0 | 0 | 0 | 0 | - | - |
| Monster | hp | 45 | 0 | 0 | 0 | 0 | 0 | - | - |
| Monster | int | 45 | 0 | 0 | 0 | 0 | 0 | - | - |
| Monster | str | 45 | 0 | 0 | 0 | 0 | 0 | - | - |
| Monster | wis | 45 | 0 | 0 | 0 | 0 | 0 | - | - |

### MPMB imports (safety-orange): read, not compared

Keys of the source that have no field of ours here, and values left out with the reason, with the number of entries that hold them.

| type | keys (entries) |
| --- | --- |
| Class | armorProfs (8), features (8), improvements (8), prereqs (8), primaryAbility (8), regExpSearch (8), subclassGainedLevel (8), subclasses (8), attacks (7), equipment (7), saves (5), skillstxt (5), weaponProfs (5), abilitySave (3), defaultExcluded (3), die (3), prereqeval (3), skills (3), spellcastingFactor (3), spellcastingKnown (3), toolProfs (3), spellcastingFactorRoundupMulti (2), amendSidekickHP (1), fixSidekickLevelDeps (1), loadSidekickStats (1), setSidekickSpells (1), spellcastingList (1), spellcastingTable (1), startingEquipment (1) |
| Spell | components (285), description (285), descriptionFull (285), duration (285), range (285), time (285), classes (278), compMaterial (138), save (135), descriptionShorter (88), dynamicDamageBonus (34), reqLoS (25), descriptionCantripDie (19), descriptionMetric (16), nameShort (16), nameAlt (15), timeFull (13), ritual (9), descriptionShorterMetric (7), firstCol (6), circleSpell (4), dependencies (4), withoutDependencies (4), multipleDmgTypes (1), regExpSearch (1) |
| Weapon | ability (50), damage (50), description (50), list (50), range (50), regExpSearch (50), type (50), abilitytodamage (42), ammo (21), defaultExcluded (21), dc (19), nameAlt (15), tooltip (11), mastery (8), isAlwaysProf (3), modifiers (3), special (3), isNotWeapon (2), monkweapon (1), useSpellcastingAbility (1) |
| Item | defaultExcluded (19), weight (17), infoname (16), amount (15), icon (11), type (11), description (8), invName (7), ability (5), abilitytodamage (5), ammo (5), damage (5), dc (5), isAlwaysProf (5), isNotWeapon (5), list (5), modifiers (5), range (5), regExpSearch (5), tooltip (5), action (3), descriptionFull (3), eval (3), weaponsAdd (3), alternatives (2), nameAlt (2), rarity (2), items (1) |
| MagicItem | description (675), descriptionFull (675), type (669), attunement (389), action (240), usages (215), recovery (214), magicItemTable (183), spellcastingBonus (126), prerequisite (123), additional (119), prereqeval (117), weaponOptions (116), toNotesPage (74), calcChanges (73), choices (73), notLegalAL (73), descriptionLong (71), chooseGear (70), nameTest (64), spellFirstColTitle (60), spellChanges (53), savetxt (48), fixedDC (43), allowDuplicates (42), dmgres (30), extraLimitedFeatures (30), storyItemAL (28), spellcastingAbility (27), choicesNotInMenu (22), rarity (19), vision (18), advantages (17), cursed (17), eval (16), shieldAdd (16), removeeval (15), speed (15), armorOptions (13), spellcastingBonusElsewhere (11), defaultExcluded (10), languageProfs (10), awakened (8), dormant (8), exalted (8), addMod (7), extraAC (7), selfChoosing (7), weaponsAdd (7), allowUpCasting (6), creaturesAdd (6), nameAlt (6), +1 to spell attacks and dcs (uncommon) (5), +2 to spell attacks and dcs (rare) (5), +3 to spell attacks and dcs (very rare) (5), spellcastingPreparedCantrips (5), limfeaname (4), armorAdd (3), creatureOptions (3), scores (3), scoresMaximum (3), azorius (2), bard (15-ft radius) (2), boros (2), dimir (2), golgari (2), gruul (2), izzet (2), keg (250 gp) (2), not a bard (5-ft radius) (2), orzhov (2), rakdos (2), scoresOverride (2), selesnya (2), simic (2), slumbering (uncommon) (2), transferred to a pair of boots (2), transferred to a shield (2), transferred to a suit of armor (2), transferred to a weapon (2), +1 fate dealer's deck (rare) (1), +1 rod (uncommon) (1), +1 rod of the pact keeper (uncommon) (1), +1 to ki save dcs (uncommon) (1), +1 to spell attacks (1), +1 weapon, +1 to spell attacks and dcs (uncommon) (1), +1 wraps of unarmed power (uncommon) (1), +1 wraps of unarmed prowess (uncommon) (1), +2 fate dealer's deck (very rare) (1), +2 rod (rare) (1), +2 rod of the pact keeper (rare) (1), +2 to ki save dcs (rare) (1), +2 to spell attacks (artificer level 10+) (1), +2 weapon, +2 to spell attacks and dcs (rare) (1), +2 wraps of unarmed power (rare) (1), +2 wraps of unarmed prowess (rare) (1), +3 fate dealer's deck (legendary) (1), +3 rod (very rare) (1), +3 rod of the pact keeper (very rare) (1), +3 to ki save dcs (very rare) (1), +3 weapon, +3 to spell attacks and dcs (very rare) (1), +3 wraps of unarmed power (very rare) (1), +3 wraps of unarmed prowess (very rare) (1), 1st-level (common) (1), 2nd-level (uncommon) (1), 3rd-level (uncommon) (1), 4th-level (rare) (1), 5th-level (rare) (1), a lance for riders (1), a pike for foot soldiers (1), aberrations (1), ac 12+dex (uncommon) (1), ac 15+dex (rare) (1), ac 18 (very rare) (1), air (1), air essence (1), amber (4th-level, very rare) (1), anstruth harp (very rare) (1), answerer (chaotic good) (1), as a wild magic sorcerer (wild mage) (1), as any other sorcerer (1), ascendant (legendary) (1), ascendant - chromatic (legendary) (1), ascendant - gem (legendary) (1), ascendant - metallic (legendary) (1), attuned (1), back talker (chaotic evil) (1), bard (13 words, glowing) (1), bard (15-ft emanation) (1), bear (very rare) (1), beast (1), beasts (1), black (1), black (acid) (1), black sapphire (1), bloodstone (3rd-level, rare) (1), blue (1), blue (lightning) (1), bolt of blinding (1), bolt of holding (1), bolt of vapors (1), breastplate (1), brooch (1), calculate (1), canaith mandolin (rare) (1), cantrip (common) (1), careful (1), carnelian triceratops (1), celestials (1), chain mail (1), chain shirt (1), changeeval (1), chaotic essence (1), chosen of kavan (1), cli lyre (rare) (1), common (moving illusory pattern) (1), concluder (lawful neutral) (1), diamond (1), diamond (9th-level, legendary) (1), distant (1), doss lute (uncommon) (1), earth (1), earth essence (1), elementals (1), empowered (1), evil essence (1), extended (1), fCreateSCCPrimerSpellsEntry (1), fernian ash (fire) (1), fernian basalt (fire) (1), fey (1), fiends (1), fire (1), fire essence (1), fixedSpAttack (1), fochlucan bandore (uncommon) (1), fragmentation grenade (1), fragmentation grenade (rare) (1), golden harper pin (rare) (1), good essence (1), green (1), green (poison) (1), half plate (1), hart (very rare) (1), heightened (1), horn (35 gp) (1), humanoid (1), incrementDamageRes (1), ingot (1), intelligence   3-7 (1), intelligence   8-11 (1), intelligence 12-15 (1), intelligence 16 or higher (1), irian quartz (radiant) (1), irian rosewood (radiant) (1), jacinth (1), jade (5th-level, very rare) (1), jasper tyrannosaurus rex (1), javelin (1), keg (500 shots) (1), kyanite pteranodon (1), kythrian manchineel (acid and poison) (1), kythrian skarn (acid or poison) (1), lamannian flint (lightning or thunder) (1), lamannian oak (lightning and thunder) (1), lapis lazuli (1st-level, uncommon) (1), last quip (chaotic neutral) (1), lawful essence (1), lion (very rare) (1), mabaran ebony (necrotic) (1), mabaran obsidian (necrotic) (1), mac-fuirmidh cittern (uncommon) (1), mask of the dragon queen (1), mind sharpener armor (1), mind sharpener robes (1), monster (1), not a bard (5-ft emanation) (1), not a bard (6 words) (1), not a chosen of kavan (1), not attuned (1), obsidian (cantrip, uncommon) (1), ollamh harp (legendary) (1), opal (1), orb (1), packet (5 shots) (1), paladin level 1-16 (10-ft aura) (1), paladin level 17+ (30-ft aura) (1), pennant (1), plants (1), plate (1), powder horn (35 gp) (1), proficiency and expertise with chosen artisan's tools (1), proficiency and expertise with chosen musical instrument (1), proficiency and expertise with sleight of hand (1), proficiency and expertise with thieves' tools (1), pyrite plesiosaurus (1), quartz (2nd-level, rare) (1), quickened (1), rainbow pearl (1), rebutter (neutral good) (1), red (1), red (fire) (1), replier (neutral) (1), retorter (lawful good) (1), ring (1), risian pine (cold) (1), risian shale (cold) (1), ruby (1), ruby (8th-level, legendary) (1), scather (lawful evil) (1), scoresStackable (1), serpent (rare) (1), shard (1), shavaran chert (force) (1), shavarran birch (force) (1), shield (1), silver harper pin (uncommon) (1), skills (1), smoke grenade (1), smoke grenade (50 gp) (1), songbird (rare) (1), spear (1), squelcher (neutral evil) (1), star ruby (7th-level, legendary) (1), stirring (rare) (1), stirring - chromatic (rare) (1), stirring - gem (rare) (1), stirring - metallic (rare) (1), subtle (1), toolProfs (1), topaz (6th-level, very rare) (1), transferred to a cloak (1), transferred to a pair of boots or cloak (1), transferred to a two-handed melee weapon (1), uncommon (pattern rises from the cloth) (1), undead (1), wakened (very rare) (1), wakened - chromatic (very rare) (1), wakened - gem (very rare) (1), wakened - metallic (very rare) (1), water (1), water essence (1), weaponProfs (1), white (1), white (cold) (1), wolf (very rare) (1), xorian marble (psychic) (1), xorian wenge (psychic) (1) |
| Monster | alignment (92), attacks (92), attacksAction (92), hd (92), passivePerception (92), proficiencyBonus (92), size (92), speed (92), type (92), traits (75), senses (54), nameAlt (44), skills (44), nameThis (43), actions (30), languages (27), companion (19), wildshapeString (17), condition\_immunities (16), subtype (15), damage\_immunities (13), features (11), damage\_resistances (5), saves (4), notes (3), addMod (2), immunities (2), variant (2), damage\_vulnerabilities (1), resistances (1) |

Left unread:

- entry that is not an object of values: 11
- value that is code, a pattern or worked out: 839

Never opened (folders and lists of the source that hold things we did not look at):

- entries of BackgroundFeatureList: 162
- entries of BackgroundList: 124
- entries of CompanionList: 2
- entries of FeatsList: 245
- entries of RaceList: 133
- entries of ToolsList: 3
- files at the top: 1
- files in Homebrew: 1
- files in WotC 2024: 6
- files in WotC 2024/legacy: 52
- files in WotC 5e: 80

### MPMB imports (safety-orange): why entries did not match

| type | entries | reason |
| --- | --- | --- |
| Class | 6 | no name of ours like it |
| Class | 1 | we have the name only in the other edition |
| Spell | 45 | no name of ours like it |
| Spell | 2 | we have the name only in the other edition |
| Spell | 2 | we have the name under another type |
| Weapon | 25 | we have the name under another type |
| Weapon | 9 | no name of ours like it |
| Weapon | 5 | we have the name only in the other edition |
| Item | 20 | no name of ours like it |
| Item | 1 | singular or plural of a name we have |
| Item | 1 | we have the name only in the other edition |
| MagicItem | 331 | no name of ours like it |
| MagicItem | 14 | we have the name under another type |
| MagicItem | 8 | we have the name only in the other edition |
| MagicItem | 2 | singular or plural of a name we have |
| Monster | 44 | no name of ours like it |
| Monster | 2 | two or more of our entities have the name (two books print it) and the source's book does not decide |
| Monster | 1 | we have the name under another type |

### MPMB imports (safety-orange): unmatched

We have no entity of this name, type and edition.

- **Class** (3): Expert (sidekick); Spellcaster (sidekick); Warrior (sidekick)
- **Class [2024]** (1): Artificer
- **Spell** (21): Air Bubble; Antagonize; Create Magen; Create Spelljamming Helm; Distort Value; Fast Friends; Flock of Familiars; Frost Fingers; Galder's Speedy Courier; Galder's Tower; Gate Seal; Gift of Gab; Incite Greed; Jim's Glowing Coin; Jim's Magic Missile; Motivational Speech; Spirit of Death; Spray of Cards; Summon Elemental; Tasha's Mind Whip; Warp Sense
- **Spell [2024]** (28): A's Mooncloak: End Early; Alustriel's Mooncloak; Backlash; Blade of Disaster; Cacophonic Shield; Conj. Constructs: Effects; Conjure Constructs; Death Armor; Deryan's Helpful Homunculi; Dirge; Dirge cast as Circle Spell; Doomtide; Doomtide cast as Circle Spell; Elminster's Effulgent Spheres; Elminster's Effulgent Spheres: Effects; Elminster's Elusion; Fount of Moonlight: Reaction; Holy Star of Mystra; Homunculus Servant; Laeral's Silver Lance; Simbul's Synostodweomer; Songal's Elemental Suffusion; Songal's Elemental Suffusion cast as Circle Spell; Spellfire Flare; Spellfire Storm; Spellfire Storm cast as Circle Spell; Syluné's Viper; Wardaway
- **Weapon** (22): Bomb, renaissance; Booming Blade; Concussion Grenade; Create Bonfire; Frostbite; Green-Flame Blade; Hoopak, melee; Hoopak, ranged; Infestation; Lightning Lure; Magic Stone; Mind Sliver; Oversized Longbow; Primal Savagery; Sapping Sting; Shadow Blade; Sword Burst; Thorn Whip; Thunderclap; Toll the Dead; Word of Radiance; Yklwa
- **Weapon [2024]** (13): Antimatter rifle; Automatic rifle; Hunting rifle; Laser pistol; Laser rifle; Mind Sliver; Revolver; Semiautomatic Pistol; Shotgun; Thorn Whip; Thunderclap; Toll the Dead; Word of Radiance
- **Item** (11): Bullets, Modern; Bullets, Renaissance; Cold weather clothes; Crampons; Grenade; Insect Repellent Incense, blocks of; Insect Repellent Salve, applications of; Monster hunter's pack (33 gp); Oversized Arrows; Rain catcher; Snowshoes
- **Item [2024]** (11): Bright fungal cloak; Desert clothing; Devil mask; Energy Cell; Garb of light and shadow; Genie robe; Grenade; Locking spellbook; Monster camouflage; Warm fungal clothing; Winter camouflage
- **MagicItem** (336): Abracadabrus; Adamantine Ammunition; Adamantine Weapon; Amulet of Appearance; Amulet of Betrayal; Amulet of Duplicity; Amulet of Protection from Turning; Amulet of the Black Skull; Ancient Relic Boulder; Antigravity Belt; Antimagic Armor; Arcane Propulsion Armor; Armor of Fungal Spores; Armor of Magical Strength; Armor of Weightlessness; Armor of the Fallen; Azuredge; Badge of the Watch; Bag of Bounty; Balance of Harmony; Baleful Talon; Balloon Pack; Banner of the Krig Rune; Battle Standard of Infernal Power; Berserker Battleaxe (Tamoachan); Black Crystal Tablet; Blade of the Medusa; Blast Scepter; Blasted Goggles; Blod Stone; Blood Spear; Bloodrage Greataxe; Bloodseeker Ammunition; Bob; Bobbing Lily Pad; Bomb, renaissance; Bookmark; Boomerang Shield; Boots of the Winding Path; Bottled Breath; Bow of Conflagration; Bow of Melodies; Bracelet of Rock Magic; Bracer of Flying Daggers; Bracers of Asmodeus; Bracers of Celerity; Breastplate of Balance; Candle Mace; Canian Fork; Cape of Enlargement; Card Sharp's Deck; Cauldron of Plenty; Charm of Plant Command; Chest of Preserving; Chime of Exile; Chromatic Rose; Circlet of Human Perfection; Claw of the Wyrm Rune; Claws of the Umber Hulk; Clockwork Armor; Conch of Teleportation; Condensed Order; Constantori's Portrait; Crown of Whirling Comets; Cursed Luckstone; Dagger of Blindsight; Dawnbringer; Deck of Dimensions; Deck of Many More Things; Deck of Miscellany; Deck of Oracles; Deck of Wild Cards; Deck of Wonder; Demonbone Polearm; Devastation Orb; Dodecahedron of Doom; Donjon's Sundering Sphere; Dragon Mask; Dragongleam; Dragonguard; Dragonhide Belt, +1, +2, or +3; Dragonstaff of Ahghairon; Dragontooth Dagger; Dried Leech; Drown; Dust of Corrosion; Eagle Whistle; Earring of Message; Eldritch Staff; Elven Thrower; Enhanced Arcane Focus, +1 or +2; Euryale's Aegis; Fabulist Gem; Faerie Dust; Fane-Eater; Fate Cutter Shears; Fate Dealer's Deck; Feather of Diatryma Summoning; Feywrought Armor; Fish Suit; Flame Tongue Shortsword of Gem Detection; Flayer Slayer; Flying Chariot; Flying Citadel Helm; Fool's Blade; Forcebreaker Weapon; Galder's Bubble Pipe; Gambler's Blade; Gauntlets of Flaming Fury; Gauntlets of Rage; Gavel of the Venn Rune; Ghost Lantern; Glimmering Moonbow; Gloomwrought Armor; Gloves of Soul Catching; Grasping Whip; Green Copper Ewer; Grenade; Gulthias Staff; Gunpowder; Gurt's Greataxe; Hammer of Runic Focus; Hazirawn; Hell Hound Cloak; Hellfire Weapon; Helm of Awareness; Helm of Devil Command; Helm of Underwater Action; Helm of the Gods; Helm of the Scavenger; Heretic; Hew; Heward's Hireling Armor; Holy Symbol of Ravenkind; Hook of Fisher's Delight; House of Cards; Icon of Ravenloft; Infernal Amulet; Infernal Plate Armor; Infernal Puzzle Box; Ingot of the Skold Rune; Inquisitive's Goggles; Insignia of Claws; Ironfang; Javelin of Backbiting; Jester's Mask; Jewel of Three Prayers; Kagonesti Forest Shroud; Knave's Eye Patch; Knife of Stolen Resistance; Korolnor Scepter; Leather Golem Armor; Lightbringer; Loadstone; Longsword of Speaking Draconic; Lord's Ensemble; Lost Crown of Besilmer; Lost Sword; Luminous War Pick; Mask of the Beast; Matalotok; Medal of Muscle; Medal of Wit; Medal of the Conch; Medal of the Horizonback; Medal of the Maze; Medal of the Meat Pie; Medal of the Wetlands; Mimir; Mind Blade; Mind Carapace Armor; Mind Crystal; Mind Lash; Mind Sharpener; Mindblasting Cap; Mindguard Crown; Mirror of Reflected Pasts; Mirror of the Past; Molten Bronze Skin; Mudslick Tower; Navigation Orb; Needler Pistol; Nepenthe; Nether Scroll of Azumar; Netherese Ring of Protection; Night Caller; Obsidian Flint Dragon Plate; Opal of the Ild Rune; Orb of Gonging; Orb of the Stein Rune; Orc Stone; Orcsplitter; Orcus Figurine; Ornithopter of Flying; Paper Bird; Paralysis Pistol; Pennant of the Vind Rune; Piercer; Pipe of Remembrance; Piwafwi; Piwafwi of Fire Resistance; Pixie Dust; Plantslayer Battleaxe; Plantslayer Longsword; Plate of Knight's Fellowship; Polymorph Blade; Portal Compass; Potion of Advantage; Potion of Aqueous Form; Potion of Comprehension; Potion of Giant Size; Potion of Mind Control; Potion of Psionic Fortitude; Potion of Watchful Rest; Powered Armor; Powered Armor (LLK); Prehistoric Figurine of Wondrous Power; Pressure Capsule; Professor Orb; Professor Skant; Propeller Helm; Psi Crystal; Pyxis of Pandemonium; Radiance (wand); Radiant Weapon; Red Dragon's Thighbone; Repeating Shot; Repulsion Shield; Reszur; Returning Weapon; Ring of Collecting; Ring of Hardened Magma; Ring of Puzzler's Wit; Ring of Red Fury; Ring of Treachery; Ring of Truth Telling; Ring of the Copycat; Ring of the Orator; Rings of Shared Suffering; Robe of Serpents; Robe of Summer; Robot Controller; Rod of Hellish Flames; Rod of the Pact Keeper, +1, +2, or +3; Rod of the Vonindod; Rogue's Mantle; Ruidium Armor; Ruidium Shield; Ruidium Weapon; Ruinous Flail; Sage's Mirror; Sage's Signet; Saint Markovia's Thighbone; Scissors of Shadow Snipping; Scorpion Armor; Scroll of Tarrasque Summoning; Scroll of the Comet; Seeker Dart; Sekolahian Worshiping Statuette; Sensory Stone; Serpent Scale Armor; Serpent's Fang; Shard Solitaire; Shard of Xeluan; Shard of the Ise Rune; Shatterspike; Shield Guardian Amulet; Shield of Far Sight; Shield of the Hidden Lord; Shield of the Tortoise; Shield of the Uven Rune; Shrieking Greaves; Silver Dragon Shield +2; Siren Song Lyre; Skull Helm; Skull of Selfish Knowledge; Sling Bullets of Althemone; Sling of Giant Felling; Smokepowder; Snicker-Snack; Soul Coin; Spear of Backbiting; Spell Gem; Spell-Refueling Ring; Spellcasting Bolts; Spelljamming Helm; Spider Staff; Spindle of Fate; Staff of Defense; Staff of Fate; Staff of Ruling; Starshot Crossbow; Statuette of Augury; Statuette of Saint Markovia; Steel; Stone of Ill Luck; Stonemaker War Pick; Stonespeaker Crystal; Storm Boomerang; Stygian Spear; Sun Staff; Sunsword; Survival Mantle; Sword of Retribution; Sword of the Planes; Tankard of Plenty; Tearulai; Teleportation Tablet; Telescopic Transporter; The Codicil of White; Thermal Cube; Tidecaller Trident; Tinderstrike; Two-Birds Sling; Vial of Greed; Vial of Stardust; Voidwalker Armor; Wand of Entangle; Wand of Viscid Globs; Wand of Winter; Warrior's Passkey; Watchful Helm; Waythe; Weapon of Agonizing Paralysis; Weapon of Throne's Command; Weird Tank; White Dragonhide Cape; Wildspace Orrery; Windvane; Winged Ammunition; Wingwear; Witchlight Vane; Witchlight Watch; Woodcutter's Axe; Wraps of Unarmed Prowess, +1, +2, or +3; Ythryn Mythallar
- **MagicItem [2024]** (17): Adamantine Ammunition; Adventurer's Ring; Boots of the Winding Path; Dazzling Weapon; Grenade; Gunpowder; Harper Pin; Helm of Awareness; Manifold Tool; Mind Sharpener; Repeating Shot; Repulsion Shield; Returning Weapon; Spell-Refueling Ring; Thayan Spell Tattoo; Tome of the Dragon; Windskiff
- **Monster** (45): Abyssal Chicken; Almiraj; Anvilwrought Raptor; Awakened White Moose; Cave Badger; Clawfoot Raptor; Cow; Demos Magen; Faerie Dragon; Fish; Flying Monkey; Fox; Galvan Magen; Giant Coral Snake; Giant Crayfish; Giant Dragonfly; Giant Ice Toad; Giant Lightning Eel; Giant Sea Eel; Giant Snail; Giant Snapping Turtle; Giant Space Hamster; Giant Subterranean Lizard; Giant Swan; Giant Walrus; Giant White Moray Eel; Hare; Hulking Crab; Hypnos Magen; Ice Spider; Jaculi; Knucklehead Trout; Mountain Goat; Pig; Rothé; Seal; Sheep; Space Eel; Space Guppy; Space Mollymawk; Space Swine; Sperm Whale; Tressym; Walrus; Young Horizonback Tortoise

### MPMB imports (safety-orange): ambiguous

We have several and nothing says which.

- **Monster** (2): Female Steeder; Male Steeder

## MPMB record sheet

Licence: GPL-3.0, facts only.

### MPMB record sheet: matching

A matched entry counts under our type, the others under the source's.

| type | matched | unmatched | ambiguous |
| --- | --- | --- | --- |
| Class | 12 | 0 | 0 |
| Spell | 319 | 0 | 0 |
| Weapon | 38 | 17 | 0 |
| Armor | 12 | 2 | 0 |
| Item | 67 | 61 | 1 |
| MagicItem | 237 | 2 | 0 |
| Monster | 129 | 2 | 0 |

### MPMB record sheet: fields

| type | field | same | added | differs | of those, our book prints ours | elsewhere | removed | samples added | samples differing |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| MagicItem | weight | 120 | 4 | 7 | 0 | 0 | 0 | Bag of Tricks = 0.5; Keoghtom's Ointment = 0.5; Potion of Giant Strength = 0.5 | Bag of Devouring: ours 15, theirs 0.5; Manual of Golems: ours 1, theirs 5; Robe of Eyes: ours 1, theirs 4 |
| Monster | cr | 128 | 1 | 0 | 0 | 0 | 0 | Giant Fly = 0 | - |
| Spell | school | 316 | 0 | 3 | 3 | 0 | 0 | - | Mass Cure Wounds: ours C, theirs V (our book prints it so); Mass Heal: ours C, theirs V (our book prints it so); Revivify: ours C, theirs N (our book prints it so) |
| Monster | ac | 127 | 0 | 2 | 2 | 0 | 0 | - | Ghast: ours \[13\], theirs \[12\] (our book prints it so); Giant Elk: ours \[14\], theirs \[15\] (our book prints it so) |
| MagicItem | rarity | 223 | 0 | 1 | 0 | 0 | 0 | - | Sword of Sharpness: ours very rare, theirs rare |
| Monster | cha | 128 | 0 | 1 | 0 | 0 | 0 | - | Specter: ours 11, theirs 12 |
| Class | hd | 12 | 0 | 0 | 0 | 0 | 0 | - | - |
| Spell | level | 319 | 0 | 0 | 0 | 0 | 0 | - | - |
| Weapon | weight | 36 | 0 | 0 | 0 | 0 | 0 | - | - |
| Armor | weight | 12 | 0 | 0 | 0 | 0 | 0 | - | - |
| Monster | con | 129 | 0 | 0 | 0 | 0 | 0 | - | - |
| Monster | dex | 129 | 0 | 0 | 0 | 0 | 0 | - | - |
| Monster | hp | 129 | 0 | 0 | 0 | 0 | 0 | - | - |
| Monster | int | 129 | 0 | 0 | 0 | 0 | 0 | - | - |
| Monster | str | 129 | 0 | 0 | 0 | 0 | 0 | - | - |
| Monster | wis | 129 | 0 | 0 | 0 | 0 | 0 | - | - |

### MPMB record sheet: read, not compared

Keys of the source that have no field of ours here, and values left out with the reason, with the number of entries that hold them.

| type | keys (entries) |
| --- | --- |
| Class | equipment (12), features (12), improvements (12), prereqs (12), primaryAbility (12), regExpSearch (12), saves (12), skillstxt (12), subclassGainedLevel (12), subclasses (12), weaponProfs (12), armorProfs (10), abilitySave (9), spellcastingFactor (8), spellcastingKnown (8), attacks (5), toolProfs (4), spellcastingList (1) |
| Spell | classes (319), components (319), description (319), descriptionFull (319), duration (319), range (319), time (319), compMaterial (184), save (101), descriptionShorter (34), ritual (29), dynamicDamageBonus (18), nameAlt (17), nameShort (12), descriptionCantripDie (10), descriptionMetric (9), descriptionShorterMetric (7), timeFull (5), rangeMetric (1) |
| Weapon | ability (55), abilitytodamage (55), damage (55), description (55), range (55), regExpSearch (55), type (55), list (52), nameAlt (19), monkweapon (12), ammo (10), dc (4), isNotWeapon (4), special (2), tooltip (2), baseWeapon (1), weight (1) |
| Armor | ac (14), regExpSearch (14), type (12), invName (7), stealthdis (7), strReq (4), list (2), addMod (1), affectsWildShape (1) |
| Item | amount (106), infoname (106), weight (106), type (24), icon (16), items (7), alternatives (6), invName (6) |
| MagicItem | descriptionFull (238), type (238), description (237), magicItemTable (223), attunement (124), action (78), recovery (72), usages (72), spellcastingBonus (48), additional (43), descriptionLong (41), choices (27), spellChanges (27), spellFirstColTitle (27), allowDuplicates (26), calcChanges (26), prereqeval (26), prerequisite (26), weaponOptions (20), chooseGear (19), fixedDC (19), savetxt (17), toNotesPage (14), dmgres (11), nameTest (11), spellcastingAbility (11), armorOptions (8), choicesNotInMenu (8), nameAlt (8), scores (7), addMod (6), extraLimitedFeatures (6), scoresMaximum (6), scoresStackable (6), vision (6), speed (5), extraAC (4), extraTooltip (4), fire (4), shieldAdd (4), acid (3), cold (3), cursed (3), force (3), lightning (3), necrotic (3), notLegalAL (3), poison (3), psychic (3), radiant (3), scoresOverride (3), thunder (3), advantages (2), creatureOptions (2), creaturesAdd (2), eval (2), languageProfs (2), neutral (2), removeeval (2), +1 ac bonus (rare) (1), +1 ammunition (uncommon) (1), +1 shield (uncommon) (1), +1 to spell attacks (uncommon) (1), +1 weapon (uncommon) (1), +2 ac bonus (very rare) (1), +2 ammunition (rare) (1), +2 shield (rare) (1), +2 to spell attacks (rare) (1), +2 weapon (rare) (1), +3 ac bonus (legendary) (1), +3 ammunition (very rare) (1), +3 shield (very rare) (1), +3 to spell attacks (very rare) (1), +3 weapon (very rare) (1), 1st-level (1), 2nd-level (1), 3 × 5 ft (fly 80 ft, 200 lb) (1), 3rd-level (1), 4 × 6 ft (fly 60 ft, 400 lb) (1), 4th-level (1), 5 × 7 ft (fly 40 ft, 600 lb) (1), 5th-level (1), 6 × 9 ft (fly 30 ft, 800 lb) (1), 6th-level (1), 7th-level (1), 8th-level (1), 9th-level (1), absorption (1), agility (1), air (1), air (help kill air elemental while attuned) (1), amount (1), anchor (1), applyStatBonus (1), awareness (1), bird (1), black (acid) (1), bludgeoning (1), blue (lightning) (1), blue sapphire (air) (1), brass (fire) (1), brass (rare; 3d4+3 berserkers; prereq: simple weapons prof.) (1), bronze (lightning) (1), bronze (very rare; 4d4+4 berserkers; prereq: medium armor prof.) (1), bronze griffon (1), calculate (1), cantrip (1), chaotic evil (1), chaotic good (1), chaotic neutral (1), clay (1), cloud (str 27, very rare) (1), cloud giant (str 27, legendary) (1), copper (acid) (1), crystal ball   (1), crystal ball of mind reading (1), crystal ball of telepathy (1), crystal ball of true seeing (1), earth (1), earth (help kill earth elemental while attuned) (1), ebony fly (1), emerald (water) (1), evil (1), fan (1), fire (help kill fire elemental while attuned) (1), fire (str 25, rare) (1), fire giant (str 25, very rare) (1), flesh (1), fortitude (1), frost (str 23, rare) (1), frost giant (str 23, very rare) (1), gold (fire) (1), golden lions (1), good (1), gray (1), greater absorption (1), greater healing (4d4+4, uncommon) (1), green (poison) (1), healing (2d4+2, common) (1), hill (str 21, uncommon) (1), hill giant (str 21, rare) (1), infoname (1), insight (1), intellect (1), iron (1), iron (very rare; 5d4+5 berserkers; prereq: martial weapons prof.) (1), ivory goats (1), lawful evil (1), lawful good (1), lawful neutral (1), leadership (1), limfeaname (1), marble elephant (1), mastery (1), mixed levels (1), neutral evil (1), neutral good (1), obsidian steed (1), onyx dog (1), paladin level 1-16 (10-ft aura) (1), paladin level 17+ (30-ft aura) (1), piercing (1), protection (1), red (fire) (1), red corundum (fire) (1), regeneration (1), reserve (1), rust (1), selfChoosing (1), serpentine owl (1), silver (cold) (1), silver (rare; 2d4+2 berserkers) (1), silver raven (1), slashing (1), stone (1), stone (str 23, rare) (1), stone giant (str 23, very rare) (1), storm (str 29, legendary) (1), storm giant (str 29, legendary) (1), strength (1), superior healing (8d4+8, rare) (1), supreme healing (10d4+20, very rare) (1), sustenance (1), swan boat (1), tan (1), tree (1), water (1), water (help kill water elemental while attuned) (1), weaponProfs (1), weaponsAdd (1), weight (1), whip (1), white (cold) (1), yellow diamond (earth) (1) |
| Monster | alignment (131), attacks (131), attacksAction (131), hd (131), passivePerception (131), proficiencyBonus (131), size (131), speed (131), type (131), traits (109), senses (95), nameAlt (74), skills (66), languages (38), nameThis (33), companion (29), condition\_immunities (29), actions (28), damage\_immunities (28), wildshapeString (13), damage\_resistances (12), damage\_vulnerabilities (10), features (10), forceWildshapeOption (4), saves (4), variant (3), subtype (2) |

Left unread:

- entry that is not an object of values: 1
- value that is code, a pattern or worked out: 272

Never opened (folders and lists of the source that hold things we did not look at):

- entries of ClassSubList: 12
- entries of ToolsList: 37
- entries of spellSchoolList: 8
- files in \_functions: 12
- files in \_variables: 8
- files in additional content syntax: 22
- files in additional content/3rd-party compendium: 1
- files in additional content/3rd-party compendium pre-v13: 1
- files in additional content/Backgrounds: 5
- files in additional content/Classes: 10
- files in additional content/Classes pre-v13: 6
- files in additional content/Feats: 2
- files in additional content/Gear: 3
- files in additional content/Races: 24
- files in additional content/Spells: 2
- files in additional content/Subclasses: 12
- files in additional content/Subclasses pre-v13: 29

### MPMB record sheet: why entries did not match

| type | entries | reason |
| --- | --- | --- |
| Weapon | 11 | we have the name under another type |
| Weapon | 3 | we have the name only in the other edition |
| Weapon | 2 | no name of ours like it |
| Weapon | 1 | singular or plural of a name we have |
| Armor | 1 | no name of ours like it |
| Armor | 1 | we have the name under another type |
| Item | 44 | no name of ours like it |
| Item | 9 | singular or plural of a name we have |
| Item | 6 | we have the name only in the other edition |
| Item | 2 | the words of a name we have, in another order |
| Item | 1 | two or more of our entities have the name (two books print it) and the source's book does not decide |
| MagicItem | 2 | no name of ours like it |
| Monster | 1 | no name of ours like it |
| Monster | 1 | we have the name under another type |

### MPMB record sheet: unmatched

We have no entity of this name, type and edition.

- **Weapon** (17): Acid Splash; Alchemist's Fire; Chill Touch; Eldritch Blast; Fire Bolt; Holy Water; Improvised weapon; Poison Spray; Produce Flame; Ray of Frost; Sacred Flame; Shillelagh; Shocking Grasp; Spell attack; Torch, Burning; Vial of Acid; Vicious Mockery
- **Armor** (2): Mage armor; Unarmored
- **Item** (60): 10-foot ladder; 10-foot pole; Acid, vials of; Alchemist's Fire, flasks; Alchemist's fire, flasks of; Amulet holy symbol; Animal feed, days of; Antitoxin, vials of; Arrows; Bag of 1000 ball bearings; Basic poison, vials of; Blowgun needles; Bolts; Bullets; Burglar's pack (16 gp); Caltrops; Chain, feet of; Chalk, pieces of; Crossbow bolts; Crystal arcane focus; Daggers; Darts; Diplomat's pack (39 gp); Dungeoneer's pack (12 gp); Emblem holy symbol; Entertainer's pack (40 gp); Explorer's pack (10 gp); Flasks (1 pint); Handaxes; Hempen rope, feet of; Holy Water, flasks; Holy water, flasks of; Ink, 1 ounce bottle of; Iron spike; Javelins; Light Hammers; Needles; Oil, flasks of; Orb arcane focus; Paper, sheets of; Parchment, sheets of; Perfume, vials of; Priest's pack (19 gp); Rations, days of; Reliquary holy symbol; Rod arcane focus; Scholar's pack (40 gp); Silk rope, feet of; Sling bullets; Small Knife; Spears; Sprig of mistletoe druidic focus; Staff arcane focus; Totem druidic focus; Tridents; Vials (4 ounces); Vials of Acid; Wand arcane focus; Wooden staff druidic focus; Yew wand druidic focus
- **MagicItem** (2): Stone of Good Luck; Wand of the War Mage
- **Monster** (2): Cave Bear; Giant Rat (Diseased)

### MPMB record sheet: ambiguous

We have several and nothing says which.

- **Item** (1): Spyglass
