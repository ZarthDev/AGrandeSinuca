using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Tango com a Mulher-Gato na ala psiquiátrica: setas descem até a linha e o jogador aperta
/// a seta certa no tempo. 32 passos; 70% de acertos para conquistar a dama.
/// </summary>
public class Tango : IScreen
{
    const float Beat = 60f / 116f;      // mesmo andamento da música de tango
    const float Window = 0.16f, Travel = 2.2f;
    const int Steps = 32;
    const float WinRatio = 0.7f;

    static readonly KeyCode[][] Keys =
    {
        new[] { KeyCode.LeftArrow, KeyCode.A }, new[] { KeyCode.DownArrow, KeyCode.S },
        new[] { KeyCode.UpArrow, KeyCode.W }, new[] { KeyCode.RightArrow, KeyCode.D },
    };
    static readonly Color32[] Colors = { new Color32(230, 70, 90, 255), new Color32(80, 170, 240, 255), new Color32(120, 220, 110, 255), new Color32(240, 200, 60, 255) };

    class Note { public float time; public int lane; public bool hit, missed; }

    readonly System.Action<bool> onDone;
    readonly List<Note> notes = new List<Note>();
    float t = -1.5f, feedbackT, endT;
    int hits, misses, combo;
    string feedback = "";
    Color32 feedbackColor = Pal.White;
    bool over;

    public Tango(System.Action<bool> onDone)
    {
        this.onDone = onDone;
        var rng = new System.Random(1917);
        // ritmo 3-3-2 do tango: notas nos tempos 0, 1.5 e 3 de cada compasso (em colcheias pontuadas)
        float[] pattern = { 0, 0.75f, 1.5f, 2f, 3f };
        float bar = 0;
        while (notes.Count < Steps)
        {
            foreach (var p in pattern)
            {
                if (notes.Count >= Steps) break;
                notes.Add(new Note { time = 1f + (bar + p) * Beat * 2, lane = rng.Next(4) });
            }
            bar += 4;
        }
    }

    public void DebugPerfect() { foreach (var n in notes) n.hit = true; hits = notes.Count; t = notes[notes.Count - 1].time + 1; }

    public void Update(float dt)
    {
        t += dt; feedbackT -= dt;
        Game.I.Music.Play(Song.Tango, 0.8f, true);
        if (over) { endT += dt; if (endT > 2f) onDone(Won); return; }
        if (Input.GetKeyDown(KeyCode.Escape)) { onDone(false); return; }

        for (int lane = 0; lane < 4; lane++)
            if (Input.GetKeyDown(Keys[lane][0]) || Input.GetKeyDown(Keys[lane][1])) Press(lane);

        foreach (var n in notes)
            if (!n.hit && !n.missed && t - n.time > Window) { n.missed = true; misses++; combo = 0; Say("PISOU NO PE!", Pal.Red); }

        var last = notes[notes.Count - 1];
        if (last.hit || last.missed || t > last.time + 1) { over = true; Say(Won ? "OLE! QUE DANCA!" : "FALTOU RITMO...", Won ? Pal.Gold : Pal.Red); Game.I.Sfx.Play(Won ? Game.I.Sfx.win : Game.I.Sfx.lose); }
    }

    bool Won => hits >= Mathf.CeilToInt(notes.Count * WinRatio);

    void Press(int lane)
    {
        Note best = null;
        foreach (var n in notes)
            if (!n.hit && !n.missed && n.lane == lane && Mathf.Abs(n.time - t) < Window && (best == null || Mathf.Abs(n.time - t) < Mathf.Abs(best.time - t))) best = n;
        if (best == null) { combo = 0; Say("FORA DO TEMPO", Pal.Orange); Game.I.Sfx.Play(Game.I.Sfx.miss, 0.4f); return; }
        best.hit = true; hits++; combo++;
        bool perfect = Mathf.Abs(best.time - t) < Window * 0.4f;
        Say(perfect ? "PERFEITO!" : "BOM!", perfect ? Pal.Gold : Pal.Lime);
        Game.I.Sfx.Play(Game.I.Sfx.clack, 0.6f);
    }

    /// <summary>Seta desenhada em pixel: 0 esquerda, 1 baixo, 2 cima, 3 direita.</summary>
    static void Arrow(PixelCanvas c, int cx, int cy, int lane, Color32 col)
    {
        for (int k = 0; k < 4; k++)
        {
            int len = 1 + k * 2;
            switch (lane)
            {
                case 0: c.Rect(cx - 3 + k, cy - k, 1, len, col); break;
                case 3: c.Rect(cx + 3 - k, cy - k, 1, len, col); break;
                case 2: c.Rect(cx - k, cy - 3 + k, len, 1, col); break;
                default: c.Rect(cx - k, cy + 3 - k, len, 1, col); break;
            }
        }
    }

    void Say(string s, Color32 col) { feedback = s; feedbackColor = col; feedbackT = 0.6f; }

    public void Draw(PixelCanvas c)
    {
        ArkhamArt.Ward(c, t);
        c.Darken(0, 0, 320, 180, 90);
        // casal dançando no centro: giram a cada tempo
        int beat = Mathf.FloorToInt(Mathf.Max(0, t) / Beat);
        int[] dirs = { 3, 0, 2, 0 };
        int sway = Mathf.RoundToInt(Mathf.Sin(t * Mathf.PI / Beat) * 6);
        Overworld.Walker(c, Cast.Acostinho, 92 + sway, 150, dirs[beat % 4], beat % 2 == 0 ? t : 0);
        Overworld.Walker(c, Cast.Catwoman, 110 + sway, 150, dirs[(beat + 2) % 4], beat % 2 == 1 ? t : 0);
        if (combo >= 6) for (int k = 0; k < 6; k++) c.Circle(100 + Mathf.Sin(t * 3 + k) * 26, 112 + Mathf.Cos(t * 2 + k) * 10, 1.5f, Pal.Pink);

        // trilhas das setas
        const int laneX0 = 190, laneW = 28, hitY = 150;
        c.Rect(laneX0 - 4, 20, laneW * 4 + 8, 160, Pal.A(Pal.Black, 170));
        for (int lane = 0; lane < 4; lane++)
        {
            int lx = laneX0 + lane * laneW;
            c.Rect(lx + laneW / 2, 20, 1, 160, Pal.A(Pal.White, 30));
            bool held = Input.GetKey(Keys[lane][0]) || Input.GetKey(Keys[lane][1]);
            c.Box(lx + 4, hitY - 7, laneW - 8, 14, held ? Colors[lane] : Pal.A(Pal.Black, 200), Colors[lane]);
            Arrow(c, lx + laneW / 2, hitY, lane, held ? Pal.Black : Colors[lane]);
        }
        foreach (var n in notes)
        {
            if (n.hit) continue;
            float u = (n.time - t) / Travel;
            if (u > 1 || u < -0.2f) continue;
            int y = Mathf.RoundToInt(hitY - u * 130);
            int lx = laneX0 + n.lane * laneW;
            var col = n.missed ? Pal.DarkGray : Colors[n.lane];
            c.Box(lx + 6, y - 5, laneW - 12, 10, col, Pal.White);
            Arrow(c, lx + laneW / 2, y, n.lane, Pal.Black);
        }

        c.Rect(0, 0, 320, 16, Pal.A(Pal.Black, 220));
        c.Text("TANGO NA ALA PSIQUIATRICA", 4, 5, Pal.Pink, 1, true);
        c.Text("ACERTOS " + hits + "/" + notes.Count + "  (META " + Mathf.CeilToInt(notes.Count * WinRatio) + ")", 170, 5, Pal.White, 1, true);
        if (feedbackT > 0 || over) c.TextCenter(feedback, 100, 60, feedbackColor, 2, true);
        if (t < 0) c.TextCenter("SETAS OU WASD NO TEMPO DA MUSICA", 100, 80, Pal.White, 1, true);
        if (combo >= 4) c.TextCenter("COMBO " + combo, 100, 90, Pal.Gold, 1, true);
    }
}
