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
public partial struct Angle<T>
{
    /// <summary>
    /// The angle model.
    /// </summary>
    [JsonConverter(typeof(JsonGenericAngleConverterFactory))]
    public class Model : IAngle<T>, IBoundaryAngle, ISignedAngle, IAngleProjectionPrecision, ICloneable, IObjectRef<T>, IComparable, IComparable<IAngle>, IEquatable<Model>, IEquatable<Angle<T>>, IEquatable<IAngle<T>>, IEquatable<T>, IComparable<double>, IComparable<int>,
        IAdditionOperators<Model, IAngle, Model>, ISubtractionOperators<Model, IAngle, Model>, IAdditionOperators<Model, IAngle<T>, Model>, ISubtractionOperators<Model, IAngle<T>, Model>, IAdditionOperators<Model, Model, Model>, ISubtractionOperators<Model, Model, Model>, IMultiplyOperators<Model, int, Model>, IMultiplyOperators<Model, long, Model>, IMultiplyOperators<Model, float, Model>, IMultiplyOperators<Model, double, Model>, IDivisionOperators<Model, int, Model>, IDivisionOperators<Model, long, Model>, IDivisionOperators<Model, float, Model>, IDivisionOperators<Model, double, Model>, IUnaryNegationOperators<Model, Model>, IParsable<Model>
    {
        /// <summary>
        /// The total degrees value.
        /// </summary>
        private T raw = T.Zero;

        private bool negative;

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
        private T second = T.Zero;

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
        public Model(int degree, int minute)
        {
            SetComponents(degree, minute, T.Zero, null);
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
        /// <param name="boundary">The boundary options.</param>
        public Model(int degree, int minute, BoundaryOptions boundary)
        {
            Boundary = boundary;
            SetComponents(degree, minute, T.Zero, boundary);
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
        /// Initializes a new instance of the Angle.Model class.
        /// </summary>
        /// <param name="type">The axis of geographic coordinates.</param>
        /// <param name="degree">The degree part.</param>
        /// <param name="minute">The minute part.</param>
        public Model(GeoCoordinateAxis type, int degree, int minute = 0)
            : this(degree, minute, T.Zero, AngleExtensions.GetBoundaryOptions(type))
        {
        }

        /// <summary>
        /// Initializes a new instance of the Angle.Model class.
        /// </summary>
        /// <param name="type">The axis of geographic coordinates.</param>
        /// <param name="degree">The degree part.</param>
        /// <param name="minute">The minute part.</param>
        /// <param name="second">The second part.</param>
        public Model(GeoCoordinateAxis type, int degree, int minute, T second)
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
            : this(degree, minute, T.CreateChecked(second), AngleExtensions.GetBoundaryOptions(type))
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
        public Model(GeoCoordinateAxis type, T degrees)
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
            get
            {
                return !negative && !IsZero;
            }

            set
            {
                if (IsZero || IsPositive == value) return;
                var sign = value ? 1 : -1;
                var newDegree = checked((int)(sign * Math.Abs((long)degree)));
                var newMinute = newDegree == 0 ? sign * minute : minute;
                var newSecond = newDegree == 0 && minute == 0 && !value ? -second : second;
                SetComponents(newDegree, newMinute, newSecond, Boundary);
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
                var negative = value < 0 || (value == 0 && IsNegative);
                SetDegrees(T.CreateChecked(value) + (negative ? -fraction : fraction));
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
                var magnitude = T.CreateChecked(Math.Abs((long)degree)) + T.CreateChecked(value) / T.CreateChecked(60) + second / T.CreateChecked(3600);
                SetDegrees(IsNegative ? -magnitude : magnitude);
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
                if (degree == 0 && minute == 0)
                {
                    SetComponents(0, 0, IsNegative ? -value : value, Boundary);
                    return;
                }

                var magnitude = T.CreateChecked(Math.Abs((long)degree)) + T.CreateChecked(minute) / T.CreateChecked(60) + value / T.CreateChecked(3600);
                SetDegrees(IsNegative ? -magnitude : magnitude);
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
            get => raw;

            set
            {
                SetDegrees(value);
            }
        }

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        double IAngle.Degrees => double.CreateChecked(Degrees);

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
        public bool IsZero => degree == 0 && minute == 0 && second == T.Zero;

        /// <summary>
        /// Gets a value indicating whether the angle is a negative angle.
        /// </summary>
        [JsonIgnore]
        public bool IsNegative => negative && !IsZero;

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
        /// <param name="other">The angle to compare, or null.</param>
        /// <returns>A negative value, zero, or a positive value according to the ordering.</returns>
        public int CompareTo(IAngle other)
        {
            if (other is null) return 1;
            if (other is IAngle<T> sameType) return CompareTo(sameType);
            return AngleExtensions.CompareAngles(this, other);
        }

        /// <summary>Compares total degrees and, when they round to the same value, the stored signed components.</summary>
        /// <param name="other">The angle to compare, or null.</param>
        /// <returns>A negative value, zero, or a positive value according to the ordering.</returns>
        public int CompareTo(IAngle<T> other)
            => other is null ? 1 : AngleExtensions.CompareAngles<T>(this, other);

        /// <summary>
        /// Compares the current object with another object of the same type.
        /// </summary>
        /// <returns>
        /// A value that indicates the relative order of the objects being compared. The return value has the following meanings: Value Meaning Less than zero This object is less than the <paramref name="other"/> parameter.Zero This object is equal to <paramref name="other"/>. Greater than zero This object is greater than <paramref name="other"/>. 
        /// </returns>
        /// <param name="other">An object to compare with this object.</param>
        public int CompareTo(double other)
            => AngleExtensions.TryCompareExact(Degrees, other, out var result) ? result : double.CreateChecked(Degrees).CompareTo(other);

        /// <summary>Compares the total degrees to a decimal value.</summary>
        /// <param name="other">The total degrees to compare.</param>
        /// <returns>A negative value, zero, or a positive value according to the ordering.</returns>
        public int CompareTo(decimal other)
            => AngleExtensions.TryCompareExact(Degrees, other, out var result) ? result : decimal.CreateChecked(Degrees).CompareTo(other);

        /// <summary>Compares the total degrees to a value of the underlying numeric type.</summary>
        /// <param name="other">The total degrees to compare.</param>
        /// <returns>A negative value, zero, or a positive value according to the ordering.</returns>
        public int CompareTo(T other)
            => Degrees.CompareTo(other);

        /// <summary>
        /// Compares the current object with another object of the same type.
        /// </summary>
        /// <returns>
        /// A value that indicates the relative order of the objects being compared. The return value has the following meanings: Value Meaning Less than zero This object is less than the <paramref name="other"/> parameter.Zero This object is equal to <paramref name="other"/>. Greater than zero This object is greater than <paramref name="other"/>. 
        /// </returns>
        /// <param name="other">An object to compare with this object.</param>
        public int CompareTo(int other)
            => AngleExtensions.TryCompareExact(Degrees, other, out var result) ? result : double.CreateChecked(Degrees).CompareTo((double)other);

        /// <summary>
        /// Returns the hash code for this instance.
        /// </summary>
        /// <returns>A 32-bit signed integer that is the hash code for this instance.</returns>
        public override int GetHashCode()
            => double.CreateChecked(Degrees).GetHashCode();

        /// <summary>
        /// Indicates whether the current object is equal to another object of the same type.
        /// </summary>
        /// <param name="other">An object to compare with this object.</param>
        /// <returns>true if the current object is equal to the <paramref name="other"/> parameter; otherwise, false.</returns>
        public override bool Equals(object other)
        {
            if (other is null) return false;
            if (other is Model a2) return Equals(a2);
            if (other is Angle<T> a3) return Equals(a3);
            if (other is IAngle<T> a4) return Equals(a4);
            if (other is IAngle a) return Equals(a);
            return false;
        }

        /// <summary>
        /// Indicates whether the current object is equal to another object of the same type.
        /// </summary>
        /// <param name="other">An object to compare with this object.</param>
        /// <returns>true if the current object is equal to the <paramref name="other"/> parameter; otherwise, false.</returns>
        public virtual bool Equals(Model other)
            => other is not null && CompareTo((IAngle<T>)other) == 0;

        /// <summary>
        /// Indicates whether the current object is equal to another object of the same type.
        /// </summary>
        /// <param name="other">An object to compare with this object.</param>
        /// <returns>true if the current object is equal to the <paramref name="other"/> parameter; otherwise, false.</returns>
        public virtual bool Equals(IAngle other)
            => other is not null && CompareTo(other) == 0;

        /// <summary>
        /// Indicates whether the current object is equal to another object of the same type.
        /// </summary>
        /// <param name="other">An object to compare with this object.</param>
        /// <returns>true if the current object is equal to the <paramref name="other"/> parameter; otherwise, false.</returns>
        public virtual bool Equals(Angle<T> other)
            => CompareTo((IAngle<T>)other) == 0;

        /// <summary>
        /// Indicates whether the current object is equal to another object of the same type.
        /// </summary>
        /// <param name="other">An object to compare with this object.</param>
        /// <returns>true if the current object is equal to the <paramref name="other"/> parameter; otherwise, false.</returns>
        public virtual bool Equals(IAngle<T> other)
            => other is not null && CompareTo(other) == 0;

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
            => CompareTo(other) == 0;

        /// <summary>
        /// Indicates whether the current object is equal to another object of the same type.
        /// </summary>
        /// <param name="other">An object to compare with this object.</param>
        /// <returns>true if the current object is equal to the <paramref name="other"/> parameter; otherwise, false.</returns>
        public virtual bool Equals(int other)
            => CompareTo(other) == 0;

        /// <summary>
        /// Clones an object.
        /// </summary>
        /// <returns>The object copied from this instance.</returns>
        public virtual Model Clone()
            => new()
            {
                Boundary = Boundary,
                degree = degree,
                minute = minute,
                second = second,
                raw = raw,
                negative = negative,
            };

        internal Model CopyWithBoundary(BoundaryOptions boundary, bool normalize)
        {
            var copy = new Model { Boundary = boundary, degree = degree, minute = minute, second = second, raw = raw, negative = negative };
            if (normalize)
            {
                if (Equals(new Angle<T>(raw))) copy.SetDegrees(raw);
                else
                {
                    var signedMinute = negative && degree == 0 ? -minute : minute;
                    var signedSecond = negative && degree == 0 && minute == 0 ? -second : second;
                    copy.SetComponents(degree, signedMinute, signedSecond, boundary);
                }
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
            => new(T.Abs(Degrees));

        /// <summary>
        /// Returns the angle string value of this instance.
        /// </summary>
        /// <returns>A System.String containing this angle.</returns>
        public override string ToString()
            => FormatComponents(degree, minute, second, IsNegative);

        /// <summary>
        /// Sets a total degrees.
        /// </summary>
        /// <param name="degrees">The total degrees.</param>
        private void SetDegrees(T degrees)
        {
            var angle = new Angle<T>(degrees, Boundary);
            degree = angle.Degree;
            minute = angle.Arcminute;
            second = angle.Arcsecond;
            raw = angle.Degrees;
            negative = angle.IsNegative;
        }

        private void SetComponents(int degree, int minute, T second, BoundaryOptions boundary)
        {
            var angle = new Angle<T>(degree, minute, second, boundary);
            this.degree = angle.Degree;
            this.minute = angle.Arcminute;
            this.second = angle.Arcsecond;
            raw = angle.Degrees;
            negative = angle.IsNegative;
        }
    }
}
#endif
