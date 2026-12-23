using System.Globalization;

namespace AssuranceService.Domain.Models;

public static class AssurancePolicyNumber
{
    public static string Prefix(string code)
    {
        var prefix = code.Trim().ToUpperInvariant();
        if (prefix.Length != 3 || !prefix.All(char.IsAsciiLetterOrDigit))
            throw new InvalidOperationException("Le code court assureur doit contenir exactement 3 lettres ou chiffres (exemple : AAC), et non un code organisation SEG.");
        return prefix;
    }

    public static string CertificateDate(DateTime submittedAtUtc) =>
        new DateTimeOffset(DateTime.SpecifyKind(submittedAtUtc, DateTimeKind.Utc))
            .ToOffset(TimeSpan.FromHours(1)).ToString("yyMMdd", CultureInfo.InvariantCulture);

    public static string SubmissionDate(DateTime submittedAtUtc) =>
        new DateTimeOffset(DateTime.SpecifyKind(submittedAtUtc, DateTimeKind.Utc))
            .ToOffset(TimeSpan.FromHours(1)).ToString("ddMMyy", CultureInfo.InvariantCulture);
}
