using UnityEngine;

/// <summary>
/// Menu principal: noite de céu roxo com o horizonte dos mundos (morro carioca, prédios do
/// bairro, neon distante), táxi passando na avenida, o taxista com o taco e o letreiro.
/// Nada de spoiler: só o que o jogador já vê no começo e uma ponta de mistério no horizonte.
/// </summary>
public class MainMenu : IScreen
{
    enum Page { Main, Help, Credits, Options }

    readonly string[] Items = BuildItems();
    const string Title = "A GRANDE SINUCA";
    const string Subtitle = "OPERACAO TAXISTA";

    static string[] BuildItems()
    {
        var l = new System.Collections.Generic.List<string>();
        if (Game.HasSave) l.Add("CONTINUAR");
        l.Add("NOVO JOGO");
        if (Game.I.GameFinished) l.Add("NEW GAME+");
        l.AddRange(new[] { "MODO TREINO", "CONQUISTAS", "BIOGRAFIAS", "OPCOES", "COMO JOGAR", "CREDITOS", "SAIR" });
        return l.ToArray();
    }

    Page page = Page.Main;
    float creditsStart;
    int sel;
    float t, taxiX = -60, taxiDir = 1;
    readonly OptionsPanel options = new OptionsPanel();

    public void DebugOptions() => page = Page.Options;

    public MainMenu()
    {
        Game.I.Music.Play(Song.Menu, 1f, true);
    }

    public void Update(float dt)
    {
        t += dt;
        taxiX += taxiDir * 70 * dt;
        if (taxiX > 360) taxiDir = -1;
        if (taxiX < -80) taxiDir = 1;

        if (page == Page.Options) { if (options.Update(dt)) page = Page.Main; return; }
        if (page != Page.Main)
        {
            if (Game.I.Clicked || Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
            { page = Page.Main; Game.I.Sfx.Play(Game.I.Sfx.blip); }
            return;
        }

        int prev = sel;
        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S)) sel = (sel + 1) % Items.Length;
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W)) sel = (sel + Items.Length - 1) % Items.Length;
        bool mouseOn = false;
        for (int i = 0; i < Items.Length; i++)
        {
            var m = Game.I.Mouse;
            if (Mathf.Abs(m.y - (OptionY(i) + 3)) < 5 && m.x > MenuX - 4 && m.x < MenuX + MenuW)
            {
                if (Game.I.MouseMoved) sel = i;
                mouseOn = sel == i;
            }
        }
        if (prev != sel) Game.I.Sfx.Play(Game.I.Sfx.blip);

        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space) || (Game.I.Clicked && mouseOn))
        {
            Game.I.Sfx.Play(Game.I.Sfx.power);
            switch (Items[sel])
            {
                case "CONTINUAR": Game.I.ContinueGame(); break;
                case "NOVO JOGO": Game.I.NewGame(); break;
                case "NEW GAME+": Game.I.StartNewGamePlus(); break;
                case "MODO TREINO": Game.I.SetScreen(new Training()); break;
                case "CONQUISTAS": Game.I.SetScreen(new AchievementsScreen(Game.I.GoToMenu)); break;
                case "BIOGRAFIAS": Game.I.SetScreen(new Bios(Game.I.GoToMenu)); break;
                case "OPCOES": page = Page.Options; break;
                case "COMO JOGAR": page = Page.Help; break;
                case "CREDITOS": page = Page.Credits; creditsStart = t; break;
                case "SAIR":
                    Application.Quit();
#if UNITY_EDITOR
                    UnityEditor.EditorApplication.isPlaying = false;
#endif
                    break;
            }
        }
    }

    const int MenuX = 214, MenuW = 98;
    int OptionY(int i) => 172 - Items.Length * 10 + i * 10 - 4;

    public void Draw(PixelCanvas c)
    {
        Backdrop(c, t, taxiX, taxiDir);
        if (page == Page.Main) DrawMain(c);
        else if (page == Page.Help) DrawHelp(c);
        else if (page == Page.Options) options.Draw(c);
        else DrawCredits(c);
    }

    /// <summary>Cenário do menu e da capa: céu, horizonte dos mundos, avenida e táxi.</summary>
    public static void Backdrop(PixelCanvas c, float t, float taxiX, float taxiDir)
    {
        c.VGradient(0, 0, 320, 120, new Color32(24, 14, 46, 255), new Color32(170, 70, 90, 255), 10);
        // estrelas e lua
        for (int k = 0; k < 40; k++) { int sx = (k * 97) % 320, sy = (k * 37) % 70; if ((k + (int)(t * 2)) % 9 != 0) c.Set(sx, sy, new Color32(240, 230, 255, 200)); }
        c.Circle(268, 26, 10, new Color32(250, 240, 210, 255)); c.Circle(272, 23, 9, new Color32(30, 18, 50, 255));
        // morro carioca com o bondinho à esquerda
        for (int x = 0; x < 120; x++)
        {
            float h = Mathf.Max(0, 54 - Mathf.Abs(x - 40) * 1.7f) + Mathf.Max(0, 30 - Mathf.Abs(x - 92) * 1.2f);
            c.Rect(x, 112 - (int)h, 1, (int)h, new Color32(40, 24, 56, 255));
        }
        c.Line(40, 60, 92, 84, new Color32(90, 70, 110, 255));
        float bonde = Mathf.Repeat(t * 0.08f, 1f);
        c.Rect((int)Mathf.Lerp(40, 92, bonde) - 2, (int)Mathf.Lerp(60, 84, bonde), 4, 3, Pal.Gold);
        // prédios do bairro no meio
        for (int k = 0; k < 9; k++)
        {
            int bx = 110 + k * 16, bh = 18 + (k * 13) % 26;
            c.Rect(bx, 112 - bh, 14, bh, new Color32(46, 30, 60, 255));
            for (int w = 0; w < bh - 6; w += 6) if ((k + w) % 3 != 0) c.Rect(bx + 3 + (w % 2) * 5, 112 - bh + 4 + w, 2, 2, new Color32(250, 210, 120, 255));
        }
        // neon misterioso no horizonte à direita: brilho de uma cidade que ainda está longe
        for (int k = 0; k < 5; k++)
        {
            int bx = 254 + k * 13, bh = 26 + (k * 17) % 30;
            c.Rect(bx, 112 - bh, 10, bh, new Color32(30, 20, 50, 255));
            c.Rect(bx, 112 - bh, 10, 1, k % 2 == 0 ? VegasArt.NeonPink : VegasArt.NeonCyan);
        }
        c.Rect(240, 100, 80, 12, new Color32(255, 80, 200, 26));
        // calçada, avenida e meio-fio xadrez
        c.Rect(0, 112, 320, 10, new Color32(70, 60, 80, 255));
        for (int x = 0; x < 320; x += 8) c.Rect(x, 112, 4, 2, (x / 8) % 2 == 0 ? Pal.Black : Pal.White);
        c.Rect(0, 122, 320, 58, new Color32(34, 30, 42, 255));
        for (int x = 0; x < 340; x += 28) c.Rect((int)Mathf.Repeat(x - t * 60, 340) - 14, 150, 14, 2, Pal.Gold);
        // poste de luz
        for (int k = 0; k < 3; k++) { int px = 20 + k * 120; c.Rect(px, 80, 2, 32, new Color32(40, 40, 50, 255)); c.Rect(px - 2, 78, 8, 3, new Color32(60, 60, 70, 255)); c.Circle(px + 3, 82, 6, new Color32(255, 220, 150, 40)); }
        Art.Taxi(c, (int)taxiX, 140, t, taxiDir < 0);
    }

    void DrawMain(PixelCanvas c)
    {
        // letreiro: cada letra pula no ritmo
        int scale = 3;
        int w = PixelCanvas.TextWidth(Title, scale);
        int x = 160 - w / 2;
        for (int i = 0; i < Title.Length; i++)
        {
            int bob = Mathf.RoundToInt(Mathf.Sin(t * 5 - i * 0.5f) * 2);
            var col = ((int)(t * 4) + i) % 8 == 0 ? Pal.White : (i % 2 == 0 ? Pal.Yellow : Pal.Orange);
            c.TextOutline(Title[i].ToString(), x + i * 4 * scale, 8 + bob, col, Pal.DarkRed, scale);
        }
        int by = 34;
        c.Rect(84, by, 152, 13, Pal.Taxi);
        for (int k = 0; k < 38; k++) { c.Rect(84 + k * 4, by, 4, 2, k % 2 == 0 ? Pal.Black : Pal.White); c.Rect(84 + k * 4, by + 11, 4, 2, k % 2 == 0 ? Pal.White : Pal.Black); }
        c.TextCenter(Subtitle, 160, by + 3, Pal.Red, 1);

        // o taxista com o taco, ao lado de uma mesa com as bolas armadas
        Art.Portrait(c, Cast.Acostinho, 18, 54, 3, (int)(t * 3) % 6 == 0, Mathf.Repeat(t, 3f) < 0.15f);
        c.Line(60, 116, 100, 56, Pal.WoodLight); c.Line(61, 116, 101, 56, Pal.WoodDark); c.Rect(99, 55, 3, 2, Pal.Cyan);
        c.Box(84, 92, 96, 18, Pal.Felt, Pal.Wood);
        int[] rack = { 1, 9, 2, 10, 8, 3, 11, 4, 12, 5 };
        int r = 0;
        for (int col = 0; col < 4; col++) for (int row = 0; row <= col; row++) Art.Ball(c, 150 + col * 5, 101 - col * 2.5f + row * 5, 2.4f, rack[r++ % rack.Length]);
        Art.Ball(c, 108 + Mathf.Sin(t * 2) * 6, 101, 2.4f, 0);
        // pastel com ponto de interrogação: o mistério da história
        Art.Pastel(c, 6, 160, 1);
        c.Text("?", 22, 160, Pal.Gold);

        // menu
        int top = OptionY(0) - 5;
        c.Box(MenuX - 6, top, MenuW + 10, Items.Length * 10 + 8, Pal.A(Pal.Navy, 225), Pal.Yellow);
        for (int i = 0; i < Items.Length; i++)
        {
            bool on = i == sel;
            int y = OptionY(i);
            c.Text(Items[i], MenuX + 6, y, on ? Pal.Yellow : Items[i] == "NEW GAME+" ? Pal.Red : Pal.White);
            if (on) Art.Ball(c, MenuX + Mathf.RoundToInt(Mathf.Sin(t * 10)), y + 2, 2.5f, 0);
        }
        c.Text("CONQUISTAS " + Achievements.Count + "/" + Achievements.All.Length, 40, 166, Pal.Cream, 1, true);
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
            "MUNDO ABERTO: F ENTRA NO CARRO, C TROCA O PERSONAGEM.",
        };
        for (int i = 0; i < lines.Length; i++) c.Text(lines[i], 24, 29 + i * 8, Pal.White);
        for (int k = 0; k < 6; k++)
        {
            int px = 30 + (k % 3) * 92, py = 142 + (k / 3) * 13;
            Art.PowerIcon(c, k, px, py + 2, t);
            c.Text(Art.PowerShort[k], px + 8, py, Pal.Cyan);
        }
    }

    /// <summary>Linhas dos créditos: texto, cor e tamanho (2 = título).</summary>
    public static readonly (string text, int color, int scale)[] CreditLines =
    {
        ("A GRANDE SINUCA", 1, 2),
        ("OPERACAO TAXISTA", 2, 1),
        ("", 0, 1),
        ("CRIADO POR", 3, 1),
        ("ARTHUR MARTINS", 1, 2),
        ("(ZARTHDEV)", 2, 1),
        ("", 0, 1),
        ("IDEIA, ROTEIRO, DIRECAO E GAME DESIGN", 3, 1),
        ("ARTHUR MARTINS", 0, 1),
        ("", 0, 1),
        ("PROGRAMACAO, ARTE EM PIXEL E MUSICA POR CODIGO", 3, 1),
        ("ARTHUR MARTINS, EM PARCERIA COM O CLAUDE (ANTHROPIC)", 0, 1),
        ("", 0, 1),
        ("SOBRE O JOGO", 3, 1),
        ("UMA INICIATIVA DE JOGO INDIE,", 0, 1),
        ("FEITA PARA DIVERTIR.", 0, 1),
        ("", 0, 1),
        ("COMECOU COMO NOSTALGIA:", 0, 1),
        ("FOI FAZENDO JOGOS QUE EU COMECEI", 0, 1),
        ("A PROGRAMAR. ESTE E UM ABRACO", 0, 1),
        ("NAQUELE COMECO.", 0, 1),
        ("", 0, 1),
        ("ELENCO", 3, 1),
        ("ACOSTINHO CARRARA, O TAXISTA", 0, 1),
        ("A FAMILIA, O BAIRRO, A ORLA E O STRIP", 0, 1),
        ("E CONVIDADOS ESPECIAIS", 0, 1),
        ("", 0, 1),
        ("MUNDOS", 3, 1),
        ("O BAIRRO - COPACABANA - LAS VEGAS", 0, 1),
        ("E UM CERTO ASILO NA CHUVA", 0, 1),
        ("", 0, 1),
        ("TRILHA SONORA", 3, 1),
        ("MUSICA PROCEDURAL GERADA AO VIVO:", 0, 1),
        ("SAMBA, BOSSA, LOUNGE, ROCK, RAP E TANGO", 0, 1),
        ("", 0, 1),
        ("AVISO", 3, 1),
        ("PARODIA DE FA, SEM FINS LUCRATIVOS.", 0, 1),
        ("PERSONAGENS E PESSOAS CITADAS PERTENCEM", 0, 1),
        ("A SEUS DONOS E FORAM USADOS COM CARINHO.", 0, 1),
        ("", 0, 1),
        ("NENHUM TAXIMETRO FOI ADULTERADO", 2, 1),
        ("DURANTE A PRODUCAO DESTE JOGO.", 2, 1),
        ("", 0, 1),
        ("OBRIGADO POR JOGAR!", 1, 2),
    };

    void DrawCredits(PixelCanvas c)
    {
        c.Darken(0, 0, 320, 180, 210);
        Color32[] cols = { Pal.White, Pal.Yellow, Pal.Pink, Pal.Cyan };
        float scroll = (t - creditsStart) * 16f;
        int total = 0;
        foreach (var l in CreditLines) total += l.scale == 2 ? 16 : 10;
        float y = 180 - Mathf.Repeat(scroll, total + 190);
        foreach (var (text, color, scale) in CreditLines)
        {
            int h = scale == 2 ? 16 : 10;
            if (y > -16 && y < 180) c.TextCenter(text, 160, Mathf.RoundToInt(y), cols[color], scale, true);
            y += h;
        }
        // pastel e táxi atravessando no rodapé
        Art.Pastel(c, 8, 164, 1);
        Art.Taxi(c, (int)Mathf.Repeat(t * 40, 400) - 60, 150, t);
        c.Rect(0, 0, 320, 12, Pal.A(Pal.Black, 220));
        c.TextCenter("CREDITOS  (CLIQUE OU ESC PARA VOLTAR)", 160, 3, Pal.Gray);
    }
}
