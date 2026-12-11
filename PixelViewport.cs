using System.Numerics;
using Raylib_cs;

namespace RaylibGameFramework.TwoD;

// Render a fixed-size world through a point-filtered target.
public sealed class PixelViewport : IDisposable
{
    private RenderTexture2D _target;

    public int WorldWidth { get; }
    public int WorldHeight { get; }
    public Color ClearColor { get; set; } = Color.Black;
    public int Width { get; private set; }
    public int Height { get; private set; }
    public float Scale { get; private set; }
    public float WorldZoom => Width / (float)WorldWidth;

    public PixelViewport(int width, int height, int worldWidth = 320, int worldHeight = 180)
    {
        if (worldWidth <= 0) throw new ArgumentOutOfRangeException(nameof(worldWidth));
        if (worldHeight <= 0) throw new ArgumentOutOfRangeException(nameof(worldHeight));
        WorldWidth = worldWidth;
        WorldHeight = worldHeight;
        Resize(width, height);
    }

    public void Resize(int width, int height)
    {
        if (width <= 0 || height <= 0 || (long)width * WorldHeight != (long)height * WorldWidth)
            throw new ArgumentOutOfRangeException(nameof(width), "Render resolution must be positive and match the world aspect ratio.");
        if (Width == width && Height == height) return;
        RenderTexture2D replacement = Raylib.LoadRenderTexture(width, height);
        if (replacement.Id == 0)
            throw new InvalidOperationException($"Could not create {width}x{height} render target.");
        Raylib.SetTextureFilter(replacement.Texture, TextureFilter.Point);
        if (_target.Id != 0)
            Raylib.UnloadRenderTexture(_target);
        _target = replacement;
        Width = width;
        Height = height;
    }

    public void Draw(Action drawScene, float cameraTop = 0f,
        float? cameraViewHeight = null)
    {
        ArgumentNullException.ThrowIfNull(drawScene);
        float viewHeight = cameraViewHeight ?? WorldHeight;
        if (!float.IsFinite(viewHeight) || viewHeight < WorldHeight)
            throw new ArgumentOutOfRangeException(nameof(cameraViewHeight));
        Raylib.BeginTextureMode(_target);
        try
        {
            Raylib.ClearBackground(ClearColor);
            Raylib.BeginMode2D(new Camera2D
            {
                Offset = new Vector2(Width / 2f, 0f),
                Target = new Vector2(WorldWidth / 2f, cameraTop),
                Rotation = 0,
                Zoom = WorldZoom * WorldHeight / viewHeight
            });
            try
            {
                drawScene();
            }
            finally
            {
                Raylib.EndMode2D();
            }
        }
        finally
        {
            Raylib.EndTextureMode();
        }

        int screenWidth = Raylib.GetScreenWidth();
        int screenHeight = Raylib.GetScreenHeight();
        Scale = MathF.Min(screenWidth / (float)Width, screenHeight / (float)Height);
        var destination = new Rectangle(
            (screenWidth - Width * Scale) / 2f,
            (screenHeight - Height * Scale) / 2f,
            Width * Scale,
            Height * Scale);
        Raylib.DrawTexturePro(_target.Texture,
            new Rectangle(0, 0, Width, -Height),
            destination, Vector2.Zero, 0, Color.White);
    }

    public void Dispose()
    {
        if (_target.Id != 0)
        {
            Raylib.UnloadRenderTexture(_target);
            _target = default;
        }
    }
}
