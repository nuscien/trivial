using System;
using System.Globalization;
using System.Text.Json;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Trivial.Maths;

namespace Trivial.Geography;

[TestClass]
public class GeolocationUnitTest
{
    [TestMethod]
    public void ConstructorsNormalizeCoordinatesAndForwardDeviations()
    {
        var latitude = new Angle(100.5);
        var longitude = new Angle(270.25);
        var location = new Geolocation(latitude, longitude, 100, 5, 10);
        Assert.AreEqual(79.5, location.Latitude.Degrees);
        Assert.AreEqual(-89.75, location.Longitude.Degrees);
        Assert.AreEqual(100, location.Altitude);
        Assert.AreEqual(5, location.RadiusDeviation);
        Assert.AreEqual(10, location.AltitudeDeviation);
        Assert.AreEqual(new Geolocation(latitude, longitude, 100, null, 5, 10), location);
        var noAltitude = new Geolocation(latitude, longitude, "place", 2);
        Assert.AreEqual(79.5, noAltitude.Latitude.Degrees);
        Assert.AreEqual(-89.75, noAltitude.Longitude.Degrees);
        Assert.IsNull(noAltitude.Altitude);
        Assert.AreEqual(2, noAltitude.RadiusDeviation);
        Assert.AreEqual("place", noAltitude.Description);
        Assert.IsNull(new Geolocation(latitude, longitude, double.NaN).Altitude);
    }

    [TestMethod]
    public void NormalizationMatchesAcrossValueModelAndJson()
    {
        var inputs = new[] { 100.123456789, -100.123456789, 180.123456789, -180.123456789, 270.123456789, -360.123456789 };
        foreach (var input in inputs)
        {
            var value = new Geolocation(new Angle(input), new Angle(input));
            var model = new Geolocation.Model(new Angle.Model(input), new Angle.Model(input));
            Assert.IsTrue(value.Equals(model), $"Input: {input}");
            var json = JsonSerializer.Serialize(value);
            Assert.AreEqual(value, JsonSerializer.Deserialize<Geolocation>(json), $"Input: {input}");
            Assert.IsTrue(value.Equals(JsonSerializer.Deserialize<Geolocation.Model>(json)), $"Input: {input}");
        }

        var componentValue = new Geolocation(new Angle(100, 12, 3.125f), new Angle(270, 12, 3.125f));
        var componentModel = new Geolocation.Model(new Angle.Model(100, 12, 3.125f), new Angle.Model(270, 12, 3.125f));
        Assert.IsTrue(componentValue.Equals(componentModel));
    }

    [TestMethod]
    public void ModelCopiesArgumentsAndConstrainsSubsequentChanges()
    {
        var latitude = new Angle.Model(100.5);
        var longitude = new Angle.Model(270.25);
        var model = new Geolocation.Model(latitude, longitude, 100, "place");
        Assert.AreNotSame(latitude, model.Latitude);
        Assert.AreNotSame(longitude, model.Longitude);
        Assert.AreSame(Angle.LatitudeBoundary, model.Latitude.Boundary);
        Assert.AreSame(Angle.LongitudeBoundary, model.Longitude.Boundary);
        Assert.AreEqual(79.5, model.Latitude.Degrees);
        Assert.AreEqual(-89.75, model.Longitude.Degrees);
        latitude.Degrees = 10;
        longitude.Degrees = 20;
        Assert.AreEqual(79.5, model.Latitude.Degrees);
        Assert.AreEqual(-89.75, model.Longitude.Degrees);
        model.Latitude.Degrees = -100;
        model.Longitude.Degrees = 270;
        Assert.AreEqual(-80, model.Latitude.Degrees);
        Assert.AreEqual(-90, model.Longitude.Degrees);
        Assert.AreEqual(100, model.Altitude);
        Assert.AreEqual("place", model.Description);
        Assert.IsNull(new Geolocation.Model(latitude, longitude, double.NaN).Altitude);
        Assert.ThrowsExactly<ArgumentNullException>(() => new Geolocation.Model(null, longitude));
        Assert.ThrowsExactly<ArgumentNullException>(() => new Geolocation.Model(latitude, null));
        Assert.ThrowsExactly<ArgumentNullException>(() => new Geolocation.Model(null, longitude, 1));
    }

    [TestMethod]
    public void LongitudeEndpointsHaveOneCanonicalRepresentation()
    {
        var latitude = new Angle(0);
        var west = new Geolocation(latitude, new Angle(-180));
        var east = new Geolocation(latitude, new Angle(180));
        var zero = new Geolocation(latitude, new Angle(0));
        var turn = new Geolocation(latitude, new Angle(360));
        Assert.AreEqual(180, west.Longitude.Degrees);
        Assert.AreEqual(west, east);
        Assert.AreEqual(west.GetHashCode(), east.GetHashCode());
        Assert.AreEqual(zero, turn);
        var model = new Geolocation.Model(new Angle.Model(), new Angle.Model(-180));
        Assert.AreEqual(180, model.Longitude.Degrees);
        model.Longitude.Degrees = 360;
        Assert.AreEqual(0, model.Longitude.Degrees);
    }

    [TestMethod]
    public void EqualityAndHashHandleModelsNullAndCulture()
    {
        var value = new Geolocation(new Angle(12.5), new Angle(-20.25), 100, "place", 5, 10);
        var model = new Geolocation.Model(new Angle.Model(12.5), new Angle.Model(-20.25), 100, "other")
        {
            RadiusDeviation = 5,
            AltitudeDeviation = 10
        };
        Assert.IsTrue(value.Equals(model));
        Assert.IsTrue(model.Equals(value));
        Assert.IsTrue(value == model);
        Assert.IsTrue(model == value);
        Assert.AreEqual(value.GetHashCode(), model.GetHashCode());
        Geolocation.Model missing = null;
        Assert.IsFalse(value.Equals(missing));
        Assert.IsFalse(model.Equals(missing));
        Assert.IsFalse(value == missing);
        Assert.IsTrue(value != missing);
        Assert.IsFalse(model == missing);
        Assert.IsTrue(model != missing);
        Assert.IsFalse(missing == value);
        Assert.IsTrue(missing != value);
        Assert.IsTrue(missing == (Geolocation.Model)null);
        var oldCulture = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
            var hash = value.GetHashCode();
            var modelHash = model.GetHashCode();
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("fr-FR");
            Assert.AreEqual(hash, value.GetHashCode());
            Assert.AreEqual(modelHash, model.GetHashCode());
        }
        finally
        {
            CultureInfo.CurrentCulture = oldCulture;
        }
    }

    [TestMethod]
    public void AltitudeDeviationHandlesMissingExactAndNegativeRanges()
    {
        var model = new Geolocation.Model();
        Assert.IsTrue(model.IsAltitude(-1000));
        model.Altitude = 100;
        model.AltitudeDeviation = -2;
        Assert.IsTrue(model.IsAltitude(98));
        Assert.IsTrue(model.IsAltitude(102));
        Assert.IsFalse(model.IsAltitude(102.01));
        model.AltitudeDeviation = 0;
        Assert.IsTrue(model.IsAltitude(100));
        Assert.IsFalse(model.IsAltitude(100.01));
        var value = new Geolocation(new Angle(10), new Angle(20), 100, null, 5, -2);
        Assert.IsTrue(value.IsAltitude(98));
        Assert.IsTrue(value.IsAltitude(102));
        Assert.IsFalse(value.IsAltitude(102.01));
        Assert.IsTrue(new Geolocation(new Angle(10), new Angle(20)).IsAltitude(1000));
    }

    [TestMethod]
    public void JsonRoundTripPreservesCanonicalCoordinatesAndOptionalFields()
    {
        const string input = "{\"latitude\":100.5,\"longitude\":270.25,\"altitude\":10,\"deviation\":2,\"altitudeDeviation\":3,\"desc\":\"place\"}";
        var value = JsonSerializer.Deserialize<Geolocation>(input);
        var model = JsonSerializer.Deserialize<Geolocation.Model>(input);
        Assert.AreEqual(79.5, value.Latitude.Degrees);
        Assert.AreEqual(-89.75, value.Longitude.Degrees);
        Assert.AreEqual(10, value.Altitude);
        Assert.AreEqual(2, value.RadiusDeviation);
        Assert.AreEqual(3, value.AltitudeDeviation);
        Assert.AreEqual("place", value.Description);
        Assert.IsTrue(value.Equals(model));
        Assert.AreEqual(value, JsonSerializer.Deserialize<Geolocation>(JsonSerializer.Serialize(value)));
        Assert.AreEqual(model, JsonSerializer.Deserialize<Geolocation.Model>(JsonSerializer.Serialize(model)));
        Assert.AreEqual(value, JsonSerializer.Deserialize<Geolocation>(JsonSerializer.Serialize(model)));
        model.Latitude.Degrees = 100;
        model.Longitude.Degrees = 270;
        Assert.AreEqual(80, model.Latitude.Degrees);
        Assert.AreEqual(-90, model.Longitude.Degrees);
        Assert.AreSame(Angle.LatitudeBoundary, model.Latitude.Boundary);
        Assert.AreSame(Angle.LongitudeBoundary, model.Longitude.Boundary);
        var noAltitude = JsonSerializer.Deserialize<Geolocation>("{\"latitude\":1,\"longitude\":2,\"altitudeDeviation\":3}");
        Assert.IsNull(noAltitude.Altitude);
        Assert.AreEqual(3, noAltitude.AltitudeDeviation);
        Assert.IsNull(JsonSerializer.Deserialize<Geolocation.Model>("null"));
        Assert.ThrowsExactly<JsonException>(() => JsonSerializer.Deserialize<Geolocation>("[]"));
        Assert.ThrowsExactly<JsonException>(() => JsonSerializer.Deserialize<Geolocation>("{\"latitude\":1}"));
        Assert.ThrowsExactly<JsonException>(() => JsonSerializer.Deserialize<Geolocation.Model>("{\"longitude\":2}"));
    }

    [TestMethod]
    public void InRangeCoordinatesRetainSmallAngleComponents()
    {
        var precise = new Angle(10, 0, 0.000000000001f);
        var latitude = new Angle.Model(10, 0, 0.000000000001f);
        var value = new Geolocation(precise, new Angle(0));
        var model = new Geolocation.Model(latitude, new Angle.Model());
        Assert.AreEqual(precise, value.Latitude);
        Assert.AreEqual(latitude.Arcsecond, model.Latitude.Arcsecond);
        Assert.IsTrue(model.Equals(value));
        Assert.AreEqual(model.GetHashCode(), value.GetHashCode());
    }
}
