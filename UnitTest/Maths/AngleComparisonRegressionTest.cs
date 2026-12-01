using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Trivial.Geography;

namespace Trivial.Maths;

[TestClass]
public class AngleComparisonRegressionTest
{
    [TestMethod]
    public void NonGenericComparisonsRetainFractionalComponents()
    {
        var exact = new Angle(180);
        var larger = new Angle(180, 0, float.Epsilon);
        var model = new Angle.Model(180, 0, float.Epsilon);
        Assert.AreEqual(exact.Degrees, larger.Degrees);
        Assert.IsFalse(exact.Equals(larger));
        Assert.IsTrue(exact.CompareTo(larger) < 0);
        Assert.IsTrue(larger.CompareTo(exact) > 0);
        Assert.IsTrue(exact < larger);
        Assert.IsTrue(model > exact);
        Assert.IsTrue(model.Equals((IAngle)larger));
        Assert.AreEqual(model.GetHashCode(), larger.GetHashCode());
        Assert.IsFalse(new Angle(-180).Equals(exact));
        Assert.IsFalse(new Angle(0).Equals(new Angle(360)));
        Assert.IsTrue(exact.Equals(180d));
        Assert.IsFalse(exact.Equals((object)180d));
        Assert.IsFalse(new Angle.Model(180).Equals((object)180d));
        Assert.AreEqual(0, ((IComparable)exact).CompareTo(180));
        Assert.AreEqual(0, ((IComparable)exact).CompareTo(180m));
        Assert.AreEqual(0, ((IComparable)new Angle.Model(180)).CompareTo(180));
        var set = new SortedSet<Angle> { exact, larger };
        Assert.AreEqual(2, set.Count);
    }

    [TestMethod]
    public void LongitudeComponentsAndTotalsUseSameSignedEndpoint()
    {
        foreach (var degree in new[] { -540, -181, -180, -179, 0, 179, 180, 181, 540 })
        {
            var components = new Angle(LongitudeRegions.West, degree, 0, 0f);
            var total = new Angle(LongitudeRegions.West, (double)degree);
            Assert.AreEqual(total.Degrees, components.Degrees, $"West {degree}");
            Assert.IsTrue(total.Equals(components), $"West {degree}");
        }

        Assert.AreEqual(180d, new Angle(LongitudeRegions.West, 180).Degrees);
        Assert.AreEqual(180d, new Angle(LongitudeRegions.Antimeridian, -180).Degrees);
        Assert.AreEqual(180d, new Angle(LongitudeRegions.Antimeridian, -180d).Degrees);
        Assert.AreEqual(179.5d, new Angle(LongitudeRegions.West, 180, 30).Degrees);
        Assert.AreEqual(-179.5d, new Angle(LongitudeRegions.West, 179, 30).Degrees);
    }

#if !NETFRAMEWORK
    [TestMethod]
    public void GenericComparisonsRespectSignAndInterfacePrecision()
    {
        var negative = new Angle<double>(0, 0, -double.Epsilon);
        var positive = new Angle<double>(0, 0, double.Epsilon);
        var negativeModel = new Angle<double>.Model(0, 0, -double.Epsilon);
        Assert.AreEqual(0d, negative.Degrees);
        Assert.AreEqual(0d, positive.Degrees);
        Assert.IsFalse(negative.Equals(positive));
        Assert.IsFalse(negative.Equals((IAngle<double>)positive));
        Assert.IsTrue(negative.CompareTo(positive) < 0);
        Assert.IsTrue(negative < positive);
        Assert.IsTrue(negativeModel.Equals((IAngle<double>)negative));
        Assert.IsFalse(negativeModel.Equals((IAngle<double>)positive));
        Assert.IsTrue(((IComparable)negativeModel).CompareTo(positive) < 0);
        Assert.AreEqual(negative.GetHashCode(), negativeModel.GetHashCode());
        var set = new SortedSet<Angle<double>> { negative, positive };
        Assert.AreEqual(2, set.Count);

        var exact = new Angle<double>(180);
        var fraction = new Angle<double>(180, 0, double.Epsilon);
        Assert.AreEqual(exact.Degrees, fraction.Degrees);
        Assert.IsFalse(exact.Equals((IAngle<double>)fraction));
        Assert.IsTrue(exact.CompareTo(fraction) < 0);
        Assert.IsTrue(new Angle<double>(-180, 0, double.Epsilon).CompareTo(new Angle<double>(-180)) < 0);
        var nonGeneric = new Angle(180);
        Assert.IsTrue(exact.Equals((IAngle)nonGeneric));
        Assert.IsFalse(fraction.Equals((IAngle)nonGeneric));
        Assert.IsFalse(nonGeneric.Equals((IAngle)fraction));
        Assert.IsTrue(fraction.CompareTo((IAngle)nonGeneric) > 0);
        Assert.IsTrue(nonGeneric.CompareTo((IAngle)fraction) < 0);
    }

    [TestMethod]
    public void GenericComparisonsHandleNumericTypesAndBoxedAngles()
    {
        var value = new Angle<float>(12.5f);
        var model = new Angle<float>.Model(12.5f);
        Assert.AreEqual(0, ((IComparable)value).CompareTo(model));
        Assert.AreEqual(0, ((IComparable)model).CompareTo(value));
        Assert.AreEqual(0, value.CompareTo((IAngle)model));
        Assert.AreEqual(0, model.CompareTo((IAngle)value));
        Assert.AreEqual(0, value.CompareTo(12.5d));
        Assert.AreEqual(0, value.CompareTo(12.5m));
        Assert.IsTrue(value.CompareTo(12) > 0);
        Assert.AreEqual(0, ((IComparable)model).CompareTo(12.5m));
        Assert.AreEqual(0, new Angle<decimal>(12.5m).CompareTo((IAngle)new Angle.Model(12.5)));
        Assert.AreEqual(new Angle(12.5).GetHashCode(), value.GetHashCode());
        Assert.IsTrue(value.Equals((IAngle)new Angle(12.5)));
        Assert.IsTrue(new Angle<float>(16777216f).CompareTo(16777217) < 0);
        Assert.IsTrue(new Angle<float>.Model(16777216f).CompareTo(16777217) < 0);
        Assert.IsTrue(new Angle<decimal>(0.1m).CompareTo(0.1d) < 0);
        Assert.IsFalse(new Angle<decimal>(0.1m).Equals(0.1d));
        Assert.IsTrue(new Angle<decimal>(12.5m).Equals(12.5d));
        Assert.IsTrue(new Angle<float>(0.1f).Equals((double)0.1f));
        Assert.IsFalse(new Angle<float>(0.1f).Equals(0.1d));
        Assert.IsTrue(value > (IAngle)null);
        Assert.IsFalse(value < (IAngle)null);
        Assert.IsTrue(model > (IAngle)null);
        Assert.IsFalse(model < (IAngle)null);
        Assert.IsTrue(value.Equals(12.5f));
        Assert.IsFalse(value.Equals((object)12.5f));
        Assert.IsFalse(model.Equals((object)12.5f));

        var decimalAngle = new Angle<decimal>(180, 0, 0.0000000000000000000000000001m);
        var doubleAngle = new Angle<double>(180, 0, 1.0000000001e-28);
        Assert.AreEqual(((IAngle)decimalAngle).Arcsecond, ((IAngle)doubleAngle).Arcsecond);
        Assert.IsTrue(decimalAngle.CompareTo((IAngle)doubleAngle) < 0);
        Assert.IsTrue(doubleAngle.CompareTo((IAngle)decimalAngle) > 0);
        Assert.IsFalse(decimalAngle.Equals((IAngle)doubleAngle));
    }

    [TestMethod]
    public void GenericLongitudeEndpointsAndHalfBoundaries()
    {
        foreach (var degree in new[] { -540, -181, -180, -179, 0, 179, 180, 181, 540 })
        {
            var components = new Angle<decimal>(LongitudeRegions.West, degree, 0, 0m);
            var total = new Angle<decimal>(LongitudeRegions.West, (decimal)degree);
            Assert.AreEqual(total.Degrees, components.Degrees, $"West {degree}");
            Assert.IsTrue(total.Equals(components), $"West {degree}");
        }

        Assert.AreEqual(180m, new Angle<decimal>(LongitudeRegions.Antimeridian, -180, 0, 0m).Degrees);
        var invalidLatitude = new Angle<Half>(90, 1, (Half)0);
        Assert.ThrowsExactly<OverflowException>(() => invalidLatitude.GetLatitudeRegion());
        Assert.AreEqual("invalid", invalidLatitude.ToLatitudeString());
        var longitude = new Angle<Half>(180, 1, (Half)0);
        Assert.AreEqual(LongitudeRegions.West, longitude.GetLongitudeRegion());
        Assert.AreNotEqual(LongitudeRegions.Antimeridian, longitude.GetLongitudeRegion());
    }
#endif
}
