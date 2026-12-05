using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Modo treino: escolhe qualquer adversário e joga uma partida de bola 8 sem valer dinheiro,
/// com três poderes aleatórios na sacola. A sacola da campanha é guardada e devolvida depois.
/// </summary>
public class Training : IScreen
{
    static readonly (Face face, float error, float clock)[] Rivals =
    {
        (Cast.Tucao, 0.09f, 30), (Cast.Lineuzinho, 0.065f, 25), (Cast.Caco, 0.048f, 22),
        (Cast.Raimundo, 0.034f, 19), (Cast.Paulao, 0.02f, 16), (Cast.Mordecai, 0.04f, 22),
    };

    int sel;
    float t;

    public void DebugStart(int i) { sel = i; Play(); }

    public void Update(float dt)
    {
        t += dt;
        Game.I.Music.SetMood(0.8f, true);
        int prev = sel;
        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S)) sel = (sel + 1) % Rivals.Length;
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W)) sel = (sel + Rivals.Length - 1) % Rivals.Length;
        bool click = false;
        for (int i = 0; i < Rivals.Length; i++)
            if (Mathf.Abs(Game.I.Mouse.y - (RowY(i) + 3)) < 6 && Game.I.Mouse.x > 60 && Game.I.Mouse.x < 200)
            {
                if (Game.I.MouseMoved) sel = i;
                if (Game.I.Clicked && sel == i) click = true;
            }
        if (prev != sel) Game.I.Sfx.Play(Game.I.Sfx.blip);
        if (click || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space)) Play();
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Q)) Game.I.GoToMenu();
    }

    static int RowY(int i) => 52 + i * 14;

    void Play()
    {
        Game.I.Sfx.Play(Game.I.Sfx.power);
        var saved = new List<int>(Game.I.PendingPowers);
        Game.I.PendingPowers.Clear();
        for (int k = 0; k < 3; k++) Game.I.GivePower(Random.Range(0, Art.PowerNames.Length));
        var r = Rivals[sel];
        var info = new StageInfo { title = "TREINO: " + r.face.name.ToUpperInvariant(), rival = r.face, cpuError = r.error, shotClock = r.clock, prize = 0 };
        Game.I.SetScreen(new PoolGame(info, -1, (won, pts) =>
        {
            Game.I.PendingPowers.Clear();
            Game.I.PendingPowers.AddRange(saved);
            Game.I.SetScreen(this);
        }));
    }

    public void Draw(PixelCanvas c)
    {
        Art.BarRoom(c, t);
        c.Darken(0, 0, 320, 180, 140);
        c.TextCenter("MODO TREINO", 160, 14, Pal.Yellow, 2);
        c.TextCenter("ESCOLHA O ADVERSARIO. NAO VALE DINHEIRO, VALE ORGULHO.", 160, 34, Pal.Cyan);
        for (int i = 0; i < Rivals.Length; i++)
        {
            bool on = i == sel;
            int y = RowY(i);
            c.Box(64, y - 3, 136, 12, on ? Pal.Navy : Pal.A(Pal.Black, 200), on ? Pal.Yellow : Pal.DarkGray);
            string name = Rivals[i].face == Cast.Mordecai ? "MORDECAI E RIGBY" : Rivals[i].face.name;
            c.Text(name, 70, y, on ? Pal.Yellow : Pal.White);
            int stars = 5 - Mathf.RoundToInt(Rivals[i].error / 0.02f) + 1;
            c.Text(new string('*', Mathf.Clamp(stars, 1, 5)), 176, y, Pal.Gold);
        }
        Art.Portrait(c, Rivals[sel].face, 222, 52, 3, (int)(t * 5) % 3 == 0);
        c.TextCenter("3 PODERES ALEATORIOS A CADA PARTIDA", 160, 142, Pal.Lime);
        c.TextCenter("ENTER: JOGAR    ESC: MENU", 160, 160, Pal.A(Pal.White, 200));
    }
}
