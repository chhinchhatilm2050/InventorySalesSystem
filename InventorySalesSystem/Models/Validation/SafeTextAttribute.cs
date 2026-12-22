using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace InventorySalesSystem.Models.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false)]
public sealed class SafeTextAttribute : ValidationAttribute
{
    private static readonly Regex UnsafePattern = new(
        @"javascript\s*:|vbscript\s*:|data\s*:\s*text/html|on[a-z]+\s*=|&#(x[0-9a-f]+|\d+);|&(lt|gt);",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public SafeTextAttribute() : base("HTML/script content is not allowed in this field.")
    {
    }

    public override bool IsValid(object? value)
    {
        if (value is null)
            return true;

        var text = value as string ?? value.ToString();
        if (string.IsNullOrWhiteSpace(text))
            return true;

        if (text.Contains('<') || text.Contains('>'))
            return false;

        return !UnsafePattern.IsMatch(text);
    }
}
