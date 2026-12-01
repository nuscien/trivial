using System;
using System.Globalization;
#if !NETFRAMEWORK
using System.Numerics;
#endif
using System.Text.Json;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Trivial.Maths;

[TestClass]
public class AngleTest
{
    [TestMethod]
    public void TestAngleConstructionAndConversions()
    {
        var angle = new Angle(30, 15, 20);
        Assert.AreEqual(30, angle.Degree);
        Assert.AreEqual(15, angle.Arcminute);
        Assert.AreEqual(20f, angle.Arcsecond);
        Assert.AreEqual(30 + 15 / 60d + 20 / 3600d, angle.Degrees, 1e-6);
        Assert.AreEqual(angle.Degrees / 180 * Math.PI, angle.Radians, 1e-12);
        Assert.AreEqual(angle.Degrees / 180, angle.RadiansWithoutPi, 1e-12);
        Assert.AreEqual(angle.Degrees / 360, angle.Turns, 1e-12);
        Assert.AreEqual(angle.Degrees / 0.9, angle.Grads, 1e-12);

        var negative = new Angle(-30, 15, 20);
        Assert.IsTrue(negative.IsNegative);
        Assert.IsFalse(negative.IsPositive);
        Assert.AreEqual(-30 - 15 / 60d - 20 / 3600d, negative.Degrees, 1e-6);
        Assert.AreEqual(Math.Abs(negative.Degrees), negative.AbsDegrees, 1e-12);

        Assert.AreEqual(90, Angle.FromRadian(Math.PI / 2).Degrees, 1e-12);
        Assert.IsTrue(Angle.ZeroDegree.IsZero);
        Assert.IsFalse(angle.IsZero);
    }

    [TestMethod]
    public void TestAngleParsingArithmeticAndComparison()
    {
        var parsed = Angle.Parse("30°15'20\"");
        Assert.AreEqual(30 + 15 / 60d + 20 / 3600d, parsed.Degrees, 1e-6);
        Assert.AreEqual(12.5, Angle.Parse("12.5").Degrees, 1e-6);
        Assert.AreEqual(30 + 15 / 60d + 20 / 3600d, Angle.Parse("30;15;20").Degrees, 1e-6);

        var first = new Angle(30);
        var second = new Angle(15);
        Assert.AreEqual(45, (first + second).Degrees);
        Assert.AreEqual(15, (first - second).Degrees);
        Assert.AreEqual(-30, (-first).Degrees);
        Assert.AreEqual(60, (first * 2).Degrees);
        Assert.AreEqual(15, (first / 2).Degrees);
        Assert.IsTrue(first > second);
        Assert.IsTrue(first >= second);
        Assert.IsTrue(second < first);
        Assert.IsTrue(second <= first);
        Assert.IsTrue(first.Equals(30));
        Assert.IsTrue(new Angle.Model(30) > new Angle.Model(15));
        Assert.IsTrue(new Angle.Model(30) >= new Angle.Model(30));
        Assert.IsTrue(new Angle.Model(15) < new Angle.Model(30));
        Assert.IsTrue(new Angle.Model(30) <= new Angle.Model(30));
        Assert.AreEqual(31, first.AddDegrees(1).Degrees);
        Assert.AreEqual(31, first.AddArcminutes(60).Degrees);
        Assert.AreEqual(30 + 1 / 3600d, first.AddArcseconds(1).Degrees, 1e-6);
        Assert.AreEqual("30°", first.ToString());
    }

    [TestMethod]
    public void TestBoundaryOptions()
    {
        var cycleBoundary = new Angle.BoundaryOptions(360, false, Angle.RectifyModes.Cycle);
        Assert.AreEqual(10, new Angle(370d, cycleBoundary).Degrees);
        Assert.AreEqual(350, new Angle(-10d, cycleBoundary).Degrees);

        var strictBoundary = new Angle.BoundaryOptions(90, false, Angle.RectifyModes.None);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Angle(91d, strictBoundary));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Angle(-1d, strictBoundary));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Angle(0d, new Angle.BoundaryOptions(0, false, Angle.RectifyModes.Cycle)));
    }

    [TestMethod]
    public void TestSignedComponentsAndEquality()
    {
        var negative = new Angle(-12, 30, 0);
        var negativeModel = new Angle.Model(-12, 30, 0);
        Assert.AreEqual(-12.5, negative.Degrees, 1e-12);
        Assert.AreEqual(-12.5m, negative.DegreesDecimal);
        Assert.AreEqual(negative.Degrees, negativeModel.Degrees, 1e-12);
        Assert.AreEqual(-12, negativeModel.Degree);
        Assert.AreEqual(30, negativeModel.Arcminute);
        Assert.AreEqual("-12°30'", negative.ToString());
        Assert.AreEqual("-12°30'", negativeModel.ToString());
        Assert.AreEqual("12°30'", negative.ToAbsAngleString());
        Assert.AreEqual(-0.5, Angle.GetDegrees(0, -30, 0), 1e-12);
        Assert.AreEqual(0.5, Angle.GetDegrees(0, 30, 0), 1e-12);

        var fraction = new Angle(-0.5);
        Assert.IsTrue(fraction.IsNegative);
        Assert.IsFalse(fraction.IsPositive);
        Assert.IsFalse(fraction.IsZero);
        Assert.AreEqual("-0°30'", fraction.ToString());
        Assert.AreNotEqual(new Angle(0.5), fraction);
        Assert.AreEqual(0, ((IComparable)fraction).CompareTo((object)new Angle(-0.5)));
        Assert.IsTrue(fraction.Equals((IAngle)new Angle.Model(-0.5)));
        Assert.IsFalse(new Angle.Model(0).Equals((IAngle)null));
        Assert.IsTrue(fraction > (IAngle)null);
        Assert.IsFalse(fraction < (IAngle)null);
        Assert.IsFalse(fraction.IsAcute());
        Assert.IsFalse(fraction.LessThanRound());
        Assert.IsTrue(Angle.Right.IsRight());
        Assert.IsFalse(Angle.Right.IsOblique());
        Assert.ThrowsExactly<OverflowException>(() => new Angle(long.MaxValue));
    }

    [TestMethod]
    public void TestSignedAngleArithmeticAndModelChanges()
    {
        var angle = new Angle(-0.5);
        Assert.AreEqual(0.5, angle.AddDegrees(1).Degrees, 1e-12);
        Assert.AreEqual(0, angle.AddArcminutes(30).Degrees, 1e-12);
        Assert.AreEqual(-0.25, angle.AddArcseconds(900).Degrees, 1e-12);

        var model = new Angle.Model(-0.5);
        Assert.AreEqual(-0.5, model.Clone().Degrees, 1e-12);
        model.Arcminute = 45;
        Assert.AreEqual(-0.75, model.Degrees, 1e-12);
        Assert.IsTrue(model.IsNegative);
        model.IsPositive = true;
        Assert.AreEqual(0.75, model.Degrees, 1e-12);
        model.Degree = -12;
        Assert.AreEqual(-12.75, model.Degrees, 1e-12);
        model.Degree = 13;
        Assert.AreEqual(13.75, model.Degrees, 1e-12);
        var zero = new Angle.Model();
        Assert.IsTrue(zero.IsZero);
        zero.Arcminute = 1;
        Assert.IsFalse(zero.IsZero);
        var withSeconds = new Angle.Model(0, 1, 0.001f);
        withSeconds.Arcminute = 0;
        Assert.AreEqual(0.001f, withSeconds.Arcsecond, 0.0000001f);
        Assert.IsFalse(withSeconds.IsZero);
        zero.Radians = 0.123456789012345;
        Assert.AreEqual(0.123456789012345, zero.Radians, 1e-14);
        zero.Grads = 12.3456789012345;
        Assert.AreEqual(12.3456789012345, zero.Grads, 1e-12);
    }

    [TestMethod]
    public void TestAngleFractionalBoundaries()
    {
        var strict = new Angle.BoundaryOptions(90, false, Angle.RectifyModes.None);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Angle(-0.5, strict));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Angle(90.5, strict));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Angle(90, 0, 1, strict));
        var model = new Angle.Model(90, strict);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => model.Arcminute = 1);
        Assert.AreEqual(90d, model.Degrees);
        Assert.AreEqual(90, model.Degree);

        var cycle = new Angle.BoundaryOptions(360, false, Angle.RectifyModes.Cycle);
        Assert.AreEqual(359.5, new Angle(-0.5, cycle).Degrees, 1e-12);
        Assert.AreEqual(359.5m, new Angle(-0.5m, cycle).DegreesDecimal);
        Assert.AreEqual(0.5, new Angle.Model(360.5, cycle).Degrees, 1e-12);
        var signedCycle = new Angle.BoundaryOptions(180, true, Angle.RectifyModes.Cycle);
        Assert.AreEqual(-179.5, new Angle(180.5, signedCycle).Degrees, 1e-12);
        Assert.AreEqual(179.5, new Angle(-180.5, signedCycle).Degrees, 1e-12);
        var bounce = new Angle.BoundaryOptions(90, true, Angle.RectifyModes.Bounce);
        Assert.AreEqual(89.5, new Angle(90.5, bounce).Degrees, 1e-12);
        Assert.AreEqual(-89.5, new Angle(-90.5, bounce).Degrees, 1e-12);
        Assert.AreEqual(-10, new Angle(190d, bounce).Degrees, 1e-12);
    }

    [TestMethod]
    public void TestAngleCultureParsing()
    {
        var french = CultureInfo.GetCultureInfo("fr-FR");
        Assert.AreEqual(12.5, Angle.Parse("12,5", french).Degrees, 1e-12);
        Assert.AreEqual(-0.5, Angle.Parse("-0;30;0", french).Degrees, 1e-12);
        Assert.AreEqual(-12.5, Angle.Model.Parse("-12;30;0", french).Degrees, 1e-12);
        Assert.AreEqual(12.5, Angle.Parse("12,30,0", CultureInfo.InvariantCulture).Degrees, 1e-12);
        Assert.ThrowsExactly<FormatException>(() => Angle.Parse("12;30;0;1", french));
#if !NETFRAMEWORK
        Assert.IsTrue(TryParseAngle<Angle>("12;30;45,5", french, out var angle));
        Assert.IsTrue(TryParseAngle<Angle.Model>("12;30;45,5", french, out var model));
        Assert.AreEqual(12 + 30 / 60d + 45.5 / 3600d, angle.Degrees, 1e-12);
        Assert.AreEqual(angle.Degrees, model.Degrees, 1e-12);
        Assert.IsFalse(TryParseAngle<Angle>("invalid", french, out _));
#endif
    }

    [TestMethod]
    public void TestAngleModelMutationAndClone()
    {
        var model = new Angle.Model(30.5);
        Assert.AreEqual(30.5, model.Degrees, 1e-6);
        model.Arcminute = 45;
        Assert.AreEqual(30.75, model.Degrees, 1e-6);
        model.Degrees = 45;
        Assert.AreEqual(45, model.Degrees);
        model.IsPositive = false;
        Assert.AreEqual(-45, model.Degrees);
        Assert.IsTrue(model.IsNegative);

        var clone = model.Clone();
        Assert.AreNotSame(model, clone);
        Assert.AreEqual(model.Degrees, clone.Degrees);
        clone.Degrees = 90;
        Assert.AreEqual(-45, model.Degrees);
        Assert.AreEqual(90, clone.Degrees);

        var bounded = new Angle.Model(370, new Angle.BoundaryOptions(360, false, Angle.RectifyModes.Cycle));
        Assert.AreEqual(10, bounded.Degrees);
        Assert.AreEqual(90, Angle.RightModel.Degrees);
    }

    #if !NETFRAMEWORK
    [TestMethod]
    public void TestGenericAngleConstructionMutationAndSign()
    {
        Assert.AreEqual(0.5m, Angle<decimal>.GetDegrees(0, 30, 0));
        Assert.AreEqual(-0.5m, Angle<decimal>.GetDegrees(0, -30, 0));
        Assert.ThrowsExactly<OverflowException>(() => new Angle<double>(long.MaxValue));

        var model = new Angle<double>.Model(12, 30, 0);
        Assert.AreEqual(12.5, model.Degrees, 1e-12);
        Assert.AreEqual(-30.255555555555556, new Angle<double>.Model(-30, 15, 20).Degrees, 1e-12);
        var clone = model.Clone();
        Assert.AreEqual(12.5, clone.Degrees, 1e-12);

        model.Degree = 13;
        Assert.AreEqual(13.5, model.Degrees, 1e-12);
        model.Arcminute = 0;
        Assert.AreEqual(13, model.Degrees, 1e-12);

        var negativeStruct = new Angle<double>(-0.5);
        var negativeModel = new Angle<double>.Model(-0.5);
        Assert.IsTrue(negativeStruct.IsNegative);
        Assert.IsFalse(negativeStruct.IsPositive);
        Assert.IsTrue(negativeModel.IsNegative);
        Assert.IsFalse(negativeModel.IsPositive);
        Assert.AreEqual(-0.5, negativeStruct.Degrees, 1e-12);
        Assert.AreEqual(-0.5, negativeModel.Degrees, 1e-12);
        Assert.AreEqual("-0°30'", negativeStruct.ToString());
        Assert.AreEqual("-0°30'", negativeModel.ToString());
        Assert.IsTrue(new Angle<double>(0.5).IsPositive);
        Assert.IsTrue(new Angle<double>.Model(0.5).IsPositive);
        Assert.AreNotEqual(new Angle<double>(0.5), negativeStruct);
        Assert.AreNotEqual(new Angle<double>.Model(0.5), negativeModel);
        Assert.AreEqual(-0.5, Angle<double>.Copy(negativeStruct).Degrees, 1e-12);

        var mutableNegative = new Angle<double>.Model(-0.5);
        mutableNegative.Arcminute = 45;
        Assert.AreEqual(-0.75, mutableNegative.Degrees, 1e-12);
        Assert.IsTrue(mutableNegative.IsNegative);
        Assert.IsFalse(mutableNegative.IsZero);

        var zero = new Angle<double>.Model(0);
        Assert.IsTrue(zero.IsZero);
        zero.Arcminute = 1;
        Assert.IsFalse(zero.IsZero);
        Assert.AreEqual(-0.5, new Angle<double>(0, -30, 0).Degrees, 1e-12);
        Assert.AreEqual(-0.5, new Angle<double>.Model(0, -30, 0).Degrees, 1e-12);

        var boundedNegative = new Angle<double>.Model(-10, new Angle.BoundaryOptions(360, false, Angle.RectifyModes.Cycle));
        Assert.AreEqual(350, boundedNegative.Degrees, 1e-12);
    }

    [TestMethod]
    public void TestGenericAngleFractionalBoundaries()
    {
        var bounce = new Angle.BoundaryOptions(90, true, Angle.RectifyModes.Bounce);
        var signedCycle = new Angle.BoundaryOptions(180, true, Angle.RectifyModes.Cycle);
        var unsignedCycle = new Angle.BoundaryOptions(360, false, Angle.RectifyModes.Cycle);
        var unsignedBounce = new Angle.BoundaryOptions(90, false, Angle.RectifyModes.Bounce);
        var cases = new (Angle.BoundaryOptions Boundary, decimal Input, decimal Expected)[]
        {
            (bounce, -0.5m, -0.5m), (bounce, 0.5m, 0.5m),
            (bounce, 90m, 90m), (bounce, -90m, -90m),
            (bounce, 90.5m, 89.5m), (bounce, -90.5m, -89.5m),
            (bounce, 179.5m, 0.5m), (bounce, -179.5m, -0.5m),
            (bounce, 180.5m, -0.5m), (bounce, -180.5m, 0.5m),
            (bounce, 450.5m, 89.5m), (bounce, -450.5m, -89.5m),
            (signedCycle, 180m, 180m), (signedCycle, -180m, 180m),
            (signedCycle, 180.5m, -179.5m), (signedCycle, -180.5m, 179.5m),
            (signedCycle, 359.5m, -0.5m), (signedCycle, -359.5m, 0.5m),
            (unsignedCycle, 360m, 0m), (unsignedCycle, -360m, 0m),
            (unsignedCycle, -0.5m, 359.5m), (unsignedCycle, 360.5m, 0.5m),
            (unsignedBounce, -90.5m, 89.5m), (unsignedBounce, 180.5m, 0.5m),
            (signedCycle, 180.00000000000000000000000001m, -179.99999999999999999999999999m),
            (bounce, 0.1234567890123456789012345678m, 0.1234567890123456789012345678m),
        };
        foreach (var (boundary, input, expected) in cases)
        {
            var angle = new Angle<decimal>(input, boundary);
            var model = new Angle<decimal>.Model(input, boundary);
            Assert.AreEqual(expected, angle.Degrees, $"struct {input}");
            Assert.AreEqual(expected, model.Degrees, $"model {input}");
            Assert.AreEqual(angle.Degree, model.Degree);
            Assert.AreEqual(angle.Arcminute, model.Arcminute);
            Assert.AreEqual(angle.Arcsecond, model.Arcsecond);
            Assert.AreEqual(expected, model.Clone().Degrees);
        }

        Assert.AreEqual(-0.5m, new Angle<decimal>(180, 30, 0m, bounce).Degrees);
        Assert.AreEqual(-0.5m, new Angle<decimal>.Model(180, 30, 0m, bounce).Degrees);
        Assert.AreEqual(359.5m, new Angle<decimal>(0, -30, 0m, unsignedCycle).Degrees);
        Assert.AreEqual(-179.5d, new Angle<double>(180.5d, signedCycle).Degrees, 1e-12);
        Assert.AreEqual(89.5f, new Angle<float>(90.5f, bounce).Degrees, 1e-6f);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Angle<decimal>(0m, new Angle.BoundaryOptions(0, true, Angle.RectifyModes.Cycle)));
    }

    [TestMethod]
    public void TestGenericAngleModelBoundariesAndAtomicMutations()
    {
        var bounce = new Angle.BoundaryOptions(90, true, Angle.RectifyModes.Bounce);
        var model = new Angle<decimal>.Model(89.5m, bounce);
        model.Degree = 90;
        Assert.AreEqual(89.5m, model.Degrees);
        model.Arcminute = 45;
        Assert.AreEqual(89.75m, model.Degrees);
        model.Degree = 91;
        Assert.AreEqual(88.25m, model.Degrees);
        model.Degrees = 180.5m;
        Assert.AreEqual(-0.5m, model.Degrees);
        model.Arcminute = 45;
        Assert.AreEqual(-0.75m, model.Degrees);
        model.IsPositive = true;
        Assert.AreEqual(0.75m, model.Degrees);
        model.Arcsecond = 30m;
        Assert.AreEqual(0.75m + 30m / 3600m, model.Degrees);
        Assert.AreEqual(model.Degrees, model.Clone().Degrees);

        var fraction = new Angle<decimal>.Model(0.5m);
        fraction.Arcminute = -30;
        Assert.AreEqual(-0.5m, fraction.Degrees);
        fraction.Arcminute = -15;
        Assert.AreEqual(0.25m, fraction.Degrees);
        fraction.Degrees = 0.5m / 60m;
        fraction.Arcsecond = -30m;
        Assert.AreEqual(-0.5m / 60m, fraction.Degrees);
        fraction.Arcsecond = -15m;
        Assert.AreEqual(0.25m / 60m, fraction.Degrees);

        var signedCycle = new Angle.BoundaryOptions(180, true, Angle.RectifyModes.Cycle);
        var longitude = new Angle<decimal>.Model(179.5m, signedCycle);
        longitude.Degree = 180;
        Assert.AreEqual(-179.5m, longitude.Degrees);
        longitude.Degrees = 179.5m;
        longitude.Arcminute = 90;
        Assert.AreEqual(-179.5m, longitude.Degrees);
        longitude.Degrees = -179.999m;
        longitude.Arcsecond = 60m;
        Assert.IsTrue(longitude.Degrees > 0m);
        Assert.AreEqual(new Angle<decimal>(-179m - 59m / 60m - 60m / 3600m, signedCycle).Degrees, longitude.Degrees);
        var unsignedCycle = new Angle.BoundaryOptions(360, false, Angle.RectifyModes.Cycle);
        var celestial = new Angle<decimal>.Model(0.5m, unsignedCycle);
        celestial.Degree = -1;
        Assert.AreEqual(358.5m, celestial.Degrees);
        celestial.Degrees = -0.5m;
        Assert.AreEqual(359.5m, celestial.Degrees);

        var strict = new Angle.BoundaryOptions(90, false, Angle.RectifyModes.None);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Angle<decimal>(-0.5m, strict));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Angle<decimal>(90.5m, strict));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Angle<decimal>(90, 0, 1m, strict));
        var bounded = new Angle<decimal>.Model(90m, strict);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => bounded.Arcminute = 1);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => bounded.Arcsecond = 1m);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => bounded.Degree = 91);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => bounded.Degrees = -0.5m);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => bounded.IsPositive = false);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => bounded.Degrees = decimal.MaxValue);
        var unbounded = new Angle<decimal>.Model(12.5m);
        Assert.ThrowsExactly<OverflowException>(() => unbounded.Degrees = decimal.MaxValue);
        Assert.AreEqual(12.5m, unbounded.Degrees);
        Assert.AreEqual(12, unbounded.Degree);
        Assert.AreEqual(30, unbounded.Arcminute);
        Assert.AreEqual(90m, bounded.Degrees);
        Assert.AreEqual(90, bounded.Degree);
        Assert.AreEqual(0, bounded.Arcminute);
        Assert.AreEqual(0m, bounded.Arcsecond);
        Assert.IsTrue(bounded.IsPositive);
        Assert.AreEqual(90m, bounded.Clone().Degrees);
    }

    [TestMethod]
    public void TestGenericAngleFormattingAndClonePreserveSeconds()
    {
        var boundary = new Angle.BoundaryOptions(90, true, Angle.RectifyModes.Bounce);
        const decimal seconds = 0.0000000000000000000000000001m;
        var angle = new Angle<decimal>(-12, 30, seconds, boundary);
        var model = new Angle<decimal>.Model(-12, 30, seconds, boundary);
        var clone = model.Clone();
        var expected = $"-12°30'{seconds}\"";
        Assert.AreEqual(-12.5m, angle.Degrees);
        Assert.AreEqual(expected, angle.ToString());
        Assert.AreEqual(expected, model.ToString());
        Assert.AreEqual(expected, clone.ToString());
        Assert.AreEqual(seconds, clone.Arcsecond);
        Assert.AreEqual(model.Degrees, clone.Degrees);
        Assert.AreSame(boundary, clone.Boundary);
        clone.Degrees = 1m;
        Assert.AreEqual(expected, model.ToString());

        var fraction = new Angle<double>.Model(0, -30, 0.000001d);
        Assert.AreEqual($"-0°30'{0.000001d}\"", fraction.ToString());
        Assert.AreEqual(fraction.ToString(), fraction.Clone().ToString());
        var asFloat = new Angle<float>(12, 30, 0.000001f);
        Assert.AreEqual($"12°30'{0.000001f}\"", asFloat.ToString());
    }

    [TestMethod]
    public void TestGenericAngleParsingAndJson()
    {
        var provider = CultureInfo.GetCultureInfo("fr-FR");
        Assert.IsTrue(TryParseAngle<Angle<decimal>>("12;30;45,5", provider, out var parsed));
        Assert.AreEqual(12m + 30m / 60m + 45.5m / 3600m, parsed.Degrees);
        Assert.IsTrue(TryParseAngle<Angle<decimal>.Model>("12;30;45,5", provider, out var parsedModel));
        Assert.AreEqual(parsed.Degrees, parsedModel.Degrees);
        Assert.IsTrue(TryParseAngle<Angle<decimal>>("-0;30;0", CultureInfo.InvariantCulture, out var negative));
        Assert.AreEqual(-0.5m, negative.Degrees);

        var angle = new Angle<decimal>(30.25m);
        var angleJson = JsonSerializer.Serialize(angle);
        Assert.AreEqual("30.25", angleJson);
        Assert.AreEqual(30.25m, JsonSerializer.Deserialize<Angle<decimal>>(angleJson).Degrees);
        Assert.AreEqual(30.25m, JsonSerializer.Deserialize<Angle<decimal>>("\"30.25\"").Degrees);

        var model = new Angle<decimal>.Model(12, 30, 0);
        var modelJson = JsonSerializer.Serialize(model);
        Assert.AreEqual("12.5", modelJson);
        Assert.AreEqual(12.5m, JsonSerializer.Deserialize<Angle<decimal>.Model>(modelJson).Degrees);
        Assert.IsNull(JsonSerializer.Deserialize<Angle<decimal>.Model>("null"));
        Assert.AreEqual("null", JsonSerializer.Serialize<Angle<decimal>.Model>(null));
    }

    private static bool TryParseAngle<TAngle>(string text, IFormatProvider provider, out TAngle result)
        where TAngle : IParsable<TAngle>
        => TAngle.TryParse(text, provider, out result);
#endif

    [TestMethod]
    public void TestAngleExtensionsAndJson()
    {
        IAngle acute = new Angle(45);
        IAngle right = Angle.Right;
        IAngle obtuse = new Angle(120);
        IAngle reflex = new Angle(270);
        Assert.IsTrue(acute.IsAcute());
        Assert.IsTrue(right.IsRight());
        Assert.IsTrue(acute.IsOblique());
        Assert.IsTrue(obtuse.IsObtuse());
        Assert.IsTrue(reflex.IsReflex());
        Assert.IsTrue(acute.LessThanRound());
        Assert.AreEqual("30°15'20\"", new Angle(30, 15, 20).ToAbsAngleString());
        Assert.AreEqual(Math.Sin(acute.Degrees), acute.Sin(), 1e-12);
        Assert.AreEqual(Math.Cos(acute.Degrees), acute.Cos(), 1e-12);

        var json = JsonSerializer.Serialize(new Angle(30.5));
        Assert.AreEqual("30.5", json);
        Assert.AreEqual(30.5, JsonSerializer.Deserialize<Angle>(json).Degrees, 1e-6);
        Assert.AreEqual(45, JsonSerializer.Deserialize<Angle>("\"45\"").Degrees, 1e-6);

        var modelJson = JsonSerializer.Serialize(new Angle.Model(12.25));
        Assert.AreEqual("12.25", modelJson);
        Assert.AreEqual(12.25, JsonSerializer.Deserialize<Angle.Model>(modelJson).Degrees, 1e-6);
        Assert.IsNull(JsonSerializer.Deserialize<Angle.Model>("null"));
        Assert.AreEqual("null", JsonSerializer.Serialize<Angle.Model>(null));
    }
}
