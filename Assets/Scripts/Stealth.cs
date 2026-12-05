using UnityEngine;

/// <summary>
/// Missão do Jason Todd: atravessar a segurança máxima sem entrar na luz das lanternas.
/// Pegue a chave no balcão, abra a cela do Jason e volte com ele até a porta. Três chances.
/// </summary>
public class Stealth : IScreen
{
    static readonly Face Guard = new Face { id = "guarda", name = "Guarda", skin = new Color32(214, 170, 130, 255), hair = new Color32(30, 30, 40, 255), style = HairStyle.Cap, accent = new Color32(40, 50, 90, 255), shirt = new Color32(50, 64, 110, 255) };

    const float Speed = 48f, ConeRange = 46f, ConeHalf = 0.5f;
    const int MaxLives = 3;

    class Patrol { public Vector2 a, b; public float speed, u; public int dir = 1; public Vector2 Pos => Vector2.Lerp(a, b, u); public Vector2 Look => (b - a).normalized * dir; }

    readonly System.Action<bool> onDone;
    readonly Patrol[] guards =
    {
        new Patrol { a = new Vector2(70, 40), b = new Vector2(70, 150), speed = 0.28f },
        new Patrol { a = new Vector2(130, 120), b = new Vector2(250, 120), speed = 0.22f, u = 0.5f },
        new Patrol { a = new Vector2(200, 30), b = new Vector2(200, 100), speed = 0.35f, u = 0.3f },
        new Patrol { a = new Vector2(250, 150), b = new Vector2(250, 60), speed = 0.25f, u = 0.7f },
    };
    static readonly RectInt[] Walls =
    {
        new RectInt(96, 20, 10, 70), new RectInt(150, 60, 30, 30), new RectInt(220, 130, 10, 40), new RectInt(270, 20, 10, 50),
    };
    static readonly Vector2 Start = new Vector2(20, 150), KeyPos = new Vector2(165, 36), Cell = new Vector2(300, 100), Exit = new Vector2(14, 150);

    Vector2 pos = Start, jason = Cell;
    int lives = MaxLives, facing = 3;
    bool hasKey, freed, over;
    float t, walkT, flash, endT;
    string msg = "PEGUE A CHAVE NO BALCAO. FIQUE LONGE DA LUZ.";

    public Stealth(System.Action<bool> onDone) { this.onDone = onDone; }

    public void DebugWin() { hasKey = true; freed = true; pos = Exit; Finish(true); }

    public void Update(float dt)
    {
        t += dt; flash -= dt;
        Game.I.Music.Play(Song.Stealth, 0.6f, false);
        if (over) { endT += dt; if (endT > 1.6f) onDone(lives > 0); return; }
        if (Input.GetKeyDown(KeyCode.Escape)) { onDone(false); return; }

        foreach (var g in guards)
        {
            g.u += g.dir * g.speed * dt;
            if (g.u > 1) { g.u = 1; g.dir = -1; }
            if (g.u < 0) { g.u = 0; g.dir = 1; }
        }

        var input = Vector2.zero;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) input.x -= 1;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) input.x += 1;
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) input.y -= 1;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) input.y += 1;
        if (input != Vector2.zero)
        {
            input.Normalize();
            facing = Mathf.Abs(input.x) > Mathf.Abs(input.y) ? (input.x < 0 ? 2 : 3) : (input.y < 0 ? 1 : 0);
            Move(new Vector2(input.x, 0) * Speed * dt); Move(new Vector2(0, input.y) * Speed * dt);
            walkT += dt;
        }
        if (freed) jason = Vector2.MoveTowards(jason, pos + new Vector2(-10, 0), Speed * 1.05f * dt);

        if (!hasKey && (pos - KeyPos).sqrMagnitude < 12 * 12) { hasKey = true; Game.I.Sfx.Play(Game.I.Sfx.blip); msg = "CHAVE NA MAO! ABRA A CELA DO JASON."; }
        if (hasKey && !freed && (pos - Cell).sqrMagnitude < 16 * 16) { freed = true; Game.I.Sfx.Play(Game.I.Sfx.power); msg = "JASON LIVRE! VOLTEM PARA A PORTA."; }
        if (freed && (pos - Exit).sqrMagnitude < 12 * 12) { Finish(true); return; }

        if (Seen(pos) || (freed && Seen(jason)))
        {
            lives--;
            Game.I.Sfx.Play(Game.I.Sfx.miss);
            flash = 0.5f;
            if (lives <= 0) { msg = "PEGOS! OS GUARDAS FECHARAM A ALA."; over = true; return; }
            msg = "VISTO! DE VOLTA AO COMECO. CHANCES: " + lives;
            pos = Start; jason = freed ? Start + new Vector2(-6, 0) : Cell;
        }
    }

    void Finish(bool ok) { over = true; msg = ok ? "FUGA PERFEITA!" : msg; if (ok) Game.I.Sfx.Play(Game.I.Sfx.win); }

    void Move(Vector2 d)
    {
        var n = pos + d;
        if (n.x < 6 || n.x > 314 || n.y < 22 || n.y > 172) return;
        var box = new RectInt((int)n.x - 3, (int)n.y - 3, 6, 4);
        foreach (var w in Walls) if (w.Overlaps(box)) return;
        pos = n;
    }

    bool Seen(Vector2 p)
    {
        foreach (var g in guards)
        {
            var d = p - g.Pos;
            if (d.magnitude > ConeRange || d.magnitude < 1) continue;
            if (Vector2.Angle(g.Look, d) * Mathf.Deg2Rad > ConeHalf) continue;
            if (Blocked(g.Pos, p)) continue;
            return true;
        }
        return false;
    }

    static bool Blocked(Vector2 a, Vector2 b)
    {
        for (float k = 0.1f; k < 1f; k += 0.1f)
        {
            var q = Vector2.Lerp(a, b, k);
            foreach (var w in Walls) if (w.Contains(new Vector2Int((int)q.x, (int)q.y))) return true;
        }
        return false;
    }

    public void Draw(PixelCanvas c)
    {
        c.Clear(new Color32(30, 32, 38, 255));
        for (int x = 0; x < 320; x += 16) for (int y = 20; y < 180; y += 16) c.Rect(x, y, 15, 15, (x + y) % 32 == 0 ? new Color32(40, 42, 48, 255) : new Color32(36, 38, 44, 255));
        foreach (var w in Walls) { c.Rect(w.x, w.y, w.width, w.height, ArkhamArt.Stone); c.Frame(w.x, w.y, w.width, w.height, ArkhamArt.StoneDark); }
        // cela do Jason
        c.Rect(284, 80, 34, 40, new Color32(20, 20, 24, 255));
        for (int k = 0; k < 5; k++) c.Rect(286 + k * 7, 80, 2, 40, freed ? new Color32(60, 60, 66, 120) : new Color32(120, 120, 130, 255));
        // porta de saída e balcão da chave
        c.Rect(0, 140, 8, 24, new Color32(60, 160, 80, 255)); c.Text("SAIDA", 10, 132, Pal.Lime);
        c.Rect(152, 30, 28, 10, new Color32(90, 60, 40, 255));
        if (!hasKey) { c.Rect(162, 32, 6, 3, Pal.Gold); c.Set(167, 35, Pal.Gold); }
        // lanternas
        foreach (var g in guards)
        {
            var gp = g.Pos; var look = g.Look;
            for (float r = 6; r < ConeRange; r += 3)
                for (float a = -ConeHalf; a <= ConeHalf; a += 0.12f)
                {
                    var dir = Rotate(look, a);
                    var q = gp + dir * r;
                    if (Blocked(gp, q)) continue;
                    c.Rect((int)q.x, (int)q.y, 2, 2, new Color32(250, 240, 170, 40));
                }
        }
        foreach (var g in guards)
        {
            var lk = g.Look;
            int d = Mathf.Abs(lk.x) > Mathf.Abs(lk.y) ? (lk.x < 0 ? 2 : 3) : (lk.y < 0 ? 1 : 0);
            Overworld.Walker(c, Guard, (int)g.Pos.x, (int)g.Pos.y, d, t);
        }
        Overworld.Walker(c, Cast.Jason, (int)jason.x, (int)jason.y, freed ? facing : 0, freed ? walkT : 0);
        Overworld.Walker(c, Cast.Acostinho, (int)pos.x, (int)pos.y, facing, walkT);
        if (flash > 0) c.Rect(0, 0, 320, 180, new Color32(255, 40, 40, 70));

        c.Rect(0, 0, 320, 18, Pal.A(Pal.Black, 220));
        c.Text("SEGURANCA MAXIMA", 4, 6, ArkhamArt.Blood, 1, true);
        c.TextCenter(msg, 180, 6, Pal.White, 1, true);
        for (int k = 0; k < MaxLives; k++) c.Circle(306 - k * 8, 9, 3, k < lives ? Pal.Red : Pal.DarkGray);
    }

    static Vector2 Rotate(Vector2 v, float a) => new Vector2(v.x * Mathf.Cos(a) - v.y * Mathf.Sin(a), v.x * Mathf.Sin(a) + v.y * Mathf.Cos(a));
}
