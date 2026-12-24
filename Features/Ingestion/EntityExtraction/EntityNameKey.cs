namespace DndMcpAICsharpFun.Features.Ingestion.EntityExtraction;

/// <summary>The key under which two spellings of one name are the same entry.</summary>
public static class EntityNameKey
{
    /// <summary>Lower case, letters and digits only: "Mage Armor" and "MAGEARMOR" give the same key.</summary>
    public static string Normalize(string name) =>
        new string(name.Where(char.IsLetterOrDigit).Select(char.ToLowerInvariant).ToArray());
}
