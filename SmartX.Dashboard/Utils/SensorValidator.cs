using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace SmartX.Dashboard.Utils;

public static class SensorValidator
{
    private static readonly Regex MacRegex = new Regex(
        "^([0-9A-Fa-f]{2}[:-]){5}([0-9A-Fa-f]{2})$",
        RegexOptions.Compiled);

    public static bool IsValidMacAddress(string mac)
    {
        if (string.IsNullOrWhiteSpace(mac)) return false;
        return MacRegex.IsMatch(mac.Trim());
    }

    public static bool IsValidDeploymentLocation(string location)
    {
        if (string.IsNullOrWhiteSpace(location)) return false;

        var parts = location.Split(new[] { "->" }, StringSplitOptions.None)
                            .Select(p => p.Trim())
                            .ToArray();

        return ValidateRecursive(parts, 0);
    }

    private static bool ValidateRecursive(string[] parts, int index)
    {
        if (index >= parts.Length) return true;

        var part = parts[index];
        if (string.IsNullOrWhiteSpace(part)) return false;

        if (index == parts.Length - 1 && !part.StartsWith("Facility")) return false;
        if (index == parts.Length - 2 && !part.StartsWith("Zone")) return false;

        return ValidateRecursive(parts, index + 1);
    }
}