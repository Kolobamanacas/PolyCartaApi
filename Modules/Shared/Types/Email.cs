using System.Diagnostics.CodeAnalysis;
using System.Net.Mail;
using System.Text.Json.Serialization;

namespace PolyCartaApi.Modules.Shared.Types;

[JsonConverter(typeof(EmailJsonConverter))]
internal sealed record Email
{
    public const int MaxLength = 320;

    private Email(string value)
    {
        Value = value;
    }

    public string Value { get; }

    public static Email Parse(string value)
    {
        return TryParse(value, out var email)
            ? email
            : throw new FormatException("Invalid email address.");
    }

    public static bool TryParse(string? value, [NotNullWhen(true)] out Email? email)
    {
        email = null;

        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        var normalized = value.Trim().ToLowerInvariant();

        if (normalized.Length > MaxLength
            || !MailAddress.TryCreate(normalized, out var address)
            || address.Address != normalized)
        {
            return false;
        }

        email = new Email(normalized);
        return true;
    }

    public override string ToString()
    {
        return Value;
    }
}
