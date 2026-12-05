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
        (Cast.Kratos, 0.025f, 18), (Cast.AnaMaria, 0.03f, 20), (Cast.Renato, 0.024f, 18), (Cast.Saltitao, 0.018f, 17), (Cast.Mion, 0.012f, 15), (Cast.Baianinho, 0.01f, 15),
        (Cast.Vader, 0.011f, 16), (Cast.Rey, 0.009f, 15), (Cast.Sabotage, 0.03f, 20), (Cast.Superman, 0.013f, 17), (Cast.Coringa, 0.008f, 15), (Cast.Batman, 0.012f, 18),
        (Cast.Pinguim, 0.0095f, 15), (Cast.Ras, 0.0085f, 15), (Cast.Harley, 0.008f, 14), (Cast.DuasCaras, 0.0072f, 14), (Cast.Strange, 0.006f, 13),
        (Cast.Jason, 0.01f, 15), (Cast.Croc, 0.012f, 16), (Cast.Catwoman, 0.009f, 15),
    };

    Face player = Cast.Acostinho;

    int sel;
    float t;

    public void DebugStart(int i) { sel = i; Play(); }

    public void Update(float dt)
    {
        t += dt;
        Game.I.Music.Play(Song.Menu, 0.8f, true);
        int prev = sel;
        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S)) sel = (sel + 1) % Rivals.Length;
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W)) sel = (sel + Rivals.Length - 1) % Rivals.Length;
        if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D)) sel = Mathf.Min(sel + PerColumn, Rivals.Length - 1);
        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A)) sel = Mathf.Max(sel - PerColumn, 0);
        bool click = false;
        for (int i = 0; i < Rivals.Length; i++)
            if (Mathf.Abs(Game.I.Mouse.y - (RowY(i) + 3)) < 5 && Game.I.Mouse.x > RowX(i) && Game.I.Mouse.x < RowX(i) + RowW)
            {
                if (Game.I.MouseMoved) sel = i;
                if (Game.I.Clicked && sel == i) click = true;
            }
        if (prev != sel) Game.I.Sfx.Play(Game.I.Sfx.blip);
        if (click || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space)) Play();
        if (Input.GetKeyDown(KeyCode.C) || Input.GetKeyDown(KeyCode.Tab))
            Game.I.SetScreen(new CharacterSelect("TREINO: SEU PERSONAGEM", f => { player = f; Game.I.SetScreen(this); }, () => Game.I.SetScreen(this)));
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Q)) Game.I.GoToMenu();
    }

    const int PerColumn = 10;
    static int RowY(int i) => 46 + (i % PerColumn) * 9;
    static int RowX(int i) => 4 + (i / PerColumn) * 74;
    const int RowW = 72;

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
        }, player));
    }

    public void Draw(PixelCanvas c)
    {
        Art.BarRoom(c, t);
        c.Darken(0, 0, 320, 180, 140);
        c.TextCenter("MODO TREINO", 160, 14, Pal.Yellow, 2);
        c.TextCenter("ESCOLHA O ADVERSARIO. 3 PODERES ALEATORIOS, SEM VALER DINHEIRO.", 160, 34, Pal.Cyan);
        for (int i = 0; i < Rivals.Length; i++)
        {
            bool on = i == sel;
            int y = RowY(i);
            int x = RowX(i);
            c.Box(x, y - 2, RowW, 9, on ? Pal.Navy : Pal.A(Pal.Black, 200), on ? Pal.Yellow : Pal.DarkGray);
            string name = Rivals[i].face == Cast.Mordecai ? "MORDECAI" : Rivals[i].face.name.ToUpperInvariant();
            c.Text(name.Length > 11 ? name.Substring(0, 11) : name, x + 3, y, on ? Pal.Yellow : Pal.White);
            int stars = 5 - Mathf.RoundToInt(Rivals[i].error / 0.02f) + 1;
            c.Text(new string('*', Mathf.Clamp(stars, 1, 5)), x + RowW - 3 - Mathf.Clamp(stars, 1, 5) * 4, y, Pal.Gold);
        }
        Art.Portrait(c, Rivals[sel].face, 236, 52, 3, (int)(t * 5) % 3 == 0);
        c.TextCenter("VOCE JOGA COM: " + Roster.DisplayName(player) + " (" + Roster.AbilityOf(player).name + ")   C: TROCAR", 160, 148, Pal.Lime);
        c.TextCenter("ENTER: JOGAR    ESC: MENU", 160, 160, Pal.A(Pal.White, 200));
    }
}
