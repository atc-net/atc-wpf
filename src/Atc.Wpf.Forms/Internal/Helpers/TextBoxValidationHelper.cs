// ReSharper disable ConvertIfStatementToSwitchStatement
namespace Atc.Wpf.Forms.Internal.Helpers;

internal static class TextBoxValidationHelper
{
    [SuppressMessage("Design", "MA0051:Method is too long", Justification = "OK.")]
    public static (bool IsValid, string ErrorMessage) Validate(
        TextBoxValidationRuleType validationRule,
        string? value,
        bool allowNull = false)
    {
        if (allowNull &&
            string.IsNullOrEmpty(value))
        {
            return (IsValid: true, ErrorMessage: string.Empty);
        }

        var isValid = true;
        var errorMessage = string.Empty;

        switch (validationRule)
        {
            case TextBoxValidationRuleType.None:
                break;
            case TextBoxValidationRuleType.Email:
                if (!value!.IsEmailAddress())
                {
                    isValid = false;
                    errorMessage = Validations.InvalidEmailAddress;
                }

                break;
            case TextBoxValidationRuleType.Ftp:
                ValidateFtpOrFtps(value, ref isValid, ref errorMessage, allowFtp: true, allowFtps: false);
                break;
            case TextBoxValidationRuleType.Ftps:
                ValidateFtpOrFtps(value, ref isValid, ref errorMessage, allowFtp: false, allowFtps: true);
                break;
            case TextBoxValidationRuleType.FtpOrFtps:
                ValidateFtpOrFtps(value, ref isValid, ref errorMessage, allowFtp: true, allowFtps: true);
                break;
            case TextBoxValidationRuleType.Http:
                ValidateHttpOrHttps(value, ref isValid, ref errorMessage, allowHttp: true, allowHttps: false);
                break;
            case TextBoxValidationRuleType.Https:
                ValidateHttpOrHttps(value, ref isValid, ref errorMessage, allowHttp: false, allowHttps: true);
                break;
            case TextBoxValidationRuleType.HttpOrHttps:
                ValidateHttpOrHttps(value, ref isValid, ref errorMessage, allowHttp: true, allowHttps: true);
                break;
            case TextBoxValidationRuleType.HexRGB:
                ValidateHexRgb(value, ref isValid, ref errorMessage);
                break;
            case TextBoxValidationRuleType.HexARGB:
                ValidateHexArgb(value, ref isValid, ref errorMessage);
                break;
            case TextBoxValidationRuleType.IPAddress:
                ValidateHostOrIp(value, ref isValid, ref errorMessage, allowV4: true, allowV6: true, allowHostname: false);
                break;
            case TextBoxValidationRuleType.IPv4Address:
                ValidateHostOrIp(value, ref isValid, ref errorMessage, allowV4: true, allowV6: false, allowHostname: false);
                break;
            case TextBoxValidationRuleType.IPv6Address:
                ValidateHostOrIp(value, ref isValid, ref errorMessage, allowV4: false, allowV6: true, allowHostname: false);
                break;
            case TextBoxValidationRuleType.Hostname:
                ValidateHostOrIp(value, ref isValid, ref errorMessage, allowV4: false, allowV6: false, allowHostname: true);
                break;
            case TextBoxValidationRuleType.IPv4AddressOrHostname:
                ValidateHostOrIp(value, ref isValid, ref errorMessage, allowV4: true, allowV6: false, allowHostname: true);
                break;
            case TextBoxValidationRuleType.IPv6AddressOrHostname:
                ValidateHostOrIp(value, ref isValid, ref errorMessage, allowV4: false, allowV6: true, allowHostname: true);
                break;
            case TextBoxValidationRuleType.IPAddressOrHostname:
                ValidateHostOrIp(value, ref isValid, ref errorMessage, allowV4: true, allowV6: true, allowHostname: true);
                break;
            case TextBoxValidationRuleType.OpcTcp:
                ValidateOpcTcp(value, ref isValid, ref errorMessage);
                break;
            case TextBoxValidationRuleType.Tcp:
                ValidateTcp(value, ref isValid, ref errorMessage);
                break;
            case TextBoxValidationRuleType.Udp:
                ValidateUdp(value, ref isValid, ref errorMessage);
                break;
            case TextBoxValidationRuleType.PasswordWeak:
                ValidatePasswordStrength(value, PasswordStrengthLevel.Weak, ref isValid, ref errorMessage);
                break;
            case TextBoxValidationRuleType.PasswordMedium:
                ValidatePasswordStrength(value, PasswordStrengthLevel.Medium, ref isValid, ref errorMessage);
                break;
            case TextBoxValidationRuleType.PasswordStrong:
                ValidatePasswordStrength(value, PasswordStrengthLevel.Strong, ref isValid, ref errorMessage);
                break;
            case TextBoxValidationRuleType.MacAddress:
                ValidateMacAddress(value, ref isValid, ref errorMessage);
                break;
            case TextBoxValidationRuleType.IPv4Cidr:
                ValidateIPv4Cidr(value, ref isValid, ref errorMessage);
                break;
            default:
                throw new SwitchCaseDefaultException(validationRule);
        }

        return (isValid, errorMessage);
    }

    private static void ValidateFtpOrFtps(
        string? value,
        ref bool isValid,
        ref string errorMessage,
        bool allowFtp,
        bool allowFtps)
    {
        var validation = new UriAttribute(
            required: true,
            allowHttp: false,
            allowHttps: false,
            allowFtp: allowFtp,
            allowFtps: allowFtps,
            allowFile: false,
            allowOpcTcp: false);
        if (validation.IsValid(value))
        {
            return;
        }

        isValid = false;
        errorMessage = Validations.InvalidFtpUrl;
    }

    private static void ValidateHttpOrHttps(
        string? value,
        ref bool isValid,
        ref string errorMessage,
        bool allowHttp,
        bool allowHttps)
    {
        var validation = new UriAttribute(
            required: true,
            allowHttp: allowHttp,
            allowHttps: allowHttps,
            allowFtp: false,
            allowFtps: false,
            allowFile: false,
            allowOpcTcp: false);
        if (validation.IsValid(value))
        {
            return;
        }

        isValid = false;
        errorMessage = allowHttp
            ? Validations.InvalidHttpUrl
            : Validations.InvalidHttpsUrl;
    }

    private static void ValidateMacAddress(
        string? value,
        ref bool isValid,
        ref string errorMessage)
    {
        var digits = (value ?? string.Empty)
            .Trim()
            .Replace("-", string.Empty, StringComparison.Ordinal)
            .Replace(":", string.Empty, StringComparison.Ordinal)
            .Replace(".", string.Empty, StringComparison.Ordinal);
        if (digits.Length == 12 &&
            digits.All(char.IsAsciiHexDigit))
        {
            return;
        }

        isValid = false;
        errorMessage = Validations.InvalidMacAddress;
    }

    private static void ValidateIPv4Cidr(
        string? value,
        ref bool isValid,
        ref string errorMessage)
    {
        var ranges = (value ?? string.Empty).Split([',', ';'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (ranges.Length > 0 &&
            ranges.All(IsIPv4Cidr))
        {
            return;
        }

        isValid = false;
        errorMessage = Validations.InvalidIPv4Cidr;
    }

    private static bool IsIPv4Cidr(string value)
    {
        var parts = value.Split('/', StringSplitOptions.TrimEntries);
        return parts.Length == 2 &&
               System.Net.IPAddress.TryParse(parts[0], out var address) &&
               address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork &&
               int.TryParse(parts[1], System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var prefixLength) &&
               prefixLength <= 32;
    }

    private static void ValidateHexRgb(
        string? value,
        ref bool isValid,
        ref string errorMessage)
    {
        const string pattern = @"^#?([0-9A-Fa-f]{6})$";

        if (!string.IsNullOrEmpty(value) &&
            Regex.IsMatch(
                value,
                pattern,
                RegexOptions.ExplicitCapture,
                TimeSpan.FromSeconds(1)))
        {
            return;
        }

        isValid = false;
        errorMessage = Validations.InvalidHexRgb;
    }

    private static void ValidateHexArgb(
        string? value,
        ref bool isValid,
        ref string errorMessage)
    {
        const string pattern = @"^#?([0-9A-Fa-f]{8})$";

        if (!string.IsNullOrEmpty(value) &&
            Regex.IsMatch(
                value,
                pattern,
                RegexOptions.ExplicitCapture,
                TimeSpan.FromSeconds(1)))
        {
            return;
        }

        isValid = false;
        errorMessage = Validations.InvalidHexArgb;
    }

    private static void ValidateHostOrIp(
        string? value,
        ref bool isValid,
        ref string errorMessage,
        bool allowV4,
        bool allowV6,
        bool allowHostname)
    {
        if (!string.IsNullOrEmpty(value))
        {
            if (allowV4 && value.IsIPv4Address())
            {
                return;
            }

            if (allowV6 && value.IsIPv6Address())
            {
                return;
            }

            // A dotted-numeric string (e.g. "192.168.0.27") is syntactically a valid
            // host name, so an IP address is explicitly excluded here; IP input is only
            // accepted via the allowV4/allowV6 branches above.
            if (allowHostname && value.IsHostName() && !value.IsIPAddress())
            {
                return;
            }
        }

        isValid = false;

        if (!allowHostname)
        {
            errorMessage = Validations.InvalidIpAddres;
        }
        else if (allowV4 || allowV6)
        {
            errorMessage = Validations.InvalidHostnameOrIpAddress;
        }
        else
        {
            errorMessage = Validations.InvalidHostname;
        }
    }

    private static void ValidateOpcTcp(
        string? value,
        ref bool isValid,
        ref string errorMessage)
    {
        var validation = new UriAttribute(
            required: true,
            allowHttp: false,
            allowHttps: false,
            allowFtp: false,
            allowFtps: false,
            allowFile: false,
            allowOpcTcp: true);
        if (validation.IsValid(value))
        {
            return;
        }

        isValid = false;
        errorMessage = Validations.InvalidOpcUaUrl;
    }

    private static void ValidateTcp(
        string? value,
        ref bool isValid,
        ref string errorMessage)
        => ValidateScheme(value, "tcp", Validations.InvalidTcpUrl, ref isValid, ref errorMessage);

    /// <summary>
    /// There is no UDP-specific message, so the TCP one is reused.
    /// </summary>
    private static void ValidateUdp(
        string? value,
        ref bool isValid,
        ref string errorMessage)
        => ValidateScheme(value, "udp", Validations.InvalidTcpUrl, ref isValid, ref errorMessage);

    private static void ValidateScheme(
        string? value,
        string scheme,
        string invalidMessage,
        ref bool isValid,
        ref string errorMessage)
    {
        if (Uri.TryCreate(value, UriKind.Absolute, out var uri) &&
            string.Equals(uri.Scheme, scheme, StringComparison.OrdinalIgnoreCase) &&
            !string.IsNullOrEmpty(uri.Host))
        {
            return;
        }

        isValid = false;
        errorMessage = invalidMessage;
    }

    private static void ValidatePasswordStrength(
        string? value,
        PasswordStrengthLevel strengthLevel,
        ref bool isValid,
        ref string errorMessage)
    {
        if (string.IsNullOrEmpty(value))
        {
            isValid = false;
            errorMessage = Validations.PasswordTooShort;
            return;
        }

        var error = strengthLevel switch
        {
            PasswordStrengthLevel.Weak => ValidateWeakPassword(value),
            PasswordStrengthLevel.Medium => ValidateMediumPassword(value),
            PasswordStrengthLevel.Strong => ValidateStrongPassword(value),
            _ => null,
        };

        if (error is not null)
        {
            isValid = false;
            errorMessage = error;
        }
    }

    private static string? ValidateWeakPassword(string value)
        => value.Length >= 6 ? null : Validations.PasswordTooShort;

    private static string? ValidateMediumPassword(string value)
    {
        if (value.Length < 8)
        {
            return Validations.PasswordTooShort;
        }

        var hasUpperCase = value.Any(char.IsUpper);
        var hasLowerCase = value.Any(char.IsLower);
        return hasUpperCase && hasLowerCase ? null : Validations.PasswordNeedsMixedCase;
    }

    private static string? ValidateStrongPassword(string value)
    {
        if (value.Length < 12)
        {
            return Validations.PasswordTooShort;
        }

        var hasUpperCase = value.Any(char.IsUpper);
        var hasLowerCase = value.Any(char.IsLower);
        if (!hasUpperCase || !hasLowerCase)
        {
            return Validations.PasswordNeedsMixedCase;
        }

        if (!value.Any(char.IsDigit))
        {
            return Validations.PasswordNeedsDigit;
        }

        return value.Any(c => !char.IsLetterOrDigit(c)) ? null : Validations.PasswordNeedsSpecialChar;
    }
}