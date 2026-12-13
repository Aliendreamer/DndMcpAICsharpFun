using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.Auth;

/// <summary>A sign-in was refused because the local account is Disabled or Deleted.</summary>
public sealed class AccountInactiveException(UserStatus status)
    : Exception($"Sign-in refused: the account is {status}.")
{
    public UserStatus Status { get; } = status;
}