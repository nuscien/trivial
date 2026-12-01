#if !NETFRAMEWORK
using System;
using System.Globalization;
using System.Numerics;
using System.Text.Json;
using System.Text.Json.Serialization;
using Trivial.Maths;

namespace Trivial.Geography;

internal sealed class GenericGeolocationConverterFactory : JsonConverterFactory
{
    public override bool CanConvert(Type typeToConvert)
    {
        if (!typeToConvert.IsGenericType) return false;
        var definition = typeToConvert.GetGenericTypeDefinition();
        return definition == typeof(Geolocation<>) || definition == typeof(Geolocation<>.Model);
    }

    public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
    {
        var converter = typeToConvert.GetGenericTypeDefinition() == typeof(Geolocation<>)
            ? typeof(GenericGeolocationValueConverter<>)
            : typeof(GenericGeolocationModelConverter<>);
        return (JsonConverter)Activator.CreateInstance(converter.MakeGenericType(typeToConvert.GetGenericArguments()));
    }
}

internal static class GenericGeolocationJson<T> where T : struct, IFloatingPoint<T>
{
    internal static (T Latitude, T Longitude, T? Altitude, T? RadiusDeviation, T? AltitudeDeviation, string Description) Read(ref Utf8JsonReader reader)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var root = document.RootElement;
        if (root.ValueKind != JsonValueKind.Object) throw new JsonException("A geolocation must be a JSON object.");
        var latitude = ReadNumber(root, "latitude", true);
        var longitude = ReadNumber(root, "longitude", true);
        string description = null;
        if (root.TryGetProperty("desc", out var desc) && desc.ValueKind != JsonValueKind.Null)
        {
            if (desc.ValueKind != JsonValueKind.String) throw new JsonException("The desc property must be a string.");
            description = desc.GetString()?.Trim();
        }
        return (latitude.Value, longitude.Value, ReadNumber(root, "altitude", false), ReadNumber(root, "deviation", false), ReadNumber(root, "altitudeDeviation", false), description);
    }

    private static T? ReadNumber(JsonElement root, string name, bool required)
    {
        if (!root.TryGetProperty(name, out var element) || element.ValueKind == JsonValueKind.Null)
        {
            if (required) throw new JsonException($"The {name} property is required.");
            return null;
        }
        if (element.ValueKind != JsonValueKind.Number) throw new JsonException($"The {name} property must be a number.");
        if (!T.TryParse(element.GetRawText(), NumberStyles.Float, CultureInfo.InvariantCulture, out var value) || !T.IsFinite(value))
            throw new JsonException($"The {name} property is not a finite {typeof(T).Name} value.");
        return value;
    }

    internal static void Write(Utf8JsonWriter writer, T latitude, T longitude, T? altitude, T? radiusDeviation, T? altitudeDeviation, string description)
    {
        writer.WriteStartObject();
        WriteNumber(writer, "latitude", latitude);
        WriteNumber(writer, "longitude", longitude);
        if (altitude.HasValue) WriteNumber(writer, "altitude", altitude.Value);
        if (!string.IsNullOrWhiteSpace(description)) writer.WriteString("desc", description);
        if (radiusDeviation.HasValue) WriteNumber(writer, "deviation", radiusDeviation.Value);
        if (altitudeDeviation.HasValue) WriteNumber(writer, "altitudeDeviation", altitudeDeviation.Value);
        writer.WriteEndObject();
    }

    private static void WriteNumber(Utf8JsonWriter writer, string name, T value)
    {
        if (!T.IsFinite(value)) throw new JsonException($"The {name} property must be finite.");
        writer.WritePropertyName(name);
        writer.WriteRawValue(value.ToString(null, CultureInfo.InvariantCulture));
    }
}

internal sealed class GenericGeolocationValueConverter<T> : JsonConverter<Geolocation<T>> where T : struct, IFloatingPoint<T>
{
    public override Geolocation<T> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var fields = GenericGeolocationJson<T>.Read(ref reader);
        return new Geolocation<T>(new Angle<T>(fields.Latitude, Angle.LatitudeBoundary), new Angle<T>(fields.Longitude, Angle.LongitudeBoundary), fields.Altitude, fields.Description, fields.RadiusDeviation, fields.AltitudeDeviation);
    }

    public override void Write(Utf8JsonWriter writer, Geolocation<T> value, JsonSerializerOptions options)
        => GenericGeolocationJson<T>.Write(writer, value.Latitude.Degrees, value.Longitude.Degrees, value.Altitude, value.RadiusDeviation, value.AltitudeDeviation, value.Description);
}

internal sealed class GenericGeolocationModelConverter<T> : JsonConverter<Geolocation<T>.Model> where T : struct, IFloatingPoint<T>
{
    public override Geolocation<T>.Model Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null) return null;
        var fields = GenericGeolocationJson<T>.Read(ref reader);
        return new Geolocation<T>.Model(new Angle<T>.Model(fields.Latitude, Angle.LatitudeBoundary), new Angle<T>.Model(fields.Longitude, Angle.LongitudeBoundary), fields.Description)
        {
            Altitude = fields.Altitude,
            RadiusDeviation = fields.RadiusDeviation,
            AltitudeDeviation = fields.AltitudeDeviation
        };
    }

    public override void Write(Utf8JsonWriter writer, Geolocation<T>.Model value, JsonSerializerOptions options)
    {
        if (value is null) { writer.WriteNullValue(); return; }
        GenericGeolocationJson<T>.Write(writer, value.Latitude.Degrees, value.Longitude.Degrees, value.Altitude, value.RadiusDeviation, value.AltitudeDeviation, value.Description);
    }
}
#endif
