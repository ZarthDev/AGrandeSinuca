using UnityEngine;

/// <summary>Efeitos sonoros gerados por código na inicialização.</summary>
public class Sfx : MonoBehaviour
{
    public AudioClip clack, pocket, cue, cushion, power, miss, win, lose, blip, type;

    AudioSource src;
    int sr;
    float lastClack;

    delegate float Wave(float t, float len);

    void Awake()
    {
        sr = AudioSettings.outputSampleRate;
        src = gameObject.AddComponent<AudioSource>();
        src.spatialBlend = 0;

        clack = Make("clack", 0.05f, (t, l) => (Mathf.Sin(t * 2600 * 6.283f) * 0.7f + Noise() * 0.4f) * Mathf.Exp(-t * 90));
        pocket = Make("pocket", 0.25f, (t, l) => (Mathf.Sin(t * (140 - t * 200) * 6.283f) + Noise() * 0.3f) * Mathf.Exp(-t * 14));
        cue = Make("cue", 0.07f, (t, l) => (Mathf.Sin(t * 900 * 6.283f) * 0.6f + Noise() * 0.5f) * Mathf.Exp(-t * 70));
        cushion = Make("cushion", 0.06f, (t, l) => Mathf.Sin(t * 260 * 6.283f) * Mathf.Exp(-t * 50));
        power = Make("power", 0.32f, (t, l) => Square(t, Note(new[] { 72, 76, 79, 84 }, t, 0.08f)) * 0.35f * (1 - t / l));
        miss = Make("miss", 0.5f, (t, l) => Square(t, 330 - t * 300) * 0.3f * (1 - t / l));
        win = Make("win", 1.0f, (t, l) => Square(t, Note(new[] { 67, 72, 76, 79, 76, 79, 84 }, t, 0.12f)) * 0.3f * Mathf.Min(1, (l - t) * 4));
        lose = Make("lose", 1.0f, (t, l) => Square(t, Note(new[] { 67, 66, 65, 64 }, t, 0.22f) * (1 + 0.01f * Mathf.Sin(t * 40))) * 0.3f * Mathf.Min(1, (l - t) * 4));
        blip = Make("blip", 0.05f, (t, l) => Square(t, 880) * 0.25f * (1 - t / l));
        type = Make("type", 0.02f, (t, l) => Square(t, 1400) * 0.12f * (1 - t / l));
    }

    static uint seed = 12345;
    static float Noise()
    {
        seed ^= seed << 13; seed ^= seed >> 17; seed ^= seed << 5;
        return (seed & 0xFFFF) / 32768f - 1f;
    }

    static float Square(float t, float f) => Mathf.Repeat(t * f, 1f) < 0.5f ? 1f : -1f;

    static float Note(int[] notes, float t, float each)
    {
        int i = Mathf.Min((int)(t / each), notes.Length - 1);
        return 440f * Mathf.Pow(2f, (notes[i] - 69) / 12f);
    }

    AudioClip Make(string name, float len, Wave w)
    {
        int n = Mathf.CeilToInt(len * sr);
        var data = new float[n];
        for (int i = 0; i < n; i++) data[i] = w(i / (float)sr, len);
        var clip = AudioClip.Create(name, n, 1, sr, false);
        clip.SetData(data, 0);
        return clip;
    }

    public void Play(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return;
        if (clip == clack) // evita metralhadora de estalos quando várias bolas se tocam
        {
            if (Time.unscaledTime - lastClack < 0.03f) return;
            lastClack = Time.unscaledTime;
        }
        src.PlayOneShot(clip, Mathf.Clamp01(volume) * Options.SfxVolume);
    }
}
