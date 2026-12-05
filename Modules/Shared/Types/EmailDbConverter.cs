using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace PolyCartaApi.Modules.Shared.Types;

internal sealed class EmailDbConverter() : ValueConverter<Email, string>(
    email => email.Value,
    value => Email.Parse(value));
