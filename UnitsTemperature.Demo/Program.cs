using MarcusMedina.Units.Temperature.Metric;
using MarcusMedina.Units.Temperature.US;
using MarcusMedina.Units.Temperature.Historical;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("MarcusMedina.Units.Temperature: strongly typed temperature unit conversion for .NET.");
Console.WriteLine("This demo shows conversion across metric, US customary and historical scales.");
Console.WriteLine();
Divider("Units.Temperature Demo – Temperature conversion, made fluent");

Divider("Metric & US");
var boiling = 100.DegreesCelsius();
Console.WriteLine($"100 °C                  : {boiling}");
Console.WriteLine($"-> Fahrenheit           : {boiling.ToFahrenheit()}");
Console.WriteLine($"32 °F -> Celsius        : {32.DegreesFahrenheit().ToCelsius()}");

Divider("Historical scales");
Console.WriteLine($"80 °Ré -> Celsius       : {80.DegreesReaumur().ToCelsius()}");
Console.WriteLine($"0 °N -> Celsius         : {0.DegreesNewton().ToCelsius()}");
Console.WriteLine($"0 °De -> Celsius        : {0.DegreesDelisle().ToCelsius()}");

Divider("Comparisons");
Console.WriteLine($"boiling > 32°F          : {boiling > 32.DegreesFahrenheit()}");

// Note: unlike Area/Volume/Weight, Temperature does NOT support meaningful "+"
// between two absolute values — 100°C + 10°C is not "110°C", since Kelvin sums
// don't compose that way for an affine scale. The package inherits a generic
// operator+ from the same struct pattern as the other Units.* packages, but for
// Temperature it produces a number with no physical meaning. Worth a fix upstream.

Divider("DEMO COMPLETE – Temperature math has never been this fluent!");

void Divider(string title)
{
    Console.WriteLine("\n=============================================");
    Console.WriteLine(" " + title);
    Console.WriteLine("=============================================\n");
}
