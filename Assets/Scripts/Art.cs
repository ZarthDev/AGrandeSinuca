using UnityEngine;

public enum HairStyle { Slick, Bald, Bun, Curly, Cap, Short }

/// <summary>Descrição de um retrato 16x20 desenhado proceduralmente.</summary>
public class Face
{
    public string name;
    public Color32 skin = Pal.Skin, hair = Pal.Black, shirt = Pal.Blue, accent = Pal.Gold;
    public HairStyle style = HairStyle.Short;
    public bool mustache, glasses, bigLips, chain, doubleChin, earrings, blush, apron;
}

public static class Cast
{
    public static readonly Face Acostinho = new Face { name = "Acostinho", hair = new Color32(30, 22, 18, 255), style = HairStyle.Slick, mustache = true, chain = true, shirt = new Color32(226, 96, 60, 255) };
    public static readonly Face Bebela = new Face { name = "Bebela", hair = new Color32(246, 210, 90, 255), style = HairStyle.Curly, earrings = true, blush = true, bigLips = false, shirt = Pal.Pink };
    public static readonly Face Nene = new Face { name = "Dona Nene", hair = new Color32(200, 196, 204, 255), style = HairStyle.Bun, glasses = true, blush = true, shirt = new Color32(120, 170, 220, 255) };
    public static readonly Face Beicola = new Face { name = "Beicola", skin = new Color32(222, 160, 120, 255), hair = new Color32(90, 70, 60, 255), style = HairStyle.Bald, bigLips = true, doubleChin = true, apron = true, shirt = Pal.White };
    public static readonly Face Tucao = new Face { name = "Tucao", skin = new Color32(200, 140, 100, 255), hair = new Color32(40, 30, 24, 255), style = HairStyle.Cap, accent = Pal.Red, shirt = new Color32(60, 160, 90, 255) };
    public static readonly Face Lineuzinho = new Face { name = "Lineuzinho", hair = new Color32(70, 60, 56, 255), style = HairStyle.Short, glasses = true, mustache = true, shirt = new Color32(210, 210, 220, 255), accent = Pal.Navy };
    public static readonly Face Paulao = new Face { name = "Paulao da Kombi", skin = new Color32(150, 96, 64, 255), hair = new Color32(24, 18, 16, 255), style = HairStyle.Bald, mustache = true, chain = true, doubleChin = true, shirt = Pal.Purple };
}

public static class Art
{
    static void P(PixelCanvas c, int x, int y, int s, int gx, int gy, Color32 col) => c.Rect(x + gx * s, y + gy * s, s, s, col);
    static void PR(PixelCanvas c, int x, int y, int s, int gx, int gy, int gw, int gh, Color32 col) => c.Rect(x + gx * s, y + gy * s, gw * s, gh * s, col);

    /// <summary>Retrato 16x20 na escala s. talk alterna a boca, blink fecha os olhos.</summary>
    public static void Portrait(PixelCanvas c, Face f, int x, int y, int s, bool talk = false, bool blink = false, bool flip = false)
    {
        var shade = Color32.Lerp(f.skin, Pal.Black, 0.25f);
        var shirtDark = Color32.Lerp(f.shirt, Pal.Black, 0.3f);

        // corpo
        PR(c, x, y, s, 1, 15, 14, 5, f.shirt);
        PR(c, x, y, s, 2, 14, 12, 1, f.shirt);
        PR(c, x, y, s, 1, 18, 14, 2, shirtDark);
        if (f.apron) { PR(c, x, y, s, 4, 15, 8, 5, Pal.Cream); PR(c, x, y, s, 5, 17, 6, 1, Pal.Red); }
        // pescoço / decote aberto (estilo taxista malandro)
        PR(c, x, y, s, 7, 13, 2, 2, shade);
        if (f.chain) { PR(c, x, y, s, 6, 14, 4, 2, f.skin); PR(c, x, y, s, 6, 15, 4, 1, f.accent); P(c, x, y, s, 7, 16, f.skin); P(c, x, y, s, 8, 16, f.accent); }
        if (f.doubleChin) PR(c, x, y, s, 5, 12, 6, 2, shade);

        // cabeça
        PR(c, x, y, s, 5, 3, 6, 1, f.skin);
        PR(c, x, y, s, 4, 4, 8, 8, f.skin);
        PR(c, x, y, s, 5, 12, 6, 1, f.skin);
        P(c, x, y, s, 3, 7, f.skin); P(c, x, y, s, 12, 7, f.skin);
        P(c, x, y, s, 3, 8, shade); P(c, x, y, s, 12, 8, shade);
        PR(c, x, y, s, 11, 5, 1, 7, shade);

        // cabelo
        switch (f.style)
        {
            case HairStyle.Slick:
                PR(c, x, y, s, 4, 1, 8, 3, f.hair); PR(c, x, y, s, 3, 2, 2, 5, f.hair); PR(c, x, y, s, 11, 2, 2, 5, f.hair);
                PR(c, x, y, s, 5, 4, 3, 1, f.hair); P(c, x, y, s, 6, 1, Pal.Gray); P(c, x, y, s, 7, 1, Pal.Gray);
                break;
            case HairStyle.Bald:
                P(c, x, y, s, 6, 4, Color32.Lerp(f.skin, Pal.White, 0.4f));
                PR(c, x, y, s, 3, 5, 1, 3, f.hair); PR(c, x, y, s, 12, 5, 1, 3, f.hair);
                break;
            case HairStyle.Bun:
                PR(c, x, y, s, 6, 0, 4, 2, f.hair); PR(c, x, y, s, 4, 2, 8, 2, f.hair); PR(c, x, y, s, 3, 3, 2, 5, f.hair); PR(c, x, y, s, 11, 3, 2, 5, f.hair);
                break;
            case HairStyle.Curly:
                PR(c, x, y, s, 3, 0, 10, 4, f.hair); PR(c, x, y, s, 2, 2, 3, 12, f.hair); PR(c, x, y, s, 11, 2, 3, 12, f.hair);
                PR(c, x, y, s, 5, 4, 2, 1, f.hair); P(c, x, y, s, 9, 4, f.hair);
                P(c, x, y, s, 4, 1, Color32.Lerp(f.hair, Pal.White, 0.5f)); P(c, x, y, s, 12, 6, Color32.Lerp(f.hair, Pal.Black, 0.3f));
                break;
            case HairStyle.Cap:
                PR(c, x, y, s, 4, 1, 8, 3, f.accent); PR(c, x, y, s, 2, 4, 9, 1, Color32.Lerp(f.accent, Pal.Black, 0.3f));
                P(c, x, y, s, 7, 2, Pal.White); PR(c, x, y, s, 11, 4, 2, 3, f.hair);
                break;
            default:
                PR(c, x, y, s, 4, 2, 8, 2, f.hair); PR(c, x, y, s, 3, 3, 2, 4, f.hair); PR(c, x, y, s, 11, 3, 2, 4, f.hair);
                break;
        }

        // olhos e sobrancelhas
        PR(c, x, y, s, 5, 6, 2, 1, f.hair); PR(c, x, y, s, 9, 6, 2, 1, f.hair);
        if (blink) { PR(c, x, y, s, 5, 7, 2, 1, shade); PR(c, x, y, s, 9, 7, 2, 1, shade); }
        else
        {
            PR(c, x, y, s, 5, 7, 2, 1, Pal.White); PR(c, x, y, s, 9, 7, 2, 1, Pal.White);
            P(c, x, y, s, flip ? 5 : 6, 7, Pal.Black); P(c, x, y, s, flip ? 9 : 10, 7, Pal.Black);
        }
        if (f.glasses)
        {
            var g = Pal.Black;
            PR(c, x, y, s, 4, 6, 4, 1, g); PR(c, x, y, s, 8, 6, 4, 1, g);
            P(c, x, y, s, 4, 7, g); P(c, x, y, s, 7, 7, g); P(c, x, y, s, 8, 7, g); P(c, x, y, s, 11, 7, g);
            PR(c, x, y, s, 4, 8, 4, 1, g); PR(c, x, y, s, 8, 8, 4, 1, g);
        }
        // nariz
        PR(c, x, y, s, 7, 8, 1, 2, shade);
        if (f.blush) { P(c, x, y, s, 5, 9, Pal.Pink); P(c, x, y, s, 10, 9, Pal.Pink); }
        if (f.earrings) { P(c, x, y, s, 3, 9, Pal.Gold); P(c, x, y, s, 12, 9, Pal.Gold); }

        // boca
        var lip = f.bigLips ? new Color32(200, 80, 90, 255) : Pal.DarkRed;
        if (f.bigLips)
        {
            PR(c, x, y, s, 6, 10, 4, 1, lip);
            PR(c, x, y, s, 5, 11, 6, 1, talk ? Pal.Black : lip);
            PR(c, x, y, s, 6, 12, 4, 1, lip);
        }
        else if (talk) { PR(c, x, y, s, 6, 11, 3, 1, Pal.Black); P(c, x, y, s, 7, 12, Pal.DarkRed); }
        else PR(c, x, y, s, 6, 11, 3, 1, lip);
        if (f.mustache) { PR(c, x, y, s, 5, 10, 6, 1, f.hair); P(c, x, y, s, 4, 11, f.hair); P(c, x, y, s, 11, 11, f.hair); }
    }

    /// <summary>Táxi amarelo de 44x20 com o Acostinho ao volante.</summary>
    public static void Taxi(PixelCanvas c, int x, int y, float t, bool faceLeft = false)
    {
        int bob = ((int)(t * 12) % 2);
        y += bob;
        // sombra
        c.Rect(x + 2, y + 19 - bob, 40, 2, new Color32(0, 0, 0, 90));
        // carroceria
        c.Rect(x + 10, y + 2, 22, 7, Pal.Taxi);
        c.Rect(x + 1, y + 8, 42, 8, Pal.Taxi);
        c.Rect(x + 1, y + 15, 42, 1, Color32.Lerp(Pal.Taxi, Pal.Black, 0.35f));
        // faixa xadrez
        for (int i = 0; i < 20; i++) c.Rect(x + 2 + i * 2, y + 11 + (i % 2), 2, 1, Pal.Black);
        for (int i = 0; i < 20; i++) c.Rect(x + 2 + i * 2, y + 12 - (i % 2), 2, 1, Pal.White);
        // janelas
        c.Rect(x + 12, y + 3, 8, 5, Pal.Cyan); c.Rect(x + 22, y + 3, 8, 5, Pal.Cyan);
        // motorista
        int hx = faceLeft ? x + 14 : x + 24;
        c.Rect(hx, y + 4, 4, 4, Pal.Skin); c.Rect(hx, y + 3, 4, 2, Cast.Acostinho.hair); c.Rect(hx, y + 6, 4, 1, Cast.Acostinho.hair);
        // luminoso TAXI
        c.Rect(x + 16, y - 2, 10, 4, Pal.Red);
        c.Set(x + 18, y - 1, Pal.White); c.Set(x + 20, y - 1, Pal.White); c.Set(x + 22, y - 1, Pal.White);
        // faróis
        int front = faceLeft ? x + 1 : x + 41;
        int back = faceLeft ? x + 41 : x + 1;
        c.Rect(front, y + 9, 2, 2, Pal.White); c.Rect(back, y + 9, 2, 2, Pal.Red);
        // rodas
        for (int k = 0; k < 2; k++)
        {
            int wx = x + 10 + k * 22, wy = y + 16;
            c.Circle(wx, wy, 3.6f, Pal.Black);
            c.Circle(wx, wy, 1.5f, Pal.Gray);
            int spin = (int)(t * 20) % 4;
            c.Set(wx - 1 + (spin % 2) * 2 - 1, wy - 1 + (spin / 2) * 2 - 1, Pal.White);
        }
    }

    static uint Hash(int n)
    {
        uint h = (uint)n * 2654435761u;
        h ^= h >> 13; h *= 0x5bd1e995; h ^= h >> 15;
        return h;
    }

    static readonly string[] Signs = { "PASTEL", "BAR", "SALAO", "BOTECO", "PADARIA", "TAXI", "AÇOUGUE", "FARMACIA", "BICHO?" };
    static readonly Color32[] HouseColors =
    {
        new Color32(236,170,90,255), new Color32(120,190,170,255), new Color32(230,120,110,255), new Color32(170,150,220,255),
        new Color32(240,220,140,255), new Color32(140,200,110,255), new Color32(230,160,190,255), new Color32(180,180,170,255)
    };

    /// <summary>Rua do bairro ao entardecer com paralaxe. scroll em pixels.</summary>
    public static void Street(PixelCanvas c, float scroll, float t, bool night = false)
    {
        var skyTop = night ? new Color32(20, 18, 60, 255) : new Color32(70, 50, 140, 255);
        var skyBot = night ? new Color32(90, 40, 110, 255) : new Color32(250, 150, 80, 255);
        c.VGradient(0, 0, 320, 120, skyTop, skyBot, 10);
        // sol / lua
        if (night) { c.Circle(270, 26, 10, Pal.Cream); c.Circle(274, 23, 9, skyTop); }
        else { c.Circle(250, 92, 22, new Color32(255, 210, 90, 255)); c.Rect(220, 80, 60, 1, skyBot); c.Rect(220, 86, 60, 2, skyBot); }
        // estrelas
        if (night) for (int i = 0; i < 40; i++) { uint h = Hash(i + 99); if ((h >> 8) % 7 != (uint)(t * 3) % 7) c.Set((int)(h % 320), (int)((h >> 9) % 70), Pal.White); }

        // morro ao fundo com casinhas acesas
        float s1 = scroll * 0.2f;
        for (int x = 0; x < 320; x++)
        {
            float wx = x + s1;
            int hgt = 40 + (int)(Mathf.Sin(wx * 0.02f) * 14 + Mathf.Sin(wx * 0.053f) * 6);
            c.Rect(x, 120 - hgt, 1, hgt, night ? new Color32(30, 26, 60, 255) : new Color32(110, 60, 110, 255));
        }
        for (int i = -2; i < 60; i++)
        {
            int baseX = i * 7 - (int)(s1 % 7);
            uint h = Hash(i + (int)(s1 / 7));
            int wx = baseX, wy = 86 + (int)(h % 26);
            if (h % 3 == 0) continue;
            c.Rect(wx, wy, 5, 4, night ? new Color32(60, 50, 90, 255) : new Color32(170, 110, 120, 255));
            if (night || h % 5 == 0) c.Set(wx + 2, wy + 1, (h >> 4) % 4 == 0 ? Pal.Gold : Pal.Yellow);
        }

        // fileira de casas e comércios
        float s2 = scroll * 0.6f;
        int bw = 46;
        int first = Mathf.FloorToInt(s2 / bw) - 1;
        for (int i = first; i < first + 10; i++)
        {
            uint h = Hash(i);
            int bx = i * bw - (int)s2;
            int bh = 38 + (int)(h % 26);
            int by = 142 - bh;
            var col = HouseColors[h % (uint)HouseColors.Length];
            var dark = Color32.Lerp(col, Pal.Black, night ? 0.55f : 0.25f);
            if (night) col = Color32.Lerp(col, Pal.Navy, 0.45f);
            c.Rect(bx, by, bw - 2, bh, col);
            c.Rect(bx, by, bw - 2, 3, dark);
            c.Rect(bx + bw - 4, by, 2, bh, dark);
            // janelas
            for (int wy = by + 7; wy < 122; wy += 12)
                for (int wxk = 0; wxk < 3; wxk++)
                {
                    bool lit = night ? ((h >> (wxk + wy)) & 1) == 1 : false;
                    c.Rect(bx + 5 + wxk * 13, wy, 7, 7, lit ? Pal.Yellow : new Color32(60, 70, 110, 255));
                    c.Rect(bx + 5 + wxk * 13, wy + 3, 7, 1, dark);
                }
            // porta de enrolar e letreiro
            if (h % 2 == 0)
            {
                var sign = Signs[(h >> 3) % (uint)Signs.Length];
                c.Rect(bx + 4, 128, bw - 10, 14, Pal.Gray);
                for (int k = 0; k < 7; k++) c.Rect(bx + 4, 129 + k * 2, bw - 10, 1, Pal.DarkGray);
                c.Rect(bx + 2, 120, bw - 6, 8, Pal.Red);
                c.Text(sign, bx + 4, 122, Pal.White);
            }
            else c.Rect(bx + 18, 128, 8, 14, Pal.WoodDark);
            // fios de luz
            c.Line(bx, by - 4, bx + bw, by - 2, Pal.Black);
        }

        // calçada e rua
        c.Rect(0, 142, 320, 6, new Color32(180, 170, 160, 255));
        for (int x = -(int)(scroll % 16); x < 320; x += 16) c.Rect(x, 142, 1, 6, new Color32(140, 130, 120, 255));
        c.Rect(0, 148, 320, 32, new Color32(56, 54, 62, 255));
        for (int x = -(int)(scroll % 30); x < 320; x += 30) c.Rect(x, 163, 14, 2, Pal.Yellow);
        // postes
        for (int x = -(int)(scroll % 120); x < 330; x += 120)
        {
            c.Rect(x, 100, 2, 42, Pal.DarkGray); c.Rect(x, 100, 10, 2, Pal.DarkGray);
            c.Rect(x + 8, 102, 4, 2, night ? Pal.Yellow : Pal.Cream);
            if (night) c.Rect(x + 2, 104, 18, 38, new Color32(255, 220, 120, 26));
        }
    }

    /// <summary>Interior do boteco do campeonato (sem a mesa).</summary>
    public static void BarRoom(PixelCanvas c, float t, bool neon = true)
    {
        // parede de tijolinho
        c.Rect(0, 0, 320, 180, Pal.Brick);
        for (int y = 0; y < 120; y += 6)
        {
            c.Rect(0, y, 320, 1, Pal.BrickDark);
            int off = (y / 6) % 2 == 0 ? 0 : 6;
            for (int x = off; x < 320; x += 12) c.Rect(x, y, 1, 6, Pal.BrickDark);
        }
        // azulejo embaixo
        c.Rect(0, 120, 320, 60, new Color32(200, 220, 210, 255));
        for (int y = 120; y < 180; y += 8) c.Rect(0, y, 320, 1, new Color32(150, 170, 160, 255));
        for (int x = 0; x < 320; x += 8) c.Rect(x, 120, 1, 60, new Color32(150, 170, 160, 255));
        c.Rect(0, 118, 320, 3, Pal.WoodDark);
        // prateleira com garrafas
        c.Rect(10, 34, 300, 3, Pal.WoodDark);
        c.Rect(10, 70, 300, 3, Pal.WoodDark);
        Color32[] bottle = { Pal.Green, new Color32(140, 90, 40, 255), Pal.Cyan, Pal.DarkRed, Pal.Cream, Pal.Lime };
        for (int i = 0; i < 46; i++)
        {
            uint h = Hash(i + 7);
            var bc = bottle[h % 6];
            int bx = 12 + i * 6 + (int)(h % 3);
            for (int sh = 0; sh < 2; sh++)
            {
                int top = sh == 0 ? 22 : 58;
                int bh = 10 + (int)((h >> 4) % 4);
                c.Rect(bx, top + 12 - bh, 4, bh, bc);
                c.Rect(bx + 1, top + 12 - bh - 3, 2, 3, bc);
                c.Set(bx + 1, top + 13 - bh, Pal.White);
                h = Hash((int)h);
                bc = bottle[h % 6];
            }
        }
        // ventilador de teto
        int fan = (int)(t * 14) % 2;
        c.Rect(158, 0, 4, 10, Pal.DarkGray);
        c.Rect(fan == 0 ? 136 : 146, 10, fan == 0 ? 48 : 28, 2, Pal.DarkGray);

        if (neon)
        {
            bool flick = Mathf.Repeat(t, 4f) < 0.12f || Mathf.Repeat(t + 0.3f, 7f) < 0.08f;
            var nc = flick ? new Color32(90, 30, 60, 255) : Pal.Pink;
            c.TextOutline("CAMPEONATO DO BAIRRO", 160 - PixelCanvas.TextWidth("CAMPEONATO DO BAIRRO", 1), 76, nc, flick ? Pal.Black : Pal.Purple, 1);
            c.TextOutline("CAMPEONATO DO BAIRRO", 160 - PixelCanvas.TextWidth("CAMPEONATO DO BAIRRO", 2) / 2, 80, nc, flick ? Pal.Black : Pal.Purple, 2);
        }
    }

    /// <summary>Plateia balançando no ritmo do samba (faixa de baixo).</summary>
    public static void Crowd(PixelCanvas c, float t, int y = 168)
    {
        for (int i = 0; i < 22; i++)
        {
            uint h = Hash(i + 300);
            int x = i * 15 + (int)(h % 6);
            int bob = Mathf.RoundToInt(Mathf.Sin(t * 7.3f + i * 1.7f) * 1.5f);
            var shirt = HouseColors[h % (uint)HouseColors.Length];
            var skin = (h & 1) == 0 ? Pal.Skin : Pal.SkinDark;
            c.Rect(x, y + 4 + bob, 12, 14, Color32.Lerp(shirt, Pal.Black, 0.35f));
            c.Circle(x + 6, y + bob, 4, skin);
            c.Rect(x + 2, y - 4 + bob, 8, 2, (h & 2) == 0 ? Pal.Black : new Color32(120, 80, 40, 255));
        }
    }

    /// <summary>Sala da casa da família, com ou sem festa.</summary>
    public static void House(PixelCanvas c, float t, bool party)
    {
        c.Rect(0, 0, 320, 180, new Color32(236, 214, 160, 255));
        for (int x = 0; x < 320; x += 10) c.Rect(x, 0, 4, 130, new Color32(226, 198, 140, 255));
        c.Rect(0, 130, 320, 50, new Color32(150, 100, 60, 255));
        for (int x = 0; x < 320; x += 20) c.Rect(x, 130, 1, 50, new Color32(120, 78, 48, 255));
        // janela
        c.Rect(200, 24, 70, 54, Pal.WoodDark); c.Rect(204, 28, 62, 46, new Color32(120, 180, 230, 255));
        c.Rect(234, 28, 2, 46, Pal.WoodDark); c.Circle(250, 50, 6, Pal.Yellow);
        // quadro
        c.Rect(40, 30, 40, 30, Pal.Gold); c.Rect(43, 33, 34, 24, new Color32(90, 140, 90, 255)); c.Circle(60, 45, 7, Pal.Skin);
        // sofá
        c.Rect(20, 104, 130, 30, Pal.DarkRed); c.Rect(14, 96, 12, 38, Pal.Maroon); c.Rect(144, 96, 12, 38, Pal.Maroon); c.Rect(20, 92, 130, 14, Pal.Maroon);
        // TV de tubo
        c.Rect(240, 96, 44, 36, Pal.DarkGray); c.Rect(244, 100, 36, 26, ((int)(t * 8) % 2 == 0) ? Pal.Teal : Pal.Cyan);
        c.Rect(246, 132, 4, 8, Pal.Black); c.Rect(274, 132, 4, 8, Pal.Black);
        if (party)
        {
            Color32[] fl = { Pal.Red, Pal.Yellow, Pal.Blue, Pal.Green, Pal.Pink };
            for (int i = 0; i < 32; i++)
            {
                int x = i * 10, y = 8 + (int)(Mathf.Sin(i * 0.6f) * 3);
                var col = fl[i % fl.Length];
                c.Rect(x + 2, y, 7, 2, col); c.Rect(x + 3, y + 2, 5, 2, col); c.Rect(x + 4, y + 4, 3, 2, col); c.Set(x + 5, y + 6, col);
            }
            // mesa com bolo e travessa de pastel
            c.Rect(110, 120, 110, 6, Pal.White); c.Rect(116, 126, 4, 20, Pal.WoodDark); c.Rect(210, 126, 4, 20, Pal.WoodDark);
            c.Rect(124, 104, 30, 16, Pal.Pink); c.Rect(124, 104, 30, 3, Pal.White);
            for (int k = 0; k < 5; k++) { c.Rect(128 + k * 6, 98, 1, 6, Pal.Cyan); if (((int)(t * 10) + k) % 2 == 0) c.Set(128 + k * 6, 97, Pal.Orange); }
            for (int k = 0; k < 9; k++) Pastel(c, 166 + (k % 3) * 14, 104 + (k / 3) * 5, 1);
        }
    }

    /// <summary>Pastelaria do Beiçola: balcão, estufa e letreiro.</summary>
    public static void Pastelaria(PixelCanvas c, float t)
    {
        c.Rect(0, 0, 320, 180, new Color32(250, 240, 200, 255));
        for (int y = 0; y < 110; y += 10) for (int x = (y / 10) % 2 * 10; x < 320; x += 20) c.Rect(x, y, 10, 10, new Color32(240, 200, 120, 255));
        c.Rect(0, 0, 320, 22, Pal.Red);
        c.TextCenter("PASTELARIA DO BEICOLA", 160, 5, Pal.Yellow, 2);
        c.Rect(0, 110, 320, 70, new Color32(170, 60, 40, 255));
        c.Rect(0, 108, 320, 4, Pal.Gray);
        // estufa
        c.Rect(40, 76, 120, 34, Pal.Gray); c.Rect(43, 79, 114, 28, new Color32(255, 230, 170, 255));
        for (int k = 0; k < 12; k++) Pastel(c, 48 + (k % 6) * 18, 84 + (k / 6) * 10, 1);
        // tabela de preços
        c.Rect(200, 36, 90, 56, Pal.Black);
        c.Text("PASTEL CARNE 8,00", 204, 42, Pal.White);
        c.Text("PASTEL QUEIJO 8,00", 204, 52, Pal.White);
        c.Text("PASTEL VENTO 0,50", 204, 62, Pal.Yellow);
        c.Text("FIADO SO AMANHA", 204, 78, Pal.Red);
        // fumacinha
        for (int k = 0; k < 4; k++) { float ph = t * 1.4f + k * 0.7f; int sy = 74 - (int)(Mathf.Repeat(ph, 1f) * 30); c.Set(60 + k * 25 + (int)(Mathf.Sin(ph * 6) * 2), sy, Pal.White); }
    }

    public static void Pastel(PixelCanvas c, int x, int y, int s)
    {
        var gold = new Color32(236, 176, 70, 255);
        var crust = new Color32(196, 128, 40, 255);
        c.Rect(x + 2 * s, y, 6 * s, s, gold); c.Rect(x + s, y + s, 8 * s, 2 * s, gold); c.Rect(x, y + 3 * s, 10 * s, s, crust);
        for (int k = 0; k < 4; k++) c.Set(x + (1 + k * 2) * s, y + 3 * s, gold);
    }

    // ---------------- Mesa e bolas ----------------

    public static readonly Color32[] BallColors =
    {
        Pal.White, Pal.Yellow, Pal.Blue, Pal.Red, Pal.Purple, Pal.Orange, Pal.Green, Pal.Maroon, Pal.Black, Pal.Yellow
    };

    public static void Ball(PixelCanvas c, float cx, float cy, float r, int n)
    {
        var baseCol = n == 9 ? Pal.White : BallColors[n];
        var dark = Color32.Lerp(n == 9 ? Pal.Yellow : baseCol, Pal.Black, 0.4f);
        int x0 = Mathf.FloorToInt(cx - r), x1 = Mathf.CeilToInt(cx + r);
        int y0 = Mathf.FloorToInt(cy - r), y1 = Mathf.CeilToInt(cy + r);
        for (int j = y0; j <= y1; j++)
            for (int i = x0; i <= x1; i++)
            {
                float dx = i + 0.5f - cx, dy = j + 0.5f - cy;
                if (dx * dx + dy * dy > r * r) continue;
                var col = baseCol;
                if (n == 9 && Mathf.Abs(dy) < r * 0.45f) col = Pal.Yellow;
                if (dx + dy > r * 0.75f) col = n == 0 ? new Color32(190, 186, 176, 255) : dark;
                c.Set(i, j, col);
            }
        c.Set(Mathf.FloorToInt(cx - r * 0.4f), Mathf.FloorToInt(cy - r * 0.45f), Pal.White);
        if (n > 0 && n != 9 && r >= 3.5f) c.Set(Mathf.FloorToInt(cx), Mathf.FloorToInt(cy), Pal.White);
    }

    public static void Table(PixelCanvas c, float L, float T, float R, float B, float pocketR)
    {
        int l = (int)L, tp = (int)T, r = (int)R, b = (int)B;
        // sombra e madeira
        c.Rect(l - 14, tp - 10, r - l + 28, b - tp + 26, new Color32(0, 0, 0, 90));
        c.Rect(l - 12, tp - 12, r - l + 24, b - tp + 24, Pal.Wood);
        c.Frame(l - 12, tp - 12, r - l + 24, b - tp + 24, Pal.WoodDark);
        c.Rect(l - 11, tp - 11, r - l + 22, 2, Pal.WoodLight);
        // tabelas (borracha)
        c.Rect(l - 4, tp - 4, r - l + 8, b - tp + 8, Pal.FeltDark);
        // feltro com textura sutil
        for (int y = tp; y < b; y++)
            for (int x = l; x < r; x++)
            {
                uint h = Hash(x * 977 + y * 131);
                c.Set(x, y, h % 11 == 0 ? Pal.FeltLight : Pal.Felt);
            }
        // marcações
        for (int k = 1; k < 8; k++)
        {
            int dx = l + (r - l) * k / 8;
            if (k != 4) { c.Set(dx, tp - 8, Pal.Cream); c.Set(dx, b + 7, Pal.Cream); }
        }
        for (int k = 1; k < 4; k++) { int dy = tp + (b - tp) * k / 4; c.Set(l - 8, dy, Pal.Cream); c.Set(r + 7, dy, Pal.Cream); }
        int headX = l + (r - l) / 4;
        c.Line(headX, tp, headX, b - 1, Pal.A(Pal.White, 40));
        c.Set(l + (r - l) * 3 / 4, (tp + b) / 2, Pal.A(Pal.White, 120));
    }

    public static void Pocket(PixelCanvas c, float x, float y, float r)
    {
        c.Circle(x, y, r + 1, Pal.WoodDark);
        c.Circle(x, y, r, Pal.Black);
    }

    // ---------------- Ícones de poder ----------------

    public static readonly string[] PowerNames = { "MIRA DO TAXIMETRO", "PASTEL TURBO", "CACAPA LARGA", "BOLA GORDA", "FICHA EXTRA", "BUZINACO" };
    public static readonly string[] PowerShort = { "MIRA", "PASTEL", "CACAPA", "GORDA", "FICHA", "BUZINA" };
    public static readonly string[] PowerDesc =
    {
        "Mostra a rota completa com tabelas.",
        "Pontos em dobro na proxima tacada.",
        "Cacapas bem maiores na proxima tacada.",
        "A branca fica gigante na proxima tacada.",
        "Ganha uma ficha (vida) na hora.",
        "Bi-bi! Empurra as bolas para a cacapa mais perto."
    };

    public static void PowerIcon(PixelCanvas c, int type, int cx, int cy, float t)
    {
        c.Circle(cx, cy, 5, Pal.Black);
        c.Circle(cx, cy, 4.2f, new Color32(60, 40, 90, 255));
        switch (type)
        {
            case 0: // mira
                c.Ring(cx, cy, 2.6f, Pal.Cyan); c.Rect(cx - 3, cy, 7, 1, Pal.Cyan); c.Rect(cx, cy - 3, 1, 7, Pal.Cyan); break;
            case 1: // pastel
                c.Rect(cx - 2, cy - 1, 5, 1, Pal.Gold); c.Rect(cx - 3, cy, 7, 2, Pal.Gold); c.Rect(cx - 3, cy + 2, 7, 1, Pal.Orange); break;
            case 2: // caçapa larga
                c.Circle(cx, cy, 3, Pal.Black); c.Ring(cx, cy, 3.4f, Pal.Lime); break;
            case 3: // bola gorda
                c.Circle(cx, cy, 3.4f, Pal.White); c.Set(cx - 1, cy - 2, Pal.Cyan); break;
            case 4: // ficha
                c.Circle(cx, cy, 3.2f, Pal.Gold); c.Rect(cx, cy - 2, 1, 5, Pal.Orange); break;
            case 5: // buzina
                c.Rect(cx - 3, cy - 1, 2, 3, Pal.Red); c.Rect(cx - 1, cy - 2, 1, 5, Pal.Red); c.Rect(cx, cy - 3, 2, 7, Pal.Yellow);
                if (((int)(t * 6)) % 2 == 0) c.Set(cx + 3, cy, Pal.White);
                break;
        }
    }
}
