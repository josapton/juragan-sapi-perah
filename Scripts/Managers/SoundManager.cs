using Godot;
using System;
using System.Collections.Generic;

/// <summary>
/// SoundManager — menghasilkan efek suara arcade secara prosedural (tanpa butuh file .wav eksternal).
/// Memberikan feedback audio untuk pickup, drop, selesai proses, peringatan gosong, uang masuk, dan upgrade.
/// </summary>
public partial class SoundManager : Node
{
    public static SoundManager Instance { get; private set; }

    private const int SampleRate = 22050;
    private readonly Dictionary<string, AudioStreamWav> _sounds = new();
    private AudioStreamPlayer _sfxPlayer;
    private AudioStreamPlayer _sfxPlayer2;

    public override void _Ready()
    {
        if (Instance != null && GodotObject.IsInstanceValid(Instance) && Instance != this)
        {
            QueueFree();
            return;
        }
        Instance = this;

        _sfxPlayer = new AudioStreamPlayer();
        _sfxPlayer.VolumeDb = -8f;
        AddChild(_sfxPlayer);

        _sfxPlayer2 = new AudioStreamPlayer();
        _sfxPlayer2.VolumeDb = -8f;
        AddChild(_sfxPlayer2);

        GenerateSounds();
    }

    public override void _ExitTree()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void GenerateSounds()
    {
        _sounds["pickup"] = CreateTone(new[] { (440f, 0.05f), (660f, 0.07f) }, 0.35f);
        _sounds["drop"] = CreateTone(new[] { (320f, 0.05f), (220f, 0.06f) }, 0.3f);
        _sounds["milk"] = CreateTone(new[] { (350f, 0.04f), (520f, 0.06f), (700f, 0.06f) }, 0.35f);
        _sounds["done"] = CreateTone(new[] { (587f, 0.08f), (880f, 0.14f) }, 0.4f);
        _sounds["warning"] = CreateTone(new[] { (780f, 0.07f), (0f, 0.05f), (780f, 0.07f) }, 0.35f);
        _sounds["burned"] = CreateTone(new[] { (180f, 0.15f), (130f, 0.2f) }, 0.45f);
        _sounds["cash"] = CreateTone(new[] { (987f, 0.07f), (1318f, 0.16f) }, 0.4f);
        _sounds["upgrade"] = CreateTone(new[] { (523f, 0.08f), (659f, 0.08f), (784f, 0.08f), (1046f, 0.18f) }, 0.45f);
    }

    public void Play(string soundName)
    {
        if (!_sounds.TryGetValue(soundName, out AudioStreamWav stream)) return;

        AudioStreamPlayer player = _sfxPlayer.Playing ? _sfxPlayer2 : _sfxPlayer;
        player.Stream = stream;
        player.Play();
    }

    private static AudioStreamWav CreateTone((float freq, float dur)[] notes, float volume)
    {
        var pcm = new List<byte>();

        foreach (var (freq, dur) in notes)
        {
            int sampleCount = Mathf.Max(1, (int)(SampleRate * dur));
            for (int i = 0; i < sampleCount; i++)
            {
                float t = (float)i / SampleRate;
                // Envelope fade-out agar tidak klik
                float env = 1f - ((float)i / sampleCount);
                float sample = freq > 0f
                    ? Mathf.Sin(2f * Mathf.Pi * freq * t) * volume * env
                    : 0f;

                short s16 = (short)Mathf.Clamp(sample * 32767f, -32767f, 32767f);
                pcm.Add((byte)(s16 & 0xFF));
                pcm.Add((byte)((s16 >> 8) & 0xFF));
            }
        }

        var wav = new AudioStreamWav();
        wav.Format = AudioStreamWav.FormatEnum.Format16Bits;
        wav.MixRate = SampleRate;
        wav.Stereo = false;
        wav.Data = pcm.ToArray();
        return wav;
    }
}
