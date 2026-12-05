using System.Collections.Generic;
using UnityEngine;

public class Ball
{
    public Vector2 p, v;
    public int n;
    public bool on = true;
    public float r = 4f;
}

public class Token
{
    public Vector2 p;
    public int type;
    public float age;
}

public class Popup
{
    public string text;
    public Vector2 p;
    public float life;
    public Color32 color;
}

public class StageInfo
{
    public string title;
    public Face rival;
    public float cpuError;   // erro de mira da CPU, em radianos
    public float shotClock;
    public int prize;
    public bool batmanCrash; // final internacional: o Batman invade quando só falta a 8 para alguém
}

/// <summary>
/// Sinuca de bola 8 contra a CPU. Cada um joga na sua vez; a mesa começa aberta e
/// o primeiro a encaçapar define lisas (1-7) ou listradas (9-15). Vence quem limpar
/// o seu grupo e depois encaçapar a 8. Falta dá bola na mão para o adversário.
/// </summary>
public class PoolGame : IScreen, IPausable
{
    const float L = 50, T = 40, R = 270, B = 156;
    const float BaseRadius = 4f, CornerPocket = 7.5f, SidePocket = 6.5f;
    const int Substeps = 8;
    const int MaxInventory = 3;
    const int Open = 0, Solids = 1, Stripes = 2;

    enum State { Intro, Aim, Charging, Rolling, BallInHand, CpuThink, Won, Lost }

    readonly StageInfo stage;
    readonly int stageIndex;
    readonly System.Action<bool, int> onFinish;

    readonly Ball[] balls = new Ball[16];
    Ball Cue => balls[0];
    readonly Vector2[] pockets =
    {
        new Vector2(L, T), new Vector2(160, T - 1.5f), new Vector2(R, T),
        new Vector2(L, B), new Vector2(160, B + 1.5f), new Vector2(R, B)
    };

    readonly List<Token> tokens = new List<Token>();
    readonly List<int> inventory = new List<int>();
    readonly List<Popup> popups = new List<Popup>();
    readonly List<int> pottedThisShot = new List<int>();

    State state = State.Intro;
    float stateTime, t;
    float aimAngle = 0f;
    float power, chargeTime, spin, shotClock;

    bool playerTurn = true;
    int playerGroup = Open;
    int CpuGroup => playerGroup == Open ? Open : 3 - playerGroup;
    int ShooterGroup => playerTurn ? playerGroup : CpuGroup;

    // estado da tacada em andamento
    int firstHit, groupAtShot, ownLeftAtShot;
    bool isBreak = true, buzinaShot;
    Vector2 shotDir;
    string endReason = "";

    // CPU
    float cpuStartAngle, cpuTargetAngle, cpuPower;

    string banner; float bannerTime; Color32 bannerColor;
    Color32[] background;

    bool pwMira, pwPastel, pwCacapa, pwGorda, pwBandeira;

    // câmera lenta da bola 8
    bool eightCam;
    float timeScale = 1f, zoom = 1f, eightHold;
    Vector2 zoomCenter = new Vector2(160, 98);

    // falas durante a partida
    Face barkWho; string barkText; float barkTime;

    readonly Face me;          // personagem que o jogador controla
    readonly Ability ability;  // habilidade especial desse personagem
    bool foulForgiven;

    float ShotClockMax => stage.shotClock * ability.clockMul;

    public PoolGame(StageInfo stage, int stageIndex, System.Action<bool, int> onFinish, Face player = null)
    {
        me = player ?? Cast.Acostinho;
        ability = Roster.AbilityOf(me);
        this.stage = stage;
        this.stageIndex = stageIndex;
        this.onFinish = onFinish;
        shotClock = ShotClockMax;
        Rack();
        SpawnToken(); SpawnToken();
        inventory.AddRange(Game.I.PendingPowers);
        Game.I.PendingPowers.Clear();
        if (ability.extraPower && inventory.Count < MaxInventory) inventory.Add(Random.Range(0, Art.PowerNames.Length));
        Game.I.Music.SetMood(0.65f, false);
    }

    static int GroupOf(int n) => n == 0 ? -1 : n == 8 ? 3 : n < 8 ? Solids : Stripes;

    static string GroupName(int g) => g == Solids ? "LISAS" : g == Stripes ? "LISTRADAS" : "MESA ABERTA";

    int Remaining(int group)
    {
        int c = 0;
        for (int n = 1; n < 16; n++) if (balls[n].on && GroupOf(n) == group) c++;
        return c;
    }

    bool IsLegalTarget(int n, int group)
    {
        if (n == 0) return false;
        if (group == Open) return n != 8;
        if (Remaining(group) == 0) return n == 8;
        return GroupOf(n) == group;
    }

    void Rack()
    {
        balls[0] = new Ball { n = 0, p = new Vector2(105, 98) };
        var solids = new List<int> { 2, 3, 4, 5, 6, 7 };
        var stripes = new List<int> { 9, 10, 11, 12, 13, 14, 15 };
        Shuffle(solids); Shuffle(stripes);
        int cornerSolid = solids[0], cornerStripe = stripes[0];
        var rest = new List<int>();
        rest.AddRange(solids.GetRange(1, solids.Count - 1));
        rest.AddRange(stripes.GetRange(1, stripes.Count - 1));
        Shuffle(rest);

        float d = BaseRadius * 2 + 0.3f;
        float dx = d * 0.866f;
        int k = 0;
        for (int col = 0; col < 5; col++)
            for (int row = 0; row <= col; row++)
            {
                int n;
                if (col == 0) n = 1;
                else if (col == 2 && row == 1) n = 8;
                else if (col == 4 && row == 0) n = cornerSolid;
                else if (col == 4 && row == 4) n = cornerStripe;
                else n = rest[k++];
                float y = 98 + (row - col / 2f) * d;
                balls[n] = new Ball { n = n, p = new Vector2(205 + col * dx, y) };
            }
    }

    static void Shuffle(List<int> list)
    {
        for (int i = 0; i < list.Count; i++) { int j = Random.Range(i, list.Count); (list[i], list[j]) = (list[j], list[i]); }
    }

    // ---------------- Atualização ----------------

    public void Update(float dt)
    {
        t += dt; stateTime += dt; bannerTime -= dt; barkTime -= dt;
        for (int i = popups.Count - 1; i >= 0; i--) { popups[i].life -= dt; popups[i].p.y -= dt * 14; if (popups[i].life <= 0) popups.RemoveAt(i); }
        foreach (var tk in tokens) tk.age += dt;


        switch (state)
        {
            case State.Intro:
                if (stateTime > 1.6f || Game.I.Clicked) { Enter(State.Aim); ShowBanner("SUA VEZ: SAIDA!", Pal.Lime); }
                break;
            case State.Aim:
            case State.Charging:
                UpdateAim(dt);
                break;
            case State.BallInHand:
                UpdateBallInHand();
                break;
            case State.CpuThink:
                UpdateCpu(dt);
                break;
            case State.Rolling:
                UpdateEightCam(dt);
                Simulate(dt * timeScale);
                if (AllStopped())
                {
                    if (eightCam && eightHold > 0) { eightHold -= dt; break; }
                    EndEightCam();
                    Resolve();
                }
                break;
            case State.Won:
            case State.Lost:
                if (stateTime > 2.2f && (Game.I.Clicked || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return)))
                    onFinish(state == State.Won, 0);
                break;
        }
    }

    void Enter(State s) { state = s; stateTime = 0; }

    void UpdateAim(float dt)
    {
        Vector2 toMouse = Game.I.Mouse - Cue.p;
        if (Game.I.MouseMoved && toMouse.sqrMagnitude > 4) aimAngle = Mathf.Atan2(toMouse.y, toMouse.x);
        float fine = Input.GetKey(KeyCode.LeftShift) ? 0.15f : 0.9f;
        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A)) aimAngle -= fine * dt;
        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) aimAngle += fine * dt;
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W)) spin = Mathf.Clamp(spin + 0.5f, -1, 1);
        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S)) spin = Mathf.Clamp(spin - 0.5f, -1, 1);
        for (int k = 0; k < MaxInventory; k++)
            if (Input.GetKeyDown(KeyCode.Alpha1 + k)) UsePower(k);

        if (Game.I.Clicked && Game.I.Mouse.x < 38)
            for (int k = 0; k < inventory.Count; k++)
                if (Mathf.Abs(Game.I.Mouse.y - (90 + k * 20)) < 9) { UsePower(k); return; }
        if (state == State.Rolling) return; // buzinaço já disparou

        shotClock -= dt;
        if (shotClock <= 0)
        {
            Foul("TEMPO ESGOTADO!");
            return;
        }

        bool pressStart = (Game.I.Clicked && Game.I.Mouse.x >= 38) || Input.GetKeyDown(KeyCode.Space);
        bool held = Input.GetMouseButton(0) || Input.GetKey(KeyCode.Space);

        if (state == State.Aim && pressStart) { Enter(State.Charging); chargeTime = 0; }
        if (state == State.Charging)
        {
            if (Input.GetMouseButtonDown(1)) { Enter(State.Aim); power = 0; return; }
            chargeTime += dt;
            power = Mathf.PingPong(chargeTime * 1.1f * Cues.Equipped.powerSpeed, 1f);
            if (!held) Shoot();
        }
    }

    void UpdateBallInHand()
    {
        var m = Game.I.Mouse;
        Cue.p = new Vector2(Mathf.Clamp(m.x, L + Cue.r, R - Cue.r), Mathf.Clamp(m.y, T + Cue.r, B - Cue.r));
        if (Game.I.Clicked && CueSpotFree(Cue.p))
        {
            Game.I.Sfx.Play(Game.I.Sfx.blip);
            shotClock = ShotClockMax;
            Enter(State.Aim);
        }
    }

    bool CueSpotFree(Vector2 p)
    {
        foreach (var b in balls)
            if (b.n != 0 && b.on && (b.p - p).sqrMagnitude < (b.r + Cue.r + 0.5f) * (b.r + Cue.r + 0.5f)) return false;
        foreach (var pk in pockets) if ((pk - p).sqrMagnitude < 14 * 14) return false;
        return true;
    }

    void UsePower(int slot)
    {
        if (slot >= inventory.Count || state == State.Rolling) return;
        int type = inventory[slot];
        inventory.RemoveAt(slot);
        Game.I.Sfx.Play(Game.I.Sfx.power);
        switch (type)
        {
            case 0: pwMira = true; break;
            case 1: pwPastel = true; break;
            case 2: pwCacapa = true; break;
            case 3: pwGorda = true; Cue.r = 6.5f; PushCueOutOfBalls(); break;
            case 4: pwBandeira = true; break;
            case 5: Buzinaco(); break;
        }
        ShowBanner(Art.PowerNames[type] + "!", Pal.Cyan);
    }

    /// <summary>Empurra as bolas do jogador para a caçapa mais próxima. Vale como tacada.</summary>
    void Buzinaco()
    {
        BeginShot();
        buzinaShot = true;
        foreach (var b in balls)
        {
            if (!b.on || b.n == 0 || b.n == 8) continue;
            if (playerGroup != Open && GroupOf(b.n) != playerGroup) continue;
            Vector2 best = pockets[0];
            foreach (var pk in pockets) if ((pk - b.p).sqrMagnitude < (best - b.p).sqrMagnitude) best = pk;
            b.v = (best - b.p).normalized * 55f;
        }
        Enter(State.Rolling);
    }

    void BeginShot()
    {
        firstHit = 0;
        buzinaShot = false;
        pottedThisShot.Clear();
        groupAtShot = ShooterGroup;
        ownLeftAtShot = groupAtShot == Open ? -1 : Remaining(groupAtShot);
    }

    void Shoot()
    {
        BeginShot();
        float speed = (50 + power * power * 420) * (playerTurn ? Cues.Equipped.powerMul * ability.powerMul : 1f);
        shotDir = new Vector2(Mathf.Cos(aimAngle), Mathf.Sin(aimAngle));
        Cue.v = shotDir * speed;
        Game.I.Sfx.Play(Game.I.Sfx.cue, 0.4f + power);
        power = 0;
        Enter(State.Rolling);
    }

    /// <summary>Tacada direta usada pelo autoteste.</summary>
    public void DebugShoot(float angle, float strength)
    {
        state = State.Aim; aimAngle = angle; power = strength; Shoot();
    }

    /// <summary>Autoteste: só a 8 na mesa, jogador mira direto para a caçapa.</summary>
    public void DebugEightShot()
    {
        playerTurn = true; playerGroup = Solids;
        for (int n = 1; n < 16; n++) balls[n].on = n == 8;
        balls[8].p = new Vector2(240, 70); balls[8].v = Vector2.zero;
        Cue.on = true; Cue.p = new Vector2(200, 110); Cue.v = Vector2.zero;
        var dir = (new Vector2(R, T) - balls[8].p).normalized;
        var ghost = balls[8].p - dir * BaseRadius * 2;
        var aim = ghost - Cue.p;
        DebugShoot(Mathf.Atan2(aim.y, aim.x), 0.55f);
    }

    public void DebugBark(bool player) { playerTurn = player; BarkFor(false, true, false); playerTurn = true; }

    /// <summary>Passa a vez para a CPU (autoteste).</summary>
    public void DebugCpuTurn() { playerTurn = false; StartCpuTurn(false); }

    // ---------------- CPU ----------------

    void StartCpuTurn(bool ballInHand)
    {
        if (ballInHand) PlaceCueForCpu();
        var plan = PlanShot(Cue.p, CpuGroup);
        cpuStartAngle = aimAngle;
        cpuTargetAngle = plan.angle + Random.Range(-stage.cpuError, stage.cpuError) * ability.cpuErrorMul;
        cpuPower = plan.power;
        spin = 0;
        Enter(State.CpuThink);
    }

    void UpdateCpu(float dt)
    {
        const float think = 0.7f, turn = 0.8f;
        if (stateTime < think) return;
        if (stateTime < think + turn)
        {
            float k = Mathf.SmoothStep(0, 1, (stateTime - think) / turn);
            aimAngle = Mathf.LerpAngle(cpuStartAngle * Mathf.Rad2Deg, cpuTargetAngle * Mathf.Rad2Deg, k) * Mathf.Deg2Rad;
            return;
        }
        aimAngle = cpuTargetAngle;
        power = Mathf.MoveTowards(power, cpuPower, dt * 1.2f);
        if (power >= cpuPower) Shoot();
    }

    struct Plan { public float angle, power, score; }

    Plan PlanShot(Vector2 from, int group)
    {
        var best = new Plan { score = float.MinValue };
        float r2 = BaseRadius * 2;
        foreach (var b in balls)
        {
            if (!b.on || !IsLegalTarget(b.n, group)) continue;
            foreach (var pk in pockets)
            {
                Vector2 toPocket = pk - b.p;
                float distBP = toPocket.magnitude;
                Vector2 dirBP = toPocket / distBP;
                Vector2 ghost = b.p - dirBP * r2;
                Vector2 toGhost = ghost - from;
                float distCG = toGhost.magnitude;
                if (distCG < 1f) continue;
                float cut = Vector2.Dot(toGhost / distCG, dirBP);
                if (cut < 0.3f) continue;
                if (!PathClear(from, ghost, b) || !PathClear(b.p, pk, b)) continue;
                if (ghost.x < L + 3 || ghost.x > R - 3 || ghost.y < T + 3 || ghost.y > B - 3) continue;
                float score = cut * 2f - (distCG + distBP) / 260f;
                if (score > best.score)
                    best = new Plan
                    {
                        score = score,
                        angle = Mathf.Atan2(toGhost.y, toGhost.x),
                        power = Mathf.Clamp(0.35f + (distCG + distBP / Mathf.Max(cut, 0.4f)) / 330f, 0.4f, 0.95f)
                    };
            }
        }
        if (best.score > float.MinValue) return best;

        // sem caçapa limpa: bate direto na bola legal mais perto
        Ball target = null;
        foreach (var b in balls)
            if (b.on && IsLegalTarget(b.n, group) && (target == null || (b.p - from).sqrMagnitude < (target.p - from).sqrMagnitude)) target = b;
        if (target == null) return new Plan { angle = 0, power = 0.5f, score = -999 };
        var d = target.p - from;
        return new Plan { angle = Mathf.Atan2(d.y, d.x), power = 0.65f, score = -999 };
    }

    bool PathClear(Vector2 a, Vector2 b, Ball ignore)
    {
        Vector2 ab = b - a;
        float len2 = ab.sqrMagnitude;
        foreach (var o in balls)
        {
            if (!o.on || o == Cue || o == ignore) continue;
            float tt = len2 < 0.001f ? 0 : Mathf.Clamp01(Vector2.Dot(o.p - a, ab) / len2);
            if ((a + ab * tt - o.p).sqrMagnitude < (BaseRadius * 2) * (BaseRadius * 2)) return false;
        }
        return true;
    }

    void PlaceCueForCpu()
    {
        Cue.on = true; Cue.v = Vector2.zero; Cue.r = BaseRadius;
        Vector2 bestPos = new Vector2(105, 98);
        float bestScore = float.MinValue;
        for (int i = 0; i < 40; i++)
        {
            var p = new Vector2(Random.Range(L + 8, R - 8), Random.Range(T + 8, B - 8));
            if (!CueSpotFree(p)) continue;
            float s = PlanShot(p, CpuGroup).score;
            if (s > bestScore) { bestScore = s; bestPos = p; }
        }
        Cue.p = bestPos;
        PushCueOutOfBalls();
    }

    // ---------------- Física ----------------

    float PocketRadius(int i) => (i == 1 || i == 4 ? SidePocket : CornerPocket) * (pwCacapa && playerTurn ? 1.7f : 1f) * (playerTurn ? ability.pocketMul : 1f);

    void Simulate(float dt)
    {
        float h = dt / Substeps;
        for (int s = 0; s < Substeps; s++)
        {
            foreach (var b in balls)
            {
                if (!b.on) continue;
                float sp = b.v.magnitude;
                if (sp <= 0) continue;
                float ns = Mathf.Max(0, sp - (55f + sp * 0.35f) * h);
                b.v = ns < 2f ? Vector2.zero : b.v * (ns / sp);
                b.p += b.v * h;
            }

            for (int i = 0; i < balls.Length; i++)
            {
                var a = balls[i];
                if (!a.on) continue;
                for (int j = i + 1; j < balls.Length; j++)
                {
                    var b = balls[j];
                    if (b.on) Collide(a, b);
                }
            }

            foreach (var b in balls)
            {
                if (!b.on) continue;
                if (TryPocket(b)) continue;
                Cushion(b);
            }

            if (playerTurn && Cue.on)
                for (int k = tokens.Count - 1; k >= 0; k--)
                    if ((tokens[k].p - Cue.p).sqrMagnitude < (Cue.r + 4) * (Cue.r + 4)) Collect(k);
        }
    }

    void Collide(Ball a, Ball b)
    {
        Vector2 d = b.p - a.p;
        float min = a.r + b.r;
        float dist2 = d.sqrMagnitude;
        if (dist2 >= min * min || dist2 < 0.0001f) return;
        float dist = Mathf.Sqrt(dist2);
        Vector2 n = d / dist;
        float overlap = (min - dist) * 0.5f;
        a.p -= n * overlap; b.p += n * overlap;
        float rel = Vector2.Dot(a.v - b.v, n);
        if (rel <= 0) return;
        float j = rel * (1 + 0.94f) * 0.5f;
        a.v -= n * j; b.v += n * j;
        Game.I.Sfx.Play(Game.I.Sfx.clack, Mathf.Clamp01(rel / 200f));

        if ((a.n == 8 || b.n == 8) && groupAtShot != Open && ownLeftAtShot == 0 && !eightCam)
        {
            eightCam = true; eightHold = 1.2f;
            Game.I.Music.SetMood(0.2f, false);
        }

        if ((a.n == 0 || b.n == 0) && firstHit == 0)
        {
            firstHit = a.n == 0 ? b.n : a.n;
            Cue.v += shotDir * (spin * rel * 0.55f * (playerTurn ? Cues.Equipped.spinMul * ability.spinMul : 1f)); // seguida ou puxada
        }
    }

    bool TryPocket(Ball b)
    {
        for (int i = 0; i < pockets.Length; i++)
        {
            float pr = PocketRadius(i);
            if ((b.p - pockets[i]).sqrMagnitude < pr * pr)
            {
                b.on = false;
                b.v = Vector2.zero;
                b.p = pockets[i];
                Game.I.Sfx.Play(Game.I.Sfx.pocket);
                if (b.n != 0) pottedThisShot.Add(b.n);
                return true;
            }
        }
        return false;
    }

    void Cushion(Ball b)
    {
        const float bounce = 0.78f;
        bool hit = false;
        if (b.p.x < L + b.r) { b.p.x = L + b.r; b.v.x = -b.v.x * bounce; hit = true; }
        if (b.p.x > R - b.r) { b.p.x = R - b.r; b.v.x = -b.v.x * bounce; hit = true; }
        if (b.p.y < T + b.r) { b.p.y = T + b.r; b.v.y = -b.v.y * bounce; hit = true; }
        if (b.p.y > B - b.r) { b.p.y = B - b.r; b.v.y = -b.v.y * bounce; hit = true; }
        if (hit && b.v.sqrMagnitude > 400) Game.I.Sfx.Play(Game.I.Sfx.cushion, Mathf.Clamp01(b.v.magnitude / 250f));
    }

    bool AllStopped()
    {
        foreach (var b in balls) if (b.on && b.v.sqrMagnitude > 0) return false;
        return true;
    }

    // ---------------- Regras ----------------

    string ShooterName => playerTurn ? "VOCE" : stage.rival.name;

    void Resolve()
    {
        string foul = null;
        if (!Cue.on) foul = "BRANCA NA CACAPA!";
        else if (firstHit == 0 && !buzinaShot) foul = "NAO ACERTOU NENHUMA!";
        else if (firstHit != 0 && !isBreak && !IsLegalAtShot(firstHit)) foul = "TOCOU NA BOLA ERRADA!";

        // bola 8
        if (pottedThisShot.Contains(8))
        {
            bool legal = foul == null && groupAtShot != Open && ownLeftAtShot == 0;
            endReason = legal ? ShooterName + " MATOU A 8!" : (foul != null ? "A 8 CAIU COM FALTA!" : "A 8 CAIU ANTES DA HORA!");
            Finish(playerTurn == legal);
            return;
        }

        // primeira bola encaçapada define os grupos
        if (playerGroup == Open && foul == null)
            foreach (int n in pottedThisShot)
            {
                playerGroup = playerTurn ? GroupOf(n) : 3 - GroupOf(n);
                ShowBanner((playerTurn ? "VOCE: " : stage.rival.name + ": ") + GroupName(GroupOf(n)), Pal.Yellow);
                break;
            }

        int group = ShooterGroup;
        int ownPotted = 0;
        foreach (int n in pottedThisShot) if (group == Open || GroupOf(n) == group) ownPotted++;
        foreach (int n in pottedThisShot) AddPopup("BOLA " + n, n < 8 ? Pal.White : Pal.Yellow, null);

        bool keepTurn = foul == null && ownPotted > 0;
        if (foul == null && !keepTurn && playerTurn && pwBandeira) { keepTurn = true; ShowBanner("BANDEIRA 2: JOGA DE NOVO!", Pal.Cyan); }
        if (pwPastel && playerTurn && ownPotted > 0 && Remaining(group) > 0) RemoveOneOwnBall(group);

        if (foul != null) { ShowBanner(foul, Pal.Red); Game.I.Sfx.Play(Game.I.Sfx.miss); }
        BarkFor(foul != null, ownPotted > 0 && foul == null, isBreak);

        pwMira = pwPastel = pwCacapa = pwBandeira = false;
        if (pwGorda) { pwGorda = false; Cue.r = BaseRadius; }
        isBreak = false;
        buzinaShot = false;
        spin = 0;
        shotClock = ShotClockMax;

        if (keepTurn && ownPotted > 0) AddPopup("CONTINUA!", Pal.Lime, null);
        if (!keepTurn) playerTurn = !playerTurn;

        if (tokens.Count < 2 && Random.value < 0.35f) SpawnToken();
        bool ballInHand = foul != null;
        if (ballInHand && !playerTurn && ability.forgiveFoul && !foulForgiven)
        {
            foulForgiven = true; ballInHand = false; // a falta foi do jogador: o rival joga sem bola na mão
            ShowBanner(ability.name + ": FALTA PERDOADA!", Pal.Cyan);
        }
        if (BatmanCrash()) return;
        NextTurn(ballInHand, !keepTurn);
    }

    /// <summary>Na final contra o Coringa, quando só falta a 8 para alguém, o Batman encerra a partida.</summary>
    bool BatmanCrash()
    {
        if (!stage.batmanCrash || playerGroup == Open) return false;
        if (Remaining(playerGroup) > 0 && Remaining(CpuGroup) > 0) return false;
        endReason = "O BATMAN INVADIU A MESA!";
        ShowBanner("O BATMAN INVADIU A MESA!", Pal.Yellow);
        Game.I.Sfx.Play(Game.I.Sfx.win);
        Enter(State.Won);
        return true;
    }

    public void DebugBatman()
    {
        playerGroup = Solids;
        for (int n = 1; n < 8; n++) balls[n].on = false;
        BatmanCrash();
    }

    /// <summary>Pastel Turbo: além da bola encaçapada, some mais uma do próprio grupo.</summary>
    void RemoveOneOwnBall(int group)
    {
        for (int n = 1; n < 16; n++)
            if (balls[n].on && GroupOf(n) == group)
            {
                balls[n].on = false;
                AddPopup("PASTEL! BOLA " + n, Pal.Gold, balls[n].p);
                return;
            }
    }

    bool IsLegalAtShot(int n)
    {
        if (groupAtShot == Open) return n != 8;
        if (ownLeftAtShot == 0) return n == 8;
        return GroupOf(n) == groupAtShot;
    }

    void Foul(string why)
    {
        ShowBanner(why, Pal.Red);
        Game.I.Sfx.Play(Game.I.Sfx.miss);
        power = 0;
        playerTurn = !playerTurn;
        shotClock = ShotClockMax;
        NextTurn(true, true);
    }

    void NextTurn(bool ballInHand, bool switched)
    {
        if (!Cue.on) { Cue.on = true; Cue.v = Vector2.zero; Cue.p = new Vector2(105, 98); PushCueOutOfBalls(); }
        if (switched && bannerTime < 0.3f) ShowBanner(playerTurn ? "SUA VEZ" : "VEZ DO " + stage.rival.name, playerTurn ? Pal.Lime : Pal.Orange);
        if (playerTurn) Enter(ballInHand ? State.BallInHand : State.Aim);
        else StartCpuTurn(ballInHand);
    }

    void Finish(bool playerWon)
    {
        Game.I.Sfx.Play(playerWon ? Game.I.Sfx.win : Game.I.Sfx.lose);
        Enter(playerWon ? State.Won : State.Lost);
    }

    void PushCueOutOfBalls()
    {
        for (int tries = 0; tries < 60; tries++)
        {
            if (CueSpotFree(Cue.p)) return;
            Cue.p = new Vector2(Random.Range(L + 10, L + 60), Random.Range(T + 10, B - 10));
        }
    }

    void SpawnToken()
    {
        for (int tries = 0; tries < 30; tries++)
        {
            var p = new Vector2(Random.Range(L + 14, R - 14), Random.Range(T + 12, B - 12));
            bool ok = true;
            foreach (var b in balls) if (b.on && (b.p - p).sqrMagnitude < 144) ok = false;
            foreach (var tk in tokens) if ((tk.p - p).sqrMagnitude < 400) ok = false;
            if (!ok) continue;
            tokens.Add(new Token { p = p, type = Random.Range(0, 6) });
            return;
        }
    }

    void Collect(int k)
    {
        var tk = tokens[k];
        tokens.RemoveAt(k);
        Game.I.Sfx.Play(Game.I.Sfx.power);
        if (inventory.Count < MaxInventory) inventory.Add(tk.type);
        AddPopup(Art.PowerShort[tk.type] + "!", Pal.Cyan, tk.p);
    }

    void AddPopup(string text, Color32 col, Vector2? at)
    {
        popups.Add(new Popup { text = text, color = col, life = 1.3f, p = at ?? Cue.p + new Vector2(0, -8 - popups.Count * 7) });
    }

    void ShowBanner(string text, Color32 col) { banner = text; bannerTime = 1.4f; bannerColor = col; }

    // ---------------- Câmera lenta da bola 8 ----------------

    void UpdateEightCam(float dt)
    {
        if (!eightCam) return;
        timeScale = Mathf.MoveTowards(timeScale, 0.22f, dt * 3f);
        zoom = Mathf.MoveTowards(zoom, 2.2f, dt * 3f);
        zoomCenter = Vector2.Lerp(zoomCenter, balls[8].p, 1f - Mathf.Exp(-dt * 6f));
    }

    void EndEightCam()
    {
        if (!eightCam) return;
        eightCam = false; timeScale = 1f; zoom = 1f;
        Game.I.Music.SetMood(0.65f, false);
    }

    // ---------------- Falas durante a partida ----------------

    static readonly string[] AcostinhoPot =
    {
        "Bandeirada! Taximetro rodando!", "Isso e que e corrida certeira!", "Caiu que nem passageiro em dia de chuva!",
        "Taxista, empresario, visionario... e craque!", "Anota ai, Bebela: mais uma!"
    };
    static readonly string[] AcostinhoOnCpuMiss =
    {
        "Ih, deu bandeira dois pra voce!", "Errou! O taxista agradece.", "Essa foi de marcha a re, hein!", "Pegou o caminho mais longo, foi?"
    };
    static readonly string[] AcostinhoMiss = { "Foi o buraco da rua, juro!", "A mesa ta torta, isso e sabotagem!", "Calma, calma. Tava so aquecendo." };

    static string[] RivalBrag(Face f)
    {
        if (f == Cast.Tucao) return new[] { "Viu? Aprendi no fliperama!", "Toma, cunhado!", "Nem levantei do sofa pra essa." };
        if (f == Cast.Lineuzinho) return new[] { "Calculado. Conforme a norma.", "Angulo de 42 graus. Exato.", "Dentro das especificacoes." };
        if (f == Cast.Caco) return new[] { "Elegancia e isso, taxista.", "Ate na sinuca eu sou chique.", "Tacada de primeira classe!" };
        if (f == Cast.Mordecai) return new[] { "Toca aqui, Rigby! Essa foi limpa!", "Isso sim e tacada de parque!", "Rigby, viu isso? Nem olhei!" };
        if (f == Cast.Raimundo) return new[] { "Matematica pura, aluno!", "Isso vale nota dez!", "Geometria na veia!" };
        return new[] { "Rei da cacapa, falei!", "Kombi nao perde, so demora.", "Vai pro acostamento, taxista!" };
    }

    static string[] RivalTaunt(Face f)
    {
        if (f == Cast.Tucao) return new[] { "Errou feio, hein, cunhado!", "Essa nem eu errava!", "Quer que eu te empreste o taco?" };
        if (f == Cast.Lineuzinho) return new[] { "Tacada fora das especificacoes.", "Vou anotar isso no relatorio.", "Infracao grave, Acostinho." };
        if (f == Cast.Caco) return new[] { "Que tacada mais popular!", "Errou? Tipico de quem anda de onibus.", "Que coisa mais suburbio!" };
        if (f == Cast.Mordecai) return new[] { "Rigby ta rindo de voce, cara.", "Errou! Nem o Rigby erra essa!", "Taxista, isso foi muito fraco." };
        if (f == Cast.Raimundo) return new[] { "Zero! Vai pra recuperacao!", "Nao estudou, ne, aluno?", "Errado! Senta la no fundo!" };
        return new[] { "Volta pro ponto de taxi!", "Erro de principiante!", "Ta com o freio de mao puxado?" };
    }

    static string Pick(string[] arr) => arr[Random.Range(0, arr.Length)];

    void Bark(Face who, string text) { barkWho = who; barkText = text; barkTime = 2.8f; }

    /// <summary>Escolhe quem fala de acordo com o resultado da tacada.</summary>
    void BarkFor(bool foul, bool ownPotted, bool breakShot)
    {
        var rival = stage.rival;
        int group = ShooterGroup;
        bool onEight = group != Open && Remaining(group) == 0;
        if (playerTurn)
        {
            if (foul) Bark(rival, "Falta! Bola na mao pra mim, " + (rival == Cast.Tucao ? "cunhado!" : "taxista!"));
            else if (ownPotted && onEight) Bark(me, "Agora e a oito. Segura, Dona Nene!");
            else if (ownPotted) Bark(me, breakShot ? "Saida de campeao! Taxista sabe largar!" : Pick(AcostinhoPot));
            else if (Random.value < 0.7f) Bark(rival, Pick(RivalTaunt(rival)));
            else Bark(me, Pick(AcostinhoMiss));
        }
        else
        {
            if (foul) Bark(me, "Falta! Me da essa branca aqui!");
            else if (ownPotted && onEight) Bark(rival, "Agora e a oito. Ja era, taxista!");
            else if (ownPotted) Bark(rival, Pick(RivalBrag(rival)));
            else Bark(me, Pick(AcostinhoOnCpuMiss));
        }
    }

    void DrawBark(PixelCanvas c)
    {
        if (barkTime <= 0 || barkText == null) return;
        bool left = barkWho == me;
        string name = barkWho.name.ToUpperInvariant() + ":";
        string text = PixelCanvas.Clean(barkText);
        int w = Mathf.Min(236, PixelCanvas.TextWidth(PixelCanvas.Clean(name)) + PixelCanvas.TextWidth(text) + 18);
        int x = left ? 42 : 278 - w;
        c.Box(x, 29, w, 13, Pal.A(Pal.Black, 220), left ? Pal.Lime : Pal.Orange);
        // rabinho do balão apontando para o retrato
        if (left) { c.Rect(x - 3, 34, 3, 2, Pal.Lime); } else { c.Rect(x + w, 34, 3, 2, Pal.Orange); }
        int nx = c.Text(name, x + 5, 33, left ? Pal.Lime : Pal.Orange);
        int maxChars = (w - nx - 14) / 4;
        c.Text(text.Length > maxChars ? text.Substring(0, maxChars) : text, x + nx + 9, 33, Pal.White);
    }

    // ---------------- Desenho ----------------

    public void Draw(PixelCanvas c)
    {
        if (background == null)
        {
            if (Art.World == 3) VegasArt.Batcave(c, 0);
            else if (Art.World == 2) VegasArt.CasinoRoom(c, 0);
            else Art.BarRoom(c, 0, false);
            Art.Table(c, L, T, R, B, CornerPocket);
            background = c.Snapshot();
        }
        c.Restore(background);

        for (int i = 0; i < pockets.Length; i++) Art.Pocket(c, pockets[i].x, pockets[i].y, PocketRadius(i) - 1.5f);

        foreach (var tk in tokens)
        {
            int bob = Mathf.RoundToInt(Mathf.Sin(tk.age * 5));
            if (((int)(tk.age * 4)) % 2 == 0) c.Ring(tk.p.x, tk.p.y + bob, 6.5f, Pal.A(Pal.Yellow, 180));
            Art.PowerIcon(c, tk.type, (int)tk.p.x, (int)tk.p.y + bob, t);
        }

        foreach (var b in balls)
            if (b.on && b.n != 0) Art.Ball(c, b.p.x, b.p.y, b.r, b.n);

        if (state == State.BallInHand)
        {
            bool ok = CueSpotFree(Cue.p);
            Art.Ball(c, Cue.p.x, Cue.p.y, Cue.r, 0);
            c.Ring(Cue.p.x, Cue.p.y, Cue.r + 2, ok ? Pal.Lime : Pal.Red);
            c.TextCenter("BOLA NA MAO: CLIQUE PARA POSICIONAR", 160, 160, Pal.Yellow, 1);
        }
        else if (Cue.on) Art.Ball(c, Cue.p.x, Cue.p.y, Cue.r, 0);

        if (state == State.Aim || state == State.Charging || (state == State.CpuThink && stateTime > 0.7f)) DrawAim(c);

        if (zoom > 1.01f)
        {
            c.Zoom(zoomCenter, zoom);
            int bar = (int)(22 * Mathf.Clamp01((zoom - 1f) / 1.2f));
            c.Rect(0, 0, 320, bar, Pal.Black); c.Rect(0, 180 - bar, 320, bar, Pal.Black);
            if (bar > 14) c.TextCenter("BOLA 8...", 160, 186 - bar, Pal.Gold, 1);
            return;
        }

        DrawHud(c);
        DrawBark(c);

        foreach (var p in popups) c.TextCenter(p.text, (int)p.p.x, (int)p.p.y, p.color, 1);

        if (bannerTime > 0 && banner != null)
        {
            int bw = PixelCanvas.TextWidth(PixelCanvas.Clean(banner), 2) + 16;
            c.Box(160 - bw / 2, 86, bw, 20, Pal.A(Pal.Black, 200), bannerColor);
            c.TextCenter(banner, 160, 91, bannerColor, 2);
        }

        if (state == State.Intro)
        {
            c.Box(70, 66, 180, 48, Pal.Navy, Pal.Yellow);
            c.TextCenter(stage.title, 160, 73, Pal.Yellow, 2);
            c.TextCenter("BOLA 8 - VALENDO R$ " + stage.prize, 160, 92, Pal.White, 1);
            c.TextCenter("VOCE SAI JOGANDO", 160, 102, Pal.Lime, 1);
        }
        if (state == State.Won || state == State.Lost) DrawResult(c);
    }

    void DrawAim(PixelCanvas c)
    {
        bool cpu = state == State.CpuThink;
        var dir = new Vector2(Mathf.Cos(aimAngle), Mathf.Sin(aimAngle));
        int dashOffset = (int)(t * 10);
        Vector2 from = Cue.p;
        bool mira = pwMira && !cpu;
        float maxLen = cpu ? 40 : mira ? 600 : 120 + Cues.Equipped.aimBonus + ability.aimBonus;
        int bounces = mira ? 3 : 0;
        for (int k = 0; k <= bounces && maxLen > 0; k++)
        {
            var hit = CastRay(from, dir, maxLen, k == 0 ? Cue : null);
            c.Line(from.x, from.y, hit.end.x, hit.end.y, mira ? Pal.Cyan : Pal.A(Pal.White, cpu ? (byte)90 : (byte)200), 2, -dashOffset);
            if (hit.ball != null && !cpu)
            {
                c.Ring(hit.end.x, hit.end.y, Cue.r, IsLegalTarget(hit.ball.n, playerGroup) ? Pal.White : Pal.Red);
                var n = (hit.ball.p - hit.end).normalized;
                c.Line(hit.ball.p.x, hit.ball.p.y, hit.ball.p.x + n.x * 18, hit.ball.p.y + n.y * 18, Pal.Yellow);
                break;
            }
            maxLen -= (hit.end - from).magnitude;
            from = hit.end;
            if (hit.wallX) dir.x = -dir.x; else dir.y = -dir.y;
        }
        dir = new Vector2(Mathf.Cos(aimAngle), Mathf.Sin(aimAngle));

        float pull = 6 + power * 16;
        var s0 = Cue.p - dir * (Cue.r + pull);
        var s1 = Cue.p - dir * (Cue.r + pull + 70);
        c.Line(s0.x + 1, s0.y + 1, s1.x + 1, s1.y + 1, Pal.A(Pal.Black, 100));
        var cueInfo = cpu ? (stage.rival == Cast.Vader ? Cues.All[Cues.Sabre] : Cues.All[0]) : Cues.Equipped;
        bool sabre = cueInfo == Cues.All[Cues.Sabre];
        if (sabre) { var nrm = new Vector2(-dir.y, dir.x); for (int g = -1; g <= 1; g += 2) c.Line(s0.x + nrm.x * g, s0.y + nrm.y * g, mid0(s0, s1).x + nrm.x * g, mid0(s0, s1).y + nrm.y * g, new Color32(255, 40, 40, 110)); }
        c.Line(s0.x, s0.y, s1.x, s1.y, cpu && !sabre ? Pal.Wood : cueInfo.shaft);
        if (sabre) c.Line(s0.x, s0.y, mid0(s0, s1).x, mid0(s0, s1).y, new Color32(255, 220, 220, 255));
        var mid = Cue.p - dir * (Cue.r + pull + 45);
        c.Line(mid.x, mid.y, s1.x, s1.y, cueInfo.butt);
        c.Line(s0.x, s0.y, s0.x - dir.x * 2, s0.y - dir.y * 2, cueInfo.tip);
    }

    static Vector2 mid0(Vector2 a, Vector2 b) => Vector2.Lerp(a, b, 0.62f);

    struct RayHit { public Vector2 end; public Ball ball; public bool wallX; }

    RayHit CastRay(Vector2 o, Vector2 d, float maxLen, Ball ignore)
    {
        float best = maxLen;
        Ball hitBall = null;
        foreach (var b in balls)
        {
            if (!b.on || b == Cue || b == ignore) continue;
            float rr = b.r + Cue.r;
            Vector2 oc = o - b.p;
            float bq = Vector2.Dot(oc, d);
            float cq = oc.sqrMagnitude - rr * rr;
            float disc = bq * bq - cq;
            if (disc < 0) continue;
            float tt = -bq - Mathf.Sqrt(disc);
            if (tt > 0.01f && tt < best) { best = tt; hitBall = b; }
        }
        float r = Cue.r;
        float tx = d.x > 0 ? (R - r - o.x) / d.x : d.x < 0 ? (L + r - o.x) / d.x : float.MaxValue;
        float ty = d.y > 0 ? (B - r - o.y) / d.y : d.y < 0 ? (T + r - o.y) / d.y : float.MaxValue;
        float tw = Mathf.Min(tx, ty);
        if (tw < best) return new RayHit { end = o + d * Mathf.Max(0, tw), wallX = tx < ty };
        return new RayHit { end = o + d * best, ball = hitBall };
    }

    void DrawGroupRow(PixelCanvas c, int group, int x, int dir)
    {
        if (group == Open) { c.Text("?", x, 16, Pal.Gray); return; }
        int k = 0;
        for (int n = 1; n < 16; n++)
        {
            if (GroupOf(n) != group) continue;
            int bx = x + dir * k * 9;
            if (balls[n].on) Art.Ball(c, bx, 19, 3.6f, n); else c.Ring(bx, 19, 3, Pal.DarkGray);
            k++;
        }
        if (Remaining(group) == 0) Art.Ball(c, x + dir * 7 * 9, 19, 3.6f, 8);
    }

    void DrawHud(PixelCanvas c)
    {
        c.Rect(0, 0, 320, 26, Pal.A(Pal.Black, 220));
        c.Rect(0, 26, 320, 1, Pal.Yellow);

        c.Text("VOCE: " + GroupName(playerGroup), 4, 4, playerTurn ? Pal.Lime : Pal.White, 1, true);
        DrawGroupRow(c, playerGroup, 8, 1);
        string rival = stage.rival.name + ": " + GroupName(CpuGroup);
        c.Text(rival, 316 - PixelCanvas.TextWidth(PixelCanvas.Clean(rival)), 4, playerTurn ? Pal.White : Pal.Orange, 1, true);
        DrawGroupRow(c, CpuGroup, 312, -1);

        c.TextCenter(stageIndex >= 0 ? "FASE " + (stageIndex + 1) + "/" + Game.Stages.Length : stage.title, 160, 3, Pal.Yellow, 1);
        bool blink = (int)(t * 3) % 2 == 0;
        c.TextCenter(playerTurn ? "SUA VEZ" : "VEZ DA CPU", 160, 12, playerTurn ? Pal.Lime : (blink ? Pal.Orange : Pal.Yellow), 2);

        if (playerTurn && (state == State.Aim || state == State.Charging))
        {
            float frac = Mathf.Clamp01(shotClock / ShotClockMax);
            c.Rect((int)L, 170, (int)((R - L) * frac), 3, frac < 0.3f ? Pal.Red : Pal.Lime);
            c.Text(Mathf.CeilToInt(shotClock).ToString(), (int)R + 4, 168, frac < 0.3f ? Pal.Red : Pal.White, 1, true);
        }

        // painel esquerdo: Acostinho e poderes
        c.Rect(0, 27, 38, 153, Pal.A(Pal.Black, 170));
        if (playerTurn) c.Frame(1, 28, 36, 44, Pal.Lime);
        Art.Portrait(c, me, 3, 30, 2, barkTime > 0 && barkWho == me && (int)(t * 8) % 2 == 0, Mathf.Repeat(t, 3.3f) < 0.12f);
        c.Text("PODER", 4, 74, Pal.Cyan, 1, true);
        for (int k = 0; k < MaxInventory; k++)
        {
            int sy = 90 + k * 20;
            c.Box(2, sy - 9, 34, 18, Pal.Navy, k < inventory.Count ? Pal.Cyan : Pal.DarkGray);
            c.Text((k + 1).ToString(), 5, sy - 6, Pal.Gray);
            if (k < inventory.Count)
            {
                Art.PowerIcon(c, inventory[k], 25, sy, t);
                c.Text(Art.PowerShort[inventory[k]].Substring(0, 3), 4, sy + 1, Pal.White);
            }
        }
        int ay = 150;
        string active = (pwMira ? "M " : "") + (pwPastel ? "P " : "") + (pwCacapa ? "C " : "") + (pwGorda ? "G " : "") + (pwBandeira ? "B" : "");
        if (active.Length > 0) c.Text(active, 4, ay - 8, Pal.Lime);
        c.Text("EFEITO", 4, ay, Pal.Gray);
        c.Circle(19, ay + 16, 8, Pal.White);
        c.Ring(19, ay + 16, 8.4f, Pal.DarkGray);
        c.Circle(19, ay + 16 - spin * 5, 2, Pal.Red);

        // painel direito: rival e força
        c.Rect(282, 27, 38, 153, Pal.A(Pal.Black, 170));
        if (!playerTurn) c.Frame(283, 28, 36, 44, Pal.Orange);
        bool rivalTalk = barkTime > 0 && barkWho == stage.rival && (int)(t * 8) % 2 == 0;
        Art.Portrait(c, stage.rival, 285, 30, 2, rivalTalk, Mathf.Repeat(t + 1, 2.7f) < 0.12f, true);
        c.Text("FORCA", 289, 74, Pal.Orange, 1, true);
        c.Frame(293, 82, 16, 84, Pal.White);
        int fill = (int)(power * 82);
        for (int k = 0; k < fill; k++) c.Rect(294, 165 - k, 14, 1, Color32.Lerp(Pal.Lime, Pal.Red, k / 82f));
    }

    void DrawResult(PixelCanvas c)
    {
        bool won = state == State.Won;
        c.Darken(0, 0, 320, 180, 140);
        c.Box(50, 50, 220, 80, won ? Pal.Navy : Pal.Maroon, won ? Pal.Gold : Pal.Red);
        c.TextCenter(won ? "VOCE VENCEU!" : stage.rival.name + " VENCEU", 160, 58, won ? Pal.Gold : Pal.White, 2);
        c.TextCenter(endReason, 160, 80, Pal.White, 1);
        if (won) c.TextCenter("PREMIO: R$ " + stage.prize, 160, 94, Pal.Lime, 1);
        else c.TextCenter("O ACOSTINHO NAO DESISTE FACIL...", 160, 94, Pal.Yellow, 1);
        if (stateTime > 2.2f && (int)(t * 2) % 2 == 0) c.TextCenter("CLIQUE PARA CONTINUAR", 160, 116, Pal.White, 1);
    }
}
