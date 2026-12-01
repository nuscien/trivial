#if !NETFRAMEWORK
using System;
using System.Globalization;
using System.Text.Json;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Trivial.Maths;

namespace Trivial.Geography;

[TestClass]
public class GenericGeolocationTest
{
    [TestMethod]
    public void ConstructorsForwardOptionalValuesAndNormalizeCoordinates()
    {
        var latitude = new Angle<decimal>(100.25m);
        var longitude = new Angle<decimal>(270.5m);
        var plain = new Geolocation<decimal>(latitude, longitude);
        Assert.AreEqual(79.75m, plain.Latitude.Degrees);
        Assert.AreEqual(-89.5m, plain.Longitude.Degrees);
        Assert.IsNull(plain.Altitude);
        Assert.IsNull(plain.RadiusDeviation);
        Assert.IsNull(plain.AltitudeDeviation);
        Assert.IsNull(plain.Description);

        var described = new Geolocation<decimal>(latitude, longitude, "place", 0.125m);
        Assert.AreEqual("place", described.Description);
        Assert.AreEqual(0.125m, described.RadiusDeviation);
        Assert.IsNull(described.Altitude);
        Assert.IsNull(described.AltitudeDeviation);
        var withAltitude = new Geolocation<decimal>(latitude, longitude, 123.5m, 2.25m, 0.75m);
        var full = new Geolocation<decimal>(latitude, longitude, 123.5m, "place", 2.25m, 0.75m);
        Assert.AreEqual(123.5m, withAltitude.Altitude);
        Assert.AreEqual(2.25m, withAltitude.RadiusDeviation);
        Assert.AreEqual(0.75m, withAltitude.AltitudeDeviation);
        Assert.IsNull(withAltitude.Description);
        Assert.IsTrue(withAltitude.Equals(full));
        Assert.AreEqual("place", full.Description);
        var altitudeOnly = new Geolocation<decimal>(latitude, longitude, 123.5m);
        Assert.IsNull(altitudeOnly.RadiusDeviation);
        Assert.IsNull(altitudeOnly.AltitudeDeviation);
        var explicitNulls = new Geolocation<decimal>(latitude, longitude, 123.5m, null, null, null);
        Assert.AreEqual(altitudeOnly, explicitNulls);
    }

    [TestMethod]
    public void DecimalBoundariesBounceAndLongitudeHasOneAntimeridian()
    {
        var cases = new (decimal input, decimal latitude, decimal longitude)[]
        {
            (-450m, -90m, -90m), (-360m, 0m, 0m), (-270m, 90m, 90m),
            (-180m, 0m, 180m), (-100.125m, -79.875m, -100.125m),
            (-90m, -90m, -90m), (0m, 0m, 0m), (90m, 90m, 90m),
            (100.125m, 79.875m, 100.125m), (180m, 0m, 180m),
            (270m, -90m, -90m), (360m, 0m, 0m), (450m, 90m, 90m)
        };
        foreach (var (input, expectedLatitude, expectedLongitude) in cases)
        {
            var value = new Geolocation<decimal>(new Angle<decimal>(input), new Angle<decimal>(input));
            var model = new Geolocation<decimal>.Model(new Angle<decimal>.Model(input), new Angle<decimal>.Model(input));
            Assert.AreEqual(expectedLatitude, value.Latitude.Degrees, $"Latitude: {input}");
            Assert.AreEqual(expectedLongitude, value.Longitude.Degrees, $"Longitude: {input}");
            Assert.AreEqual(expectedLatitude, model.Latitude.Degrees, $"Model latitude: {input}");
            Assert.AreEqual(expectedLongitude, model.Longitude.Degrees, $"Model longitude: {input}");
            Assert.IsTrue(value.Equals(model), $"Input: {input}");
        }

        var west = new Geolocation<decimal>(new Angle<decimal>(0), new Angle<decimal>(-180));
        var east = new Geolocation<decimal>(new Angle<decimal>(0), new Angle<decimal>(180));
        Assert.AreEqual(west, east);
        Assert.AreEqual(west.GetHashCode(), east.GetHashCode());
        var justOver = new Geolocation<decimal>(new Angle<decimal>(90.00000000000000000000000001m), new Angle<decimal>(180.00000000000000000000000001m));
        Assert.AreEqual(89.99999999999999999999999999m, justOver.Latitude.Degrees);
        Assert.AreEqual(-179.99999999999999999999999999m, justOver.Longitude.Degrees);
    }

    [TestMethod]
    public void ModelCopiesCoordinatesBindsBoundariesAndRejectsNull()
    {
        var latitude = new Angle<decimal>.Model(100.25m);
        var longitude = new Angle<decimal>.Model(270.5m);
        var model = new Geolocation<decimal>.Model(latitude, longitude, 100m, "place");
        Assert.AreNotSame(latitude, model.Latitude);
        Assert.AreNotSame(longitude, model.Longitude);
        Assert.AreSame(Angle.LatitudeBoundary, model.Latitude.Boundary);
        Assert.AreSame(Angle.LongitudeBoundary, model.Longitude.Boundary);
        Assert.AreEqual(79.75m, model.Latitude.Degrees);
        Assert.AreEqual(-89.5m, model.Longitude.Degrees);
        Assert.AreEqual(100m, model.Altitude);
        Assert.AreEqual("place", model.Description);
        latitude.Degrees = 10m;
        longitude.Degrees = 20m;
        Assert.AreEqual(79.75m, model.Latitude.Degrees);
        Assert.AreEqual(-89.5m, model.Longitude.Degrees);
        model.Latitude.Degrees = -100m;
        model.Longitude.Degrees = -180m;
        Assert.AreEqual(-80m, model.Latitude.Degrees);
        Assert.AreEqual(180m, model.Longitude.Degrees);
        Assert.AreEqual(10m, latitude.Degrees);
        Assert.AreEqual(20m, longitude.Degrees);
        var described = new Geolocation<decimal>.Model(latitude, longitude, "description");
        Assert.AreEqual("description", described.Description);
        Assert.IsNull(described.Altitude);
        Assert.ThrowsExactly<ArgumentNullException>(() => new Geolocation<decimal>.Model(null, longitude));
        Assert.ThrowsExactly<ArgumentNullException>(() => new Geolocation<decimal>.Model(latitude, null));
        Assert.ThrowsExactly<ArgumentNullException>(() => new Geolocation<decimal>.Model(null, longitude, 1m));
        Assert.ThrowsExactly<ArgumentNullException>(() => new Geolocation<decimal>.Model(latitude, null, 1m));
    }

    [TestMethod]
    public void InRangeCoordinatesPreserveTinyAngleComponents()
    {
        const decimal tiny = 0.0000000000000000000000000001m;
        var latitude = new Angle<decimal>(10, 0, tiny);
        var longitude = new Angle<decimal>(-20, 0, tiny);
        var value = new Geolocation<decimal>(latitude, longitude);
        var model = new Geolocation<decimal>.Model(new Angle<decimal>.Model(10, 0, tiny), new Angle<decimal>.Model(-20, 0, tiny));
        Assert.AreEqual(tiny, value.Latitude.Arcsecond);
        Assert.AreEqual(tiny, value.Longitude.Arcsecond);
        Assert.AreEqual(tiny, model.Latitude.Arcsecond);
        Assert.AreEqual(tiny, model.Longitude.Arcsecond);
        Assert.IsTrue(value.Equals(model));
        Assert.AreEqual(value.GetHashCode(), model.GetHashCode());
        var negativeTiny = new Angle<double>(0, 0, -double.Epsilon);
        var tinyLocation = new Geolocation<double>(negativeTiny, negativeTiny);
        var tinyModel = new Geolocation<double>.Model(new Angle<double>.Model(0, 0, -double.Epsilon), new Angle<double>.Model(0, 0, -double.Epsilon));
        Assert.AreEqual(double.Epsilon, tinyLocation.Latitude.Arcsecond);
        Assert.AreEqual(double.Epsilon, tinyModel.Longitude.Arcsecond);
        Assert.IsTrue(tinyLocation.Latitude.IsNegative);
        Assert.IsTrue(tinyModel.Longitude.IsNegative);
    }

    [TestMethod]
    public void EqualityOperatorsAndHashIncludeCoordinatesAndDeviationsButNotDescription()
    {
        var latitude = new Angle<decimal>(12.5m);
        var longitude = new Angle<decimal>(-20.25m);
        var value = new Geolocation<decimal>(latitude, longitude, 100m, "one", 5m, 10m);
        var same = new Geolocation<decimal>(latitude, longitude, 100m, "two", 5m, 10m);
        var model = new Geolocation<decimal>.Model(new Angle<decimal>.Model(12.5m), new Angle<decimal>.Model(-20.25m), 100m, "other") { RadiusDeviation = 5m, AltitudeDeviation = 10m };
        var otherModel = new Geolocation<decimal>.Model(new Angle<decimal>.Model(12.5m), new Angle<decimal>.Model(-20.25m), 100m) { RadiusDeviation = 5m, AltitudeDeviation = 10m };
        Assert.IsTrue(value == same);
        Assert.IsFalse(value != same);
        Assert.IsTrue(value == model);
        Assert.IsTrue(model == value);
        Assert.IsTrue(model == otherModel);
        Assert.IsFalse(model != otherModel);
        Assert.IsTrue(value.Equals((object)model));
        Assert.IsTrue(model.Equals((object)value));
        Assert.AreEqual(value.GetHashCode(), same.GetHashCode());
        Assert.AreEqual(value.GetHashCode(), model.GetHashCode());
        Assert.AreEqual(model.GetHashCode(), otherModel.GetHashCode());
        var different = new[]
        {
            new Geolocation<decimal>(new Angle<decimal>(13m), longitude, 100m, "one", 5m, 10m),
            new Geolocation<decimal>(latitude, new Angle<decimal>(-21m), 100m, "one", 5m, 10m),
            new Geolocation<decimal>(latitude, longitude, 101m, "one", 5m, 10m),
            new Geolocation<decimal>(latitude, longitude, 100m, "one", null, 10m),
            new Geolocation<decimal>(latitude, longitude, 100m, "one", 5m, null)
        };
        foreach (var item in different)
        {
            Assert.IsTrue(value != item);
            Assert.IsFalse(value == item);
            Assert.IsTrue(model != item);
            Assert.IsTrue(item != model);
        }
        Geolocation<decimal>.Model missing = null;
        Assert.IsFalse(value.Equals(missing));
        Assert.IsFalse(model.Equals(missing));
        Assert.IsFalse(value.Equals((object)null));
        Assert.IsFalse(model.Equals((object)"not a location"));
        Assert.IsTrue(missing == (Geolocation<decimal>.Model)null);
        Assert.IsFalse(missing != (Geolocation<decimal>.Model)null);
        Assert.IsFalse(value == missing);
        Assert.IsFalse(missing == value);
        Assert.IsTrue(value != missing);
        Assert.IsTrue(missing != value);
        Assert.IsFalse(model == missing);
        Assert.IsTrue(model != missing);
        var culture = CultureInfo.CurrentCulture;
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
            CultureInfo.CurrentCulture = culture;
        }
    }

    [TestMethod]
    public void DefaultsAndAltitudeRangesMatchValueAndModel()
    {
        var value = default(Geolocation<decimal>);
        var model = new Geolocation<decimal>.Model();
        Assert.AreEqual(0m, value.Latitude.Degrees);
        Assert.AreEqual(0m, value.Longitude.Degrees);
        Assert.AreEqual(0m, model.Latitude.Degrees);
        Assert.AreEqual(0m, model.Longitude.Degrees);
        Assert.AreSame(Angle.LatitudeBoundary, model.Latitude.Boundary);
        Assert.AreSame(Angle.LongitudeBoundary, model.Longitude.Boundary);
        Assert.IsNull(value.Altitude);
        Assert.IsNull(value.RadiusDeviation);
        Assert.IsNull(value.AltitudeDeviation);
        Assert.IsNull(value.Description);
        Assert.IsNull(model.Altitude);
        Assert.IsNull(model.RadiusDeviation);
        Assert.IsNull(model.AltitudeDeviation);
        Assert.IsNull(model.Description);
        Assert.IsTrue(value.Equals(model));
        Assert.IsTrue(value.IsAltitude(-1000m));
        Assert.IsTrue(model.IsAltitude(1000m));
        model.Altitude = 100m;
        Assert.IsTrue(model.IsAltitude(100m));
        Assert.IsFalse(model.IsAltitude(100.001m));
        foreach (var deviation in new[] { -2m, 2m })
        {
            model.AltitudeDeviation = deviation;
            var ranged = new Geolocation<decimal>(new Angle<decimal>(0), new Angle<decimal>(0), 100m, null, null, deviation);
            foreach (var altitude in new[] { 98m, 100m, 102m })
            {
                Assert.IsTrue(model.IsAltitude(altitude));
                Assert.IsTrue(ranged.IsAltitude(altitude));
            }
            Assert.IsFalse(model.IsAltitude(97.999m));
            Assert.IsFalse(ranged.IsAltitude(102.001m));
        }
        model.AltitudeDeviation = 0m;
        Assert.IsTrue(model.IsAltitude(100m));
        Assert.IsFalse(model.IsAltitude(100.001m));
    }

    [TestMethod]
    public void DecimalJsonUsesNumbersAndRoundTripsWithoutDoublePrecisionLoss()
    {
        const string input = "{\"latitude\":12.123456789012345678901234567,\"longitude\":-179.12345678901234567890123456,\"altitude\":123.12345678901234567890123456,\"deviation\":0.0000000000000000000000000001,\"altitudeDeviation\":0.1234567890123456789012345678,\"desc\":\"place\"}";
        var value = JsonSerializer.Deserialize<Geolocation<decimal>>(input);
        var model = JsonSerializer.Deserialize<Geolocation<decimal>.Model>(input);
        Assert.AreEqual(12.123456789012345678901234567m, value.Latitude.Degrees);
        Assert.AreEqual(-179.12345678901234567890123456m, value.Longitude.Degrees);
        Assert.AreEqual(123.12345678901234567890123456m, value.Altitude);
        Assert.AreEqual(0.0000000000000000000000000001m, value.RadiusDeviation);
        Assert.AreEqual(0.1234567890123456789012345678m, value.AltitudeDeviation);
        Assert.AreEqual("place", value.Description);
        Assert.IsTrue(value.Equals(model));
        foreach (var json in new[] { JsonSerializer.Serialize(value), JsonSerializer.Serialize(model) })
        {
            using var document = JsonDocument.Parse(json);
            var root = document.RootElement;
            Assert.AreEqual(JsonValueKind.Number, root.GetProperty("latitude").ValueKind);
            Assert.AreEqual(12.123456789012345678901234567m, root.GetProperty("latitude").GetDecimal());
            Assert.AreEqual(-179.12345678901234567890123456m, root.GetProperty("longitude").GetDecimal());
            Assert.AreEqual(123.12345678901234567890123456m, root.GetProperty("altitude").GetDecimal());
            Assert.AreEqual(0.0000000000000000000000000001m, root.GetProperty("deviation").GetDecimal());
            Assert.AreEqual(0.1234567890123456789012345678m, root.GetProperty("altitudeDeviation").GetDecimal());
            Assert.AreEqual("place", root.GetProperty("desc").GetString());
            Assert.AreEqual(value, JsonSerializer.Deserialize<Geolocation<decimal>>(json));
            Assert.IsTrue(value.Equals(JsonSerializer.Deserialize<Geolocation<decimal>.Model>(json)));
        }
        model.Latitude.Degrees = 100m;
        model.Longitude.Degrees = 270m;
        Assert.AreEqual(80m, model.Latitude.Degrees);
        Assert.AreEqual(-90m, model.Longitude.Degrees);
    }

    [TestMethod]
    public void JsonMissingFieldsNullsAndInvalidCoordinateTypes()
    {
        const string minimal = "{\"latitude\":1,\"longitude\":2}";
        var value = JsonSerializer.Deserialize<Geolocation<decimal>>(minimal);
        var model = JsonSerializer.Deserialize<Geolocation<decimal>.Model>(minimal);
        Assert.IsNull(value.Altitude);
        Assert.IsNull(value.RadiusDeviation);
        Assert.IsNull(value.AltitudeDeviation);
        Assert.IsNull(value.Description);
        Assert.IsTrue(value.Equals(model));
        const string unbounded = "{\"latitude\":100.5,\"longitude\":-180,\"altitudeDeviation\":3}";
        var normalized = JsonSerializer.Deserialize<Geolocation<decimal>>(unbounded);
        var normalizedModel = JsonSerializer.Deserialize<Geolocation<decimal>.Model>(unbounded);
        Assert.AreEqual(79.5m, normalized.Latitude.Degrees);
        Assert.AreEqual(180m, normalized.Longitude.Degrees);
        Assert.IsNull(normalized.Altitude);
        Assert.AreEqual(3m, normalized.AltitudeDeviation);
        Assert.IsTrue(normalized.Equals(normalizedModel));
        Assert.AreSame(Angle.LatitudeBoundary, normalizedModel.Latitude.Boundary);
        Assert.AreSame(Angle.LongitudeBoundary, normalizedModel.Longitude.Boundary);
        using (var document = JsonDocument.Parse(JsonSerializer.Serialize(value)))
        {
            Assert.IsFalse(document.RootElement.TryGetProperty("altitude", out _));
            Assert.IsFalse(document.RootElement.TryGetProperty("deviation", out _));
            Assert.IsFalse(document.RootElement.TryGetProperty("altitudeDeviation", out _));
            Assert.IsFalse(document.RootElement.TryGetProperty("desc", out _));
        }
        var nulls = JsonSerializer.Deserialize<Geolocation<decimal>>("{\"latitude\":1,\"longitude\":2,\"altitude\":null,\"deviation\":null,\"altitudeDeviation\":null,\"desc\":null}");
        Assert.AreEqual(value, nulls);
        Assert.IsNull(JsonSerializer.Deserialize<Geolocation<decimal>.Model>("null"));
        Assert.AreEqual("null", JsonSerializer.Serialize((Geolocation<decimal>.Model)null));
        var large = JsonSerializer.Deserialize<Geolocation<double>>("{\"latitude\":1e20,\"longitude\":1e20}");
        var largeModel = JsonSerializer.Deserialize<Geolocation<double>.Model>("{\"latitude\":1e20,\"longitude\":1e20}");
        Assert.AreEqual(new Angle<double>(1e20, Angle.LatitudeBoundary), large.Latitude);
        Assert.AreEqual(new Angle<double>(1e20, Angle.LongitudeBoundary), large.Longitude);
        Assert.IsTrue(large.Equals(largeModel));
        Assert.ThrowsExactly<JsonException>(() => JsonSerializer.Deserialize<Geolocation<double>>("{\"latitude\":1e999,\"longitude\":0}"));
        Assert.ThrowsExactly<JsonException>(() => JsonSerializer.Serialize(new Geolocation<double>(new Angle<double>(0), new Angle<double>(0), double.PositiveInfinity)));
        foreach (var json in new[] { "[]", "42", "{}", "{\"latitude\":1}", "{\"longitude\":2}", "{\"latitude\":null,\"longitude\":2}", "{\"latitude\":true,\"longitude\":2}", "{\"latitude\":1,\"longitude\":{}}" })
        {
            Assert.ThrowsExactly<JsonException>(() => JsonSerializer.Deserialize<Geolocation<decimal>>(json), json);
            Assert.ThrowsExactly<JsonException>(() => JsonSerializer.Deserialize<Geolocation<decimal>.Model>(json), json);
        }
    }

    [TestMethod]
    public void FloatDoubleAndHalfSupportNormalizationAndJsonRoundTrip()
    {
        var single = new Geolocation<float>(new Angle<float>(100.5f), new Angle<float>(270.25f), 12.5f, "float", 0.5f, 1.25f);
        Assert.AreEqual(79.5f, single.Latitude.Degrees);
        Assert.AreEqual(-89.75f, single.Longitude.Degrees);
        Assert.AreEqual(single, JsonSerializer.Deserialize<Geolocation<float>>(JsonSerializer.Serialize(single)));
        Assert.IsTrue(single.Equals(JsonSerializer.Deserialize<Geolocation<float>.Model>(JsonSerializer.Serialize(single))));
        Assert.IsNull(new Geolocation<float>(new Angle<float>(0), new Angle<float>(0), float.NaN).Altitude);
        Assert.IsNull(new Geolocation<float>.Model(new Angle<float>.Model(), new Angle<float>.Model(), float.NaN).Altitude);
        var doubleValue = new Geolocation<double>(new Angle<double>(-100.5), new Angle<double>(-180), 12.5, 0.5, 1.25);
        Assert.AreEqual(-79.5, doubleValue.Latitude.Degrees);
        Assert.AreEqual(180d, doubleValue.Longitude.Degrees);
        Assert.AreEqual(doubleValue, JsonSerializer.Deserialize<Geolocation<double>>(JsonSerializer.Serialize(doubleValue)));
        var half = new Geolocation<Half>(new Angle<Half>((Half)100.5f), new Angle<Half>((Half)270.25f), (Half)12.5f, "half", (Half)0.5f, (Half)1.25f);
        Assert.AreEqual((Half)79.5f, half.Latitude.Degrees);
        Assert.AreEqual((Half)(-89.75f), half.Longitude.Degrees);
        var halfJson = JsonSerializer.Serialize(half);
        Assert.AreEqual(half, JsonSerializer.Deserialize<Geolocation<Half>>(halfJson));
        Assert.IsTrue(half.Equals(JsonSerializer.Deserialize<Geolocation<Half>.Model>(halfJson)));
        Assert.IsNull(new Geolocation<Half>(new Angle<Half>(0), new Angle<Half>(0), Half.NaN).Altitude);
    }
}
#endif
