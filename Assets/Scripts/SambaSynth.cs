using UnityEngine;

/// <summary>Trilhas do jogo. Cada mundo e cada modo tem a sua.</summary>
public enum Song
{
    Menu, Bairro, Copa, Vegas, Arkham,
    PoolBairro, PoolCopa, PoolVegas, PoolArkham, PoolSewer,
    Race, Football, Rap, Tango, Cutscene, Casino, Stealth, Credits
}

/// <summary>
/// Sintetizador em tempo real (nada de arquivo de áudio). Toca uma música por vez, descrita
/// por um <see cref="Track"/>: andamento, swing, harmonia de 4 compassos, padrões de bateria
/// em texto (16 passos por compasso), linha de baixo, acompanhamento e timbre da melodia.
/// A melodia é composta por regra a partir da escala e da semente de cada faixa.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class SambaSynth : MonoBehaviour
{
    const int MaxVoices = 56;

    enum Kind { Bass, Pluck, Surdo, Shaker, Tamborim, Lead, Cuica, Snare, Pad, Square, Reed, Bell, Kick }

    struct Voice
    {
        public bool on;
        public Kind kind;
        public float freq, phase, amp, env, decay, age, attack;
    }

    /// <summary>Descrição de uma faixa. Padrões: 'x' forte, 'o' fraco, '.' pausa.</summary>
    class Track
    {
        public float bpm = 100, swing;
        public int[][] prog;
        public string kick = "", surdo = "", snare = "", hat = "", perc = "", comp = "", lead = "";
        /// <summary>Baixo por passo: R tônica, 5 quinta, O oitava, 7 sétima, P passagem, '.' pausa.</summary>
        public string bass = "";
        public int[] scale;
        public int seed = 1;
        public Kind leadKind = Kind.Lead, compKind = Kind.Pluck;
        public float compDecay = 0.16f, leadAmp = 0.17f, bassAmp = 0.5f;
        public bool cuica, pad;
        public int[] melody;
    }

    static Track T(float bpm, float swing, int[][] prog, int[] scale, int seed) => new Track { bpm = bpm, swing = swing, prog = prog, scale = scale, seed = seed };

    // harmonias (nota grave + vozes)
    static readonly int[][] SambaSoul = { new[] { 38, 53, 57, 60, 64 }, new[] { 43, 53, 59, 64, 69 }, new[] { 36, 52, 55, 59, 62 }, new[] { 45, 55, 58, 61, 64 } };
    static readonly int[][] Roda = { new[] { 43, 55, 58, 62, 65 }, new[] { 36, 52, 55, 58, 62 }, new[] { 41, 53, 57, 60, 64 }, new[] { 38, 54, 57, 60, 62 } };
    static readonly int[][] Bossa = { new[] { 41, 52, 57, 60, 64 }, new[] { 43, 53, 58, 62, 65 }, new[] { 36, 52, 55, 58, 62 }, new[] { 41, 52, 57, 60, 64 } };
    static readonly int[][] Lounge = { new[] { 40, 55, 59, 62, 66 }, new[] { 45, 55, 59, 61, 66 }, new[] { 40, 55, 59, 62, 66 }, new[] { 47, 54, 57, 62, 64 } };
    static readonly int[][] Dark = { new[] { 36, 51, 55, 60, 63 }, new[] { 32, 48, 51, 56, 60 }, new[] { 41, 48, 53, 56, 60 }, new[] { 43, 50, 53, 56, 59 } };
    static readonly int[][] Rock = { new[] { 40, 52, 55, 59, 64 }, new[] { 36, 52, 55, 60, 64 }, new[] { 43, 55, 59, 62, 67 }, new[] { 38, 54, 57, 62, 66 } };
    static readonly int[][] TangoProg = { new[] { 45, 57, 60, 64, 69 }, new[] { 38, 57, 62, 65, 69 }, new[] { 40, 56, 59, 62, 68 }, new[] { 45, 57, 60, 64, 69 } };
    static readonly int[][] Boom = { new[] { 37, 52, 56, 59, 63 }, new[] { 42, 54, 57, 61, 64 }, new[] { 37, 52, 56, 59, 63 }, new[] { 44, 56, 59, 63, 66 } };

    static readonly int[] DDorian = { 62, 64, 65, 67, 69, 72, 74, 76, 77 };
    static readonly int[] GMix = { 62, 65, 67, 69, 70, 72, 74, 77, 79 };
    static readonly int[] FMaj = { 60, 62, 64, 65, 67, 69, 72, 74, 76 };
    static readonly int[] EMin = { 64, 66, 67, 69, 71, 74, 76, 78, 79 };
    static readonly int[] CMinH = { 60, 62, 63, 65, 67, 68, 71, 72, 75 };
    static readonly int[] AMinH = { 64, 65, 68, 69, 71, 72, 74, 76, 77 };
    static readonly int[] EMinPent = { 64, 67, 69, 71, 74, 76, 79, 81, 83 };

    static Track[] tracks;

    static Track[] BuildTracks()
    {
        var t = new Track[System.Enum.GetValues(typeof(Song)).Length];

        // MENU: o samba-soul original, com assobio
        var menu = T(100, 0.14f, SambaSoul, DDorian, 1958);
        menu.surdo = "o...x...o...x..."; menu.hat = "oooxoooxoooxooox"; menu.perc = "x.x..x.xx.x..x.x"; menu.comp = "x..x..x.x.x..x.."; menu.lead = "x..x..x...x.x...";
        menu.bass = "R.....5.O..7..P."; menu.cuica = true;
        t[(int)Song.Menu] = menu;
        var cred = T(104, 0.14f, SambaSoul, DDorian, 2024);
        cred.surdo = menu.surdo; cred.hat = menu.hat; cred.perc = menu.perc; cred.comp = menu.comp; cred.lead = "x.xx..x.x.x.x..."; cred.bass = menu.bass; cred.cuica = true; cred.pad = true;
        t[(int)Song.Credits] = cred;

        // BAIRRO: samba de roda de fundo de quintal, cavaquinho na frente
        var bairro = T(94, 0.16f, Roda, GMix, 77);
        bairro.surdo = "o...x...o...x..."; bairro.hat = "o.oxo.oxo.oxo.ox"; bairro.perc = "x..x..x...x..x.."; bairro.comp = "x.xx.x.x.xx.x.x."; bairro.compDecay = 0.12f;
        bairro.lead = "x...x.x...x.x.x."; bairro.bass = "R...5...R...5.P.";
        t[(int)Song.Bairro] = bairro;

        // COPACABANA: bossa nova de calçadão, violão sincopado e flauta
        var copa = T(84, 0.04f, Bossa, FMaj, 1962);
        copa.kick = "x..x....x..x...."; copa.hat = "o.o.o.o.o.o.o.o."; copa.perc = "x..x..x...x..x.."; copa.comp = "x..x..x...x..x.."; copa.compDecay = 0.3f;
        copa.lead = "x...x..x.x......"; copa.bass = "R..5R...5..5R..."; copa.leadAmp = 0.14f; copa.pad = true;
        t[(int)Song.Copa] = copa;

        // VEGAS: lounge funk com órgão e sino de cassino
        var vegas = T(110, 0.06f, Lounge, EMin, 7777);
        vegas.kick = "x.....x...x....."; vegas.snare = "....x.......x..."; vegas.hat = "x.o.x.o.x.o.x.oo"; vegas.comp = "..x..x....x..x.."; vegas.compKind = Kind.Pad; vegas.compDecay = 0.18f;
        vegas.lead = "x.x...x.x...x..."; vegas.bass = "R..R.O..R..7.5.P"; vegas.leadKind = Kind.Bell; vegas.leadAmp = 0.12f;
        t[(int)Song.Vegas] = vegas;
        var casino = T(124, 0.04f, Lounge, EMin, 3131);
        casino.kick = "x...x...x...x..."; casino.snare = "....x.......x..."; casino.hat = "oxoxoxoxoxoxoxox"; casino.comp = "x.x.x.x.x.x.x.x."; casino.compKind = Kind.Bell; casino.compDecay = 0.08f;
        casino.lead = "x.x.x...x.x.x..."; casino.bass = "R.O.R.O.R.O.5.7."; casino.leadKind = Kind.Square; casino.leadAmp = 0.08f;
        t[(int)Song.Casino] = casino;

        // ARKHAM: órgão sombrio, coração batendo e caixinha de música desafinada
        var ark = T(72, 0f, Dark, CMinH, 1939);
        ark.kick = "x..x............"; ark.perc = "......x.......x."; ark.lead = "x...x...x.x.x..."; ark.bass = "R.......R...5..."; ark.leadKind = Kind.Bell; ark.leadAmp = 0.13f; ark.pad = true;
        t[(int)Song.Arkham] = ark;
        var stealth = T(80, 0f, Dark, CMinH, 404);
        stealth.kick = "x.......x......."; stealth.hat = "..o...o...o...o."; stealth.perc = "x...x...x...x..."; stealth.bass = "R.R.....R.R....."; stealth.pad = true; stealth.lead = "x.......x.......";
        stealth.leadKind = Kind.Bell; stealth.leadAmp = 0.09f;
        t[(int)Song.Stealth] = stealth;

        // SINUCA: uma por mundo, mais calma
        var pb = T(88, 0.12f, Roda, GMix, 12);
        pb.surdo = "o.......x......."; pb.hat = "o..o..o.o..o..o."; pb.comp = "x..x..x...x....."; pb.compDecay = 0.2f; pb.bass = "R.......5.....P."; pb.lead = "x.......x..x....";
        t[(int)Song.PoolBairro] = pb;
        var pc = T(76, 0.03f, Bossa, FMaj, 21);
        pc.kick = "x.......x......."; pc.hat = "o.o.o.o.o.o.o.o."; pc.comp = "x..x..x...x..x.."; pc.compDecay = 0.35f; pc.bass = "R..5R...5..5R..."; pc.pad = true; pc.lead = "x.....x.........";
        pc.leadAmp = 0.12f;
        t[(int)Song.PoolCopa] = pc;
        var pv = T(92, 0.22f, Lounge, EMin, 34);
        pv.kick = "x.........x....."; pv.hat = "x..ox..ox..ox..o"; pv.comp = "..x.....x.x....."; pv.compKind = Kind.Pad; pv.bass = "R...5...O...7..."; pv.leadKind = Kind.Bell; pv.lead = "x.....x...x.....";
        pv.leadAmp = 0.1f;
        t[(int)Song.PoolVegas] = pv;
        var pa = T(78, 0f, Dark, CMinH, 55);
        pa.kick = "x..x............"; pa.hat = "....o.......o..."; pa.bass = "R.......5......."; pa.pad = true; pa.lead = "x.......x.x.....";
        pa.leadKind = Kind.Bell; pa.leadAmp = 0.1f;
        t[(int)Song.PoolArkham] = pa;
        var ps = T(70, 0f, Dark, CMinH, 66);
        ps.kick = "x.....x........."; ps.perc = "...x.......x...."; ps.bass = "R..R....R..5...."; ps.bassAmp = 0.65f; ps.pad = true; ps.lead = "x...........x...";
        ps.leadKind = Kind.Reed; ps.leadAmp = 0.08f;
        t[(int)Song.PoolSewer] = ps;

        // CORRIDA DE TÁXI: rock de chip, rápido
        var race = T(150, 0f, Rock, EMinPent, 99);
        race.kick = "x...x...x...x..."; race.snare = "....x.......x..."; race.hat = "x.x.x.x.x.x.x.x."; race.comp = "x.x.x.x.x.x.x.x."; race.compKind = Kind.Square; race.compDecay = 0.06f;
        race.lead = "x.x.x.xx.x.x.xx."; race.bass = "R.R.R.R.R.R.O.R."; race.leadKind = Kind.Square; race.leadAmp = 0.1f;
        t[(int)Song.Race] = race;

        // FUTEBOL: batucada de arquibancada, só percussão e cuíca
        var foot = T(120, 0.1f, SambaSoul, DDorian, 10);
        foot.surdo = "x...x...x...x..."; foot.kick = "x.....x...x....."; foot.snare = "..o...o...o.o.oo"; foot.hat = "xxxxxxxxxxxxxxxx"; foot.perc = "x.xx.x.xx.x.xx.x";
        foot.cuica = true; foot.bass = "R.......R.......";
        t[(int)Song.Football] = foot;

        // RAP: boom bap com baixo grave
        var rap = T(100, 0.1f, Boom, EMinPent, 88);
        rap.kick = "x......x..x....."; rap.snare = "....x.......x..."; rap.hat = "x.x.x.x.x.x.x.xo"; rap.bass = "R......R..R....."; rap.bassAmp = 0.7f; rap.comp = "x.......x......."; rap.compKind = Kind.Pad; rap.compDecay = 0.5f;
        t[(int)Song.Rap] = rap;

        // TANGO: bandoneon, marcato em quatro e a síncope 3-3-2
        var tango = T(116, 0f, TangoProg, AMinH, 1917);
        tango.kick = "x...x...x...x..."; tango.comp = "x..x..x.x..x..x."; tango.compDecay = 0.1f; tango.bass = "R...5...R...5..P";
        tango.lead = "x.x.x..xx...x.x."; tango.leadKind = Kind.Reed; tango.leadAmp = 0.15f;
        t[(int)Song.Tango] = tango;

        // CUTSCENE: colchão suave, sem bateria
        var cut = T(70, 0f, SambaSoul, DDorian, 5);
        cut.pad = true; cut.bass = "R.......5......."; cut.comp = "x.......x......."; cut.compDecay = 0.5f;
        t[(int)Song.Cutscene] = cut;

        foreach (var tr in t) tr.melody = BuildMelody(tr);
        return t;
    }

    static bool Hit(string pattern, int s) => pattern.Length == 16 && pattern[s] != '.';
    static bool Strong(string pattern, int s) => pattern.Length == 16 && pattern[s] == 'x';

    static int[] BuildMelody(Track tr)
    {
        var m = new int[64];
        var rng = new System.Random(tr.seed);
        int prev = 4;
        for (int i = 0; i < 64; i++)
        {
            if (!Hit(tr.lead, i % 16) || (i % 32 > 26)) { m[i] = -1; continue; }
            int chordTone = tr.prog[i / 16][2 + rng.Next(3)] + 12;
            int target = System.Array.IndexOf(tr.scale, Closest(tr.scale, chordTone));
            prev = Mathf.Clamp(prev + Mathf.Clamp(target - prev, -2, 2) + rng.Next(-1, 2), 0, tr.scale.Length - 1);
            m[i] = tr.scale[prev];
        }
        return m;
    }

    static int Closest(int[] arr, int v)
    {
        int best = arr[0];
        foreach (var a in arr) if (Mathf.Abs(a - v) < Mathf.Abs(best - v)) best = a;
        return best;
    }

    readonly Voice[] voices = new Voice[MaxVoices];
    int sampleRate;
    double stepPos;
    int lastStep = -1;
    uint noise = 22222;
    float shakerHp;

    volatile Track current;
    volatile Track pending;
    volatile float volume = 0.5f, targetVolume = 0.5f;
    volatile float master = 0.8f;
    volatile bool leadOn = true;

    public Song Current { get; private set; } = Song.Menu;

    /// <summary>Troca a música (no começo do próximo compasso). Chamar de novo com a mesma não reinicia.</summary>
    public void Play(Song song)
    {
        if (tracks == null) tracks = BuildTracks();
        master = Options.MusicVolume;
        if (song == Current && current != null) return;
        Current = song;
        if (current == null) current = tracks[(int)song];
        else pending = tracks[(int)song];
    }

    /// <summary>Volume relativo da cena e se a melodia toca na frente.</summary>
    public void SetMood(float vol, bool lead) { targetVolume = vol * 0.55f; leadOn = lead; master = Options.MusicVolume; }

    /// <summary>Atalho: troca a música e o clima de uma vez.</summary>
    public void Play(Song song, float vol, bool lead) { Play(song); SetMood(vol, lead); }

    /// <summary>Música da partida de sinuca, conforme o mundo da mesa.</summary>
    public static Song PoolSongFor(int world) =>
        world == 0 ? Song.PoolBairro : world == 1 ? Song.PoolCopa : world == 2 || world == 3 ? Song.PoolVegas : world == 4 ? Song.PoolSewer : Song.PoolArkham;

    void Awake()
    {
        sampleRate = AudioSettings.outputSampleRate;
        Play(Song.Menu);
        var src = GetComponent<AudioSource>();
        // clipe silencioso em loop só para manter o filtro de áudio rodando
        src.clip = AudioClip.Create("silencio", sampleRate, 1, sampleRate, false);
        src.loop = true;
        src.spatialBlend = 0;
        src.Play();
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
        int s = step % 16;
        if (s == 0 && pending != null) { current = pending; pending = null; }
        var tr = current;
        int bar = (step / 16) % 4;
        var chord = tr.prog[bar];

        if (Hit(tr.surdo, s)) Trigger(Kind.Surdo, 58f, Strong(tr.surdo, s) ? 0.9f : 0.45f, Strong(tr.surdo, s) ? 0.45f : 0.18f);
        if (Hit(tr.kick, s)) Trigger(Kind.Kick, 52f, Strong(tr.kick, s) ? 0.95f : 0.6f, 0.22f);
        if (Hit(tr.snare, s)) Trigger(Kind.Snare, 190f, Strong(tr.snare, s) ? 0.42f : 0.2f, 0.12f);
        if (Hit(tr.hat, s)) Trigger(Kind.Shaker, 0, Strong(tr.hat, s) ? 0.3f : 0.13f, 0.05f);
        if (Hit(tr.perc, s)) Trigger(Kind.Tamborim, 1150f, Strong(tr.perc, s) ? 0.2f : 0.12f, 0.035f);

        if (Hit(tr.comp, s))
        {
            float a = (s == 0 ? 0.16f : 0.11f) * (tr.compKind == Kind.Pad ? 0.7f : tr.compKind == Kind.Square ? 0.4f : 1f);
            for (int k = 1; k < chord.Length; k++) Trigger(tr.compKind, Midi(chord[k] + (tr.compKind == Kind.Pad ? 0 : 12)), a, tr.compDecay);
        }
        if (tr.pad && s == 0)
            for (int k = 1; k < chord.Length; k++) Trigger(Kind.Pad, Midi(chord[k]), 0.06f, 1.6f, 0.4f);

        if (tr.bass.Length == 16 && tr.bass[s] != '.')
        {
            int root = chord[0], nextRoot = tr.prog[(bar + 1) % 4][0];
            int note;
            switch (tr.bass[s])
            {
                case '5': note = root + 7; break;
                case 'O': note = root + 12; break;
                case '7': note = root + 10; break;
                case 'P': note = nextRoot + (nextRoot > root ? -1 : 1); break;
                default: note = root; break;
            }
            Trigger(Kind.Bass, Midi(note), tr.bassAmp * (s == 0 ? 1.1f : 0.85f), s == 0 ? 0.35f : 0.22f);
        }

        if (tr.cuica && bar == 3 && (s == 12 || s == 14)) Trigger(Kind.Cuica, 420f, 0.18f, 0.22f, 0.02f);

        if (leadOn)
        {
            int m = tr.melody[step % 64];
            bool reed = tr.leadKind == Kind.Reed;
            if (m > 0) Trigger(tr.leadKind, Midi(m), tr.leadAmp, reed ? 0.5f : 0.4f, reed ? 0.04f : 0.015f);
        }
    }

    uint NextNoise()
    {
        noise ^= noise << 13; noise ^= noise >> 17; noise ^= noise << 5;
        return noise;
    }

    /// <summary>Gravação do trailer: o áudio para de tocar em tempo real e só sai por RenderOffline, quadro a quadro.</summary>
    public bool Offline { get; set; }
    bool rendering;

    public int SampleRate => sampleRate;

    /// <summary>Preenche data (estéreo intercalado) com a música, em sincronia com o tempo do jogo.</summary>
    public void RenderOffline(float[] data)
    {
        System.Array.Clear(data, 0, data.Length);
        rendering = true;
        OnAudioFilterRead(data, 2);
        rendering = false;
    }

    void OnAudioFilterRead(float[] data, int channels)
    {
        if (Offline && !rendering) return;
        if (sampleRate == 0 || current == null) return;
        float invSr = 1f / sampleRate;
        const float TwoPi = Mathf.PI * 2f;
        float mVol = master;

        for (int i = 0; i < data.Length; i += channels)
        {
            // swing: a primeira semicolcheia de cada par é mais longa
            var tr = current;
            stepPos += tr.bpm * 4.0 / 60.0 * invSr;
            long pair = (long)(stepPos / 2);
            double frac = stepPos - pair * 2;
            int step = (int)(pair * 2 + (frac < 1 + tr.swing ? 0 : 1));
            if (step != lastStep) { lastStep = step; OnStep(step); }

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
                    case Kind.Kick:
                        f *= 1f + 3f * Mathf.Exp(-vo.age * 40f);
                        vo.phase += f * invSr;
                        sOut = Mathf.Sin(vo.phase * TwoPi) * 1.2f;
                        break;
                    case Kind.Snare:
                        vo.phase += f * invSr;
                        float sn = (NextNoise() & 0xFFFF) / 32768f - 1f;
                        sOut = sn * 0.7f + Mathf.Sin(vo.phase * TwoPi) * 0.4f * Mathf.Exp(-vo.age * 30f);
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
                    case Kind.Square:
                        vo.phase += f * invSr;
                        sOut = Mathf.Repeat(vo.phase, 1f) < 0.5f ? 0.5f : -0.5f;
                        break;
                    case Kind.Reed:
                        // bandoneon: duas palhetas levemente desafinadas, dente de serra
                        vo.phase += f * (1f + 0.004f * Mathf.Sin(vo.age * TwoPi * 6f)) * invSr;
                        sOut = (Mathf.Repeat(vo.phase, 1f) * 2f - 1f) * 0.5f + (Mathf.Repeat(vo.phase * 1.006f, 1f) * 2f - 1f) * 0.4f;
                        break;
                    case Kind.Bell:
                        vo.phase += f * invSr;
                        sOut = Mathf.Sin(vo.phase * TwoPi) + 0.5f * Mathf.Sin(vo.phase * TwoPi * 2.76f) * vo.env + 0.25f * Mathf.Sin(vo.phase * TwoPi * 5.4f) * vo.env;
                        break;
                    case Kind.Pad:
                        vo.phase += f * invSr;
                        sOut = Mathf.Sin(vo.phase * TwoPi) + 0.3f * Mathf.Sin(vo.phase * TwoPi * 1.003f) + 0.2f * Mathf.Sin(vo.phase * TwoPi * 2);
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
            mix = mix / (1f + Mathf.Abs(mix)) * volume * mVol; // saturação suave
            for (int c = 0; c < channels; c++) data[i + c] += mix;
        }
    }
}
