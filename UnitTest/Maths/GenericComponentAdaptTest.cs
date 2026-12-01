#if !NETFRAMEWORK
using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Trivial.Maths;

[TestClass]
public class GenericComponentAdaptTest
{
    [TestMethod]
    public void CarriesAbsoluteComponentsAndPreservesFirstSign()
    {
        var angle = new Angle<decimal>(-1, -120, -125.25m);
        Assert.AreEqual(-3, angle.Degree);
        Assert.AreEqual(2, angle.Arcminute);
        Assert.AreEqual(5.25m, angle.Arcsecond);
        Assert.AreEqual(-(3m + 2m / 60m + 5.25m / 3600m), angle.Degrees);

        var negative = new Angle<decimal>(0, -30, -0.5m);
        Assert.AreEqual(0, negative.Degree);
        Assert.AreEqual(30, negative.Arcminute);
        Assert.AreEqual(0.5m, negative.Arcsecond);
        Assert.AreEqual(-(0.5m + 0.5m / 3600m), negative.Degrees);
        Assert.IsTrue(negative.IsNegative);
        var secondsOnly = new Angle<double>(0, 0, -1.5);
        Assert.AreEqual(-1.5 / 3600, secondsOnly.Degrees);
        Assert.AreEqual(1.5, secondsOnly.Arcsecond);
    }

    [TestMethod]
    public void PreservesSmallSecondsInStructModelAndClone()
    {
        var boundary = new Angle.BoundaryOptions(360, false, Angle.RectifyModes.Cycle);
        var angle = new Angle<double>(372, 15, 1e-20, boundary);
        var model = new Angle<double>.Model(372, 15, 1e-20, boundary);
        var clone = model.Clone();
        Assert.AreEqual(12, angle.Degree);
        Assert.AreEqual(15, angle.Arcminute);
        Assert.AreEqual(1e-20, angle.Arcsecond);
        Assert.AreEqual(12.25, angle.Degrees);
        Assert.AreEqual(angle.Degree, model.Degree);
        Assert.AreEqual(angle.Arcminute, model.Arcminute);
        Assert.AreEqual(angle.Arcsecond, model.Arcsecond);
        Assert.AreEqual(angle.Degrees, model.Degrees);
        Assert.AreEqual(model.Degree, clone.Degree);
        Assert.AreEqual(model.Arcminute, clone.Arcminute);
        Assert.AreEqual(model.Arcsecond, clone.Arcsecond);
        Assert.AreEqual(model.Degrees, clone.Degrees);
        Assert.AreSame(boundary, clone.Boundary);

        var floatAngle = new Angle<float>(12, 15, 0.0000001f);
        var floatModel = new Angle<float>.Model(12, 15, 0.0000001f);
        Assert.AreEqual(0.0000001f, floatAngle.Arcsecond);
        Assert.AreEqual(floatAngle.Arcsecond, floatModel.Clone().Arcsecond);
        var decimalAngle = new Angle<decimal>(12, 15, 0.0000000000000000000000000001m);
        Assert.AreEqual(0.0000000000000000000000000001m, decimalAngle.Arcsecond);
    }

    [TestMethod]
    public void FormatsStoredSecondsWithoutFloatConversion()
    {
        var tiny = 1e-100d;
        var value = new Angle<double>(-45, 12, tiny);
        var model = new Angle<double>.Model(-45, 12, tiny);
        var expected = $"-45°12'{tiny}\"";
        Assert.AreEqual(expected, value.ToString());
        Assert.AreEqual(expected, model.ToString());
        Assert.AreEqual(expected, model.Clone().ToString());
        var decimalSecond = 0.1234567890123456789012345678m;
        Assert.AreEqual($"45°12'{decimalSecond}\"", new Angle<decimal>(45, 12, decimalSecond).ToString());
        Assert.AreEqual("-0°30'", new Angle<double>(0, -30, 0).ToString());
    }

    [TestMethod]
    public void BoundariesMatchNonGenericNormalization()
    {
        var boundaries = new[]
        {
            new Angle.BoundaryOptions(90, true, Angle.RectifyModes.Bounce),
            new Angle.BoundaryOptions(90, false, Angle.RectifyModes.Bounce),
            new Angle.BoundaryOptions(180, true, Angle.RectifyModes.Cycle),
            new Angle.BoundaryOptions(360, false, Angle.RectifyModes.Cycle),
        };
        foreach (var boundary in boundaries)
        {
            foreach (var degree in new[] { -1080, -720, -450, -360, -270, -180, -90, -1, 0, 1, 90, 180, 270, 360, 450, 720, 1080 })
            {
                foreach (var minute in new[] { 0, 30, 60, 120 })
                {
                    var angle = new Angle<decimal>(degree, minute, 0m, boundary);
                    var input = (Math.Abs((decimal)degree) + minute / 60m) * (degree < 0 ? -1 : 1);
                    var expected = new Angle(input, boundary).Degrees;
                    Assert.AreEqual((double)expected, (double)angle.Degrees, 1e-12, $"{boundary.RectifyMode}, {degree}, {minute}");
                    Assert.IsTrue(angle.Arcminute >= 0 && angle.Arcminute < 60);
                    Assert.IsTrue(angle.Arcsecond >= 0m && angle.Arcsecond < 60m);
                }
            }
        }
        var signedCycle = new Angle.BoundaryOptions(180, true, Angle.RectifyModes.Cycle);
        Assert.AreEqual(180m, new Angle<decimal>(-180, 0, 0m, signedCycle).Degrees);
        Assert.AreEqual(180m, new Angle<decimal>(180, 0, 0m, signedCycle).Degrees);
        var reflected = new Angle<decimal>(90, 0, 0.25m, new Angle.BoundaryOptions(90, true, Angle.RectifyModes.Bounce));
        Assert.AreEqual(89, reflected.Degree);
        Assert.AreEqual(59, reflected.Arcminute);
        Assert.AreEqual(59.75m, reflected.Arcsecond);
    }

    [TestMethod]
    public void MinimumSecondsRemainStoredWhenDegreesUnderflows()
    {
        var value = new Angle<double>(0, 0, -double.Epsilon);
        var model = new Angle<double>.Model(0, 0, -double.Epsilon);
        Assert.AreEqual(double.Epsilon, value.Arcsecond);
        Assert.AreEqual(double.Epsilon, model.Arcsecond);
        Assert.AreEqual(double.Epsilon, model.Clone().Arcsecond);
        Assert.AreEqual(0d, value.Degrees);
        Assert.AreEqual(0d, model.Degrees);
        Assert.IsTrue(value.IsNegative);
        Assert.IsFalse(value.IsZero);
        Assert.IsTrue(model.IsNegative);
        Assert.IsFalse(model.IsZero);
        Assert.IsTrue(model.Clone().IsNegative);
        Assert.IsTrue(value.ToString().StartsWith("-0°"));
        model.IsPositive = true;
        Assert.IsTrue(model.IsPositive);
        Assert.AreEqual(double.Epsilon, model.Arcsecond);
        model.IsPositive = false;
        Assert.IsTrue(model.IsNegative);
        Assert.AreEqual(double.Epsilon, model.Arcsecond);
        var tinyFloat = new Angle<float>(0, 0, -float.Epsilon);
        Assert.AreEqual(float.Epsilon, tinyFloat.Arcsecond);
        Assert.IsTrue(tinyFloat.IsNegative);
        Assert.IsFalse(tinyFloat.IsZero);
        Assert.AreEqual(0.0000000000000000000000000001m, new Angle<decimal>(0, 0, -0.0000000000000000000000000001m).Arcsecond);
        var zero = new Angle<double>(0, 0, 0d);
        Assert.IsTrue(zero.IsZero);
        Assert.IsFalse(zero.IsNegative);
        Assert.IsFalse(zero.IsPositive);

        var strict = new Angle.BoundaryOptions(90, false, Angle.RectifyModes.None);
        var bounded = new Angle<double>.Model(0, 0, double.Epsilon, strict);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => bounded.IsPositive = false);
        Assert.IsTrue(bounded.IsPositive);
        Assert.AreEqual(double.Epsilon, bounded.Arcsecond);
    }

    [TestMethod]
    public void InternalAdaptValueReturnsSignAndNormalizedComponents()
    {
        var method = typeof(Angle<double>).GetMethod("AdaptValue", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
        Assert.IsNotNull(method);
        object[] arguments = { null, 0, -61, 120.5d };
        Assert.AreEqual(true, method.Invoke(null, arguments));
        Assert.AreEqual(-1, arguments[1]);
        Assert.AreEqual(3, arguments[2]);
        Assert.AreEqual(0.5d, arguments[3]);

        arguments = new object[] { null, 0, 0, -0.5d };
        Assert.AreEqual(true, method.Invoke(null, arguments));
        Assert.AreEqual(0, arguments[1]);
        Assert.AreEqual(0, arguments[2]);
        Assert.AreEqual(0.5d, arguments[3]);

        var strict = new Angle.BoundaryOptions(90, true, Angle.RectifyModes.None);
        var exception = Assert.ThrowsExactly<System.Reflection.TargetInvocationException>(
            () => method.Invoke(null, new object[] { strict, -90, 0, 1e-20 }));
        Assert.IsInstanceOfType<ArgumentOutOfRangeException>(exception.InnerException);
        var nearCarry = new Angle<double>(0, 0, double.BitDecrement(120));
        Assert.AreEqual(1, nearCarry.Arcminute);
        Assert.AreEqual(double.BitDecrement(120) % 60, nearCarry.Arcsecond);
    }

    [TestMethod]
    public void StrictBoundaryAndOverflow()
    {
        var strict = new Angle.BoundaryOptions(90, false, Angle.RectifyModes.None);
        Assert.AreEqual(90m, new Angle<decimal>(90, 0, 0m, strict).Degrees);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Angle<decimal>(90, 1, 0m, strict));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Angle<decimal>(90, 0, 0.0000000000000000000000000001m, strict));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Angle<decimal>(0, 0, -0.1m, strict));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Angle<decimal>(0, 0, 0m, new Angle.BoundaryOptions(0, true, Angle.RectifyModes.Cycle)));
        Assert.ThrowsExactly<OverflowException>(() => new Angle<double>(int.MaxValue, 60, 0));
        Assert.ThrowsExactly<OverflowException>(() => new Angle<double>(0, 0, double.PositiveInfinity));
        Assert.ThrowsExactly<OverflowException>(() => new Angle<decimal>(0, 0, decimal.MaxValue));
        Assert.ThrowsExactly<OverflowException>(() => new Angle<decimal>(int.MinValue, 0, 0m));
        Assert.ThrowsExactly<OverflowException>(() => new Angle<decimal>(0, int.MinValue, 0m));
        var largeBounce = new Angle.BoundaryOptions(int.MaxValue, true, Angle.RectifyModes.Bounce);
        Assert.ThrowsExactly<OverflowException>(() => new Angle<double>(1, 0, 0d, largeBounce));
    }
}
#endif
