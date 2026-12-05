using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Loja de tacos: cada loja tem seu catálogo (Seu Juju no bairro, Tacos da Orla em Copacabana).
/// Os tacos de prêmio aparecem nas duas lojas depois de ganhos, para equipar.
/// Painel ao lado mostra os atributos do taco escolhido.
/// </summary>
public class CueShop : IScreen
{
    readonly System.Action onDone;
    readonly int shop;
    readonly List<int> list = new List<int>();
    int sel;
    float t;
    string msg; float msgTime;

    public CueShop(System.Action onDone, int shop = 0)
    {
        this.onDone = onDone;
        this.shop = shop;
        for (int i = 0; i < Cues.All.Length; i++)
        {
            var c = Cues.All[i];
            if (c.shop == shop || (c.shop == -1 && Game.I.OwnsCue(i)) || (shop >= 1 && i == 0)) list.Add(i);
        }
        sel = Mathf.Max(0, list.IndexOf(Game.I.EquippedCue));
    }

    string Title => shop == 2 ? "TACOS DO STRIP" : shop == 1 ? "TACOS DA ORLA" : "TACOS DO SEU JUJU";

    static int RowY(int i) => 32 + i * 19;

    public void Update(float dt)
    {
        t += dt; msgTime -= dt;
        int n = list.Count;
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Backspace) || Input.GetKeyDown(KeyCode.Q)) { onDone(); return; }
        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S)) { sel = (sel + 1) % n; Game.I.Sfx.Play(Game.I.Sfx.blip); }
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W)) { sel = (sel + n - 1) % n; Game.I.Sfx.Play(Game.I.Sfx.blip); }
        bool click = false;
        for (int i = 0; i < n; i++)
            if (Mathf.Abs(Game.I.Mouse.y - (RowY(i) + 8)) < 9 && Game.I.Mouse.x > 6 && Game.I.Mouse.x < 196)
            {
                if (Game.I.MouseMoved) sel = i;
                if (Game.I.Clicked && sel == i) click = true;
            }
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.E) || click) Act();
    }

    void Act()
    {
        int idx = list[sel];
        var cue = Cues.All[idx];
        if (Game.I.OwnsCue(idx)) { Game.I.EquipCue(idx); Say("EQUIPADO: " + cue.name); Game.I.Sfx.Play(Game.I.Sfx.blip); }
        else if (cue.price < 0) { Say("ESSE SO SE GANHA. NAO ESTA A VENDA!"); Game.I.Sfx.Play(Game.I.Sfx.miss); }
        else if (Game.I.BuyCue(idx)) { Say("COMPROU: " + cue.name + "!"); Game.I.Sfx.Play(Game.I.Sfx.win); }
        else { Say("FALTA R$ " + (cue.price - Game.I.TaxiCash) + ". BORA FAZER CORRIDA!"); Game.I.Sfx.Play(Game.I.Sfx.miss); }
    }

    void Say(string s) { msg = s; msgTime = 2.5f; }

    public void Draw(PixelCanvas c)
    {
        c.Rect(0, 0, 320, 180, shop == 2 ? new Color32(30, 16, 40, 255) : shop == 1 ? new Color32(30, 50, 80, 255) : new Color32(60, 40, 36, 255));
        for (int x = 0; x < 320; x += 12) c.Rect(x, 0, 1, 180, shop == 2 ? new Color32(60, 20, 80, 255) : shop == 1 ? new Color32(36, 60, 92, 255) : new Color32(70, 48, 42, 255));
        c.Rect(0, 0, 320, 26, shop == 2 ? new Color32(160, 20, 120, 255) : shop == 1 ? new Color32(20, 110, 160, 255) : Pal.DarkRed);
        c.TextCenter(Title, 160, 3, Pal.Yellow, 2);
        c.TextCenter("CAIXINHA DO TAXI: R$ " + Game.I.TaxiCash, 160, 17, Pal.Gold, 1);

        for (int i = 0; i < list.Count; i++)
        {
            int idx = list[i];
            var cue = Cues.All[idx];
            int y = RowY(i);
            bool on = i == sel;
            c.Box(6, y, 190, 17, on ? Pal.Navy : Pal.A(Pal.Black, 160), on ? Pal.Yellow : Pal.DarkGray);
            Cues.DrawFlat(c, cue, 10, y + 7, 30 + (on ? Mathf.RoundToInt(Mathf.Sin(t * 6) * 2) : 0));
            c.Text(cue.name.Replace("TACO ", ""), 46, y + 3, on ? Pal.Yellow : Pal.White);
            string tag = Game.I.EquippedCue == idx ? "EM USO" : Game.I.OwnsCue(idx) ? "SEU" : cue.price < 0 ? "PREMIO" : "R$ " + cue.price;
            var tagCol = Game.I.EquippedCue == idx ? Pal.Lime : Game.I.OwnsCue(idx) ? Pal.Cyan : cue.price < 0 ? Pal.Purple : (Game.I.TaxiCash >= cue.price ? Pal.Gold : Pal.Red);
            c.Text(tag, 46, y + 10, tagCol);
        }

        // painel de atributos
        var s = Cues.All[list[sel]];
        c.Box(202, 32, 112, 126, Pal.A(Pal.Black, 200), Pal.Yellow);
        c.TextCenter(s.name.Replace("TACO ", ""), 258, 37, Pal.Yellow);
        Cues.DrawFlat(c, s, 212, 50, 90);
        int k = 0;
        foreach (var l in PixelCanvas.Wrap(s.desc, 25)) c.Text(l, 207, 60 + 8 * k++, Pal.Gray);
        Bar(c, "MIRA", s.Aim, 92, Pal.Cyan);
        Bar(c, "FORCA", s.Power, 106, Pal.Red);
        Bar(c, "EFEITO", s.Spin, 120, Pal.Purple);
        Bar(c, "CONTROLE", s.Control, 134, Pal.Lime);

        if (msgTime > 0) c.TextCenter(msg, 160, 164, Pal.Yellow, 1);
        else c.TextCenter("ENTER: COMPRAR/USAR   ESC: SAIR", 160, 166, Pal.Cream, 1);
    }

    static void Bar(PixelCanvas c, string label, float v, int y, Color32 col)
    {
        c.Text(label, 207, y, Pal.White);
        c.Rect(250, y, 58, 6, Pal.A(Pal.White, 40));
        int w = Mathf.RoundToInt(58 * v);
        c.Rect(250, y, w, 6, col);
        for (int x = 250; x < 308; x += 6) c.Rect(x, y, 1, 6, Pal.A(Pal.Black, 120));
    }
}
