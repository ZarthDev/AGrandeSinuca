using UnityEngine;

/// <summary>Arte do Asilo Arkham: céu de tempestade, muralhas góticas, esgotos, ala psiquiátrica e o salão do torneio.</summary>
public static class ArkhamArt
{
    public static readonly Color32 Stone = new Color32(58, 56, 64, 255);
    public static readonly Color32 StoneDark = new Color32(34, 32, 40, 255);
    public static readonly Color32 StoneLight = new Color32(86, 84, 94, 255);
    public static readonly Color32 Riddler = new Color32(80, 230, 90, 255);
    public static readonly Color32 Warning = new Color32(230, 190, 40, 255);
    public static readonly Color32 Blood = new Color32(150, 20, 30, 255);
    public static readonly Color32 Lamp = new Color32(255, 220, 150, 255);

    static uint Hash(int n) { uint h = (uint)n * 2654435761u; h ^= h >> 13; return h * 1274126177u; }

    /// <summary>Céu de tempestade com relâmpagos e o bat-sinal nas nuvens.</summary>
    public static void Sky(PixelCanvas c, int h, float t)
    {
        bool flash = Mathf.Repeat(t, 7.3f) < 0.08f || (Mathf.Repeat(t, 7.3f) > 0.15f && Mathf.Repeat(t, 7.3f) < 0.2f);
        c.VGradient(0, 0, 320, h, flash ? new Color32(120, 120, 150, 255) : new Color32(16, 18, 30, 255), new Color32(40, 36, 56, 255), 8);
        for (int k = 0; k < 9; k++)
        {
            float x = Mathf.Repeat(k * 53 - t * (4 + k % 3), 380) - 40;
            c.Rect((int)x, 6 + (k * 13) % 40, 40 + k % 4 * 10, 6, new Color32(30, 30, 46, 200));
        }
        // bat-sinal
        c.Circle(250, 22, 11, new Color32(230, 220, 140, 70));
        c.Rect(244, 20, 12, 3, new Color32(20, 20, 26, 200)); c.Rect(242, 19, 3, 2, new Color32(20, 20, 26, 200)); c.Rect(255, 19, 3, 2, new Color32(20, 20, 26, 200));
        c.Line(250, 33, 300, h, new Color32(230, 220, 140, 30));
        if (flash) c.Line(60, 0, 52, 30, Pal.White);
    }

    /// <summary>Chuva fina por cima de tudo.</summary>
    public static void Rain(PixelCanvas c, float t)
    {
        for (int k = 0; k < 70; k++)
        {
            uint h = Hash(k);
            int x = (int)Mathf.Repeat(h % 320 - t * 40, 320), y = (int)Mathf.Repeat((h >> 9) % 180 + t * 220, 180);
            c.Rect(x, y, 1, 3, new Color32(160, 180, 220, 90));
        }
    }

    /// <summary>Muralha de pedra com janelas gradeadas.</summary>
    public static void Wall(PixelCanvas c, int x, int y, int w, int h, float t, bool lit = true)
    {
        c.Rect(x, y, w, h, Stone);
        for (int yy = y; yy < y + h; yy += 6)
            for (int xx = x + ((yy - y) / 6 % 2) * 6; xx < x + w; xx += 12) c.Rect(xx, yy, 1, 6, StoneDark);
        for (int yy = y; yy < y + h; yy += 6) c.Rect(x, yy, w, 1, StoneDark);
        for (int wx = x + 8; wx < x + w - 10; wx += 22)
            for (int wy = y + 10; wy < y + h - 20; wy += 24)
            {
                bool on = lit && Hash(wx * 7 + wy) % 3 != 0 && Mathf.Repeat(t * 0.3f + wx, 9) > 0.4f;
                c.Rect(wx, wy, 10, 14, on ? new Color32(200, 190, 120, 255) : new Color32(16, 16, 22, 255));
                for (int b = 0; b < 3; b++) c.Rect(wx + 2 + b * 3, wy, 1, 14, StoneDark);
            }
        // ameias
        for (int xx = x; xx < x + w; xx += 10) c.Rect(xx, y - 5, 6, 5, Stone);
    }

    /// <summary>Fundo de cutscene: o pátio do Arkham sob a chuva.</summary>
    public static void Courtyard(PixelCanvas c, float t)
    {
        Sky(c, 100, t);
        Wall(c, 0, 40, 120, 72, t);
        Wall(c, 200, 30, 120, 82, t);
        // torre do relógio
        c.Rect(130, 10, 60, 102, StoneDark); c.Circle(160, 32, 10, new Color32(220, 210, 170, 255)); c.Line(160, 32, 160, 25, Pal.Black); c.Line(160, 32, 165, 34, Pal.Black);
        c.Rect(126, 6, 68, 5, Stone);
        c.Rect(0, 112, 320, 68, new Color32(44, 46, 40, 255));
        for (int x = 0; x < 320; x += 16) c.Rect(x, 112, 1, 68, new Color32(36, 38, 34, 255));
        c.TextCenter("ASILO ARKHAM", 160, 96, new Color32(200, 190, 160, 255), 1, true);
        Rain(c, t);
    }

    /// <summary>Corredor da ala psiquiátrica: azulejo branco sujo, luz que pisca e celas acolchoadas.</summary>
    public static void Ward(PixelCanvas c, float t)
    {
        bool blink = Mathf.Repeat(t, 3.7f) < 0.1f;
        c.Rect(0, 0, 320, 112, blink ? new Color32(60, 66, 66, 255) : new Color32(170, 180, 176, 255));
        for (int x = 0; x < 320; x += 10) c.Rect(x, 0, 1, 112, new Color32(140, 150, 146, 255));
        for (int y = 0; y < 112; y += 10) c.Rect(0, y, 320, 1, new Color32(140, 150, 146, 255));
        for (int k = 0; k < 4; k++)
        {
            int dx = 20 + k * 80;
            c.Rect(dx, 30, 40, 82, new Color32(230, 226, 210, 255)); c.Frame(dx, 30, 40, 82, new Color32(120, 120, 120, 255));
            c.Rect(dx + 14, 40, 12, 8, new Color32(30, 30, 34, 255));
            c.Text("A" + (k + 1), dx + 14, 60, Pal.Gray);
        }
        c.Rect(0, 112, 320, 68, new Color32(90, 96, 100, 255));
        for (int x = 0; x < 320; x += 20) { c.Rect(x, 112, 10, 68, new Color32(110, 116, 120, 255)); }
        for (int k = 0; k < 3; k++) c.Rect(60 + k * 100, 2, 30, 3, blink ? Pal.Gray : Lamp);
    }

    /// <summary>Esgoto do Crocodilo: túnel de tijolos, água verde e ossos pelo chão.</summary>
    public static void Sewer(PixelCanvas c, float t)
    {
        c.Clear(new Color32(18, 22, 16, 255));
        for (int y = 0; y < 180; y += 8)
            for (int x = (y / 8 % 2) * 8; x < 320; x += 16) c.Rect(x, y, 15, 7, new Color32(40, 38, 30, 255));
        // arco do túnel
        for (int k = 0; k < 160; k++)
        {
            float a = k / 160f * Mathf.PI;
            c.Rect((int)(160 - Mathf.Cos(a) * 170), (int)(150 - Mathf.Sin(a) * 160), 6, 6, new Color32(24, 26, 20, 255));
        }
        // água correndo
        for (int y = 150; y < 180; y++) c.Rect(0, y, 320, 1, Color32.Lerp(new Color32(40, 80, 40, 255), new Color32(20, 40, 20, 255), (y - 150) / 30f));
        for (int k = 0; k < 14; k++) c.Rect((int)Mathf.Repeat(k * 37 + t * 20, 340) - 10, 154 + k % 5 * 5, 10, 1, new Color32(110, 170, 80, 200));
        // ossos e gotas
        for (int k = 0; k < 6; k++) { int bx = 20 + k * 52; c.Rect(bx, 146, 8, 2, new Color32(220, 210, 180, 255)); c.Circle(bx, 147, 1.5f, new Color32(220, 210, 180, 255)); c.Circle(bx + 8, 147, 1.5f, new Color32(220, 210, 180, 255)); }
        for (int k = 0; k < 5; k++) c.Rect(30 + k * 64, (int)Mathf.Repeat(t * 60 + k * 30, 140), 1, 3, new Color32(120, 180, 80, 255));
    }

    /// <summary>Salão do torneio da prisão: grades, holofotes e a plateia de detentos.</summary>
    public static void Hall(PixelCanvas c, float t)
    {
        c.Clear(new Color32(26, 26, 32, 255));
        for (int x = 0; x < 320; x += 8) c.Rect(x, 0, 2, 180, new Color32(44, 44, 52, 255));
        c.Rect(0, 0, 320, 10, new Color32(16, 16, 20, 255));
        for (int k = 0; k < 3; k++)
        {
            float sw = Mathf.Sin(t * 0.7f + k * 2) * 40;
            c.Line(60 + k * 100, 4, 60 + k * 100 + sw, 180, new Color32(250, 240, 200, 26));
            c.Circle(60 + k * 100, 6, 4, Lamp);
        }
    }

    /// <summary>Fundo de cutscene: o escritório do Hugo Strange com monitores e arquivos.</summary>
    public static void Office(PixelCanvas c, float t)
    {
        c.Clear(new Color32(24, 20, 22, 255));
        c.Rect(0, 0, 320, 112, new Color32(60, 40, 36, 255));
        for (int k = 0; k < 6; k++)
        {
            int mx = 20 + k * 48;
            c.Rect(mx, 20, 40, 28, Pal.Black); c.Frame(mx, 20, 40, 28, new Color32(90, 90, 100, 255));
            for (int l = 0; l < 4; l++) c.Rect(mx + 3, 24 + l * 5, (int)(8 + Mathf.Abs(Mathf.Sin(t * 3 + k + l)) * 26), 2, new Color32(120, 220, 120, 255));
        }
        c.TextCenter("PROTOCOLO 10", 160, 56, Blood, 2, true);
        c.Rect(0, 112, 320, 68, new Color32(50, 36, 30, 255));
        c.Rect(100, 100, 120, 20, new Color32(80, 50, 30, 255));
    }

    /// <summary>Troféu da Charada: ponto de interrogação verde brilhando.</summary>
    public static void Trophy(PixelCanvas c, int x, int y, float t)
    {
        int bob = Mathf.RoundToInt(Mathf.Sin(t * 4 + x) * 1.5f);
        var col = (int)(t * 4 + x) % 4 == 0 ? Pal.White : Riddler;
        c.Rect(x - 2, y - 9 + bob, 5, 2, col); c.Rect(x + 2, y - 8 + bob, 2, 3, col); c.Rect(x, y - 5 + bob, 2, 2, col); c.Rect(x, y - 2 + bob, 2, 2, col);
        c.Rect(x - 3, y + 1, 8, 2, new Color32(60, 60, 60, 255));
    }

    /// <summary>Holofote varrendo o pátio (desenho no mundo, x e y já na tela).</summary>
    public static void Searchlight(PixelCanvas c, int x, int y, float t, int i)
    {
        float s = Mathf.Sin(t * 0.6f + i * 1.7f);
        c.Circle(x + s * 40, y, 16, new Color32(250, 240, 200, 26));
        c.Circle(x + s * 40, y, 10, new Color32(250, 240, 200, 30));
    }
}
