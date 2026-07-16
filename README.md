# Units.Temperature Demo – Temperature conversion, made fluent

> _"Because explaining Fahrenheit's 459.67 offset to a class is easier when the code proves it."_

[![NuGet Version](https://img.shields.io/nuget/v/MarcusMedina.Units.Temperature.svg?label=NuGet%20Version&color=blue)](https://www.nuget.org/packages/MarcusMedina.Units.Temperature)
[![NuGet Downloads](https://img.shields.io/nuget/dt/MarcusMedina.Units.Temperature.svg?label=Downloads&color=brightgreen)](https://www.nuget.org/packages/MarcusMedina.Units.Temperature)
[![.NET Target](https://img.shields.io/badge/.NET-10.0-blueviolet?logo=dotnet)](https://dotnet.microsoft.com/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

---

## About the Demo

Shows fluent temperature conversion across metric (Celsius, Kelvin), US customary (Fahrenheit, Rankine), and historical (Réaumur, Delisle, Newton, Rømer) scales.

**Known quirk:** unlike `Units.Area`/`Units.Volume`/`Units.Weight`, `Temperature` inherits a generic `operator +` that adds the underlying Kelvin values directly. That's correct for extensive quantities (2 m² + 3 m² = 5 m²) but meaningless for an affine scale — `100°C + 10°C` does **not** equal `110°C`. Comparisons (`<`, `>`) are still valid since Kelvin ordering matches temperature ordering. This demo deliberately skips the `+` operator for that reason.

---

## Quick Start

```bash
dotnet new console -n UnitsTemperatureDemo
cd UnitsTemperatureDemo
dotnet add package MarcusMedina.Units.Temperature
```

Copy `Program.cs` and run `dotnet run`.

---

## Under the Hood

| Feature   | Implementation                                                                  |
|-----------|---------------------------------------------------------------------------------|
| Framework | .NET 10.0                                                                       |
| Library   | [MarcusMedina.Units.Temperature v0.1.0](https://www.nuget.org/packages/MarcusMedina.Units.Temperature) |
| License   | MIT © Marcus Ackre Medina                                                       |
