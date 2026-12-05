using UnityEngine;

/// <summary>Cenários de Copacabana usados em cutscenes e telas de chegada.</summary>
public static class CopaArt
{
    /// <summary>Calçadão de ondas pretas e brancas, ao estilo da orla.</summary>
    public static void Calcadao(PixelCanvas c, int x0, int y0, int w, int h, float worldX)
    {
        c.Rect(x0, y0, w, h, new Color32(236, 232, 222, 255));
        for (int y = y0; y < y0 + h; y++)
            for (int x = x0; x < x0 + w; x++)
            {
                float wx = x + worldX;
                float wave = Mathf.Sin(wx * 0.16f) * 3f;
                if (Mathf.Repeat(y - y0 + wave, 8f) < 3.2f) c.Set(x, y, new Color32(40, 40, 44, 255));
            }
    }

    public static void Sea(PixelCanvas c, int y0, int h, float t, float worldX)
    {
        c.VGradient(0, y0, 320, h, new Color32(60, 150, 200, 255), new Color32(30, 90, 160, 255));
        for (int k = 0; k < 18; k++)
        {
            int x = (int)Mathf.Repeat(k * 41 - worldX * 0.8f + Mathf.Sin(t + k) * 6, 340) - 10;
            c.Rect(x, y0 + 3 + (k % 5) * (h / 6), 12, 1, Pal.A(Pal.White, 170));
        }
        c.Rect(0, y0, 320, 2, Pal.A(Pal.White, 200)); // espuma
    }

    /// <summary>Fundo de cutscene: orla com morro, mar, areia e calçadão.</summary>
    public static void Beach(PixelCanvas c, float t)
    {
        c.VGradient(0, 0, 320, 80, new Color32(110, 180, 240, 255), new Color32(190, 220, 250, 255));
        // morro e o Cristo lá longe
        for (int x = 0; x < 120; x++) { int h = (int)(40 - Mathf.Abs(x - 60) * 0.55f); c.Rect(x, 70 - h, 1, h + 10, new Color32(70, 120, 80, 255)); }
        c.Rect(59, 26, 2, 8, Pal.White); c.Rect(55, 28, 10, 1, Pal.White);
        for (int x = 230; x < 320; x++) { int h = (int)(26 - Mathf.Abs(x - 280) * 0.5f); c.Rect(x, 72 - h, 1, h + 8, new Color32(80, 130, 90, 255)); }
        Sea(c, 78, 30, t, t * 10);
        c.Rect(0, 108, 320, 22, new Color32(236, 214, 160, 255));
        for (int k = 0; k < 4; k++) Umbrella(c, 30 + k * 80, 112, k % 2 == 0 ? Pal.Red : Pal.Yellow);
        Calcadao(c, 0, 130, 320, 50, 0);
    }

    public static void Umbrella(PixelCanvas c, int x, int y, Color32 col)
    {
        c.Rect(x, y, 1, 14, Pal.Gray);
        for (int k = 0; k < 6; k++) c.Rect(x - 10 + k, y - k / 2, 21 - k * 2, 1, k % 2 == 0 ? col : Pal.White);
    }

    /// <summary>Maracanã por dentro: arquibancada lotada e gramado.</summary>
    public static void Stadium(PixelCanvas c, float t)
    {
        c.VGradient(0, 0, 320, 60, new Color32(30, 40, 90, 255), new Color32(80, 90, 150, 255));
        for (int y = 30; y < 100; y += 3)
            for (int x = 0; x < 320; x += 3)
            {
                uint h = (uint)(x * 73856093 ^ y * 19349663);
                bool jump = (h % 7 == 0) && (int)(t * 4 + x) % 2 == 0;
                c.Rect(x, y - (jump ? 1 : 0), 2, 2, h % 3 == 0 ? Pal.Yellow : h % 3 == 1 ? Pal.Green : new Color32(40, 60, 160, 255));
            }
        c.Rect(0, 100, 320, 80, new Color32(60, 150, 60, 255));
        for (int x = 0; x < 320; x += 40) c.Rect(x, 100, 20, 80, new Color32(70, 165, 70, 255));
        c.Rect(0, 130, 320, 1, Pal.White); c.Ring(160, 150, 18, Pal.White);
        for (int k = 0; k < 4; k++) { c.Rect(30 + k * 90, 6, 3, 24, Pal.Gray); c.Rect(24 + k * 90, 2, 15, 6, (int)(t * 3 + k) % 2 == 0 ? Pal.White : Pal.Cream); }
    }

    /// <summary>Estúdio de ensaio: espuma acústica, mesa de som e microfone.</summary>
    public static void Studio(PixelCanvas c, float t)
    {
        c.Rect(0, 0, 320, 180, new Color32(40, 34, 46, 255));
        for (int y = 0; y < 110; y += 8)
            for (int x = (y / 8) % 2 * 4; x < 320; x += 8) c.Rect(x, y, 6, 6, new Color32(56, 48, 66, 255));
        c.Rect(0, 110, 320, 70, new Color32(90, 60, 50, 255));
        c.Rect(200, 70, 100, 40, new Color32(30, 30, 34, 255));
        for (int k = 0; k < 12; k++) c.Rect(206 + k * 7, 78 + (int)(Mathf.Sin(t * 5 + k) * 3), 3, 2, k % 3 == 0 ? Pal.Red : Pal.Lime);
        c.Rect(90, 60, 2, 60, Pal.Gray); c.Rect(84, 56, 14, 8, Pal.DarkGray);
        bool rec = (int)(t * 2) % 2 == 0;
        c.Box(20, 14, 60, 14, Pal.Black, rec ? Pal.Red : Pal.DarkRed);
        c.Text("NO AR", 34, 18, rec ? Pal.Red : Pal.DarkRed);
    }

    public static void StudioArrival(PixelCanvas c, float t) => Studio(c, t);

    /// <summary>Praia de Acapulco ao pôr do sol: mar, areia e coqueiro.</summary>
    public static void Acapulco(PixelCanvas c, float t)
    {
        c.VGradient(0, 0, 320, 110, new Color32(250, 140, 90, 255), new Color32(250, 210, 120, 255));
        c.Circle(240, 96, 18, new Color32(255, 230, 150, 255));
        c.Rect(0, 100, 320, 40, new Color32(40, 130, 190, 255));
        for (int k = 0; k < 12; k++) c.Rect((int)Mathf.Repeat(k * 37 + t * 12, 330) - 10, 108 + (k % 4) * 8, 14, 1, Pal.A(Pal.White, 160));
        c.Rect(0, 140, 320, 40, new Color32(236, 210, 150, 255));
        c.Rect(48, 96, 5, 50, Pal.WoodDark);
        for (int k = 0; k < 5; k++) c.Line(50, 96, 50 + Mathf.Cos(k * 1.3f) * 26, 100 + Mathf.Sin(k * 1.3f) * 8 + 4, new Color32(40, 140, 60, 255));
        c.Line(53, 132, 110, 134, Pal.Cream); c.Line(53, 136, 110, 134, Pal.Cream);
    }
}
