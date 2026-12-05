using UnityEngine;

/// <summary>
/// Maracanã: disputa de pênaltis do Bairro FC contra a seleção.
/// Cobrando: trava a mira na horizontal, depois na altura, depois a força (ESPAÇO três vezes).
/// Defendendo: o Tucão está no gol, escolha o canto (A esquerda, S meio, D direita) antes do chute.
/// Cinco cobranças para cada lado; empatou, vai para as alternadas.
/// </summary>
public class Football : IScreen, IPausable
{
    const int GoalL = 100, GoalR = 220, Bar = 42, Ground = 92;
    static readonly Vector2 Spot = new Vector2(160, 150);

    enum Phase { Intro, AimX, AimY, Power, RunUp, Flight, Result, End }

    readonly System.Action<bool> onDone;
    Phase phase = Phase.Intro;
    float t, phaseT;
    bool homeKicks = true;         // quem cobra agora
    readonly System.Collections.Generic.List<bool> homeShots = new System.Collections.Generic.List<bool>();
    readonly System.Collections.Generic.List<bool> awayShots = new System.Collections.Generic.List<bool>();

    float aimX, aimY, power;       // escolha do jogador
    Vector2 target;                // onde a bola vai
    int keeperDive;                // -1 esquerda, 0 meio, 1 direita
    int playerDive = 0; bool dived;
    int tell;                      // dica do batedor rival
    bool goal; string resultText; Color32 resultColor;
    float ballT;

    static readonly Face Kicker10 = new Face { id = "sel10", name = "Camisa 10", handmade = true, skin = new Color32(150, 100, 70, 255), hair = new Color32(30, 24, 20, 255), style = HairStyle.Long, shirt = new Color32(250, 214, 40, 255) };
    static readonly Face Kicker9 = new Face { id = "sel9", name = "Camisa 9", handmade = true, skin = new Color32(214, 160, 120, 255), hair = new Color32(40, 30, 20, 255), style = HairStyle.Short, shirt = new Color32(250, 214, 40, 255) };
    static readonly Face Keeper = new Face { id = "selgk", name = "Goleiro", handmade = true, skin = new Color32(200, 150, 110, 255), hair = new Color32(30, 24, 20, 255), style = HairStyle.Short, shirt = new Color32(40, 170, 80, 255) };

    public Football(System.Action<bool> onDone)
    {
        this.onDone = onDone;
        Game.I.Music.Play(Song.Football, 0.35f, true);
    }

    int HomeGoals => Count(homeShots);
    int AwayGoals => Count(awayShots);
    static int Count(System.Collections.Generic.List<bool> l) { int n = 0; foreach (var b in l) if (b) n++; return n; }

    public void DebugGoal(bool home) { (home ? homeShots : awayShots).Add(true); }
    public void DebugEnd() { phase = Phase.End; }
    public void DebugKick() { if (phase == Phase.Intro) StartKick(); aimX = -50; aimY = 60; power = 0.6f; PlayerShoots(); }

    void Enter(Phase p) { phase = p; phaseT = 0; }

    bool Press => Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Game.I.Clicked;

    public void Update(float dt)
    {
        t += dt; phaseT += dt;
        switch (phase)
        {
            case Phase.Intro:
                if (phaseT > 2f || (phaseT > 0.4f && Press)) StartKick();
                break;
            case Phase.AimX:
                aimX = Mathf.Sin(phaseT * 2.0f) * 72f;
                if (Press) { Game.I.Sfx.Play(Game.I.Sfx.blip); Enter(Phase.AimY); }
                break;
            case Phase.AimY:
                aimY = Mathf.Lerp(Bar - 8, Ground - 4, (Mathf.Sin(phaseT * 2.3f - 1.57f) + 1) / 2);
                if (Press) { Game.I.Sfx.Play(Game.I.Sfx.blip); Enter(Phase.Power); }
                break;
            case Phase.Power:
                power = Mathf.PingPong(phaseT * 1.3f, 1f);
                if (Press) PlayerShoots();
                break;
            case Phase.RunUp:
                if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow)) { playerDive = -1; dived = true; }
                if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)) { playerDive = 1; dived = true; }
                if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow)) { playerDive = 0; dived = true; }
                if (phaseT > 1.8f) CpuShoots();
                break;
            case Phase.Flight:
                ballT += dt / 0.45f;
                if (ballT >= 1f) Resolve();
                break;
            case Phase.Result:
                if (phaseT > 1.6f && (Press || phaseT > 3.2f)) Next();
                break;
            case Phase.End:
                if (phaseT > 1.5f && Press) onDone(HomeGoals > AwayGoals);
                break;
        }
    }

    void StartKick()
    {
        ballT = 0; dived = false; playerDive = 0; keeperDive = 0;
        if (homeKicks) Enter(Phase.AimX);
        else
        {
            int zone = Random.Range(-1, 2);
            target = new Vector2(160 + zone * Random.Range(28f, 52f), Random.Range(Bar + 6f, Ground - 6f));
            if (Random.value < 0.1f) target = new Vector2(160 + zone * 70, Bar - 8); // isolou
            tell = Random.value < 0.65f ? zone : Random.Range(-1, 2);
            Enter(Phase.RunUp);
        }
    }

    void PlayerShoots()
    {
        float y = aimY;
        if (power > 0.92f) y -= 16;          // forte demais: sobe
        target = new Vector2(160 + aimX, y);
        keeperDive = Random.Range(-1, 2);
        Game.I.Sfx.Play(Game.I.Sfx.cue, 1f);
        Enter(Phase.Flight);
    }

    void CpuShoots()
    {
        Game.I.Sfx.Play(Game.I.Sfx.cue, 1f);
        keeperDive = dived ? playerDive : 0;
        Enter(Phase.Flight);
    }

    static int ZoneOf(float x) => x < 140 ? -1 : x > 180 ? 1 : 0;

    void Resolve()
    {
        bool onTarget = target.x > GoalL + 3 && target.x < GoalR - 3 && target.y > Bar + 1;
        int zone = ZoneOf(target.x);
        bool topCorner = zone != 0 && target.y < Bar + 14 && Mathf.Abs(target.x - 160) > 40;
        bool saved;
        if (homeKicks)
        {
            bool weak = power < 0.3f;
            saved = onTarget && ((keeperDive == zone && !topCorner) || (weak && Mathf.Abs(target.x - (160 + keeperDive * 40)) < 36));
        }
        else
        {
            float chance = zone == 0 ? 1f : topCorner ? 0.5f : 0.88f;
            saved = onTarget && keeperDive == zone && Random.value < chance;
        }
        goal = onTarget && !saved;
        (homeKicks ? homeShots : awayShots).Add(goal);
        if (goal)
        {
            resultText = homeKicks ? "GOOOOL DO TAXISTA!" : "GOL DA SELECAO...";
            resultColor = homeKicks ? Pal.Yellow : Pal.Orange;
            Game.I.Sfx.Play(homeKicks ? Game.I.Sfx.win : Game.I.Sfx.lose);
        }
        else
        {
            resultText = !onTarget ? (target.y <= Bar + 1 ? "ISOLOU! PRA LUA!" : "PRA FORA!") : homeKicks ? "O GOLEIRO PEGOU!" : "TUCAO PEGOU! QUE MILAGRE!";
            resultColor = homeKicks ? Pal.Red : Pal.Lime;
            Game.I.Sfx.Play(homeKicks ? Game.I.Sfx.miss : Game.I.Sfx.win, 0.8f);
        }
        Enter(Phase.Result);
    }

    void Next()
    {
        if (Decided()) { Game.I.Sfx.Play(HomeGoals > AwayGoals ? Game.I.Sfx.win : Game.I.Sfx.lose); Enter(Phase.End); return; }
        homeKicks = !homeKicks;
        StartKick();
    }

    /// <summary>Acabou quando alguém não alcança mais, ou nas alternadas quando a rodada fecha diferente.</summary>
    bool Decided()
    {
        int h = homeShots.Count, a = awayShots.Count;
        if (h <= 5 && a <= 5)
        {
            if (HomeGoals > AwayGoals + (5 - a)) return true;
            if (AwayGoals > HomeGoals + (5 - h)) return true;
            if (h == 5 && a == 5) return HomeGoals != AwayGoals;
            return false;
        }
        return h == a && HomeGoals != AwayGoals;
    }

    // ---------------- Desenho ----------------

    public void Draw(PixelCanvas c)
    {
        // arquibancada e gramado em perspectiva
        c.VGradient(0, 0, 320, 34, new Color32(20, 30, 80, 255), new Color32(60, 70, 130, 255));
        for (int y = 6; y < 36; y += 3)
            for (int x = 0; x < 320; x += 3)
            {
                uint h = (uint)(x * 73856093 ^ y * 19349663);
                bool jump = h % 7 == 0 && (int)(t * 4 + x) % 2 == 0;
                c.Rect(x, y - (jump ? 1 : 0), 2, 2, h % 3 == 0 ? Pal.Yellow : h % 3 == 1 ? Pal.Green : new Color32(40, 60, 160, 255));
            }
        for (int y = 34; y < 180; y++)
        {
            bool stripe = ((y - 34) / 12) % 2 == 0;
            c.Rect(0, y, 320, 1, stripe ? new Color32(40, 150, 60, 255) : new Color32(34, 134, 54, 255));
        }
        // área e marca do pênalti
        c.Frame(60, Ground, 200, 66, Pal.A(Pal.White, 200));
        c.Frame(116, Ground, 88, 22, Pal.A(Pal.White, 200));
        c.Rect((int)Spot.x - 1, (int)Spot.y + 3, 3, 1, Pal.White);

        DrawGoal(c);
        DrawKeeper(c);
        DrawKickerAndBall(c);
        DrawAim(c);
        DrawScore(c);
        DrawHints(c);
    }

    void DrawGoal(PixelCanvas c)
    {
        for (int x = GoalL; x <= GoalR; x += 4) c.Rect(x, Bar - 6, 1, Ground - Bar + 6, Pal.A(Pal.White, 70));
        for (int y = Bar - 6; y < Ground; y += 4) c.Rect(GoalL, y, GoalR - GoalL, 1, Pal.A(Pal.White, 70));
        c.Rect(GoalL - 2, Bar - 2, GoalR - GoalL + 4, 3, Pal.White);
        c.Rect(GoalL - 2, Bar - 2, 3, Ground - Bar + 2, Pal.White);
        c.Rect(GoalR - 1, Bar - 2, 3, Ground - Bar + 2, Pal.White);
    }

    void DrawKeeper(PixelCanvas c)
    {
        var face = homeKicks ? Keeper : Cast.Tucao;
        float dive = phase == Phase.Flight || phase == Phase.Result ? Mathf.Clamp01((phase == Phase.Result ? 1 : ballT) * 1.6f) : 0;
        int dx = Mathf.RoundToInt(keeperDive * 42 * dive);
        int lift = Mathf.RoundToInt(Mathf.Sin(dive * Mathf.PI * 0.8f) * (keeperDive == 0 ? 6 : 12));
        bool waiting = phase == Phase.RunUp || phase == Phase.AimX || phase == Phase.AimY || phase == Phase.Power;
        int sway = waiting ? Mathf.RoundToInt(Mathf.Sin(t * 3) * 3) : 0;
        int kx = 160 + dx + sway, ky = Ground - lift;
        Overworld.Walker(c, face, kx, ky, 0, 0);
        var glove = homeKicks ? Pal.Yellow : Pal.Orange;
        if (keeperDive != 0 && dive > 0.2f) c.Rect(keeperDive < 0 ? kx - 14 : kx + 7, ky - 22, 7, 3, glove);
        else { c.Rect(kx - 10, ky - 18, 3, 3, glove); c.Rect(kx + 7, ky - 18, 3, 3, glove); }
        if (!homeKicks && phase == Phase.RunUp && dived) c.TextCenter(playerDive < 0 ? "<" : playerDive > 0 ? ">" : "V", 160, Ground + 4, Pal.Lime);
    }

    void DrawKickerAndBall(PixelCanvas c)
    {
        var kicker = homeKicks ? Cast.Acostinho : (awayShots.Count % 2 == 0 ? Kicker10 : Kicker9);
        float run = phase == Phase.RunUp ? Mathf.Clamp01(phaseT / 1.8f) : phase == Phase.Power ? 0.6f + power * 0.1f : phase >= Phase.Flight ? 1 : 0;
        int kx = (int)Spot.x - 22 + (int)(run * 14), ky = (int)Spot.y + 20 - (int)(run * 12);
        Overworld.Walker(c, kicker, kx, ky, 1, phase == Phase.RunUp ? t : 0);

        Vector2 b = Spot;
        float r = 4f;
        if (phase == Phase.Flight || phase == Phase.Result)
        {
            float k = Mathf.Clamp01(phase == Phase.Result ? 1 : ballT);
            b = Vector2.Lerp(Spot, target, k);
            b.y -= Mathf.Sin(k * Mathf.PI) * 10;
            r = Mathf.Lerp(4f, 2.2f, k);
            if (phase == Phase.Result && !goal && target.x > GoalL && target.x < GoalR && target.y > Bar)
                b = new Vector2(target.x + (target.x < 160 ? -16 : 16), Ground + 8); // rebote
        }
        c.Circle(b.x + 1, b.y + 2, r, new Color32(0, 0, 0, 70));
        c.Circle(b.x, b.y, r, Pal.White);
        c.Set((int)b.x, (int)b.y, Pal.Black); c.Set((int)b.x - 1, (int)b.y - 1, Pal.Black);
    }

    void DrawAim(PixelCanvas c)
    {
        if (!homeKicks) return;
        if (phase == Phase.AimX || phase == Phase.AimY || phase == Phase.Power)
        {
            int x = Mathf.RoundToInt(160 + aimX), y = phase == Phase.AimX ? (Bar + Ground) / 2 : Mathf.RoundToInt(aimY);
            var col = x < GoalL || x > GoalR || y < Bar ? Pal.Red : Pal.Yellow;
            if (phase == Phase.AimX) c.Rect(x, Bar, 1, Ground - Bar, Pal.A(col, 150));
            c.Ring(x, y, 4, col); c.Set(x, y, col);
        }
        if (phase == Phase.Power)
        {
            c.Box(250, 100, 14, 60, Pal.A(Pal.Black, 200), Pal.White);
            c.Rect(252, 102 + 4, 10, 34, Pal.A(Pal.Lime, 120));
            int h = (int)(power * 56);
            c.Rect(252, 158 - h, 10, h, power > 0.92f ? Pal.Red : power < 0.3f ? Pal.Gray : Pal.Yellow);
            c.Text("FORCA", 244, 92, Pal.White);
        }
    }

    void DrawScore(PixelCanvas c)
    {
        c.Box(70, 2, 180, 26, Pal.A(Pal.Black, 210), Pal.Gold);
        c.Text("BAIRRO FC " + HomeGoals, 76, 6, Pal.Yellow);
        string br = AwayGoals + " BRASIL";
        c.Text(br, 244 - PixelCanvas.TextWidth(br), 6, Pal.Lime);
        Dots(c, homeShots, 78, 18);
        Dots(c, awayShots, 178, 18);
    }

    static void Dots(PixelCanvas c, System.Collections.Generic.List<bool> shots, int x, int y)
    {
        int n = Mathf.Max(5, shots.Count);
        for (int i = 0; i < n && i < 8; i++)
        {
            var col = i < shots.Count ? (shots[i] ? Pal.Lime : Pal.Red) : Pal.DarkGray;
            c.Circle(x + i * 8, y + 2, 2.5f, col);
        }
    }

    void DrawHints(PixelCanvas c)
    {
        string hint = null;
        switch (phase)
        {
            case Phase.Intro: c.TextCenter("DISPUTA DE PENALTIS NO MARACANA", 160, 104, Pal.Yellow, 1, true); hint = "ESPACO: COMECAR"; break;
            case Phase.AimX: hint = "ESPACO: TRAVA A DIRECAO"; break;
            case Phase.AimY: hint = "ESPACO: TRAVA A ALTURA"; break;
            case Phase.Power: hint = "ESPACO: CHUTA (FORCA NA FAIXA VERDE)"; break;
            case Phase.RunUp:
                hint = "A: ESQUERDA   S: MEIO   D: DIREITA  (TUCAO NO GOL)";
                if (phaseT > 0.9f && (int)(t * 8) % 2 == 0) c.TextCenter(tell < 0 ? "O BATEDOR OLHA PRA ESQUERDA..." : tell > 0 ? "O BATEDOR OLHA PRA DIREITA..." : "O BATEDOR OLHA PRO MEIO...", 160, 104, Pal.Cyan, 1, true);
                break;
            case Phase.Result: c.TextCenter(resultText, 160, 104, resultColor, 2, true); break;
            case Phase.End:
                bool won = HomeGoals > AwayGoals;
                c.Box(60, 60, 200, 50, Pal.A(Pal.Navy, 235), won ? Pal.Gold : Pal.Red);
                c.TextCenter(won ? "O BAIRRO FC VENCEU!" : "A SELECAO VENCEU", 160, 68, won ? Pal.Gold : Pal.Red, 2, true);
                c.TextCenter(HomeGoals + " X " + AwayGoals + " NOS PENALTIS", 160, 88, Pal.White, 1, true);
                hint = "ESPACO: CONTINUAR";
                break;
        }
        if (hint != null) c.TextCenter(hint, 160, 170, Pal.A(Pal.White, 230), 1, true);
        if (homeShots.Count + awayShots.Count >= 10 && phase != Phase.End) c.TextCenter("ALTERNADAS!", 160, 32, Pal.Orange, 1, true);
    }
}
