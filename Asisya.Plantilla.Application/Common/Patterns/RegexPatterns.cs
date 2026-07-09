using System.Text.RegularExpressions;

namespace Asisya.Plantilla.Application.Common.Patterns
{
    public static class RegexPatterns
    {
        public static readonly Regex Email = new(
            @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        public static readonly Regex ColombianMobilePhone = new(
            @"^3\d{9}$",
            RegexOptions.Compiled);

        public static readonly Regex ColombianIdCard = new(
            @"^[1-9]\d{6,9}$",
            RegexOptions.Compiled);

        public static readonly Regex SecurePassword = new(
            @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$",
            RegexOptions.Compiled);

        public static readonly Regex PersonName = new(
            @"^[a-zA-ZÀ-ÿ\u00f1\u00d1\s]{2,50}$",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        public static readonly Regex OnlyDigits = new(
            @"^\d+$",
            RegexOptions.Compiled);

        public static readonly Regex IpAddress = new(
            @"^(?:(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.){3}(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)$",
            RegexOptions.Compiled);

        public static readonly Regex Username = new(
            @"^[a-zA-ZÀ-ÿ\u00f1\u00d1]+\.([a-zA-ZÀ-ÿ\u00f1\u00d1]+)$",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);
    }
}
