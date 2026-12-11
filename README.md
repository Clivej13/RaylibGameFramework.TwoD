# RaylibGameFramework.TwoD

Reusable 2D helpers extracted from Raylib Pixel Football. Targets .NET 9 and Raylib-cs 8.0.0.

The library provides:

- `CircleCollision`: swept circle movement, sliding, and clearance checks.
- `CircleSteering`: local waypoints around circular obstacles.
- `PixelViewport`: a point-filtered render target for a fixed-size 2D world.
- `SpriteSheetLayout`, `SpriteSheet`, `ColorSwap`, and `SpritePlayback`: sprite strip layout, palette variants, drawing, and per-entity animation timing.

Reference `RaylibGameFramework.TwoD.csproj` from another project or pack it with `dotnet pack -c Release`. The namespace is `RaylibGameFramework.TwoD`.

```csharp
using RaylibGameFramework.TwoD;

var layout = new SpriteSheetLayout(16, 8, 7, 4);
var playback = new SpritePlayback(layout, framesPerSecond: 12f);
playback.Play(animationIndex: 0, loop: true);
playback.Update(deltaTime);
```

Create and dispose `PixelViewport` and `SpriteSheet` while a Raylib window and graphics context are active. `PixelViewport` defaults to a 320x180 world; pass `worldWidth` and `worldHeight` for other aspect ratios. Its render size must match the world aspect ratio. Set `ClearColor` before drawing if needed. `SpriteSheet` resolves its image path relative to the consuming application's base directory.

Run the headless consumer tests with `dotnet test Tests/TwoD.Tests.csproj -c Release`.
