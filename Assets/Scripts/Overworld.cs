using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Mini mundo aberto do bairro em visão 3/4, entre uma partida e outra.
/// Todas as fachadas dão para a calçada de pedra portuguesa e a rua:
/// casa da família, pastelaria do Beiçola, bar do campeonato, loja de tacos e oficina do Paulão.
/// Do outro lado da rua: a praça com chafariz, coreto, carrinho de picolé e o campinho de pelada.
/// Mais adiante: banca de jornal, escola estadual, igreja e ponto de ônibus.
/// O táxi estacionado leva para o turno de corridas (caixinha para comprar tacos).
/// </summary>
public class Overworld : IScreen, IPausable
{
    const int WorldW = 1280, WorldH = 300;
    const int SidewalkTop = 148, RoadTop = 178, RoadBottom = 214;
    const float Speed = 64f;

    class Place
    {
        public string prompt;
        public Vector2 door;
        public System.Action action;
    }

    class Npc
    {
        public Face face;
        public Vector2 p, home;
        public float range, dir = 1, pause;
        public System.Func<List<Beat>> talk;
    }

    readonly int stage;
    readonly List<RectInt> solids = new List<RectInt>();
    readonly List<Place> places = new List<Place>();
    readonly List<Npc> npcs = new List<Npc>();
    readonly HashSet<string> gifts = new HashSet<string>();

    Vector2 pos = new Vector2(150, 160);
    int facing;
    float t, walkT;
    bool moving;
    Vector2 cam;
    string toast; float toastTime;

    static Face A => Cast.Acostinho;

    public void DebugMoveTo(float x, float y) { pos = new Vector2(x, y); cam.x = Mathf.Clamp(pos.x - 160, 0, WorldW - 320); cam.y = Mathf.Clamp(pos.y - 120, 0, WorldH - 180); }

    public void DebugTalkNearest() { var n = NearNpc(); if (n != null) Talk(n.talk()); }

    public Overworld(int stage)
    {
        Art.World = 0;
        this.stage = stage;
        BuildWorld();
    }

    void BuildWorld()
    {
        solids.Add(new RectInt(0, 0, WorldW, SidewalkTop - 2)); // fachadas e muros
        solids.Add(new RectInt(250, 184, 46, 22));              // táxi estacionado
        solids.Add(new RectInt(690, 150, 50, 24));              // kombi na calçada da oficina
        foreach (var tx in new[] { 60, 220, 410, 600 }) solids.Add(new RectInt(tx - 3, 228, 6, 6));
        foreach (var px in Poles) solids.Add(new RectInt(px - 2, 150, 4, 4)); // postes
        foreach (var tx in new[] { 760, 1060, 1210 }) solids.Add(new RectInt(tx - 3, 228, 6, 6));
        solids.Add(new RectInt(314, 256, 32, 20));  // chafariz
        solids.Add(new RectInt(560, 244, 80, 30));  // coreto
        solids.Add(new RectInt(466, 248, 24, 8));   // carrinho de picolé
        foreach (var bx in new[] { 270, 380, 690 }) solids.Add(new RectInt(bx, 250, 22, 4)); // bancos
        solids.Add(new RectInt(1166, 150, 40, 4));  // ponto de ônibus

        places.Add(new Place { door = new Vector2(150, SidewalkTop + 4), prompt = "E: ENTRAR EM CASA", action = () => Enter(CasaRoom()) });
        places.Add(new Place { door = new Vector2(298, SidewalkTop + 4), prompt = "E: ENTRAR NA PASTELARIA", action = () => Enter(PastelariaRoom()) });
        places.Add(new Place { door = new Vector2(434, SidewalkTop + 4), prompt = "E: ENTRAR NO BAR (FASE " + (stage + 1) + "/" + Game.Stages.Length + ")", action = () => Enter(BarRoom()) });
        places.Add(new Place { door = new Vector2(548, SidewalkTop + 4), prompt = "E: LOJA DE TACOS", action = Loja });
        places.Add(new Place { door = new Vector2(652, SidewalkTop + 4), prompt = "E: ENTRAR NA OFICINA", action = () => Enter(OficinaRoom()) });
        places.Add(new Place { door = new Vector2(273, 180), prompt = "E: FAZER UM TURNO DE TAXI", action = Taxi });
        places.Add(new Place { door = new Vector2(790, SidewalkTop + 4), prompt = "E: LER O JORNAL", action = Banca });
        places.Add(new Place { door = new Vector2(925, SidewalkTop + 4), prompt = "E: ESCOLA ESTADUAL", action = Escola });
        places.Add(new Place { door = new Vector2(1085, SidewalkTop + 4), prompt = "E: ENTRAR NA IGREJA", action = Igreja });
        places.Add(new Place { door = new Vector2(1186, 160), prompt = Game.I.BairroDone ? "E: ONIBUS PARA COPACABANA" : "E: ESPERAR O ONIBUS", action = Onibus });

        npcs.Add(new Npc { face = Cast.Madruga, p = new Vector2(1196, 170), home = new Vector2(1196, 170), talk = TalkMadruga });
        npcs.Add(new Npc { face = Cast.Marta, p = new Vector2(28, 160), home = new Vector2(28, 160), talk = TalkMarta });
        npcs.Add(new Npc { face = Cast.Picole, p = new Vector2(478, 262), home = new Vector2(478, 262), talk = TalkPicole });
        npcs.Add(new Npc { face = Cast.Padre, p = new Vector2(1085, 166), home = new Vector2(1085, 166), range = 10, talk = TalkPadre });
        npcs.Add(new Npc { face = Cast.Pedrinho, p = new Vector2(900, 268), home = new Vector2(900, 268), range = 40, talk = TalkPedrinho });
        npcs.Add(new Npc { face = Cast.Carteiro, p = new Vector2(700, 168), home = new Vector2(700, 168), range = 70, talk = TalkCarteiro });
        npcs.Add(new Npc { face = Cast.Tucao, p = new Vector2(360, 166), home = new Vector2(360, 166), range = 24, talk = TalkTucao });
        if (stage <= 1) npcs.Add(new Npc { face = Cast.Lineuzinho, p = new Vector2(470, 160), home = new Vector2(470, 160), range = 20, talk = TalkLineu });
        if (stage == 2) npcs.Add(new Npc { face = Cast.Caco, p = new Vector2(410, 170), home = new Vector2(410, 170), range = 16, talk = TalkCaco });
        if (stage == 3) npcs.Add(new Npc { face = Cast.Raimundo, p = new Vector2(200, 166), home = new Vector2(200, 166), range = 18, talk = TalkRaimundo });
    }

    // ---------------- Atualização ----------------

    public void Update(float dt)
    {
        t += dt; toastTime -= dt;
        Game.I.Music.Play(Song.Bairro, 0.5f, true);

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
            Move(new Vector2(input.x * Speed * Rider.SpeedMul * dt, 0));
            Move(new Vector2(0, input.y * Speed * Rider.SpeedMul * dt));
            walkT += dt;
        }

        foreach (var n in npcs) UpdateNpc(n, dt);

        cam.x = Mathf.Clamp(pos.x - 160, 0, WorldW - 320);
        cam.y = Mathf.Clamp(pos.y - 120, 0, WorldH - 180);

        var riderMsg = Rider.HandleKeys(facing);
        if (riderMsg != null) Toast(riderMsg);

        if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
        {
            var npc = NearNpc();
            if (npc != null) { Game.I.Sfx.Play(Game.I.Sfx.blip); Talk(npc.talk()); return; }
            var place = NearPlace();
            if (place != null) { Game.I.Sfx.Play(Game.I.Sfx.power); place.action(); }
        }
    }

    void Move(Vector2 d)
    {
        var next = pos + d;
        if (next.x < 6 || next.x > WorldW - 6 || next.y > WorldH - 4) return;
        var box = new RectInt((int)(next.x - 4), (int)(next.y - 3), 8, 4);
        foreach (var s in solids) if (s.Overlaps(box)) return;
        pos = next;
    }

    void UpdateNpc(Npc n, float dt)
    {
        if ((n.p - pos).sqrMagnitude < 22 * 22) return;
        if (n.range <= 0) return; // fica parado no seu ponto
        if (n.pause > 0) { n.pause -= dt; return; }
        n.p.x += n.dir * 16 * dt;
        if (Mathf.Abs(n.p.x - n.home.x) > n.range) { n.dir = -n.dir; n.pause = Random.Range(0.8f, 2.2f); }
    }

    Npc NearNpc()
    {
        foreach (var n in npcs) if ((n.p - pos).sqrMagnitude < 16 * 16) return n;
        return null;
    }

    Place NearPlace()
    {
        foreach (var p in places) if ((p.door - pos).sqrMagnitude < 16 * 16) return p;
        return null;
    }

    void Talk(List<Beat> beats) => Game.I.SetScreen(new Cutscene(beats, () => Game.I.SetScreen(this)));

    // ---------------- Interiores ----------------

    Interior inside;

    /// <summary>Tela para onde voltar depois de uma conversa ou missão: o cômodo atual ou a rua.</summary>
    IScreen Back => (IScreen)inside ?? this;

    void ShowBack() => Game.I.SetScreen(Back);

    void TalkThenBack(List<Beat> beats) => Game.I.SetScreen(new Cutscene(beats, ShowBack));

    void Enter(Room room)
    {
        inside = new Interior(room, () => { inside = null; Game.I.SetScreen(this); });
        Game.I.SetScreen(inside);
    }

    public Interior DebugEnter(string which)
    {
        Enter(which == "casa" ? CasaRoom() : which == "pastelaria" ? PastelariaRoom() : which == "oficina" ? OficinaRoom() : BarRoom());
        return inside;
    }

    static void Floor(PixelCanvas c, Color32 a, Color32 b, int tile)
    {
        for (int y = Interior.FloorTop - 4; y < 180; y += tile)
            for (int x = 0; x < 320; x += tile)
                c.Rect(x, y, tile, tile, ((x + y) / tile) % 2 == 0 ? a : b);
    }

    static void Wall(PixelCanvas c, Color32 col, Color32 trim)
    {
        c.Rect(0, 13, 320, Interior.FloorTop - 17, col);
        c.Rect(0, Interior.FloorTop - 6, 320, 3, trim);
    }

    Room CasaRoom()
    {
        var r = new Room { name = "CASA DA FAMILIA - SALA" };
        r.drawBack = (c, tt) =>
        {
            Floor(c, new Color32(206, 186, 150, 255), new Color32(190, 168, 134, 255), 10);
            Wall(c, new Color32(234, 214, 176, 255), new Color32(150, 110, 80, 255));
            for (int x = 6; x < 320; x += 12) c.Rect(x, 13, 1, 54, new Color32(222, 200, 160, 255));
            // janela com cortina florida
            c.Rect(30, 20, 54, 36, new Color32(150, 200, 230, 255));
            for (int k = 0; k < 2; k++)
            {
                int cx = k == 0 ? 24 : 72;
                c.Rect(cx, 18, 18, 42, new Color32(240, 220, 200, 255));
                for (int f = 0; f < 6; f++) c.Rect(cx + 3 + (f % 2) * 8, 22 + f * 6, 3, 3, f % 3 == 0 ? Pal.Red : Pal.Pink);
            }
            // relógio de parede e quadro
            c.Circle(150, 30, 7, Pal.WoodDark); c.Circle(150, 30, 5, Pal.Cream);
            c.Line(150, 30, 150 + Mathf.Cos(tt) * 4, 30 + Mathf.Sin(tt) * 4, Pal.Black);
            c.Rect(176, 22, 26, 20, Pal.Wood); c.Rect(178, 24, 22, 16, new Color32(90, 150, 100, 255));
            // sofá bege com manta de crochê
            c.Rect(40, 76, 80, 22, new Color32(214, 196, 160, 255)); c.Rect(40, 70, 80, 10, new Color32(196, 176, 140, 255));
            c.Rect(36, 74, 6, 24, new Color32(186, 166, 130, 255)); c.Rect(118, 74, 6, 24, new Color32(186, 166, 130, 255));
            for (int k = 0; k < 24; k += 3) c.Rect(56 + k, 70, 2, 12, k % 6 == 0 ? Pal.Orange : Pal.Yellow);
            // TV na estante
            c.Rect(236, 66, 48, 14, Pal.WoodDark); c.Rect(240, 38, 40, 28, new Color32(40, 40, 46, 255));
            c.Rect(243, 41, 34, 21, (int)(tt * 5) % 2 == 0 ? new Color32(90, 140, 200, 255) : new Color32(100, 150, 210, 255));
            // mesa de mármore
            c.Rect(140, 108, 50, 14, new Color32(226, 226, 230, 255)); c.Rect(142, 110, 46, 2, new Color32(200, 200, 210, 255));
            c.Rect(144, 122, 3, 6, Pal.WoodDark); c.Rect(183, 122, 3, 6, Pal.WoodDark);
            c.Rect(160, 104, 8, 5, Pal.Cream); // vaso
            c.Rect(162, 98, 2, 6, Pal.Green); c.Rect(160, 96, 6, 3, Pal.Red);
            // biombo
            c.Rect(296, 40, 18, 40, new Color32(160, 110, 70, 255));
            for (int k = 0; k < 3; k++) c.Rect(297 + k * 6, 42, 4, 36, new Color32(200, 160, 110, 255));
        };
        r.solids.Add(new RectInt(36, 70, 88, 28));
        r.solids.Add(new RectInt(140, 106, 50, 18));
        r.solids.Add(new RectInt(236, 60, 48, 20));
        r.solids.Add(new RectInt(294, 60, 22, 22));
        r.npcs.Add(new RoomNpc { face = Cast.Nene, p = new Vector2(80, 104), task = Task.Tricot, talk = TalkNene });
        r.npcs.Add(new RoomNpc { face = Cast.Bebela, p = new Vector2(258, 98), task = Task.Tv, talk = TalkBebela });
        r.npcs.Add(new RoomNpc { face = Cast.Lineuzinho, p = new Vector2(206, 130), task = Task.Jornal, talk = TalkLineu });
        r.spots.Add(new RoomSpot { p = new Vector2(290, 96), prompt = "E: GUARDA-ROUPA", action = () => Game.I.SetScreen(new Wardrobe("GUARDA-ROUPA", ShowBack)) });
        return r;
    }

    Room PastelariaRoom()
    {
        var r = new Room { name = "PASTELARIA DO BEICOLA" };
        r.drawBack = (c, tt) =>
        {
            Floor(c, new Color32(200, 70, 60, 255), new Color32(236, 230, 220, 255), 12);
            Wall(c, new Color32(240, 220, 110, 255), new Color32(200, 160, 60, 255));
            for (int y = 40; y < 68; y += 6) for (int x = 0; x < 320; x += 6) c.Rect(x, y, 5, 5, new Color32(250, 250, 240, 255));
            c.Rect(110, 16, 100, 20, Pal.Black);
            c.TextCenter("PASTEL 8,00  CALDO DE CANA 5,00", 160, 19, Pal.Yellow);
            c.TextCenter("FIADO SO AMANHA", 160, 27, Pal.Red);
            // fritadeira com fumaça
            c.Rect(30, 52, 40, 16, Pal.Gray); c.Rect(32, 54, 36, 6, new Color32(200, 150, 60, 255));
            for (int k = 0; k < 5; k++) c.Set(36 + k * 7 + (int)(Mathf.Sin(tt * 3 + k) * 2), 50 - (int)Mathf.Repeat(tt * 12 + k * 5, 30), Pal.A(Pal.White, 160));
        };
        r.drawFront = (c, tt) =>
        {
            // balcão com vitrine de pastéis (na frente do Beiçola)
            c.Rect(20, 84, 280, 14, new Color32(150, 100, 60, 255));
            c.Rect(20, 84, 280, 2, new Color32(190, 140, 90, 255));
            c.Rect(160, 74, 100, 12, Pal.A(new Color32(180, 220, 240, 255), 140));
            for (int k = 0; k < 6; k++) Art.Pastel(c, 166 + k * 15, 78, 1);
            for (int k = 0; k < 5; k++) { c.Rect(40 + k * 50, 108, 10, 3, Pal.Red); c.Rect(44 + k * 50, 111, 2, 8, Pal.Gray); }
        };
        r.solids.Add(new RectInt(20, 70, 280, 46));
        r.npcs.Add(new RoomNpc { face = Cast.Beicola, p = new Vector2(80, 86), task = Task.Fritar, talk = TalkBeicola });
        return r;
    }

    Room OficinaRoom()
    {
        var r = new Room { name = "OFICINA DO PAULAO" };
        r.drawBack = (c, tt) =>
        {
            Floor(c, new Color32(120, 120, 126, 255), new Color32(110, 110, 116, 255), 16);
            c.Circle(110, 140, 10, new Color32(40, 40, 46, 200)); c.Circle(230, 160, 6, new Color32(40, 40, 46, 200));
            Wall(c, new Color32(150, 156, 166, 255), new Color32(90, 96, 106, 255));
            for (int x = 0; x < 320; x += 8) c.Rect(x, 13, 1, 54, new Color32(130, 136, 146, 255));
            // ferramentas na parede
            c.Rect(20, 22, 70, 30, new Color32(110, 80, 60, 255));
            for (int k = 0; k < 7; k++) c.Rect(24 + k * 9, 26, 2, 12 + k % 3 * 4, Pal.Gray);
            // pneus empilhados
            for (int k = 0; k < 4; k++) { c.Circle(24, 96 - k * 7, 9, Pal.Black); c.Circle(24, 96 - k * 7, 3, Pal.DarkGray); }
            // kombi no elevador
            c.Rect(196, 90, 4, 10, Pal.Gray); c.Rect(300, 90, 4, 10, Pal.Gray);
            c.Rect(200, 54, 100, 18, Pal.White); c.Rect(200, 72, 100, 16, new Color32(70, 120, 200, 255));
            for (int k = 0; k < 5; k++) c.Rect(206 + k * 18, 58, 14, 10, Pal.Cyan);
            c.Circle(220, 90, 6, Pal.Black); c.Circle(282, 90, 6, Pal.Black);
            c.Rect(150, 76, 30, 20, Pal.Red); c.Rect(152, 78, 26, 3, Pal.Yellow); // caixa de ferramentas
        };
        r.solids.Add(new RectInt(196, 50, 110, 52));
        r.solids.Add(new RectInt(12, 70, 26, 34));
        r.solids.Add(new RectInt(150, 74, 30, 24));
        if (stage < Game.Stages.Length - 1 || Game.I.BairroDone)
            r.npcs.Add(new RoomNpc { face = Cast.Paulao, p = new Vector2(250, 112), task = Task.Chave, talk = TalkPaulao });
        else
            r.spots.Add(new RoomSpot { p = new Vector2(250, 110), prompt = "E: LER O BILHETE NA KOMBI", action = () => inside.Talk(PauloBilhete()) });
        return r;
    }

    Room BarRoom()
    {
        var r = new Room { name = "BAR DO CAMPEONATO" };
        r.drawBack = (c, tt) =>
        {
            Floor(c, new Color32(90, 70, 60, 255), new Color32(80, 62, 52, 255), 14);
            Wall(c, new Color32(60, 140, 110, 255), new Color32(40, 100, 80, 255));
            for (int y = 13; y < 68; y += 5) c.Rect(0, y, 320, 1, new Color32(40, 110, 86, 255));
            bool flick = Mathf.Repeat(tt, 3.1f) < 0.1f;
            c.Rect(110, 18, 100, 14, Pal.Black);
            c.TextCenter("CAMPEONATO DO BAIRRO", 160, 22, flick ? Pal.Purple : Pal.Pink);
            // balcão com garrafas
            c.Rect(10, 30, 80, 4, Pal.WoodDark);
            for (int k = 0; k < 9; k++) c.Rect(14 + k * 8, 20, 4, 10, k % 3 == 0 ? Pal.Green : k % 3 == 1 ? Pal.Cream : Pal.Orange);
            c.Rect(10, 74, 80, 22, new Color32(130, 80, 50, 255)); c.Rect(10, 74, 80, 3, new Color32(170, 110, 70, 255));
            // palco do Tucão
            c.Rect(236, 70, 80, 30, new Color32(110, 70, 50, 255)); c.Rect(236, 70, 80, 2, new Color32(150, 100, 70, 255));
            c.Rect(244, 50, 12, 20, Pal.Black); c.Rect(296, 50, 12, 20, Pal.Black); // caixas de som
            c.Circle(250, 58, 3, Pal.DarkGray); c.Circle(302, 58, 3, Pal.DarkGray);
            c.TextCenter("TUCAO E OS", 276, 30, (int)(tt * 2) % 2 == 0 ? Pal.Yellow : Pal.Orange); c.TextCenter("INADIMPLENTES", 276, 38, (int)(tt * 2) % 2 == 0 ? Pal.Yellow : Pal.Orange);
            // mesa do campeonato
            c.Rect(118, 90, 84, 36, Pal.Wood); c.Rect(122, 94, 76, 28, Pal.Felt);
            foreach (var (px, py) in new[] { (122, 94), (158, 94), (196, 94), (122, 120), (158, 120), (196, 120) }) c.Circle(px, py, 2, Pal.Black);
            for (int k = 0; k < 5; k++) Art.Ball(c, 170 + (k % 3) * 5, 100 + k * 4, 2, k + 1);
            Art.Ball(c, 136, 108, 2, 0);
            // mesinha do Mordecai e Rigby
            c.Rect(76, 140, 44, 20, Pal.Wood); c.Rect(78, 142, 40, 16, Pal.Felt);
        };
        r.solids.Add(new RectInt(10, 70, 80, 28));
        r.solids.Add(new RectInt(116, 88, 88, 40));
        r.solids.Add(new RectInt(236, 66, 80, 34));
        r.solids.Add(new RectInt(76, 138, 44, 22));
        r.spots.Add(new RoomSpot { p = new Vector2(160, 136), prompt = Game.I.BairroDone ? "E: VER O TROFEU" : "E: JOGAR A FASE " + (stage + 1) + "/" + Game.Stages.Length, action = Bar });
        r.npcs.Add(new RoomNpc { face = Cast.Tucao, p = new Vector2(276, 104), task = Task.Guitarra, talk = TalkGuitarra });
        r.npcs.Add(new RoomNpc { face = Cast.Mordecai, p = new Vector2(64, 146), task = Task.Taco, talk = TalkMordecai });
        r.npcs.Add(new RoomNpc { face = Cast.Rigby, p = new Vector2(132, 152), task = Task.Taco, talk = TalkMordecai });
        return r;
    }

    // ---------------- Missões secundárias ----------------

    static readonly StageInfo MordecaiStage = new StageInfo { title = "DESAFIO: MORDECAI E RIGBY", rival = Cast.Mordecai, cpuError = 0.04f, shotClock = 22, prize = 60 };

    List<Beat> TalkMordecai()
    {
        var M = Cast.Mordecai; var R = Cast.Rigby;
        Beat B(Face sp, string text) => new Beat(Bg.Bar, A, sp == A ? M : sp, sp, text);
        if (Game.I.QuestDone(Missions.Sinuca))
            return new List<Beat> { B(M, "Revanche outro dia, taxista. O Rigby ainda ta chorando no banheiro."), B(R, "Nao to chorando! Entrou giz no meu olho!") };
        var first = B(M, "E ai, taxista. A gente veio de um parque bem longe so pra jogar sinuca aqui.");
        var taunt = B(R, "Aposto que ele nem sabe segurar o taco! Hahaha!");
        taunt.Ask(
            new Choice("Bora uma partida. (VALE R$ 60)", () => Cutscene.After = StartMordecaiMatch,
                B(A, "Taxista nao foge de corrida. Nem de sinuca."), B(M, "Ohhh! Agora ficou serio.")),
            new Choice("Voces sao o que, um passaro e um guaxinim?", B(M, "Gaio-azul, cara."), B(R, "E eu sou um guaxinim. Algum problema?"), B(A, "Nenhum. Aqui no bairro ja vi coisa pior: o Tucao.")),
            new Choice("Hoje nao.", B(R, "Medroso! Medroso!")));
        return new List<Beat> { first, taunt };
    }

    void StartMordecaiMatch()
    {
        Game.I.SetScreen(new PoolGame(MordecaiStage, -1, (won, pts) =>
        {
            Beat B(Face sp, string text) => new Beat(Bg.Bar, A, sp == A ? Cast.Mordecai : sp, sp, text);
            var beats = new List<Beat>();
            if (won)
            {
                if (!Game.I.QuestDone(Missions.Sinuca))
                {
                    Game.I.CompleteQuest(Missions.Sinuca);
                    Game.I.AddTaxiCash(MordecaiStage.prize);
                    beats.Add(B(null, "MISSAO COMPLETA! Caixinha +R$ " + MordecaiStage.prize + "."));
                    if (Roster.Unlock(Cast.Mordecai)) beats.Add(Roster.UnlockBeat(Cast.Mordecai, Bg.Bar));
                    if (Roster.Unlock(Cast.Kratos))
                    {
                        beats.AddRange(Story.KratosAparece);
                        beats.Add(Roster.UnlockBeat(Cast.Kratos, Bg.Bar));
                    }
                }
                beats.Add(B(Cast.Mordecai, "Cara... perdemos pra um taxista. Ninguem pode saber disso."));
                beats.Add(B(Cast.Rigby, "Isso nao conta! Eu tava com o taco torto!"));
            }
            else
            {
                beats.Add(B(Cast.Rigby, "Hahaha! Perdeu! Perdeu pro guaxinim!"));
                beats.Add(B(A, "Revanche quando eu quiser. E so falar com eles de novo."));
            }
            TalkThenBack(beats);
        }));
    }

    List<Beat> TalkGuitarra()
    {
        var T = Cast.Tucao;
        Beat B(Face sp, string text) => new Beat(Bg.Bar, A, T, sp, text);
        var first = B(T, Game.I.QuestDone(Missions.Guitarra)
            ? "Cunhado, voce me humilhou nas tres. Agora quer tocar so por diversao?"
            : "Cunhado! Montei uma banda: Tucao e os Inadimplentes. Duvido voce me ganhar na guitarra.");
        first.Ask(
            new Choice("Bora duelar!", () => Cutscene.After = () => Game.I.SetScreen(new GuitarDuel(ShowBack)),
                B(A, "Taxista tem ritmo. E a seta do pisca, Tucao.")),
            new Choice("Inadimplentes?", B(T, "E o nome da banda. E a situacao de todos os integrantes.")),
            new Choice("Depois, Tucao.", B(T, "Vai fugir, ne? Igual foge da conta do Beicola.")));
        return new List<Beat> { first };
    }

    List<Beat> TalkMadruga()
    {
        var M = Cast.Madruga;
        if (Game.I.QuestDone(Missions.Acapulco))
            return new List<Beat> { L(M, M, "Taxista! Acapulco foi um sonho. Agora so preciso de um jeito de voltar. De graca."), L(M, A, "Seu Madruga, o senhor ainda ta aqui no ponto?") , L(M, M, "Voltei de carona. Com o caminhao do gas.") };
        var first = L(M, M, "Taxista! Preciso ir pra Acapulco. Dizem que la e o paraiso. So que... o pagamento fica pra depois.");
        first.Ask(
            new Choice("Entra ai, Seu Madruga!", () => Cutscene.After = StartAcapulco,
                L(M, A, "Coloca o cinto. Taxista nao perde passageiro."), L(M, M, "Cinto? O meu ta segurando a calca.")),
            new Choice("Acapulco e no Mexico!", L(M, M, "E dai? Taxi vai a qualquer lugar. Ou nao e taxi?")),
            new Choice("O senhor paga adiantado?", L(M, M, "Adiantado? Eu nao pago nem atrasado, vou pagar adiantado?")));
        return new List<Beat> { first };
    }

    void StartAcapulco()
    {
        Game.I.SetScreen(new TaxiRide(TaxiMission.Acapulco, ok =>
        {
            var M = Cast.Madruga;
            var beats = new List<Beat>();
            if (ok)
            {
                if (!Game.I.QuestDone(Missions.Acapulco))
                {
                    Game.I.CompleteQuest(Missions.Acapulco);
                    Game.I.AddTaxiCash(70);
                    beats.Add(L(M, M, "Que maravilha! Nao tenho dinheiro pra corrida, mas achei esse bilhete premiado na areia. Fica com o premio."));
                    beats.Add(L(M, null, "MISSAO COMPLETA! Caixinha +R$ 70."));
                }
                else beats.Add(L(M, M, "Acapulco de novo! Taxista, voce e o melhor amigo que eu nunca paguei."));
            }
            else
            {
                beats.Add(L(M, M, "Assim nao da, taxista. Vou esperar o onibus. Me chama quando aprender a dirigir."));
                beats.Add(L(M, A, "Fala com ele de novo no ponto pra tentar outra vez."));
            }
            TalkThenBack(beats);
        }));
    }


    string Gift(string key, int type)
    {
        if (gifts.Contains(key)) return null;
        if (!Game.I.GivePower(type)) return "(Sua sacola de poderes esta cheia.)";
        gifts.Add(key);
        toast = "GANHOU: " + Art.PowerNames[type];
        toastTime = 3f;
        return "Ganhou " + Art.PowerNames[type] + " para a proxima partida!";
    }

    // ---------------- Lugares e conversas ----------------

    List<Beat> TalkNene()
    {
        bool first = !gifts.Contains("casa");
        var beats = new List<Beat>
        {
            new Beat(Bg.House, A, Cast.Nene, Cast.Nene, first
                ? "Toma, meu filho, um santinho da sorte. Se errar a tacada, Deus te da outra chance."
                : "Vai com Deus, Acostinho. E volta cedo que amanha tem feira."),
        };
        var g = Gift("casa", 4);
        if (g != null) beats.Add(new Beat(Bg.House, A, Cast.Nene, null, g));
        return beats;
    }

    List<Beat> TalkBeicola()
    {
        var beats = new List<Beat>
        {
            new Beat(Bg.Pastelaria, A, Cast.Beicola, Cast.Beicola, "Orcamento: R$ " + Game.I.Money + " de R$ " + Game.Goal + ". Pastel so sai com dinheiro na mao, Acostinho."),
        };
        if (!gifts.Contains("pastel"))
            beats.Add(new Beat(Bg.Pastelaria, A, Cast.Beicola, Cast.Beicola, "Mas toma um pastel de amostra. Pastel do Beicola da sorte ate em sinuca."));
        var g = Gift("pastel", 1);
        if (g != null) beats.Add(new Beat(Bg.Pastelaria, A, Cast.Beicola, null, g));
        return beats;
    }

    List<Beat> TalkPaulao()
    {
        var beats = new List<Beat> { new Beat(Bg.Oficina, A, Cast.Paulao, Cast.Paulao, "Ta olhando a minha Kombi, taxista? Na final a gente se ve. Se voce chegar la.") };
        if (!gifts.Contains("oficina"))
            beats.Add(new Beat(Bg.Oficina, A, Cast.Paulao, Cast.Paulao, "Leva essa buzina velha. Eu nao preciso de sorte, ja voce..."));
        var g = Gift("oficina", 5);
        if (g != null) beats.Add(new Beat(Bg.Oficina, A, Cast.Paulao, null, g));
        return beats;
    }

    List<Beat> PauloBilhete() => new List<Beat>
    {
        new Beat(Bg.Oficina, A, null, null, "A oficina esta vazia. Um bilhete na Kombi: 'FUI PRO BAR. HOJE E A FINAL.'"),
        new Beat(Bg.Oficina, A, null, A, "Ele ta nervoso. Taxista sente o medo no retrovisor."),
    };

    void Bar()
    {
        if (!Game.I.BairroDone) { Game.I.StartStage(stage); return; }
        inside.Talk(new List<Beat>
        {
            new Beat(Bg.Bar, A, Cast.Paulao, null, "Na parede do bar, o trofeu: 'ACOSTINHO CARRARA - CAMPEAO DO BAIRRO'. O estadual e em Copacabana (onibus no fim da rua)."),
            new Beat(Bg.Bar, A, Cast.Paulao, A, "Revanche com qualquer um? E so ir no modo treino."),
        });
    }
    void Loja() => Game.I.SetScreen(new CueShop(() => Game.I.SetScreen(this)));
    void Taxi() => Game.I.SetScreen(new TaxiRide(() => Game.I.SetScreen(this)));

    static Beat L(Face npc, Face speaker, string text) => new Beat(Bg.Street, A, npc, speaker, text);

    void Toast(string text) { toast = text; toastTime = 3f; }

    Choice GiftChoice(string text, Face npc, string key, int type, string thanks)
    {
        var gift = L(npc, null, "");
        return new Choice(text, () => gift.text = Gift(key, type) ?? "(Voce ja ganhou esse presente hoje.)",
            L(npc, npc, thanks), gift);
    }

    List<Beat> TalkTucao()
    {
        var T = Cast.Tucao;
        var first = L(T, T, stage == 0
            ? "Bora pro bar, cunhado! Vou te ensinar a jogar. Mas antes... me empresta vinte?"
            : "Perdi, mas to torcendo por voce, cunhado. Me empresta vinte?");
        var no = new Choice("Ta duro, cunhado.", L(T, A, "Tucao, eu so tenho a caixinha do taxi e ela e sagrada."), L(T, T, "Sagrada e a minha fome, cunhado."));
        if (Game.I.TaxiCash >= 20 && !gifts.Contains("tucao"))
        {
            var lend = GiftChoice("Toma vinte. (CAIXINHA -20)", T, "tucao", 0, "Valeu! Toma essa regua que achei no lixo da escola. Ajuda na mira.");
            var pay = lend.effect;
            lend.effect = () => { Game.I.AddTaxiCash(-20); pay(); };
            first.Ask(lend, no, new Choice("Vinte? Quando voce me pagou?", L(T, T, "Em 1998. Eu lembro. Voce que nao lembra.")));
        }
        else first.Ask(no, new Choice("Vai trabalhar, Tucao.", L(T, T, "Trabalhar da trabalho, cunhado. Eu sou empreendedor.")));
        return new List<Beat> { first };
    }

    List<Beat> TalkBebela()
    {
        var B = Cast.Bebela;
        var first = L(B, B, "Amor! Passei na loja da esquina e vi um vestido LINDO. Pra festa da mamae, sabe?");
        first.Ask(
            new Choice("O dinheiro e dos pasteis!", L(B, A, "Bebel, cada real e um pastel. Sem pastel, sua mae me deserda."), L(B, B, "Ta bom, ta bom. Mas depois da final, vestido.")),
            GiftChoice("Ganho a final e te dou dois.", B, "bebela", 3, "Ai, que homem! Toma um beijo de sorte. Faz a bola ficar ate maior!"),
            new Choice("Voce ja ta linda assim.", L(B, B, "Para, Acostinho... Mas continua."))
        );
        return new List<Beat> { first };
    }

    List<Beat> TalkMarta()
    {
        var M = Cast.Marta;
        var first = L(M, M, "Acostinho, chega mais. Sabe da ultima? Eu sei. Eu sempre sei.");
        first.Ask(
            new Choice("Conta tudo, Dona Marta.",
                L(M, M, "O Paulao treina toda noite na oficina. Mas so acerta tacada de frente."),
                L(M, M, "Bola encostada na tabela ele erra. Ouvi da janela. Sem querer, claro."),
                L(M, A, "Dona Marta, a senhora devia trabalhar pro governo.")),
            new Choice("Fofoca nao e comigo.", L(M, M, "Hum. Foi o que o Tucao disse antes de me contar que deve pra voce.")),
            new Choice("E da senhora, o que dizem?", L(M, M, "Nada. Porque quem conta sou eu."))
        );
        return new List<Beat> { first };
    }

    List<Beat> TalkPicole()
    {
        var Z = Cast.Picole;
        var first = L(Z, Z, "Olha o picole! Groselha, coco, limao! Dois real, taxista!");
        var buy = Game.I.TaxiCash >= 2
            ? new Choice("Um de coco. (CAIXINHA -2)", () => { Game.I.AddTaxiCash(-2); Toast("PICOLE DE COCO: REFRESCANTE"); },
                L(Z, A, "Hmmm. Picole de coco no sol do suburbio. Isso e o Brasil."), L(Z, Z, "Volte sempre! Pode trazer a sogra."))
            : new Choice("Um de coco. (CAIXINHA -2)", L(Z, Z, "Caixinha vazia? Vai rodar com esse taxi, Acostinho!"));
        first.Ask(buy,
            new Choice("Bota no fiado, Ze.", L(Z, Z, "Fiado? Olha a placa: FIADO SO AMANHA."), L(Z, A, "Entao amanha eu volto."), L(Z, Z, "Amanha a placa continua la.")),
            new Choice("Ta vendendo bem?", L(Z, Z, "Desde que abriram o campeonato, picole de limao e o que mais sai. Pra acalmar os nervos.")));
        return new List<Beat> { first };
    }

    List<Beat> TalkPadre()
    {
        var P = Cast.Padre;
        var first = L(P, P, "A paz, meu filho. Soube que voce vai jogar sinuca pelos pasteis da sogra. Nobre causa.");
        first.Ask(
            GiftChoice("Me abencoe, padre.", P, "padre", 4, "Que a bola corra reta e a cacapa seja larga. Toma, bandeira de procissao. Bandeira dois."),
            new Choice("Sinuca e pecado, padre?", L(P, P, "Pecado e jogar mal. Acerta essas bolas pra honra do bairro."), L(P, A, "Amem, padre.")),
            new Choice("O senhor joga?", L(P, P, "Joguei no seminario. Me chamavam de Santo Taco."), L(P, A, "Eu sabia que tinha milagre nessa mesa."))
        );
        return new List<Beat> { first };
    }

    List<Beat> TalkPedrinho()
    {
        var K = Cast.Pedrinho;
        var first = L(K, K, "Tio Acostinho! Chutei a bola no quintal da Dona Marta. Pega pra mim? Eu te pago!");
        Choice help = gifts.Contains("pedrinho")
            ? new Choice("De novo, Pedrinho?", L(K, K, "Foi sem querer. De novo."))
            : new Choice("Vai, eu pego. (+R$ 5)", () => { gifts.Add("pedrinho"); Game.I.AddTaxiCash(5); Toast("CAIXINHA +R$ 5"); },
                L(K, null, "Acostinho pula o muro, foge do cachorro e devolve a bola."),
                L(K, K, "Valeu, tio! Toma cinco reais. Era do lanche, mas voce mereceu."));
        first.Ask(help,
            new Choice("Pede pro Tucao.", L(K, K, "O Tucao pegou da ultima vez e vendeu a bola pro Ze do Picole.")),
            new Choice("Me ensina a chutar?", L(K, K, "Facil: mira no canto, igual sinuca. So que com o pe."), L(K, A, "Vou usar isso na final.")));
        return new List<Beat> { first };
    }

    List<Beat> TalkCarteiro()
    {
        var C = Cast.Carteiro;
        var first = L(C, C, "Acostinho Carrara? Carta pra voce. Do Detran.");
        first.Ask(
            new Choice("Nao conheco esse homem.", L(C, C, "Mas a foto da multa e sua. De oculos escuros, a noite."), L(C, A, "E estilo, Cicero. Nao e crime.")),
            new Choice("Abre e le pra mim.", L(C, C, "Excesso de velocidade na Rua da Pastelaria. Trinta e dois por hora."), L(C, A, "Trinta e dois?! Meu taxi nunca chegou nisso!")),
            new Choice("Devolve ao remetente.", L(C, C, "O remetente e o governo, Acostinho. Ele sempre acha voce."))
        );
        return new List<Beat> { first };
    }

    void Banca()
    {
        string[] head =
        {
            "TAXISTA SE INSCREVE NO CAMPEONATO DE SINUCA. BAIRRO DUVIDA.",
            "ZEBRA NO BAR: ACOSTINHO PASSA DE FASE E PEDE PASTEL DE COMEMORACAO.",
            "CACO ANTIBES RECLAMA DO CHAO DO BAR: 'EU ODEIO POBRE'.",
            "PROFESSOR RAIMUNDO PROMETE AULA DE GEOMETRIA NA SEMIFINAL.",
            "FINAL HISTORICA: TAXI CONTRA KOMBI. BEICOLA JA ESQUENTA O OLEO.",
        };
        Talk(new List<Beat>
        {
            new Beat(Bg.Street, A, null, null, "JORNAL DO BAIRRO: " + head[Mathf.Clamp(stage, 0, head.Length - 1)]),
            new Beat(Bg.Street, A, null, A, stage == 0 ? "Duvida? Vou mostrar pra eles." : "Saiu no jornal! Agora eu sou celebridade de banca."),
        });
    }

    void Escola()
    {
        var beats = new List<Beat> { new Beat(Bg.Street, A, Cast.Raimundo, null, "Na lousa da escola, a giz: 'ANGULO DE INCIDENCIA = ANGULO DE REFLEXAO'.") };
        var ask = new Beat(Bg.Street, A, Cast.Raimundo, A, "Isso aqui e tabela de sinuca disfarcada de aula.");
        ask.Ask(
            new Choice("Copiar no caderno.", new Beat(Bg.Street, A, Cast.Raimundo, null, "Acostinho anota: bater na tabela no mesmo angulo que voltar. Mira mais esperta."),
                new Beat(Bg.Street, A, Cast.Raimundo, A, "Se eu tivesse estudado assim, hoje era piloto de aviao.")),
            new Choice("Deixar pra la.", new Beat(Bg.Street, A, Cast.Raimundo, A, "Taxista aprende na rua, nao na lousa.")));
        beats.Add(ask);
        Talk(beats);
    }

    void Igreja()
    {
        var ask = new Beat(Bg.Black, A, null, null, "A igreja esta fresquinha e silenciosa. Uma vela custa R$ 1 da caixinha.");
        ask.Ask(
            new Choice("Acender uma vela.", () => { if (Game.I.TaxiCash > 0) Game.I.AddTaxiCash(-1); },
                new Beat(Bg.Black, A, null, A, "Santo Antonio, nao precisa casamento, nao. So umas bolas na cacapa.")),
            new Choice("So rezar.", new Beat(Bg.Black, A, null, A, "Senhor, que a sogra goste dos pasteis. E que o Paulao erre.")),
            new Choice("Sair de fininho.", new Beat(Bg.Black, A, null, null, "Acostinho tropeca no banco. Eco por toda a igreja.")));
        Talk(new List<Beat> { ask });
    }

    void Onibus()
    {
        if (Game.I.BairroDone) { Game.I.GoToCopacabana(); return; }
        Talk(OnibusFechado());
    }

    List<Beat> OnibusFechado() => new List<Beat>
    {
        new Beat(Bg.Street, A, null, null, "PONTO DE ONIBUS. Proximo onibus: quando Deus quiser."),
        new Beat(Bg.Street, A, null, A, "Taxista esperando onibus? Isso nunca aconteceu. Ninguem viu."),
    };

    List<Beat> TalkLineu() => new List<Beat>
    {
        new Beat(Bg.Street, A, Cast.Lineuzinho, Cast.Lineuzinho, stage == 0
            ? "Estou medindo o meio-fio. Dois centimetros fora da norma. Vou notificar a prefeitura."
            : "Perdi por um angulo de 0,3 grau. Exijo a ata da partida."),
        new Beat(Bg.Street, A, Cast.Lineuzinho, A, "Lineuzinho, a unica norma do suburbio e: pastel quente e cerveja gelada."),
    };

    List<Beat> TalkCaco() => new List<Beat>
    {
        new Beat(Bg.Street, A, Cast.Caco, Cast.Caco, "Voce e taxista? Otimo. Me leva ate o bar, sao trinta metros mas eu nao piso nesse chao."),
        new Beat(Bg.Street, A, Cast.Caco, A, "Caco, o bar e ali. E a corrida minima e cinco reais."),
        new Beat(Bg.Street, A, Cast.Caco, Cast.Caco, "Cinco reais?! Por isso que esse bairro nao vai pra frente."),
    };

    List<Beat> TalkRaimundo() => new List<Beat>
    {
        new Beat(Bg.Street, A, Cast.Raimundo, Cast.Raimundo, "Aluno Acostinho, ja estudou geometria pra semifinal? Angulo de incidencia, angulo de reflexao..."),
        new Beat(Bg.Street, A, Cast.Raimundo, A, "Professor, eu estudei o angulo do retrovisor. Serve de cola?"),
    };

    // ---------------- Desenho ----------------

    int X(float wx) => Mathf.RoundToInt(wx - cam.x);
    int Y(float wy) => Mathf.RoundToInt(wy - cam.y);
    void R(PixelCanvas c, float x, float y, int w, int h, Color32 col) => c.Rect(X(x), Y(y), w, h, col);

    static uint Hash(int n)
    {
        uint h = (uint)n * 2654435761u;
        h ^= h >> 13; h *= 0x5bd1e995; h ^= h >> 15;
        return h;
    }

    public void Draw(PixelCanvas c)
    {
        // quintais e árvores ao fundo
        c.Clear(new Color32(84, 150, 74, 255));
        for (int gy = (int)cam.y / 6; gy < (int)cam.y / 6 + 32; gy++)
            for (int gx = (int)cam.x / 6; gx < (int)cam.x / 6 + 56; gx++)
            {
                uint h = Hash(gx * 7919 + gy);
                if (h % 4 == 0) R(c, gx * 6 + h % 4, gy * 6 + (h >> 4) % 4, 2, 1, new Color32(104, 172, 86, 255));
            }
        for (int k = 0; k < 24; k++) DrawBackTree(c, k * 58 + (int)(Hash(k) % 20), 18 + (int)(Hash(k + 50) % 16));

        DrawSidewalk(c, SidewalkTop, RoadTop - SidewalkTop);
        DrawRoad(c);
        DrawSidewalk(c, RoadBottom, 12);
        DrawPraca(c);
        DrawCampo(c, 820, 238);

        DrawNeighbor(c, 0);
        DrawHouse(c, 56);
        DrawPastelaria(c, 236);
        DrawBar(c, 360);
        DrawLoja(c, 516);
        DrawOficina(c, 580);
        DrawParkedTaxi(c, 250, 184);
        DrawKombi(c, 690, 150);
        DrawBanca(c, 770);
        DrawEscola(c, 840);
        DrawIgreja(c, 1030);
        DrawNeighbor(c, 1222);
        DrawBusStop(c, 1166);
        foreach (var px in Poles) DrawPole(c, px);
        foreach (var tx in new[] { 60, 220, 410, 600, 760, 1060, 1210 }) DrawTree(c, tx, 232);
        DrawWires(c);

        var actors = new List<(float y, System.Action draw)>();
        actors.Add((pos.y, () => Rider.Draw(c, X(pos.x), Y(pos.y), facing, moving ? walkT : 0, t)));
        foreach (var n in npcs)
        {
            var nn = n;
            bool still = nn.range <= 0 || nn.pause > 0 || (nn.p - pos).sqrMagnitude < 22 * 22;
            actors.Add((n.p.y, () => DrawWalker(c, nn.face, nn.p, still ? 0 : (nn.dir < 0 ? 2 : 3), still ? 0 : t)));
        }
        actors.Sort((a, b) => a.y.CompareTo(b.y));
        foreach (var a in actors) a.draw();

        DrawHud(c);
    }

    // calçada de pedra portuguesa (mosaico rosado e cinza, como na rua da série)
    void DrawSidewalk(PixelCanvas c, int y0, int h)
    {
        R(c, cam.x, y0, 320, h, new Color32(206, 170, 150, 255));
        int sx = (int)cam.x / 4 * 4;
        for (int y = y0; y < y0 + h; y += 3)
            for (int x = sx + ((y / 3) % 2) * 2; x < sx + 324; x += 4)
            {
                uint hh = Hash(x * 31 + y * 977);
                var col = hh % 5 == 0 ? new Color32(160, 70, 60, 255) : hh % 3 == 0 ? new Color32(186, 180, 170, 255) : new Color32(222, 190, 166, 255);
                R(c, x, y, 3, 2, col);
            }
        R(c, cam.x, y0 + h - 2, 320, 2, new Color32(170, 160, 150, 255)); // meio-fio
    }

    void DrawRoad(PixelCanvas c)
    {
        R(c, cam.x, RoadTop, 320, RoadBottom - RoadTop, new Color32(92, 92, 96, 255));
        for (int i = 0; i < 90; i++)
        {
            uint h = Hash(i + (int)cam.x / 40 * 97);
            R(c, cam.x + h % 320, RoadTop + 2 + (h >> 8) % 32, 2, 1, new Color32(110, 110, 114, 255));
        }
        // sombra do poste na rua, como na foto
        R(c, 520 + 10, RoadTop + 22, 14, 3, new Color32(60, 60, 64, 255));
    }

    static readonly int[] Poles = { 236, 520, 816, 1150 };

    // praça: pedra portuguesa em ondas, chafariz, bancos, coreto e carrinho de picolé
    void DrawPraca(PixelCanvas c)
    {
        R(c, 250, 232, 470, 68, new Color32(226, 222, 210, 255));
        for (int y = 232; y < 300; y += 2)
            for (int x = 250; x < 720; x += 2)
            {
                if (x + 2 < cam.x || x > cam.x + 322 || y + 2 < cam.y || y > cam.y + 182) continue;
                float wave = Mathf.Sin(x * 0.09f) * 4;
                if (Mathf.Repeat(y + wave, 12) < 2) R(c, x, y, 2, 2, new Color32(120, 118, 126, 255));
            }
        // chafariz
        c.Circle(X(330), Y(266), 17, new Color32(170, 166, 156, 255));
        c.Circle(X(330), Y(266), 14, new Color32(70, 140, 200, 255));
        c.Circle(X(330), Y(266), 4, new Color32(170, 166, 156, 255));
        for (int k = 0; k < 6; k++)
        {
            float ph = Mathf.Repeat(t * 1.4f + k / 6f, 1f);
            float ang = k * Mathf.PI / 3;
            c.Set(X(330 + Mathf.Cos(ang) * ph * 10), Y(258 - Mathf.Sin(ph * Mathf.PI) * 8 + Mathf.Sin(ang) * ph * 4), new Color32(200, 230, 255, 255));
        }
        foreach (var bx in new[] { 270, 380, 690 })
        {
            R(c, bx, 246, 22, 3, Pal.Wood); R(c, bx, 250, 22, 2, Pal.WoodDark);
            R(c, bx + 1, 252, 2, 3, Pal.DarkGray); R(c, bx + 19, 252, 2, 3, Pal.DarkGray);
        }
        // coreto
        R(c, 556, 262, 88, 14, new Color32(200, 196, 186, 255));
        for (int k = 0; k < 6; k++) R(c, 562 + k * 15, 236, 3, 28, Pal.White);
        for (int k = 0; k < 88; k += 4) R(c, 556 + k, 256, 2, 6, Pal.White);
        for (int k = 0; k < 14; k++) R(c, 552 + k * 3, 234 - k, 96 - k * 6, 1, k % 3 == 0 ? Pal.FeltDark : new Color32(50, 130, 80, 255));
        R(c, 598, 216, 4, 6, Pal.Gold);
        // carrinho de picolé
        R(c, 466, 240, 24, 12, Pal.White); R(c, 466, 240, 24, 3, new Color32(60, 150, 220, 255));
        c.Text("PICOLE", X(467), Y(244), Pal.Red);
        c.Circle(X(470), Y(254), 2.5f, Pal.Black); c.Circle(X(486), Y(254), 2.5f, Pal.Black);
        R(c, 476, 226, 2, 14, Pal.Gray); R(c, 466, 222, 22, 5, (int)(t * 2) % 2 == 0 ? Pal.Red : Pal.Yellow);
    }

    void DrawCampo(PixelCanvas c, float x, float y)
    {
        R(c, x, y, 190, 58, new Color32(150, 120, 80, 255)); // terra batida
        for (int k = 0; k < 40; k++) { uint h = Hash(k + 300); R(c, x + h % 186, y + (h >> 8) % 56, 3, 2, new Color32(96, 160, 80, 255)); }
        R(c, x, y, 190, 1, Pal.White); R(c, x, y + 57, 190, 1, Pal.White);
        R(c, x + 95, y, 1, 58, Pal.White); c.Ring(X(x + 95), Y(y + 29), 9, Pal.White);
        foreach (var gx in new[] { x - 2, x + 186 })
        {
            R(c, gx, y + 18, 6, 1, Pal.White); R(c, gx, y + 40, 6, 1, Pal.White);
            R(c, gx + (gx < x ? 0 : 5), y + 18, 1, 22, Pal.White);
        }
        float bx = x + 95 + Mathf.Sin(t * 1.3f) * 60, by = y + 29 + Mathf.Sin(t * 2.1f) * 16;
        c.Circle(X(bx), Y(by), 2, Pal.White); c.Set(X(bx), Y(by), Pal.Black);
    }

    void DrawBanca(PixelCanvas c, float x)
    {
        R(c, x, 104, 40, 42, new Color32(40, 120, 70, 255));
        R(c, x - 2, 98, 44, 8, new Color32(30, 90, 54, 255));
        c.Text("BANCA", X(x + 11), Y(100), Pal.Yellow);
        for (int k = 0; k < 4; k++) R(c, x + 3 + k * 9, 110, 8, 11, k % 2 == 0 ? Pal.White : Pal.Cream);
        for (int k = 0; k < 4; k++) { R(c, x + 4 + k * 9, 112, 6, 1, Pal.Black); R(c, x + 4 + k * 9, 115, 5, 3, k % 2 == 0 ? Pal.Red : Pal.Blue); }
        R(c, x + 6, 126, 28, 20, new Color32(30, 30, 34, 255));
    }

    void DrawEscola(PixelCanvas c, float x)
    {
        R(c, x, 66, 170, 80, new Color32(240, 232, 200, 255));
        R(c, x, 62, 170, 6, new Color32(200, 190, 160, 255));
        R(c, x, 118, 170, 28, new Color32(70, 110, 180, 255));
        R(c, x + 10, 70, 150, 10, Pal.Navy);
        c.Text("ESCOLA ESTADUAL", X(x + 52), Y(72), Pal.White);
        for (int k = 0; k < 6; k++) Window(c, x + 8 + k * 27, 88, 18, 14);
        R(c, x + 70, 108, 30, 38, new Color32(60, 60, 70, 255));
        for (int k = 0; k < 30; k += 3) R(c, x + 70 + k, 108, 1, 38, Pal.Gray);
        R(c, x + 140, 112, 2, 34, Pal.Gray); R(c, x + 142, 112, 12, 8, new Color32(40, 150, 70, 255)); R(c, x + 146, 114, 4, 4, Pal.Yellow); // bandeira
    }

    void DrawIgreja(PixelCanvas c, float x)
    {
        var wall = new Color32(250, 248, 240, 255);
        R(c, x, 74, 110, 72, wall);
        for (int k = 0; k < 20; k++) R(c, x + k * 2.75f, 74 - k, (int)(110 - k * 5.5f), 1, wall); // frontão
        R(c, x + 44, 26, 22, 30, wall); R(c, x + 42, 24, 26, 3, Pal.Gold);
        R(c, x + 54, 12, 2, 12, Pal.Gold); R(c, x + 50, 16, 10, 2, Pal.Gold); // cruz
        c.Circle(X(x + 55), Y(40), 5, Pal.DarkGray); R(c, x + 53, 38 + (int)(Mathf.Sin(t * 3) * 1), 4, 5, Pal.Gold); // sino
        c.Circle(X(x + 55), Y(68), 6, new Color32(120, 60, 160, 255)); c.Circle(X(x + 55), Y(68), 3, new Color32(240, 200, 80, 255)); // rosácea
        R(c, x + 44, 106, 22, 40, Pal.WoodDark); R(c, x + 54, 106, 1, 40, Pal.Black);
        c.Circle(X(x + 55), Y(106), 11, Pal.WoodDark);
        Window(c, x + 14, 92, 12, 24); Window(c, x + 84, 92, 12, 24);
        R(c, x + 36, 144, 38, 3, new Color32(200, 196, 186, 255));
    }

    void DrawBusStop(PixelCanvas c, float x)
    {
        R(c, x, 134, 40, 3, new Color32(60, 70, 90, 255));
        R(c, x + 2, 137, 2, 17, Pal.Gray); R(c, x + 36, 137, 2, 17, Pal.Gray);
        R(c, x + 4, 140, 32, 10, Pal.A(new Color32(160, 210, 230, 255), 120));
        R(c, x + 6, 150, 28, 2, Pal.Wood);
        R(c, x + 44, 126, 10, 8, Pal.Yellow); c.Text("BUS", X(x + 44), Y(128), Pal.Black); R(c, x + 48, 134, 2, 20, Pal.Gray);
    }

    void DrawBackTree(PixelCanvas c, float x, float y)
    {
        c.Circle(X(x), Y(y + 40), 22, new Color32(40, 100, 44, 255));
        c.Circle(X(x + 10), Y(y + 30), 16, new Color32(56, 124, 52, 255));
        c.Circle(X(x - 8), Y(y + 36), 12, new Color32(70, 140, 60, 255));
    }

    /// <summary>Telhado de quatro águas em telha colonial.</summary>
    void HipRoof(PixelCanvas c, float x, float y, int w, int h, Color32 tile)
    {
        var dark = Color32.Lerp(tile, Pal.Black, 0.25f);
        var light = Color32.Lerp(tile, Pal.White, 0.15f);
        for (int k = 0; k < h; k++)
        {
            int inset = (h - k) * 2 / 3;
            R(c, x + inset, y + k, w - inset * 2, 1, k % 4 == 3 ? dark : tile);
            for (int sx = inset + ((k / 4) % 2) * 3; sx < w - inset; sx += 6) R(c, x + sx, y + k, 1, 1, dark);
        }
        R(c, x + h * 2 / 3, y, w - h * 4 / 3, 1, light);
        R(c, x - 2, y + h, w + 4, 2, dark); // beiral
    }

    void Window(PixelCanvas c, float x, float y, int w, int h)
    {
        R(c, x - 1, y - 1, w + 2, h + 2, Pal.White);
        R(c, x, y, w, h, new Color32(70, 80, 100, 255));
        for (int k = 4; k < w; k += 5) R(c, x + k, y, 1, h, Pal.White);
        R(c, x, y + h / 2, w, 1, Pal.White);
        R(c, x + 1, y + 1, 2, 2, new Color32(150, 180, 210, 255));
    }

    void DrawNeighbor(PixelCanvas c, float x)
    {
        R(c, x, 70, 54, 78, new Color32(232, 196, 110, 255));
        R(c, x, 66, 54, 6, new Color32(210, 170, 90, 255));
        R(c, x + 14, 96, 26, 52, new Color32(200, 160, 84, 255));
        c.Circle(X(x + 27), Y(100), 13, new Color32(200, 160, 84, 255));
        R(c, x + 18, 104, 18, 44, new Color32(60, 120, 110, 255));
        for (int k = 0; k < 5; k++) R(c, x + 4 + k * 10, 140, 8, 8, new Color32(190, 96, 70, 255)); // telhas empilhadas
    }

    // casa da família: reboco rosa, telhado colonial, janelões, muro baixo com portão de ferro
    void DrawHouse(PixelCanvas c, float x)
    {
        var pink = new Color32(236, 170, 150, 255);
        var pinkDark = new Color32(206, 140, 124, 255);
        HipRoof(c, x + 8, 50, 148, 30, new Color32(196, 104, 70, 255));
        R(c, x + 10, 82, 144, 52, pink);
        R(c, x + 10, 82, 144, 3, pinkDark);
        R(c, x + 44, 84, 2, 50, new Color32(140, 200, 170, 255)); // colunas verde-água
        R(c, x + 50, 84, 2, 50, new Color32(140, 200, 170, 255));
        Window(c, x + 16, 92, 24, 22);
        Window(c, x + 58, 92, 34, 22);
        Window(c, x + 98, 92, 22, 22);
        R(c, x + 126, 96, 16, 38, Pal.WoodDark); c.Set(X(x + 138), Y(116), Pal.Gold);
        // toldo metálico branco
        R(c, x + 118, 86, 40, 4, Pal.White); for (int k = 0; k < 40; k += 5) R(c, x + 118 + k, 90, 1, 4, new Color32(200, 200, 200, 255));
        // bromélias vermelhas atrás do muro
        for (int k = 0; k < 7; k++)
        {
            float bx = x + 4 + k * 9 + (k > 3 ? 70 : 0);
            R(c, bx + 2, 128, 2, 8, Pal.Green); R(c, bx, 124, 2, 6, Pal.Red); R(c, bx + 4, 123, 2, 7, Pal.Red); R(c, bx + 2, 121, 2, 5, new Color32(240, 70, 70, 255));
        }
        // muro baixo rosa com pilares amarelos e portão de ferro creme
        R(c, x, 134, 160, 12, pink); R(c, x, 134, 160, 2, pinkDark);
        foreach (var px in new[] { 0, 76, 120, 154 }) { R(c, x + px, 128, 7, 18, new Color32(232, 200, 120, 255)); R(c, x + px - 1, 127, 9, 2, new Color32(210, 176, 100, 255)); }
        R(c, x + 83, 130, 37, 16, new Color32(160, 150, 120, 255));
        for (int gy = 0; gy < 16; gy += 4)
            for (int gx = 0; gx < 37; gx += 4)
            {
                R(c, x + 83 + gx + 1, 130 + gy, 2, 1, Pal.Cream);
                R(c, x + 83 + gx, 131 + gy, 1, 2, Pal.Cream);
            }
        R(c, x + 6, 136, 70, 6, new Color32(222, 214, 190, 255)); // grade sobre o muro
        for (int k = 0; k < 70; k += 4) R(c, x + 6 + k, 136, 1, 6, new Color32(180, 170, 150, 255));
    }

    // pastelaria: parede amarela, letreiro laranja pintado à mão
    void DrawPastelaria(PixelCanvas c, float x)
    {
        R(c, x, 64, 116, 82, new Color32(236, 210, 90, 255));
        R(c, x, 60, 116, 6, new Color32(210, 184, 70, 255));
        R(c, x + 80, 50, 22, 12, new Color32(120, 140, 170, 255)); // caixa d'água
        R(c, x + 6, 70, 104, 26, Pal.Orange);
        R(c, x + 7, 71, 102, 24, new Color32(250, 150, 50, 255));
        c.Text("PASTEIS", X(x + 30), Y(73), Pal.Black, 2);
        c.Text("CARNE QUEIJO", X(x + 34), Y(88), Pal.Black);
        for (int k = 0; k < 116; k += 10) { R(c, x + k, 98, 5, 8, Pal.Red); R(c, x + k + 5, 98, 5, 8, Pal.White); }
        R(c, x + 8, 108, 46, 38, new Color32(150, 150, 150, 255)); // porta de enrolar aberta
        R(c, x + 10, 110, 42, 36, new Color32(50, 40, 36, 255));
        R(c, x + 12, 126, 38, 20, Pal.Gray); R(c, x + 14, 128, 34, 10, new Color32(255, 230, 170, 255));
        for (int k = 0; k < 3; k++) Art.Pastel(c, X(x + 16 + k * 11), Y(130), 1);
        R(c, x + 62, 108, 18, 38, Pal.WoodDark);
        R(c, x + 86, 112, 24, 18, Pal.Black); c.Text("8,00", X(x + 90), Y(118), Pal.White);
        for (int k = 0; k < 3; k++) { float ph = t * 1.3f + k * 0.8f; c.Set(X(x + 90 + k * 4 + Mathf.Sin(ph * 5) * 2), Y(50 - Mathf.Repeat(ph, 1f) * 14), Pal.White); }
    }

    // boteco: azulejo verde, portas de aço abertas, mesas de plástico amarelas
    void DrawBar(PixelCanvas c, float x)
    {
        R(c, x, 58, 150, 88, new Color32(230, 226, 214, 255));
        R(c, x, 54, 150, 6, new Color32(190, 186, 176, 255));
        R(c, x, 112, 150, 34, new Color32(60, 140, 110, 255));
        for (int ty = 112; ty < 146; ty += 4) R(c, x, ty, 150, 1, new Color32(40, 110, 86, 255));
        for (int tx = 0; tx < 150; tx += 4) R(c, x + tx, 112, 1, 34, new Color32(40, 110, 86, 255));
        bool flick = Mathf.Repeat(t, 3.1f) < 0.1f;
        R(c, x + 10, 64, 130, 16, Pal.Black);
        c.Text("BAR DO CAMPEONATO", X(x + 41), Y(66), flick ? Pal.Purple : Pal.Pink);
        c.Text("SINUCA - SAMBA - PASTEL", X(x + 29), Y(73), Pal.Cyan);
        foreach (var dx in new[] { 20, 62, 104 })
        {
            R(c, x + dx, 84, 30, 6, new Color32(150, 150, 156, 255));
            for (int k = 0; k < 6; k += 2) R(c, x + dx, 84 + k, 30, 1, new Color32(120, 120, 126, 255));
            R(c, x + dx, 90, 30, 56, new Color32(40, 30, 28, 255));
        }
        R(c, x + 22, 100, 26, 4, new Color32(110, 70, 40, 255)); // balcão
        for (int k = 0; k < 5; k++) R(c, x + 24 + k * 5, 94, 2, 6, k % 2 == 0 ? Pal.Green : Pal.Cream);
        R(c, x + 64, 108, 26, 16, Pal.Felt); R(c, x + 63, 107, 28, 1, Pal.Wood); // mesa de sinuca lá dentro
        for (int k = 0; k < 3; k++) { float mx = x + 14 + k * 46; R(c, mx, 150, 14, 9, Pal.Yellow); R(c, mx - 5, 152, 4, 6, Pal.Red); R(c, mx + 15, 152, 4, 6, Pal.Red); R(c, mx + 5, 148, 2, 4, Pal.Cream); }
        if ((int)(t * 2) % 2 == 0) c.Text("V", X(431), Y(140), Pal.Yellow, 1, true);
    }

    void DrawLoja(PixelCanvas c, float x)
    {
        R(c, x, 92, 62, 54, new Color32(110, 70, 130, 255));
        R(c, x, 88, 62, 6, new Color32(90, 56, 110, 255));
        R(c, x + 2, 96, 58, 10, Pal.Black);
        c.Text("TACOS DO JUJU", X(x + 5), Y(98), Pal.Gold);
        R(c, x + 6, 110, 50, 36, new Color32(60, 40, 36, 255));
        for (int k = 0; k < 6; k++) R(c, x + 10 + k * 8, 112, 2, 32, Cues.All[k % Cues.All.Length].shaft);
    }

    void DrawOficina(PixelCanvas c, float x)
    {
        R(c, x, 66, 170, 80, new Color32(150, 156, 166, 255));
        R(c, x, 60, 170, 8, new Color32(120, 126, 136, 255));
        for (int k = 0; k < 170; k += 8) R(c, x + k, 60, 1, 8, new Color32(100, 106, 116, 255));
        R(c, x + 6, 70, 158, 12, Pal.Navy);
        c.Text("OFICINA DO PAULAO", X(x + 51), Y(73), Pal.Orange);
        R(c, x + 50, 88, 70, 58, new Color32(36, 36, 40, 255)); // portão aberto
        for (int k = 0; k < 3; k++) R(c, x + 50, 88 + k * 2, 70, 1, new Color32(120, 120, 130, 255));
        R(c, x + 60, 120, 50, 18, new Color32(200, 60, 60, 255)); R(c, x + 64, 114, 30, 8, new Color32(200, 60, 60, 255)); // carro no elevador
        for (int k = 0; k < 4; k++) { c.Circle(X(x + 20), Y(138 - k * 5), 6, Pal.Black); c.Circle(X(x + 20), Y(138 - k * 5), 2, Pal.DarkGray); }
        R(c, x + 134, 124, 20, 22, Pal.Red); R(c, x + 136, 126, 16, 2, Pal.Yellow); // caixa de ferramentas
        R(c, x + 64, 146, 22, 2, new Color32(30, 30, 34, 140)); // mancha de óleo
    }

    void DrawParkedTaxi(PixelCanvas c, float x, float y)
    {
        R(c, x + 2, y + 21, 44, 3, new Color32(0, 0, 0, 80));
        R(c, x, y + 4, 46, 16, Pal.Taxi);
        R(c, x + 10, y, 24, 6, Pal.Taxi);
        R(c, x + 12, y + 1, 9, 4, Pal.Cyan); R(c, x + 23, y + 1, 9, 4, Pal.Cyan);
        for (int k = 0; k < 11; k++) { R(c, x + 2 + k * 4, y + 11, 2, 1, Pal.Black); R(c, x + 4 + k * 4, y + 12, 2, 1, Pal.Black); }
        R(c, x + 17, y - 4, 10, 4, Pal.Red); c.Text("T", X(x + 20), Y(y - 4), Pal.White);
        c.Circle(X(x + 10), Y(y + 20), 3.5f, Pal.Black); c.Circle(X(x + 36), Y(y + 20), 3.5f, Pal.Black);
        if ((int)(t * 2) % 2 == 0) R(c, x + 44, y + 7, 2, 3, Pal.Yellow);
    }

    void DrawKombi(PixelCanvas c, float x, float y)
    {
        R(c, x + 2, y + 22, 48, 3, new Color32(0, 0, 0, 80));
        R(c, x, y, 50, 12, Pal.White); R(c, x, y + 12, 50, 10, new Color32(70, 120, 200, 255));
        for (int k = 0; k < 4; k++) R(c, x + 4 + k * 11, y + 3, 8, 6, Pal.Cyan);
        R(c, x + 18, y + 13, 14, 3, Pal.White);
        c.Circle(X(x + 10), Y(y + 22), 3.5f, Pal.Black); c.Circle(X(x + 40), Y(y + 22), 3.5f, Pal.Black);
    }

    void DrawPole(PixelCanvas c, float x)
    {
        R(c, x - 2, 70, 4, 84, new Color32(190, 186, 176, 255));
        R(c, x - 2, 70, 1, 84, new Color32(220, 216, 206, 255));
        R(c, x - 8, 72, 16, 2, new Color32(150, 146, 136, 255));
    }

    void DrawWires(PixelCanvas c)
    {
        for (int k = 0; k < 2; k++)
        {
            int y0 = 72 + k * 2;
            for (int x = -40; x < 360; x++)
            {
                float wx = x + cam.x;
                float sag = Mathf.Sin(Mathf.Repeat(wx - 236, 284) / 284f * Mathf.PI) * 10;
                c.Set(x, Y(y0 + sag), Pal.A(Pal.Black, 160));
            }
        }
    }

    void DrawTree(PixelCanvas c, float x, float y)
    {
        R(c, x - 2, y - 6, 4, 12, Pal.WoodDark);
        c.Circle(X(x), Y(y - 16), 13, new Color32(40, 110, 50, 255));
        c.Circle(X(x - 4), Y(y - 20), 8, new Color32(60, 140, 60, 255));
        c.Set(X(x + 5), Y(y - 22), Pal.Red); c.Set(X(x - 7), Y(y - 12), Pal.Red);
    }

    /// <summary>Bonequinho 12x22 com contorno: cabelo, rosto, camisa, calça e passo animado.</summary>
    void DrawWalker(PixelCanvas c, Face f, Vector2 p, int dir, float walk) => Walker(c, f, X(p.x), Y(p.y), dir, walk);

    /// <summary>Bonequinho em coordenadas de tela, com os pés em (px, py). Usado também nos interiores.</summary>
    public static void Walker(PixelCanvas c, Face f, int px, int py, int dir, float walk)
    {
        if (f == Cast.Mordecai) { BlueJay(c, f, px, py, dir, walk); return; }
        if (f == Cast.Rigby) { Raccoon(c, f, px, py, dir, walk); return; }
        WalkerBody(c, f, px, py, dir, walk);
    }

    /// <summary>
    /// Personagem de rua 14x26 com contorno grosso e cores fortes (inspirado em fliperama dos anos 80):
    /// ciclo de caminhada de quatro tempos com braços balançando, respiração parada, piscada e sombreado.
    /// dir: 0 frente, 1 costas, 2 esquerda, 3 direita. walk > 0 = tempo de caminhada.
    /// </summary>
    static void WalkerBody(PixelCanvas c, Face f, int px, int py, int dir, float walk)
    {
        float now = Time.time + (f.id != null ? f.id.Length * 0.37f : 0);
        bool moving = walk > 0;
        float phase = walk * 10f;
        int bob = moving ? Mathf.RoundToInt(Mathf.Abs(Mathf.Sin(phase)) * 1.4f) : (Mathf.Sin(now * 2.2f) > 0.55f ? 1 : 0);
        bool side = dir >= 2;
        int legA = moving ? Mathf.RoundToInt(Mathf.Sin(phase) * 2f) : 0;
        int armA = moving ? Mathf.RoundToInt(Mathf.Sin(phase) * 1.6f) : 0;
        bool blink = Mathf.Repeat(now, 3.4f) < 0.12f;

        var outline = new Color32(24, 14, 22, 255);
        var pants = f == Cast.Acostinho ? Outfits.Current.pants : f.pants.HasValue ? f.pants.Value : f.shirt.r + f.shirt.g + f.shirt.b < 120 ? new Color32(30, 30, 36, 255) : new Color32(46, 56, 104, 255);
        var shirtLight = Color32.Lerp(f.shirt, Pal.White, 0.25f);
        var shirtDark = Color32.Lerp(f.shirt, Pal.Black, 0.35f);
        var skinDark = Color32.Lerp(f.skin, Pal.Black, 0.28f);
        var hair = f.style == HairStyle.Cap ? f.accent : f.hair;
        var hairLight = Color32.Lerp(hair, Pal.White, 0.3f);

        int x = px - 7, top = py - 26 + (moving ? -bob : 0);
        int headY = top + 1, torsoY = top + 10 + (moving ? 0 : -bob + 1) - 1, legY = py - 8;

        // sombra no chão
        c.Rect(px - 6, py - 1, 12, 2, new Color32(0, 0, 0, 80));
        c.Rect(px - 4, py, 8, 1, new Color32(0, 0, 0, 50));

        // 1) contorno: silhueta inteira 1px maior
        void O(int rx, int ry, int w, int h) => c.Rect(rx - 1, ry - 1, w + 2, h + 2, outline);
        int lx1 = side ? x + 4 + legA : x + 3, lx2 = side ? x + 7 - legA : x + 8;
        int ly1 = legY - (!side && legA > 0 ? 1 : 0), ly2 = legY - (!side && legA < 0 ? 1 : 0);
        O(lx1, ly1, 3, py - ly1 - 1); O(lx2, ly2, 3, py - ly2 - 1);
        O(x + 2, torsoY, 10, legY - torsoY + 1);
        if (!side) { O(x, torsoY + 1 + armA, 2, 7); O(x + 12, torsoY + 1 - armA, 2, 7); }
        else O(x + 6 + (dir == 2 ? armA : -armA), torsoY + 1, 3, 7);
        O(x + 3, headY, 8, 9);

        // 2) pernas e sapatos
        c.Rect(lx1, ly1, 3, py - ly1 - 3, pants); c.Rect(lx2, ly2, 3, py - ly2 - 3, Color32.Lerp(pants, Pal.Black, 0.2f));
        c.Rect(lx1, py - 3, side && dir == 2 ? 3 : 4, 2, Pal.Black); c.Rect(lx2, py - 3, side && dir == 2 ? 3 : 4, 2, Pal.Black);
        if (side && dir == 2) { c.Rect(lx1 - 1, py - 3, 1, 2, Pal.Black); c.Rect(lx2 - 1, py - 3, 1, 2, Pal.Black); }
        c.Set(lx1 + 1, py - 3, new Color32(90, 90, 100, 255)); c.Set(lx2 + 1, py - 3, new Color32(90, 90, 100, 255));

        // 3) tronco com luz e sombra, cinto e gola
        c.Rect(x + 2, torsoY, 10, legY - torsoY + 1, f.shirt);
        c.Rect(x + 2, torsoY, 2, legY - torsoY, shirtLight);
        c.Rect(x + 10, torsoY, 2, legY - torsoY + 1, shirtDark);
        c.Rect(x + 2, legY - 1, 10, 1, Color32.Lerp(pants, Pal.Black, 0.5f));
        if (dir == 0) { c.Rect(x + 6, torsoY, 2, 2, f.skin); c.Set(x + 5, torsoY, shirtLight); c.Set(x + 8, torsoY, shirtLight); }
        if (f.apron && dir == 0) c.Rect(x + 4, torsoY + 2, 6, legY - torsoY - 1, Pal.White);
        if (f.chain && dir == 0) { c.Set(x + 5, torsoY + 2, Pal.Gold); c.Set(x + 6, torsoY + 3, Pal.Gold); c.Set(x + 7, torsoY + 3, Pal.Gold); c.Set(x + 8, torsoY + 2, Pal.Gold); }
        if (f == Cast.Caco && dir == 0) c.Rect(x + 6, torsoY + 1, 2, 6, Pal.Red);

        // 4) braços balançando e mãos
        if (!side)
        {
            c.Rect(x, torsoY + 1 + armA, 2, 6, f.shirt); c.Rect(x, torsoY + 6 + armA, 2, 2, f.skin);
            c.Rect(x + 12, torsoY + 1 - armA, 2, 6, shirtDark); c.Rect(x + 12, torsoY + 6 - armA, 2, 2, skinDark);
        }
        else
        {
            int ax = x + 6 + (dir == 2 ? armA : -armA);
            c.Rect(ax, torsoY + 1, 3, 5, shirtDark); c.Rect(ax, torsoY + 6, 3, 2, f.skin);
        }

        // 5) cabeça
        c.Rect(x + 3, headY, 8, 9, f.skin);
        c.Rect(dir == 2 ? x + 3 : x + 9, headY + 1, 2, 8, skinDark);
        if (dir == 0) { c.Set(x + 2, headY + 4, f.skin); c.Set(x + 11, headY + 4, skinDark); } // orelhas
        DrawHair(c, f.style, hair, hairLight, x, headY, dir);
        if (f == Cast.Acostinho) Outfits.Overlay(c, x, headY, torsoY, legY, py, dir);
        if (dir == 1) { if (f == Cast.Tucao) Guitar(c, x, torsoY); return; }

        int ex = dir == 2 ? -1 : dir == 3 ? 1 : 0;
        int eyeY = headY + 4;
        if (!blink)
        {
            if (!side) { c.Set(x + 5 + ex, eyeY, Pal.White); c.Set(x + 8 + ex, eyeY, Pal.White); }
            c.Set(x + 5 + ex + (side ? 0 : 0), eyeY + (side ? 0 : 1), Pal.Black);
            c.Set(x + 8 + ex, eyeY + (side ? 0 : 1), Pal.Black);
        }
        else { c.Rect(x + 5 + ex, eyeY + 1, 1, 1, skinDark); c.Rect(x + 8 + ex, eyeY + 1, 1, 1, skinDark); }
        if (side) c.Set(dir == 2 ? x + 2 : x + 11, eyeY + 2, f.skin); // nariz de perfil
        if (f.glasses) { c.Rect(x + 4 + ex, eyeY, 6, 2, Pal.Black); c.Set(x + 5 + ex, eyeY, new Color32(90, 110, 140, 255)); }
        if (f.mustache) c.Rect(x + 5 + ex, eyeY + 3, 4, 1, Color32.Lerp(f.hair, Pal.Black, 0.2f));
        else c.Rect(x + 6 + ex, eyeY + 3, 2, 1, new Color32(150, 50, 60, 255));
        if (f.earrings && dir == 0) { c.Set(x + 2, headY + 6, Pal.Gold); c.Set(x + 11, headY + 6, Pal.Gold); }
        if (f.blush && dir == 0) { c.Set(x + 4, eyeY + 2, Pal.Pink); c.Set(x + 9, eyeY + 2, Pal.Pink); }
        Signature(c, f, x, headY, torsoY, legY, py, dir, ex);
    }

    /// <summary>Traços de cada famoso, tirados da aparência real: barba, tatuagem, uniforme, bicho no ombro.</summary>
    static void Signature(PixelCanvas c, Face f, int x, int headY, int torsoY, int legY, int py, int dir, int ex)
    {
        bool front = dir == 0, side = dir >= 2;
        int eyeY = headY + 4;
        void Beard(Color32 col, int rows) { c.Rect(x + 4 + ex, eyeY + 3, 6, rows, col); c.Rect(x + 3 + ex, eyeY + 2, 1, rows, col); c.Rect(x + 10 + ex, eyeY + 2, 1, rows, col); c.Rect(x + 6 + ex, eyeY + 3, 2, 1, new Color32(130, 50, 60, 255)); }
        if (f == Cast.Kratos)
        {   // tatuagem vermelha da testa ao peito, cavanhaque preto, saiote marrom e faixa no peito
            c.Rect(x + 5 + ex, headY, 2, 9, new Color32(190, 30, 30, 255));
            c.Rect(x + 5, torsoY, 2, legY - torsoY - 1, new Color32(190, 30, 30, 255));
            if (!side) c.Rect(x + 6 + ex, eyeY + 3, 3, 3, new Color32(30, 26, 24, 255));
            c.Rect(x + 2, legY - 3, 10, 4, new Color32(110, 60, 36, 255));
            if (front) for (int k = 0; k < 4; k++) c.Set(x + 4 + k * 2, legY + 1, new Color32(110, 60, 36, 255));
            if (front) for (int k = 0; k < 5; k++) c.Set(x + 3 + k * 2, torsoY + 1 + k, new Color32(90, 60, 40, 255));
        }
        else if (f == Cast.Kurt)
        {   // suéter listrado verde e marrom, jeans rasgado, barba por fazer
            for (int yy = torsoY + 1; yy < legY - 1; yy += 2) c.Rect(x + 2, yy, 10, 1, new Color32(150, 120, 70, 255));
            c.Set(x + 4, legY + 3, new Color32(200, 210, 230, 255));
            if (!side && dir != 1) Beard(new Color32(190, 160, 100, 255), 1);
        }
        else if (f == Cast.Chorao)
        {   // boné preto aba pra trás, regata e braços tatuados, bermuda larga, cavanhaque
            if (dir != 1) { c.Rect(x + 2, headY - 1, 10, 3, f.accent); c.Rect(x + 3, headY + 2, 8, 1, f.skin); c.Rect(dir == 2 ? x + 3 : x + 9, headY + 2, 2, 1, Color32.Lerp(f.skin, Pal.Black, 0.28f)); }
            c.Rect(dir == 3 ? x : x + 9, headY + 1, 4, 1, f.accent);
            var tat = new Color32(40, 60, 90, 255);
            if (!side) { c.Rect(x, torsoY + 1, 2, 5, f.skin); c.Rect(x + 12, torsoY + 1, 2, 5, f.skin); c.Set(x, torsoY + 2, tat); c.Set(x + 1, torsoY + 4, tat); c.Set(x + 12, torsoY + 3, tat); c.Set(x + 13, torsoY + 1, tat); }
            c.Rect(x + 2, legY - 1, 10, 5, new Color32(110, 100, 80, 255));
            if (dir != 1 && !side) c.Rect(x + 6 + ex, eyeY + 3, 2, 2, f.hair);
        }
        else if (f == Cast.Madruga)
        {   // boné de pano azul, camisa social aberta, barba rala; magro (cinto apertado)
            if (front) { c.Rect(x + 6, torsoY, 2, legY - torsoY - 1, new Color32(220, 220, 210, 255)); }
            if (!side && dir != 1) { c.Set(x + 4 + ex, eyeY + 4, f.hair); c.Set(x + 9 + ex, eyeY + 4, f.hair); c.Set(x + 7 + ex, eyeY + 5, f.hair); }
        }
        else if (f == Cast.Baianinho)
        {   // boné marinho, camiseta preta com gola verde, cavanhaque, taco na mão
            if (front) { c.Rect(x + 4, torsoY, 6, 1, new Color32(40, 170, 80, 255)); c.Rect(x + 6, headY - 1, 2, 2, Pal.White); }
            if (!side && dir != 1) c.Rect(x + 6 + ex, eyeY + 4, 2, 1, f.hair);
            if (dir != 1) { c.Rect(x + 13, torsoY - 8, 1, 16, new Color32(150, 100, 50, 255)); c.Set(x + 13, torsoY - 9, Pal.White); }
        }
        else if (f == Cast.AnaMaria)
        {   // cabelo platinado arrepiado, batom vermelho, jaqueta jeans e o papagaio verde no ombro
            if (front) { c.Rect(x + 6 + ex, eyeY + 3, 2, 1, new Color32(200, 30, 50, 255)); c.Rect(x + 6, torsoY, 2, legY - torsoY - 1, Pal.White); }
            int px2 = dir == 2 ? x + 9 : x + 11;
            var g = new Color32(60, 190, 70, 255);
            c.Rect(px2, torsoY - 4, 3, 4, g); c.Rect(px2 + 1, torsoY - 6, 2, 2, g);
            c.Set(px2 + (dir == 2 ? 0 : 2), torsoY - 5, new Color32(250, 200, 40, 255));
            c.Set(px2 + 1, torsoY - 5, Pal.Black); c.Rect(px2, torsoY, 1, 2, new Color32(30, 120, 220, 255));
        }
        else if (f == Cast.Renato)
        {   // grisalho bronzeado, agasalho de técnico com listra azul-celeste, apito
            if (!side) { c.Rect(x + 2, torsoY + 3, 10, 1, new Color32(90, 180, 230, 255)); }
            if (front) { c.Set(x + 7, torsoY + 4, Pal.Gold); c.Set(x + 6, torsoY + 2, new Color32(200, 200, 200, 255)); c.Set(x + 7, torsoY + 3, new Color32(200, 200, 200, 255)); }
            if (!side && dir != 1) { c.Rect(x + 4 + ex, eyeY - 2, 2, 1, f.hair); c.Rect(x + 8 + ex, eyeY - 2, 2, 1, f.hair); }
        }
        else if (f == Cast.Saltitao)
        {   // iéti cinza de cabelo e barba brancos, camisa do Colorado com gola branca, braços fortes
            if (dir != 1) Beard(f.hair, 3);
            if (!side && dir != 1) { c.Rect(x + 4 + ex, eyeY - 1, 2, 1, f.hair); c.Rect(x + 8 + ex, eyeY - 1, 2, 1, f.hair); }
            if (front) { c.Rect(x + 5, torsoY, 4, 1, Pal.White); c.Rect(x + 3, torsoY + 3, 2, 2, Pal.White); }
            if (!side) { c.Rect(x - 1, torsoY + 2, 3, 5, f.skin); c.Rect(x + 12, torsoY + 2, 3, 5, Color32.Lerp(f.skin, Pal.Black, 0.25f)); }
            c.Rect(x + 2, legY, 10, 4, Pal.White);
        }
        else if (f == Cast.Acostinho)
        {   // óculos aviador dourado de lente escura, costeletas e o sorrisão de taxista
            var gold = new Color32(230, 190, 80, 255); var lens = new Color32(40, 50, 40, 255);
            if (!side) { c.Rect(x + 3 + ex, eyeY - 1, 8, 1, gold); c.Rect(x + 4 + ex, eyeY, 2, 2, lens); c.Rect(x + 8 + ex, eyeY, 2, 2, lens); c.Set(x + 4 + ex, eyeY, new Color32(120, 140, 110, 255)); c.Set(x + 8 + ex, eyeY, new Color32(120, 140, 110, 255)); }
            else { c.Rect(dir == 2 ? x + 3 : x + 8, eyeY, 3, 2, lens); c.Rect(dir == 2 ? x + 3 : x + 6, eyeY - 1, 5, 1, gold); }
            c.Rect(x + 3, headY + 2, 1, 3, f.hair); c.Rect(x + 10, headY + 2, 1, 3, f.hair);
            if (!side) { c.Rect(x + 6 + ex, eyeY + 3, 3, 1, Pal.White); c.Set(x + 5 + ex, eyeY + 3, new Color32(150, 50, 60, 255)); }
        }
        else if (f == Cast.Bebela)
        {   // cabelão loiro cacheado, boca vermelha, decote com estampa de oncinha
            c.Rect(x + 1, headY - 2, 12, 3, f.hair); c.Rect(x + 1, headY + 1, 2, 9, f.hair); c.Rect(x + 11, headY + 1, 2, 9, f.hair);
            for (int k = 0; k < 6; k++) c.Set(x + 2 + k * 2, headY - 2, Color32.Lerp(f.hair, Pal.White, 0.4f));
            if (!side) c.Rect(x + 6 + ex, eyeY + 3, 2, 1, new Color32(220, 30, 60, 255));
            for (int k = 0; k < 5; k++) c.Set(x + 3 + k * 2, torsoY + 2 + k % 3 * 2, new Color32(120, 40, 80, 255));
        }
        else if (f == Cast.Nene)
        {   // cabelo curto castanho, avental florido de dona de casa
            if (front) { c.Rect(x + 3, torsoY + 2, 8, legY - torsoY - 1, new Color32(250, 240, 220, 255)); c.Set(x + 5, torsoY + 4, Pal.Pink); c.Set(x + 8, torsoY + 6, Pal.Red); c.Set(x + 6, torsoY + 8, Pal.Pink); }
            c.Rect(x + 2, legY, 10, 4, f.shirt);
        }
        else if (f == Cast.Beicola)
        {   // cabelo tigelinha escuro com franja, óculos redondos grandes, jaqueta safári bege e camiseta branca
            c.Rect(x + 2, headY - 2, 10, 4, f.hair); c.Rect(x + 2, headY + 2, 2, 4, f.hair); c.Rect(x + 10, headY + 2, 2, 4, f.hair);
            if (!side) { c.Rect(x + 3 + ex, eyeY - 1, 3, 3, Pal.Black); c.Rect(x + 8 + ex, eyeY - 1, 3, 3, Pal.Black); c.Set(x + 4 + ex, eyeY, new Color32(200, 220, 240, 255)); c.Set(x + 9 + ex, eyeY, new Color32(200, 220, 240, 255)); c.Set(x + 6 + ex, eyeY, Pal.Black); c.Set(x + 7 + ex, eyeY, Pal.Black); }
            if (!side) { c.Rect(x + 5 + ex, eyeY + 3, 4, 1, Pal.White); c.Set(x + 4 + ex, eyeY + 3, new Color32(150, 50, 60, 255)); c.Set(x + 9 + ex, eyeY + 3, new Color32(150, 50, 60, 255)); }
            if (front) { c.Rect(x + 6, torsoY, 2, 4, Pal.White); c.Rect(x + 3, torsoY + 4, 3, 2, Color32.Lerp(f.shirt, Pal.Black, 0.2f)); c.Rect(x + 8, torsoY + 4, 3, 2, Color32.Lerp(f.shirt, Pal.Black, 0.2f)); c.Set(x + 4, torsoY + 4, Pal.Gold); c.Set(x + 9, torsoY + 4, Pal.Gold); }
        }
        else if (f == Cast.Tucao)
        {   // cabelo bagunçado, barba rala, camiseta de banda e a guitarra nas costas
            if (!side) { c.Rect(x + 4 + ex, eyeY + 4, 6, 1, f.hair); c.Set(x + 6, torsoY + 3, Pal.Red); c.Set(x + 7, torsoY + 4, Pal.Red); }
            Guitar(c, x, torsoY);
        }
        else if (f == Cast.Lineuzinho)
        {   // fiscal sanitário: camisa social, gravata, caneta no bolso, entradas no cabelo
            if (front) { c.Rect(x + 6, torsoY, 2, 6, Pal.Navy); c.Set(x + 4, torsoY + 2, Pal.Blue); }
            c.Set(x + 4, headY - 1, f.skin); c.Set(x + 9, headY - 1, f.skin);
        }
        else if (f == Cast.Caco)
        {   // terno escuro, camisa branca, gravata vermelha, topete pra trás
            if (front) { c.Rect(x + 5, torsoY, 4, 6, Pal.White); c.Rect(x + 6, torsoY + 1, 2, 5, Pal.Red); }
            c.Rect(x + 3, headY - 2, 7, 1, f.hair);
        }
        else if (f == Cast.Raimundo)
        {   // careca de cabelo branco dos lados, bigodão, paletó e gravata borboleta
            c.Rect(x + 2, headY + 1, 2, 5, f.hair); c.Rect(x + 10, headY + 1, 2, 5, f.hair);
            if (!side) c.Rect(x + 4 + ex, eyeY + 3, 6, 1, f.hair);
            if (front) { c.Rect(x + 5, torsoY, 4, 1, new Color32(200, 30, 40, 255)); c.Set(x + 6, torsoY + 1, Pal.White); c.Set(x + 7, torsoY + 1, Pal.White); }
        }
        else if (f == Cast.Vader)
        {   // capacete preto brilhante, grade da boca, capa e painel de luzes no peito
            var helm = new Color32(16, 16, 20, 255);
            c.Rect(x + 1, headY - 2, 12, 9, helm); c.Rect(x, headY + 5, 14, 3, helm);
            c.Rect(x + 4, headY - 1, 2, 3, new Color32(90, 90, 110, 255));
            if (!side) { c.Rect(x + 4 + ex, eyeY, 2, 2, new Color32(60, 60, 70, 255)); c.Rect(x + 8 + ex, eyeY, 2, 2, new Color32(60, 60, 70, 255)); c.Rect(x + 5 + ex, eyeY + 3, 4, 3, new Color32(70, 70, 80, 255)); for (int k = 0; k < 2; k++) c.Rect(x + 6 + ex + k * 2, eyeY + 3, 1, 3, Pal.Black); }
            c.Rect(x - 1, torsoY, 2, legY - torsoY + 3, helm); c.Rect(x + 13, torsoY, 2, legY - torsoY + 3, helm);
            if (front) { c.Rect(x + 5, torsoY + 3, 4, 3, new Color32(60, 60, 70, 255)); c.Set(x + 5, torsoY + 4, Pal.Red); c.Set(x + 7, torsoY + 4, Pal.Green); c.Set(x + 6, torsoY + 5, new Color32(80, 140, 255, 255)); c.Rect(x + 3, legY - 2, 8, 1, new Color32(120, 120, 130, 255)); }
        }
        else if (f == Cast.Batman)
        {   // capuz com orelhas, máscara até o nariz, símbolo amarelo, cinto de utilidades e capa
            var cowl = new Color32(36, 36, 42, 255);
            c.Rect(x + 3, headY - 1, 8, 6, cowl); c.Rect(x + 3, headY - 4, 1, 3, cowl); c.Rect(x + 9, headY - 4, 1, 3, cowl);
            c.Rect(x + 3, headY + 2, 1, 6, cowl); c.Rect(x + 10, headY + 2, 1, 6, cowl);
            if (!side) { c.Set(x + 5 + ex, eyeY, Pal.White); c.Set(x + 8 + ex, eyeY, Pal.White); c.Rect(x + 6 + ex, eyeY + 3, 2, 1, new Color32(120, 60, 60, 255)); }
            c.Rect(x - 1, torsoY, 2, legY - torsoY + 4, new Color32(20, 20, 26, 255)); c.Rect(x + 13, torsoY, 2, legY - torsoY + 4, new Color32(20, 20, 26, 255));
            if (front) { c.Rect(x + 4, torsoY + 2, 6, 3, Pal.Gold); c.Rect(x + 5, torsoY + 3, 4, 1, Pal.Black); c.Set(x + 4, torsoY + 3, Pal.Black); c.Set(x + 9, torsoY + 3, Pal.Black); }
            c.Rect(x + 2, legY - 2, 10, 2, Pal.Gold);
        }
        else if (f == Cast.Coringa)
        {   // cabelo verde desgrenhado, olhos borrados de preto, sorriso vermelho, terno roxo e colete verde
            for (int k = 0; k < 5; k++) c.Rect(x + 2 + k * 2, headY - 2 - k % 2, 2, 3, f.hair);
            c.Rect(x + 1, headY + 1, 2, 6, f.hair); c.Rect(x + 11, headY + 1, 2, 6, f.hair);
            if (!side) { c.Rect(x + 4 + ex, eyeY - 1, 2, 3, Pal.Black); c.Rect(x + 8 + ex, eyeY - 1, 2, 3, Pal.Black); c.Set(x + 5 + ex, eyeY, Pal.White); c.Set(x + 8 + ex, eyeY, Pal.White);
                c.Rect(x + 4 + ex, eyeY + 3, 6, 1, new Color32(200, 30, 40, 255)); c.Set(x + 3 + ex, eyeY + 2, new Color32(200, 30, 40, 255)); c.Set(x + 10 + ex, eyeY + 2, new Color32(200, 30, 40, 255)); }
            if (front) { c.Rect(x + 4, torsoY, 6, legY - torsoY - 1, new Color32(60, 120, 50, 255)); c.Rect(x + 6, torsoY, 2, 4, new Color32(120, 140, 200, 255)); }
        }
        else if (f == Cast.Superman)
        {   // cachinho na testa, capa vermelha, S no peito, cinto amarelo e botas vermelhas
            c.Set(x + 6, headY + 1, f.hair); c.Set(x + 7, headY + 2, f.hair);
            var red = new Color32(200, 30, 40, 255);
            c.Rect(x - 1, torsoY, 2, legY - torsoY + 5, red); c.Rect(x + 13, torsoY, 2, legY - torsoY + 5, red);
            if (dir == 1) c.Rect(x + 1, torsoY, 12, legY - torsoY + 6, red);
            if (front) { c.Rect(x + 4, torsoY + 1, 6, 4, red); c.Rect(x + 5, torsoY + 2, 4, 2, Pal.Gold); c.Rect(x + 6, torsoY + 2, 2, 1, red); c.Rect(x + 5, torsoY + 3, 2, 1, red); }
            c.Rect(x + 2, legY - 1, 10, 1, Pal.Gold);
            c.Rect(x + 2, py - 5, 10, 2, red);
        }
        else if (f == Cast.Pinguim)
        {   // cartola, monóculo, nariz pontudo, smoking com colete roxo, guarda-chuva na mão
            c.Rect(x + 3, headY - 5, 8, 5, Pal.Black); c.Rect(x + 1, headY - 1, 12, 1, Pal.Black); c.Rect(x + 3, headY - 2, 8, 1, new Color32(110, 40, 120, 255));
            if (!side) { c.Rect(x + 4 + ex, eyeY - 1, 3, 3, new Color32(220, 220, 230, 255)); c.Set(x + 5 + ex, eyeY, Pal.Black); c.Rect(x + 6 + ex, eyeY + 1, 2, 3, Color32.Lerp(f.skin, Pal.Red, 0.25f)); }
            else c.Rect(dir == 2 ? x + 1 : x + 11, eyeY + 1, 2, 1, Color32.Lerp(f.skin, Pal.Red, 0.25f));
            if (front) { c.Rect(x + 5, torsoY, 4, legY - torsoY - 1, new Color32(110, 40, 120, 255)); c.Rect(x + 6, torsoY, 2, 2, Pal.White); c.Rect(x + 6, torsoY + 1, 2, 1, Pal.Black); }
            c.Rect(x + 1, legY - 3, 12, 2, f.shirt);
            c.Rect(x + 14, torsoY - 2, 1, legY - torsoY + 8, Pal.Black); c.Rect(x + 13, torsoY - 3, 3, 1, Pal.Black);
        }
        else if (f == Cast.Ras)
        {   // cabelo grisalho para trás com mechas brancas nas têmporas, barba em V, manto verde e dourado
            c.Rect(x + 3, headY - 1, 8, 3, f.hair); c.Set(x + 3, headY + 2, Pal.White); c.Set(x + 10, headY + 2, Pal.White);
            if (!side) Beard(new Color32(80, 70, 66, 255), 2);
            c.Rect(x - 1, torsoY, 2, legY - torsoY + 5, new Color32(20, 50, 40, 255)); c.Rect(x + 13, torsoY, 2, legY - torsoY + 5, new Color32(20, 50, 40, 255));
            if (front) { c.Rect(x + 6, torsoY, 2, legY - torsoY, Pal.Gold); c.Rect(x + 4, torsoY, 1, 4, Pal.Gold); c.Rect(x + 9, torsoY, 1, 4, Pal.Gold); }
            c.Rect(x + 2, legY - 2, 10, 1, Pal.Gold);
        }
        else if (f == Cast.Harley)
        {   // maria-chiquinhas loiras com pontas rosa e azul, rímel borrado, camiseta e short vermelho e azul
            c.Rect(x + 3, headY - 1, 8, 3, f.hair);
            c.Rect(x, headY + 1, 3, 6, f.hair); c.Rect(x, headY + 5, 3, 3, new Color32(240, 90, 150, 255));
            c.Rect(x + 11, headY + 1, 3, 6, f.hair); c.Rect(x + 11, headY + 5, 3, 3, new Color32(70, 130, 230, 255));
            if (!side) { c.Set(x + 5 + ex, eyeY + 1, new Color32(70, 130, 230, 255)); c.Set(x + 8 + ex, eyeY + 1, new Color32(240, 90, 150, 255)); c.Rect(x + 6 + ex, eyeY + 3, 2, 1, new Color32(220, 30, 60, 255)); }
            if (front) { c.Rect(x + 4, torsoY + 2, 3, 3, new Color32(220, 30, 60, 255)); c.Rect(x + 7, torsoY + 2, 3, 3, new Color32(50, 80, 200, 255)); }
            c.Rect(x + 3, legY, 4, 3, new Color32(220, 30, 60, 255)); c.Rect(x + 7, legY, 4, 3, new Color32(50, 80, 200, 255));
        }
        else if (f == Cast.DuasCaras)
        {   // metade do rosto queimada, terno metade cinza metade branco, moeda na mão
            var burn = new Color32(150, 60, 70, 255);
            if (dir != 2) { c.Rect(x + 7, headY + 1, 4, 7, burn); c.Set(x + 8, eyeY, Pal.Gold); c.Rect(x + 7, headY - 1, 4, 2, new Color32(220, 220, 220, 255)); }
            c.Rect(x + 7, torsoY, 5, legY - torsoY, new Color32(230, 230, 226, 255));
            if (front) { c.Rect(x + 6, torsoY, 1, 5, new Color32(170, 30, 50, 255)); c.Set(x + 13, torsoY + 7, Pal.Gold); }
        }
        else if (f == Cast.Strange)
        {   // careca com barba curta grisalha, óculos redondos brilhando, jaleco branco sobre colete escuro
            if (!side) { c.Rect(x + 4 + ex, eyeY, 2, 2, new Color32(230, 240, 255, 255)); c.Rect(x + 8 + ex, eyeY, 2, 2, new Color32(230, 240, 255, 255)); c.Rect(x + 6 + ex, eyeY, 2, 1, Pal.Black); Beard(f.hair, 2); }
            if (front) { c.Rect(x + 5, torsoY, 4, legY - torsoY - 1, new Color32(60, 60, 66, 255)); c.Rect(x + 6, torsoY, 2, 3, new Color32(150, 30, 40, 255)); }
            c.Rect(x + 1, legY - 1, 12, 3, f.shirt);
        }
        else if (f == Cast.Jason)
        {   // capacete vermelho do Capuz, jaqueta marrom de couro, morcego vermelho no peito
            var red = new Color32(170, 20, 30, 255);
            c.Rect(x + 3, headY - 1, 8, 9, red); c.Rect(x + 3, headY + 6, 8, 2, Color32.Lerp(red, Pal.Black, 0.35f));
            if (!side) c.Rect(x + 4 + ex, eyeY, 6, 1, Pal.White);
            c.Rect(x + 1, torsoY, 3, legY - torsoY, new Color32(90, 56, 34, 255)); c.Rect(x + 10, torsoY, 3, legY - torsoY, new Color32(90, 56, 34, 255));
            if (front) { c.Rect(x + 5, torsoY + 2, 4, 2, red); c.Set(x + 4, torsoY + 1, red); c.Set(x + 9, torsoY + 1, red); }
        }
        else if (f == Cast.Croc)
        {   // pele escamosa verde, focinho comprido, dentes à mostra, bermuda rasgada, corpo largo
            var scale = Color32.Lerp(f.skin, Pal.Black, 0.3f);
            for (int k = 0; k < 6; k++) c.Set(x + 3 + (k * 3) % 8, headY + 1 + k, scale);
            for (int k = 0; k < 8; k++) c.Set(x + 2 + (k * 5) % 10, torsoY + 1 + k % 6, scale);
            if (!side) { c.Rect(x + 4 + ex, eyeY + 2, 6, 3, f.skin); c.Rect(x + 4 + ex, eyeY + 3, 6, 1, Pal.White); c.Set(x + 5 + ex, eyeY, Pal.Gold); c.Set(x + 8 + ex, eyeY, Pal.Gold); }
            else { c.Rect(dir == 2 ? x : x + 10, eyeY + 2, 4, 3, f.skin); c.Rect(dir == 2 ? x : x + 10, eyeY + 3, 4, 1, Pal.White); }
            c.Rect(x + 1, torsoY, 1, 6, f.skin); c.Rect(x + 12, torsoY, 1, 6, f.skin);
            c.Set(x + 4, legY + 2, f.skin); c.Set(x + 9, legY + 3, f.skin);
        }
        else if (f == Cast.Catwoman)
        {   // capuz de couro com orelhas de gato, óculos de proteção, zíper prateado, chicote enrolado
            c.Rect(x + 3, headY - 1, 8, 4, f.shirt); c.Set(x + 3, headY - 2, f.shirt); c.Set(x + 4, headY - 3, f.shirt); c.Set(x + 10, headY - 2, f.shirt); c.Set(x + 9, headY - 3, f.shirt);
            c.Rect(x + 3, headY + 3, 1, 4, f.shirt); c.Rect(x + 10, headY + 3, 1, 4, f.shirt);
            if (!side) { c.Rect(x + 4 + ex, eyeY - 1, 6, 2, new Color32(60, 70, 90, 255)); c.Set(x + 5 + ex, eyeY - 1, new Color32(160, 200, 230, 255)); c.Set(x + 8 + ex, eyeY - 1, new Color32(160, 200, 230, 255)); c.Rect(x + 6 + ex, eyeY + 3, 2, 1, new Color32(170, 30, 50, 255)); }
            if (front) { c.Rect(x + 6, torsoY, 1, legY - torsoY, new Color32(190, 190, 200, 255)); c.Rect(x + 5, torsoY, 3, 2, f.skin); }
            c.Rect(x + 12, legY - 3, 3, 3, new Color32(70, 50, 40, 255));
        }
        else if (f == Cast.Flash)
        {   // capuz vermelho com raios dourados nas orelhas, rosto à mostra, raio no peito, botas douradas
            c.Rect(x + 3, headY - 1, 8, 4, f.shirt); c.Rect(x + 3, headY + 3, 1, 5, f.shirt); c.Rect(x + 10, headY + 3, 1, 5, f.shirt);
            c.Rect(x + 4, eyeY - 1, 6, 1, f.shirt);
            c.Rect(x + 1, headY + 3, 2, 2, Pal.Gold); c.Rect(x + 11, headY + 3, 2, 2, Pal.Gold); c.Set(x, headY + 2, Pal.Gold); c.Set(x + 13, headY + 2, Pal.Gold);
            if (front) { c.Circle(x + 7, torsoY + 3, 2.5f, new Color32(240, 230, 200, 255)); c.Set(x + 7, torsoY + 2, Pal.Gold); c.Set(x + 6, torsoY + 3, Pal.Gold); c.Set(x + 7, torsoY + 4, Pal.Gold); }
            c.Rect(x + 2, py - 5, 10, 2, Pal.Gold);
        }
        else if (f == Cast.Sabotage)
        {   // dreads espetados, óculos espelhados amarelos, camisa branca aberta no peito, bigode fino
            for (int k = 0; k < 6; k++) { c.Rect(x + 1 + k * 2, headY - 4 + k % 2, 1, 4, f.hair); }
            c.Rect(x, headY + 1, 1, 4, f.hair); c.Rect(x + 13, headY + 1, 1, 4, f.hair);
            if (!side) { c.Rect(x + 3 + ex, eyeY, 8, 2, new Color32(250, 220, 40, 255)); c.Set(x + 4 + ex, eyeY, new Color32(80, 200, 255, 255)); c.Set(x + 9 + ex, eyeY, new Color32(80, 200, 255, 255)); }
            if (front) { c.Rect(x + 5, torsoY, 4, legY - torsoY - 1, f.skin); c.Rect(x + 5, torsoY + 3, 1, 4, Pal.Black); }
        }
        else if (f == Cast.Rey)
        {   // franja lisa caindo de lado, bronzeado, pijama cirúrgico marrom, estetoscópio, relógio dourado
            c.Rect(x + 2, headY - 1, 9, 3, f.hair); c.Rect(x + 7, headY + 2, 4, 1, f.hair);
            if (!side) c.Rect(x + 5 + ex, eyeY + 3, 4, 1, Pal.White);
            if (front) { c.Rect(x + 6, torsoY, 2, 3, f.skin); var st = new Color32(170, 170, 180, 255); c.Set(x + 4, torsoY + 1, st); c.Set(x + 4, torsoY + 2, st); c.Set(x + 4, torsoY + 3, st); c.Set(x + 9, torsoY + 1, st); c.Set(x + 9, torsoY + 2, st); c.Set(x + 9, torsoY + 4, st); c.Rect(x + 9, torsoY + 5, 2, 2, st); c.Set(x + 12, torsoY + 6, Pal.Gold); }
        }
        else if (f == Cast.Mion)
        {   // cabelo cacheado volumoso, barba cheia grisalha, camiseta preta
            if (dir != 1) Beard(new Color32(110, 104, 100, 255), 2);
            if (dir != 1) { c.Set(x + 4 + ex, eyeY + 4, new Color32(200, 200, 196, 255)); c.Set(x + 9 + ex, eyeY + 4, new Color32(200, 200, 196, 255)); }
            c.Rect(x + 1, headY - 2, 12, 2, f.hair); for (int k = 0; k < 6; k++) c.Set(x + 2 + k * 2, headY - 3, f.hair);
        }
    }

    static void Guitar(PixelCanvas c, int x, int torsoY)
    {
        var body = new Color32(200, 40, 40, 255);
        c.Rect(x + 10, torsoY + 4, 4, 4, body); c.Rect(x + 11, torsoY - 4, 1, 8, new Color32(110, 70, 40, 255)); c.Set(x + 11, torsoY - 5, Pal.Black);
    }

    /// <summary>Mordecai: gaio-azul alto e magro, peito branco, máscara preta, bico cinza e topete.</summary>
    static void BlueJay(PixelCanvas c, Face f, int px, int py, int dir, float walk)
    {
        bool moving = walk > 0; float ph = walk * 10f;
        int legA = moving ? Mathf.RoundToInt(Mathf.Sin(ph) * 2f) : 0;
        int bob = moving ? Mathf.RoundToInt(Mathf.Abs(Mathf.Sin(ph))) : 0;
        bool blink = Mathf.Repeat(Time.time, 3.1f) < 0.12f;
        var ol = new Color32(24, 14, 22, 255); var blue = f.skin; var dark = f.hair; var white = new Color32(236, 240, 250, 255); var leg = new Color32(60, 60, 70, 255);
        int x = px - 6, top = py - 36 - bob;
        c.Rect(px - 6, py - 1, 12, 2, new Color32(0, 0, 0, 80));
        // pernas finas e longas, pés de três dedos
        c.Rect(px - 3 + legA, top + 22, 1, py - top - 23, leg); c.Rect(px + 2 - legA, top + 22, 1, py - top - 23, leg);
        c.Rect(px - 5 + legA, py - 2, 4, 1, leg); c.Rect(px + 1 - legA, py - 2, 4, 1, leg);
        // corpo: contorno, azul, peito branco, faixas brancas nas "mãos"
        c.Rect(x + 1, top + 9, 10, 14, ol); c.Rect(x + 2, top + 10, 8, 12, blue);
        if (dir != 1) c.Rect(x + 4, top + 10, 4, 10, white);
        c.Rect(x + 2, top + 20, 8, 2, dark);
        int armA = moving ? Mathf.RoundToInt(Mathf.Sin(ph) * 1.5f) : 0;
        c.Rect(x, top + 11 + armA, 2, 9, blue); c.Rect(x + 10, top + 11 - armA, 2, 9, dark);
        c.Rect(x, top + 16 + armA, 2, 1, white); c.Rect(x + 10, top + 16 - armA, 2, 1, white);
        // cabeça com topete
        c.Rect(x + 1, top + 1, 10, 9, ol); c.Rect(x + 2, top + 2, 8, 7, blue);
        c.Rect(x + 5, top - 4, 3, 6, blue); c.Rect(x + 6, top - 6, 2, 3, blue); c.Rect(x + 4, top - 2, 1, 3, blue);
        if (dir == 1) return;
        int fx = dir == 2 ? -2 : dir == 3 ? 2 : 0;
        c.Rect(x + 2 + fx, top + 4, 8, 2, Pal.Black); // máscara
        if (!blink) { c.Rect(x + 3 + fx, top + 3, 2, 3, Pal.White); c.Rect(x + 7 + fx, top + 3, 2, 3, Pal.White); c.Set(x + 4 + fx, top + 4, Pal.Black); c.Set(x + 7 + fx, top + 4, Pal.Black); }
        var beak = new Color32(70, 74, 84, 255);
        if (dir == 2) c.Rect(x - 4, top + 6, 6, 2, beak);
        else if (dir == 3) c.Rect(x + 10, top + 6, 6, 2, beak);
        else { c.Rect(x + 4, top + 6, 4, 2, beak); c.Set(x + 5, top + 8, beak); }
    }

    /// <summary>Rigby: guaxinim baixinho, marrom, máscara preta com olhos grandes, rabo listrado.</summary>
    static void Raccoon(PixelCanvas c, Face f, int px, int py, int dir, float walk)
    {
        bool moving = walk > 0; float ph = walk * 12f;
        int legA = moving ? Mathf.RoundToInt(Mathf.Sin(ph) * 1.5f) : 0;
        int bob = moving ? Mathf.RoundToInt(Mathf.Abs(Mathf.Sin(ph))) : 0;
        var ol = new Color32(24, 14, 22, 255); var fur = f.skin; var dark = f.hair; var belly = new Color32(196, 170, 130, 255);
        int x = px - 6, top = py - 20 - bob;
        c.Rect(px - 6, py - 1, 12, 2, new Color32(0, 0, 0, 80));
        // rabo listrado balançando
        int tw = Mathf.RoundToInt(Mathf.Sin(Time.time * 4f) * 1.5f);
        int tx = dir == 3 ? x - 4 : x + 10;
        for (int k = 0; k < 7; k++) c.Rect(tx + (k > 3 ? tw : 0), top + 14 - k * 2, 4, 2, k % 2 == 0 ? fur : dark);
        // pernas e corpo
        c.Rect(px - 3 + legA, py - 4, 2, 3, dark); c.Rect(px + 1 - legA, py - 4, 2, 3, dark);
        c.Rect(x + 1, top + 8, 10, 9, ol); c.Rect(x + 2, top + 9, 8, 7, fur);
        if (dir != 1) c.Rect(x + 4, top + 10, 4, 6, belly);
        c.Rect(x, top + 10, 2, 4, fur); c.Rect(x + 10, top + 10, 2, 4, dark);
        // cabeça com orelhas e focinho
        c.Rect(x + 1, top, 10, 9, ol); c.Rect(x + 2, top + 1, 8, 7, fur);
        c.Rect(x + 2, top - 2, 2, 3, dark); c.Rect(x + 8, top - 2, 2, 3, dark);
        if (dir == 1) { c.Rect(x + 2, top + 3, 8, 1, dark); return; }
        int fx = dir == 2 ? -1 : dir == 3 ? 1 : 0;
        c.Rect(x + 2 + fx, top + 2, 8, 3, Pal.Black);
        bool blink = Mathf.Repeat(Time.time + 1.3f, 2.9f) < 0.12f;
        if (!blink) { c.Rect(x + 3 + fx, top + 2, 2, 2, Pal.White); c.Rect(x + 7 + fx, top + 2, 2, 2, Pal.White); c.Set(x + 4 + fx, top + 3, Pal.Black); c.Set(x + 7 + fx, top + 3, Pal.Black); }
        c.Rect(x + 4 + fx * 3, top + 5, 4, 2, belly); c.Rect(x + 5 + fx * 4, top + 5, 2, 1, Pal.Black);
        c.Set(x + 6 + fx * 3, top + 7, new Color32(200, 60, 70, 255));
    }

    static void DrawHair(PixelCanvas c, HairStyle style, Color32 hair, Color32 light, int x, int y, int dir)
    {
        bool back = dir == 1;
        switch (style)
        {
            case HairStyle.Bald:
                c.Rect(x + 3, y + 3, 1, 3, hair); c.Rect(x + 10, y + 3, 1, 3, hair);
                c.Set(x + 5, y + 1, Color32.Lerp(hair, Pal.White, 0.8f));
                if (back) c.Rect(x + 3, y + 5, 8, 2, hair);
                break;
            case HairStyle.Curly:
                c.Rect(x + 2, y - 1, 10, 4, hair); c.Rect(x + 2, y + 3, 2, 6, hair); c.Rect(x + 10, y + 3, 2, 6, hair);
                for (int k = 0; k < 5; k++) c.Set(x + 3 + k * 2, y - 1, light);
                if (back) c.Rect(x + 3, y, 8, 8, hair);
                break;
            case HairStyle.Bun:
                c.Rect(x + 3, y, 8, 3, hair); c.Rect(x + 5, y - 3, 4, 3, hair); c.Set(x + 6, y - 3, light);
                if (back) c.Rect(x + 3, y, 8, 6, hair);
                break;
            case HairStyle.Cap:
                c.Rect(x + 2, y - 1, 10, 4, hair); c.Rect(x + 3, y - 1, 3, 1, light);
                if (!back) c.Rect(dir == 2 ? x : dir == 3 ? x + 9 : x + 3, y + 2, dir >= 2 ? 5 : 8, 1, Color32.Lerp(hair, Pal.Black, 0.35f));
                if (back) c.Rect(x + 3, y + 3, 8, 3, Color32.Lerp(hair, Pal.Black, 0.2f));
                break;
            case HairStyle.Spiky:
                c.Rect(x + 3, y - 1, 8, 3, hair);
                for (int k = 0; k < 4; k++) { c.Rect(x + 3 + k * 2, y - 3 - k % 2, 1, 3, hair); c.Set(x + 3 + k * 2, y - 3 - k % 2, light); }
                c.Rect(x + 2, y + 1, 1, 4, hair); c.Rect(x + 11, y + 1, 1, 4, hair);
                if (back) c.Rect(x + 3, y, 8, 6, hair);
                break;
            case HairStyle.Swept:
                c.Rect(x + 2, y - 2, 10, 4, hair); c.Rect(x + 1, y - 1, 2, 3, hair); c.Rect(x + 11, y - 1, 2, 3, hair);
                c.Rect(x + 3, y - 2, 6, 1, light); c.Rect(x + 2, y + 2, 1, 4, hair); c.Rect(x + 11, y + 2, 1, 4, hair);
                if (back) c.Rect(x + 3, y, 8, 7, hair);
                break;
            case HairStyle.Long:
                c.Rect(x + 2, y - 1, 10, 3, hair); c.Rect(x + 2, y + 2, 2, 9, hair); c.Rect(x + 10, y + 2, 2, 9, hair);
                c.Rect(x + 4, y - 1, 4, 1, light);
                if (back) c.Rect(x + 3, y, 8, 11, hair);
                break;
            case HairStyle.Slick:
                c.Rect(x + 3, y - 1, 8, 3, hair); c.Rect(x + 3, y - 1, 3, 1, light); c.Rect(x + 2, y + 1, 1, 4, hair); c.Rect(x + 11, y + 1, 1, 4, hair);
                if (back) c.Rect(x + 3, y, 8, 7, hair);
                break;
            default:
                c.Rect(x + 3, y - 1, 8, back ? 7 : 3, hair); c.Set(x + 4, y - 1, light);
                if (!back) { c.Set(x + 3, y + 2, hair); c.Set(x + 10, y + 2, hair); }
                break;
        }
    }

    void DrawHud(PixelCanvas c)
    {
        c.Rect(0, 0, 320, 14, Pal.A(Pal.Black, 200));
        c.Text("PASTEIS R$ " + Game.I.Money + "/" + Game.Goal, 4, 4, Pal.Lime, 1, true);
        c.Text("CAIXINHA R$ " + Game.I.TaxiCash, 96, 4, Pal.Gold, 1, true);
        string goal = "BAR: FASE " + (stage + 1) + "/" + Game.Stages.Length;
        c.Text(goal, 316 - PixelCanvas.TextWidth(PixelCanvas.Clean(goal)), 4, Pal.White, 1, true);
        for (int k = 0; k < Game.I.PendingPowers.Count; k++) Art.PowerIcon(c, Game.I.PendingPowers[k], 186 + k * 12, 7, t);

        string prompt = null;
        var npc = NearNpc();
        if (npc != null) prompt = "E: FALAR COM " + npc.face.name;
        else { var pl = NearPlace(); if (pl != null) prompt = pl.prompt; }
        if (prompt != null)
        {
            int w = PixelCanvas.TextWidth(PixelCanvas.Clean(prompt)) + 12;
            c.Box(160 - w / 2, 164, w, 13, Pal.Navy, Pal.Yellow);
            c.TextCenter(prompt, 160, 168, Pal.Yellow, 1);
        }
        else c.TextCenter(Rider.Hint, 160, 170, Pal.A(Pal.White, 220), 1);

        if (Input.GetKey(KeyCode.Tab)) Missions.Draw(c);

        if (toastTime > 0)
        {
            int w = PixelCanvas.TextWidth(PixelCanvas.Clean(toast)) + 12;
            c.Box(160 - w / 2, 34, w, 13, Pal.DarkRed, Pal.Gold);
            c.TextCenter(toast, 160, 38, Pal.Gold, 1);
        }
    }
}
