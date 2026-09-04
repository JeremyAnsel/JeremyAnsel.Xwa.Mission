# JeremyAnsel.Xwa.Mission

[![Build status](https://ci.appveyor.com/api/projects/status/ktblh53w07bajtat/branch/main?svg=true)](https://ci.appveyor.com/project/JeremyAnsel/jeremyansel-xwa-mission/branch/main)

[![NuGet Version](https://img.shields.io/nuget/v/JeremyAnsel.Xwa.Mission)](https://www.nuget.org/packages/JeremyAnsel.Xwa.Mission)

JeremyAnsel.Xwa.Mission is a .Net library to handle X-Wing Alliance's TIE mission files.

Description     | Value
----------------|----------------
Documentation   | http://jeremyansel.github.io/JeremyAnsel.Xwa.Mission
Source code     | https://github.com/JeremyAnsel/JeremyAnsel.Xwa.Mission
Nuget           | https://www.nuget.org/packages/JeremyAnsel.Xwa.Mission
Build           | https://ci.appveyor.com/project/JeremyAnsel/jeremyansel-xwa-mission/branch/main

# Usage

```csharp
TieFile mission = TieFile.FromFile(fileName);
```
