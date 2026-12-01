# Geography

<!-- Start -->

This library contains a lot of models for geography.

```csharp
using Trivial.Geography;
```

## Geolocation

`Geolocation` stores `Angle` coordinates; `Geolocation.Model` exposes mutable
`Angle.Model` coordinates. Latitude is normalized by reflection into [-90, 90]
and longitude into the signed interval (-180, 180], so 270° becomes -90°.
The model copies its constructor arguments and retains those coordinate boundaries
when they are subsequently edited. Null coordinate arguments are not accepted.

```csharp
using Trivial.Maths;

var latitude = new Angle(-12.5);
var longitude = new Angle(270);
var location = new Geolocation(latitude, longitude, 100, "summit");
var model = new Geolocation.Model(new Angle.Model(-12.5), new Angle.Model(270));
```

JSON represents `latitude` and `longitude` as numbers in degrees, with optional
`altitude`, `deviation`, `altitudeDeviation`, and `desc` properties. Coordinates
are normalized on input. Non-generic JSON uses double-precision degree values, so
angle components finer than a double can represent are not preserved in a round trip.

On modern .NET targets, `Geolocation<T>` and `Geolocation<T>.Model` use
`Angle<T>` and `Angle<T>.Model` coordinates, and `T` for altitude and deviations.
`T` must be a value type implementing `IFloatingPoint<T>`, such as `decimal`,
`double`, `float`, or `Half`. They use the same coordinate boundaries, comparison
semantics and JSON property names as `Geolocation`; descriptions do not participate
in equality. Model constructor coordinates are copied, not shared.

```csharp
var location = new Geolocation<decimal>(
    new Angle<decimal>(-12.5m), new Angle<decimal>(270m), 100m, "summit");
var model = new Geolocation<decimal>.Model(
    new Angle<decimal>.Model(-12.5m), new Angle<decimal>.Model(270m));
```

Generic JSON writes numeric values in the precision of `T`, without conversion
through `double`. It stores total degrees rather than separate angle components;
components too fine to affect the total in `T` cannot survive a JSON round trip.
Non-finite measurements cannot be represented in JSON.
