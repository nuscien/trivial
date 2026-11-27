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
public partial struct Angle<T>
{
    /// <summary>
    /// The angle model.
    /// </summary>
    [JsonConverter(typeof(JsonGenericAngleConverterFactory))]
    public class Model : IAngle<T>, ICloneable, IObjectRef<T>, IComparable, IComparable<IAngle>, IEquatable<Model>, IEquatable<T>, IComparable<double>, IComparable<int>,
        IAdditionOperators<Model, IAngle, Model>, ISubtractionOperators<Model, IAngle, Model>, IAdditionOperators<Model, IAngle<T>, Model>, ISubtractionOperators<Model, IAngle<T>, Model>, IAdditionOperators<Model, Model, Model>, ISubtractionOperators<Model, Model, Model>, IMultiplyOperators<Model, int, Model>, IMultiplyOperators<Model, long, Model>, IMultiplyOperators<Model, float, Model>, IMultiplyOperators<Model, double, Model>, IDivisionOperators<Model, int, Model>, IDivisionOperators<Model, long, Model>, IDivisionOperators<Model, float, Model>, IDivisionOperators<Model, double, Model>, IUnaryNegationOperators<Model, Model>, IParsable<Model>
    {
        /// <summary>
        /// The total degrees value.
        /// </summary>
        private T raw;

        /// <summary>
        /// Indicates whether a value is present.
        /// </summary>
        private bool hasValue;

        private bool isNegative;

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
        private T second;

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
        public Model(T degrees, BoundaryOptions boundary = null)
        {
            Boundary = boundary;
            SetDegrees(degrees);
        }

        /// <summary>
        /// Initializes a new instance of the Angle.Model class.
        /// </summary>
        /// <param name="degrees">The total degrees.</param>
        /// <param name="boundary">The boundary options.</param>
        public Model(double degrees, BoundaryOptions boundary = null)
        {
            Boundary = boundary;
            SetDegrees(T.CreateChecked(degrees));
        }

        /// <summary>
        /// Initializes a new instance of the Angle.Model class.
        /// </summary>
        /// <param name="degree">The degree part.</param>
        /// <param name="minute">The minute part.</param>
        /// <param name="second">The second part.</param>
        public Model(int degree, int minute, T second)
        {
            SetComponents(degree, minute, second, null);
        }

        /// <summary>
        /// Initializes a new instance of the Angle.Model class.
        /// </summary>
        /// <param name="degree">The degree part.</param>
        /// <param name="minute">The minute part.</param>
        /// <param name="second">The second part.</param>
        /// <param name="boundary">The boundary options.</param>
        public Model(int degree, int minute, T second, BoundaryOptions boundary)
        {
            Boundary = boundary;
            SetComponents(degree, minute, second, boundary);
        }

        /// <summary>
        /// Initializes a new instance of the Angle.Model class.
        /// </summary>
        /// <param name="degree">The degree part.</param>
        /// <param name="minute">The minute part.</param>
        /// <param name="second">The second part.</param>
        public Model(int degree, int minute, int second)
            : this(degree, minute, T.CreateChecked(second))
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
            get
            {
                return Degrees > T.Zero;
            }

            set
            {
                var degrees = Degrees;
                if (degrees == T.Zero || (degrees > T.Zero) == value) return;
                SetDegrees(-degrees);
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
                var current = Degrees;
                var fraction = T.Abs(current) % T.One;
                var sign = value < 0 ? -1 : value > 0 ? 1 : current < T.Zero ? -1 : 1;
                SetDegrees(T.CreateChecked(value) + T.CreateChecked(sign) * fraction);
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
                var negative = IsNegative || (degree == 0 && value < 0);
                minute = degree == 0 ? Math.Abs(value) : value;
                if (degree == 0) isNegative = negative;
                hasValue = false;
                AdaptValue(Boundary, ref degree, ref minute, ref second);
            }
        }

        /// <summary>
        /// Gets or sets the arcsecond of the angle.
        /// </summary>
        public T Arcsecond
        {
            get
            {
                return second;
            }

            set
            {
                if (second == value) return;
                var negative = IsNegative || (degree == 0 && minute == 0 && value < T.Zero);
                second = degree == 0 ? T.Abs(value) : value;
                if (degree == 0) isNegative = negative;
                hasValue = false;
                AdaptValue(Boundary, ref degree, ref minute, ref second);
            }
        }

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        float IAngle.Arcsecond => float.CreateChecked(Arcsecond);

        /// <summary>
        /// Gets the absolute total degrees with float format.
        /// </summary>
        [JsonIgnore]
        public T AbsDegrees => T.Abs(Degrees);

        /// <summary>
        /// Gets or sets the total degrees.
        /// </summary>
        [JsonIgnore]
        public T Degrees
        {
            get
            {
                var r = raw;
                if (hasValue) return r;
                var rest = degree == 0
                    ? T.CreateChecked(Math.Abs((long)minute)) / T.CreateChecked(60) + T.Abs(second) / T.CreateChecked(3600)
                    : T.CreateChecked(Math.Abs((long)degree)) + T.CreateChecked(minute) / T.CreateChecked(60) + second / T.CreateChecked(3600);
                rest = degree < 0 || (degree == 0 && isNegative) ? -rest : rest;
                raw = rest;
                hasValue = true;
                return rest;
            }

            set
            {
                SetDegrees(value);
            }
        }

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        double IAngle.Degrees => double.CreateChecked(Degrees);

        /// <summary>
        /// Converts to radians value.
        /// </summary>
        /// <returns>A double number for the angle.</returns>
        [JsonIgnore]
        public T Radians
        {
            get { return Degrees / T.CreateChecked(180) * T.Pi; }
            set { Degrees = value / T.Pi * T.CreateChecked(180); }
        }

        /// <summary>
        /// Converts to radians value which has not muliplied PI.
        /// </summary>
        /// <returns>A double number for the angle before mulipling PI.</returns>
        [JsonIgnore]
        public T RadiansWithoutPi
        {
            get { return Degrees / T.CreateChecked(180); }
            set { Degrees = value * T.CreateChecked(180); }
        }

        /// <summary>
        /// Converts to turns value.
        /// </summary>
        /// <returns>A single float about turns.</returns>
        [JsonIgnore]
        public T Turns
        {
            get { return Degrees / T.CreateChecked(360); }
            set { Degrees = value * T.CreateChecked(360); }
        }

        /// <summary>
        /// Converts to grads value.
        /// </summary>
        /// <returns>A single float about grads.</returns>
        [JsonIgnore]
        public T Grads
        {
            get { return Degrees / (T.CreateChecked(9) / T.CreateChecked(10)); }
            set { Degrees = value * (T.CreateChecked(9) / T.CreateChecked(10)); }
        }

        /// <summary>
        /// Gets a value indicating whether the angle is a zero degree angle.
        /// </summary>
        [JsonIgnore]
        public bool IsZero => Degrees == T.Zero;

        /// <summary>
        /// Gets a value indicating whether the angle is a negative angle.
        /// </summary>
        [JsonIgnore]
        public bool IsNegative => Degrees < T.Zero;

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        bool IObjectRef.IsValueCreated => true;

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        object IObjectRef.Value => Degrees;

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        T IObjectRef<T>.Value => Degrees;

        /// <summary>
        /// Converts a number to angle model.
        /// </summary>
        /// <param name="value">The raw value.</param>
        public static implicit operator Model(T value)
            => new(value);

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
        public static implicit operator Model(Text.JsonIntegerNode value)
            => new(value.Value);

        /// <summary>
        /// Converts a number to angle model.
        /// </summary>
        /// <param name="value">The raw value.</param>
        public static implicit operator Model(Text.JsonDoubleNode value)
            => new(value.Value);

        /// <summary>
        /// Converts a string to angle model.
        /// </summary>
        /// <param name="value">The raw value.</param>
        public static implicit operator Model(Text.JsonStringNode value)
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
            leftValue ??= new Model();
            rightValue ??= new Model();
            return new Model(leftValue.Degrees + T.CreateChecked(rightValue.Degrees));
        }

        /// <summary>
        /// Pluses two angles.
        /// leftValue + rightValue
        /// </summary>
        /// <param name="leftValue">The left value for addition operator.</param>
        /// <param name="rightValue">The right value for addition operator.</param>
        /// <returns>A result after addition.</returns>
        public static Model operator +(Model leftValue, Model rightValue)
        {
            leftValue ??= new Model();
            rightValue ??= new Model();
            return new Model(leftValue.Degrees + rightValue.Degrees);
        }

        /// <summary>
        /// Pluses two angles.
        /// leftValue + rightValue
        /// </summary>
        /// <param name="leftValue">The left value for addition operator.</param>
        /// <param name="rightValue">The right value for addition operator.</param>
        /// <returns>A result after addition.</returns>
        public static Model operator +(Model leftValue, IAngle<T> rightValue)
        {
            leftValue ??= new Model();
            rightValue ??= new Model();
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
            leftValue ??= new Model();
            rightValue ??= new Model();
            return new Model(leftValue.Degrees - T.CreateChecked(rightValue.Degrees));
        }

        /// <summary>
        /// Minuses two angles.
        /// leftValue - rightValue
        /// </summary>
        /// <param name="leftValue">The left value for subtration operator.</param>
        /// <param name="rightValue">The right value for subtration operator.</param>
        /// <returns>A result after subtration.</returns>
        public static Model operator -(Model leftValue, Model rightValue)
        {
            leftValue ??= new Model();
            rightValue ??= new Model();
            return new Model(leftValue.Degrees - rightValue.Degrees);
        }

        /// <summary>
        /// Minuses two angles.
        /// leftValue - rightValue
        /// </summary>
        /// <param name="leftValue">The left value for subtration operator.</param>
        /// <param name="rightValue">The right value for subtration operator.</param>
        /// <returns>A result after subtration.</returns>
        public static Model operator -(Model leftValue, IAngle<T> rightValue)
        {
            leftValue ??= new Model();
            rightValue ??= new Model();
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
            return new Model(leftValue.Degrees * T.CreateChecked(rightValue));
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
            return new Model(leftValue.Degrees * T.CreateChecked(rightValue));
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
            return new Model(leftValue.Degrees * T.CreateChecked(rightValue));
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
            return new Model(leftValue.Degrees * T.CreateChecked(rightValue));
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
            return new Model(leftValue.Degrees / T.CreateChecked(rightValue));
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
            return new Model(leftValue.Degrees / T.CreateChecked(rightValue));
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
            return new Model(leftValue.Degrees / T.CreateChecked(rightValue));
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
            return new Model(leftValue.Degrees / T.CreateChecked(rightValue));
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
        /// Compares two angles to indicate if they are same.
        /// leftValue == rightValue
        /// </summary>
        /// <param name="leftValue">The left value to compare.</param>
        /// <param name="rightValue">The right value to compare.</param>
        /// <returns>A result after subtration.</returns>
        public static bool operator ==(Model leftValue, IAngle<T> rightValue)
        {
            if (ReferenceEquals(leftValue, rightValue)) return true;
            if (leftValue is null || rightValue is null) return false;
            return leftValue.Equals(rightValue);
        }

        /// <summary>
        /// Compares two angles to indicate if they are same.
        /// leftValue == rightValue
        /// </summary>
        /// <param name="leftValue">The left value to compare.</param>
        /// <param name="rightValue">The right value to compare.</param>
        /// <returns>A result after subtration.</returns>
        public static bool operator ==(Model leftValue, Model rightValue)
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
        /// Compares two angles to indicate if they are different.
        /// leftValue != rightValue
        /// </summary>
        /// <param name="leftValue">The left value to compare.</param>
        /// <param name="rightValue">The right value to compare.</param>
        /// <returns>A result after subtration.</returns>
        public static bool operator !=(Model leftValue, IAngle<T> rightValue)
        {
            if (ReferenceEquals(leftValue, rightValue)) return false;
            if (leftValue is null || rightValue is null) return true;
            return !leftValue.Equals(rightValue);
        }

        /// <summary>
        /// Compares two angles to indicate if they are different.
        /// leftValue != rightValue
        /// </summary>
        /// <param name="leftValue">The left value to compare.</param>
        /// <param name="rightValue">The right value to compare.</param>
        /// <returns>A result after subtration.</returns>
        public static bool operator !=(Model leftValue, Model rightValue)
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
            if (leftValue is null) return false;
            if (rightValue is null) return true;
            return leftValue.Degrees < T.CreateChecked(rightValue.Degrees);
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
            if (leftValue is null) return true;
            if (rightValue is null) return false;
            return leftValue.Degrees > T.CreateChecked(rightValue.Degrees);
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
            if (leftValue is null) return false;
            if (rightValue is null) return true;
            return leftValue.Degrees <= T.CreateChecked(rightValue.Degrees);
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
            if (leftValue is null) return true;
            if (rightValue is null) return false;
            return leftValue.Degrees >= T.CreateChecked(rightValue.Degrees);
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
        /// Converts the string representation of a angle in a specified style and culture-specific format to its angle equivalent.
        /// </summary>
        /// <param name="s">A string containing a angle to convert.</param>
        /// <param name="provider">An object that supplies culture-specific formatting information about s.</param>
        /// <returns>A angle equivalent to the angle specified in s.</returns>
        public static Model Parse(string s, IFormatProvider provider)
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
                return new Model(degrees);
            }

            var positive = true;
            if (split[0].IndexOf("-") >= 0)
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

            return new Model(degree, minute, second);
        }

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

        /// <summary>
        /// Compares the current object with another object of the same type.
        /// </summary>
        /// <returns>
        /// A value that indicates the relative order of the objects being compared. The return value has the following meanings: Value Meaning Less than zero This object is less than the <paramref name="other"/> parameter.Zero This object is equal to <paramref name="other"/>. Greater than zero This object is greater than <paramref name="other"/>. 
        /// </returns>
        /// <param name="other">An object to compare with this object.</param>
        public int CompareTo(object other)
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
        /// <param name="other">An object to compare with this object.</param>
        /// <returns>true if the current object is equal to the <paramref name="other"/> parameter; otherwise, false.</returns>
        public override bool Equals(object other)
        {
            if (other is null) return false;
            if (other is Model a2) return Equals(a2);
            if (other is IAngle<T> a3) return Equals(a3);
            if (other is IAngle a) return Equals(a);
            if (other is double d) return Degrees.Equals(d);
            return Degrees.Equals(other);
        }

        /// <summary>
        /// Indicates whether the current object is equal to another object of the same type.
        /// </summary>
        /// <param name="other">An object to compare with this object.</param>
        /// <returns>true if the current object is equal to the <paramref name="other"/> parameter; otherwise, false.</returns>
        public virtual bool Equals(Model other)
            => other is not null && Degrees.Equals(other.Degrees);

        /// <summary>
        /// Indicates whether the current object is equal to another object of the same type.
        /// </summary>
        /// <param name="other">An object to compare with this object.</param>
        /// <returns>true if the current object is equal to the <paramref name="other"/> parameter; otherwise, false.</returns>
        public virtual bool Equals(IAngle other)
            => other is not null && double.CreateChecked(Degrees).Equals(other.Degrees);

        /// <summary>
        /// Indicates whether the current object is equal to another object of the same type.
        /// </summary>
        /// <param name="other">An object to compare with this object.</param>
        /// <returns>true if the current object is equal to the <paramref name="other"/> parameter; otherwise, false.</returns>
        public virtual bool Equals(Angle<T> other)
            => Degrees.Equals(other.Degrees);

        /// <summary>
        /// Indicates whether the current object is equal to another object of the same type.
        /// </summary>
        /// <param name="other">An object to compare with this object.</param>
        /// <returns>true if the current object is equal to the <paramref name="other"/> parameter; otherwise, false.</returns>
        public virtual bool Equals(IAngle<T> other)
            => other is not null && Degrees.Equals(other.Degrees);

        /// <summary>
        /// Indicates whether the current object is equal to another object of the same type.
        /// </summary>
        /// <param name="other">An object to compare with this object.</param>
        /// <returns>true if the current object is equal to the <paramref name="other"/> parameter; otherwise, false.</returns>
        public virtual bool Equals(T other)
            => Degrees.Equals(other);

        /// <summary>
        /// Indicates whether the current object is equal to another object of the same type.
        /// </summary>
        /// <param name="other">An object to compare with this object.</param>
        /// <returns>true if the current object is equal to the <paramref name="other"/> parameter; otherwise, false.</returns>
        public virtual bool Equals(double other)
            => Degrees.Equals(other);

        /// <summary>
        /// Indicates whether the current object is equal to another object of the same type.
        /// </summary>
        /// <param name="other">An object to compare with this object.</param>
        /// <returns>true if the current object is equal to the <paramref name="other"/> parameter; otherwise, false.</returns>
        public virtual bool Equals(int other)
            => Degrees.Equals(other);

        /// <summary>
        /// Clones an object.
        /// </summary>
        /// <returns>The object copied from this instance.</returns>
        public virtual Model Clone()
            => new(Degree, Arcminute, Arcsecond, Boundary)
            {
                raw = raw,
                hasValue = hasValue,
                isNegative = isNegative,
            };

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
            => new(T.Abs(Degrees));

        /// <summary>
        /// Gets a unit element for addition and subtraction.
        /// 0
        /// </summary>
        /// <returns>An element zero for the value.</returns>
        public Model GetElementZero()
            => new();

        /// <summary>
        /// Returns the angle string value of this instance.
        /// </summary>
        /// <returns>A System.String containing this angle.</returns>
        public override string ToString()
            => (IsNegative ? "-" : string.Empty) + new Angle<T>(AbsDegrees).ToAbsAngleString();

        /// <summary>
        /// Sets a total degrees.
        /// </summary>
        /// <param name="degrees">The total degrees.</param>
        private void SetDegrees(T degrees)
        {
            if (T.IsNaN(degrees)) degrees = T.Zero;
            degree = int.CreateChecked(degrees);
            var originalDegree = degree;
            var rest = (T.Abs(degrees) - T.CreateChecked(Math.Abs((long)degree))) * T.CreateChecked(60);
            minute = int.CreateChecked(rest);
            second = (rest - T.CreateChecked(minute)) * T.CreateChecked(60);
            var originalMinute = minute;
            var originalSecond = second;
            AdaptValue(Boundary, ref degree, ref minute, ref second);
            var wasAdapted = degree != originalDegree || minute != originalMinute || second != originalSecond;
            isNegative = wasAdapted && degree != 0 ? degree < 0 : degrees < T.Zero;
            minute = Math.Abs(minute);
            second = T.Abs(second);
            raw = wasAdapted ? GetDegrees(degree, minute, second, isNegative) : degrees;
            isNegative = raw < T.Zero;
            hasValue = true;
        }

        private void SetComponents(int degree, int minute, T second, BoundaryOptions boundary)
        {
            AdaptValue(boundary, ref degree, ref minute, ref second);
            isNegative = degree < 0 || (degree == 0 && (minute < 0 || (minute == 0 && second < T.Zero)));
            this.degree = degree;
            this.minute = degree == 0 ? Math.Abs(minute) : minute;
            this.second = degree == 0 ? T.Abs(second) : second;
        }

        private static T GetDegrees(int degree, int minute, T second, bool negative)
        {
            var magnitude = T.CreateChecked(Math.Abs((long)degree))
                + T.CreateChecked(Math.Abs((long)minute)) / T.CreateChecked(60)
                + T.Abs(second) / T.CreateChecked(3600);
            return negative ? -magnitude : magnitude;
        }
    }
}
#endif
