// --------------------------------------------------------------------------------------------------------------------
// <copyright file="Angle\Model.cs" company="Nanchang Jinchen Software Co., Ltd.">
//   Copyright (c) 2010 Nanchang Jinchen Software Co., Ltd. All rights reserved.
// </copyright>
// <summary>
//   The model of angle.
// </summary>
// <author>Kingcean Tuan</author>
// --------------------------------------------------------------------------------------------------------------------

using System;
using System.Diagnostics;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Text.Json.Serialization;
using Trivial.Geography;
using Trivial.Reflection;
using Trivial.Text;

namespace Trivial.Maths;

/// <summary>
/// The struct of degree (angle).
/// </summary>
public partial struct Angle
{
    /// <summary>
    /// The angle model.
    /// </summary>
    [JsonConverter(typeof(JsonAngleModelConverter))]
    [Guid("CCBBA736-206B-463B-9513-1ED2908E5A9D")]
    public class Model : IBoundaryAngle, ISignedAngle, ICloneable, IObjectRef<double>, IComparable, IEquatable<Model>, IComparable<IAngle>, IEquatable<IAngle>, IComparable<double>, IEquatable<double>, IComparable<int>, IEquatable<int>
#if !NETFRAMEWORK
, IAdditionOperators<Model, IAngle, Model>, ISubtractionOperators<Model, IAngle, Model>, IMultiplyOperators<Model, int, Model>, IMultiplyOperators<Model, long, Model>, IMultiplyOperators<Model, float, Model>, IMultiplyOperators<Model, double, Model>, IDivisionOperators<Model, int, Model>, IDivisionOperators<Model, long, Model>, IDivisionOperators<Model, float, Model>, IDivisionOperators<Model, double, Model>, IUnaryNegationOperators<Model, Model>, IParsable<Model>
#endif
    {
        /// <summary>
        /// The total degrees value.
        /// </summary>
        private double? raw;

        /// <summary>
        /// The degree value.
        /// </summary>
        private int degree;

        /// <summary>
        /// The minute value.
        /// </summary>
        private int minute;

        /// <summary>
        /// The second value.
        /// </summary>
        private float second;

        /// <summary>
        /// Initializes a new instance of the Angle.Model class.
        /// </summary>
        public Model()
        {
        }

        /// <summary>
        /// Initializes a new instance of the Angle.Model class.
        /// </summary>
        /// <param name="boundary">The boundary options.</param>
        public Model(BoundaryOptions boundary) : this(0, boundary)
        {
        }

        /// <summary>
        /// Initializes a new instance of the Angle.Model class.
        /// </summary>
        /// <param name="degrees">The total degrees.</param>
        /// <param name="boundary">The boundary options.</param>
        public Model(double degrees, BoundaryOptions boundary = null)
        {
            Boundary = boundary;
            SetDegrees(degrees);
        }

        /// <summary>
        /// Initializes a new instance of the Angle.Model class.
        /// </summary>
        /// <param name="degrees">The total degrees.</param>
        /// <param name="boundary">The boundary options.</param>
        public Model(decimal degrees, BoundaryOptions boundary = null)
        {
            Boundary = boundary;
            SetDegrees(degrees);
        }

        /// <summary>
        /// Initializes a new instance of the Angle.Model class.
        /// </summary>
        /// <param name="degree">The degree part.</param>
        /// <param name="boundary">The boundary options.</param>
        public Model(int degree, BoundaryOptions boundary = null)
            : this(degree, 0, 0, boundary)
        {
        }

        /// <summary>
        /// Initializes a new instance of the Angle.Model class.
        /// </summary>
        /// <param name="degree">The degree part.</param>
        /// <param name="minute">The minute part.</param>
        /// <param name="second">The second part.</param>
        public Model(int degree, int minute, float second = 0f)
            : this(degree, minute, second, null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the Angle.Model class.
        /// </summary>
        /// <param name="degree">The degree part.</param>
        /// <param name="minute">The minute part.</param>
        /// <param name="second">The second part.</param>
        /// <param name="boundary">The boundary options.</param>
        public Model(int degree, int minute, float second, BoundaryOptions boundary)
        {
            Boundary = boundary;
            SetComponents(degree, minute, second);
        }

        /// <summary>
        /// Initializes a new instance of the Angle.Model class.
        /// </summary>
        /// <param name="degree">The degree part.</param>
        /// <param name="minute">The minute part.</param>
        /// <param name="second">The second part.</param>
        public Model(int degree, int minute, int second)
            : this(degree, minute, (float)second)
        {
        }

        /// <summary>
        /// Initializes a new instance of the Angle.Model class.
        /// </summary>
        /// <param name="type">The axis of geographic coordinates.</param>
        /// <param name="degree">The degree part.</param>
        /// <param name="minute">The minute part.</param>
        /// <param name="second">The second part.</param>
        public Model(GeoCoordinateAxis type, int degree, int minute = 0, float second = 0f)
            : this(degree, minute, second, AngleExtensions.GetBoundaryOptions(type))
        {
        }

        /// <summary>
        /// Initializes a new instance of the Angle.Model class.
        /// </summary>
        /// <param name="type">The axis of geographic coordinates.</param>
        /// <param name="degree">The degree part.</param>
        /// <param name="minute">The minute part.</param>
        /// <param name="second">The second part.</param>
        public Model(GeoCoordinateAxis type, int degree, int minute, int second)
            : this(degree, minute, second, AngleExtensions.GetBoundaryOptions(type))
        {
        }

        /// <summary>
        /// Initializes a new instance of the Angle.Model class.
        /// </summary>
        /// <param name="type">The axis of geographic coordinates.</param>
        /// <param name="degrees">The total degrees.</param>
        public Model(GeoCoordinateAxis type, double degrees)
            : this(degrees, AngleExtensions.GetBoundaryOptions(type))
        {
        }

        /// <summary>
        /// Initializes a new instance of the Angle.Model class.
        /// </summary>
        /// <param name="type">The axis of geographic coordinates.</param>
        /// <param name="degrees">The total degrees.</param>
        public Model(GeoCoordinateAxis type, decimal degrees)
            : this(degrees, AngleExtensions.GetBoundaryOptions(type))
        {
        }

        /// <summary>
        /// Gets the boundary options.
        /// </summary>
        public BoundaryOptions Boundary { get; protected set; }

        /// <summary>
        /// Gets or sets a value indicating whether it is positive.
        /// </summary>
        [JsonIgnore]
        public bool IsPositive
        {
            get => Degrees > 0;
            set
            {
                var current = Degrees;
                if (current != 0 && (current > 0) != value) SetSignedComponents(degree, minute, second, !value);
            }
        }

        /// <summary>
        /// Gets or sets the absolute degree of the angle.
        /// </summary>
        [JsonIgnore]
        public int AbsDegree => Math.Abs(degree);

        /// <summary>
        /// Gets or sets the degree of the angle.
        /// </summary>
        public int Degree
        {
            get
            {
                return degree;
            }

            set
            {
                if (degree == value) return;
                var adjusted = new Angle((decimal)value, Boundary);
                SetSignedComponents(adjusted.Degree, minute, second,
                    adjusted.IsNegative || (adjusted.IsZero && value == 0 && Degrees < 0));
            }
        }

        /// <summary>
        /// Gets or sets the arcminute of the angle.
        /// </summary>
        public int Arcminute
        {
            get
            {
                return minute;
            }

            set
            {
                if (minute == value) return;
                if (value >= 0)
                {
                    SetSignedComponents(degree, value, second, Degrees < 0);
                    return;
                }

                var minutes = Math.Abs((long)degree) * 60 + value;
                var seconds = second;
                var negative = Degrees < 0;
                if (minutes < 0)
                {
                    minutes = -minutes;
                    negative = !negative;
                    if (seconds != 0)
                    {
                        minutes--;
                        seconds = 60f - seconds;
                    }
                }
                SetSignedComponents(checked((int)(minutes / 60)), (int)(minutes % 60), seconds, negative);
            }
        }

        /// <summary>
        /// Gets or sets the arcsecond of the angle.
        /// </summary>
        public float Arcsecond
        {
            get
            {
                return second;
            }

            set
            {
                if (second == value) return;
                if (value >= 0)
                {
                    SetSignedComponents(degree, minute, value, Degrees < 0);
                    return;
                }

                var magnitude = Math.Abs((double)value);
                var wholeMinutes = checked((long)(magnitude / 60));
                var seconds = magnitude % 60;
                var baseMinutes = Math.Abs((long)degree) * 60 + minute;
                var negative = Degrees < 0;
                if (wholeMinutes > baseMinutes || (wholeMinutes == baseMinutes && seconds != 0))
                {
                    wholeMinutes -= baseMinutes;
                    negative = !negative;
                }
                else
                {
                    wholeMinutes = baseMinutes - wholeMinutes;
                    if (seconds != 0)
                    {
                        wholeMinutes--;
                        seconds = 60 - seconds;
                    }
                }

                SetSignedComponents(checked((int)(wholeMinutes / 60)), (int)(wholeMinutes % 60), (float)seconds, negative);
            }
        }

        /// <summary>
        /// Gets the absolute total degrees with float format.
        /// </summary>
        [JsonIgnore]
        public double AbsDegrees => Math.Abs(Degrees);

        /// <summary>
        /// Gets or sets the total degrees.
        /// </summary>
        [JsonIgnore]
        public double Degrees
        {
            get
            {
                return raw ?? 0;
            }

            set
            {
                SetDegrees(value);
            }
        }

        /// <summary>
        /// Converts to radians value.
        /// </summary>
        /// <returns>A double number for the angle.</returns>
        [JsonIgnore]
        public double Radians
        {
            get { return Degrees / 180 * Math.PI; }
            set { Degrees = value / Math.PI * 180; }
        }

        /// <summary>
        /// Converts to radians value which has not muliplied PI.
        /// </summary>
        /// <returns>A double number for the angle before mulipling PI.</returns>
        [JsonIgnore]
        public double RadiansWithoutPi
        {
            get { return Degrees / 180; }
            set { Degrees = value * 180; }
        }

        /// <summary>
        /// Converts to turns value.
        /// </summary>
        /// <returns>A single float about turns.</returns>
        [JsonIgnore]
        public double Turns
        {
            get { return Degrees / 360; }
            set { Degrees = value * 360; }
        }

        /// <summary>
        /// Converts to grads value.
        /// </summary>
        /// <returns>A single float about grads.</returns>
        [JsonIgnore]
        public double Grads
        {
            get { return Degrees / 0.9; }
            set { Degrees = value * 0.9; }
        }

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
        /// Converts a number to angle model.
        /// </summary>
        /// <param name="value">The raw value.</param>
        public static implicit operator Model(double value)
            => new(value);

        /// <summary>
        /// Converts a number to angle model.
        /// </summary>
        /// <param name="value">The raw value.</param>
        public static implicit operator Model(int value)
            => new(value);

        /// <summary>
        /// Converts an angle to angle model.
        /// </summary>
        /// <param name="value">The raw value.</param>
        public static implicit operator Model(Angle value)
            => new(value.Degrees);

        /// <summary>
        /// Converts a number to angle model.
        /// </summary>
        /// <param name="value">The raw value.</param>
        public static implicit operator Model(BaseJsonValueNode<long> value)
            => new((int)value.Value);

        /// <summary>
        /// Converts a number to angle model.
        /// </summary>
        /// <param name="value">The raw value.</param>
        public static implicit operator Model(BaseJsonValueNode<int> value)
            => new(value.Value);

        /// <summary>
        /// Converts a number to angle model.
        /// </summary>
        /// <param name="value">The raw value.</param>
        public static implicit operator Model(BaseJsonValueNode<double> value)
            => new(value.Value);

        /// <summary>
        /// Converts a number to angle model.
        /// </summary>
        /// <param name="value">The raw value.</param>
        public static implicit operator Model(BaseJsonValueNode<decimal> value)
            => new(value.Value);

        /// <summary>
        /// Converts a string to angle model.
        /// </summary>
        /// <param name="value">The raw value.</param>
        public static implicit operator Model(JsonStringNode value)
        {
            try
            {
                if (value is null || value.IsNullOrEmpty()) return null;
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
        /// Negates a specific angle.
        /// </summary>
        /// <param name="value">A value to create mirror.</param>
        /// <returns>A result mirrored with the specific angle.</returns>
        public static Model operator -(Model value)
        {
            if (value is null) return null;
            return new Model(-value.Degrees);
        }

        /// <summary>
        /// Pluses two angles.
        /// leftValue + rightValue
        /// </summary>
        /// <param name="leftValue">The left value for addition operator.</param>
        /// <param name="rightValue">The right value for addition operator.</param>
        /// <returns>A result after addition.</returns>
        public static Model operator +(Model leftValue, IAngle rightValue)
        {
            if (leftValue is null) leftValue = new Model();
            if (rightValue is null) rightValue = new Model();
            return new Model(leftValue.Degrees + rightValue.Degrees);
        }

        /// <summary>
        /// Minuses two angles.
        /// leftValue - rightValue
        /// </summary>
        /// <param name="leftValue">The left value for subtration operator.</param>
        /// <param name="rightValue">The right value for subtration operator.</param>
        /// <returns>A result after subtration.</returns>
        public static Model operator -(Model leftValue, IAngle rightValue)
        {
            if (leftValue is null) leftValue = new Model();
            if (rightValue is null) rightValue = new Model();
            return new Model(leftValue.Degrees - rightValue.Degrees);
        }

        /// <summary>
        /// Multiplies.
        /// leftValue * rightValue
        /// </summary>
        /// <param name="leftValue">The left value.</param>
        /// <param name="rightValue">The right value.</param>
        /// <returns>A result after multiply.</returns>
        public static Model operator *(Model leftValue, int rightValue)
        {
            if (leftValue is null) return null;
            return new Model(leftValue.Degrees * rightValue);
        }

        /// <summary>
        /// Multiplies.
        /// leftValue * rightValue
        /// </summary>
        /// <param name="leftValue">The left value.</param>
        /// <param name="rightValue">The right value.</param>
        /// <returns>A result after multiply.</returns>
        public static Model operator *(Model leftValue, long rightValue)
        {
            if (leftValue is null) return null;
            return new Model(leftValue.Degrees * rightValue);
        }

        /// <summary>
        /// Multiplies.
        /// leftValue * rightValue
        /// </summary>
        /// <param name="leftValue">The left value.</param>
        /// <param name="rightValue">The right value.</param>
        /// <returns>A result after multiply.</returns>
        public static Model operator *(Model leftValue, float rightValue)
        {
            if (leftValue is null) return null;
            return new Model(leftValue.Degrees * rightValue);
        }

        /// <summary>
        /// Multiplies.
        /// leftValue * rightValue
        /// </summary>
        /// <param name="leftValue">The left value.</param>
        /// <param name="rightValue">The right value.</param>
        /// <returns>A result after multiply.</returns>
        public static Model operator *(Model leftValue, double rightValue)
        {
            if (leftValue is null) return null;
            return new Model(leftValue.Degrees * rightValue);
        }

        /// <summary>
        /// Divides.
        /// leftValue / rightValue
        /// </summary>
        /// <param name="leftValue">The left value.</param>
        /// <param name="rightValue">The right value.</param>
        /// <returns>A result after dividing.</returns>
        public static Model operator /(Model leftValue, int rightValue)
        {
            if (leftValue is null) return null;
            return new Model(leftValue.Degrees / rightValue);
        }

        /// <summary>
        /// Divides.
        /// leftValue / rightValue
        /// </summary>
        /// <param name="leftValue">The left value.</param>
        /// <param name="rightValue">The right value.</param>
        /// <returns>A result after dividing.</returns>
        public static Model operator /(Model leftValue, long rightValue)
        {
            if (leftValue is null) return null;
            return new Model(leftValue.Degrees / rightValue);
        }

        /// <summary>
        /// Divides.
        /// leftValue / rightValue
        /// </summary>
        /// <param name="leftValue">The left value.</param>
        /// <param name="rightValue">The right value.</param>
        /// <returns>A result after dividing.</returns>
        public static Model operator /(Model leftValue, float rightValue)
        {
            if (leftValue is null) return null;
            return new Model(leftValue.Degrees / rightValue);
        }

        /// <summary>
        /// Divides.
        /// leftValue / rightValue
        /// </summary>
        /// <param name="leftValue">The left value.</param>
        /// <param name="rightValue">The right value.</param>
        /// <returns>A result after dividing.</returns>
        public static Model operator /(Model leftValue, double rightValue)
        {
            if (leftValue is null) return null;
            return new Model(leftValue.Degrees / rightValue);
        }

        /// <summary>
        /// Compares two angles to indicate if they are same.
        /// leftValue == rightValue
        /// </summary>
        /// <param name="leftValue">The left value to compare.</param>
        /// <param name="rightValue">The right value to compare.</param>
        /// <returns>A result after subtration.</returns>
        public static bool operator ==(Model leftValue, IAngle rightValue)
        {
            if (ReferenceEquals(leftValue, rightValue)) return true;
            if (leftValue is null || rightValue is null) return false;
            return leftValue.Equals(rightValue);
        }

        /// <summary>
        /// Compares two angles to indicate if they are different.
        /// leftValue != rightValue
        /// </summary>
        /// <param name="leftValue">The left value to compare.</param>
        /// <param name="rightValue">The right value to compare.</param>
        /// <returns>A result after subtration.</returns>
        public static bool operator !=(Model leftValue, IAngle rightValue)
        {
            if (ReferenceEquals(leftValue, rightValue)) return false;
            if (leftValue is null || rightValue is null) return true;
            return !leftValue.Equals(rightValue);
        }

        /// <summary>
        /// Compares if left is smaller than right.
        /// </summary>
        /// <param name="leftValue">The left value to compare.</param>
        /// <param name="rightValue">The right value to compare.</param>
        /// <returns>A result after subtration.</returns>
        public static bool operator <(Model leftValue, IAngle rightValue)
        {
            if (ReferenceEquals(leftValue, rightValue)) return false;
            if (leftValue is null) return true;
            if (rightValue is null) return false;
            return leftValue.CompareTo(rightValue) < 0;
        }

        /// <summary>
        /// Compares if left is greater than right.
        /// </summary>
        /// <param name="leftValue">The left value to compare.</param>
        /// <param name="rightValue">The right value to compare.</param>
        /// <returns>A result after subtration.</returns>
        public static bool operator >(Model leftValue, IAngle rightValue)
        {
            if (ReferenceEquals(leftValue, rightValue)) return false;
            if (leftValue is null) return false;
            if (rightValue is null) return true;
            return leftValue.CompareTo(rightValue) > 0;
        }

        /// <summary>
        /// Compares if left is smaller than or equals to right.
        /// </summary>
        /// <param name="leftValue">The left value to compare.</param>
        /// <param name="rightValue">The right value to compare.</param>
        /// <returns>A result after subtration.</returns>
        public static bool operator <=(Model leftValue, IAngle rightValue)
        {
            if (ReferenceEquals(leftValue, rightValue)) return true;
            if (leftValue is null) return true;
            if (rightValue is null) return false;
            return leftValue.CompareTo(rightValue) <= 0;
        }

        /// <summary>
        /// Compares if left is greater than or equals to right.
        /// </summary>
        /// <param name="leftValue">The left value to compare.</param>
        /// <param name="rightValue">The right value to compare.</param>
        /// <returns>A result after subtration.</returns>
        public static bool operator >=(Model leftValue, IAngle rightValue)
        {
            if (ReferenceEquals(leftValue, rightValue)) return true;
            if (leftValue is null) return false;
            if (rightValue is null) return true;
            return leftValue.CompareTo(rightValue) >= 0;
        }

        /// <summary>
        /// Creates a new instance of Angle with the same value as the value of this instance.
        /// </summary>
        /// <param name="obj">The Angle to copy.</param>
        /// <returns>A new Angle object with the same value as this instance.</returns>
        public static Model Copy(Model obj)
        {
            return obj?.Clone();
        }

        /// <summary>
        /// Converts the string representation of a angle in a specified style and culture-specific format to its angle equivalent.
        /// </summary>
        /// <param name="s">A string containing a angle to convert.</param>
        /// <returns>A angle equivalent to the angle specified in s.</returns>
        public static Model Parse(string s)
            => Parse(s, null);

        /// <summary>
        /// Converts the string representation of an angle using the specified culture.
        /// </summary>
        /// <param name="s">The angle text.</param>
        /// <param name="provider">The culture-specific formatting provider.</param>
        /// <returns>The parsed angle model.</returns>
        public static Model Parse(string s, IFormatProvider provider)
            => new(Angle.Parse(s, provider).Degrees);

#if !NETFRAMEWORK
        static Model IParsable<Model>.Parse(string s, IFormatProvider provider)
            => Parse(s, provider);

        static bool IParsable<Model>.TryParse(string s, IFormatProvider provider, out Model result)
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
        /// Compares the current object with another object of the same type.
        /// </summary>
        /// <returns>
        /// A value that indicates the relative order of the objects being compared. The return value has the following meanings: Value Meaning Less than zero This object is less than the <paramref name="other"/> parameter.Zero This object is equal to <paramref name="other"/>. Greater than zero This object is greater than <paramref name="other"/>. 
        /// </returns>
        /// <param name="other">An object to compare with this object.</param>
        public int CompareTo(object other)
        {
            if (other is IAngle angle) return CompareTo(angle);
            if (other is int integerValue) return CompareTo(integerValue);
            return Degrees.CompareTo(other);
        }

        /// <summary>Compares total degrees and, when they are equal, the stored signed components.</summary>
        /// <param name="other">The angle to compare, or null.</param>
        /// <returns>A negative value, zero, or a positive value according to the ordering.</returns>
        public int CompareTo(IAngle other)
        {
            if (other is null) return 1;
            return AngleExtensions.CompareAngles(this, other);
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
            if (other is Model a2) return Equals(a2);
            if (other is IAngle a) return Equals(a);
            return false;
        }

        /// <summary>
        /// Indicates whether the current object is equal to another object of the same type.
        /// </summary>
        /// <returns>
        /// true if the current object is equal to the <paramref name="other"/> parameter; otherwise, false.
        /// </returns>
        /// <param name="other">An object to compare with this object.</param>
        public virtual bool Equals(IAngle other)
            => other is not null && CompareTo(other) == 0;

        /// <summary>
        /// Indicates whether the current object is equal to another object of the same type.
        /// </summary>
        /// <returns>
        /// true if the current object is equal to the <paramref name="other"/> parameter; otherwise, false.
        /// </returns>
        /// <param name="other">An object to compare with this object.</param>
        public virtual bool Equals(Model other)
            => other is not null && CompareTo(other) == 0;

        /// <summary>
        /// Indicates whether the current object is equal to another object of the same type.
        /// </summary>
        /// <returns>
        /// true if the current object is equal to the <paramref name="other"/> parameter; otherwise, false.
        /// </returns>
        /// <param name="other">An object to compare with this object.</param>
        public virtual bool Equals(double other)
            => Degrees.Equals(other);

        /// <summary>
        /// Indicates whether the current object is equal to another object of the same type.
        /// </summary>
        /// <returns>
        /// true if the current object is equal to the <paramref name="other"/> parameter; otherwise, false.
        /// </returns>
        /// <param name="other">An object to compare with this object.</param>
        public virtual bool Equals(int other)
            => Degrees == other;

        /// <summary>
        /// Clones an object.
        /// </summary>
        /// <returns>The object copied from this instance.</returns>
        public virtual Model Clone()
            => new() { Boundary = Boundary, degree = degree, minute = minute, second = second, raw = raw };

        internal Model CopyWithBoundary(BoundaryOptions boundary, bool normalize)
        {
            var copy = new Model { Boundary = boundary, degree = degree, minute = minute, second = second, raw = raw };
            if (normalize)
            {
                if (Equals(new Angle(Degrees))) copy.SetDegrees(Degrees);
                else copy.SetSignedComponents(degree, minute, second, IsNegative);
            }
            return copy;
        }

        /// <summary>
        /// Clones an object.
        /// </summary>
        /// <returns>The object copied from this instance.</returns>
        object ICloneable.Clone()
            => Clone();

        /// <summary>
        /// Pluses another value.
        /// this + value
        /// </summary>
        /// <param name="value">A given value to be added.</param>
        /// <returns>A result after addition.</returns>
        public Model Plus(Model value)
            => new(Degrees + value.Degrees);

        /// <summary>
        /// Minuses another value.
        /// this - value
        /// </summary>
        /// <param name="value">A given value to be added.</param>
        /// <returns>A result after subtraction.</returns>
        public Model Minus(Model value)
            => new(Degrees - value.Degrees);

        /// <summary>
        /// Negates the current value.
        /// -this
        /// </summary>
        /// <returns>A result after negation.</returns>
        public Model Negate()
            => new(-Degrees);

        /// <summary>
        /// Gets the absolute value.
        /// Math.Abs(this)
        /// </summary>
        /// <returns>A absolute result.</returns>
        public Model Abs()
            => new(Math.Abs(Degrees));

        /// <summary>
        /// Returns the angle string value of this instance.
        /// </summary>
        /// <returns>A System.String containing this angle.</returns>
        public override string ToString()
            => (IsNegative ? "-" : string.Empty) + this.ToAbsAngleString();

        private void SetSignedComponents(int degree, int minute, float second, bool negative)
        {
            if (degree != 0)
                degree = checked((int)(negative ? -Math.Abs((long)degree) : Math.Abs((long)degree)));
            else if (negative)
            {
                if (minute != 0) minute = checked((int)-Math.Abs((long)minute));
                else second = -Math.Abs(second);
            }
            SetComponents(degree, minute, second);
        }

        private void SetComponents(int degree, int minute, float second)
        {
            var angle = new Angle(degree, minute, second, Boundary);
            this.degree = angle.Degree;
            this.minute = angle.Arcminute;
            this.second = angle.Arcsecond;
            raw = angle.Degrees;
        }

        /// <summary>
        /// Sets a total degrees.
        /// </summary>
        /// <param name="degrees">The total degrees.</param>
        private void SetDegrees(double degrees)
        {
            var angle = new Angle(degrees, Boundary);
            degree = angle.Degree;
            minute = angle.Arcminute;
            second = angle.Arcsecond;
            raw = angle.Degrees;
        }

        /// <summary>
        /// Sets a total degrees.
        /// </summary>
        /// <param name="degrees">The total degrees.</param>
        private void SetDegrees(decimal degrees)
        {
            var angle = new Angle(degrees, Boundary);
            degree = angle.Degree;
            minute = angle.Arcminute;
            second = angle.Arcsecond;
            raw = angle.Degrees;
        }
    }
}
