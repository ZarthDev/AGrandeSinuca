using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

/// <summary>Tela de 320x180 desenhada pixel a pixel. Coordenadas com y para baixo.</summary>
public class PixelCanvas
{
    public const int W = 320, H = 180;
    public readonly Color32[] buf = new Color32[W * H];
    public readonly Texture2D tex;

    public PixelCanvas()
    {
        tex = new Texture2D(W, H, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Clamp
        };
    }

    public void Apply()
    {
        tex.SetPixels32(buf);
        tex.Apply(false);
    }

    public Color32[] Snapshot() => (Color32[])buf.Clone();
    public void Restore(Color32[] snap) => System.Array.Copy(snap, buf, buf.Length);

    public void Set(int x, int y, Color32 c)
    {
        if ((uint)x >= W || (uint)y >= H || c.a == 0) return;
        int i = (H - 1 - y) * W + x;
        if (c.a == 255) { buf[i] = c; return; }
        var d = buf[i];
        float a = c.a / 255f;
        buf[i] = new Color32((byte)(d.r + (c.r - d.r) * a), (byte)(d.g + (c.g - d.g) * a), (byte)(d.b + (c.b - d.b) * a), 255);
    }

    public Color32 Get(int x, int y)
    {
        if ((uint)x >= W || (uint)y >= H) return new Color32(0, 0, 0, 255);
        return buf[(H - 1 - y) * W + x];
    }

    /// <summary>Sobe a imagem n linhas (usado para enquadrar a rua acima da caixa de diálogo).</summary>
    public void ShiftUp(int n)
    {
        // y para baixo na tela = linhas de índice menor no buffer
        System.Array.Copy(buf, 0, buf, n * W, (H - n) * W);
    }

    Color32[] zoomTmp;

    /// <summary>Amplia a imagem atual em torno de center (coordenadas da tela), vizinho mais próximo.</summary>
    public void Zoom(Vector2 center, float z)
    {
        if (zoomTmp == null) zoomTmp = new Color32[buf.Length];
        System.Array.Copy(buf, zoomTmp, buf.Length);
        for (int y = 0; y < H; y++)
        {
            int sy = Mathf.Clamp((int)(center.y + (y - H / 2f) / z), 0, H - 1);
            for (int x = 0; x < W; x++)
            {
                int sx = Mathf.Clamp((int)(center.x + (x - W / 2f) / z), 0, W - 1);
                buf[(H - 1 - y) * W + x] = zoomTmp[(H - 1 - sy) * W + sx];
            }
        }
    }

    public void Clear(Color32 c) { for (int i = 0; i < buf.Length; i++) buf[i] = c; }

    public void Rect(int x, int y, int w, int h, Color32 c)
    {
        for (int j = y; j < y + h; j++)
            for (int i = x; i < x + w; i++) Set(i, j, c);
    }

    public void Frame(int x, int y, int w, int h, Color32 c)
    {
        Rect(x, y, w, 1, c); Rect(x, y + h - 1, w, 1, c);
        Rect(x, y, 1, h, c); Rect(x + w - 1, y, 1, h, c);
    }

    /// <summary>Caixa estilo RPG: fundo, borda dupla.</summary>
    public void Box(int x, int y, int w, int h, Color32 bg, Color32 border)
    {
        Rect(x + 1, y + 1, w - 2, h - 2, bg);
        Frame(x, y, w, h, Pal.Black);
        Frame(x + 1, y + 1, w - 2, h - 2, border);
    }

    public void VGradient(int x, int y, int w, int h, Color32 top, Color32 bottom, int bands = 0)
    {
        for (int j = 0; j < h; j++)
        {
            float t = h <= 1 ? 0 : j / (float)(h - 1);
            if (bands > 0) t = Mathf.Floor(t * bands) / bands; // degradê em faixas = cara de pixel art
            var c = Color32.Lerp(top, bottom, t);
            Rect(x, y + j, w, 1, c);
        }
    }

    public void Circle(float cx, float cy, float r, Color32 c)
    {
        int x0 = Mathf.FloorToInt(cx - r), x1 = Mathf.CeilToInt(cx + r);
        int y0 = Mathf.FloorToInt(cy - r), y1 = Mathf.CeilToInt(cy + r);
        float r2 = r * r;
        for (int j = y0; j <= y1; j++)
            for (int i = x0; i <= x1; i++)
            {
                float dx = i + 0.5f - cx, dy = j + 0.5f - cy;
                if (dx * dx + dy * dy <= r2) Set(i, j, c);
            }
    }

    public void Ring(float cx, float cy, float r, Color32 c)
    {
        int steps = Mathf.Max(12, (int)(r * 7));
        for (int k = 0; k < steps; k++)
        {
            float a = k * Mathf.PI * 2 / steps;
            Set(Mathf.FloorToInt(cx + Mathf.Cos(a) * r), Mathf.FloorToInt(cy + Mathf.Sin(a) * r), c);
        }
    }

    public void Line(float x0, float y0, float x1, float y1, Color32 c, int dash = 0, int dashOffset = 0)
    {
        float dx = x1 - x0, dy = y1 - y0;
        int steps = Mathf.Max(1, Mathf.CeilToInt(Mathf.Max(Mathf.Abs(dx), Mathf.Abs(dy))));
        for (int k = 0; k <= steps; k++)
        {
            if (dash > 0 && ((k + dashOffset) / dash) % 2 == 1) continue;
            float t = k / (float)steps;
            Set(Mathf.FloorToInt(x0 + dx * t), Mathf.FloorToInt(y0 + dy * t), c);
        }
    }

    public void Darken(int x, int y, int w, int h, byte alpha) => Rect(x, y, w, h, new Color32(0, 0, 0, alpha));

    // ---------------- Fonte bitmap 3x5 ----------------

    static readonly Dictionary<char, string> Glyphs = new Dictionary<char, string>
    {
        {'A',"010101111101101"},{'B',"110101110101110"},{'C',"011100100100011"},{'D',"110101101101110"},
        {'E',"111100110100111"},{'F',"111100110100100"},{'G',"011100101101011"},{'H',"101101111101101"},
        {'I',"111010010010111"},{'J',"001001001101010"},{'K',"101101110101101"},{'L',"100100100100111"},
        {'M',"101111111101101"},{'N',"110101101101101"},{'O',"010101101101010"},{'P',"110101110100100"},
        {'Q',"010101101110011"},{'R',"110101110101101"},{'S',"011100010001110"},{'T',"111010010010010"},
        {'U',"101101101101111"},{'V',"101101101101010"},{'W',"101101111111101"},{'X',"101101010101101"},
        {'Y',"101101010010010"},{'Z',"111001010100111"},
        {'0',"111101101101111"},{'1',"010110010010111"},{'2',"110001010100111"},{'3',"110001010001110"},
        {'4',"101101111001001"},{'5',"111100110001110"},{'6',"011100111101111"},{'7',"111001010010010"},
        {'8',"111101111101111"},{'9',"111101111001110"},
        {'.',"000000000000010"},{',',"000000000010100"},{'!',"010010010000010"},{'?',"110001010000010"},
        {':',"000010000010000"},{'-',"000000111000000"},{'+',"000010111010000"},{'/',"001001010100100"},
        {'$',"011110010011110"},{'\'',"010010000000000"},{'(',"001010010010001"},{')',"100010010010100"},
        {'%',"101001010100101"},{'"',"101101000000000"},{'>',"100010001010100"},{'<',"001010100010001"},
        {'=',"000111000111000"},{'*',"000101010101000"},{' ',"000000000000000"}
    };

    public static string Clean(string s)
    {
        var n = s.ToUpperInvariant().Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(n.Length);
        foreach (var ch in n)
            if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark) sb.Append(ch);
        return sb.ToString();
    }

    public static int TextWidth(string s, int scale = 1)
    {
        int best = 0, cur = 0;
        foreach (var ch in s)
        {
            if (ch == '\n') { best = Mathf.Max(best, cur); cur = 0; continue; }
            cur += 4 * scale;
        }
        return Mathf.Max(best, cur) - (s.Length > 0 ? scale : 0);
    }

    public void Glyph(char ch, int x, int y, Color32 c, int scale)
    {
        if (!Glyphs.TryGetValue(ch, out var g)) g = Glyphs['?'];
        for (int k = 0; k < 15; k++)
            if (g[k] == '1') Rect(x + (k % 3) * scale, y + (k / 3) * scale, scale, scale, c);
    }

    /// <summary>Escreve texto (acentos removidos, tudo maiúsculo). Retorna a largura.</summary>
    public int Text(string s, int x, int y, Color32 c, int scale = 1, bool shadow = false, Color32? shadowColor = null)
    {
        s = Clean(s);
        if (shadow)
        {
            var sc = shadowColor ?? Pal.Black;
            Text(s, x + scale, y + scale, sc, scale);
        }
        int cx = x, cy = y;
        foreach (var ch in s)
        {
            if (ch == '\n') { cx = x; cy += 6 * scale; continue; }
            Glyph(ch, cx, cy, c, scale);
            cx += 4 * scale;
        }
        return TextWidth(s, scale);
    }

    public void TextCenter(string s, int cx, int y, Color32 c, int scale = 1, bool shadow = true)
    {
        s = Clean(s);
        Text(s, cx - TextWidth(s, scale) / 2, y, c, scale, shadow);
    }

    public void TextOutline(string s, int x, int y, Color32 c, Color32 outline, int scale)
    {
        s = Clean(s);
        for (int ox = -1; ox <= 1; ox++)
            for (int oy = -1; oy <= 1; oy++)
                if (ox != 0 || oy != 0) Text(s, x + ox * scale, y + oy * scale, outline, scale);
        Text(s, x, y, c, scale);
    }

    /// <summary>Quebra o texto para caber em maxChars por linha.</summary>
    public static List<string> Wrap(string text, int maxChars)
    {
        var lines = new List<string>();
        var cur = new StringBuilder();
        foreach (var word in Clean(text).Split(' '))
        {
            if (cur.Length > 0 && cur.Length + 1 + word.Length > maxChars)
            {
                lines.Add(cur.ToString());
                cur.Clear();
            }
            if (cur.Length > 0) cur.Append(' ');
            cur.Append(word);
        }
        if (cur.Length > 0) lines.Add(cur.ToString());
        return lines;
    }
}

/// <summary>Paleta do jogo: subúrbio ao entardecer, boteco, feltro verde.</summary>
public static class Pal
{
    static Color32 C(int r, int g, int b) => new Color32((byte)r, (byte)g, (byte)b, 255);
    public static readonly Color32 Black = C(16, 12, 20), White = C(244, 240, 228), Gray = C(120, 116, 128), DarkGray = C(58, 54, 66);
    public static readonly Color32 Yellow = C(252, 204, 60), Orange = C(240, 128, 40), Red = C(214, 52, 52), DarkRed = C(122, 28, 40);
    public static readonly Color32 Blue = C(52, 96, 210), Navy = C(28, 32, 72), Purple = C(112, 52, 150), Pink = C(240, 120, 160);
    public static readonly Color32 Green = C(40, 150, 72), Felt = C(24, 120, 70), FeltDark = C(18, 96, 56), FeltLight = C(32, 138, 82);
    public static readonly Color32 Wood = C(120, 64, 32), WoodDark = C(78, 40, 22), WoodLight = C(168, 98, 50);
    public static readonly Color32 Gold = C(250, 196, 40), Cyan = C(96, 220, 230), Skin = C(232, 172, 128), SkinDark = C(186, 120, 84);
    public static readonly Color32 Brick = C(140, 56, 44), BrickDark = C(104, 40, 34), Taxi = C(250, 200, 30), Lime = C(160, 230, 60);
    public static readonly Color32 Maroon = C(110, 30, 30), Teal = C(30, 120, 130), Cream = C(250, 230, 180);
    public static Color32 A(Color32 c, byte a) => new Color32(c.r, c.g, c.b, a);
}
