using System;
using Raylib_cs;

namespace Snake.Audio;

public sealed class AudioManager : IDisposable
{
    private const int EatPitchSteps = 8;

    private readonly Sound _turnSound;
    private readonly Sound[] _eatSounds;
    private readonly Sound _gameOverSound;

    private float _masterVolume = 0.75f;
    private bool _muted;
    private bool _disposed;

    public float MasterVolume
    {
        get => _masterVolume;
        set
        {
            _masterVolume = Math.Clamp(value, 0f, 1f);
            ApplyVolume();
        }
    }

    public bool IsMuted
    {
        get => _muted;
        set
        {
            _muted = value;
            ApplyVolume();
        }
    }

    public AudioManager()
    {
        var synth = new SoundSynth();

        _turnSound = synth.CreateTurnSound();
        _gameOverSound = synth.CreateGameOverSound();

        _eatSounds = new Sound[EatPitchSteps];
        for (int i = 0; i < EatPitchSteps; i++)
        {
            float mult = 1.0f + i * 0.06f;
            _eatSounds[i] = synth.CreateEatSound(mult);
        }

        ApplyVolume();
    }

    public void ToggleMute() => IsMuted = !IsMuted;

    public void PlayTurn()
    {
        if (_disposed || !Raylib.IsAudioDeviceReady()) return;
        Raylib.PlaySound(_turnSound);
    }

    public void PlayEat(int streak = 0)
    {
        if (_disposed || !Raylib.IsAudioDeviceReady()) return;
        int idx = Math.Clamp(streak, 0, _eatSounds.Length - 1);
        Raylib.PlaySound(_eatSounds[idx]);
    }

    public void PlayGameOver()
    {
        if (_disposed || !Raylib.IsAudioDeviceReady()) return;
        Raylib.PlaySound(_gameOverSound);
    }

    private void ApplyVolume()
    {
        if (!Raylib.IsAudioDeviceReady()) return;
        float effective = _muted ? 0f : _masterVolume;
        Raylib.SetMasterVolume(effective);
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        if (!Raylib.IsAudioDeviceReady()) return;

        Raylib.UnloadSound(_turnSound);
        Raylib.UnloadSound(_gameOverSound);

        for (int i = 0; i < _eatSounds.Length; i++)
        {
            Raylib.UnloadSound(_eatSounds[i]);
        }
    }
}