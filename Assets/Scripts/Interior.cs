using System.Collections.Generic;
using UnityEngine;

/// <summary>Personagem dentro de um cômodo, parado fazendo uma tarefa.</summary>
public class RoomNpc
{
    public Face face;
    public Vector2 p;
    public Task task;
    public System.Func<List<Beat>> talk;
}

/// <summary>Ponto do cômodo que faz algo ao apertar E (jogar a fase, ler um bilhete...).</summary>
public class RoomSpot
{
    public Vector2 p;
    public string prompt;
    public System.Action action;
}

public enum Task { None, Tricot, Fritar, Jornal, Chave, Guitarra, Taco, Tv, Pano }

/// <summary>Descrição de um cômodo: fundo, móveis que bloqueiam, moradores e pontos de ação.</summary>
public class Room
{
    public string name;
    public System.Action<PixelCanvas, float> drawBack;
    public System.Action<PixelCanvas, float> drawFront; // opcional: móveis que ficam na frente dos moradores
    public readonly List<RectInt> solids = new List<RectInt>();
    public readonly List<RoomNpc> npcs = new List<RoomNpc>();
    public readonly List<RoomSpot> spots = new List<RoomSpot>();
}

/// <summary>
/// Interior andável de uma casa ou loja do bairro, numa tela só.
/// Os moradores ficam em suas tarefas; falar com eles abre a cutscene.
/// Sair pela porta de baixo volta para a rua.
/// </summary>
public class Interior : IScreen, IPausable
{
    public const int FloorTop = 74, FloorBottom = 172;
    const float Speed = 60f, TalkRange = 24f;
    static readonly Vector2 Door = new Vector2(160, 170);

    readonly Room room;
    readonly System.Action onExit;
    Vector2 pos = Door + new Vector2(0, -6);
    int facing = 1;
    float t, walkT;
    bool moving;

    public Interior(Room room, System.Action onExit)
    {
        this.room = room;
        this.onExit = onExit;
    }

    public void DebugMoveTo(float x, float y) => pos = new Vector2(x, y);

    public void Update(float dt)
    {
        t += dt;
        Game.I.Music.Play(Song.Bairro, 0.35f, false);

        Vector2 input = Vector2.zero;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) input.x -= 1;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) input.x += 1;
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) input.y -= 1;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) input.y += 1;
        moving = input != Vector2.zero;
        if (moving)
        {
            input.Normalize();
            if (Mathf.Abs(input.x) > Mathf.Abs(input.y)) facing = input.x < 0 ? 2 : 3;
            else facing = input.y < 0 ? 1 : 0;
            Move(new Vector2(input.x * Speed * dt, 0));
            Move(new Vector2(0, input.y * Speed * dt));
            walkT += dt;
            if (pos.y >= FloorBottom + 2 && Mathf.Abs(pos.x - Door.x) < 16) { Leave(); return; }
        }

        if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
        {
            var npc = NearNpc();
            if (npc != null) { Game.I.Sfx.Play(Game.I.Sfx.blip); Talk(npc.talk()); return; }
            var spot = NearSpot();
            if (spot != null) { Game.I.Sfx.Play(Game.I.Sfx.power); spot.action(); return; }
            if (NearDoor()) Leave();
        }
    }

    void Leave() { Game.I.Sfx.Play(Game.I.Sfx.blip); onExit(); }

    public void Talk(List<Beat> beats) => Game.I.SetScreen(new Cutscene(beats, () => Game.I.SetScreen(this)));

    void Move(Vector2 d)
    {
        var next = pos + d;
        bool inDoor = Mathf.Abs(next.x - Door.x) < 16;
        if (next.x < 10 || next.x > 310 || next.y < FloorTop + 4 || next.y > (inDoor ? FloorBottom + 4 : FloorBottom)) return;
        var box = new RectInt((int)(next.x - 4), (int)(next.y - 3), 8, 4);
        foreach (var s in room.solids) if (s.Overlaps(box)) return;
        foreach (var n in room.npcs) if (new RectInt((int)n.p.x - 4, (int)n.p.y - 3, 8, 4).Overlaps(box)) return;
        pos = next;
    }

    RoomNpc NearNpc()
    {
        RoomNpc best = null;
        float bestD = TalkRange * TalkRange;
        foreach (var n in room.npcs)
        {
            float d = (n.p - pos).sqrMagnitude;
            if (d < bestD) { bestD = d; best = n; }
        }
        return best;
    }

    RoomSpot NearSpot()
    {
        foreach (var s in room.spots) if ((s.p - pos).sqrMagnitude < 18 * 18) return s;
        return null;
    }

    bool NearDoor() => (Door - pos).sqrMagnitude < 18 * 18;

    // ---------------- Desenho ----------------

    public void Draw(PixelCanvas c)
    {
        room.drawBack(c, t);

        // porta de saída embaixo
        c.Rect((int)Door.x - 16, FloorBottom + 2, 32, 6, new Color32(40, 30, 26, 255));
        c.Rect((int)Door.x - 14, FloorBottom + 3, 28, 1, new Color32(240, 210, 120, 255));

        var actors = new List<(float y, System.Action draw)>();
        actors.Add((pos.y, () => Overworld.Walker(c, Cast.Acostinho, (int)pos.x, (int)pos.y, facing, moving ? walkT : 0)));
        foreach (var n in room.npcs)
        {
            var nn = n;
            actors.Add((n.p.y, () => DrawNpc(c, nn)));
        }
        actors.Sort((a, b) => a.y.CompareTo(b.y));
        foreach (var a in actors) a.draw();
        room.drawFront?.Invoke(c, t);

        DrawHud(c);
    }

    void DrawNpc(PixelCanvas c, RoomNpc n)
    {
        int x = (int)n.p.x, y = (int)n.p.y;
        int bob = n.task != Task.None && (int)(t * 3 + x) % 2 == 0 ? 1 : 0;
        bool facesAway = n.task == Task.Tv;
        Overworld.Walker(c, n.face, x, y + bob, facesAway ? 1 : 0, 0);
        DrawTask(c, n.task, x, y - 22 + bob, t);
    }

    /// <summary>Objeto animado na mão do personagem, mostrando o que ele está fazendo.</summary>
    public static void DrawTask(PixelCanvas c, Task task, int x, int y, float t)
    {
        float s = Mathf.Sin(t * 6);
        switch (task)
        {
            case Task.Tricot:
                c.Line(x - 4, y + 13, x + 2, y + 9 + (int)(s * 2), Pal.Gray);
                c.Line(x + 4, y + 13, x - 2, y + 9 - (int)(s * 2), Pal.Gray);
                c.Circle(x + 9, y + 19, 3, Pal.Pink); c.Rect(x + 3, y + 14, 5, 1, Pal.Pink);
                break;
            case Task.Fritar:
                c.Rect(x + 6, y + 11, 10, 3, Pal.DarkGray); c.Rect(x + 15, y + 12, 5, 1, Pal.WoodDark);
                c.Rect(x + 8, y + 9 + (s > 0.6f ? -3 : 0), 5, 2, new Color32(240, 190, 100, 255));
                for (int k = 0; k < 3; k++) c.Set(x + 8 + k * 3 + (int)(Mathf.Sin(t * 4 + k) * 1.5f), y + 6 - (int)Mathf.Repeat(t * 10 + k * 3, 9), Pal.A(Pal.White, 180));
                break;
            case Task.Jornal:
                c.Rect(x - 2, y + 8, 16, 10, Pal.Cream); c.Rect(x - 1, y + 10, 14, 1, Pal.Gray); c.Rect(x - 1, y + 13, 9, 1, Pal.Gray);
                if (s > 0.85f) c.Rect(x + 6, y + 8, 1, 10, Pal.Gray); // vira a página
                break;
            case Task.Chave:
                int wx = x + 10, wy = y + 12 + (int)(s * 2);
                c.Line(wx, wy, wx + 5, wy - 4, Pal.Gray); c.Rect(wx + 4, wy - 6, 3, 2, Pal.Gray);
                if (s > 0.9f) c.Text("*", x + 16, y + 2, Pal.Yellow);
                break;
            case Task.Guitarra:
                c.Rect(x - 2, y + 12, 10, 6, Pal.Red); c.Rect(x - 1, y + 13, 3, 3, Pal.Black);
                c.Rect(x + 8, y + 13, 10, 2, Pal.WoodDark);
                if ((int)(t * 4) % 2 == 0) { c.Text("~", x + 14, y - 2, Pal.Cyan); c.Set(x + 20, y + 2, Pal.Cyan); }
                break;
            case Task.Taco:
                c.Line(x + 12, y + 2, x + 2 + (int)(s * 2), y + 20, Pal.Wood);
                c.Rect(x + 11, y + 1, 2, 2, Pal.Cyan);
                break;
            case Task.Pano:
                c.Rect(x + 4 + (int)(s * 4), y + 14, 6, 3, Pal.White);
                break;
        }
    }

    void DrawHud(PixelCanvas c)
    {
        c.Rect(0, 0, 320, 13, Pal.A(Pal.Black, 210));
        c.Text(room.name, 4, 4, Pal.Gold, 1, true);
        c.Text("CAIXINHA R$ " + Game.I.TaxiCash, 316 - PixelCanvas.TextWidth("CAIXINHA R$ " + Game.I.TaxiCash), 4, Pal.Gold, 1, true);

        string prompt = null;
        var npc = NearNpc();
        if (npc != null) prompt = "E: FALAR COM " + npc.face.name;
        else { var s = NearSpot(); if (s != null) prompt = s.prompt; else if (NearDoor()) prompt = "E: SAIR PARA A RUA"; }
        if (prompt != null)
        {
            int w = PixelCanvas.TextWidth(PixelCanvas.Clean(prompt)) + 12;
            c.Box(160 - w / 2, 16, w, 13, Pal.Navy, Pal.Yellow);
            c.TextCenter(prompt, 160, 20, Pal.Yellow, 1);
        }
        if (Input.GetKey(KeyCode.Tab)) Missions.Draw(c);
    }
}
