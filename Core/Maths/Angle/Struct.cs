using System;
using System.Diagnostics;
using System.Globalization;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Text.Json.Serialization;
using Trivial.Reflection;
using Trivial.Text;

namespace Trivial.Maths;

/// <summary>
/// The struct of degree (angle).
/// </summary>
[JsonConverter(typeof(JsonAngleConverter))]
[Guid("582DB0BE-6D3E-41AF-80A3-E0D5EFCB61C9")]
public partial struct Angle : IAngle, IObjectRef<double>, IComparable, IComparable<IAngle>, IEquatable<Angle>, IEquatable<IAngle>, IComparable<double>, IEquatable<double>, IComparable<decimal>, IEquatable<decimal>, IComparable<int>, IEquatable<int>
#if !NETFRAMEWORK
, IAdditionOperators<Angle, IAngle, Angle>, ISubtractionOperators<Angle, IAngle, Angle>, IMultiplyOperators<Angle, int, Angle>, IMultiplyOperators<Angle, long, Angle>, IMultiplyOperators<Angle, float, Angle>, IMultiplyOperators<Angle, double, Angle>, IDivisionOperators<Angle, int, Angle>, IDivisionOperators<Angle, long, Angle>, IDivisionOperators<Angle, float, Angle>, IDivisionOperators<Angle, double, Angle>, IUnaryNegationOperators<Angle, Angle>, IParsable<Angle>
#endif
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Angle"/> struct.
    /// </summary>
    /// <param name="degrees">The total degrees.</param>
    /// <param name="boundary">The boundary options.</param>
    public Angle(double degrees, BoundaryOptions boundary)
        : this(double.IsNaN(degrees) ? 0m : (decimal)degrees, boundary)
    {
        if (boundary == null || DegreesDecimal == (decimal)(double.IsNaN(degrees) ? 0 : degrees))
            Degrees = double.IsNaN(degrees) ? 0 : degrees;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Angle"/> struct.
    /// </summary>
    /// <param name="degrees">The total degrees.</param>
    /// <param name="boundary">The boundary options.</param>
    public Angle(decimal degrees, BoundaryOptions boundary)
    {
        degrees = NormalizeDegrees(degrees, boundary);
        var degree = checked((int)degrees);
        var remainder = (Math.Abs(degrees) - Math.Abs((decimal)degree)) * 60m;
        var minute = (int)remainder;
        var second = (float)((remainder - minute) * 60m);
        if (second >= 60f)
        {
            second = 0;
            if (++minute == 60)
            {
                minute = 0;
                degree = checked(degree + (degrees < 0 ? -1 : 1));
            }
        }

        Degree = degree;
        Arcminute = minute;
        Arcsecond = second;
        DegreesDecimal = degrees;
        Degrees = (double)degrees;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Angle"/> struct.
    /// </summary>
    public Angle() : this(0d, null)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Angle"/> struct.
    /// </summary>
    /// <param name="degrees">The total degrees.</param>
    public Angle(double degrees) : this(double.IsNaN(degrees) ? 0 : degrees, null)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Angle"/> struct.
    /// </summary>
    /// <param name="degrees">The total degrees.</param>
    public Angle(decimal degrees) : this(degrees, null)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Angle"/> struct.
    /// </summary>
    /// <param name="degree">The degree part.</param>
    /// <param name="minute">The minute part.</param>
    /// <param name="second">The second part.</param>
    /// <param name="boundary">The boundary options.</param>
    public Angle(int degree, int minute, float second, BoundaryOptions boundary)
        : this(GetDegreesDecimal(degree, minute, second), boundary)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Angle"/> struct.
    /// </summary>
    /// <param name="degree">The degree part.</param>
    /// <param name="minute">The minute part.</param>
    /// <param name="second">The second part.</param>
    public Angle(int degree, int minute, float second) : this(degree, minute, second, null)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Angle"/> struct.
    /// </summary>
    /// <param name="degree">The degree part.</param>
    /// <param name="minute">The minute part.</param>
    /// <param name="second">The second part.</param>
    public Angle(int degree, int minute, int second) : this(degree, minute, second, null)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Angle"/> struct.
    /// </summary>
    /// <param name="degree">The degree part.</param>
    public Angle(int degree)
        : this(degree, 0, 0)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Angle"/> struct.
    /// </summary>
    /// <param name="degree">The degree part.</param>
    public Angle(long degree)
        : this(checked((int)degree), 0, 0)
    {
    }

    /// <summary>
    /// Gets a value indicating whether it is positive.
    /// </summary>
    [JsonIgnore]
    public bool IsPositive => Degrees > 0;

    /// <summary>
    /// Gets the absolute degree of the angle.
    /// </summary>
    [JsonIgnore]
    public int AbsDegree => Math.Abs(Degree);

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
    public float Arcsecond { get; }

    /// <summary>
    /// Gets the absolute total degrees in float format.
    /// </summary>
    [JsonIgnore]
    public double AbsDegrees => Math.Abs(Degrees);

    /// <summary>
    /// Gets the absolute total degrees in decimal float format.
    /// </summary>
    [JsonIgnore]
    public decimal AbsDegreesDecimal => Math.Abs(DegreesDecimal);

    /// <summary>
    /// Gets the total degrees.
    /// </summary>
    [JsonIgnore]
    public double Degrees { get; }

    /// <summary>
    /// Gets the total degrees.
    /// </summary>
    [JsonIgnore]
    public decimal DegreesDecimal { get; }

    /// <summary>
    /// Converts to radians value.
    /// </summary>
    /// <returns>A double number for the angle.</returns>
    [JsonIgnore]
    public double Radians => Degrees / 180 * Math.PI;

    /// <summary>
    /// Converts to radians value.
    /// </summary>
    /// <returns>A double number for the angle.</returns>
    [JsonIgnore]
    public decimal RadiansDecimal => DegreesDecimal / 180 * (decimal)Math.PI;

    /// <summary>
    /// Converts to radians value which has not muliplied PI.
    /// </summary>
    /// <returns>A double number for the angle before mulipling PI.</returns>
    [JsonIgnore]
    public double RadiansWithoutPi => Degrees / 180;

    /// <summary>
    /// Converts to radians value which has not muliplied PI.
    /// </summary>
    /// <returns>A double number for the angle before mulipling PI.</returns>
    [JsonIgnore]
    public decimal RadiansWithoutPiDecimal => DegreesDecimal / 180m;

    /// <summary>
    /// Converts to turns value.
    /// </summary>
    /// <returns>A single float about turns.</returns>
    [JsonIgnore]
    public double Turns => Degrees / 360;

    /// <summary>
    /// Converts to turns value.
    /// </summary>
    /// <returns>A single float about turns.</returns>
    [JsonIgnore]
    public decimal TurnsDecimal => DegreesDecimal / 360m;

    /// <summary>
    /// Converts to grads value.
    /// </summary>
    /// <returns>A single float about grads.</returns>
    [JsonIgnore]
    public double Grads => Degrees / 0.9;

    /// <summary>
    /// Converts to grads value.
    /// </summary>
    /// <returns>A single float about grads.</returns>
    [JsonIgnore]
    public decimal GradsDecimal => DegreesDecimal / 0.9m;

    /// <summary>
    /// Gets a value indicating whether the angle is a zero degree angle.
    /// </summary>
    [JsonIgnore]
    public bool IsZero => Degrees == 0;

    /// <summary>
    /// Gets a value indicating whether the angle is a negative angle.
    /// </summary>
    [JsonIgnore]
    public bool IsNegative => Degrees < 0;

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    bool IObjectRef.IsValueCreated => true;

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    object IObjectRef.Value => Degrees;

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    double IObjectRef<double>.Value => Degrees;

    /// <summary>
    /// Converts a number to angle.
    /// </summary>
    /// <param name="value">The raw value.</param>
    public static implicit operator Angle(double value)
        => new(value);

    /// <summary>
    /// Converts a number to angle.
    /// </summary>
    /// <param name="value">The raw value.</param>
    public static implicit operator Angle(decimal value)
        => new(value);

    /// <summary>
    /// Converts a number to angle.
    /// </summary>
    /// <param name="value">The raw value.</param>
    public static implicit operator Angle(int value)
        => new(value);

    /// <summary>
    /// Converts a number to angle.
    /// </summary>
    /// <param name="value">The raw value.</param>
    public static implicit operator Angle(JsonIntegerNode value)
        => new(value.Value);

    /// <summary>
    /// Converts a number to angle.
    /// </summary>
    /// <param name="value">The raw value.</param>
    public static implicit operator Angle(JsonDoubleNode value)
        => new(value.Value);

    /// <summary>
    /// Converts a number to angle.
    /// </summary>
    /// <param name="value">The raw value.</param>
    public static implicit operator Angle(JsonDecimalNode value)
        => new(value.Value);

    /// <summary>
    /// Converts a string to angle.
    /// </summary>
    /// <param name="value">The raw value.</param>
    public static implicit operator Angle(JsonStringNode value)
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
    public static implicit operator Angle(Model value)
    {
        if (value == null) return ZeroDegree;
        return new Angle(value.Degrees);
    }

    /// <summary>
    /// Negates a specific angle.
    /// </summary>
    /// <param name="value">A value to create mirror.</param>
    /// <returns>A result mirrored with the specific angle.</returns>
    public static Angle operator -(Angle value)
        => new(-value.Degrees);

    /// <summary>
    /// Pluses angle.
    /// leftValue + rightValue
    /// </summary>
    /// <param name="leftValue">The left value for addition operator.</param>
    /// <param name="rightValue">The right value for addition operator.</param>
    /// <returns>A result after addition.</returns>
    public static Angle operator +(Angle leftValue, IAngle rightValue)
        => new(leftValue.Degrees + rightValue.Degrees);

    /// <summary>
    /// Minuses angle.
    /// leftValue - rightValue
    /// </summary>
    /// <param name="leftValue">The left value for subtration operator.</param>
    /// <param name="rightValue">The right value for subtration operator.</param>
    /// <returns>A result after subtration.</returns>
    public static Angle operator -(Angle leftValue, IAngle rightValue)
        => new(leftValue.Degrees - rightValue.Degrees);

    /// <summary>
    /// Multiplies.
    /// leftValue * rightValue
    /// </summary>
    /// <param name="leftValue">The left value.</param>
    /// <param name="rightValue">The right value.</param>
    /// <returns>A result after multiply.</returns>
    public static Angle operator *(Angle leftValue, int rightValue)
        => new(leftValue.Degrees * rightValue);

    /// <summary>
    /// Multiplies.
    /// leftValue * rightValue
    /// </summary>
    /// <param name="leftValue">The left value.</param>
    /// <param name="rightValue">The right value.</param>
    /// <returns>A result after multiply.</returns>
    public static Angle operator *(Angle leftValue, long rightValue)
        => new(leftValue.Degrees * rightValue);

    /// <summary>
    /// Multiplies.
    /// leftValue * rightValue
    /// </summary>
    /// <param name="leftValue">The left value.</param>
    /// <param name="rightValue">The right value.</param>
    /// <returns>A result after multiply.</returns>
    public static Angle operator *(Angle leftValue, float rightValue)
        => new(leftValue.Degrees * rightValue);

    /// <summary>
    /// Multiplies.
    /// leftValue * rightValue
    /// </summary>
    /// <param name="leftValue">The left value.</param>
    /// <param name="rightValue">The right value.</param>
    /// <returns>A result after multiply.</returns>
    public static Angle operator *(Angle leftValue, double rightValue)
        => new(leftValue.Degrees * rightValue);

    /// <summary>
    /// Multiplies.
    /// leftValue * rightValue
    /// </summary>
    /// <param name="leftValue">The left value.</param>
    /// <param name="rightValue">The right value.</param>
    /// <returns>A result after multiply.</returns>
    public static Angle operator *(Angle leftValue, decimal rightValue)
        => new(leftValue.DegreesDecimal * rightValue);

    /// <summary>
    /// Divides.
    /// leftValue / rightValue
    /// </summary>
    /// <param name="leftValue">The left value.</param>
    /// <param name="rightValue">The right value.</param>
    /// <returns>A result after dividing.</returns>
    public static Angle operator /(Angle leftValue, int rightValue)
        => new(leftValue.Degrees / rightValue);

    /// <summary>
    /// Divides.
    /// leftValue / rightValue
    /// </summary>
    /// <param name="leftValue">The left value.</param>
    /// <param name="rightValue">The right value.</param>
    /// <returns>A result after dividing.</returns>
    public static Angle operator /(Angle leftValue, long rightValue)
        => new(leftValue.Degrees / rightValue);

    /// <summary>
    /// Divides.
    /// leftValue / rightValue
    /// </summary>
    /// <param name="leftValue">The left value.</param>
    /// <param name="rightValue">The right value.</param>
    /// <returns>A result after dividing.</returns>
    public static Angle operator /(Angle leftValue, float rightValue)
        => new(leftValue.Degrees / rightValue);

    /// <summary>
    /// Divides.
    /// leftValue / rightValue
    /// </summary>
    /// <param name="leftValue">The left value.</param>
    /// <param name="rightValue">The right value.</param>
    /// <returns>A result after dividing.</returns>
    public static Angle operator /(Angle leftValue, double rightValue)
        => new(leftValue.Degrees / rightValue);

    /// <summary>
    /// Divides.
    /// leftValue / rightValue
    /// </summary>
    /// <param name="leftValue">The left value.</param>
    /// <param name="rightValue">The right value.</param>
    /// <returns>A result after dividing.</returns>
    public static Angle operator /(Angle leftValue, decimal rightValue)
        => new(leftValue.DegreesDecimal / rightValue);

    /// <summary>
    /// Compares two angles to indicate if they are same.
    /// leftValue == rightValue
    /// </summary>
    /// <param name="leftValue">The left value to compare.</param>
    /// <param name="rightValue">The right value to compare.</param>
    /// <returns><c>true</c> if they are same; otherwise, <c>false</c>.</returns>
    public static bool operator ==(Angle leftValue, IAngle rightValue)
        => leftValue.Equals(rightValue);

    /// <summary>
    /// Compares two angles to indicate if they are same.
    /// leftValue == rightValue
    /// </summary>
    /// <param name="leftValue">The left value to compare.</param>
    /// <param name="rightValue">The right value to compare.</param>
    /// <returns><c>true</c> if they are same; otherwise, <c>false</c>.</returns>
    public static bool operator ==(Angle leftValue, double rightValue)
        => leftValue.Equals(rightValue);

    /// <summary>
    /// Compares two angles to indicate if they are different.
    /// leftValue != rightValue
    /// </summary>
    /// <param name="leftValue">The left value to compare.</param>
    /// <param name="rightValue">The right value to compare.</param>
    /// <returns><c>true</c> if they are different; otherwise, <c>false</c>.</returns>
    public static bool operator !=(Angle leftValue, IAngle rightValue)
        => !leftValue.Equals(rightValue);

    /// <summary>
    /// Compares two angles to indicate if they are different.
    /// leftValue != rightValue
    /// </summary>
    /// <param name="leftValue">The left value to compare.</param>
    /// <param name="rightValue">The right value to compare.</param>
    /// <returns><c>true</c> if they are different; otherwise, <c>false</c>.</returns>
    public static bool operator !=(Angle leftValue, double rightValue)
        => !leftValue.Equals(rightValue);

    /// <summary>
    /// Compares if left is smaller than right.
    /// </summary>
    /// <param name="leftValue">The left value to compare.</param>
    /// <param name="rightValue">The right value to compare.</param>
    /// <returns><c>true</c> if the left one is smaller than the right one; otherwise, <c>false</c>.</returns>
    public static bool operator <(Angle leftValue, IAngle rightValue)
    {
        if (rightValue is null) return false;
        return leftValue.Degrees < rightValue.Degrees;
    }

    /// <summary>
    /// Compares if left is greater than right.
    /// </summary>
    /// <param name="leftValue">The left value to compare.</param>
    /// <param name="rightValue">The right value to compare.</param>
    /// <returns><c>true</c> if the left one is greater than the right one; otherwise, <c>false</c>.</returns>
    public static bool operator >(Angle leftValue, IAngle rightValue)
    {
        if (rightValue is null) return true;
        return leftValue.Degrees > rightValue.Degrees;
    }

    /// <summary>
    /// Compares if left is smaller than or equals to right.
    /// </summary>
    /// <param name="leftValue">The left value to compare.</param>
    /// <param name="rightValue">The right value to compare.</param>
    /// <returns><c>true</c> if the left one is smaller than or equals to the right one; otherwise, <c>false</c>.</returns>
    public static bool operator <=(Angle leftValue, IAngle rightValue)
    {
        if (rightValue is null) return false;
        return leftValue.Degrees <= rightValue.Degrees;
    }

    /// <summary>
    /// Compares if left is greater than or equals to right.
    /// </summary>
    /// <param name="leftValue">The left value to compare.</param>
    /// <param name="rightValue">The right value to compare.</param>
    /// <returns><c>true</c> if the left one is greater than or equals to the right one; otherwise, <c>false</c>.</returns>
    public static bool operator >=(Angle leftValue, IAngle rightValue)
    {
        if (rightValue is null) return true;
        return leftValue.Degrees >= rightValue.Degrees;
    }

    /// <summary>
    /// Creates a new instance of Angle with the same value as the value of this instance.
    /// </summary>
    /// <param name="obj">The Angle to copy.</param>
    /// <returns>A new Angle object with the same value as this instance.</returns>
    public static Angle Copy(Angle obj)
        => obj;

    /// <summary>
    /// Computes the total degrees.
    /// </summary>
    /// <param name="degree">The degree part.</param>
    /// <param name="minute">The arcminute part.</param>
    /// <param name="second">The arcsecond part.</param>
    /// <returns>The total degrees of the angle.</returns>
    public static double GetDegrees(int degree, int minute, float second)
        => (double)GetDegreesDecimal(degree, minute, second);

    private static decimal GetDegreesDecimal(int degree, int minute, float second)
    {
        var negative = degree < 0 || (degree == 0 && (minute < 0 || (minute == 0 && second < 0)));
        return (negative ? -1m : 1m) * (Math.Abs((decimal)degree) + Math.Abs((decimal)minute) / 60m + Math.Abs((decimal)second) / 3600m);
    }

    private static decimal NormalizeDegrees(decimal value, BoundaryOptions boundary)
    {
        if (boundary == null) return value;
        var max = (decimal)boundary.MaxDegree;
        if (max <= 0) throw new ArgumentOutOfRangeException(nameof(boundary), "MaxDegree should be greater than 0.");
        if (boundary.RectifyMode == RectifyModes.Cycle)
        {
            if (!boundary.CanBeNegative)
            {
                value %= max;
                return value < 0 ? value + max : value;
            }

            value %= 2 * max;
            if (value > max) value -= 2 * max;
            if (value <= -max) value += 2 * max;
            return value;
        }

        if (boundary.RectifyMode == RectifyModes.Bounce)
        {
            if (!boundary.CanBeNegative)
            {
                value = Math.Abs(value % (2 * max));
                return value > max ? 2 * max - value : value;
            }

            value %= 4 * max;
            if (value > 2 * max) value -= 4 * max;
            if (value < -2 * max) value += 4 * max;
            if (value > max) return 2 * max - value;
            if (value < -max) return -2 * max - value;
            return value;
        }

        if (value > max || value < (boundary.CanBeNegative ? -max : 0))
            throw new ArgumentOutOfRangeException(nameof(value), "The angle is outside the specified boundary.");
        return value;
    }

    /// <summary>
    /// Converts the string representation of a angle in a specified style and culture-specific format to its angle equivalent.
    /// </summary>
    /// <param name="s">A string containing a angle to convert.</param>
    /// <returns>A angle equivalent to the angle specified in s.</returns>
    public static Angle Parse(string s)
        => Parse(s, null);

    /// <summary>
    /// Converts the string representation of an angle using the specified culture.
    /// </summary>
    /// <param name="s">The angle text.</param>
    /// <param name="provider">The culture-specific formatting provider.</param>
    /// <returns>The parsed angle.</returns>
    public static Angle Parse(string s, IFormatProvider provider)
    {
        if (s == null) throw new ArgumentNullException(nameof(s));
        var symbols = new[] { Symbols.DegreeUnit, Symbols.ArcminuteUnit, Symbols.ArcsecondUnit };
        string[] split;
        if (s.IndexOf(';') >= 0) split = s.Split(';');
        else if (s.IndexOfAny(new[] { '°', '\'', '"' }) >= 0) split = s.Split(symbols, StringSplitOptions.RemoveEmptyEntries);
        else if (NumberFormatInfo.GetInstance(provider).NumberDecimalSeparator != "," && s.IndexOf(',') >= 0) split = s.Split(',');
        else split = new[] { s };
        if (split.Length == 1) return new Angle(double.Parse(split[0], provider));
        if (split.Length < 2 || split.Length > 3) throw new FormatException("Invalid angle components.");

        var degree = int.Parse(split[0], provider);
        var minute = int.Parse(split[1], provider);
        var second = split.Length == 3 ? float.Parse(split[2], provider) : 0f;
        var negative = split[0].TrimStart().StartsWith(NumberFormatInfo.GetInstance(provider).NegativeSign, StringComparison.Ordinal);
        if (negative && degree == 0)
        {
            if (minute != 0) minute = -Math.Abs(minute);
            else second = -Math.Abs(second);
        }

        return new Angle(degree, minute, second);
    }

#if !NETFRAMEWORK
    static Angle IParsable<Angle>.Parse(string s, IFormatProvider provider)
        => Parse(s, provider);

    static bool IParsable<Angle>.TryParse(string s, IFormatProvider provider, out Angle result)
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
#endif

    /// <summary>
    /// Converts from radian.
    /// </summary>
    /// <param name="radian">The radian.</param>
    /// <param name="boundary">The boundary options.</param>
    /// <returns>An angle.</returns>
    public static Angle FromRadian(double radian, BoundaryOptions boundary)
        => new(radian * 180 / Math.PI, boundary);

    /// <summary>
    /// Converts from radian.
    /// </summary>
    /// <param name="radian">The radian.</param>
    /// <returns>An angle.</returns>
    public static Angle FromRadian(double radian)
        => new(radian * 180 / Math.PI);

    /// <summary>
    /// Converts from radian.
    /// </summary>
    /// <param name="radian">The radian.</param>
    /// <param name="boundary">The boundary options.</param>
    /// <returns>An angle.</returns>
    public static Angle FromRadian(decimal radian, BoundaryOptions boundary)
        => new(radian * 180 / (decimal)Math.PI, boundary);

    /// <summary>
    /// Converts from radian.
    /// </summary>
    /// <param name="radian">The radian.</param>
    /// <returns>An angle.</returns>
    public static Angle FromRadian(decimal radian)
        => new(radian * 180 / (decimal)Math.PI);

    /// <summary>
    /// Converts from radian.
    /// </summary>
    /// <param name="radian">The radian.</param>
    /// <returns>An angle.</returns>
    public static Angle FromRadian(float radian)
        => new(radian * 180 / Math.PI);

    /// <summary>
    /// Returns a new angle that adds the specified number of degrees to the value of this instance.
    /// </summary>
    /// <param name="value">A number of whole and fractional degrees. The value parameter can be negative or positive.</param>
    public Angle AddDegrees(int value)
        => new(DegreesDecimal + value);

    /// <summary>
    /// Returns a new angle that adds the specified number of arcminutes to the value of this instance.
    /// </summary>
    /// <param name="value">A number of whole and fractional arcminutes. The value parameter can be negative or positive.</param>
    public Angle AddArcminutes(int value)
        => new(DegreesDecimal + value / 60m);

    /// <summary>
    /// Returns a new angle that adds the specified number of arcseconds to the value of this instance.
    /// </summary>
    /// <param name="value">A number of whole and fractional arcseconds. The value parameter can be negative or positive.</param>
    public Angle AddArcseconds(float value)
        => new(DegreesDecimal + (decimal)value / 3600m);

    /// <summary>
    /// Compares the current object with another object of the same type.
    /// </summary>
    /// <returns>
    /// A value that indicates the relative order of the objects being compared. The return value has the following meanings: Value Meaning Less than zero This object is less than the <paramref name="other"/> parameter.Zero This object is equal to <paramref name="other"/>. Greater than zero This object is greater than <paramref name="other"/>. 
    /// </returns>
    /// <param name="other">An object to compare with this object.</param>
    public int CompareTo(object other)
        => other is IAngle angle ? CompareTo(angle) : Degrees.CompareTo(other);

    /// <summary>
    /// Compares the current object with another object of the same type.
    /// </summary>
    /// <returns>
    /// A value that indicates the relative order of the objects being compared. The return value has the following meanings:
    /// Value Meaning Less than zero This object is less than the <paramref name="other"/> parameter.
    /// Zero This object is equal to <paramref name="other"/>.
    /// Greater than zero This object is greater than <paramref name="other"/>. 
    /// </returns>
    /// <param name="other">An object to compare with this object.</param>
    public int CompareTo(IAngle other)
    {
        if (other is null) return Degrees.CompareTo(null);
        return Degrees.CompareTo(other.Degrees);
    }

    /// <summary>
    /// Compares the current object with another object of the same type.
    /// </summary>
    /// <returns>
    /// A value that indicates the relative order of the objects being compared. The return value has the following meanings: Value Meaning Less than zero This object is less than the <paramref name="other"/> parameter.Zero This object is equal to <paramref name="other"/>. Greater than zero This object is greater than <paramref name="other"/>. 
    /// </returns>
    /// <param name="other">An object to compare with this object.</param>
    public int CompareTo(double other)
        => Degrees.CompareTo(other);

    /// <summary>
    /// Compares the current object with another object of the same type.
    /// </summary>
    /// <returns>
    /// A value that indicates the relative order of the objects being compared. The return value has the following meanings: Value Meaning Less than zero This object is less than the <paramref name="other"/> parameter.Zero This object is equal to <paramref name="other"/>. Greater than zero This object is greater than <paramref name="other"/>. 
    /// </returns>
    /// <param name="other">An object to compare with this object.</param>
    public int CompareTo(decimal other)
        => DegreesDecimal.CompareTo(other);

    /// <summary>
    /// Compares the current object with another object of the same type.
    /// </summary>
    /// <returns>
    /// A value that indicates the relative order of the objects being compared. The return value has the following meanings: Value Meaning Less than zero This object is less than the <paramref name="other"/> parameter.Zero This object is equal to <paramref name="other"/>. Greater than zero This object is greater than <paramref name="other"/>.
    /// </returns>
    /// <param name="other">An object to compare with this object.</param>
    public int CompareTo(int other)
        => Degrees.CompareTo(other);

    /// <summary>
    /// Returns the hash code for this instance.
    /// </summary>
    /// <returns>A 32-bit signed integer that is the hash code for this instance.</returns>
    public override int GetHashCode()
        => Degrees.GetHashCode();

    /// <summary>
    /// Indicates whether the current object is equal to another object of the same type.
    /// </summary>
    /// <returns>
    /// true if the current object is equal to the <paramref name="other"/> parameter; otherwise, false.
    /// </returns>
    /// <param name="other">An object to compare with this object.</param>
    public override bool Equals(object other)
    {
        if (other is null) return false;
        if (other is Angle a2) return Equals(a2);
        if (other is IAngle a) return Equals(a);
        if (other is double d) return Equals(d);
        if (other is decimal d2) return DegreesDecimal.Equals(d2);
        if (other is int i) return Equals(i);
        return Degrees.Equals(other);
    }

    /// <summary>
    /// Indicates whether the current object is equal to another object of the same type.
    /// </summary>
    /// <returns>
    /// true if the current object is equal to the <paramref name="other"/> parameter; otherwise, false.
    /// </returns>
    /// <param name="other">An object to compare with this object.</param>
    public bool Equals(Angle other)
        => Degrees.Equals(other.Degrees);

    /// <summary>
    /// Indicates whether the current object is equal to another object of the same type.
    /// </summary>
    /// <returns>
    /// true if the current object is equal to the <paramref name="other"/> parameter; otherwise, false.
    /// </returns>
    /// <param name="other">An object to compare with this object.</param>
    public bool Equals(IAngle other)
        => other is not null && Degrees.Equals(other.Degrees);

    /// <summary>
    /// Indicates whether the current object is equal to another object of the same type.
    /// </summary>
    /// <returns>
    /// true if the current object is equal to the <paramref name="other"/> parameter; otherwise, false.
    /// </returns>
    /// <param name="other">An object to compare with this object.</param>
    public bool Equals(double other)
        => Degrees.Equals(other);

    /// <summary>
    /// Indicates whether the current object is equal to another object of the same type.
    /// </summary>
    /// <returns>
    /// true if the current object is equal to the <paramref name="other"/> parameter; otherwise, false.
    /// </returns>
    /// <param name="other">An object to compare with this object.</param>
    public bool Equals(decimal other)
        => DegreesDecimal.Equals(other);

    /// <summary>
    /// Indicates whether the current object is equal to another object of the same type.
    /// </summary>
    /// <returns>
    /// true if the current object is equal to the <paramref name="other"/> parameter; otherwise, false.
    /// </returns>
    /// <param name="other">An object to compare with this object.</param>
    public bool Equals(int other)
        => Degrees.Equals(other);

    /// <summary>
    /// Pluses another value.
    /// this + value
    /// </summary>
    /// <param name="value">A given value to be added.</param>
    /// <returns>A result after addition.</returns>
    public Angle Plus(Angle value)
        => new(Degrees + value.Degrees);

    /// <summary>
    /// Minuses another value.
    /// this - value
    /// </summary>
    /// <param name="value">A given value to be added.</param>
    /// <returns>A result after subtraction.</returns>
    public Angle Minus(Angle value)
        => new(Degrees - value.Degrees);

    /// <summary>
    /// Negates the current value.
    /// -this
    /// </summary>
    /// <returns>A result after negation.</returns>
    public Angle Negate()
        => new(-Degrees);

    /// <summary>
    /// Gets the absolute value.
    /// Math.Abs(this)
    /// </summary>
    /// <returns>A absolute result.</returns>
    public Angle Abs()
        => new(AbsDegrees);

    /// <summary>
    /// Returns the angle string value of this instance.
    /// </summary>
    /// <returns>A System.String containing this angle.</returns>
    public override string ToString()
        => (IsNegative ? "-" : string.Empty) + Abs().ToAbsAngleString();

    internal static void AdaptValue(BoundaryOptions boundary, ref int degree, ref int minute, ref float second)
    {
        if (boundary == null) return;
        var max = boundary.MaxDegree;
        if (max <= 0) throw new ArgumentOutOfRangeException(nameof(boundary), "MaxDegree should be greater than 0.");
        if (second >= 60 || second < 0)
        {
            var m = (int)second / 60;
            second %= 60;
            if (second < 0)
            {
                second += 60;
                m--;
            }

            minute += m;
        }

        if (minute >= 60 || minute < 0)
        {
            var d = minute / 60;
            minute %= 60;
            if (minute < 0)
            {
                minute += 60;
                d--;
            }

            degree += d;
        }

        switch (boundary.RectifyMode)
        {
            case RectifyModes.Bounce:
                {
                    var len = max * 2;
                    if (!boundary.CanBeNegative)
                    {
                        degree %= len;
                        if (degree < 0) degree += len;
                        if (degree < max) return;
                        if (degree == max && minute == 0 && second == 0) return;
                        degree -= max;
                        ReverseInDegree(ref degree, ref minute, ref second);
                        return;
                    }

                    degree %= len * 2;
                    if (degree < max && degree > -max) return;
                    var isPos = degree > 0;
                    if (degree > max)
                    {
                        degree = len - degree;
                        if (degree >= 0) ReverseInDegree(ref degree, ref minute, ref second);
                        return;
                    }

                    if (degree < max)
                    {
                        degree = -len - degree;
                        if (degree <= 0) ReverseInDegree(ref degree, ref minute, ref second);
                        return;
                    }

                    if (minute == 0 && second == 0) return;
                    degree += isPos ? -1 : 1;
                    ReverseInDegree(ref degree, ref minute, ref second);
                    return;
                }
            case RectifyModes.Cycle:
                {
                    if (!boundary.CanBeNegative)
                    {
                        degree %= max;
                        if (degree >= 0) return;
                        degree += max;
                        ReverseInDegree(ref degree, ref minute, ref second);
                        return;
                    }

                    var len = max * 2;
                    degree %= len;
                    if (degree < max && degree > -max) return;
                    var isPos = degree > 0;
                    if (degree > max)
                    {
                        degree -= len;
                        ReverseInDegree(ref degree, ref minute, ref second);
                        return;
                    }

                    if (degree < max)
                    {
                        degree += len;
                        ReverseInDegree(ref degree, ref minute, ref second);
                        return;
                    }

                    if (minute == 0 && second == 0) return;
                    degree = isPos ? -max : max;
                    ReverseInDegree(ref degree, ref minute, ref second);
                    return;
                }
            default:
                {

                    if (!boundary.CanBeNegative && degree < 0)
                        throw new ArgumentOutOfRangeException(nameof(Degree), "Cannot be less than 0 degree.");
                    var abs = Math.Abs(degree);
                    if (abs > max || (abs == max && minute > 0 && second > 0))
                        throw new ArgumentOutOfRangeException(nameof(Degree), string.Format("Cannot be greater than {0} degrees.", boundary.MaxDegree));
                    return;
                }
        }
    }

    internal static void AdaptValue(BoundaryOptions boundary, ref int degree, ref int minute, ref decimal second)
    {
        if (boundary == null) return;
        var max = boundary.MaxDegree;
        if (max <= 0) throw new ArgumentOutOfRangeException(nameof(boundary), "MaxDegree should be greater than 0.");
        if (second >= 60 || second < 0)
        {
            var m = (int)second / 60;
            second %= 60;
            if (second < 0)
            {
                second += 60;
                m--;
            }

            minute += m;
        }

        if (minute >= 60 || minute < 0)
        {
            var d = minute / 60;
            minute %= 60;
            if (minute < 0)
            {
                minute += 60;
                d--;
            }

            degree += d;
        }

        switch (boundary.RectifyMode)
        {
            case RectifyModes.Bounce:
                {
                    var len = max * 2;
                    if (!boundary.CanBeNegative)
                    {
                        degree %= len;
                        if (degree < 0) degree += len;
                        if (degree < max) return;
                        if (degree == max && minute == 0 && second == 0) return;
                        degree -= max;
                        ReverseInDegree(ref degree, ref minute, ref second);
                        return;
                    }

                    degree %= len * 2;
                    if (degree < max && degree > -max) return;
                    var isPos = degree > 0;
                    if (degree > max)
                    {
                        degree = len - degree;
                        if (degree >= 0) ReverseInDegree(ref degree, ref minute, ref second);
                        return;
                    }

                    if (degree < max)
                    {
                        degree = -len - degree;
                        if (degree <= 0) ReverseInDegree(ref degree, ref minute, ref second);
                        return;
                    }

                    if (minute == 0 && second == 0) return;
                    degree += isPos ? -1 : 1;
                    ReverseInDegree(ref degree, ref minute, ref second);
                    return;
                }
            case RectifyModes.Cycle:
                {
                    if (!boundary.CanBeNegative)
                    {
                        degree %= max;
                        if (degree >= 0) return;
                        degree += max;
                        ReverseInDegree(ref degree, ref minute, ref second);
                        return;
                    }

                    var len = max * 2;
                    degree %= len;
                    if (degree < max && degree > -max) return;
                    var isPos = degree > 0;
                    if (degree > max)
                    {
                        degree -= len;
                        ReverseInDegree(ref degree, ref minute, ref second);
                        return;
                    }

                    if (degree < max)
                    {
                        degree += len;
                        ReverseInDegree(ref degree, ref minute, ref second);
                        return;
                    }

                    if (minute == 0 && second == 0) return;
                    degree = isPos ? -max : max;
                    ReverseInDegree(ref degree, ref minute, ref second);
                    return;
                }
            default:
                {

                    if (!boundary.CanBeNegative && degree < 0)
                        throw new ArgumentOutOfRangeException(nameof(Degree), "Cannot be less than 0 degree.");
                    var abs = Math.Abs(degree);
                    if (abs > max || (abs == max && minute > 0 && second > 0))
                        throw new ArgumentOutOfRangeException(nameof(Degree), string.Format("Cannot be greater than {0} degrees.", boundary.MaxDegree));
                    return;
                }
        }
    }

    private static void ReverseInDegree(ref int degree, ref int minute, ref float second)
    {
        second = -second;
        if (second < 0)
        {
            second += 60;
            minute++;
        }

        minute = -minute;
        if (minute < 0)
        {
            minute += 60;
            if (degree > 0) degree--;
            else degree++;
        }
    }

    private static void ReverseInDegree(ref int degree, ref int minute, ref decimal second)
    {
        second = -second;
        if (second < 0)
        {
            second += 60;
            minute++;
        }

        minute = -minute;
        if (minute < 0)
        {
            minute += 60;
            if (degree > 0) degree--;
            else degree++;
        }
    }
}
