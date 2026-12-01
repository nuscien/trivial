// --------------------------------------------------------------------------------------------------------------------
// <copyright file="Angle\Declare.cs" company="Nanchang Jinchen Software Co., Ltd.">
//   Copyright (c) 2010 Nanchang Jinchen Software Co., Ltd. All rights reserved.
// </copyright>
// <summary>
//   The interface and symbols of angle.
// </summary>
// <author>Kingcean Tuan</author>
// --------------------------------------------------------------------------------------------------------------------

using System;
using System.Numerics;
using Trivial.Reflection;
using static Trivial.Maths.Angle;

namespace Trivial.Maths;

/// <summary>
/// Angle.
/// </summary>
public interface IAngle
{
    /// <summary>
    /// Gets the degree part of the angle.
    /// </summary>
    int Degree { get; }

    /// <summary>
    /// Gets the arcminute of the angle.
    /// </summary>
    int Arcminute { get; }

    /// <summary>
    /// Gets the arcsecond of the angle.
    /// </summary>
    float Arcsecond { get; }

    /// <summary>
    /// Gets the total degrees.
    /// </summary>
    double Degrees { get; }
}

internal interface ISignedAngle
{
    bool IsNegative { get; }
}

#if !NETFRAMEWORK
internal interface IAngleProjectionPrecision
{
    object ExactDegrees { get; }
    object ExactArcsecond { get; }
    int CompareToProjection();
    string NumericTypeName { get; }
}


/// <summary>
/// Angle.
/// </summary>
public interface IAngle<T> : IAngle
    where T : IFloatingPoint<T>
{
    /// <summary>
    /// Gets the arcsecond of the angle.
    /// </summary>
    new T Arcsecond { get; }

    /// <summary>
    /// Gets the total degrees.
    /// </summary>
    new T Degrees { get; }
}
#endif

/// <summary>
/// Angle model with boundary guard options.
/// </summary>
public interface IBoundaryAngle : IAngle
{
    /// <summary>
    /// Gets the boundary options.
    /// </summary>
    BoundaryOptions Boundary { get; }
}

/// <summary>
/// The struct of degree (angle).
/// </summary>
public partial struct Angle
{
    /// <summary>
    /// Angle symbols.
    /// </summary>
    public static class Symbols
    {
        /// <summary>
        /// The unit of degree.
        /// </summary>
        public const string DegreeUnit = "°";

        /// <summary>
        /// The unit of arcminute.
        /// </summary>
        public const string ArcminuteUnit = @"'";

        /// <summary>
        /// The unit of arcsecond.
        /// </summary>
        public const string ArcsecondUnit = @"""";

        /// <summary>
        /// The sign of angle.
        /// </summary>
        public const string Sign = "∠";

        /// <summary>
        /// The sign of right angle.
        /// </summary>
        public const string RightAngleSign = "∟";

        /// <summary>
        /// The sign of radian.
        /// </summary>
        public const string RadianSign = "⌒";

        /// <summary>
        /// The sign of circle center.
        /// </summary>
        public const string CircleCenterSign = "⊙";

        /// <summary>
        /// The sign of triangle.
        /// </summary>
        public const string TriangleSign = "∆";

        /// <summary>
        /// The sign of right-angled triangle.
        /// </summary>
        public const string RightAngledTriangleSign = "⊿";
    }

    /// <summary>
    /// Gets an angle with 0 degree.
    /// </summary>
    public static Angle ZeroDegree { get; } = new(0);

    /// <summary>
    /// Gets an angle with 1 degree.
    /// </summary>
    public static Angle OneDegree { get; } = new(1);

    /// <summary>
    /// Gets the right angle.
    /// </summary>
    public static Angle Right { get; } = new(90);

    /// <summary>
    /// Gets the straight angle.
    /// </summary>
    public static Angle Straight { get; } = new(180);

    /// <summary>
    /// Gets the full angle.
    /// </summary>
    public static Angle Full { get; } = new Angle(360);

    /// <summary>
    /// Gets an angle with 0 degree.
    /// </summary>
    public static Model ZeroDegreeModel => new(0);

    /// <summary>
    /// Gets an angle with 1 degree.
    /// </summary>
    public static Model OneDegreeModel => new(1);

    /// <summary>
    /// Gets the right angle.
    /// </summary>
    public static Model RightModel => new(90);

    /// <summary>
    /// Gets the straight angle.
    /// </summary>
    public static Model StraightModel => new(180);

    /// <summary>
    /// Gets the full angle.
    /// </summary>
    public static Model FullModel => new(360);
}
