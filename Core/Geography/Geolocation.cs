using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using Trivial.Maths;
using Trivial.Text;

namespace Trivial.Geography;

/// <summary>
/// Latitude regions.
/// </summary>
public enum LatitudeRegions : byte
{
    /// <summary>
    /// The equator.
    /// </summary>
    Equator = 0,

    /// <summary>
    /// North latitudes.
    /// </summary>
    North = 1,

    /// <summary>
    /// South latitudes.
    /// </summary>
    South = 2
}

/// <summary>
/// Longitude regions.
/// </summary>
public enum LongitudeRegions : byte
{
    /// <summary>
    /// Prime meridian.
    /// </summary>
    PrimeMeridian = 0,

    /// <summary>
    /// East longitude.
    /// </summary>
    East = 1,

    /// <summary>
    /// West longitude.
    /// </summary>
    West = 2,

    /// <summary>
    /// Calendar line.
    /// </summary>
    Antimeridian = 3
}

/// <summary>
/// The axis of geographic coordinates.
/// </summary>
public enum GeoCoordinateAxis
{
    /// <summary>
    /// The angle is not latitude nor longitude.
    /// </summary>
    None = 0,

    /// <summary>
    /// Latitude.
    /// </summary>
    Latitude = 1,

    /// <summary>
    /// Longitude with signed range -180 to 180 degrees.
    /// </summary>
    SignedLongitude = 2,

    /// <summary>
    /// Longitude with unsigned range 0 to 360 degrees.
    /// </summary>
    UnsignedLongitude = 3,
}

/// <summary>
/// Geolocation with latitude, longitude and optional altitude.
/// Coordinates are normalized to latitude [-90, 90] and signed longitude (-180, 180].
/// </summary>
[JsonConverter(typeof(ValueConverter))]
[Guid("A40A530E-0D87-4CF7-BF00-184BB18F614E")]
public struct Geolocation : IEquatable<Geolocation>
{
    /// <summary>
    /// The JSON converter for enum. The output will be an integer value.
    /// </summary>
    internal class ValueConverter : JsonConverter<Geolocation>
    {
        /// <inheritdoc />
        public override Geolocation Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.StartObject) throw new JsonException($"The token type is {reader.TokenType} but expect an object.");
            var json = JsonObjectNode.ParseValue(ref reader) ?? throw new JsonException("Parse JSON failed.");
            if (!json.TryGetDoubleValue("longitude", out var longitude) || !json.TryGetDoubleValue("latitude", out var latitude))
                throw new JsonException("longitude and latitude are required.");
            return new(new Angle(latitude, Angle.LatitudeBoundary), new Angle(longitude, Angle.LongitudeBoundary), json.TryGetDoubleValue("altitude", false), json.TryGetStringTrimmedValue("desc"), json.TryGetDoubleValue("deviation"), json.TryGetDoubleValue("altitudeDeviation"));
        }

        /// <inheritdoc />
        public override void Write(Utf8JsonWriter writer, Geolocation value, JsonSerializerOptions options)
        {
            writer.WriteStartObject();
            writer.WriteNumber("latitude", value.Latitude.Degrees);
            writer.WriteNumber("longitude", value.Longitude.Degrees);
            if (value.Altitude.HasValue) writer.WriteNumber("altitude", value.Altitude.Value);
            if (!string.IsNullOrWhiteSpace(value.Description)) writer.WriteString("desc", value.Description);
            if (value.RadiusDeviation.HasValue) writer.WriteNumber("deviation", value.RadiusDeviation.Value);
            if (value.AltitudeDeviation.HasValue) writer.WriteNumber("altitudeDeviation", value.AltitudeDeviation.Value);
            writer.WriteEndObject();
        }
    }

    /// <summary>
    /// The JSON converter for enum. The output will be an integer value.
    /// </summary>
    internal class ModelConverter : JsonConverter<Model>
    {
        /// <inheritdoc />
        public override Model Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.StartObject) throw new JsonException($"The token type is {reader.TokenType} but expect an object.");
            var json = JsonObjectNode.ParseValue(ref reader) ?? throw new JsonException("Parse JSON failed.");
            if (!json.TryGetDoubleValue("longitude", out var longitude) || !json.TryGetDoubleValue("latitude", out var latitude))
                throw new JsonException("longitude and latitude are required.");
            var model = new Model(new Angle.Model(latitude), new Angle.Model(longitude), json.TryGetStringTrimmedValue("desc"));
            if (json.TryGetDoubleValue("altitude", out longitude))
                model.Altitude = longitude;
            if (json.TryGetDoubleValue("deviation", out longitude))
                model.RadiusDeviation = longitude;
            if (json.TryGetDoubleValue("altitudeDeviation", out longitude))
                model.AltitudeDeviation = longitude;
            return model;
        }

        /// <inheritdoc />
        public override void Write(Utf8JsonWriter writer, Model value, JsonSerializerOptions options)
        {
            if (value is null)
            {
                writer.WriteNullValue();
                return;
            }

            writer.WriteStartObject();
            writer.WriteNumber("latitude", value.Latitude.Degrees);
            writer.WriteNumber("longitude", value.Longitude.Degrees);
            if (value.Altitude.HasValue) writer.WriteNumber("altitude", value.Altitude.Value);
            if (!string.IsNullOrWhiteSpace(value.Description)) writer.WriteString("desc", value.Description);
            if (value.RadiusDeviation.HasValue) writer.WriteNumber("deviation", value.RadiusDeviation.Value);
            if (value.AltitudeDeviation.HasValue) writer.WriteNumber("altitudeDeviation", value.AltitudeDeviation.Value);
            writer.WriteEndObject();
        }
    }

    /// <summary>
    /// The geolocation model.
    /// </summary>
    [JsonConverter(typeof(ModelConverter))]
    [Guid("818D8EC5-8E16-4210-AB69-AAF8AD70FCAF")]
    public class Model
    {
        /// <summary>
        /// Initializes a new instance of the Model class.
        /// </summary>
        public Model()
        {
            Latitude = new Angle.Model(Angle.LatitudeBoundary);
            Longitude = new Angle.Model(Angle.LongitudeBoundary);
            Altitude = null;
        }

        /// <summary>
        /// Initializes a new instance of the Model class.
        /// </summary>
        /// <param name="latitude">The latitude to copy and normalize.</param>
        /// <param name="longitude">The longitude to copy and normalize to the signed interval.</param>
        /// <param name="desc">The optional description.</param>
        /// <exception cref="ArgumentNullException">Either coordinate is null.</exception>
        public Model(Angle.Model latitude, Angle.Model longitude, string desc = null)
        {
            if (latitude is null) throw new ArgumentNullException(nameof(latitude));
            if (longitude is null) throw new ArgumentNullException(nameof(longitude));
            Latitude = latitude.CopyWithBoundary(Angle.LatitudeBoundary, !IsCoordinateNormalized(latitude, false));
            Longitude = longitude.CopyWithBoundary(Angle.LongitudeBoundary, !IsCoordinateNormalized(longitude, true));
            Altitude = null;
            Description = desc;
        }

        /// <summary>
        /// Initializes a new instance of the Model class.
        /// </summary>
        /// <param name="latitude">The latitude to copy and normalize.</param>
        /// <param name="longitude">The longitude to copy and normalize to the signed interval.</param>
        /// <param name="altitude">The altitude.</param>
        /// <param name="desc">The optional description.</param>
        /// <exception cref="ArgumentNullException">Either coordinate is null.</exception>
        public Model(Angle.Model latitude, Angle.Model longitude, double altitude, string desc = null)
            : this(latitude, longitude, desc)
        {
            Altitude = double.IsNaN(altitude) ? null : altitude;
        }

        /// <summary>
        /// Gets the mutable latitude, constrained to [-90, 90].
        /// </summary>
        public Angle.Model Latitude { get; }

        /// <summary>
        /// Gets the mutable signed longitude, constrained to (-180, 180].
        /// </summary>
        public Angle.Model Longitude { get; }

        /// <summary>
        /// Gets or sets the radius deviation in meters.
        /// </summary>
        public double? RadiusDeviation { get; set; }

        /// <summary>
        /// Gets or sets the altitude.
        /// </summary>
        public double? Altitude { get; set; }

        /// <summary>
        /// Gets or sets the altitude deviation in meters.
        /// </summary>
        public double? AltitudeDeviation { get; set; }

        /// <summary>
        /// Gets or sets the place description.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Tests if the given altitude is in the deviation of this instance.
        /// </summary>
        /// <param name="value">The altitude to test.</param>
        /// <returns><c>true</c> if they are in the same altitude; otherwise, <c>false</c>.</returns>
        public bool IsAltitude(double value)
        {
            if (!Altitude.HasValue) return true;
            if (!AltitudeDeviation.HasValue || AltitudeDeviation == 0) return Altitude == value;
            var min = Altitude.Value - AltitudeDeviation.Value;
            var max = Altitude.Value + AltitudeDeviation.Value;
            return Math.Min(min, max) <= value && value <= Math.Max(min, max);
        }

        /// <summary>
        /// Returns the hash code for this instance.
        /// </summary>
        /// <returns>A 32-bit signed integer that is the hash code for this instance.</returns>
        public override int GetHashCode()
            => GetCoordinateHashCode(Latitude, Longitude, Altitude, RadiusDeviation, AltitudeDeviation);

        /// <summary>
        /// Indicates whether the current object is equal to another object of the same type.
        /// </summary>
        /// <returns>
        /// true if the current object is equal to the <paramref name="other"/> parameter; otherwise, false.
        /// </returns>
        /// <param name="other">An object to compare with this object.</param>
        public bool Equals(Geolocation other)
            => Latitude == other.Latitude && Longitude == other.Longitude && Altitude == other.Altitude && RadiusDeviation == other.RadiusDeviation && AltitudeDeviation == other.AltitudeDeviation;

        /// <summary>
        /// Indicates whether the current object is equal to another object of the same type.
        /// </summary>
        /// <returns>
        /// true if the current object is equal to the <paramref name="other"/> parameter; otherwise, false.
        /// </returns>
        /// <param name="other">An object to compare with this object.</param>
        public bool Equals(Model other)
            => other is not null && Latitude == other.Latitude && Longitude == other.Longitude && Altitude == other.Altitude && RadiusDeviation == other.RadiusDeviation && AltitudeDeviation == other.AltitudeDeviation;

        /// <summary>
        /// Indicates whether the current object is equal to another object of the same type.
        /// </summary>
        /// <returns>
        /// true if the current object is equal to the <paramref name="other"/> parameter; otherwise, false.
        /// </returns>
        /// <param name="other">An object to compare with this object.</param>
        public override bool Equals(object other)
        {
            if (other == null) return false;
            if (other is Geolocation l) return Latitude == l.Latitude && Longitude == l.Longitude && Altitude == l.Altitude && RadiusDeviation == l.RadiusDeviation && AltitudeDeviation == l.AltitudeDeviation;
            if (other is Model m) return Latitude == m.Latitude && Longitude == m.Longitude && Altitude == m.Altitude && RadiusDeviation == m.RadiusDeviation && AltitudeDeviation == m.AltitudeDeviation;
            return false;
        }

        /// <summary>
        /// Returns the geolocation string value of this instance.
        /// </summary>
        /// <returns>A System.String containing this geolocation instance.</returns>
        public override string ToString()
        {
            if (!Altitude.HasValue) return string.Format("Latitude = {0}; Longtitude = {1}", Latitude, Longitude);
            return string.Format("Latitude = {0}; Longtitude = {1}; Altitude = {2}m", Latitude, Longitude, Altitude.Value);
        }

        /// <summary>
        /// Compares two longitudes to indicate if they are same.
        /// leftValue == rightValue
        /// </summary>
        /// <param name="leftValue">The left value to compare.</param>
        /// <param name="rightValue">The right value to compare.</param>
        /// <returns><c>true</c> if they are same; otherwise, <c>false</c>.</returns>
        public static bool operator ==(Model leftValue, Geolocation rightValue)
            => leftValue is not null && leftValue.Equals(rightValue);

        /// <summary>
        /// Compares two longitudes to indicate if they are same.
        /// leftValue == rightValue
        /// </summary>
        /// <param name="leftValue">The left value to compare.</param>
        /// <param name="rightValue">The right value to compare.</param>
        /// <returns><c>true</c> if they are same; otherwise, <c>false</c>.</returns>
        public static bool operator ==(Model leftValue, Model rightValue)
        {
            if (ReferenceEquals(leftValue, rightValue)) return true;
            return leftValue is not null && leftValue.Equals(rightValue);
        }

        /// <summary>
        /// Compares two longitudes to indicate if they are different.
        /// leftValue != rightValue
        /// </summary>
        /// <param name="leftValue">The left value to compare.</param>
        /// <param name="rightValue">The right value to compare.</param>
        /// <returns><c>true</c> if they are different; otherwise, <c>false</c>.</returns>
        public static bool operator !=(Model leftValue, Geolocation rightValue)
            => leftValue is null || !leftValue.Equals(rightValue);

        /// <summary>
        /// Compares two longitudes to indicate if they are different.
        /// leftValue != rightValue
        /// </summary>
        /// <param name="leftValue">The left value to compare.</param>
        /// <param name="rightValue">The right value to compare.</param>
        /// <returns><c>true</c> if they are different; otherwise, <c>false</c>.</returns>
        public static bool operator !=(Model leftValue, Model rightValue)
        {
            if (ReferenceEquals(leftValue, rightValue)) return false;
            return leftValue is null || !leftValue.Equals(rightValue);
        }
    }

    /// <summary>
    /// Initializes a new instance of the Geolocation class.
    /// </summary>
    /// <param name="latitude">The latitude.</param>
    /// <param name="longitude">The longitude.</param>
    /// <param name="desc">The place description.</param>
    /// <param name="radiusDeviation">The radius deviation in meters.</param>
    public Geolocation(Angle latitude, Angle longitude, string desc = null, double? radiusDeviation = null)
    {
        Latitude = NormalizeCoordinate(latitude, false);
        Longitude = NormalizeCoordinate(longitude, true);
        Altitude = null;
        RadiusDeviation = radiusDeviation;
        AltitudeDeviation = null;
        Description = desc;
    }

    /// <summary>
    /// Initializes a new instance of the Geolocation class.
    /// </summary>
    /// <param name="latitude">The latitude.</param>
    /// <param name="longitude">The longitude.</param>
    /// <param name="altitude">The altitude.</param>
    /// <param name="radiusDeviation">The radius deviation in meters.</param>
    /// <param name="altitudeDeviation">The altitude deviation in meters.</param>
    public Geolocation(Angle latitude, Angle longitude, double altitude, double radiusDeviation, double? altitudeDeviation = null) : this(latitude, longitude, altitude, null, radiusDeviation, altitudeDeviation)
    {
    }

    /// <summary>
    /// Initializes a new instance of the Geolocation class.
    /// </summary>
    /// <param name="latitude">The latitude.</param>
    /// <param name="longitude">The longitude.</param>
    /// <param name="altitude">The altitude.</param>
    /// <param name="desc">The place description.</param>
    /// <param name="radiusDeviation">The radius deviation in meters.</param>
    /// <param name="altitudeDeviation">The altitude deviation in meters.</param>
    public Geolocation(Angle latitude, Angle longitude, double altitude, string desc = null, double? radiusDeviation = null, double? altitudeDeviation = null)
    {
        Latitude = NormalizeCoordinate(latitude, false);
        Longitude = NormalizeCoordinate(longitude, true);
        Altitude = double.IsNaN(altitude) ? null : altitude;
        RadiusDeviation = radiusDeviation;
        AltitudeDeviation = altitudeDeviation;
        Description = desc;
    }

    /// <summary>
    /// Gets the latitude.
    /// </summary>
    public Angle Latitude { get; }

    /// <summary>
    /// Gets the longitude.
    /// </summary>
    public Angle Longitude { get; }

    /// <summary>
    /// Gets the radius deviation in meters.
    /// </summary>
    public double? RadiusDeviation { get; }

    /// <summary>
    /// Gets the altitude.
    /// </summary>
    public double? Altitude { get; }

    /// <summary>
    /// Gets the altitude deviation in meters.
    /// </summary>
    public double? AltitudeDeviation { get; }

    /// <summary>
    /// Gets the place description.
    /// </summary>
    public string Description { get; }

    /// <summary>
    /// Tests if the given altitude is in the deviation of this instance.
    /// </summary>
    /// <param name="value">The altitude to test.</param>
    /// <returns><c>true</c> if they are in the same altitude; otherwise, <c>false</c>.</returns>
    public bool IsAltitude(double value)
    {
        if (!Altitude.HasValue) return true;
        if (!AltitudeDeviation.HasValue || AltitudeDeviation == 0) return Altitude == value;
        var min = Altitude.Value - AltitudeDeviation.Value;
        var max = Altitude.Value + AltitudeDeviation.Value;
        return Math.Min(min, max) <= value && value <= Math.Max(min, max);
    }

    /// <summary>
    /// Returns the hash code for this instance.
    /// </summary>
    /// <returns>A 32-bit signed integer that is the hash code for this instance.</returns>
    public override int GetHashCode()
        => GetCoordinateHashCode(Latitude, Longitude, Altitude, RadiusDeviation, AltitudeDeviation);

    /// <summary>
    /// Indicates whether the current object is equal to another object of the same type.
    /// </summary>
    /// <returns>
    /// true if the current object is equal to the <paramref name="other"/> parameter; otherwise, false.
    /// </returns>
    /// <param name="other">An object to compare with this object.</param>
    public bool Equals(Geolocation other)
        => Latitude == other.Latitude && Longitude == other.Longitude && Altitude == other.Altitude && RadiusDeviation == other.RadiusDeviation && AltitudeDeviation == other.AltitudeDeviation;

    /// <summary>
    /// Indicates whether the current object is equal to another object of the same type.
    /// </summary>
    /// <returns>
    /// true if the current object is equal to the <paramref name="other"/> parameter; otherwise, false.
    /// </returns>
    /// <param name="other">An object to compare with this object.</param>
    public bool Equals(Model other)
        => other is not null && Latitude == other.Latitude && Longitude == other.Longitude && Altitude == other.Altitude && RadiusDeviation == other.RadiusDeviation && AltitudeDeviation == other.AltitudeDeviation;

    /// <summary>
    /// Indicates whether the current object is equal to another object of the same type.
    /// </summary>
    /// <returns>
    /// true if the current object is equal to the <paramref name="other"/> parameter; otherwise, false.
    /// </returns>
    /// <param name="other">An object to compare with this object.</param>
    public override bool Equals(object other)
    {
        if (other == null) return false;
        if (other is Geolocation l) return Latitude == l.Latitude && Longitude == l.Longitude && Altitude == l.Altitude && RadiusDeviation == l.RadiusDeviation && AltitudeDeviation == l.AltitudeDeviation;
        if (other is Model m) return Latitude == m.Latitude && Longitude == m.Longitude && Altitude == m.Altitude && RadiusDeviation == m.RadiusDeviation && AltitudeDeviation == m.AltitudeDeviation;
        return false;
    }

    /// <summary>
    /// Returns the geolocation string value of this instance.
    /// </summary>
    /// <returns>A System.String containing this geolocation instance.</returns>
    public override string ToString()
    {
        if (!Altitude.HasValue) return string.Format("Latitude = {0}; Longtitude = {1}", Latitude, Longitude);
        return string.Format("Latitude = {0}; Longtitude = {1}; Altitude = {2}m", Latitude, Longitude, Altitude.Value);
    }

    /// <summary>
    /// Compares two longitudes to indicate if they are same.
    /// leftValue == rightValue
    /// </summary>
    /// <param name="leftValue">The left value to compare.</param>
    /// <param name="rightValue">The right value to compare.</param>
    /// <returns><c>true</c> if they are same; otherwise, <c>false</c>.</returns>
    public static bool operator ==(Geolocation leftValue, Geolocation rightValue)
        => leftValue.Equals(rightValue);

    /// <summary>
    /// Compares two longitudes to indicate if they are same.
    /// leftValue == rightValue
    /// </summary>
    /// <param name="leftValue">The left value to compare.</param>
    /// <param name="rightValue">The right value to compare.</param>
    /// <returns><c>true</c> if they are same; otherwise, <c>false</c>.</returns>
    public static bool operator ==(Geolocation leftValue, Model rightValue)
        => leftValue.Equals(rightValue);

    /// <summary>
    /// Compares two longitudes to indicate if they are different.
    /// leftValue != rightValue
    /// </summary>
    /// <param name="leftValue">The left value to compare.</param>
    /// <param name="rightValue">The right value to compare.</param>
    /// <returns><c>true</c> if they are different; otherwise, <c>false</c>.</returns>
    public static bool operator !=(Geolocation leftValue, Geolocation rightValue)
        => !leftValue.Equals(rightValue);

    /// <summary>
    /// Compares two longitudes to indicate if they are different.
    /// leftValue != rightValue
    /// </summary>
    /// <param name="leftValue">The left value to compare.</param>
    /// <param name="rightValue">The right value to compare.</param>
    /// <returns><c>true</c> if they are different; otherwise, <c>false</c>.</returns>
    public static bool operator !=(Geolocation leftValue, Model rightValue)
        => !leftValue.Equals(rightValue);

    private static bool IsCoordinateNormalized(IAngle angle, bool longitude)
    {
        var limit = longitude ? 180 : 90;
        var lower = AngleExtensions.CompareAngles(angle, new Angle(-limit));
        var upper = AngleExtensions.CompareAngles(angle, new Angle(limit));
        return (longitude ? lower > 0 : lower >= 0) && upper <= 0;
    }

    private static Angle NormalizeCoordinate(Angle angle, bool longitude)
    {
        if (IsCoordinateNormalized(angle, longitude)) return angle;
        var boundary = longitude ? Angle.LongitudeBoundary : Angle.LatitudeBoundary;
        if (angle.Equals(new Angle(angle.Degrees))) return new Angle(angle.Degrees, boundary);
        var degree = angle.Degree;
        var minute = angle.Arcminute;
        var second = angle.Arcsecond;
        if (angle.IsNegative && degree == 0)
        {
            if (minute != 0) minute = -minute;
            else second = -second;
        }
        return new Angle(degree, minute, second, boundary);
    }

    private static int GetCoordinateHashCode(IAngle latitude, IAngle longitude, double? altitude, double? radiusDeviation, double? altitudeDeviation)
    {
        unchecked
        {
            var hash = latitude.GetHashCode();
            hash = hash * 31 + longitude.GetHashCode();
            hash = hash * 31 + altitude.GetHashCode();
            hash = hash * 31 + radiusDeviation.GetHashCode();
            return hash * 31 + altitudeDeviation.GetHashCode();
        }
    }
}
