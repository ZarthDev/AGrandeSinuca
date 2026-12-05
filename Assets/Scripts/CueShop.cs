using UnityEngine;

/// <summary>Loja de tacos do bairro: compra com a caixinha do táxi e escolhe o taco da vez.</summary>
public class CueShop : IScreen
{
    readonly System.Action onDone;
    int sel;
    float t;
    string msg; float msgTime;

    public CueShop(System.Action onDone)
    {
        this.onDone = onDone;
        sel = Game.I.EquippedCue;
    }

    static int RowY(int i) => 40 + i * 24;

    public void Update(float dt)
    {
        t += dt; msgTime -= dt;
        int n = Cues.All.Length;
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Backspace)) { onDone(); return; }
        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S)) { sel = (sel + 1) % n; Game.I.Sfx.Play(Game.I.Sfx.blip); }
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W)) { sel = (sel + n - 1) % n; Game.I.Sfx.Play(Game.I.Sfx.blip); }
        bool click = false;
        for (int i = 0; i < n; i++)
            if (Mathf.Abs(Game.I.Mouse.y - (RowY(i) + 9)) < 11 && Game.I.Mouse.x > 20 && Game.I.Mouse.x < 300)
            {
                if (Game.I.MouseMoved) sel = i;
                if (Game.I.Clicked && sel == i) click = true;
            }
        if (Game.I.Clicked && Game.I.Mouse.y > 160) { onDone(); return; }
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.E) || click) Act();
    }

    void Act()
    {
        var cue = Cues.All[sel];
        if (Game.I.OwnsCue(sel)) { Game.I.EquipCue(sel); Say("EQUIPADO: " + cue.name); Game.I.Sfx.Play(Game.I.Sfx.blip); }
        else if (cue.price < 0) { Say("SO GANHANDO DO BAIANINHO DE MAUA!"); Game.I.Sfx.Play(Game.I.Sfx.miss); }
        else if (Game.I.BuyCue(sel)) { Say("COMPROU: " + cue.name + "!"); Game.I.Sfx.Play(Game.I.Sfx.win); }
        else { Say("FALTA R$ " + (cue.price - Game.I.TaxiCash) + ". BORA FAZER CORRIDA!"); Game.I.Sfx.Play(Game.I.Sfx.miss); }
    }

    void Say(string s) { msg = s; msgTime = 2.5f; }

    public void Draw(PixelCanvas c)
    {
        c.Rect(0, 0, 320, 180, new Color32(60, 40, 36, 255));
        for (int x = 0; x < 320; x += 12) c.Rect(x, 0, 1, 180, new Color32(70, 48, 42, 255));
        c.Rect(0, 0, 320, 30, Pal.DarkRed);
        c.TextCenter("TACOS DO SEU JUJU", 160, 4, Pal.Yellow, 2);
        c.TextCenter("CAIXINHA DO TAXI: R$ " + Game.I.TaxiCash, 160, 20, Pal.Gold, 1);
        for (int i = 0; i < Cues.All.Length; i++)
        {
            var cue = Cues.All[i];
            int y = RowY(i);
            bool on = i == sel;
            c.Box(20, y, 280, 21, on ? Pal.Navy : new Color32(40, 30, 30, 255), on ? Pal.Yellow : Pal.DarkGray);
            Cues.DrawFlat(c, cue, 26, y + 4, 60 + (on ? Mathf.RoundToInt(Mathf.Sin(t * 6) * 2) : 0));
            c.Text(cue.name, 98, y + 3, on ? Pal.Yellow : Pal.White);
            c.Text(cue.desc, 98, y + 12, Pal.Gray);
            string tag = Game.I.EquippedCue == i ? "EM USO" : Game.I.OwnsCue(i) ? "SEU" : cue.price < 0 ? "LENDARIO" : "R$ " + cue.price;
            var tagCol = Game.I.EquippedCue == i ? Pal.Lime : Game.I.OwnsCue(i) ? Pal.Cyan : (Game.I.TaxiCash >= cue.price ? Pal.Gold : Pal.Red);
            c.Text(tag, 294 - PixelCanvas.TextWidth(PixelCanvas.Clean(tag)), y + 3, tagCol);
        }
        if (msgTime > 0) c.TextCenter(msg, 160, 160, Pal.Yellow, 1);
        else c.TextCenter("ENTER: COMPRAR/USAR   ESC: SAIR", 160, 164, Pal.Cream, 1);
    }
}
