using System;
using System.Diagnostics;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Text.Json.Serialization;
using Trivial.Reflection;
using Trivial.Text;
using static Trivial.Maths.Angle;

namespace Trivial.Maths;

#if !NETFRAMEWORK
/// <summary>
/// The struct of degree (angle).
/// </summary>
[JsonConverter(typeof(JsonGenericAngleConverterFactory))]
public readonly partial struct Angle<T> : IAngle<T>, IObjectRef<T>, IComparable, IComparable<Angle<T>>, IEquatable<Angle<T>>, IComparable<T>, IEquatable<T>,
    IAdditionOperators<Angle<T>, Angle<T>, Angle<T>>, IAdditionOperators<Angle<T>, IAngle, Angle<T>>, ISubtractionOperators<Angle<T>, Angle<T>, Angle<T>>, ISubtractionOperators<Angle<T>, IAngle, Angle<T>>, IMultiplyOperators<Angle<T>, int, Angle<T>>, IMultiplyOperators<Angle<T>, long, Angle<T>>, IMultiplyOperators<Angle<T>, float, Angle<T>>, IMultiplyOperators<Angle<T>, decimal, Angle<T>>, IDivisionOperators<Angle<T>, int, Angle<T>>, IDivisionOperators<Angle<T>, long, Angle<T>>, IDivisionOperators<Angle<T>, float, Angle<T>>, IDivisionOperators<Angle<T>, double, Angle<T>>, IUnaryNegationOperators<Angle<T>, Angle<T>>, IParsable<Angle<T>>
    where T : IFloatingPoint<T>
{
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
        if (T.IsNaN(degrees)) degrees = T.Zero;
        var degree = int.CreateChecked(degrees);
        var restValue = (T.Abs(degrees) - T.CreateChecked(Math.Abs(degree))) * T.CreateChecked(60);
        var minute = int.CreateChecked(restValue);
        var second = (restValue - T.CreateChecked(minute)) * T.CreateChecked(60);
        var d = degree;
        var m = minute;
        var s = second;
        AdaptValue(boundary, ref degree, ref minute, ref second);
        Degree = degree;
        Arcminute = minute;
        Arcsecond = second;
        if (minute == m && second == s)
        {
            if (degree == d)
            {
                Degrees = degrees;
                return;
            }

            Degrees = T.CreateChecked(degree) + T.Abs(degrees % T.One);
        }
        else
        {
            Degrees = T.CreateChecked(degree) + T.CreateChecked(minute) / T.CreateChecked(60) + second / T.CreateChecked(3600);
        }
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
        AdaptValue(boundary, ref degree, ref minute, ref second);
        Degree = degree;
        Arcminute = Math.Abs(minute);
        Arcsecond = T.Abs(second);
        var sign = degree < 0 || (degree == 0 && (minute < 0 || (minute == 0 && second < T.Zero))) ? -1 : 1;
        var magnitude = T.CreateChecked(Math.Abs((long)degree))
            + T.CreateChecked(Math.Abs((long)minute)) / T.CreateChecked(60)
            + T.Abs(second) / T.CreateChecked(3600);
        Degrees = T.CreateChecked(sign) * magnitude;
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
    /// Gets a value indicating whether it is positive.
    /// </summary>
    [JsonIgnore]
    public readonly bool IsPositive => Degrees > T.Zero;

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
    public readonly bool IsNegative => Degrees < T.Zero;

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
        => leftValue.Degrees < rightValue.Degrees;

    /// <summary>
    /// Compares if left is smaller than right.
    /// </summary>
    /// <param name="leftValue">The left value to compare.</param>
    /// <param name="rightValue">The right value to compare.</param>
    /// <returns><c>true</c> if the left one is smaller than the right one; otherwise, <c>false</c>.</returns>
    public static bool operator <(Angle<T> leftValue, IAngle rightValue)
    {
        if (rightValue is null) return true;
        return double.CreateChecked(leftValue.Degrees) < rightValue.Degrees;
    }

    /// <summary>
    /// Compares if left is greater than right.
    /// </summary>
    /// <param name="leftValue">The left value to compare.</param>
    /// <param name="rightValue">The right value to compare.</param>
    /// <returns><c>true</c> if the left one is greater than the right one; otherwise, <c>false</c>.</returns>
    public static bool operator >(Angle<T> leftValue, Angle<T> rightValue)
        => leftValue.Degrees > rightValue.Degrees;

    /// <summary>
    /// Compares if left is greater than right.
    /// </summary>
    /// <param name="leftValue">The left value to compare.</param>
    /// <param name="rightValue">The right value to compare.</param>
    /// <returns><c>true</c> if the left one is greater than the right one; otherwise, <c>false</c>.</returns>
    public static bool operator >(Angle<T> leftValue, IAngle rightValue)
    {
        if (rightValue is null) return false;
        return double.CreateChecked(leftValue.Degrees) > rightValue.Degrees;
    }

    /// <summary>
    /// Compares if left is smaller than or equals to right.
    /// </summary>
    /// <param name="leftValue">The left value to compare.</param>
    /// <param name="rightValue">The right value to compare.</param>
    /// <returns><c>true</c> if the left one is smaller than or equals to the right one; otherwise, <c>false</c>.</returns>
    public static bool operator <=(Angle<T> leftValue, Angle<T> rightValue)
        => leftValue.Degrees <= rightValue.Degrees;

    /// <summary>
    /// Compares if left is smaller than or equals to right.
    /// </summary>
    /// <param name="leftValue">The left value to compare.</param>
    /// <param name="rightValue">The right value to compare.</param>
    /// <returns><c>true</c> if the left one is smaller than or equals to the right one; otherwise, <c>false</c>.</returns>
    public static bool operator <=(Angle<T> leftValue, IAngle rightValue)
    {
        if (rightValue is null) return true;
        return double.CreateChecked(leftValue.Degrees) <= rightValue.Degrees;
    }

    /// <summary>
    /// Compares if left is greater than or equals to right.
    /// </summary>
    /// <param name="leftValue">The left value to compare.</param>
    /// <param name="rightValue">The right value to compare.</param>
    /// <returns><c>true</c> if the left one is greater than or equals to the right one; otherwise, <c>false</c>.</returns>
    public static bool operator >=(Angle<T> leftValue, Angle<T> rightValue)
        => leftValue.Degrees >= rightValue.Degrees;

    /// <summary>
    /// Compares if left is greater than or equals to right.
    /// </summary>
    /// <param name="leftValue">The left value to compare.</param>
    /// <param name="rightValue">The right value to compare.</param>
    /// <returns><c>true</c> if the left one is greater than or equals to the right one; otherwise, <c>false</c>.</returns>
    public static bool operator >=(Angle<T> leftValue, IAngle rightValue)
    {
        if (rightValue is null) return false;
        return double.CreateChecked(leftValue.Degrees) >= rightValue.Degrees;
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
    public static decimal GetDegrees(int degree, int minute, decimal second)
    {
        var sign = degree < 0 || (degree == 0 && (minute < 0 || (minute == 0 && second < 0))) ? -1m : 1m;
        return sign * (Math.Abs((decimal)degree) + Math.Abs((decimal)minute) / 60m + Math.Abs(second) / 3600m);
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
        => Degrees.CompareTo(other);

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
    public readonly int CompareTo(Angle<T> other)
        => Degrees.CompareTo(other.Degrees);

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
    public readonly int CompareTo(IAngle other)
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
        => Degrees.CompareTo(other);

    /// <summary>
    /// Compares the current object with another object of the same type.
    /// </summary>
    /// <returns>
    /// A value that indicates the relative order of the objects being compared. The return value has the following meanings: Value Meaning Less than zero This object is less than the <paramref name="other"/> parameter.Zero This object is equal to <paramref name="other"/>. Greater than zero This object is greater than <paramref name="other"/>. 
    /// </returns>
    /// <param name="other">An object to compare with this object.</param>
    public readonly int CompareTo(decimal other)
        => Degrees.CompareTo(other);

    /// <summary>
    /// Compares the current object with another object of the same type.
    /// </summary>
    /// <returns>
    /// A value that indicates the relative order of the objects being compared. The return value has the following meanings: Value Meaning Less than zero This object is less than the <paramref name="other"/> parameter.Zero This object is equal to <paramref name="other"/>. Greater than zero This object is greater than <paramref name="other"/>. 
    /// </returns>
    /// <param name="other">An object to compare with this object.</param>
    public readonly int CompareTo(int other)
        => Degrees.CompareTo(other);

    /// <summary>
    /// Returns the hash code for this instance.
    /// </summary>
    /// <returns>A 32-bit signed integer that is the hash code for this instance.</returns>
    public readonly override int GetHashCode()
        => Degrees.GetHashCode();

    /// <summary>
    /// Indicates whether the current object is equal to another object of the same type.
    /// </summary>
    /// <returns>
    /// true if the current object is equal to the <paramref name="other"/> parameter; otherwise, false.
    /// </returns>
    /// <param name="other">An object to compare with this object.</param>
    public readonly override bool Equals(object other)
    {
        if (other is null) return false;
        if (other is Angle<T> a2) return Equals(a2);
        if (other is IAngle a) return Equals(a);
        if (other is T t) return Equals(t);
        if (other is double d) return Equals(d);
        if (other is decimal d2) return Equals(d2);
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
        => Degrees.Equals(other.Degrees);

    /// <summary>
    /// Indicates whether the current object is equal to another object of the same type.
    /// </summary>
    /// <returns>
    /// true if the current object is equal to the <paramref name="other"/> parameter; otherwise, false.
    /// </returns>
    /// <param name="other">An object to compare with this object.</param>
    public readonly bool Equals(Model other)
        => other is not null && Degrees.Equals(other.Degrees);

    /// <summary>
    /// Indicates whether the current object is equal to another object of the same type.
    /// </summary>
    /// <returns>
    /// true if the current object is equal to the <paramref name="other"/> parameter; otherwise, false.
    /// </returns>
    /// <param name="other">An object to compare with this object.</param>
    public readonly bool Equals(IAngle other)
        => other is not null && double.CreateChecked(Degrees).Equals(other.Degrees);

    /// <summary>
    /// Indicates whether the current object is equal to another object of the same type.
    /// </summary>
    /// <returns>
    /// true if the current object is equal to the <paramref name="other"/> parameter; otherwise, false.
    /// </returns>
    /// <param name="other">An object to compare with this object.</param>
    public readonly bool Equals(double other)
        => Degrees.Equals(other);

    /// <summary>
    /// Indicates whether the current object is equal to another object of the same type.
    /// </summary>
    /// <returns>
    /// true if the current object is equal to the <paramref name="other"/> parameter; otherwise, false.
    /// </returns>
    /// <param name="other">An object to compare with this object.</param>
    public readonly bool Equals(decimal other)
        => Degrees.Equals(other);

    /// <summary>
    /// Indicates whether the current object is equal to another object of the same type.
    /// </summary>
    /// <returns>
    /// true if the current object is equal to the <paramref name="other"/> parameter; otherwise, false.
    /// </returns>
    /// <param name="other">An object to compare with this object.</param>
    public readonly bool Equals(int other)
        => Degrees.Equals(other);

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
        => (IsNegative ? "-" : string.Empty) + new Angle<T>(AbsDegrees).ToAbsAngleString();


    internal static void AdaptValue(BoundaryOptions boundary, ref int degree, ref int minute, ref T second)
    {
        if (boundary == null) return;
        var max = boundary.MaxDegree;
        if (max <= 0) throw new ArgumentOutOfRangeException(nameof(boundary), "MaxDegree should be greater than 0.");
        var sixty = T.CreateChecked(60);
        if (second >= sixty || second < T.Zero)
        {
            var m = int.CreateChecked(second) / 60;
            second %= sixty;
            if (second < T.Zero)
            {
                second += sixty;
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
                        if (degree == max && minute == 0 && second == T.Zero) return;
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

                    if (minute == 0 && second == T.Zero) return;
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

                    if (minute == 0 && second == T.Zero) return;
                    degree = isPos ? -max : max;
                    ReverseInDegree(ref degree, ref minute, ref second);
                    return;
                }
            default:
                {

                    if (!boundary.CanBeNegative && degree < 0)
                        throw new ArgumentOutOfRangeException(nameof(Degree), "Cannot be less than 0 degree.");
                    var abs = Math.Abs(degree);
                    if (abs > max || (abs == max && minute > 0 && second > T.Zero))
                        throw new ArgumentOutOfRangeException(nameof(Degree), string.Format("Cannot be greater than {0} degrees.", boundary.MaxDegree));
                    return;
                }
        }
    }

    private static void ReverseInDegree(ref int degree, ref int minute, ref T second)
    {
        second = -second;
        if (second < T.Zero)
        {
            second += T.CreateChecked(60);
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
#endif
