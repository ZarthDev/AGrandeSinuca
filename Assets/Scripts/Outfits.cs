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

public enum Pattern { Plain, Floral, Suit, Collar, Tank, Bare }
public enum Hat { None, Cap, Straw }

/// <summary>Guarda-roupa do Acostinho: roupas compradas com a caixinha e a roupa em uso.</summary>
public static class Outfits
{
    public static readonly Outfit[] All =
    {
        new Outfit { name = "CAMISA LARANJA", desc = "A de sempre. Cheiro de taxi novo.", price = 0,
            shirt = new Color32(226, 96, 60, 255), pants = new Color32(50, 60, 110, 255) },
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
    };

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
        if (Owns(i) || Game.I.TaxiCash < All[i].price) return false;
        Game.I.AddTaxiCash(-All[i].price);
        owned |= 1 << i;
        equipped = i;
        Save();
        return true;
    }

    /// <summary>Detalhes da roupa por cima do boneco 12x22 (estampa, gola, terno, chapéu).</summary>
    public static void Overlay(PixelCanvas c, int x, int y, int dir, int step)
    {
        var o = Current;
        switch (o.pattern)
        {
            case Pattern.Floral:
                c.Set(x + 2, y + 10, Pal.Pink); c.Set(x + 7, y + 11, Pal.Yellow); c.Set(x + 4, y + 13, Pal.Yellow); c.Set(x + 9, y + 13, Pal.Pink);
                break;
            case Pattern.Collar:
                c.Rect(x + 4, y + 9, 4, 1, Pal.Green); c.Rect(x + 1, y + 9, 2, 1, Pal.Green); c.Rect(x + 9, y + 9, 2, 1, Pal.Green);
                break;
            case Pattern.Suit:
                c.Rect(x + 5, y + 9, 2, 5, Pal.White); c.Set(x + 5, y + 10, Pal.Red); c.Set(x + 5, y + 11, Pal.Red);
                break;
            case Pattern.Tank:
                c.Rect(x + 1, y + 9, 2, 3, Pal.Skin); c.Rect(x + 9, y + 9, 2, 3, Pal.Skin);
                break;
            case Pattern.Bare:
                c.Rect(x + 4, y + 11, 1, 1, Pal.SkinDark); c.Rect(x + 7, y + 11, 1, 1, Pal.SkinDark);
                break;
        }
        switch (o.hat)
        {
            case Hat.Cap:
                c.Rect(x + 2, y - 1, 8, 3, Pal.Red); c.Rect(dir == 2 ? x : x + 6, y + 1, 5, 1, Pal.DarkRed);
                break;
            case Hat.Straw:
                c.Rect(x, y + 1, 12, 1, new Color32(220, 190, 110, 255)); c.Rect(x + 2, y - 2, 8, 3, new Color32(236, 206, 120, 255));
                c.Rect(x + 2, y, 8, 1, Pal.Red);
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

    static int RowY(int i) => 32 + i * 20;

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
            string tag = Outfits.Equipped == i ? "VESTIDO" : Outfits.Owns(i) ? "SEU" : "R$ " + o.price;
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
