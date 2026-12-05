using UnityEngine;

/// <summary>Cenários de Las Vegas (noite, neon e cassino) e da Batcaverna, usados no mundo, nas cutscenes e na mesa.</summary>
public static class VegasArt
{
    public static readonly Color32 NeonPink = new Color32(255, 60, 200, 255), NeonCyan = new Color32(60, 230, 255, 255);
    public static readonly Color32 NeonGold = new Color32(255, 210, 60, 255), NeonGreen = new Color32(90, 255, 120, 255);
    public static readonly Color32 Night = new Color32(14, 10, 32, 255), NightLow = new Color32(60, 20, 70, 255);

    static uint Hash(int n) { uint h = (uint)n * 2654435761u; h ^= h >> 13; return h * 1274126177u; }

    /// <summary>Céu noturno com estrelas e brilho roxo no horizonte.</summary>
    public static void Sky(PixelCanvas c, int h, float t)
    {
        c.VGradient(0, 0, 320, h, Night, NightLow);
        for (int k = 0; k < 40; k++)
        {
            uint hh = Hash(k + 7);
            bool tw = (int)(t * 3 + k) % 7 == 0;
            c.Set((int)(hh % 320), (int)((hh >> 9) % (uint)(h - 10)), tw ? Pal.White : new Color32(150, 140, 200, 255));
        }
    }

    /// <summary>Letreiro de neon piscando com contorno colorido.</summary>
    public static void Sign(PixelCanvas c, string text, int cx, int y, Color32 col, float t, int scale = 1)
    {
        bool off = Mathf.Repeat(t + cx * 0.01f, 3.1f) < 0.08f;
        int w = PixelCanvas.TextWidth(PixelCanvas.Clean(text), scale) + 10;
        c.Rect(cx - w / 2, y - 3, w, 7 * scale + 6, new Color32(10, 6, 20, 255));
        c.Frame(cx - w / 2, y - 3, w, 7 * scale + 6, off ? Pal.DarkGray : col);
        c.TextCenter(text, cx, y, off ? Pal.Gray : col, scale, false);
    }

    /// <summary>Fundo de cutscene: o Strip à noite com os cassinos.</summary>
    public static void Strip(PixelCanvas c, float t)
    {
        Sky(c, 120, t);
        Skyline(c, 0, t);
        c.Rect(0, 112, 320, 68, new Color32(36, 30, 44, 255));
        for (int x = 0; x < 320; x += 24) c.Rect((int)Mathf.Repeat(x - t * 30, 330) - 10, 140, 12, 2, NeonGold);
        Sign(c, "LAS VEGAS", 160, 20, NeonPink, t, 2);
    }

    /// <summary>Prédios de cassino ao fundo, com janelas acesas e letreiros.</summary>
    public static void Skyline(PixelCanvas c, float camX, float t)
    {
        for (int k = 0; k < 14; k++)
        {
            float bx = k * 70 - camX * 0.5f;
            int x = (int)Mathf.Repeat(bx, 70 * 14) - 70;
            if (x > 330) continue;
            uint h = Hash(k);
            int bh = 50 + (int)(h % 50), bw = 40 + (int)(h % 20);
            var col = new Color32((byte)(40 + h % 30), (byte)(30 + h % 20), (byte)(60 + h % 40), 255);
            c.Rect(x, 112 - bh, bw, bh, col);
            for (int wy = 112 - bh + 6; wy < 108; wy += 6)
                for (int wx = 4; wx < bw - 4; wx += 6)
                    if (Hash(k * 999 + wx * 31 + wy) % 3 != 0) c.Rect(x + wx, wy, 3, 3, Hash(wx + wy + k) % 4 == 0 ? NeonGold : new Color32(250, 220, 140, 255));
            c.Rect(x, 112 - bh, bw, 2, k % 3 == 0 ? NeonPink : k % 3 == 1 ? NeonCyan : NeonGold);
        }
    }

    /// <summary>Salão do cassino: carpete estampado, máquinas e luzes. Fundo da mesa de sinuca em Las Vegas.</summary>
    public static void CasinoRoom(PixelCanvas c, float t)
    {
        c.Clear(new Color32(40, 6, 30, 255));
        for (int y = 0; y < 180; y += 8)
            for (int x = 0; x < 320; x += 8)
            {
                bool alt = ((x + y) / 8) % 2 == 0;
                c.Rect(x, y, 8, 8, alt ? new Color32(70, 10, 50, 255) : new Color32(50, 8, 40, 255));
                c.Set(x + 4, y + 4, Pal.Gold);
            }
        c.Rect(0, 0, 320, 22, new Color32(16, 8, 24, 255));
        for (int k = 0; k < 16; k++) c.Circle(10 + k * 20, 6, 2, (int)(t * 4 + k) % 2 == 0 ? NeonGold : Pal.Gold);
        for (int k = 0; k < 6; k++) { SlotCabinet(c, 4 + k * 54, 4, t + k); }
    }

    static void SlotCabinet(PixelCanvas c, int x, int y, float t)
    {
        c.Rect(x, y + 8, 20, 14, new Color32(120, 20, 40, 255));
        c.Rect(x + 3, y + 11, 14, 5, Pal.White);
        for (int k = 0; k < 3; k++) c.Rect(x + 4 + k * 4, y + 12, 3, 3, (int)(t * 5 + k) % 3 == 0 ? Pal.Red : (int)(t * 5 + k) % 3 == 1 ? Pal.Gold : Pal.Green);
        c.Rect(x + 2, y + 6, 16, 2, NeonCyan);
    }

    /// <summary>Interior do cassino em cutscene: mesas de roleta e caça-níqueis.</summary>
    public static void Casino(PixelCanvas c, float t)
    {
        CasinoRoom(c, t);
        for (int k = 0; k < 3; k++)
        {
            int x = 30 + k * 110;
            c.Circle(x + 20, 96, 18, new Color32(30, 100, 50, 255));
            c.Ring(x + 20, 96, 18, Pal.Gold);
            for (int a = 0; a < 12; a++)
            {
                float ang = a / 12f * Mathf.PI * 2 + t * 2;
                c.Set(x + 20 + (int)(Mathf.Cos(ang) * 10), 96 + (int)(Mathf.Sin(ang) * 10), a % 2 == 0 ? Pal.Red : Pal.Black);
            }
        }
        Sign(c, "PALACIO NEON CASSINO", 160, 30, NeonPink, t, 1);
    }

    /// <summary>Arena do campeonato internacional: holofotes, telão e a Porsche no pedestal.</summary>
    public static void Arena(PixelCanvas c, float t)
    {
        c.VGradient(0, 0, 320, 120, new Color32(6, 6, 20, 255), new Color32(30, 20, 60, 255));
        for (int k = 0; k < 4; k++)
        {
            float a = Mathf.Sin(t * 0.8f + k) * 40;
            int x0 = 40 + k * 80;
            for (int y = 0; y < 110; y++) c.Rect(x0 + (int)(a * y / 110f) - y / 6, y, 2 + y / 3, 1, new Color32(255, 255, 220, 14));
        }
        for (int y = 60; y < 110; y += 3)
            for (int x = 0; x < 320; x += 3)
            {
                uint h = Hash(x * 7 + y * 131);
                c.Rect(x, y - ((h % 5 == 0 && (int)(t * 4 + x) % 2 == 0) ? 1 : 0), 2, 2, h % 3 == 0 ? NeonPink : h % 3 == 1 ? NeonCyan : new Color32(80, 70, 110, 255));
            }
        c.Rect(100, 10, 120, 40, Pal.Black); c.Frame(100, 10, 120, 40, NeonGold);
        c.TextCenter("INTERNATIONAL", 160, 18, NeonCyan, 1, false);
        c.TextCenter("POOL CHAMPIONSHIP", 160, 28, NeonPink, 1, false);
        c.TextCenter("PREMIO: PORSCHE", 160, 38, NeonGold, 1, false);
        c.Rect(0, 110, 320, 70, new Color32(24, 20, 34, 255));
        Porsche(c, 136, 92, new Color32(200, 30, 40, 255), t);
    }

    /// <summary>SUV esportiva vermelha (o prêmio do campeonato), de perfil.</summary>
    public static void Porsche(PixelCanvas c, int x, int y, Color32 body, float t)
    {
        var dark = Color32.Lerp(body, Pal.Black, 0.4f);
        c.Rect(x + 2, y + 17, 46, 2, new Color32(0, 0, 0, 100));
        c.Rect(x + 1, y + 8, 48, 8, body);
        c.Rect(x + 10, y + 2, 26, 7, body); c.Rect(x + 36, y + 5, 6, 4, body); c.Rect(x + 4, y + 5, 6, 4, body);
        c.Rect(x + 12, y + 3, 10, 5, new Color32(60, 80, 110, 255)); c.Rect(x + 24, y + 3, 10, 5, new Color32(60, 80, 110, 255));
        c.Rect(x + 1, y + 13, 48, 1, dark);
        c.Rect(x + 46, y + 9, 3, 2, Pal.White); c.Rect(x + 1, y + 9, 3, 1, Pal.Red);
        for (int k = 0; k < 2; k++) { int wx = x + 11 + k * 28, wy = y + 16; c.Circle(wx, wy, 4f, Pal.Black); c.Circle(wx, wy, 2f, new Color32(190, 190, 200, 255)); }
        if ((int)(t * 2) % 2 == 0) c.Set(x + 18, y + 3, Pal.White);
    }

    /// <summary>Batcaverna: rocha, morcegos, computador gigante e a mesa ao fundo.</summary>
    public static void Batcave(PixelCanvas c, float t)
    {
        c.Clear(new Color32(10, 12, 18, 255));
        for (int k = 0; k < 30; k++)
        {
            uint h = Hash(k + 300);
            int x = (int)(h % 320), w = 10 + (int)(h % 20), hh = 10 + (int)((h >> 8) % 40);
            c.Rect(x, 0, w, hh, new Color32(26, 28, 36, 255));
            c.Rect(x + w / 3, hh, w / 3, 4, new Color32(26, 28, 36, 255));
        }
        // computador
        c.Rect(200, 30, 110, 60, new Color32(20, 30, 40, 255)); c.Frame(200, 30, 110, 60, new Color32(60, 70, 90, 255));
        for (int k = 0; k < 3; k++) { c.Rect(206 + k * 34, 36, 30, 22, new Color32(20, 60, 90, 255)); for (int l = 0; l < 4; l++) c.Rect(208 + k * 34, 40 + l * 4, (int)(10 + Mathf.Abs(Mathf.Sin(t * 2 + k + l)) * 16), 1, NeonCyan); }
        c.TextCenter("BATCOMPUTADOR", 255, 66, NeonCyan, 1, false);
        // plataforma
        c.Rect(0, 110, 320, 70, new Color32(30, 32, 40, 255));
        for (int x = 0; x < 320; x += 20) c.Rect(x, 110, 1, 70, new Color32(40, 42, 52, 255));
        // morcegos
        for (int k = 0; k < 6; k++)
        {
            float bx = Mathf.Repeat(k * 61 + t * (20 + k * 4), 360) - 20, by = 20 + k * 9 + Mathf.Sin(t * 5 + k) * 3;
            bool up = (int)(t * 10 + k) % 2 == 0;
            c.Rect((int)bx, (int)by, 3, 2, Pal.Black);
            c.Rect((int)bx - 3, (int)by + (up ? -1 : 1), 3, 1, Pal.Black); c.Rect((int)bx + 3, (int)by + (up ? -1 : 1), 3, 1, Pal.Black);
        }
        // símbolo do morcego na parede
        int sx = 60, sy = 40;
        c.Rect(sx - 14, sy, 28, 6, new Color32(250, 210, 40, 120));
        c.Rect(sx - 4, sy - 3, 2, 3, new Color32(250, 210, 40, 120)); c.Rect(sx + 2, sy - 3, 2, 3, new Color32(250, 210, 40, 120));
        c.Rect(sx - 10, sy + 6, 20, 2, new Color32(250, 210, 40, 120));
    }

    /// <summary>Chegada na Torre da Justiça (fim da corrida do Flash).</summary>
    public static void TorreArrival(PixelCanvas c, float t)
    {
        c.VGradient(0, 0, 320, 120, new Color32(20, 30, 70, 255), new Color32(110, 120, 200, 255));
        int x = 140;
        c.Rect(x, 20, 40, 100, new Color32(200, 200, 214, 255));
        c.Rect(x + 4, 10, 32, 12, new Color32(220, 220, 230, 255));
        c.Rect(x + 16, 0, 8, 12, new Color32(230, 230, 240, 255));
        for (int y = 26; y < 118; y += 8) c.Rect(x + 6, y, 28, 3, new Color32(120, 200, 255, 255));
        c.Circle(x + 20, 16, 5, NeonGold);
        c.TextCenter("TORRE DA JUSTICA", 160, 124, NeonGold, 1, true);
        c.Rect(0, 136, 320, 44, new Color32(60, 60, 70, 255));
        float fx = Mathf.Repeat(t * 400, 400) - 40;
        c.Rect((int)fx, 150, 30, 2, new Color32(255, 220, 60, 200)); c.Rect((int)fx + 30, 148, 4, 6, new Color32(200, 30, 40, 255));
    }
}
