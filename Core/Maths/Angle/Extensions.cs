// --------------------------------------------------------------------------------------------------------------------
// <copyright file="Angle\Extensions.cs" company="Nanchang Jinchen Software Co., Ltd.">
//   Copyright (c) 2010 Nanchang Jinchen Software Co., Ltd. All rights reserved.
// </copyright>
// <summary>
//   The extensions for angle.
// </summary>
// <author>Kingcean Tuan</author>
// --------------------------------------------------------------------------------------------------------------------

using System;
using System.Numerics;

using Trivial.Geography;
using Trivial.Text;

namespace Trivial.Maths;

/// <summary>
/// The struct of degree (angle).
/// </summary>
public static class AngleExtensions
{
    /// <summary>
    /// Gets a value indicating whether the angle is an acute angle.
    /// </summary>
    public static bool IsAcute(this IAngle angle)
        => angle.Degrees < 90 && angle.Degrees >= 0;

    /// <summary>
    /// Gets a value indicating whether the angle is a right angle.
    /// </summary>
    public static bool IsRight(this IAngle angle)
        => angle.Degrees == 90;

    /// <summary>
    /// Gets a value indicating whether the angle is an oblique angle.
    /// </summary>
    public static bool IsOblique(this IAngle angle)
        => angle.Degrees % 90 != 0;

    /// <summary>
    /// Gets a value indicating whether the angle is an obtuse angle.
    /// </summary>
    public static bool IsObtuse(this IAngle angle)
        => angle.Degree < 180 && angle.Degrees > 90;

    /// <summary>
    /// Gets a value indicating whether the angle is a reflex angle.
    /// </summary>
    public static bool IsReflex(this IAngle angle)
        => angle.Degree < 360 && angle.Degrees > 180;

    /// <summary>
    /// Gets a value indicating whether the angle is less than 360 degrees and not less than 0 degree.
    /// </summary>
    public static bool LessThanRound(this IAngle angle)
    {
        var degrees = angle.Degrees;
        return degrees < 360 && degrees >= 0;
    }

    /// <summary>
    /// Returns the sine of this angle.
    /// </summary>
    /// <returns>The sine of this angle. If this angle is equal to System.Double.NaN, System.Double.NegativeInfinity, or System.Double.PositiveInfinity, this method returns System.Double.NaN.</returns>
    public static double Sin(this IAngle angle)
        => Math.Sin(angle.Degrees);

    /// <summary>
    /// Returns the cosine of this angle.
    /// </summary>
    /// <returns>The cosine of this angle. If this angle is equal to System.Double.NaN, System.Double.NegativeInfinity, or System.Double.PositiveInfinity, this method returns System.Double.NaN.</returns>
    public static double Cos(this IAngle angle)
        => Math.Cos(angle.Degrees);

    /// <summary>
    /// Returns the tangent of this angle.
    /// </summary>
    /// <returns>The tangent of this angle. If this angle is equal to System.Double.NaN, System.Double.NegativeInfinity, or System.Double.PositiveInfinity, this method returns System.Double.NaN.</returns>
    public static double Tan(this IAngle angle)
        => Math.Tan(angle.Degrees);

    /// <summary>
    /// Returns the cotangent of this angle.
    /// </summary>
    /// <returns>The cotangent of this angle. If this angle is equal to System.Double.NaN, System.Double.NegativeInfinity, or System.Double.PositiveInfinity, this method returns System.Double.NaN.</returns>
    public static double Cot(this IAngle angle)
        => 1 / Math.Tan(angle.Degrees);

    /// <summary>
    /// Returns the secant of this angle.
    /// </summary>
    /// <returns>The secant of this angle. If this angle is equal to System.Double.NaN, System.Double.NegativeInfinity, or System.Double.PositiveInfinity, this method returns System.Double.NaN.</returns>
    public static double Sec(this IAngle angle)
        => 1 / Math.Cos(angle.Degrees);

    /// <summary>
    /// Returns the cosecant of this angle.
    /// </summary>
    /// <returns>The cosecant of this angle. If this angle is equal to System.Double.NaN, System.Double.NegativeInfinity, or System.Double.PositiveInfinity, this method returns System.Double.NaN.</returns>
    public static double Csc(this IAngle angle)
        => 1 / Math.Sin(angle.Degrees);

    /// <summary>
    /// Returns the angle string value of this instance.
    /// </summary>
    /// <returns>A System.String containing this angle.</returns>
    public static string ToAbsAngleString(this IAngle angle)
    {
        var degree = Math.Abs(angle.Degree);
        var minute = Math.Abs(angle.Arcminute);
        var second = Math.Abs(angle.Arcsecond);
        if (second == 0)
        {
            if (minute == 0)
            {
                return string.Format("{0}{1}", degree, Angle.Symbols.DegreeUnit);
            }

            return string.Format("{0}{1}{2}{3}", degree, Angle.Symbols.DegreeUnit, minute, Angle.Symbols.ArcminuteUnit);
        }

        return string.Format("{0}{1}{2}{3}{4}{5}", degree, Angle.Symbols.DegreeUnit, minute, Angle.Symbols.ArcminuteUnit, second, Angle.Symbols.ArcsecondUnit);
    }

    internal static int CompareAngles(IAngle left, IAngle right)
    {
        var result = left.Degrees.CompareTo(right.Degrees);
        if (result != 0) return result;
#if !NETFRAMEWORK
        var leftPrecision = left as IAngleProjectionPrecision;
        var rightPrecision = right as IAngleProjectionPrecision;
        if (TryCompareExact(leftPrecision?.ExactDegrees ?? left.Degrees, rightPrecision?.ExactDegrees ?? right.Degrees, out result) && result != 0)
            return result;
#endif
        result = CompareComponents(left, right, left.Arcsecond, right.Arcsecond);
        if (result != 0) return result;
#if !NETFRAMEWORK
        if (TryCompareExact(leftPrecision?.ExactArcsecond ?? left.Arcsecond, rightPrecision?.ExactArcsecond ?? right.Arcsecond, out result))
        {
            var negative = left is ISignedAngle signed ? signed.IsNegative : left.Degrees < 0 || left.Degree < 0;
            return negative ? -result : result;
        }
        var leftDifference = leftPrecision?.CompareToProjection() ?? 0;
        var rightDifference = rightPrecision?.CompareToProjection() ?? 0;
        result = leftDifference.CompareTo(rightDifference);
        if (result != 0) return result;
        if (leftDifference != 0 && leftPrecision != null && rightPrecision != null)
            return string.CompareOrdinal(leftPrecision.NumericTypeName, rightPrecision.NumericTypeName);
#endif
        return 0;
    }

    private static int CompareComponents<T>(IAngle left, IAngle right, T leftSecond, T rightSecond) where T : IComparable<T>
    {
        var leftNegative = left is ISignedAngle ls ? ls.IsNegative : left.Degrees < 0 || left.Degree < 0;
        var rightNegative = right is ISignedAngle rs ? rs.IsNegative : right.Degrees < 0 || right.Degree < 0;
        if (leftNegative != rightNegative) return leftNegative ? -1 : 1;
        var result = left.Degree.CompareTo(right.Degree);
        if (result != 0) return result;
        result = left.Arcminute.CompareTo(right.Arcminute);
        if (result == 0) result = leftSecond.CompareTo(rightSecond);
        return leftNegative ? -result : result;
    }

#if !NETFRAMEWORK
    internal static bool TryCompareExact(object left, object right, out int result)
    {
        if (!TryGetFraction(left, out var leftNumerator, out var leftDenominator)
            || !TryGetFraction(right, out var rightNumerator, out var rightDenominator))
        {
            result = 0;
            return false;
        }

        result = (leftNumerator * rightDenominator).CompareTo(rightNumerator * leftDenominator);
        return true;
    }

    // Decode the stored number rather than rounding either side to the other numeric type.
    private static bool TryGetFraction(object value, out BigInteger numerator, out BigInteger denominator)
    {
        if (value is int integerValue)
        {
            numerator = integerValue;
            denominator = BigInteger.One;
            return true;
        }

        if (value is decimal decimalValue)
        {
            var bits = decimal.GetBits(decimalValue);
            numerator = (BigInteger)(uint)bits[0] | ((BigInteger)(uint)bits[1] << 32) | ((BigInteger)(uint)bits[2] << 64);
            if (bits[3] < 0) numerator = -numerator;
            denominator = BigInteger.Pow(10, (bits[3] >> 16) & 0x7f);
            return true;
        }

        double binaryValue;
        if (value is double d) binaryValue = d;
        else if (value is float f) binaryValue = f;
        else if (value is Half h) binaryValue = (double)h;
        else
        {
            numerator = denominator = BigInteger.Zero;
            return false;
        }

        var bits64 = BitConverter.DoubleToInt64Bits(binaryValue);
        var exponent = (int)((bits64 >> 52) & 0x7ff);
        if (exponent == 0x7ff)
        {
            numerator = denominator = BigInteger.Zero;
            return false;
        }

        numerator = bits64 & 0x000fffffffffffffL;
        if (exponent != 0) numerator |= BigInteger.One << 52;
        if (bits64 < 0) numerator = -numerator;
        var shift = exponent == 0 ? -1074 : exponent - 1075;
        if (shift >= 0)
        {
            numerator <<= shift;
            denominator = BigInteger.One;
        }
        else
        {
            denominator = BigInteger.One << -shift;
        }

        return true;
    }

    internal static int CompareAngles<T>(IAngle<T> left, IAngle<T> right) where T : IFloatingPoint<T>
    {
        var result = left.Degrees.CompareTo(right.Degrees);
        return result != 0 ? result : CompareComponents(left, right, left.Arcsecond, right.Arcsecond);
    }
#endif

    /// <summary>
    /// Gets latitude region.
    /// </summary>
    /// <param name="angle">The latitude angle.</param>
    /// <returns>The latitude region.</returns>
    /// <exception cref="ArgumentNullException">The <paramref name="angle"/> is null.</exception>
    /// <exception cref="OverflowException">The latitude is not valid.</exception>
    public static LatitudeRegions GetLatitudeRegion(this IAngle angle)
    {
        if (angle is null) throw new ArgumentNullException(nameof(angle), "angle should not be null");
        if (angle is IBoundaryAngle ba && ba.Boundary != null)
        {
            var axis = GetGeoCoordinateAxis(ba);
            if (axis != GeoCoordinateAxis.Latitude && (angle.Degree > 90 || angle.Degree < -90))
                throw new InvalidOperationException("The angle is not a latitude.");
        }

        var degrees = angle.Degrees;
        if (degrees > 0d)
        {
            if (angle.Degree < 90) return LatitudeRegions.North;
            if (degrees == 90d && angle.Arcminute == 0 && angle.Arcsecond == 0f) return LatitudeRegions.North;
            throw new OverflowException("The latitude is not valid.");
        }

        if (degrees < 0d)
        {
            if (angle.Degree > -90) return LatitudeRegions.South;
            if (degrees == -90d && angle.Arcminute == 0 && angle.Arcsecond == 0f) return LatitudeRegions.South;
            throw new OverflowException("The latitude is not valid.");
        }

        return LatitudeRegions.Equator;
    }

    /// <summary>
    /// Returns the latitude string value of this instance.
    /// </summary>
    /// <param name="angle">The latitude angle.</param>
    /// <returns>A <see cref="string"/> containing this angle.</returns>
    public static string ToLatitudeString(this IAngle angle)
    {
        if (angle is null) return JsonValues.NullString;
        var degrees = angle.Degrees;
        if (degrees > 0d)
        {
            if (angle.Degree < 90) return $"{angle.ToAbsAngleString()} N";
            if (degrees == 90d && angle.Arcminute == 0 && angle.Arcsecond == 0f) return $"90{Angle.Symbols.DegreeUnit} N";
            return "invalid";
        }

        if (degrees < 0d)
        {
            if (angle.Degree > -90) return $"{angle.ToAbsAngleString()} S";
            if (degrees == -90d && angle.Arcminute == 0 && angle.Arcsecond == 0f) return $"90{Angle.Symbols.DegreeUnit} S";
            return "invalid";
        }

        return $"0{Angle.Symbols.DegreeUnit}";
    }

    /// <summary>
    /// Gets longitude region.
    /// </summary>
    /// <param name="angle">The longitude angle.</param>
    /// <returns>The longitude region.</returns>
    /// <exception cref="ArgumentNullException">The <paramref name="angle"/> is null.</exception>
    /// <exception cref="OverflowException">The longitude is not valid.</exception>
    public static LongitudeRegions GetLongitudeRegion(this IAngle angle)
    {
        if (angle is null) throw new ArgumentNullException(nameof(angle), "angle should not be null");
        if (angle is IBoundaryAngle ba && ba.Boundary != null)
        {
            var axis = GetGeoCoordinateAxis(ba);
            if (axis != GeoCoordinateAxis.UnsignedLongitude && axis != GeoCoordinateAxis.SignedLongitude && (angle.Degree > 180 || angle.Degree < -180))
                throw new InvalidOperationException("The angle is not a longitude.");
        }

        var degrees = angle.Degrees;
        if (degrees > 0d)
        {
            if (angle.Degree < 180) return LongitudeRegions.East;
            if (degrees == 180d && angle.Arcminute == 0 && angle.Arcsecond == 0f) return LongitudeRegions.Antimeridian;
            if (angle.Degree < 360) return LongitudeRegions.West;
            if (degrees == 360d && angle.Arcminute == 0 && angle.Arcsecond == 0f) return LongitudeRegions.PrimeMeridian;
            throw new OverflowException("The longitude is not valid.");
        }

        if (degrees < 0d)
        {
            if (angle.Degree > -180) return LongitudeRegions.West;
            if (degrees == -180d && angle.Arcminute == 0 && angle.Arcsecond == 0f) return LongitudeRegions.Antimeridian;
            if (angle.Degree > -360) return LongitudeRegions.East;
            if (degrees == -360d && angle.Arcminute == 0 && angle.Arcsecond == 0f) return LongitudeRegions.PrimeMeridian;
            throw new OverflowException("The longitude is not valid.");
        }

        return LongitudeRegions.PrimeMeridian;
    }

    /// <summary>
    /// Returns the longitude string value of this instance.
    /// </summary>
    /// <param name="angle">The longitude angle.</param>
    /// <returns>A <see cref="string"/> containing this angle.</returns>
    public static string ToLongitudeString(this IAngle angle)
    {
        if (angle is null) return JsonValues.NullString;
        var degrees = angle.Degrees;
        if (degrees > 0)
        {
            if (angle.Degree < 180) return $"{angle.ToAbsAngleString()} E";
            if (degrees == 180d && angle.Arcminute == 0 && angle.Arcsecond == 0f) return $"180{Angle.Symbols.DegreeUnit}";
            if (angle.Degree < 360) return angle.ToAbsAngleString();
            if (degrees == 360d && angle.Arcminute == 0 && angle.Arcsecond == 0f) return $"0{Angle.Symbols.DegreeUnit}";
            return "invalid";
        }

        if (degrees < 0)
        {
            if (angle.Degree > -180) return $"{angle.ToAbsAngleString()} W";
            if (degrees == -180d && angle.Arcminute == 0 && angle.Arcsecond == 0f) return $"-180{Angle.Symbols.DegreeUnit}";
            if (angle.Degree > -360) return $"-{angle.ToAbsAngleString()}";
            if (degrees == -360d && angle.Arcminute == 0 && angle.Arcsecond == 0f) return $"0{Angle.Symbols.DegreeUnit}";
            return "invalid";
        }

        return $"0{Angle.Symbols.DegreeUnit}";
    }

    /// <summary>
    /// Gets the geographic coordinate axis.
    /// </summary>
    /// <param name="boundary">The angle boundary guard options.</param>
    /// <returns>The axis of geographic coordinates.</returns>
    public static GeoCoordinateAxis GetGeoCoordinateAxis(this Angle.BoundaryOptions boundary)
    {
        if (boundary is null) return GeoCoordinateAxis.None;
        if (boundary.Equals(Angle.LatitudeBoundary)) return GeoCoordinateAxis.Latitude;
        if (boundary.Equals(Angle.LongitudeBoundary)) return GeoCoordinateAxis.SignedLongitude;
        if (boundary.Equals(Angle.UnsignedLongitudeBoundary)) return GeoCoordinateAxis.UnsignedLongitude;
        return GeoCoordinateAxis.None;
    }

    /// <summary>
    /// Gets the geographic coordinate axis.
    /// </summary>
    /// <param name="angle">The angle model to test.</param>
    /// <returns>The axis of geographic coordinates.</returns>
    public static GeoCoordinateAxis GetGeoCoordinateAxis(this IBoundaryAngle angle)
        => GetGeoCoordinateAxis(angle?.Boundary);

    /// <summary>
    /// Gets the geographic coordinate axis.
    /// </summary>
    /// <param name="type">The axis of geographic coordinates.</param>
    /// <returns>The axis of geographic coordinates.</returns>
    public static Angle.BoundaryOptions GetBoundaryOptions(this GeoCoordinateAxis type)
        => type switch
        {
            GeoCoordinateAxis.Latitude => Angle.LatitudeBoundary,
            GeoCoordinateAxis.SignedLongitude => Angle.LongitudeBoundary,
            GeoCoordinateAxis.UnsignedLongitude => Angle.UnsignedLongitudeBoundary,
            _ => null
        };

#if !NETFRAMEWORK
        /// <summary>Gets a value indicating whether the angle is an acute angle.</summary>
    public static bool IsAcute<T>(this IAngle<T> angle) where T : IFloatingPoint<T>
        => angle.Degrees < T.CreateChecked(90) && angle.Degrees >= T.Zero;

    /// <summary>Gets a value indicating whether the angle is a right angle.</summary>
    public static bool IsRight<T>(this IAngle<T> angle) where T : IFloatingPoint<T>
        => angle.Degrees == T.CreateChecked(90);

    /// <summary>Gets a value indicating whether the angle is an oblique angle.</summary>
    public static bool IsOblique<T>(this IAngle<T> angle) where T : IFloatingPoint<T>
        => angle.Degrees % T.CreateChecked(90) != T.Zero;

    /// <summary>Gets a value indicating whether the angle is an obtuse angle.</summary>
    public static bool IsObtuse<T>(this IAngle<T> angle) where T : IFloatingPoint<T>
        => angle.Degree < 180 && angle.Degrees > T.CreateChecked(90);

    /// <summary>Gets a value indicating whether the angle is a reflex angle.</summary>
    public static bool IsReflex<T>(this IAngle<T> angle) where T : IFloatingPoint<T>
        => angle.Degree < 360 && angle.Degrees > T.CreateChecked(180);

    /// <summary>Gets a value indicating whether the angle is at least zero and less than 360 degrees.</summary>
    public static bool LessThanRound<T>(this IAngle<T> angle) where T : IFloatingPoint<T>
        => angle.Degrees < T.CreateChecked(360) && angle.Degrees >= T.Zero;

    /// <summary>Returns the sine of the total degrees, interpreted as radians.</summary>
    public static double Sin<T>(this IAngle<T> angle) where T : IFloatingPoint<T>
        => Math.Sin(double.CreateChecked(angle.Degrees));

    /// <summary>Returns the cosine of the total degrees, interpreted as radians.</summary>
    public static double Cos<T>(this IAngle<T> angle) where T : IFloatingPoint<T>
        => Math.Cos(double.CreateChecked(angle.Degrees));

    /// <summary>Returns the tangent of the total degrees, interpreted as radians.</summary>
    public static double Tan<T>(this IAngle<T> angle) where T : IFloatingPoint<T>
        => Math.Tan(double.CreateChecked(angle.Degrees));

    /// <summary>Returns the cotangent of the total degrees, interpreted as radians.</summary>
    public static double Cot<T>(this IAngle<T> angle) where T : IFloatingPoint<T>
        => 1 / Math.Tan(double.CreateChecked(angle.Degrees));

    /// <summary>Returns the secant of the total degrees, interpreted as radians.</summary>
    public static double Sec<T>(this IAngle<T> angle) where T : IFloatingPoint<T>
        => 1 / Math.Cos(double.CreateChecked(angle.Degrees));

    /// <summary>Returns the cosecant of the total degrees, interpreted as radians.</summary>
    public static double Csc<T>(this IAngle<T> angle) where T : IFloatingPoint<T>
        => 1 / Math.Sin(double.CreateChecked(angle.Degrees));

    /// <summary>Returns the absolute degree, minute, and second components as a string.</summary>
    public static string ToAbsAngleString<T>(this IAngle<T> angle) where T : IFloatingPoint<T>
        => FormatAbsAngle(angle.Degree, angle.Arcminute, angle.Arcsecond);

    /// <summary>
    /// Gets latitude region.
    /// </summary>
    /// <typeparam name="T">The type of the floating point number.</typeparam>
    /// <param name="angle">The latitude angle.</param>
    /// <returns>The latitude region.</returns>
    /// <exception cref="ArgumentNullException">The <paramref name="angle"/> is null.</exception>
    /// <exception cref="OverflowException">The latitude is not valid.</exception>
    public static LatitudeRegions GetLatitudeRegion<T>(this IAngle<T> angle) where T : IFloatingPoint<T>
    {
        if (angle is null) throw new ArgumentNullException(nameof(angle), "angle should not be null");
        if (angle is IBoundaryAngle ba && ba.Boundary != null)
        {
            var axis = GetGeoCoordinateAxis(ba);
            if (axis != GeoCoordinateAxis.Latitude && (angle.Degree > 90 || angle.Degree < -90))
                throw new InvalidOperationException("The angle is not a latitude.");
        }

        var degrees = angle.Degrees;
        if (degrees > T.Zero)
        {
            if (angle.Degree < 90) return LatitudeRegions.North;
            if (degrees == T.CreateChecked(90) && angle.Arcminute == 0 && angle.Arcsecond == T.Zero) return LatitudeRegions.North;
            throw new OverflowException("The latitude is not valid.");
        }

        if (degrees < T.Zero)
        {
            if (angle.Degree > -90) return LatitudeRegions.South;
            if (degrees == T.CreateChecked(-90) && angle.Arcminute == 0 && angle.Arcsecond == T.Zero) return LatitudeRegions.South;
            throw new OverflowException("The latitude is not valid.");
        }

        if (angle is Angle<T> a2 && a2.Arcsecond != T.Zero)
            return a2.IsNegative ? LatitudeRegions.South : LatitudeRegions.North;
        
        if (angle is Angle<T>.Model a3 && a3.Arcsecond != T.Zero)
            return a3.IsNegative ? LatitudeRegions.South : LatitudeRegions.North;

        return LatitudeRegions.Equator;
    }

    /// <summary>
    /// Returns the latitude string value of this instance.
    /// </summary>
    /// <param name="angle">The latitude angle.</param>
    /// <returns>A <see cref="string"/> containing this angle.</returns>
    public static string ToLatitudeString<T>(this IAngle<T> angle) where T : IFloatingPoint<T>
    {
        if (angle is null) return JsonValues.NullString;
        var degrees = angle.Degrees;
        if (degrees > T.Zero)
        {
            if (angle.Degree < 90) return $"{angle.ToAbsAngleString()} N";
            if (degrees == T.CreateChecked(90) && angle.Arcminute == 0 && angle.Arcsecond == T.Zero) return $"90{Angle.Symbols.DegreeUnit} N";
            return "invalid";
        }

        if (degrees < T.Zero)
        {
            if (angle.Degree > -90) return $"{angle.ToAbsAngleString()} S";
            if (degrees == T.CreateChecked(-90) && angle.Arcminute == 0 && angle.Arcsecond == T.Zero) return $"90{Angle.Symbols.DegreeUnit} S";
            return "invalid";
        }

        if (angle is Angle<T> a2 && a2.Arcsecond != T.Zero)
            return $"{angle.ToAbsAngleString()} {(a2.IsNegative ? "S" : "N")}";

        if (angle is Angle<T>.Model a3 && a3.Arcsecond != T.Zero)
            return $"{angle.ToAbsAngleString()} {(a3.IsNegative ? "S" : "N")}";

        return $"0{Angle.Symbols.DegreeUnit}";
    }

    /// <summary>
    /// Gets longitude region.
    /// </summary>
    /// <typeparam name="T">The type of the floating point number.</typeparam>
    /// <param name="angle">The longitude angle.</param>
    /// <returns>The longitude region.</returns>
    /// <exception cref="ArgumentNullException">The <paramref name="angle"/> is null.</exception>
    /// <exception cref="OverflowException">The longitude is not valid.</exception>
    public static LongitudeRegions GetLongitudeRegion<T>(this IAngle<T> angle) where T : IFloatingPoint<T>
    {
        if (angle is null) throw new ArgumentNullException(nameof(angle), "angle should not be null");
        if (angle is IBoundaryAngle ba && ba.Boundary != null)
        {
            var axis = GetGeoCoordinateAxis(ba);
            if (axis != GeoCoordinateAxis.UnsignedLongitude && axis != GeoCoordinateAxis.SignedLongitude && (angle.Degree > 180 || angle.Degree < -180))
                throw new InvalidOperationException("The angle is not a longitude.");
        }

        var degrees = angle.Degrees;
        if (degrees > T.Zero)
        {
            if (angle.Degree < 180) return LongitudeRegions.East;
            if (degrees == T.CreateChecked(180) && angle.Arcminute == 0 && angle.Arcsecond == T.Zero) return LongitudeRegions.Antimeridian;
            if (angle.Degree < 360) return LongitudeRegions.West;
            if (degrees == T.CreateChecked(360) && angle.Arcminute == 0 && angle.Arcsecond == T.Zero) return LongitudeRegions.PrimeMeridian;
            throw new OverflowException("The longitude is not valid.");
        }

        if (degrees < T.Zero)
        {
            if (angle.Degree > -180) return LongitudeRegions.West;
            if (degrees == T.CreateChecked(-180) && angle.Arcminute == 0 && angle.Arcsecond == T.Zero) return LongitudeRegions.Antimeridian;
            if (angle.Degree > -360) return LongitudeRegions.East;
            if (degrees == T.CreateChecked(-360) && angle.Arcminute == 0 && angle.Arcsecond == T.Zero) return LongitudeRegions.PrimeMeridian;
            throw new OverflowException("The longitude is not valid.");
        }

        if (angle.Arcsecond != T.Zero)
        {
            if (angle is Angle<T> a2) return a2.IsNegative ? LongitudeRegions.West : LongitudeRegions.East;
            if (angle is Angle<T>.Model a3) return a3.IsNegative ? LongitudeRegions.West : LongitudeRegions.East;
        }

        return LongitudeRegions.PrimeMeridian;
    }

    /// <summary>
    /// Returns the longitude string value of this instance.
    /// </summary>
    /// <param name="angle">The longitude angle.</param>
    /// <returns>A <see cref="string"/> containing this angle.</returns>
    public static string ToLongitudeString<T>(this IAngle<T> angle) where T : IFloatingPoint<T>
    {
        if (angle is null) return JsonValues.NullString;
        var degrees = angle.Degrees;
        if (degrees > T.Zero)
        {
            if (angle.Degree < 180) return $"{angle.ToAbsAngleString()} E";
            if (degrees == T.CreateChecked(180) && angle.Arcminute == 0 && angle.Arcsecond == T.Zero) return $"180{Angle.Symbols.DegreeUnit}";
            if (angle.Degree < 360) return angle.ToAbsAngleString();
            if (degrees == T.CreateChecked(360) && angle.Arcminute == 0 && angle.Arcsecond == T.Zero) return $"0{Angle.Symbols.DegreeUnit}";
            return "invalid";
        }

        if (degrees < T.Zero)
        {
            if (angle.Degree > -180) return $"{angle.ToAbsAngleString()} W";
            if (degrees == T.CreateChecked(-180) && angle.Arcminute == 0 && angle.Arcsecond == T.Zero) return $"-180{Angle.Symbols.DegreeUnit}";
            if (angle.Degree > -360) return $"-{angle.ToAbsAngleString()}";
            if (degrees == T.CreateChecked(-360) && angle.Arcminute == 0 && angle.Arcsecond == T.Zero) return $"0{Angle.Symbols.DegreeUnit}";
            return "invalid";
        }

        if (angle.Arcsecond != T.Zero)
        {
            if (angle is Angle<T> a2) return $"{angle.ToAbsAngleString()} {(a2.IsNegative ? "W" : "E")}";
            if (angle is Angle<T>.Model a3) return $"{angle.ToAbsAngleString()} {(a3.IsNegative ? "W" : "E")}";
        }

        return $"0{Angle.Symbols.DegreeUnit}";
    }

    internal static string FormatAbsAngle<T>(int degree, int minute, T second) where T : IFloatingPoint<T>
    {
        var absoluteDegree = Math.Abs((long)degree);
        var absoluteMinute = Math.Abs((long)minute);
        second = T.Abs(second);
        if (second == T.Zero)
        {
            if (absoluteMinute == 0) return string.Format("{0}{1}", absoluteDegree, Angle.Symbols.DegreeUnit);
            return string.Format("{0}{1}{2}{3}", absoluteDegree, Angle.Symbols.DegreeUnit, absoluteMinute, Angle.Symbols.ArcminuteUnit);
        }

        return string.Format("{0}{1}{2}{3}{4}{5}", absoluteDegree, Angle.Symbols.DegreeUnit, absoluteMinute, Angle.Symbols.ArcminuteUnit, second, Angle.Symbols.ArcsecondUnit);
    }

    internal static T GetDegrees<T>(LatitudeRegions type, T degrees) where T : IFloatingPoint<T>
    {
        return type switch
        {
            LatitudeRegions.North => degrees,
            LatitudeRegions.South => -degrees,
            _ => T.Zero,
        };
    }

    internal static T GetDegrees<T>(LongitudeRegions type, T degrees) where T : IFloatingPoint<T>
    {
        return type switch
        {
            LongitudeRegions.East => degrees,
            LongitudeRegions.West => -degrees,
            LongitudeRegions.Antimeridian => T.CreateChecked(180),
            _ => T.Zero,
        };
    }
#endif

    internal static double GetDegrees(LatitudeRegions type, double degrees)
    {
        return type switch
        {
            LatitudeRegions.North => degrees,
            LatitudeRegions.South => -degrees,
            _ => 0,
        };
    }

    internal static decimal GetDegrees(LatitudeRegions type, decimal degrees)
    {
        return type switch
        {
            LatitudeRegions.North => degrees,
            LatitudeRegions.South => -degrees,
            _ => 0,
        };
    }

    internal static double GetDegrees(LongitudeRegions type, double degrees)
    {
        return type switch
        {
            LongitudeRegions.East => degrees,
            LongitudeRegions.West => -degrees,
            LongitudeRegions.Antimeridian => 180,
            _ => 0,
        };
    }

    internal static decimal GetDegrees(LongitudeRegions type, decimal degrees)
    {
        return type switch
        {
            LongitudeRegions.East => degrees,
            LongitudeRegions.West => -degrees,
            LongitudeRegions.Antimeridian => 180,
            _ => 0,
        };
    }
}
