using UnityEngine;

/// <summary>Uma roupa do Acostinho: cores da camisa e da calça, estampa e acessório.</summary>
public class Outfit
{
    public string name, desc;
    public int price;
    public Color32 shirt, pants;
    public Pattern pattern;
    public Hat hat;
}

public enum Pattern { Retro, Plain, Floral, Suit, Collar, Tank, Bare, LabCoat }
public enum Hat { None, Cap, Straw, RickHair }

/// <summary>Guarda-roupa do Acostinho: roupas compradas com a caixinha e a roupa em uso.</summary>
public static class Outfits
{
    public static readonly Outfit[] All =
    {
        new Outfit { name = "CAMISA ESTAMPADA", desc = "Marrom de losangos e calca mostarda. A de sempre.", price = 0,
            shirt = new Color32(120, 62, 30, 255), pants = new Color32(214, 170, 60, 255), pattern = Pattern.Retro },
        new Outfit { name = "CAMISA FLORIDA", desc = "Estampa de gringo em Copacabana.", price = 40,
            shirt = new Color32(60, 140, 210, 255), pants = new Color32(230, 220, 190, 255), pattern = Pattern.Floral },
        new Outfit { name = "CAMISA CANARINHO", desc = "Amarela com gola verde. Dia de jogo.", price = 80,
            shirt = new Color32(250, 214, 40, 255), pants = new Color32(30, 60, 160, 255), pattern = Pattern.Collar },
        new Outfit { name = "REGATA E BONE", desc = "Visual de pelada de domingo.", price = 60,
            shirt = new Color32(240, 240, 240, 255), pants = new Color32(40, 40, 46, 255), pattern = Pattern.Tank, hat = Hat.Cap },
        new Outfit { name = "TERNO DE TAXISTA", desc = "Para buscar passageiro no aeroporto.", price = 120,
            shirt = new Color32(36, 36, 44, 255), pants = new Color32(36, 36, 44, 255), pattern = Pattern.Suit },
        new Outfit { name = "SUNGA E CHAPEU", desc = "Pronto para o posto 6.", price = 50,
            shirt = Pal.Skin, pants = new Color32(40, 120, 220, 255), pattern = Pattern.Bare, hat = Hat.Straw },
        new Outfit { name = "RICK SANCHEZ (LENDARIA)", desc = "Jaleco e cabelo espetado. Premio lendario.", price = -1,
            shirt = new Color32(236, 240, 244, 255), pants = new Color32(120, 96, 70, 255), pattern = Pattern.LabCoat, hat = Hat.RickHair },
    };

    public const int Legendary = 6;

    /// <summary>Libera a roupa lendária (prêmio por completar todas as conquistas).</summary>
    public static void UnlockLegendary() { owned |= 1 << Legendary; Save(); }

    static int owned = 1, equipped;

    /// <summary>Roupa mostrada no provador; quando nula vale a roupa vestida.</summary>
    public static int? Preview;

    public static Outfit Current => All[Mathf.Clamp(Preview ?? equipped, 0, All.Length - 1)];
    public static int Equipped => equipped;
    public static bool Owns(int i) => (owned & (1 << i)) != 0;

    public static void Load()
    {
        owned = PlayerPrefs.GetInt("outfits", 1) | 1;
        equipped = PlayerPrefs.GetInt("outfit", 0);
        Apply();
    }

    static void Save()
    {
        Apply();
        if (Game.I.Testing) return;
        PlayerPrefs.SetInt("outfits", owned);
        PlayerPrefs.SetInt("outfit", equipped);
        PlayerPrefs.Save();
    }

    /// <summary>A cor da camisa também vale para o retrato desenhado e o boneco.</summary>
    static void Apply() => Cast.Acostinho.shirt = Current.shirt;

    public static void Equip(int i) { if (Owns(i)) { equipped = i; Save(); } }

    public static bool Buy(int i)
    {
        if (Owns(i) || All[i].price < 0 || Game.I.TaxiCash < All[i].price) return false;
        Game.I.AddTaxiCash(-All[i].price);
        owned |= 1 << i;
        equipped = i;
        Save();
        return true;
    }

    /// <summary>Detalhes da roupa por cima do boneco 12x22 (estampa, gola, terno, chapéu).</summary>
    /// <summary>Estampa e chapéu da roupa atual sobre o boneco 14x26 (coordenadas do WalkerBody).</summary>
    public static void Overlay(PixelCanvas c, int x, int headY, int torsoY, int legY, int py, int dir)
    {
        var o = Current;
        bool front = dir == 0, side = dir >= 2;
        switch (o.pattern)
        {
            case Pattern.Retro:
                var dia = new Color32(220, 170, 90, 255); var dot = new Color32(60, 30, 16, 255);
                for (int yy = torsoY + 1; yy < legY - 1; yy += 3)
                    for (int xx = x + 3 + (yy / 3 % 2); xx < x + 12; xx += 3) { c.Set(xx, yy, dia); c.Set(xx, yy + 1, dot); }
                if (!side) { c.Set(x, torsoY + 2, dia); c.Set(x + 1, torsoY + 4, dia); c.Set(x + 12, torsoY + 3, dia); c.Set(x + 13, torsoY + 1, dia); }
                if (front) { c.Rect(x + 6, torsoY, 2, 3, new Color32(222, 160, 110, 255)); c.Set(x + 5, torsoY, dia); c.Set(x + 8, torsoY, dia); }
                c.Rect(x + 2, legY - 1, 10, 1, new Color32(90, 50, 24, 255)); if (front) c.Set(x + 7, legY - 1, Pal.Gold);
                var sw = new Color32(250, 220, 140, 255);
                for (int yy = legY + 1; yy < py - 3; yy += 2) { c.Set(x + 4, yy, sw); c.Set(x + 9, yy + 1, sw); }
                break;
            case Pattern.Floral:
                c.Set(x + 3, torsoY + 2, Pal.Pink); c.Set(x + 8, torsoY + 3, Pal.Yellow); c.Set(x + 5, torsoY + 5, Pal.Yellow); c.Set(x + 10, torsoY + 6, Pal.Pink); c.Set(x + 4, torsoY + 7, Pal.Pink);
                break;
            case Pattern.Collar:
                if (!side) c.Rect(x + 4, torsoY, 6, 1, Pal.Green);
                c.Rect(x, torsoY + 1, 2, 1, Pal.Green); c.Rect(x + 12, torsoY + 1, 2, 1, Pal.Green);
                break;
            case Pattern.Suit:
                if (front) { c.Rect(x + 5, torsoY, 4, 6, Pal.White); c.Rect(x + 6, torsoY + 1, 2, 5, Pal.Red); }
                break;
            case Pattern.Tank:
                if (!side) { c.Rect(x, torsoY + 1, 2, 5, Pal.Skin); c.Rect(x + 12, torsoY + 1, 2, 5, Pal.Skin); }
                break;
            case Pattern.LabCoat:
                // jaleco branco aberto sobre camisa azul-clara, calça marrom
                if (front) { c.Rect(x + 5, torsoY, 4, legY - torsoY - 1, new Color32(150, 200, 230, 255)); c.Set(x + 4, torsoY + 1, new Color32(200, 204, 210, 255)); c.Set(x + 9, torsoY + 1, new Color32(200, 204, 210, 255)); }
                c.Rect(x + 1, legY - 1, 12, 3, o.shirt);
                if (front) { c.Set(x + 6, headY + 8, new Color32(160, 220, 120, 255)); c.Set(x + 6, headY + 9, new Color32(160, 220, 120, 255)); }
                break;
            case Pattern.Bare:
                if (front) { c.Set(x + 5, torsoY + 3, Pal.SkinDark); c.Set(x + 8, torsoY + 3, Pal.SkinDark); }
                break;
        }
        switch (o.hat)
        {
            case Hat.Cap:
                c.Rect(x + 2, headY - 1, 10, 4, Pal.Red); if (dir != 1) c.Rect(dir == 2 ? x : dir == 3 ? x + 9 : x + 3, headY + 2, dir >= 2 ? 5 : 8, 1, Pal.DarkRed);
                break;
            case Hat.Straw:
                c.Rect(x, headY + 1, 14, 1, new Color32(220, 190, 110, 255)); c.Rect(x + 2, headY - 3, 10, 4, new Color32(236, 206, 120, 255));
                c.Rect(x + 2, headY, 10, 1, Pal.Red);
                break;
            case Hat.RickHair:
                // cabelo azul-acinzentado espetado para cima, monocelha
                var rh = new Color32(170, 206, 230, 255);
                c.Rect(x + 3, headY - 1, 8, 3, rh);
                for (int k = 0; k < 5; k++) { c.Rect(x + 2 + k * 2, headY - 4 + k % 2, 2, 3, rh); }
                c.Rect(x + 1, headY + 1, 2, 3, rh); c.Rect(x + 11, headY + 1, 2, 3, rh);
                if (dir != 1) c.Rect(x + 4, headY + 3, 6, 1, new Color32(120, 150, 170, 255));
                break;
        }
    }
}

/// <summary>Guarda-roupa: compra e veste roupas, com prévia grande do Acostinho.</summary>
public class Wardrobe : IScreen
{
    readonly System.Action onDone;
    readonly string title;
    int sel = Outfits.Equipped;
    float t, msgTime;
    string msg;

    public Wardrobe(string title, System.Action onDone) { this.title = title; this.onDone = onDone; }

    static int RowY(int i) => 28 + i * 19;

    public void Update(float dt)
    {
        t += dt; msgTime -= dt;
        int n = Outfits.All.Length;
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Q)) { onDone(); return; }
        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S)) { sel = (sel + 1) % n; Game.I.Sfx.Play(Game.I.Sfx.blip); }
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W)) { sel = (sel + n - 1) % n; Game.I.Sfx.Play(Game.I.Sfx.blip); }
        bool click = false;
        for (int i = 0; i < n; i++)
            if (Mathf.Abs(Game.I.Mouse.y - (RowY(i) + 8)) < 9 && Game.I.Mouse.x > 10 && Game.I.Mouse.x < 210)
            {
                if (Game.I.MouseMoved) sel = i;
                if (Game.I.Clicked && sel == i) click = true;
            }
        if (click || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.E)) Act();
    }

    void Act()
    {
        var o = Outfits.All[sel];
        if (Outfits.Owns(sel)) { Outfits.Equip(sel); Say("VESTIU: " + o.name); Game.I.Sfx.Play(Game.I.Sfx.blip); }
        else if (o.price < 0) { Say("LENDARIA: LIBERE TODAS AS CONQUISTAS."); Game.I.Sfx.Play(Game.I.Sfx.miss); }
        else if (Outfits.Buy(sel)) { Say("COMPROU: " + o.name + "!"); Game.I.Sfx.Play(Game.I.Sfx.win); }
        else { Say("FALTA R$ " + (o.price - Game.I.TaxiCash) + " NA CAIXINHA."); Game.I.Sfx.Play(Game.I.Sfx.miss); }
    }

    void Say(string s) { msg = s; msgTime = 2.5f; }

    public void Draw(PixelCanvas c)
    {
        c.Rect(0, 0, 320, 180, new Color32(70, 50, 80, 255));
        for (int x = 0; x < 320; x += 10) c.Rect(x, 0, 1, 180, new Color32(80, 58, 92, 255));
        c.Rect(0, 0, 320, 24, new Color32(120, 40, 90, 255));
        c.TextCenter(title, 160, 4, Pal.Yellow, 2);
        c.Text("CAIXINHA R$ " + Game.I.TaxiCash, 4, 17, Pal.Gold);
        for (int i = 0; i < Outfits.All.Length; i++)
        {
            var o = Outfits.All[i];
            bool on = i == sel;
            int y = RowY(i);
            c.Box(10, y, 200, 18, on ? Pal.Navy : new Color32(50, 36, 60, 255), on ? Pal.Yellow : Pal.DarkGray);
            c.Rect(14, y + 4, 10, 10, o.shirt); c.Rect(14, y + 11, 10, 3, o.pants);
            c.Text(o.name, 30, y + 3, on ? Pal.Yellow : Pal.White);
            c.Text(o.desc, 30, y + 10, Pal.Gray);
            string tag = Outfits.Equipped == i ? "VESTIDO" : Outfits.Owns(i) ? "SEU" : o.price < 0 ? "BLOQUEADA" : "R$ " + o.price;
            var col = Outfits.Equipped == i ? Pal.Lime : Outfits.Owns(i) ? Pal.Cyan : (Game.I.TaxiCash >= o.price ? Pal.Gold : Pal.Red);
            c.Text(tag, 206 - PixelCanvas.TextWidth(PixelCanvas.Clean(tag)), y + 3, col);
        }
        DrawPreview(c, sel, 238, 40);
        if (msgTime > 0) c.TextCenter(msg, 160, 164, Pal.Yellow);
        else c.TextCenter("ENTER: COMPRAR/VESTIR   ESC: SAIR", 160, 166, Pal.Cream);
    }

    /// <summary>Desenha o boneco com a roupa escolhida num canto e copia ampliado para o provador.</summary>
    static void DrawPreview(PixelCanvas c, int outfit, int x, int y)
    {
        c.Box(x - 6, y - 6, 76, 124, new Color32(240, 220, 190, 255), Pal.WoodDark);
        const int sx = 10, sy = 178;
        var key = new Color32(255, 0, 255, 255);
        c.Rect(sx - 8, sy - 26, 16, 28, key);
        var keepShirt = Cast.Acostinho.shirt;
        Outfits.Preview = outfit;
        Cast.Acostinho.shirt = Outfits.Current.shirt;
        Overworld.Walker(c, Cast.Acostinho, sx, sy, 0, 0);
        Outfits.Preview = null;
        Cast.Acostinho.shirt = keepShirt;
        for (int py = 0; py < 26; py++)
            for (int px = 0; px < 16; px++)
            {
                var col = c.Get(sx - 8 + px, sy - 26 + py);
                if (col.r == 255 && col.g == 0 && col.b == 255) continue;
                c.Rect(x + px * 4, y + py * 4, 4, 4, col);
            }
        c.Rect(sx - 8, sy - 26, 16, 28, new Color32(70, 50, 80, 255));
    }
}
