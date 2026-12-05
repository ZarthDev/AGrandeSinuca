using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>
/// Retratos a partir de fotos em StreamingAssets/Retratos/&lt;id&gt;.png|jpg.
/// A foto é recortada em 4:5, reduzida para poucos pixels, posterizada e ganha
/// a boca animada estilo cutscene de fliperama: o queixo desce e abre um vão escuro.
/// Sem foto, o jogo usa o retrato desenhado em Art.Portrait.
/// Ajuste fino opcional em Retratos/boca.txt, uma linha por foto: "id alturaDaBoca" (0 a 1, do topo).
/// </summary>
public static class Photos
{
    class Entry
    {
        public Color32[] src;   // de baixo para cima, como a textura
        public int w, h;
        public float mouthY = 0.72f;
        public readonly Dictionary<int, Color32[]> cache = new Dictionary<int, Color32[]>();
    }

    static Dictionary<string, Entry> entries;

    public static string Folder => Path.Combine(Application.streamingAssetsPath, "Retratos");

    static void LoadAll()
    {
        entries = new Dictionary<string, Entry>();
        if (!Directory.Exists(Folder)) return;
        foreach (var file in Directory.GetFiles(Folder))
        {
            var ext = Path.GetExtension(file).ToLowerInvariant();
            if (ext != ".png" && ext != ".jpg" && ext != ".jpeg") continue;
            var tex = new Texture2D(2, 2);
            if (!tex.LoadImage(File.ReadAllBytes(file))) { Object.Destroy(tex); continue; }
            entries[Path.GetFileNameWithoutExtension(file).ToLowerInvariant()] = new Entry { src = tex.GetPixels32(), w = tex.width, h = tex.height };
            Object.Destroy(tex);
        }
        var cfg = Path.Combine(Folder, "boca.txt");
        if (File.Exists(cfg))
            foreach (var line in File.ReadAllLines(cfg))
            {
                var parts = line.Split(' ');
                if (parts.Length == 2 && entries.TryGetValue(parts[0].ToLowerInvariant(), out var e) &&
                    float.TryParse(parts[1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var y))
                    e.mouthY = Mathf.Clamp01(y);
            }
    }

    /// <summary>
    /// Média de cor de um retângulo da foto (frações de 0 a 1, medidas a partir do topo).
    /// Usada para os bonecos de rua terem o cabelo, a pele e a roupa da foto.
    /// </summary>
    static Color32 Average(Entry e, float x0, float y0, float x1, float y1)
    {
        long r = 0, g = 0, b = 0, n = 0;
        int ax = (int)(x0 * e.w), bx = (int)(x1 * e.w);
        int ay = (int)((1 - y1) * e.h), by = (int)((1 - y0) * e.h); // textura de baixo para cima
        for (int y = ay; y < by; y += 2)
            for (int x = ax; x < bx; x += 2)
            {
                var p = e.src[y * e.w + x];
                r += p.r; g += p.g; b += p.b; n++;
            }
        if (n == 0) return Pal.Gray;
        return new Color32((byte)(r / n), (byte)(g / n), (byte)(b / n), 255);
    }

    static Color32 Punch(Color32 c)
    {
        Color.RGBToHSV(c, out var h, out var sat, out var v);
        return Color.HSVToRGB(h, Mathf.Clamp01(sat * 1.3f), Mathf.Clamp01(v * 1.08f));
    }

    /// <summary>Copia cabelo, pele e roupa da foto para o boneco do personagem.</summary>
    public static void ApplyLook(Face f)
    {
        if (!Has(f.id) || f.handmade) return;
        var e = entries[f.id];
        var skin = Punch(Average(e, 0.38f, 0.46f, 0.62f, 0.58f));
        var hair = Punch(Average(e, 0.35f, 0.03f, 0.65f, 0.12f));
        var shirt = Punch(Average(e, 0.30f, 0.92f, 0.70f, 0.99f));
        f.skin = skin;
        if (f.style == HairStyle.Cap) f.accent = hair;
        else if (f.style != HairStyle.Bald) f.hair = hair;
        if (f != Cast.Acostinho) f.shirt = shirt;
    }

    /// <summary>Quando ligado, desenha os retratos à mão (a capa não leva fotos de pessoas reais).</summary>
    public static bool Suppressed;

    public static bool Has(string id)
    {
        if (Suppressed) return false;
        if (entries == null) LoadAll();
        return id != null && entries.ContainsKey(id);
    }

    /// <summary>Reduz a foto para tw x th (de cima para baixo), com contraste e paleta reduzida.</summary>
    static Color32[] Pixelate(Entry e, int tw, int th)
    {
        int key = tw * 1000 + th;
        if (e.cache.TryGetValue(key, out var done)) return done;

        float cw = Mathf.Min(e.w, e.h * 0.8f);
        float ch = cw * 1.25f;
        float x0 = (e.w - cw) / 2f;
        float topY = e.h - 1 - Mathf.Max(0, (e.h - ch) * 0.15f); // rostos costumam ficar no alto da foto
        var outPx = new Color32[tw * th];
        float bw = cw / tw, bh = ch / th;
        for (int j = 0; j < th; j++)
            for (int i = 0; i < tw; i++)
            {
                float r = 0, g = 0, b = 0; int n = 0;
                int sx0 = (int)(x0 + i * bw), sx1 = Mathf.Max(sx0 + 1, (int)(x0 + (i + 1) * bw));
                int sy1 = (int)(topY - j * bh), sy0 = Mathf.Min(sy1 - 1, (int)(topY - (j + 1) * bh));
                for (int y = Mathf.Max(0, sy0); y < Mathf.Min(e.h, sy1); y += 2)
                    for (int x = Mathf.Max(0, sx0); x < Mathf.Min(e.w, sx1); x += 2)
                    {
                        var c = e.src[y * e.w + x];
                        r += c.r; g += c.g; b += c.b; n++;
                    }
                if (n == 0) n = 1;
                outPx[j * tw + i] = Posterize(r / n, g / n, b / n);
            }
        e.cache[key] = outPx;
        return outPx;
    }

    static Color32 Posterize(float r, float g, float b)
    {
        // contraste + saturação, depois 6 níveis por canal: cara de pixel art
        float lum = (r + g + b) / 3f;
        r = lum + (r - lum) * 1.15f; g = lum + (g - lum) * 1.15f; b = lum + (b - lum) * 1.15f;
        r = (r - 128) * 1.08f + 128; g = (g - 128) * 1.08f + 128; b = (b - 128) * 1.08f + 128;
        byte Q(float v) => (byte)Mathf.Min(255, Mathf.Round(Mathf.Clamp(v, 0, 255) / 32f) * 32);
        return new Color32(Q(r), Q(g), Q(b), 255);
    }

    /// <summary>Desenha o retrato com o mesmo tamanho do desenhado (16x20 na escala s), em pixels de 2.</summary>
    public static void Draw(PixelCanvas c, string id, int x, int y, int s, bool talk, bool flip)
    {
        var e = entries[id];
        int tw = 8 * s, th = 10 * s;
        var px = Pixelate(e, tw, th);
        int mouth = Mathf.RoundToInt(e.mouthY * th);
        int gap = talk ? Mathf.Max(1, th / 14) : 0;
        int jawL = tw * 4 / 10, jawR = tw - jawL, jawEnd = Mathf.Min(th, mouth + th / 4);
        var mouthCol = new Color32(70, 14, 24, 255);

        for (int j = 0; j < th; j++)
            for (int i = 0; i < tw; i++)
            {
                int si = flip ? tw - 1 - i : i;
                Color32 col;
                bool jaw = gap > 0 && i >= jawL && i < jawR && j >= mouth && j < jawEnd;
                if (jaw && j < mouth + gap) col = mouthCol;
                else if (jaw) col = px[(j - gap) * tw + si];
                else col = px[j * tw + si];
                if ((j & 1) == 1) col = Color32.Lerp(col, Pal.Black, 0.12f); // scanline
                c.Rect(x + i * 2, y + j * 2, 2, 2, col);
            }
        // moldura neon
        var frame = ((int)(Time.time * 4) & 1) == 0 ? Pal.Pink : Pal.Cyan;
        c.Frame(x - 1, y - 1, tw * 2 + 2, th * 2 + 2, frame);
    }
}
