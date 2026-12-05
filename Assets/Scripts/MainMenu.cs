using UnityEngine;

/// <summary>Menu principal: rua do bairro em paralaxe, táxi passando, letreiro animado.</summary>
public class MainMenu : IScreen
{
    enum Page { Main, Help, Credits }

    readonly string[] Options = Game.HasSave
        ? new[] { "CONTINUAR", "NOVO JOGO", "MODO TREINO", "COMO JOGAR", "CREDITOS", "SAIR" }
        : new[] { "NOVO JOGO", "MODO TREINO", "COMO JOGAR", "CREDITOS", "SAIR" };
    const string Title = "A GRANDE SINUCA";
    const string Subtitle = "OPERACAO TAXISTA";

    Page page = Page.Main;
    int sel;
    float t, taxiX = -60, taxiDir = 1;
    readonly float[] confettiX = new float[30], confettiY = new float[30];

    public MainMenu()
    {
        Game.I.Music.SetMood(1f, true);
        for (int i = 0; i < confettiX.Length; i++) { confettiX[i] = Random.Range(0, 320); confettiY[i] = Random.Range(-180, 0); }
    }

    public void Update(float dt)
    {
        t += dt;
        taxiX += taxiDir * 70 * dt;
        if (taxiX > 360) taxiDir = -1;
        if (taxiX < -80) taxiDir = 1;
        for (int i = 0; i < confettiX.Length; i++)
        {
            confettiY[i] += (20 + i % 5 * 6) * dt;
            confettiX[i] += Mathf.Sin(t * 2 + i) * 8 * dt;
            if (confettiY[i] > 180) { confettiY[i] = -4; confettiX[i] = Random.Range(0, 320); }
        }

        if (page != Page.Main)
        {
            if (Game.I.Clicked || Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
            { page = Page.Main; Game.I.Sfx.Play(Game.I.Sfx.blip); }
            return;
        }

        int prev = sel;
        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S)) sel = (sel + 1) % Options.Length;
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W)) sel = (sel + Options.Length - 1) % Options.Length;
        bool mouseOn = false;
        for (int i = 0; i < Options.Length; i++)
        {
            var m = Game.I.Mouse;
            if (Mathf.Abs(m.y - (OptionY(i) + 5)) < 7 && Mathf.Abs(m.x - 160) < 60)
            {
                if (Game.I.MouseMoved) sel = i;
                mouseOn = sel == i;
            }
        }
        if (prev != sel) Game.I.Sfx.Play(Game.I.Sfx.blip);

        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space) || (Game.I.Clicked && mouseOn))
        {
            Game.I.Sfx.Play(Game.I.Sfx.power);
            switch (Options[sel])
            {
                case "CONTINUAR": Game.I.ContinueGame(); break;
                case "NOVO JOGO": Game.I.NewGame(); break;
                case "MODO TREINO": Game.I.SetScreen(new Training()); break;
                case "COMO JOGAR": page = Page.Help; break;
                case "CREDITOS": page = Page.Credits; break;
                case "SAIR":
                    Application.Quit();
#if UNITY_EDITOR
                    UnityEditor.EditorApplication.isPlaying = false;
#endif
                    break;
            }
        }
    }

    static int OptionY(int i) => 103 + i * 11;

    public void Draw(PixelCanvas c)
    {
        Art.Street(c, t * 40, t, true);
        Art.Taxi(c, (int)taxiX, 146, t, taxiDir < 0);

        Color32[] conf = { Pal.Yellow, Pal.Green, Pal.Pink, Pal.Cyan, Pal.Orange };
        for (int i = 0; i < confettiX.Length; i++) c.Rect((int)confettiX[i], (int)confettiY[i], 2, (i + (int)(t * 6)) % 2 + 1, conf[i % conf.Length]);

        if (page == Page.Main) DrawMain(c);
        else if (page == Page.Help) DrawHelp(c);
        else DrawCredits(c);
    }

    void DrawMain(PixelCanvas c)
    {
        // letreiro: cada letra pula no ritmo, cor alterna entre amarelo e laranja
        int scale = 4;
        int w = PixelCanvas.TextWidth(Title, scale);
        int x = 160 - w / 2;
        for (int i = 0; i < Title.Length; i++)
        {
            int bob = Mathf.RoundToInt(Mathf.Sin(t * 5 - i * 0.5f) * 3);
            var col = ((int)(t * 4) + i) % 6 == 0 ? Pal.White : (i % 2 == 0 ? Pal.Yellow : Pal.Orange);
            string ch = Title[i].ToString();
            c.TextOutline(ch, x + i * 4 * scale, 14 + bob, col, Pal.DarkRed, scale);
        }

        // faixa xadrez de táxi com o subtítulo
        int by = 46;
        c.Rect(54, by, 212, 18, Pal.Taxi);
        for (int k = 0; k < 53; k++) { c.Rect(54 + k * 4, by, 4, 2, k % 2 == 0 ? Pal.Black : Pal.White); c.Rect(54 + k * 4, by + 16, 4, 2, k % 2 == 0 ? Pal.White : Pal.Black); }
        c.TextCenter(Subtitle, 160, by + 4, Pal.Red, 2);

        // Acostinho piscando ao lado do letreiro
        Art.Portrait(c, Cast.Acostinho, 24, 76, 3, (int)(t * 3) % 4 == 0, Mathf.Repeat(t, 3f) < 0.15f);
        // bolinhas de sinuca quicando
        for (int n = 1; n <= 3; n++)
        {
            float bounce = Mathf.Abs(Mathf.Sin(t * 3 + n));
            Art.Ball(c, 270 + n * 10, 92 - bounce * 18, 4, new[] { 1, 8, 9 }[n - 1]);
        }

        c.Box(100, 97, 120, 10 + Options.Length * 11, Pal.A(Pal.Navy, 220), Pal.Yellow);
        for (int i = 0; i < Options.Length; i++)
        {
            bool on = i == sel;
            int y = OptionY(i);
            c.TextCenter(Options[i], 160, y, on ? Pal.Yellow : Pal.White, 1);
            if (on)
            {
                int bx = 160 - PixelCanvas.TextWidth(Options[i]) / 2 - 10 + Mathf.RoundToInt(Mathf.Sin(t * 10) * 2);
                Art.Ball(c, bx, y + 2, 3.5f, 0);
            }
        }

        if ((int)(t * 2) % 2 == 0) c.TextCenter("SETAS/MOUSE + ENTER/CLIQUE", 160, 172, Pal.Cream, 1);
    }

    void DrawHelp(PixelCanvas c)
    {
        c.Box(16, 10, 288, 160, Pal.A(Pal.Navy, 235), Pal.Yellow);
        c.TextCenter("COMO JOGAR", 160, 16, Pal.Yellow, 2);
        string[] lines =
        {
            "MOUSE: MIRA. SEGURE O CLIQUE (OU ESPACO) PARA",
            "CARREGAR A FORCA E SOLTE PARA TACAR.",
            "A/D OU SETAS: AJUSTE FINO (SHIFT = MAIS FINO).",
            "W/S: EFEITO NA BRANCA (SEGUIDA OU PUXADA).",
            "BOTAO DIREITO: CANCELA A TACADA.",
            "",
            "BOLA 8 CONTRA A CPU, UM DE CADA VEZ.",
            "1O A ENCACAPAR ESCOLHE: LISAS OU LISTRADAS.",
            "ENCACAPOU A SUA? JOGA DE NOVO. FALTA: BOLA NA MAO.",
            "LIMPE O SEU GRUPO E MATE A 8. A 8 ANTES: PERDE.",
            "",
            "PASSE A BRANCA NOS ICONES PARA PEGAR PODERES.",
            "USE COM 1, 2, 3 OU CLICANDO NO PAINEL. ESC: PAUSA.",
        };
        for (int i = 0; i < lines.Length; i++) c.Text(lines[i], 24, 32 + i * 8, Pal.White);
        for (int k = 0; k < 6; k++)
        {
            int px = 30 + (k % 3) * 92, py = 142 + (k / 3) * 13;
            Art.PowerIcon(c, k, px, py + 2, t);
            c.Text(Art.PowerShort[k], px + 8, py, Pal.Cyan);
        }
    }

    void DrawCredits(PixelCanvas c)
    {
        c.Box(30, 20, 260, 140, Pal.A(Pal.Navy, 235), Pal.Yellow);
        c.TextCenter("CREDITOS", 160, 28, Pal.Yellow, 2);
        string[] lines =
        {
            "A GRANDE SINUCA: OPERACAO TAXISTA",
            "",
            "UMA PARODIA DE FA, FEITA COM CARINHO",
            "PELO SUBURBIO E PELOS PASTEIS.",
            "",
            "ARTE, MUSICA E SOM GERADOS POR CODIGO.",
            "TRILHA: SAMBA-SOUL PROCEDURAL.",
            "",
            "NENHUM TAXIMETRO FOI ADULTERADO",
            "DURANTE A PRODUCAO DESTE JOGO.",
        };
        for (int i = 0; i < lines.Length; i++) c.TextCenter(lines[i], 160, 50 + i * 9, Pal.White, 1);
        Art.Pastel(c, 150, 142, 2);
    }
}
