namespace QuickBite.Domain.Common;

/// <summary>
/// Checks shared by the entities. The API has already validated the request,
/// so failing here means that check was missed, which is a bug.
/// </summary>
internal static class Guard
{
    public static string RequireText(string value, int maxLength, string parameter)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, parameter);
        var trimmed = value.Trim();
        ArgumentOutOfRangeException.ThrowIfGreaterThan(trimmed.Length, maxLength, parameter);
        return trimmed;
    }
}
