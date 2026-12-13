namespace DndMcpAICsharpFun.Domain;

/// <summary>Lifecycle of a local account: Disabled blocks sign-in reversibly; Deleted is a soft delete awaiting purge.</summary>
public enum UserStatus
{
    Active,
    Disabled,
    Deleted,
}