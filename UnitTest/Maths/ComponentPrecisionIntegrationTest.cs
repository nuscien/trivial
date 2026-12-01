using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Trivial.Maths;

[TestClass]
public class ComponentPrecisionIntegrationTest
{
    [TestMethod]
    public void StrictBoundaryChecksEachFractionAndPreservesSmallSeconds()
    {
        var strict = new Angle.BoundaryOptions(90, true, Angle.RectifyModes.None);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Angle(90, 1, 0f, strict));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Angle(90, 0, 0.00000000000000000001f, strict));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Angle(-90, 1, 0f, strict));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Angle(-90, 0, 0.00000000000000000001f, strict));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Angle(90, 0, float.Epsilon, strict));
        Assert.AreEqual(float.Epsilon, new Angle(45, 12, float.Epsilon).Arcsecond);
        var value = new Angle(45, 12, 0.00000000000000000001f);
        Assert.AreEqual(45, value.Degree);
        Assert.AreEqual(12, value.Arcminute);
        Assert.AreEqual(0.00000000000000000001f, value.Arcsecond);
        var model = new Angle.Model(45, 12, 0.00000000000000000001f);
        Assert.AreEqual(value.Arcsecond, model.Arcsecond);
        Assert.AreEqual(value.Arcsecond, model.Clone().Arcsecond);
    }

    [TestMethod]
    public void StrictTotalDegreeBoundaryChecksFractionalOverflow()
    {
        var strict = new Angle.BoundaryOptions(90, true, Angle.RectifyModes.None);
        Assert.AreEqual(90m, new Angle(90m, strict).DegreesDecimal);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Angle(90.00000000000000000000000001m, strict));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Angle(-90.00000000000000000000000001m, strict));
#if !NETFRAMEWORK
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Angle<decimal>(90.00000000000000000000000001m, strict));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Angle<decimal>(-90.00000000000000000000000001m, strict));
#endif
    }

    [TestMethod]
    public void ComponentCarryWithoutBoundaryKeepsFirstComponentSign()
    {
        var positive = new Angle(12, 61, 120.5f);
        Assert.AreEqual(13, positive.Degree);
        Assert.AreEqual(3, positive.Arcminute);
        Assert.AreEqual(0.5f, positive.Arcsecond);
        var negative = new Angle(-12, 61, 120.5f);
        Assert.AreEqual(-13, negative.Degree);
        Assert.AreEqual(3, negative.Arcminute);
        Assert.AreEqual(0.5f, negative.Arcsecond);
        Assert.AreEqual(-positive.Degrees, negative.Degrees);
        var fraction = new Angle(0, -30, 0.25f);
        Assert.IsTrue(fraction.IsNegative);
        Assert.AreEqual(0, fraction.Degree);
        Assert.AreEqual(30, fraction.Arcminute);
        Assert.AreEqual(0.25f, fraction.Arcsecond);
        Assert.ThrowsExactly<OverflowException>(() => new Angle(int.MinValue, 0, 0f));
        Assert.ThrowsExactly<OverflowException>(() => new Angle(0, int.MinValue, 0f));
        Assert.ThrowsExactly<OverflowException>(() => new Angle(int.MaxValue, 60, 0f));
        Assert.ThrowsExactly<OverflowException>(() => new Angle(0, 0, float.MaxValue));
        var largeCycle = new Angle.BoundaryOptions(int.MaxValue, true, Angle.RectifyModes.Cycle);
        Assert.ThrowsExactly<OverflowException>(() => new Angle(1, 0, 0f, largeCycle));
    }

    [TestMethod]
    public void ComponentBoundaryModesPreserveDirectionAndFraction()
    {
        var bounce = new Angle.BoundaryOptions(90, true, Angle.RectifyModes.Bounce);
        var signedCycle = new Angle.BoundaryOptions(180, true, Angle.RectifyModes.Cycle);
        var unsignedCycle = new Angle.BoundaryOptions(360, false, Angle.RectifyModes.Cycle);
        Assert.AreEqual(89.5, new Angle(90, 30, 0f, bounce).Degrees);
        Assert.AreEqual(-89.5, new Angle(-90, 30, 0f, bounce).Degrees);
        Assert.AreEqual(-179.5, new Angle(180, 30, 0f, signedCycle).Degrees);
        Assert.AreEqual(179.5, new Angle(-180, 30, 0f, signedCycle).Degrees);
        var wrapped = new Angle(0, -30, 0f, unsignedCycle);
        Assert.AreEqual(359, wrapped.Degree);
        Assert.AreEqual(30, wrapped.Arcminute);
        Assert.AreEqual(359.5, wrapped.Degrees);
#if !NETFRAMEWORK
        Assert.AreEqual(89.5m, new Angle<decimal>(90, 30, 0m, bounce).Degrees);
        Assert.AreEqual(-89.5m, new Angle<decimal>(-90, 30, 0m, bounce).Degrees);
        Assert.AreEqual(-179.5m, new Angle<decimal>(180, 30, 0m, signedCycle).Degrees);
        Assert.AreEqual(179.5m, new Angle<decimal>(-180, 30, 0m, signedCycle).Degrees);
        Assert.AreEqual(359.5m, new Angle<decimal>(0, -30, 0m, unsignedCycle).Degrees);
#endif
    }

    [TestMethod]
    public void InternalAdaptValueCarriesAndRejectsBoundaryFractions()
    {
        var strict = new Angle.BoundaryOptions(90, true, Angle.RectifyModes.None);
        var method = typeof(Angle).GetMethod("AdaptValue", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static,
            null, new[] { typeof(Angle.BoundaryOptions), typeof(int).MakeByRefType(), typeof(int).MakeByRefType(), typeof(float).MakeByRefType() }, null);
        Assert.IsNotNull(method);
        object[] arguments = { null, 12, 61, 120.5f };
        method.Invoke(null, arguments);
        Assert.AreEqual(13, arguments[1]);
        Assert.AreEqual(3, arguments[2]);
        Assert.AreEqual(0.5f, arguments[3]);
        var error = Assert.ThrowsExactly<System.Reflection.TargetInvocationException>(() => method.Invoke(null, new object[] { strict, 90, 1, 0f }));
        Assert.IsInstanceOfType<ArgumentOutOfRangeException>(error.InnerException);
    }

#if !NETFRAMEWORK
    [TestMethod]
    public void GenericSmallSecondsAndStrictBoundaries()
    {
        var strict = new Angle.BoundaryOptions(90, true, Angle.RectifyModes.None);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Angle<float>(90, 1, 0f, strict));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Angle<double>(90, 0, 1e-20, strict));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Angle<decimal>(-90, 0, 0.00000000000000000001m, strict));
        var value = new Angle<decimal>(45, 12, 0.00000000000000000001m);
        Assert.AreEqual(45, value.Degree);
        Assert.AreEqual(12, value.Arcminute);
        Assert.AreEqual(0.00000000000000000001m, value.Arcsecond);
        var model = new Angle<decimal>.Model(45, 12, 0.00000000000000000001m);
        Assert.AreEqual(value.Arcsecond, model.Arcsecond);
        Assert.AreEqual(value.Arcsecond, model.Clone().Arcsecond);
        Assert.AreEqual(1e-20, new Angle<double>(45, 12, 1e-20).Arcsecond);
        Assert.AreEqual(1e-20f, new Angle<float>(45, 12, 1e-20f).Arcsecond);
        var precise = new Angle<decimal>(45, 12, 59.99999999999999999999999999m);
        Assert.AreEqual(12, precise.Arcminute);
        Assert.AreEqual(59.99999999999999999999999999m, precise.Arcsecond);
    }
#endif
}
