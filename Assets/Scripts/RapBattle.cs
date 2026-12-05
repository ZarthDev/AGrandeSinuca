using UnityEngine;

/// <summary>
/// Batalha de rima contra o Sabotage, no palco do Strip.
/// Três rounds: ele rima, você responde com quatro versos. Em cada verso, escolha a palavra
/// que rima (A/D ou 1/2/3) e mande no tempo da batida (ESPAÇO). Rima certa vale 2, no tempo vale +1.
/// A plateia decide: 18 pontos ou mais e a vitória é sua.
/// </summary>
public class RapBattle : IScreen, IPausable
{
    const float Beat = 0.6f, BarTime = Beat * 6;
    public const int WinScore = 18;

    class Round { public string[] his; public (string line, string[] words, int right)[] bars; }

    static readonly Round[] Rounds =
    {
        new Round
        {
            his = new[] { "CHEGOU DE TAXI ACHANDO QUE E PATRAO,", "NO STRIP QUEM MANDA E QUEM TEM PE NO CHAO!" },
            bars = new[]
            {
                ("SOU TAXISTA DO SUBURBIO, NUNCA PERCO A", new[] { "AVENIDA", "DIRECAO", "VIAGEM" }, 1),
                ("TAXIMETRO RODANDO E O PASTEL NA", new[] { "MAO", "BOLSA", "MESA" }, 0),
                ("RIMA DE QUEBRADA, VENTO DE", new[] { "CHUVA", "TEMPESTADE", "FURACAO" }, 2),
                ("VIM LA DO BAIRRO PRA LEVAR O", new[] { "TROFEU", "CINTURAO", "PREMIO" }, 1),
            },
        },
        new Round
        {
            his = new[] { "SEU TACO E DE MADEIRA, SUA RIMA E EMPRESTADA,", "VOLTA PRO SEU BAIRRO, PEGA A PROXIMA ESTRADA!" },
            bars = new[]
            {
                ("CADA BOLA QUE EU MATO E UMA", new[] { "VITORIA", "JOGADA", "SORTE" }, 1),
                ("MINHA FAMILIA INTEIRA TA NA", new[] { "PLATEIA", "TORCIDA", "ARQUIBANCADA" }, 2),
                ("NA MESA DE SINUCA MINHA MIRA E", new[] { "CALIBRADA", "CERTEIRA", "BOA" }, 0),
                ("DE COPACABANA ATE A", new[] { "MANHA", "MADRUGADA", "NOITE" }, 1),
            },
        },
        new Round
        {
            his = new[] { "RESPEITO QUEM TRABALHA E CORRE TODO DIA,", "MOSTRA NO MICROFONE SE TEM SABEDORIA!" },
            bars = new[]
            {
                ("EU RODO ESSA CIDADE DE NOITE E DE", new[] { "TARDE", "DIA", "MANHA" }, 1),
                ("NO BANCO DO MEU TAXI CABE TODA A", new[] { "GENTE", "TURMA", "FREGUESIA" }, 2),
                ("SINUCA, SAMBA E RIMA: ESSA E MINHA", new[] { "ALEGRIA", "PAIXAO", "VIDA" }, 0),
                ("VALEU, SABOTAGE, ISSO AQUI E", new[] { "MUSICA", "POESIA", "ARTE" }, 1),
            },
        },
    };

    enum Phase { Intro, His, Mine, Feedback, End }

    readonly System.Action<bool> onDone;
    Phase phase = Phase.Intro;
    float t, phaseT, beatT;
    int round, bar, pick = 1, score;
    string feedback; Color32 feedbackColor;
    int lastBeat = -1;

    public RapBattle(System.Action<bool> onDone) { this.onDone = onDone; Game.I.Music.Play(Song.Rap, 0.4f, false); }

    public bool Won => score >= WinScore;
    public void DebugPerfect() { score = 36; phase = Phase.End; }
    public void DebugSkipToMine() { phase = Phase.Mine; phaseT = 0; }

    void Enter(Phase p) { phase = p; phaseT = 0; }

    public void Update(float dt)
    {
        t += dt; phaseT += dt; beatT += dt;
        int beat = (int)(beatT / Beat);
        if (beat != lastBeat) { lastBeat = beat; Game.I.Sfx.Play(beat % 2 == 0 ? Game.I.Sfx.clack : Game.I.Sfx.cushion, beat % 2 == 0 ? 0.5f : 0.3f); }
        bool press = Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return);
        switch (phase)
        {
            case Phase.Intro:
                if (phaseT > 2.5f || (phaseT > 0.5f && press)) Enter(Phase.His);
                break;
            case Phase.His:
                if (phaseT > 4.2f || (phaseT > 1f && press)) { bar = 0; pick = 1; Enter(Phase.Mine); }
                break;
            case Phase.Mine:
                if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow)) { pick = (pick + 2) % 3; Game.I.Sfx.Play(Game.I.Sfx.blip, 0.6f); }
                if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)) { pick = (pick + 1) % 3; Game.I.Sfx.Play(Game.I.Sfx.blip, 0.6f); }
                for (int k = 0; k < 3; k++) if (Input.GetKeyDown(KeyCode.Alpha1 + k)) { pick = k; Drop(); return; }
                if (press) { Drop(); return; }
                if (phaseT > BarTime) { feedback = "TRAVOU!"; feedbackColor = Pal.Red; Game.I.Sfx.Play(Game.I.Sfx.miss); Enter(Phase.Feedback); }
                break;
            case Phase.Feedback:
                if (phaseT > 0.8f) NextBar();
                break;
            case Phase.End:
                if (phaseT > 1.5f && press) onDone(Won);
                break;
        }
    }

    /// <summary>Manda o verso: rima certa +2, na batida +1.</summary>
    void Drop()
    {
        var b = Rounds[round].bars[bar];
        bool rhyme = pick == b.right;
        float off = Mathf.Abs(Mathf.Repeat(beatT + Beat / 2, Beat) - Beat / 2);
        bool onBeat = off < 0.14f;
        int pts = (rhyme ? 2 : 0) + (onBeat ? 1 : 0);
        score += pts;
        feedback = rhyme ? (onBeat ? "RIMOU NA BATIDA! +3" : "RIMOU! +2") : (onBeat ? "NAO RIMOU... MAS NO TEMPO +1" : "NAO RIMOU!");
        feedbackColor = rhyme ? (onBeat ? Pal.Gold : Pal.Lime) : Pal.Orange;
        Game.I.Sfx.Play(rhyme ? Game.I.Sfx.power : Game.I.Sfx.miss, 0.8f);
        Enter(Phase.Feedback);
    }

    void NextBar()
    {
        bar++;
        pick = 1;
        if (bar < Rounds[round].bars.Length) { Enter(Phase.Mine); return; }
        round++;
        if (round < Rounds.Length) Enter(Phase.His);
        else { Game.I.Sfx.Play(Won ? Game.I.Sfx.win : Game.I.Sfx.lose); Enter(Phase.End); }
    }

    public void Draw(PixelCanvas c)
    {
        // palco
        VegasArt.Sky(c, 90, t);
        VegasArt.Skyline(c, t * 4, t);
        c.Rect(0, 100, 320, 80, new Color32(30, 24, 40, 255));
        c.Rect(40, 96, 240, 8, new Color32(60, 50, 70, 255));
        for (int k = 0; k < 8; k++) c.Rect(46 + k * 30, 98, 18, 3, (k + lastBeat) % 2 == 0 ? VegasArt.NeonPink : VegasArt.NeonCyan);
        VegasArt.Sign(c, "BATALHA DO STRIP", 160, 8, VegasArt.NeonGold, t, 1);
        // plateia pulando na batida
        bool hop = Mathf.Repeat(beatT, Beat) < 0.12f;
        for (int k = 0; k < 26; k++)
        {
            int x = 6 + k * 12, y = 168 - ((hop && k % 3 == lastBeat % 3) ? 2 : 0);
            c.Circle(x, y - 6, 3, new Color32(40, 30, 50, 255)); c.Rect(x - 4, y - 3, 8, 8, new Color32(40, 30, 50, 255));
            if (k % 4 == 0) c.Rect(x + 3, y - 12, 1, 6, new Color32(40, 30, 50, 255));
        }
        // rappers
        bool hisTurn = phase == Phase.His || phase == Phase.Intro;
        Overworld.Walker(c, Cast.Sabotage, 90, 100 - (hisTurn && hop ? 1 : 0), 3, 0);
        Overworld.Walker(c, Cast.Acostinho, 230, 100 - (!hisTurn && hop ? 1 : 0), 2, 0);
        c.Rect(hisTurn ? 98 : 220, 80, 2, 10, Pal.Gray); c.Circle(hisTurn ? 99 : 221, 79, 2, Pal.DarkGray);

        // medidor de hype
        c.Box(4, 22, 12, 70, Pal.A(Pal.Black, 200), Pal.White);
        int h = Mathf.Clamp(score * 66 / 36, 0, 66);
        c.Rect(6, 90 - h, 8, h, score >= WinScore ? Pal.Gold : VegasArt.NeonPink);
        int mark = 90 - WinScore * 66 / 36;
        c.Rect(2, mark, 16, 1, Pal.Lime);
        c.Text("HYPE", 2, 94, Pal.White);
        c.Text("ROUND " + Mathf.Min(round + 1, 3) + "/3", 270, 24, Pal.White);

        // batida
        float beatFrac = Mathf.Repeat(beatT, Beat) / Beat;
        c.Rect(130, 112, 60, 3, Pal.DarkGray);
        c.Rect(130 + (int)(beatFrac * 60), 110, 3, 7, beatFrac < 0.23f || beatFrac > 0.77f ? Pal.Lime : Pal.White);
        c.Rect(129, 109, 1, 9, Pal.Lime); c.Rect(190, 109, 1, 9, Pal.Lime);

        switch (phase)
        {
            case Phase.Intro:
                c.Box(30, 124, 260, 40, Pal.A(Pal.Navy, 235), Pal.Yellow);
                c.TextCenter("SABOTAGE X ACOSTINHO", 160, 130, Pal.Yellow, 1, true);
                c.TextCenter("ESCOLHA A RIMA (A/D) E MANDE NA BATIDA (ESPACO)", 160, 144, Pal.White, 1, true);
                break;
            case Phase.His:
                Art.Portrait(c, Cast.Sabotage, 22, 30, 2, (int)(t * 8) % 2 == 0);
                c.Box(20, 124, 280, 30, Pal.A(Pal.Black, 230), VegasArt.NeonCyan);
                for (int i = 0; i < 2; i++) if (phaseT > i * 1.6f) c.TextCenter(Rounds[round].his[i], 160, 130 + i * 11, Pal.White, 1, true);
                break;
            case Phase.Mine:
            case Phase.Feedback:
                var b = Rounds[round].bars[Mathf.Min(bar, 3)];
                c.Box(10, 122, 300, 44, Pal.A(Pal.Black, 230), VegasArt.NeonPink);
                c.TextCenter(b.line + " ...", 160, 127, Pal.White, 1, true);
                for (int k = 0; k < 3; k++)
                {
                    bool on = k == pick;
                    int x = 60 + k * 100;
                    c.Box(x - 44, 140, 88, 12, on ? Pal.Navy : Pal.A(Pal.Black, 200), on ? Pal.Yellow : Pal.DarkGray);
                    c.TextCenter((k + 1) + ". " + b.words[k], x, 143, on ? Pal.Yellow : Pal.White, 1, false);
                }
                if (phase == Phase.Mine) c.Rect(12, 162, (int)(296 * (1 - phaseT / BarTime)), 2, VegasArt.NeonCyan);
                if (phase == Phase.Feedback) c.TextCenter(feedback, 160, 154, feedbackColor, 1, true);
                break;
            case Phase.End:
                c.Box(50, 120, 220, 48, Pal.A(Pal.Navy, 240), Won ? Pal.Gold : Pal.Red);
                c.TextCenter(Won ? "A PLATEIA ESCOLHEU O TAXISTA!" : "A PLATEIA FICOU COM O SABOTAGE", 160, 128, Won ? Pal.Gold : Pal.Red, 1, true);
                c.TextCenter("HYPE: " + score + " / 36  (PRECISA " + WinScore + ")", 160, 142, Pal.White, 1, true);
                c.TextCenter("ESPACO: CONTINUAR", 160, 156, Pal.Gray, 1, true);
                break;
        }
    }
}
