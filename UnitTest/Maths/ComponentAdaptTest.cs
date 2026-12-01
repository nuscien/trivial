using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Trivial.Maths;

[TestClass]
public class ComponentAdaptTest
{
    [TestMethod]
    public void ComponentsPreserveSecondsAndSign()
    {
        const float tiny = 1e-20f;
        var angle = new Angle(45, 12, tiny, null);
        Assert.AreEqual(45, angle.Degree);
        Assert.AreEqual(12, angle.Arcminute);
        Assert.AreEqual(tiny, angle.Arcsecond);
        Assert.AreEqual(45 + 12 / 60d, angle.Degrees);
        Assert.AreEqual(angle.ToAbsAngleString(), angle.ToString());
        Assert.IsTrue(angle.ToString().Contains(tiny.ToString()));

        var epsilon = new Angle(0, 0, -float.Epsilon, null);
        Assert.IsTrue(epsilon.IsNegative);
        Assert.IsFalse(epsilon.IsZero);
        Assert.AreEqual(float.Epsilon, epsilon.Arcsecond);
        Assert.IsTrue(Angle.GetDegrees(0, 0, -float.Epsilon) < 0);
        Assert.AreEqual(0m, epsilon.DegreesDecimal);

        var negative = new Angle(0, 0, -tiny, null);
        Assert.IsTrue(negative.IsNegative);
        Assert.AreEqual(0, negative.Degree);
        Assert.AreEqual(0, negative.Arcminute);
        Assert.AreEqual(tiny, negative.Arcsecond);
        Assert.IsTrue(negative.Degrees < 0);

        var carried = new Angle(-1, -119, -120.25f, null);
        Assert.AreEqual(-3, carried.Degree);
        Assert.AreEqual(1, carried.Arcminute);
        Assert.AreEqual(0.25f, carried.Arcsecond);
        Assert.AreEqual(-3 - 1 / 60d - 0.25 / 3600d, carried.Degrees, 1e-14);
    }

    [TestMethod]
    public void ModelComponentsAndCloneKeepSeconds()
    {
        const float tiny = 1e-20f;
        var model = new Angle.Model(45, 12, tiny, null);
        var clone = model.Clone();
        Assert.AreEqual(model.Degrees, clone.Degrees);
        Assert.AreEqual(45, clone.Degree);
        Assert.AreEqual(12, clone.Arcminute);
        Assert.AreEqual(tiny, clone.Arcsecond);
        Assert.AreEqual(model.ToAbsAngleString(), model.ToString());
        Assert.AreEqual(model.ToString(), clone.ToString());
        Assert.IsTrue(clone.ToString().Contains(tiny.ToString()));
        model.Arcminute = 13;
        Assert.AreEqual(tiny, model.Arcsecond);
        model.Degree = -45;
        Assert.IsTrue(model.IsNegative);
        Assert.AreEqual(tiny, model.Arcsecond);
        model.IsPositive = true;
        Assert.AreEqual(45, model.Degree);
        Assert.AreEqual(tiny, model.Arcsecond);
    }

    [TestMethod]
    public void ModelNegativeSettersBorrowAndKeepBoundarySemantics()
    {
        var model = new Angle.Model(10, 5, 0.125f);
        model.Arcminute = -2;
        Assert.AreEqual(9, model.Degree);
        Assert.AreEqual(58, model.Arcminute);
        Assert.AreEqual(0.125f, model.Arcsecond);
        model.Arcsecond = -100;
        Assert.AreEqual(56, model.Arcminute);
        Assert.AreEqual(20f, model.Arcsecond);
        var bounce = new Angle.BoundaryOptions(90, true, Angle.RectifyModes.Bounce);
        model = new Angle.Model(20, 18, 0, bounce);
        model.Degree = -100;
        Assert.AreEqual(-80.3, model.Degrees, 1e-12);
    }

    [TestMethod]
    public void StrictBoundaryChecksEachFraction()
    {
        var strict = new Angle.BoundaryOptions(90, true, Angle.RectifyModes.None);
        foreach (var degree in new[] { 90, -90 })
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Angle(degree, 1, 0, strict));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Angle(degree, 0, 1e-20f, strict));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Angle(degree, 0, float.Epsilon, strict));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Angle.Model(degree, 0, 1e-20f, strict));
        }
        var unsigned = new Angle.BoundaryOptions(90, false, Angle.RectifyModes.None);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Angle(0, 0, -1e-20f, unsigned));
    }

    [TestMethod]
    public void BoundaryModesMatchTotalDegreeSemantics()
    {
        foreach (var mode in new[] { Angle.RectifyModes.Cycle, Angle.RectifyModes.Bounce })
        foreach (var signed in new[] { false, true })
        foreach (var degree in new[] { -1081, -720, -360, -180, -91, -90, -1, 0, 1, 89, 90, 91, 180, 360, 720, 1081 })
        foreach (var second in new[] { 0f, 0.25f })
        {
            var boundary = new Angle.BoundaryOptions(90, signed, mode);
            var components = new Angle(degree, 0, second, boundary);
            var total = Angle.GetDegrees(degree, 0, second);
            var expected = new Angle(total, boundary);
            Assert.AreEqual(expected.Degrees, components.Degrees, 1e-10, $"{mode} {signed} {degree} {second}");
            Assert.IsTrue(components.Arcminute >= 0 && components.Arcminute < 60);
            Assert.IsTrue(components.Arcsecond >= 0 && components.Arcsecond < 60);
        }
    }

    }
