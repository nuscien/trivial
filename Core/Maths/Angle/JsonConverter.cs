using System;
using System.Globalization;
using System.Numerics;
using System.Text.Json;
using System.Text.Json.Serialization;
using Trivial.Text;

namespace Trivial.Maths;

/// <summary>
/// Json angle struct converter.
/// </summary>
sealed class JsonAngleConverter : JsonConverter<Angle>
{
    /// <inheritdoc />
    public override Angle Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        JsonValues.SkipComments(ref reader);
        return reader.TokenType switch
        {
            JsonTokenType.Number => reader.GetDecimal(),
            JsonTokenType.String => JsonNumberConverter.ParseNumber(ref reader, decimal.Parse),
            _ => throw new JsonException($"The token type is {reader.TokenType} but expect number.")
        };
    }

    /// <inheritdoc />
    public override void Write(Utf8JsonWriter writer, Angle value, JsonSerializerOptions options)
    {
        writer.WriteNumberValue(value.DegreesDecimal);
    }
}

/// <summary>
/// Json angle model converter.
/// </summary>
sealed class JsonAngleModelConverter : JsonConverter<Angle.Model>
{
    /// <inheritdoc />
    public override Angle.Model Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        JsonValues.SkipComments(ref reader);
        var num = reader.TokenType switch
        {
            JsonTokenType.Null => null,
            JsonTokenType.Number => reader.GetDouble(),
            JsonTokenType.String => JsonNumberConverter.ParseNullableNumber(ref reader, double.Parse),
            _ => throw new JsonException($"The token type is {reader.TokenType} but expect number.")
        };
        return num.HasValue ? new Angle.Model(num.Value) : null;
    }

    /// <inheritdoc />
    public override void Write(Utf8JsonWriter writer, Angle.Model value, JsonSerializerOptions options)
    {
        if (value is null) writer.WriteNullValue();
        else writer.WriteNumberValue(value.Degrees);
    }
}

#if !NETFRAMEWORK
sealed class JsonGenericAngleConverterFactory : JsonConverterFactory
{
    public override bool CanConvert(Type typeToConvert)
    {
        if (!typeToConvert.IsGenericType) return false;
        var definition = typeToConvert.GetGenericTypeDefinition();
        return definition == typeof(Angle<>) || definition == typeof(Angle<>.Model);
    }

    public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
    {
        var definition = typeToConvert.GetGenericTypeDefinition();
        var converterDefinition = definition == typeof(Angle<>)
            ? typeof(JsonGenericAngleConverter<>)
            : typeof(JsonGenericAngleModelConverter<>);
        return (JsonConverter)Activator.CreateInstance(converterDefinition.MakeGenericType(typeToConvert.GetGenericArguments()));
    }
}

sealed class JsonGenericAngleConverter<T> : JsonConverter<Angle<T>>
    where T : IFloatingPoint<T>
{
    public override Angle<T> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        JsonValues.SkipComments(ref reader);
        return new(ReadDegrees(ref reader));
    }

    public override void Write(Utf8JsonWriter writer, Angle<T> value, JsonSerializerOptions options)
        => writer.WriteRawValue(value.Degrees.ToString(null, CultureInfo.InvariantCulture));

    private static T ReadDegrees(ref Utf8JsonReader reader)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var element = document.RootElement;
        var text = element.ValueKind == JsonValueKind.String ? element.GetString() : element.GetRawText();
        return T.Parse(text, CultureInfo.InvariantCulture);
    }
}

sealed class JsonGenericAngleModelConverter<T> : JsonConverter<Angle<T>.Model>
    where T : IFloatingPoint<T>
{
    public override Angle<T>.Model Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        JsonValues.SkipComments(ref reader);
        if (reader.TokenType == JsonTokenType.Null) return null;
        return new Angle<T>.Model(ReadDegrees(ref reader));
    }

    public override void Write(Utf8JsonWriter writer, Angle<T>.Model value, JsonSerializerOptions options)
    {
        if (value is null) writer.WriteNullValue();
        else writer.WriteRawValue(value.Degrees.ToString(null, CultureInfo.InvariantCulture));
    }

    private static T ReadDegrees(ref Utf8JsonReader reader)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var element = document.RootElement;
        var text = element.ValueKind == JsonValueKind.String ? element.GetString() : element.GetRawText();
        return T.Parse(text, CultureInfo.InvariantCulture);
    }
}
#endif
