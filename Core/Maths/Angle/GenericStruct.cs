using System;
using System.Diagnostics;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Text.Json.Serialization;
using Trivial.Geography;
using Trivial.Reflection;
using Trivial.Text;
using static Trivial.Maths.Angle;

namespace Trivial.Maths;

#if !NETFRAMEWORK
/// <summary>
/// The struct of degree (angle).
/// </summary>
[JsonConverter(typeof(JsonGenericAngleConverterFactory))]
public readonly partial struct Angle<T> : IAngle<T>, ISignedAngle, IAngleProjectionPrecision, IObjectRef<T>, IComparable, IEquatable<Angle<T>.Model>, IEquatable<IAngle<T>>, IComparable<Angle<T>>, IEquatable<Angle<T>>, IComparable<T>, IEquatable<T>,
    IAdditionOperators<Angle<T>, Angle<T>, Angle<T>>, IAdditionOperators<Angle<T>, IAngle, Angle<T>>, ISubtractionOperators<Angle<T>, Angle<T>, Angle<T>>, ISubtractionOperators<Angle<T>, IAngle, Angle<T>>, IMultiplyOperators<Angle<T>, int, Angle<T>>, IMultiplyOperators<Angle<T>, long, Angle<T>>, IMultiplyOperators<Angle<T>, float, Angle<T>>, IMultiplyOperators<Angle<T>, decimal, Angle<T>>, IDivisionOperators<Angle<T>, int, Angle<T>>, IDivisionOperators<Angle<T>, long, Angle<T>>, IDivisionOperators<Angle<T>, float, Angle<T>>, IDivisionOperators<Angle<T>, double, Angle<T>>, IUnaryNegationOperators<Angle<T>, Angle<T>>, IParsable<Angle<T>>
    where T : IFloatingPoint<T>
{
    private readonly bool negative;

    /// <summary>
    /// Gets an angle with 0 degree.
    /// </summary>
    public static Angle<T> ZeroDegree { get; } = new(0);

    /// <summary>
    /// Gets an angle with 1 degree.
    /// </summary>
    public static Angle<T> OneDegree { get; } = new(1);

    /// <summary>
    /// Gets the right angle.
    /// </summary>
    public static Angle<T> Right { get; } = new(90);

    /// <summary>
    /// Gets the straight angle.
    /// </summary>
    public static Angle<T> Straight { get; } = new(180);

    /// <summary>
    /// Gets the full angle.
    /// </summary>
    public static Angle<T> Full { get; } = new(360);

    /// <summary>
    /// Initializes a new instance of the Angle struct.
    /// </summary>
    /// <param name="degrees">The total degrees.</param>
    /// <param name="boundary">The boundary options.</param>
    public Angle(T degrees, BoundaryOptions boundary)
    {
        degrees = NormalizeDegrees(T.IsNaN(degrees) ? T.Zero : degrees, boundary);
        var degree = int.CreateChecked(degrees);
        var rest = (T.Abs(degrees) - T.CreateChecked(Math.Abs((long)degree))) * T.CreateChecked(60);
        var minute = int.CreateChecked(rest);
        var second = (rest - T.CreateChecked(minute)) * T.CreateChecked(60);
        if (second >= T.CreateChecked(60))
        {
            second = T.Zero;
            if (++minute == 60)
            {
                minute = 0;
                degree = checked(degree + (degrees < T.Zero ? -1 : 1));
            }
        }
        else if (minute >= 60)
        {
            minute = 0;
            degree = checked(degree + (degrees < T.Zero ? -1 : 1));
        }

        Degree = degree;
        Arcminute = minute;
        Arcsecond = second;
        Degrees = degrees;
        negative = degrees < T.Zero;
    }

    /// <summary>
    /// Initializes a new instance of the Angle struct.
    /// </summary>
    public Angle() : this(T.Zero, null)
    {
    }

    /// <summary>
    /// Initializes a new instance of the Angle struct.
    /// </summary>
    /// <param name="degrees">The total degrees.</param>
    public Angle(T degrees) : this(T.IsNaN(degrees) ? T.Zero : degrees, null)
    {
    }

    /// <summary>
    /// Initializes a new instance of the Angle struct.
    /// </summary>
    /// <param name="degrees">The total degrees.</param>
    public Angle(double degrees) : this(double.IsNaN(degrees) ? T.Zero : T.CreateChecked(degrees), null)
    {
    }

    /// <summary>
    /// Initializes a new instance of the Angle struct.
    /// </summary>
    /// <param name="degrees">The total degrees.</param>
    /// <param name="boundary">The boundary options.</param>
    public Angle(double degrees, BoundaryOptions boundary) : this(double.IsNaN(degrees) ? T.Zero : T.CreateChecked(degrees), boundary)
    {
    }

    /// <summary>
    /// Initializes a new instance of the Angle struct.
    /// </summary>
    /// <param name="degrees">The total degrees.</param>
    public Angle(decimal degrees) : this(T.CreateChecked(degrees), null)
    {
    }

    /// <summary>
    /// Initializes a new instance of the Angle struct.
    /// </summary>
    /// <param name="degrees">The total degrees.</param>
    /// <param name="boundary">The boundary options.</param>
    public Angle(decimal degrees, BoundaryOptions boundary) : this(T.CreateChecked(degrees), boundary)
    {
    }

    /// <summary>
    /// Initializes a new instance of the Angle struct.
    /// </summary>
    /// <param name="degree">The degree part.</param>
    /// <param name="minute">The minute part.</param>
    /// <param name="second">The second part.</param>
    /// <param name="boundary">The boundary options.</param>
    public Angle(int degree, int minute, T second, BoundaryOptions boundary)
    {
        var negative = AdaptValue(boundary, ref degree, ref minute, ref second);
        Degree = degree;
        Arcminute = minute;
        Arcsecond = second;
        var magnitude = T.CreateChecked(Math.Abs((long)degree))
            + T.CreateChecked(minute) / T.CreateChecked(60)
            + second / T.CreateChecked(3600);
        Degrees = negative ? -magnitude : magnitude;
        this.negative = negative;
    }

    /// <summary>
    /// Initializes a new instance of the Angle struct.
    /// </summary>
    /// <param name="degree">The degree part.</param>
    /// <param name="minute">The minute part.</param>
    /// <param name="second">The second part.</param>
    public Angle(int degree, int minute, T second) : this(degree, minute, second, null)
    {
    }

    /// <summary>
    /// Initializes a new instance of the Angle struct.
    /// </summary>
    /// <param name="degree">The degree part.</param>
    /// <param name="minute">The minute part.</param>
    /// <param name="second">The second part.</param>
    public Angle(int degree, int minute, int second) : this(degree, minute, T.CreateChecked(second), null)
    {
    }

    /// <summary>
    /// Initializes a new instance of the Angle struct.
    /// </summary>
    /// <param name="degree">The degree part.</param>
    public Angle(int degree)
        : this(degree, 0, 0)
    {
    }

    /// <summary>
    /// Initializes a new instance of the Angle struct.
    /// </summary>
    /// <param name="degree">The degree part.</param>
    public Angle(long degree)
        : this(int.CreateChecked(degree), 0, 0)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Angle"/> struct.
    /// </summary>
    /// <param name="type">The latitude type.</param>
    /// <param name="degree">The degree part.</param>
    /// <param name="minute">The minute part.</param>
    /// <param name="second">The second part.</param>
    public Angle(LatitudeRegions type, int degree, int minute, T second)
    {
        if (type == LatitudeRegions.Equator)
        {
            Degree = 0;
            Arcminute = 0;
            Arcsecond = T.Zero;
            Degrees = T.Zero;
            return;
        }

        var negative = AdaptValue(LatitudeBoundary, ref degree, ref minute, ref second);
        Arcminute = minute;
        Arcsecond = second;
        if (type == LatitudeRegions.South)
        {
            Degree = -degree;
            negative = !negative;
        }
        else
        {
            Degree = degree;
        }

        Degrees = GetDegrees(negative, degree, minute, second);
        this.negative = negative;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Angle"/> struct.
    /// </summary>
    /// <param name="type">The latitude type.</param>
    /// <param name="degrees">The total degrees.</param>
    public Angle(LatitudeRegions type, T degrees) : this(AngleExtensions.GetDegrees(type, degrees), LatitudeBoundary)
    {
    }

    /// <summary>Creates a longitude angle from degree and arcminute components, normalized to (-180, 180].</summary>
    /// <param name="type">The longitude direction or meridian.</param>
    /// <param name="degree">The degree component.</param>
    /// <param name="minute">The arcminute component.</param>
    public Angle(LongitudeRegions type, int degree, int minute = 0)
        : this(type, degree, minute, T.Zero)
    {
    }

    /// <summary>
    /// Creates a longitude angle from signed degree, arcminute, and arcsecond components.
    /// The direction is applied to the component value and the result is normalized to (-180, 180].
    /// </summary>
    /// <param name="type">The longitude direction or meridian.</param>
    /// <param name="degree">The degree component.</param>
    /// <param name="minute">The arcminute component.</param>
    /// <param name="second">The arcsecond component.</param>
    public Angle(LongitudeRegions type, int degree, int minute, T second)
    {
        switch (type)
        {
            case LongitudeRegions.PrimeMeridian:
                Degree = 0;
                Arcminute = 0;
                Arcsecond = T.Zero;
                Degrees = T.Zero;
                return;
            case LongitudeRegions.Antimeridian:
                Degree = 180;
                Arcminute = 0;
                Arcsecond = T.Zero;
                Degrees = T.CreateChecked(Degree);
                return;
            default:
                var negative = AdaptValue(LongitudeBoundary, ref degree, ref minute, ref second);
                Arcminute = minute;
                Arcsecond = second;
                if (type == LongitudeRegions.West)
                {
                    degree = -degree;
                    negative = !negative;
                    if (degree == -180 && minute == 0 && second == T.Zero)
                    {
                        degree = 180;
                        negative = false;
                    }
                }

                Degree = degree;
                Degrees = GetDegrees(negative, degree, minute, second);
                this.negative = negative;
                return;
        }
    }

    /// <summary>Creates a longitude angle, normalized to the signed interval (-180, 180].</summary>
    /// <param name="type">The longitude direction or meridian.</param>
    /// <param name="degrees">The total degrees before applying the direction.</param>
    public Angle(LongitudeRegions type, T degrees) : this(AngleExtensions.GetDegrees(type, degrees), LongitudeBoundary)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Angle"/> struct.
    /// </summary>
    /// <param name="type">The axis of geographic coordinates.</param>
    /// <param name="degree">The degree part.</param>
    /// <param name="minute">The minute part.</param>
    public Angle(GeoCoordinateAxis type, int degree, int minute = 0)
        : this(type, degree, minute, T.Zero)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Angle"/> struct.
    /// </summary>
    /// <param name="type">The axis of geographic coordinates.</param>
    /// <param name="degree">The degree part.</param>
    /// <param name="minute">The minute part.</param>
    /// <param name="second">The second part.</param>
    public Angle(GeoCoordinateAxis type, int degree, int minute, T second)
        : this(degree, minute, second, type switch
        {
            GeoCoordinateAxis.Latitude => LatitudeBoundary,
            GeoCoordinateAxis.SignedLongitude => LongitudeBoundary,
            GeoCoordinateAxis.UnsignedLongitude => UnsignedLongitudeBoundary,
            _ => null
        })
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Angle"/> struct.
    /// </summary>
    /// <param name="type">The axis of geographic coordinates.</param>
    /// <param name="degrees">The total degrees.</param>
    public Angle(GeoCoordinateAxis type, T degrees)
        : this(degrees, type switch
        {
            GeoCoordinateAxis.Latitude => LatitudeBoundary,
            GeoCoordinateAxis.SignedLongitude => LongitudeBoundary,
            GeoCoordinateAxis.UnsignedLongitude => UnsignedLongitudeBoundary,
            _ => null
        })
    {
    }

    /// <summary>
    /// Gets a value indicating whether it is positive.
    /// </summary>
    [JsonIgnore]
    public readonly bool IsPositive => !negative && !IsZero;

    /// <summary>
    /// Gets the absolute degree of the angle.
    /// </summary>
    [JsonIgnore]
    public readonly int AbsDegree => Math.Abs(Degree);

    /// <summary>
    /// Gets the degree of the angle.
    /// </summary>
    public int Degree { get; }

    /// <summary>
    /// Gets the arcminute of the angle.
    /// </summary>
    public int Arcminute { get; }

    /// <summary>
    /// Gets the arcsecond of the angle.
    /// </summary>
    public T Arcsecond { get; }

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    readonly float IAngle.Arcsecond => float.CreateChecked(Arcsecond);

    /// <summary>
    /// Gets the absolute total degrees in float format.
    /// </summary>
    [JsonIgnore]
    public readonly T AbsDegrees => T.Abs(Degrees);

    /// <summary>
    /// Gets the total degrees.
    /// </summary>
    [JsonIgnore]
    public T Degrees { get; }

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    readonly double IAngle.Degrees => double.CreateChecked(Degrees);

    object IAngleProjectionPrecision.ExactDegrees => Degrees;

    object IAngleProjectionPrecision.ExactArcsecond => Arcsecond;

    string IAngleProjectionPrecision.NumericTypeName => typeof(T).AssemblyQualifiedName;

    int IAngleProjectionPrecision.CompareToProjection()
    {
        var result = Degrees.CompareTo(T.CreateChecked(double.CreateChecked(Degrees)));
        if (result != 0) return result;
        result = Arcsecond.CompareTo(T.CreateChecked(float.CreateChecked(Arcsecond)));
        return IsNegative ? -result : result;
    }

    /// <summary>
    /// Converts to radians value.
    /// </summary>
    /// <returns>A double number for the angle.</returns>
    [JsonIgnore]
    public readonly T Radians => Degrees / T.CreateChecked(180) * T.Pi;

    /// <summary>
    /// Converts to radians value which has not muliplied PI.
    /// </summary>
    /// <returns>A double number for the angle before mulipling PI.</returns>
    [JsonIgnore]
    public readonly T RadiansWithoutPi => Degrees / T.CreateChecked(180);

    /// <summary>
    /// Converts to turns value.
    /// </summary>
    /// <returns>A single float about turns.</returns>
    [JsonIgnore]
    public readonly T Turns => Degrees / T.CreateChecked(360);

    /// <summary>
    /// Converts to grads value.
    /// </summary>
    /// <returns>A single float about grads.</returns>
    [JsonIgnore]
    public readonly T Grads => Degrees / (T.CreateChecked(9) / T.CreateChecked(10));

    /// <summary>
    /// Gets a value indicating whether the angle is a zero degree angle.
    /// </summary>
    [JsonIgnore]
    public readonly bool IsZero => Arcsecond.Equals(T.Zero) && Arcminute == 0 && Degree == 0;

    /// <summary>
    /// Gets a value indicating whether the angle is a negative angle.
    /// </summary>
    [JsonIgnore]
    public readonly bool IsNegative => negative && !IsZero;

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    readonly bool IObjectRef.IsValueCreated => true;

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    readonly object IObjectRef.Value => Degrees;

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    readonly T IObjectRef<T>.Value => Degrees;

    /// <summary>
    /// Converts a number to angle.
    /// </summary>
    /// <param name="value">The raw value.</param>
    public static implicit operator Angle<T>(T value)
        => new(value);

    /// <summary>
    /// Converts a number to angle.
    /// </summary>
    /// <param name="value">The raw value.</param>
    public static implicit operator Angle<T>(int value)
        => new(value);

    /// <summary>
    /// Converts a number to angle.
    /// </summary>
    /// <param name="value">The raw value.</param>
    public static implicit operator Angle<T>(JsonIntegerNode value)
        => new(value.Value);

    /// <summary>
    /// Converts a number to angle.
    /// </summary>
    /// <param name="value">The raw value.</param>
    public static implicit operator Angle<T>(JsonDoubleNode value)
        => new(T.CreateChecked(value.Value));

    /// <summary>
    /// Converts a number to angle.
    /// </summary>
    /// <param name="value">The raw value.</param>
    public static implicit operator Angle<T>(JsonDecimalNode value)
        => new(T.CreateChecked(value.Value));

    /// <summary>
    /// Converts a string to angle.
    /// </summary>
    /// <param name="value">The raw value.</param>
    public static implicit operator Angle<T>(JsonStringNode value)
    {
        try
        {
            if (value is null || value.IsNullOrEmpty()) return default;
            return Parse(value.Value);
        }
        catch (ArgumentException ex)
        {
            throw new InvalidCastException("Cannot parse the string because it is invalid.", ex);
        }
        catch (OverflowException ex)
        {
            throw new InvalidCastException("Cannot parse the string because it is invalid.", ex);
        }
        catch (FormatException ex)
        {
            throw new InvalidCastException("Cannot parse the string because it is invalid.", ex);
        }
    }

    /// <summary>
    /// Converts an angel model to angle.
    /// </summary>
    /// <param name="value">The raw value.</param>
    public static implicit operator Angle<T>(Model value)
    {
        if (value == null) return ZeroDegree;
        return new(value.Degrees);
    }

    /// <summary>
    /// Negates a specific angle.
    /// </summary>
    /// <param name="value">A value to create mirror.</param>
    /// <returns>A result mirrored with the specific angle.</returns>
    public static Angle<T> operator -(Angle<T> value)
        => new(-value.Degrees);

    /// <summary>
    /// Pluses angle.
    /// leftValue + rightValue
    /// </summary>
    /// <param name="leftValue">The left value for addition operator.</param>
    /// <param name="rightValue">The right value for addition operator.</param>
    /// <returns>A result after addition.</returns>
    public static Angle<T> operator +(Angle<T> leftValue, Angle<T> rightValue)
        => new(leftValue.Degrees + rightValue.Degrees);

    /// <summary>
    /// Pluses angle.
    /// leftValue + rightValue
    /// </summary>
    /// <param name="leftValue">The left value for addition operator.</param>
    /// <param name="rightValue">The right value for addition operator.</param>
    /// <returns>A result after addition.</returns>
    public static Angle<T> operator +(Angle<T> leftValue, IAngle rightValue)
        => new(leftValue.Degrees + T.CreateChecked(rightValue.Degrees));

    /// <summary>
    /// Minuses angle.
    /// leftValue - rightValue
    /// </summary>
    /// <param name="leftValue">The left value for subtration operator.</param>
    /// <param name="rightValue">The right value for subtration operator.</param>
    /// <returns>A result after subtration.</returns>
    public static Angle<T> operator -(Angle<T> leftValue, Angle<T> rightValue)
        => new(leftValue.Degrees - rightValue.Degrees);

    /// <summary>
    /// Minuses angle.
    /// leftValue - rightValue
    /// </summary>
    /// <param name="leftValue">The left value for subtration operator.</param>
    /// <param name="rightValue">The right value for subtration operator.</param>
    /// <returns>A result after subtration.</returns>
    public static Angle<T> operator -(Angle<T> leftValue, IAngle rightValue)
        => new(leftValue.Degrees - T.CreateChecked(rightValue.Degrees));

    /// <summary>
    /// Multiplies.
    /// leftValue * rightValue
    /// </summary>
    /// <param name="leftValue">The left value.</param>
    /// <param name="rightValue">The right value.</param>
    /// <returns>A result after multiply.</returns>
    public static Angle<T> operator *(Angle<T> leftValue, int rightValue)
        => new(leftValue.Degrees * T.CreateChecked(rightValue));

    /// <summary>
    /// Multiplies.
    /// leftValue * rightValue
    /// </summary>
    /// <param name="leftValue">The left value.</param>
    /// <param name="rightValue">The right value.</param>
    /// <returns>A result after multiply.</returns>
    public static Angle<T> operator *(Angle<T> leftValue, long rightValue)
        => new(leftValue.Degrees * T.CreateChecked(rightValue));

    /// <summary>
    /// Multiplies.
    /// leftValue * rightValue
    /// </summary>
    /// <param name="leftValue">The left value.</param>
    /// <param name="rightValue">The right value.</param>
    /// <returns>A result after multiply.</returns>
    public static Angle<T> operator *(Angle<T> leftValue, float rightValue)
        => new(leftValue.Degrees * T.CreateChecked(rightValue));

    /// <summary>
    /// Multiplies.
    /// leftValue * rightValue
    /// </summary>
    /// <param name="leftValue">The left value.</param>
    /// <param name="rightValue">The right value.</param>
    /// <returns>A result after multiply.</returns>
    public static Angle<T> operator *(Angle<T> leftValue, double rightValue)
        => new(leftValue.Degrees * T.CreateChecked(rightValue));

    /// <summary>
    /// Multiplies.
    /// leftValue * rightValue
    /// </summary>
    /// <param name="leftValue">The left value.</param>
    /// <param name="rightValue">The right value.</param>
    /// <returns>A result after multiply.</returns>
    public static Angle<T> operator *(Angle<T> leftValue, decimal rightValue)
        => new(leftValue.Degrees * T.CreateChecked(rightValue));

    /// <summary>
    /// Multiplies.
    /// leftValue * rightValue
    /// </summary>
    /// <param name="leftValue">The left value.</param>
    /// <param name="rightValue">The right value.</param>
    /// <returns>A result after multiply.</returns>
    public static Angle<T> operator *(Angle<T> leftValue, T rightValue)
        => new(leftValue.Degrees * rightValue);

    /// <summary>
    /// Divides.
    /// leftValue / rightValue
    /// </summary>
    /// <param name="leftValue">The left value.</param>
    /// <param name="rightValue">The right value.</param>
    /// <returns>A result after dividing.</returns>
    public static Angle<T> operator /(Angle<T> leftValue, int rightValue)
        => new(leftValue.Degrees / T.CreateChecked(rightValue));

    /// <summary>
    /// Divides.
    /// leftValue / rightValue
    /// </summary>
    /// <param name="leftValue">The left value.</param>
    /// <param name="rightValue">The right value.</param>
    /// <returns>A result after dividing.</returns>
    public static Angle<T> operator /(Angle<T> leftValue, long rightValue)
        => new(leftValue.Degrees / T.CreateChecked(rightValue));

    /// <summary>
    /// Divides.
    /// leftValue / rightValue
    /// </summary>
    /// <param name="leftValue">The left value.</param>
    /// <param name="rightValue">The right value.</param>
    /// <returns>A result after dividing.</returns>
    public static Angle<T> operator /(Angle<T> leftValue, float rightValue)
        => new(leftValue.Degrees / T.CreateChecked(rightValue));

    /// <summary>
    /// Divides.
    /// leftValue / rightValue
    /// </summary>
    /// <param name="leftValue">The left value.</param>
    /// <param name="rightValue">The right value.</param>
    /// <returns>A result after dividing.</returns>
    public static Angle<T> operator /(Angle<T> leftValue, double rightValue)
        => new(leftValue.Degrees / T.CreateChecked(rightValue));

    /// <summary>
    /// Divides.
    /// leftValue / rightValue
    /// </summary>
    /// <param name="leftValue">The left value.</param>
    /// <param name="rightValue">The right value.</param>
    /// <returns>A result after dividing.</returns>
    public static Angle<T> operator /(Angle<T> leftValue, decimal rightValue)
        => new(leftValue.Degrees / T.CreateChecked(rightValue));

    /// <summary>
    /// Divides.
    /// leftValue / rightValue
    /// </summary>
    /// <param name="leftValue">The left value.</param>
    /// <param name="rightValue">The right value.</param>
    /// <returns>A result after dividing.</returns>
    public static Angle<T> operator /(Angle<T> leftValue, T rightValue)
        => new(leftValue.Degrees / rightValue);

    /// <summary>
    /// Compares two angles to indicate if they are same.
    /// leftValue == rightValue
    /// </summary>
    /// <param name="leftValue">The left value to compare.</param>
    /// <param name="rightValue">The right value to compare.</param>
    /// <returns><c>true</c> if they are same; otherwise, <c>false</c>.</returns>
    public static bool operator ==(Angle<T> leftValue, Angle<T> rightValue)
        => leftValue.Equals(rightValue);

    /// <summary>
    /// Compares two angles to indicate if they are same.
    /// leftValue == rightValue
    /// </summary>
    /// <param name="leftValue">The left value to compare.</param>
    /// <param name="rightValue">The right value to compare.</param>
    /// <returns><c>true</c> if they are same; otherwise, <c>false</c>.</returns>
    public static bool operator ==(Angle<T> leftValue, IAngle rightValue)
        => leftValue.Equals(rightValue);

    /// <summary>
    /// Compares two angles to indicate if they are same.
    /// leftValue == rightValue
    /// </summary>
    /// <param name="leftValue">The left value to compare.</param>
    /// <param name="rightValue">The right value to compare.</param>
    /// <returns><c>true</c> if they are same; otherwise, <c>false</c>.</returns>
    public static bool operator ==(Angle<T> leftValue, T rightValue)
        => leftValue.Equals(rightValue);

    /// <summary>
    /// Compares two angles to indicate if they are different.
    /// leftValue != rightValue
    /// </summary>
    /// <param name="leftValue">The left value to compare.</param>
    /// <param name="rightValue">The right value to compare.</param>
    /// <returns><c>true</c> if they are different; otherwise, <c>false</c>.</returns>
    public static bool operator !=(Angle<T> leftValue, Angle<T> rightValue)
        => !leftValue.Equals(rightValue);

    /// <summary>
    /// Compares two angles to indicate if they are different.
    /// leftValue != rightValue
    /// </summary>
    /// <param name="leftValue">The left value to compare.</param>
    /// <param name="rightValue">The right value to compare.</param>
    /// <returns><c>true</c> if they are different; otherwise, <c>false</c>.</returns>
    public static bool operator !=(Angle<T> leftValue, IAngle rightValue)
        => !leftValue.Equals(rightValue);

    /// <summary>
    /// Compares two angles to indicate if they are different.
    /// leftValue != rightValue
    /// </summary>
    /// <param name="leftValue">The left value to compare.</param>
    /// <param name="rightValue">The right value to compare.</param>
    /// <returns><c>true</c> if they are different; otherwise, <c>false</c>.</returns>
    public static bool operator !=(Angle<T> leftValue, T rightValue)
        => !leftValue.Equals(rightValue);

    /// <summary>
    /// Compares if left is smaller than right.
    /// </summary>
    /// <param name="leftValue">The left value to compare.</param>
    /// <param name="rightValue">The right value to compare.</param>
    /// <returns><c>true</c> if the left one is smaller than the right one; otherwise, <c>false</c>.</returns>
    public static bool operator <(Angle<T> leftValue, Angle<T> rightValue)
        => leftValue.CompareTo(rightValue) < 0;

    /// <summary>
    /// Compares if left is smaller than right.
    /// </summary>
    /// <param name="leftValue">The left value to compare.</param>
    /// <param name="rightValue">The right value to compare.</param>
    /// <returns><c>true</c> if the left one is smaller than the right one; otherwise, <c>false</c>.</returns>
    public static bool operator <(Angle<T> leftValue, IAngle rightValue)
    {
        if (rightValue is null) return false;
        return leftValue.CompareTo(rightValue) < 0;
    }

    /// <summary>
    /// Compares if left is greater than right.
    /// </summary>
    /// <param name="leftValue">The left value to compare.</param>
    /// <param name="rightValue">The right value to compare.</param>
    /// <returns><c>true</c> if the left one is greater than the right one; otherwise, <c>false</c>.</returns>
    public static bool operator >(Angle<T> leftValue, Angle<T> rightValue)
        => leftValue.CompareTo(rightValue) > 0;

    /// <summary>
    /// Compares if left is greater than right.
    /// </summary>
    /// <param name="leftValue">The left value to compare.</param>
    /// <param name="rightValue">The right value to compare.</param>
    /// <returns><c>true</c> if the left one is greater than the right one; otherwise, <c>false</c>.</returns>
    public static bool operator >(Angle<T> leftValue, IAngle rightValue)
    {
        if (rightValue is null) return true;
        return leftValue.CompareTo(rightValue) > 0;
    }

    /// <summary>
    /// Compares if left is smaller than or equals to right.
    /// </summary>
    /// <param name="leftValue">The left value to compare.</param>
    /// <param name="rightValue">The right value to compare.</param>
    /// <returns><c>true</c> if the left one is smaller than or equals to the right one; otherwise, <c>false</c>.</returns>
    public static bool operator <=(Angle<T> leftValue, Angle<T> rightValue)
        => leftValue.CompareTo(rightValue) <= 0;

    /// <summary>
    /// Compares if left is smaller than or equals to right.
    /// </summary>
    /// <param name="leftValue">The left value to compare.</param>
    /// <param name="rightValue">The right value to compare.</param>
    /// <returns><c>true</c> if the left one is smaller than or equals to the right one; otherwise, <c>false</c>.</returns>
    public static bool operator <=(Angle<T> leftValue, IAngle rightValue)
    {
        if (rightValue is null) return false;
        return leftValue.CompareTo(rightValue) <= 0;
    }

    /// <summary>
    /// Compares if left is greater than or equals to right.
    /// </summary>
    /// <param name="leftValue">The left value to compare.</param>
    /// <param name="rightValue">The right value to compare.</param>
    /// <returns><c>true</c> if the left one is greater than or equals to the right one; otherwise, <c>false</c>.</returns>
    public static bool operator >=(Angle<T> leftValue, Angle<T> rightValue)
        => leftValue.CompareTo(rightValue) >= 0;

    /// <summary>
    /// Compares if left is greater than or equals to right.
    /// </summary>
    /// <param name="leftValue">The left value to compare.</param>
    /// <param name="rightValue">The right value to compare.</param>
    /// <returns><c>true</c> if the left one is greater than or equals to the right one; otherwise, <c>false</c>.</returns>
    public static bool operator >=(Angle<T> leftValue, IAngle rightValue)
    {
        if (rightValue is null) return true;
        return leftValue.CompareTo(rightValue) >= 0;
    }

    /// <summary>
    /// Creates a new instance of Angle with the same value as the value of this instance.
    /// </summary>
    /// <param name="obj">The Angle to copy.</param>
    /// <returns>A new Angle object with the same value as this instance.</returns>
    public static Angle<T> Copy(Angle<T> obj)
        => new(obj.Degrees);

    /// <summary>
    /// Computes the total degrees.
    /// </summary>
    /// <param name="degree">The degree part.</param>
    /// <param name="minute">The arcminute part.</param>
    /// <param name="second">The arcsecond part.</param>
    /// <returns>The total degrees of the angle.</returns>
    public static T GetDegrees(int degree, int minute, T second)
    {
        var negative = degree < 0 || (degree == 0 && (minute < 0 || (minute == 0 && second < T.Zero))) ? true : false;
        return GetDegrees(negative, degree, minute, second);
    }

    /// <summary>
    /// Converts the string representation of a angle in a specified style and culture-specific format to its angle equivalent.
    /// </summary>
    /// <param name="s">A string containing a angle to convert.</param>
    /// <returns>A angle equivalent to the angle specified in s.</returns>
    public static Angle<T> Parse(string s)
        => Parse(s, null);

    /// <summary>
    /// Converts the string representation of a angle in a specified style and culture-specific format to its angle equivalent.
    /// </summary>
    /// <param name="s">A string containing a angle to convert.</param>
    /// <param name="provider">An object that supplies culture-specific formatting information.</param>
    /// <returns>A angle equivalent to the angle specified in s.</returns>
    public static Angle<T> Parse(string s, IFormatProvider provider)
    {
        var split = s.Split(';');
        if (split.Length < 2)
        {
            split = s.Split(',');
        }

        if (split.Length < 2)
        {
            split = s.Split(new[] { Symbols.DegreeUnit, Symbols.ArcminuteUnit, Symbols.ArcsecondUnit }, StringSplitOptions.RemoveEmptyEntries);
        }

        if (split.Length < 2)
        {
            var degrees = T.Parse(s.Replace(";", string.Empty).Replace(",", string.Empty).Replace(Symbols.DegreeUnit, string.Empty).Replace(Symbols.ArcminuteUnit, string.Empty).Replace(Symbols.ArcsecondUnit, string.Empty), provider);
            return new(degrees);
        }

        var positive = true;
        if (split[0].Contains("-"))
        {
            positive = false;
            split[0] = split[0].Replace("-", string.Empty);
        }

        var degree = int.Parse(split[0], provider);
        var minute = int.Parse(split[1], provider);
        var second = split.Length > 2 ? T.Parse(split[2], provider) : T.Zero;
        if (!positive)
        {
            if (degree != 0) degree = -degree;
            else if (minute != 0) minute = -minute;
            else second = -second;
        }

        return new(degree, minute, second);
    }

    static bool IParsable<Angle<T>>.TryParse(string s, IFormatProvider provider, out Angle<T> result)
    {
        try
        {
            result = Parse(s, provider);
            return true;
        }
        catch (FormatException)
        {
        }
        catch (ArgumentException)
        {
        }
        catch (InvalidCastException)
        {
        }
        catch (InvalidOperationException)
        {
        }
        catch (OverflowException)
        {
        }
        catch (NullReferenceException)
        {
        }

        result = default;
        return false;
    }

    /// <summary>
    /// Converts from radian.
    /// </summary>
    /// <param name="radian">The radian.</param>
    /// <param name="boundary">The boundary options.</param>
    /// <returns>An angle.</returns>
    public static Angle<T> FromRadian(T radian, BoundaryOptions boundary)
        => new(radian * T.CreateChecked(180) / T.Pi, boundary);

    /// <summary>
    /// Converts from radian.
    /// </summary>
    /// <param name="radian">The radian.</param>
    /// <returns>An angle.</returns>
    public static Angle<T> FromRadian(T radian)
        => new(radian * T.CreateChecked(180) / T.Pi);

    /// <summary>
    /// Converts from radian.
    /// </summary>
    /// <param name="radian">The radian.</param>
    /// <param name="boundary">The boundary options.</param>
    /// <returns>An angle.</returns>
    public static Angle<T> FromRadian(double radian, BoundaryOptions boundary)
        => new(radian * 180 / double.Pi, boundary);

    /// <summary>
    /// Converts from radian.
    /// </summary>
    /// <param name="radian">The radian.</param>
    /// <returns>An angle.</returns>
    public static Angle<T> FromRadian(double radian)
        => new(radian * 180 / double.Pi);

    /// <summary>
    /// Converts from radian.
    /// </summary>
    /// <param name="radian">The radian.</param>
    /// <param name="boundary">The boundary options.</param>
    /// <returns>An angle.</returns>
    public static Angle<T> FromRadian(decimal radian, BoundaryOptions boundary)
        => new(radian * 180 / (decimal)Math.PI, boundary);

    /// <summary>
    /// Converts from radian.
    /// </summary>
    /// <param name="radian">The radian.</param>
    /// <returns>An angle.</returns>
    public static Angle<T> FromRadian(decimal radian)
        => new(radian * 180 / (decimal)Math.PI);

    /// <summary>
    /// Converts from radian.
    /// </summary>
    /// <param name="radian">The radian.</param>
    /// <returns>An angle.</returns>
    public static Angle<T> FromRadian(float radian)
        => new(radian * 180 / Math.PI);

    /// <summary>
    /// Returns a new angle that adds the specified number of degrees to the value of this instance.
    /// </summary>
    /// <param name="value">A number of whole and fractional degrees. The value parameter can be negative or positive.</param>
    public readonly Angle<T> AddDegrees(int value)
        => new(Degree + value, Arcminute, Arcsecond);

    /// <summary>
    /// Returns a new angle that adds the specified number of arcminutes to the value of this instance.
    /// </summary>
    /// <param name="value">A number of whole and fractional arcminutes. The value parameter can be negative or positive.</param>
    public readonly Angle<T> AddArcminutes(int value)
        => new(Degree, Arcminute + value, Arcsecond);

    /// <summary>
    /// Returns a new angle that adds the specified number of arcseconds to the value of this instance.
    /// </summary>
    /// <param name="value">A number of whole and fractional arcseconds. The value parameter can be negative or positive.</param>
    public readonly Angle<T> AddArcseconds(T value)
        => new(Degree, Arcminute, Arcsecond + value);

    /// <summary>
    /// Compares the current object with another object of the same type.
    /// </summary>
    /// <returns>
    /// A value that indicates the relative order of the objects being compared. The return value has the following meanings: Value Meaning Less than zero This object is less than the <paramref name="other"/> parameter.Zero This object is equal to <paramref name="other"/>. Greater than zero This object is greater than <paramref name="other"/>. 
    /// </returns>
    /// <param name="other">An object to compare with this object.</param>
    public readonly int CompareTo(object other)
    {
        if (other is null) return Degrees.CompareTo(null);
        if (other is Angle<T> a2) return CompareTo(a2);
        if (other is Model a3) return CompareTo(a3);
        if (other is IAngle<T> a4) return CompareTo(a4);
        if (other is IAngle a) return CompareTo(a);
        if (other is T t) return CompareTo(t);
        if (other is double d) return CompareTo(d);
        if (other is decimal d2) return CompareTo(d2);
        if (other is int i) return CompareTo(i);
        return Degrees.CompareTo(other);
    }

    /// <summary>Compares total degrees and, when they are equal, the stored signed components.</summary>
    /// <param name="other">The angle to compare.</param>
    /// <returns>A negative value, zero, or a positive value according to the ordering.</returns>
    public readonly int CompareTo(Angle<T> other)
        => AngleExtensions.CompareAngles<T>(this, other);

    /// <summary>Compares total degrees and, when they round to the same value, the stored signed components.</summary>
    /// <param name="other">The angle to compare, or null.</param>
    /// <returns>A negative value, zero, or a positive value according to the ordering.</returns>
    public readonly int CompareTo(IAngle<T> other)
        => other is null ? 1 : AngleExtensions.CompareAngles<T>(this, other);

    /// <summary>Compares total degrees and, when they are equal, the stored signed components.</summary>
    /// <param name="other">The angle to compare, or null.</param>
    /// <returns>A negative value, zero, or a positive value according to the ordering.</returns>
    public readonly int CompareTo(IAngle other)
    {
        if (other is null) return 1;
        if (other is IAngle<T> sameType) return CompareTo(sameType);
        return AngleExtensions.CompareAngles(this, other);
    }

    /// <summary>
    /// Compares the current object with another object of the same type.
    /// </summary>
    /// <returns>
    /// A value that indicates the relative order of the objects being compared. The return value has the following meanings: Value Meaning Less than zero This object is less than the <paramref name="other"/> parameter.Zero This object is equal to <paramref name="other"/>. Greater than zero This object is greater than <paramref name="other"/>. 
    /// </returns>
    /// <param name="other">An object to compare with this object.</param>
    public readonly int CompareTo(T other)
        => Degrees.CompareTo(other);

    /// <summary>
    /// Compares the current object with another object of the same type.
    /// </summary>
    /// <returns>
    /// A value that indicates the relative order of the objects being compared. The return value has the following meanings: Value Meaning Less than zero This object is less than the <paramref name="other"/> parameter.Zero This object is equal to <paramref name="other"/>. Greater than zero This object is greater than <paramref name="other"/>. 
    /// </returns>
    /// <param name="other">An object to compare with this object.</param>
    public readonly int CompareTo(double other)
        => AngleExtensions.TryCompareExact(Degrees, other, out var result) ? result : double.CreateChecked(Degrees).CompareTo(other);

    /// <summary>
    /// Compares the current object with another object of the same type.
    /// </summary>
    /// <returns>
    /// A value that indicates the relative order of the objects being compared. The return value has the following meanings: Value Meaning Less than zero This object is less than the <paramref name="other"/> parameter.Zero This object is equal to <paramref name="other"/>. Greater than zero This object is greater than <paramref name="other"/>. 
    /// </returns>
    /// <param name="other">An object to compare with this object.</param>
    public readonly int CompareTo(decimal other)
        => AngleExtensions.TryCompareExact(Degrees, other, out var result) ? result : decimal.CreateChecked(Degrees).CompareTo(other);

    /// <summary>
    /// Compares the current object with another object of the same type.
    /// </summary>
    /// <returns>
    /// A value that indicates the relative order of the objects being compared. The return value has the following meanings: Value Meaning Less than zero This object is less than the <paramref name="other"/> parameter.Zero This object is equal to <paramref name="other"/>. Greater than zero This object is greater than <paramref name="other"/>. 
    /// </returns>
    /// <param name="other">An object to compare with this object.</param>
    public readonly int CompareTo(int other)
        => AngleExtensions.TryCompareExact(Degrees, other, out var result) ? result : double.CreateChecked(Degrees).CompareTo((double)other);

    /// <summary>
    /// Returns the hash code for this instance.
    /// </summary>
    /// <returns>A 32-bit signed integer that is the hash code for this instance.</returns>
    public readonly override int GetHashCode()
        => double.CreateChecked(Degrees).GetHashCode();

    /// <summary>
    /// Indicates whether the current object is equal to another object of the same type.
    /// </summary>
    /// <returns>true if the current object is equal to the <paramref name="other"/> parameter; otherwise, false.</returns>
    /// <param name="other">An object to compare with this object.</param>
    public readonly override bool Equals(object other)
    {
        if (other is null) return false;
        if (other is Angle<T> a2) return Equals(a2);
        if (other is Model a3) return Equals(a3);
        if (other is IAngle<T> a4) return Equals(a4);
        if (other is IAngle a) return Equals(a);
        return false;
    }

    /// <summary>
    /// Indicates whether the current object is equal to another object of the same type.
    /// </summary>
    /// <returns>true if the current object is equal to the <paramref name="other"/> parameter; otherwise, false.</returns>
    /// <param name="other">An object to compare with this object.</param>
    public readonly bool Equals(T other)
        => Degrees == other;

    /// <summary>
    /// Indicates whether the current object is equal to another object of the same type.
    /// </summary>
    /// <returns>
    /// true if the current object is equal to the <paramref name="other"/> parameter; otherwise, false.
    /// </returns>
    /// <param name="other">An object to compare with this object.</param>
    public readonly bool Equals(Angle<T> other)
        => CompareTo(other) == 0;

    /// <summary>
    /// Indicates whether the current object is equal to another object of the same type.
    /// </summary>
    /// <returns>
    /// true if the current object is equal to the <paramref name="other"/> parameter; otherwise, false.
    /// </returns>
    /// <param name="other">An object to compare with this object.</param>
    public readonly bool Equals(Model other)
        => other is not null && CompareTo((IAngle<T>)other) == 0;

    /// <summary>
    /// Indicates whether the current object is equal to another object of the same type.
    /// </summary>
    /// <returns>
    /// true if the current object is equal to the <paramref name="other"/> parameter; otherwise, false.
    /// </returns>
    /// <param name="other">An object to compare with this object.</param>
    public readonly bool Equals(IAngle<T> other)
        => other is not null && CompareTo(other) == 0;

    /// <summary>
    /// Indicates whether the current object is equal to another object of the same type.
    /// </summary>
    /// <returns>
    /// true if the current object is equal to the <paramref name="other"/> parameter; otherwise, false.
    /// </returns>
    /// <param name="other">An object to compare with this object.</param>
    public readonly bool Equals(IAngle other)
        => other is not null && CompareTo(other) == 0;

    /// <summary>
    /// Indicates whether the current object is equal to another object of the same type.
    /// </summary>
    /// <returns>
    /// true if the current object is equal to the <paramref name="other"/> parameter; otherwise, false.
    /// </returns>
    /// <param name="other">An object to compare with this object.</param>
    public readonly bool Equals(double other)
        => CompareTo(other) == 0;

    /// <summary>
    /// Indicates whether the current object is equal to another object of the same type.
    /// </summary>
    /// <returns>
    /// true if the current object is equal to the <paramref name="other"/> parameter; otherwise, false.
    /// </returns>
    /// <param name="other">An object to compare with this object.</param>
    public readonly bool Equals(decimal other)
        => CompareTo(other) == 0;

    /// <summary>
    /// Indicates whether the current object is equal to another object of the same type.
    /// </summary>
    /// <returns>
    /// true if the current object is equal to the <paramref name="other"/> parameter; otherwise, false.
    /// </returns>
    /// <param name="other">An object to compare with this object.</param>
    public readonly bool Equals(int other)
        => CompareTo(other) == 0;

    /// <summary>
    /// Pluses another value.
    /// this + value
    /// </summary>
    /// <param name="value">A given value to be added.</param>
    /// <returns>A result after addition.</returns>
    public readonly Angle<T> Plus(Angle<T> value)
        => new(Degrees + value.Degrees);

    /// <summary>
    /// Minuses another value.
    /// this - value
    /// </summary>
    /// <param name="value">A given value to be added.</param>
    /// <returns>A result after subtraction.</returns>
    public readonly Angle<T> Minus(Angle<T> value)
        => new(Degrees - value.Degrees);

    /// <summary>
    /// Negates the current value.
    /// -this
    /// </summary>
    /// <returns>A result after negation.</returns>
    public readonly Angle<T> Negate()
        => new(-Degrees);

    /// <summary>
    /// Gets the absolute value.
    /// Math.Abs(this)
    /// </summary>
    /// <returns>A absolute result.</returns>
    public readonly Angle<T> Abs()
        => new(AbsDegrees);

    /// <summary>
    /// Returns the angle string value of this instance.
    /// </summary>
    /// <returns>A System.String containing this angle.</returns>
    public readonly override string ToString()
        => FormatComponents(Degree, Arcminute, Arcsecond, IsNegative);

    internal static T GetDegrees(bool negative, int degree, int minute, T second)
        => (negative ? T.NegativeOne : T.One) * (T.CreateChecked(Math.Abs(degree)) + T.CreateChecked(Math.Abs(minute)) / T.CreateChecked(60) + T.Abs(second) / T.CreateChecked(3600));

    internal static bool AdaptValue(BoundaryOptions boundary, ref int degree, ref int minute, ref T second)
    {
        var negative = degree < 0 || (degree == 0 && (minute < 0 || (minute == 0 && second < T.Zero)));
        var sixty = T.CreateChecked(60);
        var magnitude = Math.Abs(degree);
        var minutes = Math.Abs(minute);
        second = T.Abs(second);
        if (!T.IsFinite(second)) throw new OverflowException("The arcsecond component must be finite.");
        var remainder = second % sixty;
        minutes = checked(minutes + int.CreateChecked((second - remainder) / sixty));
        second = remainder;
        magnitude = checked(magnitude + minutes / 60);
        minute = minutes % 60;

        if (boundary != null)
        {
            var max = boundary.MaxDegree;
            if (max <= 0) throw new ArgumentOutOfRangeException(nameof(boundary), "MaxDegree should be greater than 0.");
            var fraction = minute != 0 || second != T.Zero;
            switch (boundary.RectifyMode)
            {
                case RectifyModes.Cycle:
                    magnitude %= boundary.CanBeNegative ? checked(2 * max) : max;
                    if (!boundary.CanBeNegative)
                    {
                        if (negative && (magnitude != 0 || fraction))
                            ReflectComponents(max, ref magnitude, ref minute, ref second);
                        negative = false;
                    }
                    else if (magnitude > max || (magnitude == max && (fraction || negative)))
                    {
                        ReflectComponents(2 * max, ref magnitude, ref minute, ref second);
                        negative = !negative;
                    }
                    break;
                case RectifyModes.Bounce:
                    magnitude %= checked((boundary.CanBeNegative ? 4 : 2) * max);
                    if (!boundary.CanBeNegative) negative = false;
                    else if (magnitude > 2 * max || (magnitude == 2 * max && fraction))
                    {
                        ReflectComponents(4 * max, ref magnitude, ref minute, ref second);
                        negative = !negative;
                    }
                    if (magnitude > max || (magnitude == max && (minute != 0 || second != T.Zero)))
                        ReflectComponents(2 * max, ref magnitude, ref minute, ref second);
                    break;
                default:
                    if ((!boundary.CanBeNegative && negative && (magnitude != 0 || fraction))
                        || magnitude > max || (magnitude == max && fraction))
                        throw new ArgumentOutOfRangeException(nameof(degree), "The angle is outside the specified boundary.");
                    break;
            }
        }

        degree = negative ? -magnitude : magnitude;
        return negative && (magnitude != 0 || minute != 0 || second != T.Zero);
    }

    private static string FormatComponents(int degree, int minute, T second, bool negative)
        => (negative ? "-" : string.Empty) + AngleExtensions.FormatAbsAngle(degree, minute, second);

    private static void ReflectComponents(int limit, ref int degree, ref int minute, ref T second)
    {
        if (minute == 0 && second == T.Zero)
        {
            degree = limit - degree;
            return;
        }

        degree = limit - degree - 1;
        if (second == T.Zero)
        {
            minute = 60 - minute;
        }
        else
        {
            minute = 59 - minute;
            second = T.CreateChecked(60) - second;
            if (second >= T.CreateChecked(60))
            {
                second = T.Zero;
                minute++;
            }
        }

        if (minute == 60)
        {
            minute = 0;
            degree++;
        }
    }

    private static T NormalizeDegrees(T value, BoundaryOptions boundary)
    {
        if (boundary == null) return value;
        if (boundary.MaxDegree <= 0) throw new ArgumentOutOfRangeException(nameof(boundary), "MaxDegree should be greater than 0.");
        var max = T.CreateChecked(boundary.MaxDegree);
        if (boundary.RectifyMode == RectifyModes.Cycle)
        {
            if (!boundary.CanBeNegative)
            {
                value %= max;
                return value < T.Zero ? value + max : value;
            }

            var period = max * T.CreateChecked(2);
            value %= period;
            if (value > max) value -= period;
            if (value <= -max) value += period;
            return value;
        }

        if (boundary.RectifyMode == RectifyModes.Bounce)
        {
            var twiceMax = max * T.CreateChecked(2);
            if (!boundary.CanBeNegative)
            {
                value = T.Abs(value % twiceMax);
                return value > max ? twiceMax - value : value;
            }

            var period = max * T.CreateChecked(4);
            value %= period;
            if (value > twiceMax) value -= period;
            if (value < -twiceMax) value += period;
            if (value > max) return twiceMax - value;
            if (value < -max) return -twiceMax - value;
            return value;
        }

        if (value > max || value < (boundary.CanBeNegative ? -max : T.Zero))
            throw new ArgumentOutOfRangeException(nameof(value), "The angle is outside the specified boundary.");
        return value;
    }
}
#endif
