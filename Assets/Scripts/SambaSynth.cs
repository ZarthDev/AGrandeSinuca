using UnityEngine;

/// <summary>
/// Samba-soul sintetizado em tempo real (nada de arquivo de áudio):
/// surdo marcando o 2, tamborim no teleco-teco, pandeiro, cavaquinho em partido-alto,
/// baixo cheio de malandragem, cuíca no fim do ciclo e um assobio de melodia no menu.
/// Harmonia em ré menor com sétimas e nonas, no clima de samba-soul carioca.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class SambaSynth : MonoBehaviour
{
    const int MaxVoices = 48;
    const float Bpm = 100f;
    const float Swing = 0.14f;

    enum Kind { Bass, Pluck, Surdo, Shaker, Tamborim, Lead, Cuica }

    struct Voice
    {
        public bool on;
        public Kind kind;
        public float freq, phase, amp, env, decay, age, attack;
    }

    // Dm9 | G13 | Cmaj9 | A7(b9)
    static readonly int[][] Prog =
    {
        new[] { 38, 53, 57, 60, 64 },
        new[] { 43, 53, 59, 64, 69 },
        new[] { 36, 52, 55, 59, 62 },
        new[] { 45, 55, 58, 61, 64 },
    };

    static readonly bool[] SurdoHit = Steps("x...x...x...x...");
    static readonly bool[] TamborimHit = Steps("x.x..x.xx.x..x.x");
    static readonly bool[] CavacoHit = Steps("x..x..x.x.x..x..");
    static readonly bool[] LeadRhythm = Steps("x..x..x...x.x...");

    static bool[] Steps(string s)
    {
        var r = new bool[s.Length];
        for (int i = 0; i < s.Length; i++) r[i] = s[i] == 'x';
        return r;
    }

    readonly Voice[] voices = new Voice[MaxVoices];
    readonly int[] melody = new int[64];
    int sampleRate;
    long sampleIndex;
    int lastStep = -1;
    uint noise = 22222;
    float shakerHp;

    volatile float volume = 0.5f, targetVolume = 0.5f;
    volatile bool leadOn = true;

    public void SetMood(float vol, bool lead) { targetVolume = vol * 0.55f; leadOn = lead; }

    void Awake()
    {
        sampleRate = AudioSettings.outputSampleRate;
        BuildMelody();
        var src = GetComponent<AudioSource>();
        // clipe silencioso em loop só para manter o filtro de áudio rodando
        src.clip = AudioClip.Create("silencio", sampleRate, 1, sampleRate, false);
        src.loop = true;
        src.spatialBlend = 0;
        src.Play();
    }

    void BuildMelody()
    {
        var rng = new System.Random(1958);
        int[] scale = { 62, 64, 65, 67, 69, 72, 74, 76, 77 };
        int prev = 4;
        for (int i = 0; i < 64; i++)
        {
            if (!LeadRhythm[i % 16] || (i % 32 > 26)) { melody[i] = -1; continue; }
            int chordTone = Prog[i / 16][2 + rng.Next(3)] + 12;
            // caminha perto da nota anterior, puxando para nota do acorde
            int target = System.Array.IndexOf(scale, Closest(scale, chordTone));
            prev = Mathf.Clamp(prev + Mathf.Clamp(target - prev, -2, 2) + rng.Next(-1, 2), 0, scale.Length - 1);
            melody[i] = scale[prev];
        }
    }

    static int Closest(int[] arr, int v)
    {
        int best = arr[0];
        foreach (var a in arr) if (Mathf.Abs(a - v) < Mathf.Abs(best - v)) best = a;
        return best;
    }

    static float Midi(int n) => 440f * Mathf.Pow(2f, (n - 69) / 12f);

    void Trigger(Kind kind, float freq, float amp, float decaySeconds, float attack = 0)
    {
        int slot = -1;
        float quietest = float.MaxValue;
        for (int i = 0; i < MaxVoices; i++)
        {
            if (!voices[i].on) { slot = i; break; }
            if (voices[i].env < quietest) { quietest = voices[i].env; slot = i; }
        }
        voices[slot] = new Voice
        {
            on = true, kind = kind, freq = freq, amp = amp, env = attack > 0 ? 0 : 1, attack = attack,
            decay = Mathf.Exp(-1f / (decaySeconds * sampleRate)), phase = 0, age = 0
        };
    }

    void OnStep(int step)
    {
        int bar = (step / 16) % 4;
        int s = step % 16;
        var chord = Prog[bar];

        // surdo: o 2 é forte, o 1 é abafado
        if (SurdoHit[s]) Trigger(Kind.Surdo, 58f, s % 8 == 4 ? 0.9f : 0.45f, s % 8 == 4 ? 0.45f : 0.18f);
        // pandeiro: todas as semicolcheias, acento na última de cada tempo
        Trigger(Kind.Shaker, 0, s % 4 == 3 ? 0.32f : (s % 4 == 0 ? 0.2f : 0.11f), 0.05f);
        if (s % 4 == 0) Trigger(Kind.Surdo, 160f, 0.18f, 0.06f); // grave do pandeiro
        if (TamborimHit[s]) Trigger(Kind.Tamborim, 1150f, 0.2f, 0.035f);

        // cavaquinho: acorde dedilhado rapidinho
        if (CavacoHit[s])
        {
            float a = s == 0 ? 0.16f : 0.11f;
            for (int k = 1; k < chord.Length; k++) Trigger(Kind.Pluck, Midi(chord[k] + 12), a, 0.16f);
        }

        // baixo: tônica, quinta, e uma passagem cromática para o próximo acorde
        int root = chord[0];
        int nextRoot = Prog[(bar + 1) % 4][0];
        if (s == 0) Trigger(Kind.Bass, Midi(root), 0.55f, 0.35f);
        if (s == 6) Trigger(Kind.Bass, Midi(root + 7), 0.45f, 0.25f);
        if (s == 8) Trigger(Kind.Bass, Midi(root + 12), 0.4f, 0.2f);
        if (s == 11) Trigger(Kind.Bass, Midi(root + 10), 0.38f, 0.2f);
        if (s == 14) Trigger(Kind.Bass, Midi(nextRoot + (nextRoot > root ? -1 : 1)), 0.42f, 0.18f);

        // cuíca no fim do ciclo
        if (bar == 3 && (s == 12 || s == 14)) Trigger(Kind.Cuica, 420f, 0.18f, 0.22f, 0.02f);

        if (leadOn)
        {
            int m = melody[step % 64];
            if (m > 0) Trigger(Kind.Lead, Midi(m), 0.17f, 0.4f, 0.015f);
        }
    }

    uint NextNoise()
    {
        noise ^= noise << 13; noise ^= noise >> 17; noise ^= noise << 5;
        return noise;
    }

    void OnAudioFilterRead(float[] data, int channels)
    {
        if (sampleRate == 0) return;
        double samplesPerStep = sampleRate * 60.0 / Bpm / 4.0;
        float invSr = 1f / sampleRate;
        const float TwoPi = Mathf.PI * 2f;

        for (int i = 0; i < data.Length; i += channels)
        {
            // swing: a primeira semicolcheia de cada par é mais longa
            double pos = sampleIndex / samplesPerStep;
            long pair = (long)(pos / 2);
            double frac = pos - pair * 2;
            int step = (int)(pair * 2 + (frac < 1 + Swing ? 0 : 1));
            if (step != lastStep) { lastStep = step; OnStep(step); }
            sampleIndex++;

            float mix = 0;
            for (int v = 0; v < MaxVoices; v++)
            {
                if (!voices[v].on) continue;
                ref var vo = ref voices[v];
                vo.age += invSr;
                if (vo.attack > 0 && vo.age < vo.attack) vo.env = vo.age / vo.attack;
                else vo.env *= vo.decay;
                if (vo.env < 0.0005f) { vo.on = false; continue; }

                float f = vo.freq, sOut = 0;
                switch (vo.kind)
                {
                    case Kind.Bass:
                        vo.phase += f * invSr;
                        sOut = Mathf.Sin(vo.phase * TwoPi) + 0.3f * Mathf.Sin(vo.phase * TwoPi * 2);
                        break;
                    case Kind.Pluck:
                        vo.phase += f * invSr;
                        float ph = vo.phase * TwoPi;
                        sOut = Mathf.Sin(ph) + 0.5f * Mathf.Sin(ph * 2) + 0.33f * Mathf.Sin(ph * 3) * vo.env + 0.2f * Mathf.Sin(ph * 4) * vo.env;
                        sOut *= 0.6f;
                        break;
                    case Kind.Surdo:
                        f *= 1f + 1.5f * Mathf.Exp(-vo.age * 30f); // queda de afinação da pele
                        vo.phase += f * invSr;
                        sOut = Mathf.Sin(vo.phase * TwoPi);
                        break;
                    case Kind.Shaker:
                        float n = (NextNoise() & 0xFFFF) / 32768f - 1f;
                        shakerHp = n - shakerHp * 0.6f;
                        sOut = shakerHp * 0.5f;
                        break;
                    case Kind.Tamborim:
                        vo.phase += f * invSr;
                        sOut = (Mathf.Repeat(vo.phase, 1f) < 0.5f ? 0.6f : -0.6f) + ((NextNoise() & 0xFF) / 128f - 1f) * 0.3f;
                        break;
                    case Kind.Lead:
                        float vib = 1f + 0.006f * Mathf.Sin(vo.age * TwoPi * 5.5f);
                        vo.phase += f * vib * invSr;
                        sOut = Mathf.Sin(vo.phase * TwoPi) + 0.15f * Mathf.Sin(vo.phase * TwoPi * 3);
                        break;
                    case Kind.Cuica:
                        float glide = 1f + 0.8f * Mathf.Sin(Mathf.Min(vo.age * 14f, Mathf.PI));
                        vo.phase += f * glide * invSr;
                        sOut = Mathf.Sin(vo.phase * TwoPi) + 0.4f * Mathf.Sin(vo.phase * TwoPi * 2.01f);
                        break;
                }
                if (vo.phase > 1000f) vo.phase -= 1000f;
                mix += sOut * vo.amp * vo.env;
            }

            volume += (targetVolume - volume) * 0.0005f;
            mix = mix / (1f + Mathf.Abs(mix)) * volume; // saturação suave
            for (int c = 0; c < channels; c++) data[i + c] += mix;
        }
    }
}
