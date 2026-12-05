using UnityEngine;

/// <summary>Escolha de personagem jogável. Bloqueados aparecem como silhueta com a dica de como liberar.</summary>
public class CharacterSelect : IScreen
{
    readonly string title;
    readonly System.Action<Face> onPick;
    readonly System.Action onBack;
    int sel;
    float t;

    static readonly string[] HowToUnlock =
    {
        "", "VENCA O TUCAO NO BAIRRO", "VENCA O LINEUZINHO NO BAIRRO", "VENCA O CACO NO BAIRRO",
        "VENCA O PROFESSOR RAIMUNDO", "VENCA O PAULAO NA FINAL", "VENCA MORDECAI E RIGBY (MISSAO)",
        "VENCA MORDECAI E RIGBY (MISSAO)", "VENCA O BAIANINHO EM COPACABANA",
        "VENCA O DARTH VADER EM LAS VEGAS", "VENCA O DOCTOR REY EM LAS VEGAS", "VENCA O SABOTAGE NA BATALHA DE RAP",
        "VENCA O SUPERMAN NO SALAO ESTRELA", "TERMINE O JOGO", "TERMINE O JOGO",
    };

    public CharacterSelect(string title, System.Action<Face> onPick, System.Action onBack)
    {
        this.title = title; this.onPick = onPick; this.onBack = onBack;
    }

    static int Count => Roster.All.Length;
    static int CellX(int i) => 14 + (i % 3) * 64;
    static int CellY(int i) => 26 + (i / 3) * 27;
    const int CellH = 25;

    public void Update(float dt)
    {
        t += dt;
        int prev = sel;
        if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D)) sel = (sel + 1) % Count;
        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A)) sel = (sel + Count - 1) % Count;
        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S)) sel = (sel + 3) % Count;
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W)) sel = (sel + Count - 3) % Count;
        bool click = false;
        for (int i = 0; i < Count; i++)
        {
            var m = Game.I.Mouse;
            if (m.x >= CellX(i) && m.x < CellX(i) + 60 && m.y >= CellY(i) && m.y < CellY(i) + CellH)
            {
                if (Game.I.MouseMoved) sel = i;
                if (Game.I.Clicked && sel == i) click = true;
            }
        }
        if (prev != sel) Game.I.Sfx.Play(Game.I.Sfx.blip);
        if (click || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space)) Pick();
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Q)) onBack();
    }

    public void DebugPick(int i) { sel = i; Pick(); }

    void Pick()
    {
        var f = Roster.All[sel].face;
        if (!Roster.IsUnlocked(f)) { Game.I.Sfx.Play(Game.I.Sfx.miss); return; }
        Game.I.Sfx.Play(Game.I.Sfx.power);
        onPick(f);
    }

    public void Draw(PixelCanvas c)
    {
        Art.BarRoom(c, t);
        c.Darken(0, 0, 320, 180, 160);
        c.TextCenter(title, 160, 6, Pal.Yellow, 2);
        for (int i = 0; i < Count; i++)
        {
            var (f, ab) = Roster.All[i];
            bool open = Roster.IsUnlocked(f), on = i == sel;
            int x = CellX(i), y = CellY(i);
            c.Box(x, y, 60, CellH, on ? Pal.Navy : Pal.A(Pal.Black, 210), on ? Pal.Yellow : open ? Pal.DarkGray : Pal.A(Pal.DarkGray, 120));
            if (open) Art.Portrait(c, f, x + 3, y + 2, 1, on && (int)(t * 6) % 2 == 0);
            else { c.Rect(x + 4, y + 2, 16, 20, Pal.A(Pal.Black, 255)); c.Text("?", x + 10, y + 9, Pal.Gray); }
            string shortName = open ? Roster.DisplayName(f).Split(' ')[0] : "???";
            c.Text(shortName.Length > 9 ? shortName.Substring(0, 9) : shortName, x + 22, y + 9, on ? Pal.Yellow : Pal.White);
        }
        var (sf, sab) = Roster.All[sel];
        bool sopen = Roster.IsUnlocked(sf);
        c.Box(208, 30, 106, 116, Pal.A(Pal.Navy, 230), Pal.Yellow);
        if (sopen)
        {
            Art.Portrait(c, sf, 234, 36, 3, (int)(t * 4) % 3 == 0);
            c.TextCenter(sab.name, 261, 108, Pal.Cyan);
            foreach (var (line, k) in WithIndex(PixelCanvas.Wrap(sab.desc, 24))) c.TextCenter(line, 261, 118 + k * 8, Pal.White);
        }
        else
        {
            c.TextCenter("BLOQUEADO", 261, 70, Pal.Red);
            foreach (var (line, k) in WithIndex(PixelCanvas.Wrap(HowToUnlock[sel], 24))) c.TextCenter(line, 261, 86 + k * 8, Pal.White);
        }
        c.TextCenter("SETAS: ESCOLHER   ENTER: JOGAR   ESC: VOLTAR", 160, 170, Pal.A(Pal.White, 210));
    }

    static System.Collections.Generic.IEnumerable<(string, int)> WithIndex(System.Collections.Generic.IEnumerable<string> lines)
    {
        int k = 0;
        foreach (var l in lines) yield return (l, k++);
    }
}
