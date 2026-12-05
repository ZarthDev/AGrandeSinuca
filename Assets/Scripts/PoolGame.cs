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
    public int fichas;
    public float shotClock;
    public int prize;
}

/// <summary>
/// Sinuca no estilo arcade: limpe a mesa antes de acabarem as fichas.
/// Tacada sem encaçapar, branca na caçapa ou tempo esgotado custam uma ficha.
/// Encaçapar em ordem, várias de uma vez e em sequência multiplica os pontos.
/// </summary>
public class PoolGame : IScreen
{
    const float L = 50, T = 40, R = 270, B = 156;
    const float BaseRadius = 4f, CornerPocket = 7.5f, SidePocket = 6.5f;
    const int Substeps = 8;
    const int MaxInventory = 3;

    enum State { Intro, Aim, Charging, Rolling, Won, Lost }

    readonly StageInfo stage;
    readonly int stageIndex;
    readonly System.Action<bool, int> onFinish; // venceu?, pontos

    readonly Ball[] balls = new Ball[10];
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
    float aimAngle = Mathf.PI;
    float power, chargeTime, spin, shotClock;
    int fichas, score, streak, lowestAtShot;
    bool firstContact;
    Vector2 shotDir;
    string banner; float bannerTime; Color32 bannerColor;
    Color32[] background;

    // efeitos de poder ativos para a próxima tacada
    bool pwMira, pwPastel, pwCacapa, pwGorda;

    public PoolGame(StageInfo stage, int stageIndex, System.Action<bool, int> onFinish)
    {
        this.stage = stage;
        this.stageIndex = stageIndex;
        this.onFinish = onFinish;
        fichas = stage.fichas;
        shotClock = stage.shotClock;
        Rack();
        SpawnToken(); SpawnToken();
        Game.I.Music.SetMood(0.65f, false);
    }

    void Rack()
    {
        balls[0] = new Ball { n = 0, p = new Vector2(105, 98) };
        var order = new List<int> { 2, 3, 4, 5, 6, 7, 8 };
        for (int i = 0; i < order.Count; i++) { int j = Random.Range(i, order.Count); (order[i], order[j]) = (order[j], order[i]); }
        int[] cols = { 1, 2, 3, 2, 1 };
        float d = BaseRadius * 2 + 0.3f;
        float dx = d * 0.866f;
        int k = 0;
        for (int col = 0; col < 5; col++)
            for (int row = 0; row < cols[col]; row++)
            {
                int n;
                if (col == 0) n = 1;
                else if (col == 2 && row == 1) n = 9;
                else n = order[k++];
                float y = 98 + (row - (cols[col] - 1) / 2f) * d;
                balls[n] = new Ball { n = n, p = new Vector2(205 + col * dx, y) };
            }
    }

    // ---------------- Atualização ----------------

    public void Update(float dt)
    {
        t += dt; stateTime += dt; bannerTime -= dt;
        for (int i = popups.Count - 1; i >= 0; i--) { popups[i].life -= dt; popups[i].p.y -= dt * 14; if (popups[i].life <= 0) popups.RemoveAt(i); }
        foreach (var tk in tokens) tk.age += dt;

        if (Input.GetKeyDown(KeyCode.Escape)) { Game.I.GoToMenu(); return; }

        switch (state)
        {
            case State.Intro:
                if (stateTime > 1.6f || Game.I.Clicked) Enter(State.Aim);
                break;
            case State.Aim:
            case State.Charging:
                UpdateAim(dt);
                break;
            case State.Rolling:
                Simulate(dt);
                if (AllStopped()) Resolve();
                break;
            case State.Won:
            case State.Lost:
                if (stateTime > 2.2f && (Game.I.Clicked || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return)))
                    onFinish(state == State.Won, score);
                break;
        }
    }

    void Enter(State s) { state = s; stateTime = 0; }

    void UpdateAim(float dt)
    {
        // mira pelo mouse; setas fazem ajuste fino
        Vector2 toMouse = Game.I.Mouse - Cue.p;
        if (Game.I.MouseMoved && toMouse.sqrMagnitude > 4) aimAngle = Mathf.Atan2(toMouse.y, toMouse.x);
        float fine = Input.GetKey(KeyCode.LeftShift) ? 0.15f : 0.9f;
        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A)) aimAngle -= fine * dt;
        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) aimAngle += fine * dt;
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W)) spin = Mathf.Clamp(spin + 0.5f, -1, 1);
        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S)) spin = Mathf.Clamp(spin - 0.5f, -1, 1);
        for (int k = 0; k < MaxInventory; k++)
            if (Input.GetKeyDown(KeyCode.Alpha1 + k)) UsePower(k);

        // clique nos slots do painel esquerdo
        if (Game.I.Clicked && Game.I.Mouse.x < 38)
            for (int k = 0; k < inventory.Count; k++)
                if (Mathf.Abs(Game.I.Mouse.y - (90 + k * 20)) < 9) { UsePower(k); return; }

        shotClock -= dt;
        if (shotClock <= 0)
        {
            LoseFicha("TEMPO ESGOTADO!");
            shotClock = stage.shotClock;
            Enter(State.Aim);
            if (fichas <= 0) Lose();
            return;
        }

        bool pressStart = (Game.I.Clicked && Game.I.Mouse.x >= 38) || Input.GetKeyDown(KeyCode.Space);
        bool held = Input.GetMouseButton(0) || Input.GetKey(KeyCode.Space);

        if (state == State.Aim && pressStart) { Enter(State.Charging); chargeTime = 0; }
        if (state == State.Charging)
        {
            if (Input.GetMouseButtonDown(1)) { Enter(State.Aim); power = 0; return; }
            chargeTime += dt;
            power = Mathf.PingPong(chargeTime * 1.1f, 1f); // barra que vai e volta, como no fliperama
            if (!held) Shoot();
        }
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
            case 5: Buzinaco(); break;
        }
        ShowBanner(Art.PowerNames[type] + "!", Pal.Cyan);
    }

    void Buzinaco()
    {
        foreach (var b in balls)
        {
            if (b.n == 0 || !b.on) continue;
            Vector2 best = pockets[0];
            foreach (var pk in pockets) if ((pk - b.p).sqrMagnitude < (best - b.p).sqrMagnitude) best = pk;
            b.v = (best - b.p).normalized * 55f;
        }
        Enter(State.Rolling);
        firstContact = true; // não conta como tacada errada pelo contato
        pottedThisShot.Clear();
        lowestAtShot = LowestOnTable();
        buzinaShot = true;
    }
    bool buzinaShot;

    void Shoot()
    {
        float speed = 50 + power * power * 420;
        shotDir = new Vector2(Mathf.Cos(aimAngle), Mathf.Sin(aimAngle));
        Cue.v = shotDir * speed;
        firstContact = false;
        pottedThisShot.Clear();
        lowestAtShot = LowestOnTable();
        Game.I.Sfx.Play(Game.I.Sfx.cue, 0.4f + power);
        power = 0;
        Enter(State.Rolling);
    }

    int LowestOnTable()
    {
        for (int n = 1; n <= 9; n++) if (balls[n].on) return n;
        return 0;
    }

    // ---------------- Física ----------------

    float PocketRadius(int i) => (i == 1 || i == 4 ? SidePocket : CornerPocket) * (pwCacapa ? 1.7f : 1f);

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
                float ns = Mathf.Max(0, sp - (55f + sp * 0.35f) * h); // atrito do feltro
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
                    if (!b.on) continue;
                    Collide(a, b);
                }
            }

            foreach (var b in balls)
            {
                if (!b.on) continue;
                if (TryPocket(b)) continue;
                Cushion(b);
            }

            for (int k = tokens.Count - 1; k >= 0; k--)
                if ((tokens[k].p - Cue.p).sqrMagnitude < (Cue.r + 4) * (Cue.r + 4) && Cue.on)
                    Collect(k);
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

        bool cueInvolved = a.n == 0 || b.n == 0;
        if (cueInvolved && !firstContact)
        {
            firstContact = true;
            // efeito: puxada (draw) ou seguida (follow) depois do primeiro contato
            Cue.v += shotDir * (spin * rel * 0.55f);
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

    void Resolve()
    {
        bool scratch = !Cue.on;
        int potted = pottedThisShot.Count;

        if (scratch)
        {
            LoseFicha("BRANCA NA CACAPA!");
            RespawnCue();
        }
        else if (potted == 0 && !buzinaShot)
        {
            LoseFicha(firstContact ? "ERROU! -1 FICHA" : "NEM ENCOSTOU!");
        }

        if (potted > 0)
        {
            streak++;
            int pts = 0;
            foreach (int n in pottedThisShot) pts += n * 10;
            int mult = potted * Mathf.Min(streak, 5) * (pwPastel ? 2 : 1);
            int gained = pts * mult;
            if (pottedThisShot.Contains(lowestAtShot)) { gained += 50; AddPopup("NA ORDEM! +50", Pal.Lime); }
            if (potted >= 2) ShowBanner("COMBO X" + potted + "!", Pal.Yellow);
            else if (streak >= 2) ShowBanner("SEQUENCIA X" + Mathf.Min(streak, 5), Pal.Orange);
            if (streak > 0 && streak % 3 == 0) { fichas++; AddPopup("+1 FICHA", Pal.Gold); }
            score += gained;
            AddPopup("+" + gained, Pal.White);
        }

        // efeitos de uma tacada só acabam aqui
        pwMira = pwPastel = pwCacapa = false;
        if (pwGorda) { pwGorda = false; Cue.r = BaseRadius; }
        buzinaShot = false;
        shotClock = stage.shotClock;
        spin = 0;

        if (LowestOnTable() == 0)
        {
            score += fichas * 100;
            Game.I.Sfx.Play(Game.I.Sfx.win);
            Enter(State.Won);
            return;
        }
        if (fichas <= 0) { Lose(); return; }

        if (tokens.Count < 2 && Random.value < 0.4f) SpawnToken();
        Enter(State.Aim);
    }

    void Lose()
    {
        Game.I.Sfx.Play(Game.I.Sfx.lose);
        Enter(State.Lost);
    }

    void LoseFicha(string why)
    {
        fichas--;
        streak = 0;
        ShowBanner(why, Pal.Red);
        Game.I.Sfx.Play(Game.I.Sfx.miss);
    }

    void RespawnCue()
    {
        Cue.on = true; Cue.v = Vector2.zero; Cue.r = BaseRadius;
        Cue.p = new Vector2(105, 98);
        PushCueOutOfBalls();
    }

    void PushCueOutOfBalls()
    {
        for (int tries = 0; tries < 60; tries++)
        {
            bool free = true;
            foreach (var b in balls)
                if (b.n != 0 && b.on && (b.p - Cue.p).sqrMagnitude < (b.r + Cue.r + 1) * (b.r + Cue.r + 1)) { free = false; break; }
            if (free) return;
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
            // a ficha extra é mais rara
            int type = Random.value < 0.12f ? 4 : new[] { 0, 1, 2, 3, 5 }[Random.Range(0, 5)];
            tokens.Add(new Token { p = p, type = type });
            return;
        }
    }

    void Collect(int k)
    {
        var tk = tokens[k];
        tokens.RemoveAt(k);
        Game.I.Sfx.Play(Game.I.Sfx.power);
        if (tk.type == 4) { fichas++; AddPopup("+1 FICHA", Pal.Gold, tk.p); return; }
        if (inventory.Count < MaxInventory) inventory.Add(tk.type);
        AddPopup(Art.PowerShort[tk.type] + "!", Pal.Cyan, tk.p);
    }

    void AddPopup(string text, Color32 col, Vector2? at = null)
    {
        popups.Add(new Popup { text = text, color = col, life = 1.3f, p = at ?? Cue.p + new Vector2(0, -8 - popups.Count * 7) });
    }

    void ShowBanner(string text, Color32 col) { banner = text; bannerTime = 1.4f; bannerColor = col; }

    // ---------------- Desenho ----------------

    public void Draw(PixelCanvas c)
    {
        if (background == null)
        {
            Art.BarRoom(c, 0, false);
            Art.Table(c, L, T, R, B, CornerPocket);
            background = c.Snapshot();
        }
        c.Restore(background);

        for (int i = 0; i < pockets.Length; i++) Art.Pocket(c, pockets[i].x, pockets[i].y, PocketRadius(i) - 1.5f);

        foreach (var tk in tokens)
        {
            int bob = Mathf.RoundToInt(Mathf.Sin(tk.age * 5) * 1);
            if (((int)(tk.age * 4)) % 2 == 0) c.Ring(tk.p.x, tk.p.y + bob, 6.5f, Pal.A(Pal.Yellow, 180));
            Art.PowerIcon(c, tk.type, (int)tk.p.x, (int)tk.p.y + bob, t);
        }

        foreach (var b in balls)
            if (b.on) Art.Ball(c, b.p.x, b.p.y, b.r, b.n);

        if (state == State.Aim || state == State.Charging) DrawAim(c);

        DrawHud(c);

        foreach (var p in popups) c.TextCenter(p.text, (int)p.p.x, (int)p.p.y, p.color, 1);

        if (bannerTime > 0 && banner != null)
        {
            int bw = PixelCanvas.TextWidth(PixelCanvas.Clean(banner), 2) + 16;
            c.Box(160 - bw / 2, 86, bw, 20, Pal.A(Pal.Black, 200), bannerColor);
            c.TextCenter(banner, 160, 91, bannerColor, 2);
        }

        if (state == State.Intro)
        {
            c.Box(70, 70, 180, 40, Pal.Navy, Pal.Yellow);
            c.TextCenter(stage.title, 160, 77, Pal.Yellow, 2);
            c.TextCenter("VALENDO R$ " + stage.prize, 160, 96, Pal.White, 1);
        }
        if (state == State.Won || state == State.Lost) DrawResult(c);
    }

    void DrawAim(PixelCanvas c)
    {
        var dir = new Vector2(Mathf.Cos(aimAngle), Mathf.Sin(aimAngle));
        int dashOffset = (int)(t * 10);
        Vector2 from = Cue.p;
        float maxLen = pwMira ? 600 : 120;
        int bounces = pwMira ? 3 : 0;
        for (int k = 0; k <= bounces && maxLen > 0; k++)
        {
            var hit = CastRay(from, dir, maxLen, k == 0 ? Cue : null);
            c.Line(from.x, from.y, hit.end.x, hit.end.y, pwMira ? Pal.Cyan : Pal.A(Pal.White, 200), 2, -dashOffset);
            if (hit.ball != null)
            {
                c.Ring(hit.end.x, hit.end.y, Cue.r, Pal.White);
                var n = (hit.ball.p - hit.end).normalized;
                c.Line(hit.ball.p.x, hit.ball.p.y, hit.ball.p.x + n.x * 18, hit.ball.p.y + n.y * 18, Pal.Yellow);
                break;
            }
            maxLen -= (hit.end - from).magnitude;
            from = hit.end;
            if (hit.wallX) dir.x = -dir.x; else dir.y = -dir.y;
        }

        // taco
        float pull = 6 + power * 16;
        var s0 = Cue.p - dir * (Cue.r + pull);
        var s1 = Cue.p - dir * (Cue.r + pull + 70);
        c.Line(s0.x + 1, s0.y + 1, s1.x + 1, s1.y + 1, Pal.A(Pal.Black, 100));
        c.Line(s0.x, s0.y, s1.x, s1.y, Pal.WoodLight);
        var mid = Cue.p - dir * (Cue.r + pull + 45);
        c.Line(mid.x, mid.y, s1.x, s1.y, Pal.Black);
        c.Line(s0.x, s0.y, s0.x - dir.x * 2, s0.y - dir.y * 2, Pal.Cyan);
    }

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

    void DrawHud(PixelCanvas c)
    {
        // barra superior
        c.Rect(0, 0, 320, 26, Pal.A(Pal.Black, 220));
        c.Rect(0, 26, 320, 1, Pal.Yellow);
        c.Text("FASE " + (stageIndex + 1) + "/3", 4, 4, Pal.Yellow, 1, true);
        c.Text("VS " + stage.rival.name, 4, 12, Pal.White, 1, true);
        c.TextCenter("PONTOS " + score.ToString("000000"), 160, 3, Pal.White, 2);
        c.Text("FICHAS", 268, 4, Pal.Gold, 1, true);
        for (int k = 0; k < fichas && k < 8; k++)
        {
            int fx = 312 - k * 8;
            c.Circle(fx, 15, 3.2f, Pal.Gold); c.Set(fx, 15, Pal.Orange);
        }

        // bolas restantes
        int bx = 106;
        for (int n = 1; n <= 9; n++)
        {
            if (balls[n].on) Art.Ball(c, bx + n * 10, 19, 3.6f, n);
            else c.Ring(bx + n * 10, 19, 3, Pal.DarkGray);
        }
        int low = LowestOnTable();
        if (low > 0 && (int)(t * 3) % 2 == 0) c.Ring(bx + low * 10, 19, 5, Pal.Lime);

        // relógio da tacada
        if (state == State.Aim || state == State.Charging)
        {
            float frac = Mathf.Clamp01(shotClock / stage.shotClock);
            c.Rect((int)L, 170, (int)((R - L) * frac), 3, frac < 0.3f ? Pal.Red : Pal.Lime);
            c.Text(Mathf.CeilToInt(shotClock).ToString(), (int)R + 4, 168, frac < 0.3f ? Pal.Red : Pal.White, 1, true);
        }

        // painel esquerdo: Acostinho, poderes, efeito
        c.Rect(0, 27, 38, 153, Pal.A(Pal.Black, 170));
        bool happy = state == State.Rolling && pottedThisShot.Count > 0;
        Art.Portrait(c, Cast.Acostinho, 3, 30, 2, happy && (int)(t * 8) % 2 == 0, Mathf.Repeat(t, 3.3f) < 0.12f);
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
        // ativos
        int ay = 150;
        string active = (pwMira ? "M " : "") + (pwPastel ? "P " : "") + (pwCacapa ? "C " : "") + (pwGorda ? "G" : "");
        if (active.Length > 0) c.Text(active, 4, ay - 8, Pal.Lime);
        c.Text("EFEITO", 4, ay, Pal.Gray);
        c.Circle(19, ay + 16, 8, Pal.White);
        c.Ring(19, ay + 16, 8.4f, Pal.DarkGray);
        c.Circle(19, ay + 16 - spin * 5, 2, Pal.Red);

        // painel direito: rival e força
        c.Rect(282, 27, 38, 153, Pal.A(Pal.Black, 170));
        Art.Portrait(c, stage.rival, 285, 30, 2, state == State.Rolling && pottedThisShot.Count == 0 && (int)(t * 6) % 2 == 0, Mathf.Repeat(t + 1, 2.7f) < 0.12f, true);
        c.Text("FORCA", 289, 74, Pal.Orange, 1, true);
        c.Frame(293, 82, 16, 84, Pal.White);
        int fill = (int)(power * 82);
        for (int k = 0; k < fill; k++)
        {
            var col = Color32.Lerp(Pal.Lime, Pal.Red, k / 82f);
            c.Rect(294, 165 - k, 14, 1, col);
        }
    }

    void DrawResult(PixelCanvas c)
    {
        bool won = state == State.Won;
        c.Darken(0, 0, 320, 180, 140);
        c.Box(60, 50, 200, 80, won ? Pal.Navy : Pal.Maroon, won ? Pal.Gold : Pal.Red);
        c.TextCenter(won ? "MESA LIMPA!" : "ACABARAM AS FICHAS", 160, 58, won ? Pal.Gold : Pal.White, 2);
        c.TextCenter("PONTOS: " + score, 160, 80, Pal.White, 1);
        if (won)
        {
            c.TextCenter("PREMIO: R$ " + stage.prize, 160, 92, Pal.Lime, 1);
            c.TextCenter("BONUS FICHAS: " + fichas * 100 + " PTS", 160, 102, Pal.Cyan, 1);
        }
        else c.TextCenter("O ACOSTINHO NAO DESISTE FACIL...", 160, 96, Pal.Yellow, 1);
        if (stateTime > 2.2f && (int)(t * 2) % 2 == 0) c.TextCenter("CLIQUE PARA CONTINUAR", 160, 116, Pal.White, 1);
    }
}
