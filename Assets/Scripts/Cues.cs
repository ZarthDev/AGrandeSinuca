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
    public int shop;              // 0: Seu Juju (bairro), 1: Tacos da Orla, -1: prêmio (não está à venda)

    // atributos de 0 a 1 para as barras da loja
    public float Aim => Mathf.Clamp01(aimBonus / 180f);
    public float Power => Mathf.Clamp01((powerMul - 1f) / 0.4f);
    public float Spin => Mathf.Clamp01((spinMul - 1f) / 1.5f);
    public float Control => Mathf.Clamp01((1f - powerSpeed) / 0.45f);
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
        new CueInfo { name = "TACO LENDARIO DO BAIANINHO", desc = "Premio: vencer o Baianinho de Maua.", price = -1, shop = -1,
            shaft = new Color32(30, 30, 34, 255), butt = Pal.Gold, tip = Pal.White, aimBonus = 140, powerSpeed = 0.7f, spinMul = 2f, powerMul = 1.2f },
        // Tacos da Orla (Copacabana)
        new CueInfo { name = "TACO CALCADAO", desc = "Ondinhas no cabo. Mira longa e firme.", price = 180, shop = 1,
            shaft = Pal.White, butt = Pal.Black, tip = Pal.Cyan, aimBonus = 100, powerSpeed = 0.85f },
        new CueInfo { name = "TACO PAO DE ACUCAR", desc = "Efeito absurdo: a branca faz curva.", price = 260, shop = 1,
            shaft = new Color32(120, 170, 120, 255), butt = new Color32(60, 100, 70, 255), tip = Pal.White, spinMul = 2.5f, aimBonus = 50 },
        new CueInfo { name = "TACO MARACANA", desc = "Forca de chute de fora da area.", price = 340, shop = 1,
            shaft = Pal.Yellow, butt = Pal.Green, tip = Pal.Blue, powerMul = 1.35f, spinMul = 1.3f },
        new CueInfo { name = "TACO CRISTO REDENTOR", desc = "Bracos abertos: mira enorme, forca calma.", price = 450, shop = 1,
            shaft = new Color32(230, 230, 220, 255), butt = new Color32(170, 170, 160, 255), tip = Pal.Gold, aimBonus = 180, powerSpeed = 0.6f },
        new CueInfo { name = "TACO PRAIA DE COPA", desc = "Tudo bom ao mesmo tempo. Caro como a orla.", price = 520, shop = 1,
            shaft = new Color32(240, 210, 150, 255), butt = new Color32(40, 120, 200, 255), tip = Pal.Pink, aimBonus = 120, powerMul = 1.25f, spinMul = 1.8f, powerSpeed = 0.8f },
        new CueInfo { name = "TACO DO CAMPEAO ESTADUAL", desc = "Premio: vencer o Marcos Mion na final.", price = -1, shop = -1,
            shaft = Pal.Gold, butt = Pal.Purple, tip = Pal.White, aimBonus = 160, powerMul = 1.3f, spinMul = 2f, powerSpeed = 0.7f },
        new CueInfo { name = "SABRE DE LUZ VERMELHO", desc = "Premio: vencer o Darth Vader. Zumbido incluso.", price = -1, shop = -1,
            shaft = new Color32(255, 50, 50, 255), butt = new Color32(170, 170, 180, 255), tip = Pal.White, aimBonus = 180, powerMul = 1.4f, spinMul = 2.2f, powerSpeed = 0.65f },
        // Tacos do Strip (Las Vegas)
        new CueInfo { name = "TACO NEON DO STRIP", desc = "Brilha no escuro. Mira enorme e muito controle.", price = 600, shop = 2,
            shaft = new Color32(60, 230, 255, 255), butt = new Color32(255, 60, 200, 255), tip = Pal.White, aimBonus = 170, powerSpeed = 0.6f, spinMul = 1.6f },
        new CueInfo { name = "TACO HIGH ROLLER", desc = "Ouro e marfim. Para quem aposta alto.", price = 800, shop = 2,
            shaft = new Color32(250, 244, 220, 255), butt = Pal.Gold, tip = Pal.Gold, aimBonus = 150, powerMul = 1.35f, spinMul = 2.2f, powerSpeed = 0.7f },
    };

    /// <summary>Taco dado por vencer o Darth Vader.</summary>
    public const int Sabre = 12;

    /// <summary>Taco dado ao campeão estadual.</summary>
    public const int Champion = 11;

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
        if (cue == All[Sabre]) { c.Rect(x + len / 3, y - 1, len - len / 3, 5, new Color32(255, 40, 40, 90)); c.Rect(x + len / 3, y + 1, len - len / 3, 1, Pal.White); }
        c.Rect(x + len, y, 2, 3, cue.tip);
        c.Rect(x, y + 3, len, 1, Pal.A(Pal.Black, 120));
    }
}
