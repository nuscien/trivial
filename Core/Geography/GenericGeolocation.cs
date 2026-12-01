#if !NETFRAMEWORK
using System;
using System.Numerics;
using System.Text.Json.Serialization;
using Trivial.Maths;

namespace Trivial.Geography;

/// <summary>
/// A geographic location with coordinates, optional altitude and deviations in the specified numeric type.
/// Latitude is reflected into [-90, 90] and longitude is normalized to (-180, 180].
/// </summary>
/// <typeparam name="T">A value type implementing floating-point arithmetic.</typeparam>
[JsonConverter(typeof(GenericGeolocationConverterFactory))]
public readonly struct Geolocation<T> : IEquatable<Geolocation<T>> where T : struct, IFloatingPoint<T>
{
    /// <summary>Creates a location without an altitude.</summary>
    /// <param name="latitude">Latitude to normalize.</param>
    /// <param name="longitude">Longitude to normalize.</param>
    /// <param name="desc">Optional place description.</param>
    /// <param name="radiusDeviation">Optional radius deviation in meters.</param>
    public Geolocation(Angle<T> latitude, Angle<T> longitude, string desc = null, T? radiusDeviation = null)
    {
        Latitude = Normalize(latitude, false);
        Longitude = Normalize(longitude, true);
        Altitude = null;
        RadiusDeviation = radiusDeviation;
        AltitudeDeviation = null;
        Description = desc;
    }

    /// <summary>Creates a location with altitude and deviations.</summary>
    /// <param name="latitude">Latitude to normalize.</param>
    /// <param name="longitude">Longitude to normalize.</param>
    /// <param name="altitude">Altitude in meters; NaN means unspecified.</param>
    /// <param name="radiusDeviation">Radius deviation in meters.</param>
    /// <param name="altitudeDeviation">Optional altitude deviation in meters.</param>
    public Geolocation(Angle<T> latitude, Angle<T> longitude, T altitude, T radiusDeviation, T? altitudeDeviation = null)
        : this(latitude, longitude, altitude, null, radiusDeviation, altitudeDeviation)
    {
    }

    /// <summary>Creates a location with an altitude and optional metadata.</summary>
    /// <param name="latitude">Latitude to normalize.</param>
    /// <param name="longitude">Longitude to normalize.</param>
    /// <param name="altitude">Altitude in meters; NaN means unspecified.</param>
    /// <param name="desc">Optional place description.</param>
    /// <param name="radiusDeviation">Optional radius deviation in meters.</param>
    /// <param name="altitudeDeviation">Optional altitude deviation in meters.</param>
    public Geolocation(Angle<T> latitude, Angle<T> longitude, T altitude, string desc = null, T? radiusDeviation = null, T? altitudeDeviation = null)
    {
        Latitude = Normalize(latitude, false);
        Longitude = Normalize(longitude, true);
        Altitude = T.IsNaN(altitude) ? null : altitude;
        RadiusDeviation = radiusDeviation;
        AltitudeDeviation = altitudeDeviation;
        Description = desc;
    }

    internal Geolocation(Angle<T> latitude, Angle<T> longitude, T? altitude, string desc, T? radiusDeviation, T? altitudeDeviation)
    {
        Latitude = Normalize(latitude, false);
        Longitude = Normalize(longitude, true);
        Altitude = altitude;
        RadiusDeviation = radiusDeviation;
        AltitudeDeviation = altitudeDeviation;
        Description = desc;
    }

    /// <summary>Gets the normalized latitude.</summary>
    public Angle<T> Latitude { get; }
    /// <summary>Gets the normalized signed longitude.</summary>
    public Angle<T> Longitude { get; }
    /// <summary>Gets the optional altitude in meters.</summary>
    public T? Altitude { get; }
    /// <summary>Gets the optional radius deviation in meters.</summary>
    public T? RadiusDeviation { get; }
    /// <summary>Gets the optional altitude deviation in meters.</summary>
    public T? AltitudeDeviation { get; }
    /// <summary>Gets the optional place description.</summary>
    public string Description { get; }

    /// <summary>Tests whether an altitude lies within the specified altitude deviation.</summary>
    /// <param name="value">The altitude in meters.</param>
    /// <returns>True if no altitude is specified or the value lies in the inclusive range.</returns>
    public bool IsAltitude(T value) => IsAltitudeInRange(Altitude, AltitudeDeviation, value);

    /// <inheritdoc />
    public bool Equals(Geolocation<T> other)
        => Latitude.Equals(other.Latitude) && Longitude.Equals(other.Longitude) && Nullable.Equals(Altitude, other.Altitude) && Nullable.Equals(RadiusDeviation, other.RadiusDeviation) && Nullable.Equals(AltitudeDeviation, other.AltitudeDeviation);

    /// <summary>Compares this location with a mutable model, excluding the description.</summary>
    /// <param name="other">The model to compare.</param>
    /// <returns>True when the coordinates and measurements match.</returns>
    public bool Equals(Model other) => other is not null && other.Equals(this);
    /// <inheritdoc />
    public override bool Equals(object other) => other is Geolocation<T> value ? Equals(value) : other is Model model && Equals(model);
    /// <inheritdoc />
    public override int GetHashCode() => CoordinateHash(Latitude, Longitude, Altitude, RadiusDeviation, AltitudeDeviation);
    /// <inheritdoc />
    public override string ToString() => Altitude.HasValue
        ? $"Latitude = {Latitude}; Longtitude = {Longitude}; Altitude = {Altitude.Value}m"
        : $"Latitude = {Latitude}; Longtitude = {Longitude}";

    /// <summary>Tests two location values for equality.</summary>
    public static bool operator ==(Geolocation<T> left, Geolocation<T> right) => left.Equals(right);
    /// <summary>Tests two location values for inequality.</summary>
    public static bool operator !=(Geolocation<T> left, Geolocation<T> right) => !left.Equals(right);
    /// <summary>Tests a location and a model for equality.</summary>
    public static bool operator ==(Geolocation<T> left, Model right) => left.Equals(right);
    /// <summary>Tests a location and a model for inequality.</summary>
    public static bool operator !=(Geolocation<T> left, Model right) => !left.Equals(right);

    /// <summary>A mutable geographic location whose coordinate models retain their boundaries.</summary>
    [JsonConverter(typeof(GenericGeolocationConverterFactory))]
    public class Model : IEquatable<Model>, IEquatable<Geolocation<T>>
    {
        /// <summary>Creates a model at the equator and prime meridian.</summary>
        public Model()
        {
            Latitude = new Angle<T>.Model(Angle.LatitudeBoundary);
            Longitude = new Angle<T>.Model(Angle.LongitudeBoundary);
        }

        /// <summary>Creates a model by copying and normalizing both coordinate models.</summary>
        /// <param name="latitude">The latitude model to copy.</param>
        /// <param name="longitude">The longitude model to copy.</param>
        /// <param name="desc">Optional place description.</param>
        /// <exception cref="ArgumentNullException">A coordinate is null.</exception>
        public Model(Angle<T>.Model latitude, Angle<T>.Model longitude, string desc = null)
        {
            if (latitude is null) throw new ArgumentNullException(nameof(latitude));
            if (longitude is null) throw new ArgumentNullException(nameof(longitude));
            Latitude = latitude.CopyWithBoundary(Angle.LatitudeBoundary, !IsNormalized(latitude, false));
            Longitude = longitude.CopyWithBoundary(Angle.LongitudeBoundary, !IsNormalized(longitude, true));
            Description = desc;
        }

        /// <summary>Creates a model with copied coordinates and an altitude.</summary>
        /// <param name="latitude">The latitude model to copy.</param>
        /// <param name="longitude">The longitude model to copy.</param>
        /// <param name="altitude">Altitude in meters; NaN means unspecified.</param>
        /// <param name="desc">Optional place description.</param>
        /// <exception cref="ArgumentNullException">A coordinate is null.</exception>
        public Model(Angle<T>.Model latitude, Angle<T>.Model longitude, T altitude, string desc = null) : this(latitude, longitude, desc)
        {
            Altitude = T.IsNaN(altitude) ? null : altitude;
        }

        /// <summary>Gets the mutable latitude, constrained to [-90, 90].</summary>
        public Angle<T>.Model Latitude { get; }
        /// <summary>Gets the mutable signed longitude, constrained to (-180, 180].</summary>
        public Angle<T>.Model Longitude { get; }
        /// <summary>Gets or sets the optional altitude in meters.</summary>
        public T? Altitude { get; set; }
        /// <summary>Gets or sets the optional radius deviation in meters.</summary>
        public T? RadiusDeviation { get; set; }
        /// <summary>Gets or sets the optional altitude deviation in meters.</summary>
        public T? AltitudeDeviation { get; set; }
        /// <summary>Gets or sets the optional place description.</summary>
        public string Description { get; set; }

        /// <summary>Tests whether an altitude lies within the specified altitude deviation.</summary>
        /// <param name="value">The altitude in meters.</param>
        /// <returns>True if no altitude is specified or the value lies in the inclusive range.</returns>
        public bool IsAltitude(T value) => IsAltitudeInRange(Altitude, AltitudeDeviation, value);
        /// <inheritdoc />
        public bool Equals(Geolocation<T> other)
            => Latitude.Equals(other.Latitude) && Longitude.Equals(other.Longitude) && Nullable.Equals(Altitude, other.Altitude) && Nullable.Equals(RadiusDeviation, other.RadiusDeviation) && Nullable.Equals(AltitudeDeviation, other.AltitudeDeviation);
        /// <inheritdoc />
        public bool Equals(Model other)
            => other is not null && Latitude.Equals(other.Latitude) && Longitude.Equals(other.Longitude) && Nullable.Equals(Altitude, other.Altitude) && Nullable.Equals(RadiusDeviation, other.RadiusDeviation) && Nullable.Equals(AltitudeDeviation, other.AltitudeDeviation);
        /// <inheritdoc />
        public override bool Equals(object other) => other is Model model ? Equals(model) : other is Geolocation<T> value && Equals(value);
        /// <inheritdoc />
        public override int GetHashCode() => CoordinateHash(Latitude, Longitude, Altitude, RadiusDeviation, AltitudeDeviation);
        /// <inheritdoc />
        public override string ToString() => Altitude.HasValue
            ? $"Latitude = {Latitude}; Longtitude = {Longitude}; Altitude = {Altitude.Value}m"
            : $"Latitude = {Latitude}; Longtitude = {Longitude}";

        /// <summary>Tests two models for equality.</summary>
        public static bool operator ==(Model left, Model right) => ReferenceEquals(left, right) || (left is not null && left.Equals(right));
        /// <summary>Tests two models for inequality.</summary>
        public static bool operator !=(Model left, Model right) => !(left == right);
        /// <summary>Tests a model and a location for equality.</summary>
        public static bool operator ==(Model left, Geolocation<T> right) => left is not null && left.Equals(right);
        /// <summary>Tests a model and a location for inequality.</summary>
        public static bool operator !=(Model left, Geolocation<T> right) => !(left == right);
    }

    private static bool IsNormalized(IAngle<T> angle, bool longitude)
    {
        var limit = longitude ? 180 : 90;
        var lower = AngleExtensions.CompareAngles<T>(angle, new Angle<T>(-limit));
        var upper = AngleExtensions.CompareAngles<T>(angle, new Angle<T>(limit));
        return (longitude ? lower > 0 : lower >= 0) && upper <= 0;
    }

    private static Angle<T> Normalize(Angle<T> angle, bool longitude)
    {
        if (IsNormalized(angle, longitude)) return angle;
        var boundary = longitude ? Angle.LongitudeBoundary : Angle.LatitudeBoundary;
        if (angle.Equals(new Angle<T>(angle.Degrees))) return new Angle<T>(angle.Degrees, boundary);
        var minute = angle.Arcminute;
        var second = angle.Arcsecond;
        if (angle.IsNegative && angle.Degree == 0)
        {
            if (minute != 0) minute = -minute;
            else second = -second;
        }
        return new Angle<T>(angle.Degree, minute, second, boundary);
    }

    private static bool IsAltitudeInRange(T? altitude, T? deviation, T value)
    {
        if (!altitude.HasValue) return true;
        if (!deviation.HasValue || deviation.Value == T.Zero) return altitude.Value == value;
        var first = altitude.Value - deviation.Value;
        var second = altitude.Value + deviation.Value;
        return T.Min(first, second) <= value && value <= T.Max(first, second);
    }

    private static int CoordinateHash(IAngle<T> latitude, IAngle<T> longitude, T? altitude, T? radiusDeviation, T? altitudeDeviation)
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
#endif
