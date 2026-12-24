using AwesomeAssertions;

using DndMcpAICsharpFun.Infrastructure.Ollama;

namespace DndMcpAICsharpFun.Tests.Infrastructure.Ollama;

public sealed class GpuTurnTests
{
    private static readonly TimeSpan Soon = TimeSpan.FromSeconds(5);

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task A_drawing_has_the_card_alone_and_nothing_cancelled_leaves_it_closed()
    {
        Requests_run_side_by_side_while_the_turn_is_open();
        await A_request_made_while_a_drawing_has_the_card_waits_and_then_runs();
        await Closing_waits_for_a_request_already_sent_and_holds_back_a_new_one();
        await A_cancelled_close_opens_the_turn_again();
        await A_cancelled_waiting_request_throws_and_leaves_no_trace();
        await A_second_drawing_waits_for_the_first_and_requests_wait_for_both();
        await A_cancelled_queued_drawing_leaves_the_first_one_alone();
    }

    private static void Requests_run_side_by_side_while_the_turn_is_open()
    {
        var turn = new GpuTurn();

        var first = turn.EnterAsync(Ct);
        var second = turn.EnterAsync(Ct);

        first.IsCompletedSuccessfully.Should().BeTrue();
        second.IsCompletedSuccessfully.Should().BeTrue();
    }

    private static async Task A_request_made_while_a_drawing_has_the_card_waits_and_then_runs()
    {
        var turn = new GpuTurn();
        var drawing = await turn.CloseAsync(Ct);

        var request = turn.EnterAsync(Ct).AsTask();
        request.IsCompleted.Should().BeFalse();

        drawing.Dispose();
        (await request.WaitAsync(Soon, Ct)).Dispose();
    }

    private static async Task Closing_waits_for_a_request_already_sent_and_holds_back_a_new_one()
    {
        var turn = new GpuTurn();
        var sent = await turn.EnterAsync(Ct);
        var other = await turn.EnterAsync(Ct);

        var closing = turn.CloseAsync(Ct);
        var late = turn.EnterAsync(Ct).AsTask();

        closing.IsCompleted.Should().BeFalse();
        late.IsCompleted.Should().BeFalse();

        sent.Dispose();
        sent.Dispose(); // twice is harmless: the other request still counts
        closing.IsCompleted.Should().BeFalse();

        other.Dispose();
        var drawing = await closing.WaitAsync(Soon, Ct);
        late.IsCompleted.Should().BeFalse();

        drawing.Dispose();
        (await late.WaitAsync(Soon, Ct)).Dispose();
    }

    private static async Task A_cancelled_close_opens_the_turn_again()
    {
        var turn = new GpuTurn();
        var sent = await turn.EnterAsync(Ct);
        using var cancel = new CancellationTokenSource();
        var closing = turn.CloseAsync(cancel.Token);
        var waiting = turn.EnterAsync(Ct).AsTask();
        closing.IsCompleted.Should().BeFalse();
        waiting.IsCompleted.Should().BeFalse();

        await cancel.CancelAsync();

        await FluentActions.Awaiting(() => closing.WaitAsync(Soon, Ct)).Should().ThrowAsync<OperationCanceledException>();
        (await waiting.WaitAsync(Soon, Ct)).Dispose();
        sent.Dispose();
        (await turn.CloseAsync(Ct).WaitAsync(Soon, Ct)).Dispose();
    }

    private static async Task A_cancelled_waiting_request_throws_and_leaves_no_trace()
    {
        var turn = new GpuTurn();
        var drawing = await turn.CloseAsync(Ct);
        using var cancel = new CancellationTokenSource();
        var waiting = turn.EnterAsync(cancel.Token).AsTask();

        await cancel.CancelAsync();

        await FluentActions.Awaiting(() => waiting.WaitAsync(Soon, Ct)).Should().ThrowAsync<OperationCanceledException>();
        drawing.Dispose();
        (await turn.CloseAsync(Ct).WaitAsync(Soon, Ct)).Dispose();
        (await turn.EnterAsync(Ct).AsTask().WaitAsync(Soon, Ct)).Dispose();
    }

    private static async Task A_second_drawing_waits_for_the_first_and_requests_wait_for_both()
    {
        var turn = new GpuTurn();
        var first = await turn.CloseAsync(Ct);
        var second = turn.CloseAsync(Ct);
        second.IsCompleted.Should().BeFalse();

        first.Dispose();
        var secondDrawing = await second.WaitAsync(Soon, Ct);
        first.Dispose(); // disposing the first again must not open the second one's turn
        var request = turn.EnterAsync(Ct).AsTask();
        request.IsCompleted.Should().BeFalse();

        secondDrawing.Dispose();
        (await request.WaitAsync(Soon, Ct)).Dispose();
    }

    private static async Task A_cancelled_queued_drawing_leaves_the_first_one_alone()
    {
        var turn = new GpuTurn();
        var first = await turn.CloseAsync(Ct);
        using var cancel = new CancellationTokenSource();
        var second = turn.CloseAsync(cancel.Token);

        await cancel.CancelAsync();

        await FluentActions.Awaiting(() => second.WaitAsync(Soon, Ct)).Should().ThrowAsync<OperationCanceledException>();
        var request = turn.EnterAsync(Ct).AsTask();
        request.IsCompleted.Should().BeFalse();
        first.Dispose();
        (await request.WaitAsync(Soon, Ct)).Dispose();
        (await turn.CloseAsync(Ct).WaitAsync(Soon, Ct)).Dispose();
    }
}
