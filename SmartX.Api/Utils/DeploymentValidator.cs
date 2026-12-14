using System;

namespace SmartX.Api.Utils;

public static class DeploymentValidator
{
    public static bool ValidateDeployment(string location)
    {
        if (string.IsNullOrWhiteSpace(location)) return false;

        var parts = location.Split(new[] { " -> " }, StringSplitOptions.None);
        return ValidateRecursive(parts, 0);
    }

    private static bool ValidateRecursive(string[] parts, int index)
    {
        if (index >= parts.Length) return true;

        var part = parts[index].Trim();
        if (string.IsNullOrWhiteSpace(part)) return false;

        if (index == parts.Length - 1 && !part.StartsWith("Facility")) return false;
        if (index == parts.Length - 2 && !part.StartsWith("Zone")) return false;

        return ValidateRecursive(parts, index + 1);
    }
}