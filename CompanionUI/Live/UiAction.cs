using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using Microsoft.JSInterop;

namespace DndMcpAICsharpFun.CompanionUI.Live;

/// <summary>What one kind of save says and does around the work. The component decides what is logged and how.</summary>
public sealed record UiActionOptions(Func<Exception, string> FailureText, Action<Exception> LogFailure)
{
    /// <summary>The same text for every failure.</summary>
    public UiActionOptions(string failureText, Action<Exception> logFailure)
        : this(_ => failureText, logFailure)
    {
    }

    /// <summary>The line shown after a save; none by default.</summary>
    public string? Done { get; init; }

    /// <summary>Runs still locked, after a save, a refusal and a failure alike: usually the page reads that part again.</summary>
    public Func<Task>? After { get; init; }

    /// <summary>A change was refused while an admin is only looking; without it the message is the look-only line.</summary>
    public Func<Task>? OnLookOnly { get; init; }

    /// <summary>True while an admin is viewing: a refusal then counts as look-only.</summary>
    public Func<bool>? IsReadOnly { get; init; }
}

/// <summary>
/// The steps of a button that saves, one per component and area: a second press does nothing while the first runs, and the
/// message is the one of the last action. A cancellation or a closed browser passes through after unlocking.
/// </summary>
public sealed class UiAction
{
    public bool Busy { get; private set; }

    public string? Message { get; private set; }

    /// <summary><see cref="Message"/> is a refusal or a failure, not the line of a save.</summary>
    public bool Failed { get; private set; }

    /// <summary>Removes the message, never the lock.</summary>
    public void Clear()
    {
        Message = null;
        Failed = false;
    }

    /// <summary><paramref name="work"/> returns null when it saved, else the sentence to show. True only when it saved.</summary>
    public async Task<bool> RunAsync(Func<Task<string?>> work, UiActionOptions options)
    {
        if (Busy) return false;
        Busy = true;
        Clear();
        try
        {
            var saved = await SaveAsync(work, options);
            if (options.After is { } after) await AfterAsync(after, options);
            return saved;
        }
        finally
        {
            Busy = false;
        }
    }

    private async Task<bool> SaveAsync(Func<Task<string?>> work, UiActionOptions options)
    {
        try
        {
            var refusal = await work();
            if (refusal is null)
            {
                Message = options.Done;
                return true;
            }

            if (options.IsReadOnly?.Invoke() == true) await LookOnlyAsync(options);
            else Fail(refusal);
        }
        catch (Exception ex) when (LookOnlyText.IsLookOnly(ex))
        {
            await LookOnlyAsync(options);
        }
        catch (Exception ex) when (ex is not (OperationCanceledException or JSDisconnectedException))
        {
            options.LogFailure(ex);
            Fail(options.FailureText(ex));
        }

        return false;
    }

    private async Task AfterAsync(Func<Task> after, UiActionOptions options)
    {
        try
        {
            await after();
        }
        catch (Exception ex) when (ex is not (OperationCanceledException or JSDisconnectedException))
        {
            options.LogFailure(ex);
            if (Message is null) Fail(options.FailureText(ex));
        }
    }

    private async Task LookOnlyAsync(UiActionOptions options)
    {
        if (options.OnLookOnly is { } handler) await handler();
        else Fail(LookOnlyException.Text);
    }

    private void Fail(string message)
    {
        Message = message;
        Failed = true;
    }
}
