using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Duelo de guitarra contra o Tucão: notas descem em quatro trilhas e o jogador
/// aperta a tecla da trilha quando a nota cruza a linha. O Tucão toca a mesma
/// música com uma taxa de acerto fixa; ganha quem fizer mais pontos.
/// Três músicas originais, cada uma mais rápida e mais cheia que a anterior.
/// </summary>
public class GuitarDuel : IScreen, IPausable
{
    class Song
    {
        public string name;
        public int bpm, seed;
        public float density, rivalAcc, root;
        public int[] scale; // semitons das 4 trilhas a partir da tônica
    }

    class Note { public float time; public int lane; public bool done, hit, rivalHit; }

    static readonly Song[] KurtSongs =
    {
        new Song { name = "SEM PLUGUE NA ORLA", bpm = 112, seed = 41, density = 0.55f, rivalAcc = 0.84f, root = 147f, scale = new[] { 0, 3, 7, 10 } },
        new Song { name = "GAROA ELETRICA", bpm = 128, seed = 53, density = 0.58f, rivalAcc = 0.88f, root = 165f, scale = new[] { 0, 2, 5, 7 } },
        new Song { name = "GRUNGE DA PAULISTA", bpm = 144, seed = 67, density = 0.62f, rivalAcc = 0.91f, root = 123f, scale = new[] { 0, 3, 5, 6 } },
    };

    static readonly Song[] TucaoSongs =
    {
        new Song { name = "SAMBA DO TAXIMETRO", bpm = 100, seed = 11, density = 0.30f, rivalAcc = 0.70f, root = 196f, scale = new[] { 0, 4, 7, 9 } },
        new Song { name = "PAGODE DA SOGRA", bpm = 116, seed = 23, density = 0.42f, rivalAcc = 0.80f, root = 220f, scale = new[] { 0, 3, 5, 7 } },
        new Song { name = "ROCK DO PASTEL", bpm = 136, seed = 37, density = 0.55f, rivalAcc = 0.88f, root = 165f, scale = new[] { 0, 5, 7, 10 } },
    };

    const int Beats = 48, LaneW = 24, HighwayX = 112, HitY = 150;
    const float FallSpeed = 95f, Window = 0.14f, Perfect = 0.06f, LeadIn = 2.5f;
    static readonly KeyCode[][] Keys =
    {
        new[] { KeyCode.D, KeyCode.LeftArrow }, new[] { KeyCode.F, KeyCode.DownArrow },
        new[] { KeyCode.J, KeyCode.UpArrow }, new[] { KeyCode.K, KeyCode.RightArrow },
    };
    static readonly string[] KeyNames = { "D", "F", "J", "K" };
    static readonly Color32[] LaneColors = { Pal.Lime, Pal.Red, Pal.Yellow, Pal.Cyan };

    enum State { Select, Play, Result }

    readonly System.Action onDone;
    State state = State.Select;
    int sel;
    float t;

    Song song;
    readonly List<Note> notes = new List<Note>();
    AudioClip[] plucks;
    AudioClip kick, hat;
    float songTime, beatLen;
    int lastEighth;
    int score, combo, rivalScore, rivalCombo, hits, misses;
    readonly float[] laneFlash = new float[4];
    string judge; float judgeTime; Color32 judgeColor;
    float rivalTalk;
    bool won;
    string reward;

    readonly Face rival;
    readonly Song[] Songs;
    readonly string questKey, band, loseLine;
    readonly int prize;

    /// <summary>Duelo contra o Tucão no bar do bairro.</summary>
    public GuitarDuel(System.Action onDone) : this(onDone, Cast.Tucao, TucaoSongs, Missions.Guitarra, "TUCAO E OS INADIMPLENTES DESAFIAM VOCE", "\"ISSO E TALENTO, CUNHADO. NAO SE APRENDE.\"", 30) { }

    /// <summary>Duelo contra o Kurt Cobain Paulista no quiosque de Copacabana.</summary>
    public static GuitarDuel Kurt(System.Action onDone) =>
        new GuitarDuel(onDone, Cast.Kurt, KurtSongs, Missions.Kurt, "O KURT COBAIN PAULISTA TROUXE A GAROA PRA ORLA", "\"SEM PLUGUE, SEM PRESSA, SEM PERDAO, MANO.\"", 50);

    GuitarDuel(System.Action onDone, Face rival, Song[] songs, string questKey, string band, string loseLine, int prize)
    {
        this.onDone = onDone; this.rival = rival; Songs = songs; this.questKey = questKey; this.band = band; this.loseLine = loseLine; this.prize = prize;
    }

    string SongKey(int i) => questKey + i;

    public void DebugStart(int i) { sel = i; StartSong(); }
    public void DebugPlayAll(float accuracy)
    {
        foreach (var n in notes) if (!n.done && Random.value < accuracy) { n.done = n.hit = true; Score(0.03f); }
    }

    public void Update(float dt)
    {
        t += dt;
        Game.I.Music.SetMood(0f, false);
        for (int k = 0; k < 4; k++) laneFlash[k] -= dt;
        judgeTime -= dt; rivalTalk -= dt;

        switch (state)
        {
            case State.Select: UpdateSelect(); break;
            case State.Play: UpdatePlay(dt); break;
            case State.Result:
                if (t > 1f && (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space) || Game.I.Clicked)) { state = State.Select; t = 0; }
                if (Input.GetKeyDown(KeyCode.Q)) onDone();
                break;
        }
    }

    void UpdateSelect()
    {
        int prev = sel;
        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S)) sel = (sel + 1) % Songs.Length;
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W)) sel = (sel + Songs.Length - 1) % Songs.Length;
        for (int i = 0; i < Songs.Length; i++) if (Input.GetKeyDown(KeyCode.Alpha1 + i)) { sel = i; StartSong(); return; }
        if (prev != sel) Game.I.Sfx.Play(Game.I.Sfx.blip);
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space)) StartSong();
        if (Input.GetKeyDown(KeyCode.Q)) onDone();
    }

    // ---------------- Música ----------------

    void StartSong()
    {
        song = Songs[sel];
        beatLen = 60f / song.bpm;
        BuildChart();
        BuildSounds();
        score = combo = rivalScore = rivalCombo = hits = misses = 0;
        songTime = -LeadIn;
        lastEighth = -100;
        state = State.Play;
        t = 0;
        Game.I.Sfx.Play(Game.I.Sfx.power);
    }

    /// <summary>Partitura gerada da semente da música: mais notas no tempo forte, melodia andando por trilhas vizinhas.</summary>
    void BuildChart()
    {
        notes.Clear();
        var rng = new System.Random(song.seed);
        int lane = 1;
        for (int e = 8; e < Beats * 2; e++)
        {
            bool strong = e % 2 == 0;
            double chance = song.density + (strong ? 0.25 : 0) + (e % 8 == 0 ? 0.2 : 0);
            if (rng.NextDouble() > chance) continue;
            int step = rng.Next(-1, 2);
            if (rng.NextDouble() < 0.2) step *= 2;
            lane = Mathf.Clamp(lane + step, 0, 3);
            notes.Add(new Note { time = e * beatLen / 2f, lane = lane, rivalHit = rng.NextDouble() < song.rivalAcc });
        }
    }

    void BuildSounds()
    {
        const int sr = 44100;
        plucks = new AudioClip[4];
        for (int k = 0; k < 4; k++)
        {
            float f = song.root * Mathf.Pow(2f, song.scale[k] / 12f) * 2f;
            plucks[k] = MakeClip("corda" + k, 0.45f, sr, x =>
            {
                float saw = 2f * Mathf.Repeat(x * f, 1f) - 1f;
                float sq = Mathf.Repeat(x * f * 2f, 1f) < 0.5f ? 0.3f : -0.3f;
                return (saw * 0.5f + sq * 0.3f + Mathf.Sin(x * f * Mathf.PI * 2f) * 0.4f) * Mathf.Exp(-x * 7f) * 0.5f;
            });
        }
        kick = MakeClip("bumbo", 0.2f, sr, x => Mathf.Sin(2f * Mathf.PI * (60f + 120f * Mathf.Exp(-x * 30f)) * x) * Mathf.Exp(-x * 14f) * 0.8f);
        var noise = new System.Random(5);
        hat = MakeClip("chimbal", 0.06f, sr, x => (float)(noise.NextDouble() * 2 - 1) * Mathf.Exp(-x * 60f) * 0.3f);
    }

    static AudioClip MakeClip(string name, float len, int sr, System.Func<float, float> wave)
    {
        int n = Mathf.CeilToInt(len * sr);
        var data = new float[n];
        for (int i = 0; i < n; i++) data[i] = wave(i / (float)sr);
        var clip = AudioClip.Create(name, n, 1, sr, false);
        clip.SetData(data, 0);
        return clip;
    }

    void UpdatePlay(float dt)
    {
        songTime += dt;

        // bateria acompanhando: bumbo no tempo, chimbal no contratempo
        int eighth = Mathf.FloorToInt(songTime / (beatLen / 2f));
        if (eighth != lastEighth && songTime >= -beatLen * 4)
        {
            lastEighth = eighth;
            if (eighth % 2 == 0) Game.I.Sfx.Play(kick, 0.6f); else Game.I.Sfx.Play(hat, 0.5f);
        }

        for (int k = 0; k < 4; k++)
            foreach (var key in Keys[k])
                if (Input.GetKeyDown(key)) { Press(k); break; }

        foreach (var n in notes)
        {
            if (n.done || n.time > songTime - Window) continue;
            n.done = true;
            combo = 0; misses++;
            ShowJudge("ERROU", Pal.Red);
        }
        foreach (var n in notes)
        {
            if (n.time > songTime || n.time <= songTime - dt) continue;
            if (n.rivalHit) { rivalCombo++; rivalScore += 80 * Mult(rivalCombo); rivalTalk = 0.25f; }
            else rivalCombo = 0;
        }

        if (notes.Count == 0 || songTime > notes[notes.Count - 1].time + 2f) Finish();
    }

    void Press(int lane)
    {
        laneFlash[lane] = 0.12f;
        Note best = null;
        foreach (var n in notes)
            if (!n.done && n.lane == lane && Mathf.Abs(n.time - songTime) < Window && (best == null || n.time < best.time)) best = n;
        if (best == null)
        {
            combo = 0;
            Game.I.Sfx.Play(Game.I.Sfx.miss, 0.25f);
            return;
        }
        best.done = best.hit = true;
        Game.I.Sfx.Play(plucks[lane], 0.9f);
        Score(Mathf.Abs(best.time - songTime));
    }

    void Score(float error)
    {
        hits++; combo++;
        bool perfect = error < Perfect;
        score += (perfect ? 100 : 50) * Mult(combo);
        ShowJudge(perfect ? "PERFEITO!" : "BOM", perfect ? Pal.Gold : Pal.Lime);
    }

    static int Mult(int c) => Mathf.Min(4, 1 + c / 8);

    void ShowJudge(string s, Color32 c) { judge = s; judgeColor = c; judgeTime = 0.5f; }

    void Finish()
    {
        state = State.Result;
        t = 0;
        won = score > rivalScore;
        reward = null;
        if (won)
        {
            Game.I.Sfx.Play(Game.I.Sfx.win);
            if (!Game.I.QuestDone(SongKey(sel)))
            {
                Game.I.CompleteQuest(SongKey(sel));
                Game.I.AddTaxiCash(prize);
                reward = "CAIXINHA +R$ " + prize;
                bool all = true;
                for (int i = 0; i < Songs.Length; i++) all &= Game.I.QuestDone(SongKey(i));
                if (all && !Game.I.QuestDone(questKey))
                {
                    Game.I.CompleteQuest(questKey);
                    Game.I.GivePower(5);
                    reward = "MISSAO COMPLETA! +R$ " + prize + " E BUZINACO";
                }
            }
        }
        else Game.I.Sfx.Play(Game.I.Sfx.lose);
    }

    // ---------------- Desenho ----------------

    public void Draw(PixelCanvas c)
    {
        Art.BarRoom(c, t);
        c.Darken(0, 0, 320, 180, 150);
        switch (state)
        {
            case State.Select: DrawSelect(c); break;
            case State.Play: DrawPlay(c); break;
            case State.Result: DrawPlay(c); DrawResult(c); break;
        }
    }

    void DrawSelect(PixelCanvas c)
    {
        c.TextCenter("DUELO DE GUITARRA", 160, 14, Pal.Pink, 2);
        c.TextCenter(band, 160, 32, Pal.Cyan);
        Art.Portrait(c, rival, 18, 50, 2, (int)(t * 6) % 2 == 0);
        Art.Portrait(c, Cast.Acostinho, 254, 50, 2, false, false, true);
        for (int i = 0; i < Songs.Length; i++)
        {
            bool on = i == sel, beat = Game.I.QuestDone(SongKey(i));
            int y = 62 + i * 20;
            c.Box(90, y - 4, 140, 16, on ? Pal.Navy : Pal.A(Pal.Black, 200), on ? Pal.Yellow : Pal.DarkGray);
            c.Text((i + 1) + ". " + Songs[i].name, 96, y, on ? Pal.Yellow : Pal.White);
            c.Text(Songs[i].bpm + " BPM" + (beat ? "  VENCIDA" : ""), 104, y + 6, beat ? Pal.Lime : Pal.Gray);
        }
        c.TextCenter("TECLAS D F J K (OU SETAS) QUANDO A NOTA CRUZAR A LINHA", 160, 132, Pal.White);
        c.TextCenter("CADA MUSICA VENCIDA: R$ " + prize + ".  AS TRES: MISSAO COMPLETA", 160, 142, Pal.Gold);
        c.TextCenter("ENTER: TOCAR    Q: VOLTAR", 160, 160, Pal.A(Pal.White, 200));
    }

    void DrawPlay(PixelCanvas c)
    {
        // estrada de notas
        c.Rect(HighwayX - 2, 14, LaneW * 4 + 4, 166, Pal.A(Pal.Black, 220));
        for (int k = 0; k <= 4; k++) c.Rect(HighwayX + k * LaneW - 1, 14, 1, 166, Pal.A(Pal.White, 60));
        for (int k = 0; k < 4; k++)
        {
            int x = HighwayX + k * LaneW;
            bool lit = laneFlash[k] > 0;
            c.Rect(x + 2, HitY - 3, LaneW - 4, 8, lit ? LaneColors[k] : Pal.A(LaneColors[k], 90));
            c.Text(KeyNames[k], x + 10, HitY + 8, lit ? Pal.White : Pal.Gray);
        }
        foreach (var n in notes)
        {
            if (n.done && n.hit) continue;
            float y = HitY - (n.time - songTime) * FallSpeed;
            if (y < 10 || y > 180) continue;
            int x = HighwayX + n.lane * LaneW;
            var col = n.done ? Pal.DarkGray : LaneColors[n.lane];
            c.Rect(x + 3, (int)y - 2, LaneW - 6, 5, col);
            c.Rect(x + 5, (int)y - 2, LaneW - 10, 1, Pal.White);
        }

        // placar dos dois guitarristas
        Art.Portrait(c, rival, 18, 34, 2, rivalTalk > 0);
        c.Text(rival.name.Split(' ')[0].ToUpperInvariant(), 18, 20, Pal.Orange, 1, true);
        c.Text(rivalScore.ToString(), 18, 120, Pal.Orange, 2, true);
        if (rivalCombo >= 8) c.Text("X" + Mult(rivalCombo), 18, 136, Pal.Orange);
        Art.Portrait(c, Cast.Acostinho, 254, 34, 2, laneFlash[0] > 0 || laneFlash[1] > 0 || laneFlash[2] > 0 || laneFlash[3] > 0, false, true);
        c.Text("VOCE", 254, 20, Pal.Lime, 1, true);
        c.Text(score.ToString(), 254, 120, Pal.Lime, 2, true);
        if (combo >= 2) c.Text("COMBO " + combo + (combo >= 8 ? " X" + Mult(combo) : ""), 254, 136, Pal.Gold);

        c.TextCenter(song.name, 160, 3, Pal.Pink, 1, true);
        float progress = notes.Count > 0 ? Mathf.Clamp01(songTime / (notes[notes.Count - 1].time + 2f)) : 1;
        c.Rect(HighwayX, 10, (int)(LaneW * 4 * progress), 2, Pal.Pink);
        if (songTime < 0) c.TextCenter(Mathf.CeilToInt(-songTime).ToString(), 160, 70, Pal.White, 3);
        if (judgeTime > 0) c.TextCenter(judge, 160, 100, judgeColor, 1, true);
    }

    void DrawResult(PixelCanvas c)
    {
        c.Darken(0, 0, 320, 180, 140);
        c.Box(70, 46, 180, 86, Pal.Navy, won ? Pal.Gold : Pal.Red);
        c.TextCenter(won ? "VOCE VENCEU!" : rival.name.Split(' ')[0].ToUpperInvariant() + " VENCEU", 160, 54, won ? Pal.Gold : Pal.White, 2);
        c.TextCenter("VOCE " + score + "  X  " + rivalScore + " " + rival.name.Split(' ')[0].ToUpperInvariant(), 160, 74, Pal.White);
        c.TextCenter("ACERTOS " + hits + "   ERROS " + misses, 160, 84, Pal.Gray);
        if (reward != null) c.TextCenter(reward, 160, 96, Pal.Lime);
        else if (!won) c.TextCenter(loseLine, 160, 96, Pal.Orange);
        if (t > 1f) c.TextCenter("ENTER: OUTRA MUSICA    Q: SAIR", 160, 116, Pal.A(Pal.White, 220));
    }
}
