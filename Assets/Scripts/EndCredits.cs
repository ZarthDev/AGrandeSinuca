using UnityEngine;

/// <summary>Créditos finais depois da Batcaverna: Batman e Acostinho jogando ao fundo, texto subindo.</summary>
public class EndCredits : IScreen
{
    readonly System.Action onDone;
    float t;

    public EndCredits(System.Action onDone) { this.onDone = onDone; Game.I.Music.Play(Song.Credits, 0.5f, false); }

    int Total
    {
        get { int n = 0; foreach (var l in MainMenu.CreditLines) n += l.scale == 2 ? 16 : 10; return n; }
    }

    public void Update(float dt)
    {
        t += dt;
        bool skip = t > 1f && (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Game.I.Clicked);
        if (skip || t * 16f > Total + 200) onDone();
    }

    public void Draw(PixelCanvas c)
    {
        VegasArt.Batcave(c, t);
        // a mesa da Batcaverna com os dois jogando
        c.Rect(100, 128, 120, 34, Pal.Gold); c.Rect(104, 132, 112, 26, new Color32(70, 20, 110, 255));
        float k = Mathf.Repeat(t * 0.5f, 1f);
        c.Circle(120 + k * 80, 145, 2, Pal.White); c.Circle(190, 140, 2, Pal.Black);
        Overworld.Walker(c, Cast.Acostinho, 90, 160, 3, 0);
        Overworld.Walker(c, Cast.Batman, 232, 160, 2, 0);
        c.Darken(60, 0, 200, 124, 150);
        Color32[] cols = { Pal.White, Pal.Yellow, Pal.Pink, Pal.Cyan };
        float y = 124 - t * 16f;
        foreach (var (text, color, scale) in MainMenu.CreditLines)
        {
            int h = scale == 2 ? 16 : 10;
            if (y > -16 && y < 118) c.TextCenter(text, 160, Mathf.RoundToInt(y), cols[color], scale, true);
            y += h;
        }
        c.Text("ESC PULA", 268, 4, Pal.A(Pal.White, 140));
    }
}
