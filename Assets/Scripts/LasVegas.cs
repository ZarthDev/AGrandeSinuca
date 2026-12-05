using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Terceiro mundo: o Strip de Las Vegas à noite. De cima para baixo: cassinos com neon,
/// calçada, avenida e o bulevar com palmeiras e a fonte dançante.
/// Tem a loja de tacos, o cassino (caça-níquel), a Mega Arena (campeonato internacional),
/// o palco de rap do Sabotage, o salão do Superman, a garagem do Batmóvel e o aeroporto.
/// </summary>
public class LasVegas : IScreen, IPausable
{
    const int WorldW = 1300, WorldH = 300;
    const int SidewalkTop = 142, RoadTop = 156, RoadBottom = 186;
    const float Speed = 66f;

    public const string Rap = "rap", FlashKey = "flash", SupermanKey = "superman";

    class Place { public string prompt; public Vector2 door; public System.Action action; }
    class Npc { public Face face; public Vector2 p; public Task task; public System.Func<List<Beat>> talk; }

    readonly List<RectInt> solids = new List<RectInt>();
    readonly List<Place> places = new List<Place>();
    readonly List<Npc> npcs = new List<Npc>();

    Vector2 pos = new Vector2(1150, 170);
    int facing;
    float t, walkT;
    bool moving;
    Vector2 cam;
    string toast; float toastTime;

    static Face A => Cast.Acostinho;

    public LasVegas()
    {
        Art.World = 2;
        Art.Batmobile = PlayerPrefs.GetInt("carro", 0) == 1 && Game.I.QuestDone("batmovel");
        Build(); Follow();
    }

    public void DebugMoveTo(float x, float y) { pos = new Vector2(x, y); Follow(); }
    public void DebugTalkNearest() { var n = NearNpc(); if (n != null) Talk(n.talk()); }

    void Build()
    {
        solids.Add(new RectInt(0, 0, WorldW, SidewalkTop - 2));   // fachadas
        solids.Add(new RectInt(560, 236, 120, 30));                // fonte
        solids.Add(new RectInt(394, 196, 52, 20));                 // Porsche no pedestal
        solids.Add(new RectInt(300, 164, 46, 20));                 // táxi estacionado

        places.Add(new Place { door = new Vector2(80, SidewalkTop + 4), prompt = "E: TACOS DO STRIP", action = () => Game.I.SetScreen(new CueShop(Show, 2)) });
        places.Add(new Place { door = new Vector2(230, SidewalkTop + 4), prompt = "E: PALACIO NEON CASSINO (CACA-NIQUEL)", action = () => Game.I.SetScreen(new Casino(Show)) });
        places.Add(new Place { door = new Vector2(420, SidewalkTop + 4), prompt = ArenaPrompt(), action = Arena });
        places.Add(new Place { door = new Vector2(620, SidewalkTop + 4), prompt = "E: PALCO DO STRIP", action = () => Talk(TalkSabotage()) });
        places.Add(new Place { door = new Vector2(800, SidewalkTop + 4), prompt = "E: SALAO ESTRELA", action = () => Talk(TalkSuperman()) });
        places.Add(new Place { door = new Vector2(960, SidewalkTop + 4), prompt = "E: GARAGEM", action = Garagem });
        places.Add(new Place { door = new Vector2(1150, SidewalkTop + 4), prompt = "E: AEROPORTO (VOLTAR PRO BRASIL)", action = Aeroporto });
        places.Add(new Place { door = new Vector2(323, 188), prompt = "E: TURNO DE TAXI NO STRIP", action = () => Game.I.SetScreen(new TaxiRide(Show)) });

        npcs.Add(new Npc { face = Cast.Sabotage, p = new Vector2(650, 152), task = Task.Guitarra, talk = TalkSabotage });
        npcs.Add(new Npc { face = Cast.Superman, p = new Vector2(830, 152), task = Task.Taco, talk = TalkSuperman });
        npcs.Add(new Npc { face = Cast.Flash, p = new Vector2(370, 200), task = Task.None, talk = TalkFlash });
        npcs.Add(new Npc { face = Cast.Rey, p = new Vector2(500, 240), task = Task.None, talk = TalkRey });
        npcs.Add(new Npc { face = Cast.Bebela, p = new Vector2(720, 252), task = Task.None, talk = TalkBebela });
        if (Game.I.IntlStage > 0) npcs.Add(new Npc { face = Cast.Vader, p = new Vector2(150, 236), task = Task.None, talk = TalkVader });
        if (Game.I.GameFinished) npcs.Add(new Npc { face = Cast.Batman, p = new Vector2(1000, 244), task = Task.None, talk = TalkBatman });
    }

    static string ArenaPrompt()
    {
        var g = Game.I;
        if (g.IntlStage < Game.Internacional.Length) return "E: MEGA ARENA - INTERNACIONAL (" + Game.Internacional[g.IntlStage].title + ")";
        return g.GameFinished ? "E: MEGA ARENA - TORNEIO DOS CAMPEOES (REVANCHE)" : "E: MEGA ARENA";
    }

    void Show() => Game.I.SetScreen(this);
    void Talk(List<Beat> beats) => Game.I.SetScreen(new Cutscene(beats, Show));
    void Toast(string s) { toast = s; toastTime = 3f; }

    // ---------------- Atualização ----------------

    public void Update(float dt)
    {
        t += dt; toastTime -= dt;
        Game.I.Music.Play(Song.Vegas, 0.75f, true);
        Art.World = 2;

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
        Follow();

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

    void Follow()
    {
        cam.x = Mathf.Clamp(pos.x - 160, 0, WorldW - 320);
        cam.y = Mathf.Clamp(pos.y - 110, 0, WorldH - 180);
    }

    void Move(Vector2 d)
    {
        var next = pos + d;
        if (next.x < 6 || next.x > WorldW - 6 || next.y > WorldH - 4) return;
        var box = new RectInt((int)(next.x - 4), (int)(next.y - 3), 8, 4);
        foreach (var s in solids) if (s.Overlaps(box)) return;
        foreach (var n in npcs) if (new RectInt((int)n.p.x - 4, (int)n.p.y - 3, 8, 4).Overlaps(box)) return;
        pos = next;
    }

    Npc NearNpc()
    {
        foreach (var n in npcs) if ((n.p - pos).sqrMagnitude < 18 * 18) return n;
        return null;
    }

    Place NearPlace()
    {
        foreach (var p in places) if ((p.door - pos).sqrMagnitude < 18 * 18) return p;
        return null;
    }

    // ---------------- Lugares ----------------

    void Arena()
    {
        var g = Game.I;
        if (g.IntlStage < Game.Internacional.Length) { g.StartInternacional(); return; }
        if (!g.GameFinished) { g.PlayBatcave(); return; }
        var ask = new Beat(Bg.Arena, A, null, null, "TORNEIO DOS CAMPEOES: os rivais voltaram, mais afiados. Cada vitoria vale caixinha. Contra quem?");
        ask.Ask(
            new Choice("Darth Vader (R$ 300)", () => Cutscene.After = () => g.StartRevanche(0)),
            new Choice("Doctor Rey (R$ 450)", () => Cutscene.After = () => g.StartRevanche(1)),
            new Choice("Coringa, fugido do Arkham (R$ 600)", () => Cutscene.After = () => g.StartRevanche(2)),
            new Choice("Revanche com o Batman", () => Cutscene.After = g.PlayBatcave),
            new Choice("Agora nao."));
        Talk(new List<Beat> { ask });
    }

    void Garagem()
    {
        if (!Game.I.QuestDone("batmovel"))
        {
            Talk(new List<Beat> { new Beat(Bg.Vegas, A, null, null, "GARAGEM DO STRIP. Uma vaga enorme, vazia, com uma placa: 'RESERVADO PARA VEICULO ESPECIAL'.") });
            return;
        }
        bool bat = PlayerPrefs.GetInt("carro", 0) == 1;
        if (!Game.I.Testing) { PlayerPrefs.SetInt("carro", bat ? 0 : 1); PlayerPrefs.Save(); }
        Art.Batmobile = !bat;
        Toast(Art.Batmobile ? "AGORA VOCE DIRIGE O BATMOVEL!" : "DE VOLTA AO TAXI AMARELO");
        Game.I.Sfx.Play(Game.I.Sfx.power);
    }

    void Aeroporto()
    {
        var ask = new Beat(Bg.Vegas, A, null, null, "AEROPORTO DE LAS VEGAS. Voos diretos para o Rio, com escala no pastel da rodoviaria.");
        ask.Ask(
            new Choice("Voltar para Copacabana", () => Cutscene.After = Game.I.GoToCopacabana),
            new Choice("Voltar para o bairro", () => Cutscene.After = () => Game.I.GoToBairro(Game.Stages.Length - 1)),
            new Choice(Game.I.GameFinished ? "Batwing para o Asilo Arkham" : "Asilo Arkham (termine a historia)", () => { if (Game.I.GameFinished) Cutscene.After = Game.I.GoToArkham; }),
            new Choice("Ficar em Vegas"));
        Talk(new List<Beat> { ask });
    }

    // ---------------- Missões ----------------

    static Beat L(Face npc, Face speaker, string text, Bg bg = Bg.Vegas) => new Beat(bg, A, npc, speaker, text);

    List<Beat> TalkSabotage()
    {
        var S = Cast.Sabotage;
        var first = L(S, S, Game.I.QuestDone(Rap)
            ? "E ai, taxista! Rima de responsa a sua. Quer mais um round so pelo prazer?"
            : "Ai, taxista. O palco ta aberto: aqui o respeito vem na rima. Encara uma batalha?");
        first.Ask(
            new Choice("Bora! Solta o beat!", () => Cutscene.After = StartRap,
                L(S, S, "E nois. Tres rounds, a plateia decide. Sem ofensa, so talento.")),
            new Choice("Como e que rima assim?", L(S, S, "Le muito, escuta a rua e respeita o tempo da batida. A rima vem do que voce vive.")),
            new Choice("Hoje eu so assisto.", L(S, S, "Fica a vontade. O microfone espera.")));
        return new List<Beat> { first };
    }

    void StartRap()
    {
        Game.I.SetScreen(new RapBattle(won =>
        {
            var S = Cast.Sabotage;
            var beats = new List<Beat>();
            if (won)
            {
                if (!Game.I.QuestDone(Rap))
                {
                    Game.I.CompleteQuest(Rap);
                    Game.I.AddTaxiCash(150);
                    beats.Add(L(S, null, "MISSAO COMPLETA! Caixinha +R$ 150."));
                    if (Roster.Unlock(S)) beats.Add(Roster.UnlockBeat(S, Bg.Vegas));
                }
                beats.Add(L(S, S, "Respeito, taxista! Rimou com verdade. O Strip inteiro ouviu."));
            }
            else beats.Add(L(S, S, "Foi bonito, mas a plateia quer mais. Volta no palco e tenta de novo."));
            Talk(beats);
        }));
    }

    List<Beat> TalkFlash()
    {
        var F = Cast.Flash;
        if (Game.I.QuestDone(FlashKey))
            return new List<Beat> { L(F, F, "Taxista! Cheguei a tempo da reuniao. Foi a primeira vez que alguem me levou pra algum lugar. Que conforto!") };
        var first = L(F, F, "Taxista! Tenho reuniao na Torre da Justica e corri tanto hoje que torci o tornozelo. Me leva?");
        first.Ask(
            new Choice("Sobe! Corrida expressa!", () => Cutscene.After = StartFlash,
                L(F, A, "Pode deixar. Com o taxista, voce chega rapido sem suar."), L(F, F, "So nao demora: eu fico ansioso quando passa de tres segundos.")),
            new Choice("Voce nao e o mais rapido do mundo?", L(F, F, "Sou! Mas ate o mais rapido do mundo merece um banco de couro e ar-condicionado.")),
            new Choice("Agora nao da.", L(F, F, "Tudo bem... vou esperar. Um. Dois. Ja ta bom?")));
        return new List<Beat> { first };
    }

    void StartFlash()
    {
        Game.I.SetScreen(new TaxiRide(TaxiMission.Torre, ok =>
        {
            var F = Cast.Flash;
            var beats = new List<Beat>();
            if (ok)
            {
                if (!Game.I.QuestDone(FlashKey))
                {
                    Game.I.CompleteQuest(FlashKey);
                    Game.I.AddTaxiCash(120);
                    beats.Add(L(F, null, "MISSAO COMPLETA! Caixinha +R$ 120."));
                }
                beats.Add(L(F, F, "Torre da Justica, na hora! Vou falar de voce pra Liga. Taxista oficial dos herois!"));
            }
            else beats.Add(L(F, F, "Deixa, eu vou mancando mesmo. Fala comigo de novo pra tentar outra vez."));
            Talk(beats);
        }));
    }

    static readonly StageInfo SupermanStage = new StageInfo { title = "DESAFIO: SUPERMAN", rival = Cast.Superman, cpuError = 0.013f, shotClock = 17, prize = 0 };

    List<Beat> TalkSuperman()
    {
        var S = Cast.Superman;
        Beat B(Face sp, string text) => new Beat(Bg.Casino, A, S, sp, text);
        var first = B(S, Game.I.QuestDone(SupermanKey)
            ? "Voce me venceu sem visao de raio-x. Isso sim e um superpoder. Mais uma?"
            : "Ola, cidadao. Prometo nao usar a superforca nem a visao de raio-x. Uma partida justa?");
        first.Ask(
            new Choice("Partida justa! (VALE R$ 200)", () => Cutscene.After = StartSuperman, B(S, "Para cima, e avante!")),
            new Choice("O que o Superman faz em Vegas?", B(S, "Jornalismo. O Planeta Diario quer uma materia sobre o taxista brasileiro.")),
            new Choice("Depois, Super.", B(S, "Estarei aqui. Ou em qualquer lugar, em um segundo.")));
        return new List<Beat> { first };
    }

    void StartSuperman()
    {
        Game.I.SetScreen(new CharacterSelect("CONTRA O SUPERMAN: QUEM JOGA?", f =>
            Game.I.SetScreen(new PoolGame(SupermanStage, -1, (won, pts) =>
            {
                var S = Cast.Superman;
                var beats = new List<Beat>();
                if (won)
                {
                    if (!Game.I.QuestDone(SupermanKey))
                    {
                        Game.I.CompleteQuest(SupermanKey);
                        Game.I.AddTaxiCash(200);
                        beats.Add(new Beat(Bg.Casino, A, S, null, "MISSAO COMPLETA! Caixinha +R$ 200."));
                        if (Roster.Unlock(S)) beats.Add(Roster.UnlockBeat(S, Bg.Casino));
                    }
                    beats.Add(new Beat(Bg.Casino, A, S, S, "Incrivel. Vou escrever: 'TAXISTA DERROTA O HOMEM DE ACO NA SINUCA'. Sem kryptonita!"));
                }
                else beats.Add(new Beat(Bg.Casino, A, S, S, "Boa partida, cidadao. A revanche e quando voce quiser."));
                Talk(beats);
            }, f)), Show));
    }

    List<Beat> TalkRey()
    {
        var R = Cast.Rey;
        var first = L(R, R, Game.I.IntlStage > 1 ? "Voce me venceu, taxista. Mas a oferta continua: harmonizacao facial com desconto de campeao!" : "Taxista! Antes da semi, uma consulta gratis? Seu rosto tem... muita personalidade.");
        first.Ask(
            new Choice("Meu rosto e patrimonio!", L(R, R, "Respeito! Beleza brasileira natural. Quase natural.")),
            new Choice("O que sabe do Coringa?", L(R, R, "So que ele paga tudo em dinheiro vivo... e o dinheiro sempre cheira a pastel. Estranho, nao?")));
        return new List<Beat> { first };
    }

    List<Beat> TalkBebela()
    {
        var B = Cast.Bebela;
        var first = L(B, B, "Amor! Vi um show de magica, um vulcao de agua e um Elvis cantando samba. Vegas e o Rio com ar-condicionado!");
        first.Ask(
            new Choice("Bora jantar? (CAIXINHA -10)", () => { if (Game.I.TaxiCash >= 10) { Game.I.AddTaxiCash(-10); Toast("JANTAR NO BUFFET: MUITO CAMARAO"); } },
                L(B, B, "Buffet livre! Vou encher o prato como se fosse o ultimo.")),
            new Choice("Vou focar no campeonato.", L(B, B, "Vai la, campeao. E traz a Porsche, que eu ja escolhi a cor.")));
        return new List<Beat> { first };
    }

    List<Beat> TalkVader()
    {
        var V = Cast.Vader;
        return new List<Beat>
        {
            L(V, V, "(Respiracao pesada) Cuide bem do meu sabre, taxista. E nao use para cortar pastel."),
            L(V, A, "Corta o pastel no meio que e uma beleza, mestre. Ja testei."),
        };
    }

    List<Beat> TalkBatman()
    {
        var B = Cast.Batman;
        var first = L(B, B, Game.I.ArkhamDone
            ? "O Arkham voltou ao normal. Quer dizer, ao normal do Arkham. O Batwing esta a disposicao."
            : "Problema no Asilo Arkham. O Hugo Strange tomou o controle e montou um torneio de sinuca. Preciso de voce.");
        first.Ask(
            new Choice("Bora pro Arkham!", () => Cutscene.After = Game.I.GoToArkham, L(B, B, "O Batwing esta no telhado da garagem.")),
            new Choice("Depois, Batman.", L(B, A, "Taxista nao deixa palhaco sem troco. Mas antes, um pastel.")));
        return new List<Beat> { first };
    }

    // ---------------- Desenho ----------------

    int X(float wx) => Mathf.RoundToInt(wx - cam.x);
    int Y(float wy) => Mathf.RoundToInt(wy - cam.y);
    void R(PixelCanvas c, float x, float y, int w, int h, Color32 col) => c.Rect(X(x), Y(y), w, h, col);

    public void Draw(PixelCanvas c)
    {
        VegasArt.Sky(c, 140, t);
        VegasArt.Skyline(c, cam.x, t);
        DrawBuildings(c);
        R(c, cam.x, SidewalkTop, 320, RoadTop - SidewalkTop, new Color32(70, 60, 80, 255));
        R(c, cam.x, RoadTop, 320, RoadBottom - RoadTop, new Color32(36, 32, 44, 255));
        for (float x = Mathf.Floor(cam.x / 30) * 30; x < cam.x + 330; x += 30) R(c, x, (RoadTop + RoadBottom) / 2, 14, 2, VegasArt.NeonGold);
        // bulevar com piso xadrez
        for (int y = RoadBottom; y < WorldH; y += 10)
            for (float x = Mathf.Floor(cam.x / 10) * 10; x < cam.x + 330; x += 10)
                R(c, x, y, 10, 10, ((int)(x / 10) + y / 10) % 2 == 0 ? new Color32(58, 44, 66, 255) : new Color32(50, 38, 58, 255));
        DrawBoulevard(c);
        DrawParked(c, 300, 164);

        var actors = new List<(float y, System.Action draw)>();
        actors.Add((pos.y, () => Rider.Draw(c, X(pos.x), Y(pos.y), facing, moving ? walkT : 0, t)));
        foreach (var n in npcs)
        {
            var nn = n;
            actors.Add((n.p.y, () =>
            {
                int bob = nn.task != Task.None && (int)(t * 3 + nn.p.x) % 2 == 0 ? 1 : 0;
                Overworld.Walker(c, nn.face, X(nn.p.x), Y(nn.p.y) + bob, 0, 0);
                Interior.DrawTask(c, nn.task, X(nn.p.x), Y(nn.p.y) - 22 + bob, t);
            }));
        }
        actors.Sort((a, b) => a.y.CompareTo(b.y));
        foreach (var a in actors) a.draw();
        DrawHud(c);
    }

    void Facade(PixelCanvas c, float x, int y, int w, Color32 wall, string sign, Color32 neon, float doorX)
    {
        R(c, x, y, w, SidewalkTop - y, wall);
        for (int fy = y + 22; fy < SidewalkTop - 30; fy += 10)
            for (int fx = 6; fx < w - 6; fx += 10)
                R(c, x + fx, fy, 5, 5, ((int)(fx + fy + x) / 10 + (int)(t * 0.5f)) % 5 == 0 ? VegasArt.NeonGold : new Color32(250, 220, 150, 255));
        for (int k = 0; k < w; k += 6) R(c, x + k, SidewalkTop - 24, 3, 1, (int)(t * 6 + k / 6) % 2 == 0 ? neon : Pal.White);
        R(c, doorX - 12, SidewalkTop - 22, 24, 22, new Color32(20, 14, 26, 255));
        R(c, doorX - 10, SidewalkTop - 20, 20, 18, Color32.Lerp(neon, Pal.Black, 0.6f));
        VegasArt.Sign(c, sign, X(x + w / 2), Y(SidewalkTop - 40), neon, t);
    }

    void DrawBuildings(PixelCanvas c)
    {
        Facade(c, 40, 60, 90, new Color32(40, 30, 60, 255), "TACOS DO STRIP", VegasArt.NeonCyan, 80);
        Facade(c, 150, 30, 160, new Color32(90, 20, 60, 255), "PALACIO NEON", VegasArt.NeonPink, 230);
        // Mega Arena com telão
        R(c, 330, 20, 180, 122, new Color32(30, 30, 60, 255));
        R(c, 350, 36, 140, 50, Pal.Black); R(c, 350, 36, 140, 1, VegasArt.NeonGold);
        c.TextCenter("INTERNATIONAL POOL", X(420), Y(44), VegasArt.NeonCyan, 1, false);
        c.TextCenter(Game.I.IntlStage < 3 ? Game.Internacional[Game.I.IntlStage].rival.name.ToUpperInvariant() : "CAMPEOES", X(420), Y(56), VegasArt.NeonPink, 1, false);
        c.TextCenter("PREMIO: PORSCHE", X(420), Y(70), VegasArt.NeonGold, 1, false);
        VegasArt.Sign(c, "MEGA ARENA", X(420), Y(96), VegasArt.NeonGold, t);
        R(c, 400, 118, 40, 24, new Color32(20, 14, 26, 255));
        // palco de rap
        Facade(c, 530, 70, 130, new Color32(50, 40, 40, 255), "PALCO DO STRIP", VegasArt.NeonGreen, 620);
        // salão do Superman
        Facade(c, 680, 50, 150, new Color32(30, 50, 110, 255), "SALAO ESTRELA", new Color32(255, 60, 60, 255), 800);
        // garagem
        R(c, 900, 80, 120, 62, new Color32(50, 50, 56, 255));
        R(c, 920, 104, 80, 38, new Color32(30, 30, 34, 255));
        for (int k = 0; k < 38; k += 4) R(c, 920, 104 + k, 80, 1, new Color32(60, 60, 66, 255));
        VegasArt.Sign(c, "GARAGEM", X(960), Y(86), VegasArt.NeonGold, t);
        // aeroporto
        R(c, 1060, 70, 200, 72, new Color32(200, 200, 214, 255));
        for (int k = 0; k < 9; k++) R(c, 1070 + k * 20, 90, 14, 30, new Color32(80, 140, 200, 255));
        VegasArt.Sign(c, "AEROPORTO", X(1160), Y(76), VegasArt.NeonCyan, t);
        float px = Mathf.Repeat(t * 30, 600) + 900;
        R(c, px, 20, 22, 4, Pal.White); R(c, px + 8, 16, 6, 12, Pal.White); R(c, px, 18, 3, 4, Pal.Red);
    }

    void DrawBoulevard(PixelCanvas c)
    {
        // palmeiras
        foreach (var px in new[] { 30, 180, 470, 760, 900, 1080, 1240 })
        {
            R(c, px, 196, 3, 26, new Color32(120, 80, 50, 255));
            for (int k = -2; k <= 2; k++) R(c, px - 1 + k * 4, 192 + Mathf.Abs(k), 6, 2, new Color32(40, 140, 70, 255));
        }
        // Porsche no pedestal giratório
        R(c, 390, 212, 60, 6, new Color32(30, 30, 40, 255)); R(c, 390, 212, 60, 1, VegasArt.NeonGold);
        VegasArt.Porsche(c, X(395), Y(194), new Color32(200, 30, 40, 255), t);
        c.TextCenter("PREMIO DO TORNEIO", X(420), Y(222), VegasArt.NeonGold, 1, true);
        // fonte dançante
        R(c, 560, 236, 120, 30, new Color32(40, 90, 150, 255));
        R(c, 560, 236, 120, 2, Pal.White);
        for (int k = 0; k < 9; k++)
        {
            int h = (int)(8 + Mathf.Abs(Mathf.Sin(t * 2 + k * 0.7f)) * 26);
            R(c, 568 + k * 13, 250 - h, 2, h, Pal.A(new Color32(200, 230, 255, 255), 200));
            R(c, 567 + k * 13, 250 - h, 4, 2, Pal.White);
        }
    }

    void DrawParked(PixelCanvas c, float x, float y)
    {
        if (Art.Batmobile) Art.BatCar(c, X(x), Y(y), 0);
        else Art.Taxi(c, X(x), Y(y), 0);
    }

    void DrawHud(PixelCanvas c)
    {
        c.Rect(0, 0, 320, 14, Pal.A(Pal.Black, 200));
        c.Text("LAS VEGAS", 4, 4, VegasArt.NeonPink, 1, true);
        c.Text("CAIXINHA R$ " + Game.I.TaxiCash, 64, 4, Pal.Gold, 1, true);
        int s = Game.I.IntlStage;
        string goal = s < Game.Internacional.Length ? "INTERNACIONAL " + (s + 1) + "/" + Game.Internacional.Length : Game.I.GameFinished ? "LENDA DO STRIP" : "BATCAVERNA";
        c.Text(goal, 316 - PixelCanvas.TextWidth(PixelCanvas.Clean(goal)), 4, Pal.White, 1, true);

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
        else c.TextCenter(Rider.Hint, 160, 170, Pal.A(Pal.White, 220), 1, true);

        if (Input.GetKey(KeyCode.Tab)) Missions.DrawVegas(c);
        if (toastTime > 0)
        {
            int w = PixelCanvas.TextWidth(PixelCanvas.Clean(toast)) + 12;
            c.Box(160 - w / 2, 34, w, 13, Pal.DarkRed, Pal.Gold);
            c.TextCenter(toast, 160, 38, Pal.Gold, 1);
        }
    }
}
