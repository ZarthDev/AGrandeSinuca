using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Pelada no Maracanã contra a seleção, com controles de futebol 2D de fliperama:
/// posse de bola no pé, arrancada com fôlego, passe, chute carregado com efeito,
/// cavadinha por cima, pedalada que trava o marcador e carrinho para roubar a bola.
/// Time da casa: Acostinho e Tucão na linha, Beiçola no gol. Seleção: três na linha e um goleiro.
/// Dois tempos; ganha quem fizer mais gols.
/// </summary>
public class Football : IScreen, IPausable
{
    const int L = 14, R = 306, T = 34, B = 166;
    const int GoalTop = 84, GoalBottom = 116, MidY = 100;
    const float HalfLength = 60f;
    const float Walk = 60f, Sprint = 90f, DribbleSlow = 0.88f, AwaySpeed = 66f, AwayChase = 76f;

    class Player
    {
        public Face face;
        public int team;            // 0 casa (ataca para a direita), 1 seleção
        public bool keeper;
        public Vector2 p, home, face2 = Vector2.right;
        public float stun, slide, kickCd, feint, holdT;
        public Vector2 slideDir;
        public int dir = 3;
        public bool moving;
    }

    static readonly Face Camisa10 = new Face { id = "camisa10", name = "Camisa 10", skin = new Color32(150, 100, 70, 255), hair = new Color32(20, 16, 14, 255), style = HairStyle.Curly, shirt = new Color32(250, 214, 40, 255) };
    static readonly Face Camisa9 = new Face { id = "camisa9", name = "Camisa 9", skin = new Color32(200, 150, 110, 255), hair = new Color32(40, 30, 20, 255), style = HairStyle.Bald, shirt = new Color32(250, 214, 40, 255) };
    static readonly Face Camisa7 = new Face { id = "camisa7", name = "Camisa 7", skin = new Color32(120, 80, 56, 255), hair = new Color32(30, 24, 20, 255), style = HairStyle.Short, shirt = new Color32(250, 214, 40, 255) };
    static readonly Face Goleiro = new Face { id = "goleiro", name = "Goleiro", skin = new Color32(180, 130, 90, 255), hair = new Color32(30, 24, 20, 255), style = HairStyle.Short, shirt = new Color32(40, 160, 90, 255) };

    readonly System.Action<bool> onDone;
    readonly List<Player> players = new List<Player>();
    Player ctrl, owner, lastTouch;
    Vector2 ball, ballV;
    float ballZ, ballVZ, curl;
    int shotId, checkedShot = -1;
    float clock, t, pause, stamina = 1f, charge, skillCd;
    int half = 1, homeGoals, awayGoals;
    bool charging, finished;
    string banner; float bannerTime; Color32 bannerColor;

    public Football(System.Action<bool> onDone)
    {
        this.onDone = onDone;
        ctrl = Add(Cast.Acostinho, 0, false, new Vector2(130, 100));
        Add(Cast.Tucao, 0, false, new Vector2(110, 70));
        Add(Cast.Beicola, 0, true, new Vector2(L + 5, MidY));
        Add(Camisa10, 1, false, new Vector2(186, 100));
        Add(Camisa9, 1, false, new Vector2(200, 130));
        Add(Camisa7, 1, false, new Vector2(230, 70));
        Add(Goleiro, 1, true, new Vector2(R - 5, MidY));
        Kickoff(0);
        Show("APITA O JUIZ! ROLA A BOLA NO MARACANA!", Pal.Yellow, 2.5f);
    }

    Player Add(Face f, int team, bool keeper, Vector2 at)
    {
        var pl = new Player { face = f, team = team, keeper = keeper, p = at, home = at, dir = team == 0 ? 3 : 2, face2 = team == 0 ? Vector2.right : Vector2.left };
        players.Add(pl);
        return pl;
    }

    void Kickoff(int team)
    {
        foreach (var pl in players) { pl.p = pl.home; pl.stun = pl.slide = 0; }
        ball = new Vector2(160, MidY); ballV = Vector2.zero; ballZ = ballVZ = curl = 0;
        owner = null;
        var taker = team == 0 ? ctrl : players.Find(o => o.face == Camisa10);
        taker.p = ball - taker.face2 * 6;
        pause = 1.4f;
    }

    void Show(string s, Color32 col, float time = 1.2f) { banner = s; bannerColor = col; bannerTime = time; }

    public void DebugGoal(bool home) { if (home) homeGoals++; else awayGoals++; }
    public void DebugEnd() { half = 2; clock = HalfLength; }

    // ---------------- Atualização ----------------

    public void Update(float dt)
    {
        t += dt; bannerTime -= dt; skillCd -= dt;
        Game.I.Music.SetMood(0.35f, true);
        if (finished)
        {
            if (t > 1.2f && (Game.I.Clicked || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))) onDone(homeGoals > awayGoals);
            return;
        }
        if (clock >= HalfLength)
        {
            if (half == 1) { half = 2; clock = 0; Kickoff(1); Show("FIM DO PRIMEIRO TEMPO", Pal.White, 2f); pause = 2f; return; }
            Finish(); return;
        }
        if (pause > 0) { pause -= dt; return; }
        clock += dt;

        if (Input.GetKeyDown(KeyCode.Q)) SwitchPlayer();
        foreach (var pl in players)
        {
            pl.stun -= dt; pl.kickCd -= dt; pl.feint -= dt;
            pl.moving = false;
            if (pl.slide > 0) { UpdateSlide(pl, dt); continue; }
            if (pl.stun > 0) continue;
            if (pl == ctrl) UpdateControlled(pl, dt);
            else if (pl.keeper) UpdateKeeper(pl, dt);
            else if (pl.team == 0) UpdateMate(pl, dt);
            else UpdateRival(pl, dt);
        }
        UpdateBall(dt);
    }

    void SwitchPlayer()
    {
        Player best = null;
        foreach (var pl in players)
            if (pl.team == 0 && !pl.keeper && (best == null || (pl.p - ball).sqrMagnitude < (best.p - ball).sqrMagnitude)) best = pl;
        if (best != null && best != ctrl) { ctrl = best; charging = false; }
    }

    // ---------------- Jogador controlado ----------------

    void UpdateControlled(Player pl, float dt)
    {
        Vector2 input = Vector2.zero;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) input.x -= 1;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) input.x += 1;
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) input.y -= 1;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) input.y += 1;
        bool sprint = (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) && stamina > 0.05f && input != Vector2.zero;
        stamina = Mathf.Clamp01(stamina + (sprint ? -0.45f : 0.22f) * dt);
        float speed = (sprint ? Sprint : Walk) * (owner == pl ? DribbleSlow : 1f);
        if (input != Vector2.zero)
        {
            input.Normalize();
            Step(pl, input * speed * dt);
            pl.face2 = input;
            pl.moving = true;
        }

        bool has = owner == pl;
        if (has)
        {
            // chute: segura ESPAÇO para carregar, solta para chutar; direção vertical dá efeito
            if (Input.GetKeyDown(KeyCode.Space)) { charging = true; charge = 0; }
            if (charging) charge = Mathf.Min(1f, charge + dt * 1.4f);
            if (charging && Input.GetKeyUp(KeyCode.Space)) { charging = false; Shoot(pl, charge, input.y); }
            if (Input.GetKeyDown(KeyCode.J)) Pass(pl, TeammateOf(pl));
            if (Input.GetKeyDown(KeyCode.K)) Lob(pl);
            if (Input.GetKeyDown(KeyCode.Z) && skillCd <= 0 && stamina > 0.2f) Feint(pl);
        }
        else
        {
            charging = false;
            if ((Input.GetKeyDown(KeyCode.X) || Input.GetKeyDown(KeyCode.Space)) && pl.kickCd <= 0) StartSlide(pl);
            if (Input.GetKeyDown(KeyCode.J)) SwitchPlayer();
            // roubada no corpo: encostar no dono da bola
            if (owner != null && owner.team == 1 && (owner.p - pl.p).sqrMagnitude < 8 * 8 && owner.feint <= 0 && Random.value < 1.1f * dt) Steal(pl);
        }
    }

    // ---------------- Habilidades ----------------

    void Shoot(Player pl, float power, float aimY)
    {
        float speed = Mathf.Lerp(150f, 310f, power);
        var goalX = pl.team == 0 ? R + 10 : L - 10;
        float targetY = MidY + aimY * 13f + Random.Range(-6f, 6f) * (1.2f - power);
        var dirv = (new Vector2(goalX, targetY) - ball).normalized;
        Release(pl, dirv * speed);
        ballVZ = power > 0.85f ? 40f : 14f;            // chute muito forte sobe e pode ir por cima
        curl = aimY != 0 ? -aimY * 90f : 0;              // efeito: a bola faz curva
        shotId++;
        Show(curl != 0 ? "CHUTE COM EFEITO!" : power > 0.8f ? "BOMBA!" : "CHUTOU!", Pal.Orange, 0.8f);
        Game.I.Sfx.Play(Game.I.Sfx.cue, 1f);
    }

    void Pass(Player from, Player to)
    {
        if (to == null) return;
        var lead = to.p + to.face2 * 10f;
        var d = lead - ball;
        Release(from, d.normalized * Mathf.Clamp(d.magnitude * 2.4f, 90f, 200f));
        ballVZ = 0;
        Game.I.Sfx.Play(Game.I.Sfx.clack, 0.7f);
        if (from.team == 0 && to.team == 0) ctrl = to;
    }

    void Lob(Player pl)
    {
        var goalX = pl.team == 0 ? R : L;
        var target = new Vector2(goalX - (pl.team == 0 ? 12 : -12), MidY + Random.Range(-8f, 8f));
        var d = target - ball;
        Release(pl, d.normalized * Mathf.Clamp(d.magnitude * 1.3f, 80f, 170f));
        ballVZ = 95f;
        shotId++;
        Show("CAVADINHA!", Pal.Cyan, 0.9f);
        Game.I.Sfx.Play(Game.I.Sfx.cue, 0.8f);
    }

    void Feint(Player pl)
    {
        skillCd = 1.4f; stamina -= 0.2f; pl.feint = 0.6f;
        foreach (var o in players)
            if (o.team != pl.team && !o.keeper && (o.p - pl.p).sqrMagnitude < 18 * 18) o.stun = 0.8f;
        Show("PEDALADA!", Pal.Lime, 0.8f);
        Game.I.Sfx.Play(Game.I.Sfx.power, 0.7f);
    }

    void StartSlide(Player pl)
    {
        pl.slide = 0.35f; pl.slideDir = pl.face2.normalized; pl.kickCd = 0.9f;
        if (pl.team == 0) Show("CARRINHO!", Pal.Red, 0.6f);
    }

    void UpdateSlide(Player pl, float dt)
    {
        pl.slide -= dt;
        Step(pl, pl.slideDir * 135f * dt);
        if (owner != null && owner.team != pl.team && (owner.p - pl.p).sqrMagnitude < 9 * 9)
        {
            if (Random.value < 0.22f)
            {
                Show("FALTA! CARRINHO POR TRAS", Pal.Red, 1.2f);
                pl.stun = 0.8f; pl.slide = 0;
                return;
            }
            var victim = owner;
            victim.stun = 0.6f;
            Release(victim, pl.slideDir * 70f + Random.insideUnitCircle * 30f);
            lastTouch = pl;
        }
        if (pl.slide <= 0) pl.stun = 0.35f; // levanta do chão
    }

    void Steal(Player thief)
    {
        var victim = owner;
        victim.stun = 0.4f;
        owner = thief; lastTouch = thief;
        thief.kickCd = 0.3f;
        if (thief.team == 0) Show("ROUBOU!", Pal.Lime, 0.6f);
    }

    void Release(Player pl, Vector2 v)
    {
        owner = null;
        ballV = v; curl = 0;
        lastTouch = pl;
        pl.kickCd = 0.35f;
        ball = pl.p + v.normalized * 6f;
    }

    Player TeammateOf(Player pl)
    {
        Player best = null; float bestScore = float.MaxValue;
        foreach (var o in players)
        {
            if (o == pl || o.team != pl.team || o.keeper) continue;
            float score = (o.p - pl.p).magnitude - (pl.team == 0 ? o.p.x : -o.p.x) * 0.3f;
            if (score < bestScore) { bestScore = score; best = o; }
        }
        return best;
    }

    // ---------------- IA ----------------

    void UpdateMate(Player pl, float dt)
    {
        if (owner == pl)
        {
            var goal = new Vector2(R, MidY);
            Step(pl, (goal - pl.p).normalized * Walk * DribbleSlow * dt);
            pl.face2 = Vector2.right; pl.moving = true;
            bool pressured = Nearest(pl.p, 1, out float d) != null && d < 14;
            if (pl.p.x > 236 && pl.kickCd <= 0) Shoot(pl, 0.7f, Random.Range(-1f, 1f));
            else if (pressured && pl.kickCd <= 0) Pass(pl, ctrl);
            return;
        }
        Vector2 target = owner != null && owner.team == 0 ? new Vector2(Mathf.Min(ball.x + 50, 270), ball.y < MidY ? 130 : 70)
            : new Vector2(Mathf.Clamp(ball.x - 20, 60, 260), Mathf.Lerp(MidY, ball.y, 0.6f));
        if (owner == null && (ball - pl.p).sqrMagnitude < (ball - ctrl.p).sqrMagnitude) target = ball;
        MoveTo(pl, target, Walk * 0.95f, dt);
        if (owner != null && owner.team == 1 && (owner.p - pl.p).sqrMagnitude < 8 * 8 && owner.feint <= 0 && Random.value < 0.8f * dt) Steal(pl);
    }

    void UpdateRival(Player pl, float dt)
    {
        if (owner == pl)
        {
            // conduz para o gol desviando de quem marca
            var goal = new Vector2(L, MidY + Mathf.Sin(t + pl.home.y) * 10);
            var away = Vector2.zero;
            var marker = Nearest(pl.p, 0, out float md);
            if (marker != null && md < 22) away = (pl.p - marker.p).normalized * 0.6f;
            var dirv = ((goal - pl.p).normalized + away).normalized;
            Step(pl, dirv * AwaySpeed * dt);
            pl.face2 = dirv; pl.moving = true;
            if (pl.kickCd > 0) return;
            if (pl.p.x < 96) { Shoot(pl, Random.Range(0.55f, 0.95f), Random.Range(-1f, 1f)); return; }
            if (marker != null && md < 12)
            {
                float r = Random.value;
                if (r < 0.02f) Feint(pl);
                else if (r < 0.05f) Pass(pl, TeammateOf(pl));
            }
            return;
        }
        Player chaser = null; float cd = float.MaxValue;
        foreach (var o in players)
            if (o.team == 1 && !o.keeper && o.stun <= 0) { float d = (o.p - ball).sqrMagnitude; if (d < cd) { cd = d; chaser = o; } }
        if (chaser == pl)
        {
            MoveTo(pl, ball, AwayChase, dt);
            if (owner != null && owner.team == 0 && (owner.p - pl.p).sqrMagnitude < 8 * 8 && owner.feint <= 0)
            {
                if (Random.value < 1.7f * dt) Steal(pl);
                else if (pl.kickCd <= 0 && Random.value < 0.6f * dt) StartSlide(pl);
            }
        }
        else
        {
            bool attacking = owner != null && owner.team == 1;
            var target = attacking ? new Vector2(Mathf.Max(ball.x - 40, 50), pl.home.y) : new Vector2(Mathf.Clamp(ctrl.p.x + 18, 120, 290), Mathf.Lerp(pl.home.y, ctrl.p.y, 0.5f));
            MoveTo(pl, target, AwaySpeed * 0.9f, dt);
        }
    }

    void UpdateKeeper(Player pl, float dt)
    {
        bool left = pl.team == 0;
        float lineX = left ? L + 5 : R - 5;
        if (owner == pl)
        {
            pl.holdT += dt;
            if (pl.holdT > 0.9f) { pl.holdT = 0; Pass(pl, TeammateOf(pl)); }
            return;
        }
        float boxEdge = left ? L + 36 : R - 36;
        bool ballInBox = left ? ball.x < boxEdge : ball.x > boxEdge;
        var target = new Vector2(lineX, Mathf.Clamp(ball.y, GoalTop + 2, GoalBottom - 2));
        if (owner == null && ballInBox && ballV.magnitude < 60) target = ball; // sai para pegar a bola solta
        MoveTo(pl, target, left ? 52f : 60f, dt);

        // defesa: decide uma vez por chute se segura ou não
        bool coming = left ? ballV.x < -60 : ballV.x > 60;
        if (owner == null && coming && checkedShot != shotId && Mathf.Abs(ball.x - pl.p.x) < 10 && Mathf.Abs(ball.y - pl.p.y) < 14 && ballZ < 16)
        {
            checkedShot = shotId;
            float speed = ballV.magnitude;
            float skill = left ? 0.72f : 0.95f;               // Beiçola x goleiro da seleção
            float chance = Mathf.Clamp(skill * 1.35f - speed / 360f - Mathf.Abs(curl) / 400f, 0.15f, 0.92f);
            if (Random.value < chance)
            {
                owner = pl; pl.holdT = 0; ballV = Vector2.zero; ballZ = 0; ballVZ = 0; curl = 0;
                Show(left ? "BEICOLA PEGOU! QUE MILAGRE!" : "DEFENDEU O GOLEIRO!", left ? Pal.Lime : Pal.Orange, 1f);
            }
            else Show("PASSOU PELO GOLEIRO!", Pal.Yellow, 0.6f);
        }
    }

    Player Nearest(Vector2 p, int team, out float dist)
    {
        Player best = null; dist = float.MaxValue;
        foreach (var o in players)
            if (o.team == team && !o.keeper) { float d = (o.p - p).magnitude; if (d < dist) { dist = d; best = o; } }
        return best;
    }

    void MoveTo(Player pl, Vector2 target, float speed, float dt)
    {
        var d = target - pl.p;
        if (d.sqrMagnitude < 3) return;
        var step = d.normalized * Mathf.Min(speed * dt, d.magnitude);
        Step(pl, step);
        pl.face2 = d.normalized; pl.moving = true;
    }

    static void Step(Player pl, Vector2 d)
    {
        pl.p = new Vector2(Mathf.Clamp(pl.p.x + d.x, L - 2, R + 2), Mathf.Clamp(pl.p.y + d.y, T + 6, B + 4));
        if (Mathf.Abs(d.x) > Mathf.Abs(d.y)) pl.dir = d.x < 0 ? 2 : 3;
        else if (d != Vector2.zero) pl.dir = d.y < 0 ? 1 : 0;
    }

    // ---------------- Bola ----------------

    void UpdateBall(float dt)
    {
        if (owner != null)
        {
            ball = owner.p + owner.face2.normalized * 5f + new Vector2(0, 1);
            ballV = Vector2.zero; ballZ = 0; ballVZ = 0;
            return;
        }
        // efeito: aceleração perpendicular enquanto a bola corre
        if (curl != 0 && ballV.sqrMagnitude > 400)
        {
            var perp = new Vector2(-ballV.y, ballV.x).normalized;
            ballV += perp * curl * dt;
            curl *= Mathf.Pow(0.2f, dt);
        }
        ball += ballV * dt;
        ballVZ -= 260f * dt;
        ballZ = Mathf.Max(0, ballZ + ballVZ * dt);
        if (ballZ == 0 && ballVZ < 0) ballVZ = -ballVZ * 0.35f < 20 ? 0 : -ballVZ * 0.35f;
        ballV *= Mathf.Pow(ballZ > 0 ? 0.75f : 0.38f, dt);

        // gol ou linha de fundo
        bool inMouth = ball.y > GoalTop && ball.y < GoalBottom && ballZ < 14;
        if (ball.x > R) { if (inMouth) { Goal(true); return; } Out(1); return; }
        if (ball.x < L) { if (inMouth) { Goal(false); return; } Out(0); return; }
        if (ball.y < T || ball.y > B) { SideOut(); return; }

        // dominar a bola solta (por cima da cabeça não dá)
        if (ballZ > 7) return;
        foreach (var pl in players)
        {
            if (pl.stun > 0 || pl.kickCd > 0 || pl.slide > 0) continue;
            float reach = pl.keeper ? 8f : 6f;
            if ((pl.p - ball).sqrMagnitude < reach * reach) { owner = pl; lastTouch = pl; pl.holdT = 0; if (pl.team == 0 && !pl.keeper) ctrl = pl; return; }
        }
    }

    void Out(int keeperTeam)
    {
        Show("TIRO DE META", Pal.White, 1f);
        var keeper = players.Find(o => o.keeper && o.team == keeperTeam);
        owner = keeper; keeper.holdT = 0; ballZ = 0; curl = 0;
        pause = 0.6f;
    }

    void SideOut()
    {
        int team = lastTouch != null ? 1 - lastTouch.team : 0;
        Show("LATERAL", Pal.White, 0.8f);
        ball = new Vector2(Mathf.Clamp(ball.x, L + 10, R - 10), Mathf.Clamp(ball.y, T + 8, B - 2));
        var taker = Nearest(ball, team, out _);
        taker.p = ball;
        owner = taker; ballZ = 0; curl = 0;
        if (team == 0) ctrl = taker;
        pause = 0.5f;
    }

    void Goal(bool home)
    {
        if (home) { homeGoals++; Show("GOOOOL DO TAXISTA!", Pal.Yellow, 2.2f); Game.I.Sfx.Play(Game.I.Sfx.win); }
        else { awayGoals++; Show("GOL DA SELECAO...", Pal.Orange, 2.2f); Game.I.Sfx.Play(Game.I.Sfx.lose); }
        Kickoff(home ? 1 : 0);
        pause = 2.2f;
    }

    void Finish()
    {
        finished = true; t = 0;
        Game.I.Sfx.Play(homeGoals > awayGoals ? Game.I.Sfx.win : Game.I.Sfx.lose);
    }

    // ---------------- Desenho ----------------

    public void Draw(PixelCanvas c)
    {
        for (int y = 0; y < T - 4; y += 3)
            for (int x = 0; x < 320; x += 3)
            {
                uint h = (uint)(x * 73856093 ^ y * 19349663);
                bool jump = h % 6 == 0 && (int)(t * 5 + x) % 2 == 0;
                c.Rect(x, y + (jump ? -1 : 0), 2, 2, h % 3 == 0 ? Pal.Yellow : h % 3 == 1 ? Pal.Green : new Color32(40, 60, 160, 255));
            }
        c.Rect(0, T - 4, 320, 180 - T + 4, new Color32(56, 146, 56, 255));
        for (int x = L; x < R; x += 36) c.Rect(x, T, 18, B - T, new Color32(66, 160, 66, 255));
        c.Frame(L, T, R - L, B - T, Pal.White);
        c.Rect(160, T, 1, B - T, Pal.White);
        c.Ring(160, MidY, 16, Pal.White);
        c.Frame(L, 70, 36, 60, Pal.White); c.Frame(R - 36, 70, 36, 60, Pal.White);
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
            int px = (int)pl.p.x, py = (int)pl.p.y;
            if (pl.slide > 0)
            {
                for (int k = 1; k < 4; k++) c.Set(px - (int)(pl.slideDir.x * k * 4), py - k % 2, Pal.A(new Color32(200, 180, 120, 255), 180));
                Overworld.Walker(c, pl.face, px, py + 6, pl.dir, 0);
            }
            else Overworld.Walker(c, pl.face, px, py, pl.dir, pl.moving ? t : 0);
            if (pl.stun > 0 && pl.slide <= 0) c.Text("?", px - 1, py - 34, Pal.White);
            if (pl == ctrl) { c.Text("V", px - 1, py - 36 + (int)(Mathf.Sin(t * 8)), Pal.Yellow); }
        }
        c.Rect((int)ball.x - 2, (int)ball.y + 1, 5, 2, Pal.A(Pal.Black, 90));
        c.Circle(ball.x, ball.y - 1 - ballZ * 0.5f, 2.2f + ballZ * 0.02f, Pal.White);
        c.Set((int)ball.x, (int)(ball.y - 1 - ballZ * 0.5f), Pal.Black);

        // placar, tempo e fôlego
        c.Box(84, 2, 152, 14, Pal.Black, Pal.Yellow);
        c.TextCenter("BAIRRO FC " + homeGoals + " X " + awayGoals + " BRASIL", 160, 6, Pal.White);
        int minute = Mathf.Min(90, (half - 1) * 45 + Mathf.FloorToInt(clock / HalfLength * 45f));
        c.Text(minute + "'", 240, 6, Pal.Lime, 1, true);
        c.Text("FOLEGO", 4, 4, Pal.White, 1, true);
        c.Rect(4, 11, 40, 3, Pal.A(Pal.Black, 160)); c.Rect(4, 11, (int)(40 * stamina), 3, stamina > 0.3f ? Pal.Lime : Pal.Red);
        if (charging) { c.Rect((int)ctrl.p.x - 8, (int)ctrl.p.y + 4, 16, 2, Pal.A(Pal.Black, 160)); c.Rect((int)ctrl.p.x - 8, (int)ctrl.p.y + 4, (int)(16 * charge), 2, Pal.Orange); }

        if (t < 7 && !finished)
        {
            c.Rect(0, 160, 320, 20, Pal.A(Pal.Black, 170));
            c.TextCenter("SHIFT: CORRE   ESPACO: CHUTA (SEGURE = MAIS FORTE, W/S = EFEITO)", 160, 162, Pal.White);
            c.TextCenter("J: PASSE   K: CAVADINHA   Z: PEDALADA   X: CARRINHO   Q: TROCA", 160, 171, Pal.White);
        }
        if (bannerTime > 0) c.TextCenter(banner, 160, 56, bannerColor, 2, true);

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
