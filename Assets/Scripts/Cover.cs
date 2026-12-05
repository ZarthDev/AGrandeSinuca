using UnityEngine;

/// <summary>Capa do jogo: o cenário do menu com o letreiro grande, o taxista e a chamada. Usada para gerar a arte de capa.</summary>
public class Cover : IScreen
{
    float t = 2.2f;

    public void Update(float dt)
    {
        t += dt;
        if (Input.anyKeyDown || Game.I.Clicked) Game.I.GoToMenu();
    }

    public void Draw(PixelCanvas c)
    {
        Photos.Suppressed = true; // capa sem fotos: vai para o repositório
        bool bat = Art.Batmobile;
        Art.Batmobile = false; // a capa é do táxi amarelo
        MainMenu.Backdrop(c, t, 196, 1);
        Art.Batmobile = bat;
        c.Darken(0, 0, 320, 180, 40);
        const string title = "A GRANDE";
        const string title2 = "SINUCA";
        c.TextOutline(title, 160 - PixelCanvas.TextWidth(title, 3) / 2, 8, Pal.Yellow, Pal.DarkRed, 3);
        c.TextOutline(title2, 160 - PixelCanvas.TextWidth(title2, 5) / 2, 30, Pal.Orange, Pal.DarkRed, 5);
        int by = 68;
        c.Rect(92, by, 136, 13, Pal.Taxi);
        for (int k = 0; k < 34; k++) { c.Rect(92 + k * 4, by, 4, 2, k % 2 == 0 ? Pal.Black : Pal.White); c.Rect(92 + k * 4, by + 11, 4, 2, k % 2 == 0 ? Pal.White : Pal.Black); }
        c.TextCenter("OPERACAO TAXISTA", 160, by + 3, Pal.Red, 1);
        // taxista, família e o taco
        Art.Portrait(c, Cast.Acostinho, 12, 92, 3);
        Art.Portrait(c, Cast.Bebela, 266, 104, 2, false, false, true);
        c.Line(52, 176, 120, 96, Pal.WoodLight); c.Line(53, 176, 121, 96, Pal.WoodDark); c.Rect(119, 95, 3, 2, Pal.Cyan);
        for (int k = 0; k < 3; k++) Art.Ball(c, 130 + k * 12, 110 - (k % 2) * 4, 5, new[] { 8, 1, 9 }[k]);
        c.TextCenter("UM TAXISTA. UM PASTEL CARO DEMAIS.", 190, 128, Pal.White, 1, true);
        c.TextCenter("E A MAIOR PARTIDA DA VIDA DELE.", 190, 138, Pal.Gold, 1, true);
        c.TextCenter("ARTHUR MARTINS (ZARTHDEV)", 190, 168, Pal.Cream, 1, true);
        Photos.Suppressed = false;
    }
}
