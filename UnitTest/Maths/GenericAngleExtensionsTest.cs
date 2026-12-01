#if !NETFRAMEWORK
using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Trivial.Maths;

[TestClass]
public class GenericAngleExtensionsTest
{
    [TestMethod]
    public void ClassificationUsesGenericPrecisionForStructModelAndInterface()
    {
        var slightlyAboveRight = new Angle<decimal>(90.00000000000000000000000001m);
        var model = new Angle<decimal>.Model(90.00000000000000000000000001m);
        IAngle<decimal> angle = slightlyAboveRight;
        Assert.IsFalse(slightlyAboveRight.IsRight());
        Assert.IsTrue(slightlyAboveRight.IsOblique());
        Assert.IsTrue(slightlyAboveRight.IsObtuse());
        Assert.IsTrue(model.IsObtuse());
        Assert.IsTrue(angle.IsObtuse());
        Assert.IsFalse(angle.IsAcute());
        Assert.IsTrue(new Angle<float>(0).IsAcute());
        Assert.IsTrue(new Angle<double>(90).IsRight());
        Assert.IsFalse(new Angle<double>(180).IsOblique());
        Assert.IsTrue(new Angle<decimal>(270).IsReflex());
        Assert.IsTrue(new Angle<decimal>(0).LessThanRound());
        Assert.IsFalse(new Angle<decimal>(-1).LessThanRound());
        Assert.IsFalse(new Angle<decimal>(360).LessThanRound());
        Assert.IsFalse(new Angle<decimal>(360).IsReflex());
    }

    [TestMethod]
    public void FormattingRetainsGenericSecondPrecision()
    {
        const decimal seconds = 0.1234567890123456789012345678m;
        var value = new Angle<decimal>(-12, 30, seconds);
        var model = new Angle<decimal>.Model(-12, 30, seconds);
        IAngle<decimal> angle = value;
        var expected = $"12°30'{seconds}\"";
        Assert.AreEqual(expected, value.ToAbsAngleString());
        Assert.AreEqual(expected, model.ToAbsAngleString());
        Assert.AreEqual(expected, angle.ToAbsAngleString());
        Assert.AreEqual("-" + expected, value.ToString());
        Assert.AreEqual("-" + expected, model.ToString());
        var tiny = new Angle<double>(0, 0, 1e-100);
        Assert.AreEqual($"0°0'{1e-100}\"", tiny.ToAbsAngleString());
        Assert.AreEqual("12°", new Angle<float>(-12).ToAbsAngleString());
        Assert.AreEqual("0°30'", new Angle<double>(0, -30, 0).ToAbsAngleString());
    }

    [TestMethod]
    public void TrigonometricMethodsMatchExistingDegreeInputSemantics()
    {
        var value = new Angle<decimal>(0.5m);
        var model = new Angle<double>.Model(0.5);
        IAngle<float> angle = new Angle<float>(0.5f);
        Assert.AreEqual(Math.Sin(0.5), value.Sin());
        Assert.AreEqual(Math.Cos(0.5), model.Cos());
        Assert.AreEqual(Math.Tan(0.5), angle.Tan());
        Assert.AreEqual(1 / Math.Tan(0.5), value.Cot());
        Assert.AreEqual(1 / Math.Cos(0.5), model.Sec());
        Assert.AreEqual(1 / Math.Sin(0.5), angle.Csc());
    }
}
#endif
