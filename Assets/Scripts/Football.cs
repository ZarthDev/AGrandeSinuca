using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Pelada no Maracanã contra a seleção: o jogador controla o Acostinho, o Tucão fica no gol.
/// A seleção tem dois jogadores de linha e um goleiro. Dois tempos curtos; ganha quem fizer mais gols.
/// </summary>
public class Football : IScreen, IPausable
{
    const int L = 14, R = 306, T = 34, B = 166;            // gramado
    const int GoalTop = 82, GoalBottom = 118;              // boca do gol
    const float MatchLength = 90f;                          // segundos reais = 90 minutos de jogo
    const float PlayerSpeed = 66f, RivalSpeed = 58f, KeeperSpeed = 46f;

    class Player
    {
        public Face face;
        public Vector2 p, home;
        public bool rival, keeper;
        public float kickCooldown;
        public int dir;
    }

    static readonly Face Camisa10 = new Face { id = "camisa10", name = "Camisa 10", skin = new Color32(150, 100, 70, 255), hair = new Color32(20, 16, 14, 255), style = HairStyle.Short, shirt = new Color32(250, 214, 40, 255) };
    static readonly Face Camisa9 = new Face { id = "camisa9", name = "Camisa 9", skin = new Color32(200, 150, 110, 255), hair = new Color32(40, 30, 20, 255), style = HairStyle.Curly, shirt = new Color32(250, 214, 40, 255) };
    static readonly Face Goleiro = new Face { id = "goleiro", name = "Goleiro", skin = new Color32(180, 130, 90, 255), hair = new Color32(30, 24, 20, 255), style = HairStyle.Short, shirt = new Color32(40, 160, 90, 255) };

    readonly System.Action<bool> onDone;
    readonly List<Player> players = new List<Player>();
    Player me, keeper;
    Vector2 ball, ballV;
    float clock, t, pause, walkT;
    int homeGoals, awayGoals;
    bool finished, moving;
    string banner; float bannerTime;

    public Football(System.Action<bool> onDone)
    {
        this.onDone = onDone;
        me = Add(Cast.Acostinho, new Vector2(120, 100), false, false);
        keeper = Add(Cast.Tucao, new Vector2(L + 6, 100), false, true);
        Add(Camisa10, new Vector2(200, 84), true, false);
        Add(Camisa9, new Vector2(220, 120), true, false);
        Add(Goleiro, new Vector2(R - 6, 100), true, true);
        Kickoff();
        Show("APITA O JUIZ! ROLA A BOLA NO MARACANA!", 2.5f);
    }

    Player Add(Face f, Vector2 at, bool rival, bool isKeeper)
    {
        var pl = new Player { face = f, p = at, home = at, rival = rival, keeper = isKeeper, dir = rival ? 2 : 3 };
        players.Add(pl);
        return pl;
    }

    void Kickoff()
    {
        foreach (var pl in players) pl.p = pl.home;
        ball = new Vector2(160, 100); ballV = Vector2.zero;
        pause = 1.2f;
    }

    void Show(string s, float time) { banner = s; bannerTime = time; }

    public void DebugGoal(bool home) { if (home) homeGoals++; else awayGoals++; }
    public void DebugEnd() { clock = MatchLength; }

    // ---------------- Atualização ----------------

    public void Update(float dt)
    {
        t += dt; bannerTime -= dt;
        Game.I.Music.SetMood(0.4f, true);
        if (finished)
        {
            if (t > 1.2f && (Game.I.Clicked || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))) onDone(homeGoals > awayGoals);
            return;
        }
        if (clock >= MatchLength) { Finish(); return; }
        if (pause > 0) { pause -= dt; return; }
        clock += dt;

        UpdateMe(dt);
        foreach (var pl in players)
        {
            pl.kickCooldown -= dt;
            if (pl == me) continue;
            if (pl.keeper) UpdateKeeper(pl, dt); else UpdateRival(pl, dt);
        }
        UpdateBall(dt);
    }

    void UpdateMe(float dt)
    {
        Vector2 input = Vector2.zero;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) input.x -= 1;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) input.x += 1;
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) input.y -= 1;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) input.y += 1;
        moving = input != Vector2.zero;
        if (moving)
        {
            input.Normalize();
            me.p = Clamp(me.p + input * PlayerSpeed * dt);
            me.dir = Mathf.Abs(input.x) > Mathf.Abs(input.y) ? (input.x < 0 ? 2 : 3) : (input.y < 0 ? 1 : 0);
            walkT += dt;
        }
        // conduz a bola encostando nela
        if ((ball - me.p).sqrMagnitude < 8 * 8 && moving) ballV = Vector2.Lerp(ballV, input * (PlayerSpeed + 12), 0.5f);
        if ((Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.E) || Game.I.Clicked) && (ball - me.p).sqrMagnitude < 12 * 12)
        {
            // chute: na direção do movimento, puxado para o gol adversário
            var aim = new Vector2(R + 8, 100 + Random.Range(-14f, 14f)) - ball;
            var dirv = moving ? (input * 0.5f + aim.normalized * 0.5f).normalized : aim.normalized;
            Kick(me, dirv, 190f);
        }
    }

    void UpdateRival(Player pl, float dt)
    {
        var mate = players.Find(o => o.rival && !o.keeper && o != pl);
        bool chaser = mate == null || (ball - pl.p).sqrMagnitude <= (ball - mate.p).sqrMagnitude;
        Vector2 target = chaser ? ball + new Vector2(5, 0) : new Vector2(Mathf.Max(ball.x + 40, 180), Mathf.Lerp(100, ball.y, 0.5f));
        var d = target - pl.p;
        if (d.sqrMagnitude > 4)
        {
            pl.p = Clamp(pl.p + d.normalized * RivalSpeed * dt);
            pl.dir = d.x < 0 ? 2 : 3;
        }
        if (chaser && (ball - pl.p).sqrMagnitude < 9 * 9 && pl.kickCooldown <= 0)
        {
            float distGoal = ball.x - L;
            var goal = new Vector2(L - 8, 100 + Random.Range(-20f, 20f));
            if (distGoal < 120) Kick(pl, (goal - ball).normalized, 170f);           // chuta pro gol
            else Kick(pl, ((goal - ball).normalized + new Vector2(0, Random.Range(-0.5f, 0.5f))).normalized, 95f); // toca pra frente
        }
    }

    void UpdateKeeper(Player pl, float dt)
    {
        float x = pl.home.x;
        float y = Mathf.Clamp(ball.y, GoalTop + 2, GoalBottom - 2);
        var target = new Vector2(x, y);
        pl.p = Vector2.MoveTowards(pl.p, target, KeeperSpeed * dt);
        if ((ball - pl.p).sqrMagnitude < 10 * 10 && pl.kickCooldown <= 0)
        {
            var away = new Vector2(pl.rival ? -1 : 1, Random.Range(-0.6f, 0.6f)).normalized;
            Kick(pl, away, 150f);
            if (pl.rival) Show("DEFENDEU O GOLEIRO!", 1f); else Show("TUCAO PEGOU! QUE MILAGRE!", 1f);
        }
    }

    void Kick(Player pl, Vector2 dir, float speed)
    {
        ballV = dir * speed;
        pl.kickCooldown = 0.4f;
        Game.I.Sfx.Play(Game.I.Sfx.cue, 0.8f);
    }

    void UpdateBall(float dt)
    {
        ball += ballV * dt;
        ballV *= Mathf.Pow(0.35f, dt);
        bool inMouth = ball.y > GoalTop && ball.y < GoalBottom;
        if (ball.x < L)
        {
            if (inMouth) { Goal(false); return; }
            ball.x = L; ballV.x = Mathf.Abs(ballV.x) * 0.6f;
        }
        if (ball.x > R)
        {
            if (inMouth) { Goal(true); return; }
            ball.x = R; ballV.x = -Mathf.Abs(ballV.x) * 0.6f;
        }
        if (ball.y < T) { ball.y = T; ballV.y = Mathf.Abs(ballV.y) * 0.6f; }
        if (ball.y > B) { ball.y = B; ballV.y = -Mathf.Abs(ballV.y) * 0.6f; }
    }

    void Goal(bool home)
    {
        if (home) { homeGoals++; Show("GOOOOL DO TAXISTA!", 2.2f); Game.I.Sfx.Play(Game.I.Sfx.win); }
        else { awayGoals++; Show("GOL DA SELECAO...", 2.2f); Game.I.Sfx.Play(Game.I.Sfx.lose); }
        Kickoff();
        pause = 2f;
    }

    void Finish()
    {
        finished = true; t = 0;
        Game.I.Sfx.Play(homeGoals > awayGoals ? Game.I.Sfx.win : Game.I.Sfx.lose);
    }

    static Vector2 Clamp(Vector2 p) => new Vector2(Mathf.Clamp(p.x, L - 4, R + 4), Mathf.Clamp(p.y, T + 8, B + 4));

    // ---------------- Desenho ----------------

    public void Draw(PixelCanvas c)
    {
        // arquibancada
        for (int y = 0; y < T - 4; y += 3)
            for (int x = 0; x < 320; x += 3)
            {
                uint h = (uint)(x * 73856093 ^ y * 19349663);
                bool jump = h % 6 == 0 && (int)(t * 5 + x) % 2 == 0;
                c.Rect(x, y + (jump ? -1 : 0), 2, 2, h % 3 == 0 ? Pal.Yellow : h % 3 == 1 ? Pal.Green : new Color32(40, 60, 160, 255));
            }
        // gramado listrado
        c.Rect(0, T - 4, 320, 180 - T + 4, new Color32(56, 146, 56, 255));
        for (int x = L; x < R; x += 36) c.Rect(x, T, 18, B - T, new Color32(66, 160, 66, 255));
        c.Frame(L, T, R - L, B - T, Pal.White);
        c.Rect(160, T, 1, B - T, Pal.White);
        c.Ring(160, 100, 16, Pal.White);
        c.Frame(L, 70, 28, 60, Pal.White); c.Frame(R - 28, 70, 28, 60, Pal.White);
        // gols com rede
        foreach (var gx in new[] { L - 8, R })
        {
            c.Rect(gx, GoalTop, 8, GoalBottom - GoalTop, Pal.A(Pal.White, 70));
            for (int y = GoalTop; y < GoalBottom; y += 3) c.Rect(gx, y, 8, 1, Pal.A(Pal.White, 120));
            c.Rect(gx, GoalTop - 1, 8, 1, Pal.White); c.Rect(gx, GoalBottom, 8, 1, Pal.White);
        }

        var order = new List<Player>(players);
        order.Sort((a, b) => a.p.y.CompareTo(b.p.y));
        foreach (var pl in order)
        {
            bool run = pl == me ? moving : pause <= 0 && !finished;
            Overworld.Walker(c, pl.face, (int)pl.p.x, (int)pl.p.y, pl.dir, run ? (pl == me ? walkT : t) : 0);
            if (pl == me) c.Text("V", (int)pl.p.x - 1, (int)pl.p.y - 30, Pal.Yellow);
        }
        c.Rect((int)ball.x - 1, (int)ball.y + 1, 4, 1, Pal.A(Pal.Black, 90));
        c.Circle(ball.x, ball.y - 1, 2.2f, Pal.White);
        c.Set((int)ball.x, (int)ball.y - 1, Pal.Black);

        // placar
        c.Box(92, 2, 136, 14, Pal.Black, Pal.Yellow);
        c.TextCenter("BAIRRO FC " + homeGoals + " X " + awayGoals + " BRASIL", 160, 6, Pal.White);
        int minute = Mathf.Min(90, Mathf.FloorToInt(clock / MatchLength * 90f));
        c.Text(minute + "'", 232, 6, Pal.Lime, 1, true);
        if (t < 5 && !finished) c.TextCenter("WASD: CORRER   ESPACO: CHUTAR   VOCE ATACA PARA A DIREITA", 160, 170, Pal.White, 1, true);
        if (bannerTime > 0) c.TextCenter(banner, 160, 60, Pal.Yellow, 2, true);

        if (finished)
        {
            bool won = homeGoals > awayGoals;
            c.Darken(0, 0, 320, 180, 150);
            c.Box(60, 54, 200, 66, Pal.Navy, won ? Pal.Gold : Pal.Red);
            c.TextCenter("FIM DE JOGO", 160, 62, Pal.White, 2);
            c.TextCenter("BAIRRO FC " + homeGoals + " X " + awayGoals + " BRASIL", 160, 82, Pal.Yellow);
            c.TextCenter(won ? "O TAXISTA CALOU O MARACANA!" : homeGoals == awayGoals ? "EMPATE NAO VALE. TENTA DE NOVO!" : "A SELECAO E A SELECAO...", 160, 94, won ? Pal.Lime : Pal.Orange);
            if (t > 1.2f) c.TextCenter("CLIQUE PARA CONTINUAR", 160, 108, Pal.White);
        }
    }
}
