using System;
using System.Numerics;
using Raylib_cs;

namespace Snake.Rendering;

public sealed class Shaders : IDisposable
{
    private const string FragmentShaderCode = """
        #version 330

        in vec2 fragTexCoord;
        in vec4 fragColor;

        uniform sampler2D texture0;
        uniform vec2 uResolution;
        uniform float uTime;

        out vec4 finalColor;

        void main()
        {
            vec2 uv = fragTexCoord;

            // Leggera curvatura CRT
            vec2 centered = uv * 2.0 - 1.0;
            vec2 offset = centered.yx / vec2(7.5, 7.5);
            vec2 warpedUv = uv + centered * offset * offset;

            if (warpedUv.x < 0.0 || warpedUv.x > 1.0 || warpedUv.y < 0.0 || warpedUv.y > 1.0)
            {
                finalColor = vec4(0.03, 0.04, 0.06, 1.0);
                return;
            }

            // Micro aberrazione cromatica ai bordi
            float distFromCenter = length(centered);
            float caStrength = 0.0014 * distFromCenter * distFromCenter;

            float r = texture(texture0, warpedUv + vec2(caStrength, 0.0)).r;
            float g = texture(texture0, warpedUv).g;
            float b = texture(texture0, warpedUv - vec2(caStrength, 0.0)).b;
            vec3 color = vec3(r, g, b);

            // Scanlines sottili
            float scanline = sin(warpedUv.y * uResolution.y * 1.5 + uTime * 2.0) * 0.035;
            color -= scanline;

            // Vignettatura morbida
            float vignette = smoothstep(1.35, 0.45, distFromCenter);
            color *= mix(0.78, 1.0, vignette);

            finalColor = vec4(color, 1.0) * fragColor;
        }
        """;

    private Shader _crtShader;
    private int _resolutionLoc;
    private int _timeLoc;

    private RenderTexture2D _target;
    private int _targetWidth;
    private int _targetHeight;
    private float _elapsed;
    private bool _disposed;

    public bool Enabled { get; set; } = true;

    public Shaders()
    {
        _crtShader = Raylib.LoadShaderFromMemory(null!, FragmentShaderCode);
        _resolutionLoc = Raylib.GetShaderLocation(_crtShader, "uResolution");
        _timeLoc = Raylib.GetShaderLocation(_crtShader, "uTime");

        EnsureRenderTarget(Raylib.GetScreenWidth(), Raylib.GetScreenHeight());
    }

    public void Update(float dt)
    {
        _elapsed += dt;
    }

    public void BeginScene()
    {
        if (!Enabled) return;

        int w = Raylib.GetScreenWidth();
        int h = Raylib.GetScreenHeight();
        EnsureRenderTarget(w, h);

        Raylib.BeginTextureMode(_target);
    }

    public void EndSceneAndPresent()
    {
        if (!Enabled) return;

        Raylib.EndTextureMode();

        Vector2 res = new(_targetWidth, _targetHeight);
        Raylib.SetShaderValue(_crtShader, _resolutionLoc, res, ShaderUniformDataType.Vec2);
        Raylib.SetShaderValue(_crtShader, _timeLoc, _elapsed, ShaderUniformDataType.Float);

        Raylib.BeginShaderMode(_crtShader);
        // RenderTexture in OpenGL ha l'asse Y invertito, quindi height negativo nella source rect
        Rectangle src = new(0, 0, _target.Texture.Width, -_target.Texture.Height);
        Rectangle dst = new(0, 0, _targetWidth, _targetHeight);
        Raylib.DrawTexturePro(_target.Texture, src, dst, Vector2.Zero, 0f, Color.White);
        Raylib.EndShaderMode();
    }

    private void EnsureRenderTarget(int width, int height)
    {
        width = Math.Max(1, width);
        height = Math.Max(1, height);

        if (_target.Id != 0 && _targetWidth == width && _targetHeight == height)
            return;

        if (_target.Id != 0)
        {
            Raylib.UnloadRenderTexture(_target);
        }

        _target = Raylib.LoadRenderTexture(width, height);
        Raylib.SetTextureFilter(_target.Texture, TextureFilter.Bilinear);
        _targetWidth = width;
        _targetHeight = height;
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        if (_target.Id != 0)
            Raylib.UnloadRenderTexture(_target);

        if (_crtShader.Id != 0)
            Raylib.UnloadShader(_crtShader);
    }
}