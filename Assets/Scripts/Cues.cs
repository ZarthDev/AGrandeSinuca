using UnityEngine;

/// <summary>Tacos personalizados do Acostinho, comprados com a caixinha do táxi.</summary>
public class CueInfo
{
    public string name, desc;
    public int price;
    public Color32 shaft, butt, tip;
    public float aimBonus;     // pixels a mais na linha de mira
    public float powerSpeed = 1f; // velocidade da barra de força (menor = mais preciso)
    public float spinMul = 1f;
    public float powerMul = 1f;
}

public static class Cues
{
    public static readonly CueInfo[] All =
    {
        new CueInfo { name = "TACO DE FABRICA", desc = "O de sempre. Empenado, mas honesto.", price = 0,
            shaft = Pal.WoodLight, butt = Pal.Black, tip = Pal.Cyan },
        new CueInfo { name = "TACO XADREZ DO TAXI", desc = "Mira 60% mais longa.", price = 120,
            shaft = Pal.Taxi, butt = Pal.Black, tip = Pal.White, aimBonus = 72 },
        new CueInfo { name = "TACO PASTEL DE VENTO", desc = "Barra de forca mais lenta: mais precisao.", price = 200,
            shaft = new Color32(236, 176, 70, 255), butt = new Color32(196, 128, 40, 255), tip = Pal.Cream, powerSpeed = 0.6f },
        new CueInfo { name = "TACO CORRENTE DE OURO", desc = "Efeito (seguida/puxada) em dobro.", price = 280,
            shaft = Pal.Gold, butt = Pal.DarkRed, tip = Pal.Gold, spinMul = 2f },
        new CueInfo { name = "TACO BANDEIRA 2", desc = "Tacada 20% mais forte e mira longa.", price = 400,
            shaft = Pal.Red, butt = Pal.White, tip = Pal.Yellow, powerMul = 1.2f, aimBonus = 40 },
        new CueInfo { name = "TACO LENDARIO DO BAIANINHO", desc = "Mira longa, forca precisa e efeito em dobro.", price = -1,
            shaft = new Color32(30, 30, 34, 255), butt = Pal.Gold, tip = Pal.White, aimBonus = 140, powerSpeed = 0.7f, spinMul = 2f, powerMul = 1.2f },
    };

    /// <summary>Índice do taco que só se ganha vencendo o Baianinho (não está à venda).</summary>
    public const int Legendary = 5;

    public static CueInfo Equipped => All[Mathf.Clamp(Game.I.EquippedCue, 0, All.Length - 1)];

    /// <summary>Desenha o taco na horizontal (loja e HUD).</summary>
    public static void DrawFlat(PixelCanvas c, CueInfo cue, int x, int y, int len)
    {
        c.Rect(x, y, len, 3, cue.shaft);
        c.Rect(x, y, len / 3, 3, cue.butt);
        if (cue == All[1]) for (int k = len / 3; k < len; k += 4) c.Rect(x + k, y + 1, 2, 1, Pal.Black);
        if (cue == All[3]) for (int k = 0; k < len; k += 6) c.Set(x + k, y, Pal.White);
        if (cue == All[Legendary]) for (int k = len / 3; k < len; k += 5) c.Set(x + k, y + 1, Pal.Gold);
        c.Rect(x + len, y, 2, 3, cue.tip);
        c.Rect(x, y + 3, len, 1, Pal.A(Pal.Black, 120));
    }
}
