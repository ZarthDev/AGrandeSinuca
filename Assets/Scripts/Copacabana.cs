using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Segundo mundo aberto: a orla de Copacabana, liberada depois do campeonato do bairro.
/// De cima para baixo: prédios e lojas, avenida, calçadão de ondas, areia e mar.
/// Tem o Botequim da Orla (campeonato estadual), o brechó (roupas), o salão do Baianinho,
/// o estúdio, o Maracanã no fim da orla e o ônibus de volta para o bairro.
/// </summary>
public class Copacabana : IScreen, IPausable
{
    const int WorldW = 1500, WorldH = 300;
    const int SidewalkTop = 142, RoadTop = 156, RoadBottom = 186, CalcadaoBottom = 210, SeaTop = 276;
    const float Speed = 66f;

    class Place { public string prompt; public Vector2 door; public System.Action action; }
    class Npc { public Face face; public Vector2 p; public Task task; public System.Func<List<Beat>> talk; }

    readonly List<RectInt> solids = new List<RectInt>();
    readonly List<Place> places = new List<Place>();
    readonly List<Npc> npcs = new List<Npc>();

    Vector2 pos = new Vector2(760, 170);
    int facing;
    float t, walkT;
    bool moving;
    Vector2 cam;
    string toast; float toastTime;

    static Face A => Cast.Acostinho;

    public Copacabana() { Art.World = 1; Build(); Follow(); }

    public void DebugMoveTo(float x, float y) { pos = new Vector2(x, y); Follow(); }

    public void DebugTalkNearest() { var n = NearNpc(); if (n != null) Talk(n.talk()); }

    void Build()
    {
        solids.Add(new RectInt(0, 0, WorldW, SidewalkTop - 2));  // fachadas
        solids.Add(new RectInt(0, SeaTop, WorldW, WorldH));      // mar
        solids.Add(new RectInt(1040, 0, 460, SidewalkTop + 2));  // estádio
        solids.Add(new RectInt(296, 196, 34, 14));               // quiosque
        solids.Add(new RectInt(830, 226, 70, 20));               // pista de skate
        solids.Add(new RectInt(240, 164, 46, 20));               // táxi estacionado

        places.Add(new Place { door = new Vector2(115, SidewalkTop + 4), prompt = "E: TACOS DA ORLA (LOJA DO HOTEL)", action = () => Game.I.SetScreen(new CueShop(Show, 1)) });
        places.Add(new Place { door = new Vector2(250, SidewalkTop + 4), prompt = "E: BRECHO DA ORLA (ROUPAS)", action = () => Game.I.SetScreen(new Wardrobe("BRECHO DA ORLA", Show)) });
        places.Add(new Place { door = new Vector2(380, SidewalkTop + 4), prompt = EstadualPrompt(), action = Botequim });
        places.Add(new Place { door = new Vector2(650, SidewalkTop + 4), prompt = "E: ESTUDIO ONDA SONORA", action = Estudio });
        places.Add(new Place { door = new Vector2(760, SidewalkTop + 6), prompt = "E: ONIBUS DE VOLTA PRO BAIRRO", action = () => Game.I.BackToBairro() });
        places.Add(new Place { door = new Vector2(1270, SidewalkTop + 4), prompt = "E: ENTRAR NO MARACANA", action = Maracana });
        places.Add(new Place { door = new Vector2(1000, SidewalkTop + 6), prompt = Game.I.EstadualDone ? "E: VAN DO AEROPORTO - LAS VEGAS" : "E: VAN DO AEROPORTO (SO PARA O CAMPEAO ESTADUAL)", action = Aeroporto });
        places.Add(new Place { door = new Vector2(263, 188), prompt = "E: TURNO DE TAXI NA ORLA", action = () => Game.I.SetScreen(new TaxiRide(Show)) });

        npcs.Add(new Npc { face = Cast.Baianinho, p = new Vector2(540, 152), task = Task.Taco, talk = TalkBaianinho });
        npcs.Add(new Npc { face = Cast.Kurt, p = new Vector2(316, 216), task = Task.Guitarra, talk = TalkKurt });
        npcs.Add(new Npc { face = Cast.Chorao, p = new Vector2(870, 252), task = Task.None, talk = TalkChorao });
        npcs.Add(new Npc { face = Cast.Bebela, p = new Vector2(150, 246), task = Task.None, talk = TalkBebela });
        npcs.Add(new Npc { face = Cast.Mion, p = new Vector2(430, 170), task = Task.None, talk = TalkMion });
        if (Roster.IsUnlocked(Cast.Kratos)) npcs.Add(new Npc { face = Cast.Kratos, p = new Vector2(620, 244), task = Task.None, talk = TalkKratos });
    }

    static string EstadualPrompt() => Game.I.EstadualStage < Game.Estadual.Length
        ? "E: BOTEQUIM DA ORLA - ESTADUAL (" + Game.Estadual[Game.I.EstadualStage].title + ")"
        : "E: BOTEQUIM DA ORLA (TROFEU ESTADUAL)";

    void Show() => Game.I.SetScreen(this);

    void Talk(List<Beat> beats) => Game.I.SetScreen(new Cutscene(beats, Show));

    void Toast(string s) { toast = s; toastTime = 3f; }

    // ---------------- Atualização ----------------

    public void Update(float dt)
    {
        t += dt; toastTime -= dt;
        Game.I.Music.Play(Song.Copa, 0.5f, true);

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

    void Botequim()
    {
        if (Game.I.EstadualStage < Game.Estadual.Length) { Game.I.StartEstadual(); return; }
        Talk(new List<Beat>
        {
            new Beat(Bg.Bar, A, Cast.Mion, null, "Na parede do botequim, a sua foto com o trofeu: 'ACOSTINHO CARRARA - CAMPEAO ESTADUAL'."),
            new Beat(Bg.Bar, A, Cast.Mion, A, "Ficou bonito. O Mion ate autografou a moldura."),
        });
    }

    void Estudio()
    {
        Talk(new List<Beat>
        {
            new Beat(Bg.Studio, A, null, null, Game.I.QuestDone(Missions.Chorao)
                ? "Pela porta se ouve a banda ensaiando. Alguem grita la de dentro: 'VALEU, TAXISTA!'"
                : "ESTUDIO ONDA SONORA. Um bilhete na porta: 'ENSAIO SO QUANDO O CHORAO CHEGAR'."),
        });
    }

    void Aeroporto()
    {
        if (!Game.I.EstadualDone)
        {
            Talk(new List<Beat> { new Beat(Bg.Beach, A, null, null, "VAN DO AEROPORTO. O motorista avisa: 'So levo quem tem convite internacional. E esse convite so vai pro campeao estadual.'") });
            return;
        }
        var ask = new Beat(Bg.Beach, A, null, null, "VAN DO AEROPORTO. Proximo voo: LAS VEGAS. Embarca?");
        ask.Ask(new Choice("Embarcar para Las Vegas!", () => Cutscene.After = Game.I.GoToVegas), new Choice("Ainda nao."));
        Talk(new List<Beat> { ask });
    }

    void Maracana()
    {
        var first = new Beat(Bg.Stadium, A, null, null, "MARACANA. A selecao treina penaltis hoje e aceita desafio de qualquer time do Rio. Ate de taxista.");
        var ask = new Beat(Bg.Stadium, A, Cast.Tucao, Cast.Tucao, "Cunhado! Disputa de penaltis contra a selecao! Eu fico no gol, voce bate. Fechado?");
        ask.Ask(
            new Choice("Bora calar o Maracana!", () => Cutscene.After = StartFootball,
                new Beat(Bg.Stadium, A, Cast.Tucao, A, "Bairro FC em campo! Hoje o taxi entra na historia.")),
            new Choice("Outro dia, Tucao.", new Beat(Bg.Stadium, A, Cast.Tucao, Cast.Tucao, "Ta com medo da amarelinha, ne?")));
        Talk(new List<Beat> { first, ask });
    }

    void StartFootball()
    {
        Game.I.SetScreen(new Football(won =>
        {
            var beats = new List<Beat>();
            if (won)
            {
                if (!Game.I.QuestDone(Missions.Maracana))
                {
                    Game.I.CompleteQuest(Missions.Maracana);
                    Game.I.AddTaxiCash(100);
                    beats.Add(new Beat(Bg.Stadium, A, null, null, "MISSAO COMPLETA! Caixinha +R$ 100."));
                }
                beats.Add(new Beat(Bg.Stadium, A, Cast.Tucao, Cast.Tucao, "GANHAMOS DA SELECAO! Cunhado, eu vou tatuar esse placar!"));
                beats.Add(new Beat(Bg.Stadium, A, Cast.Tucao, A, "Taxista, atleta, artilheiro. Proximo passo: tecnico da selecao."));
            }
            else
            {
                beats.Add(new Beat(Bg.Stadium, A, Cast.Tucao, Cast.Tucao, "Deixei passar umas, ne? E que a bola tava muito redonda hoje."));
                beats.Add(new Beat(Bg.Stadium, A, Cast.Tucao, A, "Revanche quando quiser: e so voltar ao portao do Maracana."));
            }
            Talk(beats);
        }));
    }

    // ---------------- Conversas ----------------

    static Beat L(Face npc, Face speaker, string text, Bg bg = Bg.Beach) => new Beat(bg, A, npc, speaker, text);

    List<Beat> TalkKurt()
    {
        var K = Cast.Kurt;
        var first = L(K, K, Game.I.QuestDone(Missions.Kurt)
            ? "E ai, taxista. Voce me venceu nas tres, mano. Quer tocar mais uma so pela vibe?"
            : "Mano, cheguei de Sao Paulo com a garoa na mala. Tem alguem nessa orla que toca de verdade?");
        first.Ask(
            new Choice("Eu toco. Duelo de guitarra!", () => Cutscene.After = () => Game.I.SetScreen(GuitarDuel.Kurt(Show)),
                L(K, K, "Firmeza. Sem plugue, sem pressa, so verdade.")),
            new Choice("Que roupa e essa, no calor?", L(K, K, "Cardigan e estilo de vida, mano. Nem o sol de Copacabana me tira.")),
            new Choice("Depois a gente toca.", L(K, K, "Suave. To aqui no quiosque ate o por do sol.")));
        return new List<Beat> { first };
    }

    List<Beat> TalkChorao()
    {
        var C = Cast.Chorao;
        if (Game.I.QuestDone(Missions.Chorao))
            return new List<Beat> { L(C, C, "Taxista! O ensaio foi demais. Ja tem musica nova nascendo, e voce ta no agradecimento do encarte.") };
        var first = L(C, C, "Ai, taxista! Perdi a hora andando de skate. Tenho ensaio no estudio e a banda ja ta la. Me leva?");
        first.Ask(
            new Choice("Sobe ai, que eu te levo!", () => Cutscene.After = StartChorao,
                L(C, A, "Coloca o shape no porta-malas. Taxista nao deixa artista na mao."), L(C, C, "Valeu! Mas pisa fundo que o tempo ta correndo!")),
            new Choice("Me ensina uma manobra?", L(C, C, "Primeira licao: cair faz parte. Segunda: levanta rindo.")),
            new Choice("Agora nao da.", L(C, C, "Beleza, mas nao demora. A banda nao espera.")));
        return new List<Beat> { first };
    }

    void StartChorao()
    {
        Game.I.SetScreen(new TaxiRide(TaxiMission.Estudio, ok =>
        {
            var C = Cast.Chorao;
            var beats = new List<Beat>();
            if (ok)
            {
                if (!Game.I.QuestDone(Missions.Chorao))
                {
                    Game.I.CompleteQuest(Missions.Chorao);
                    Game.I.AddTaxiCash(80);
                    beats.Add(L(C, null, "MISSAO COMPLETA! Caixinha +R$ 80.", Bg.Studio));
                }
                beats.Add(L(C, C, "Chegamos a tempo! Fica ai e escuta o ensaio, taxista. Essa e pra voce.", Bg.Studio));
                beats.Add(L(C, A, "Eu sabia. O taxi e o palco do povo.", Bg.Studio));
            }
            else
            {
                beats.Add(L(C, C, "Ih, a banda ja foi embora. Fica pra proxima, taxista."));
                beats.Add(L(C, A, "Fala com ele de novo na pista de skate pra tentar outra vez."));
            }
            Talk(beats);
        }));
    }

    static readonly StageInfo BaianinhoStage = new StageInfo { title = "DESAFIO: BAIANINHO DE MAUA", rival = Cast.Baianinho, cpuError = 0.01f, shotClock = 15, prize = 0 };

    List<Beat> TalkBaianinho()
    {
        var B = Cast.Baianinho;
        Beat S(Face sp, string text) => new Beat(Bg.Bar, A, B, sp, text);
        if (Game.I.QuestDone(Missions.Baianinho))
            return new List<Beat> { S(B, "Voce me venceu de forma limpa, taxista. Cuida bem desse taco: ele ja ganhou muita coisa por esse Brasil.") };
        var first = S(B, "Taxista, o pessoal fala de voce la no bairro. Aqui no salao a mesa e outra. Encara uma?");
        first.Ask(
            new Choice("Encaro! (TACO LENDARIO EM JOGO)", () => Cutscene.After = StartBaianinho,
                S(B, "Gosto assim. Se voce ganhar, leva o meu taco. Se perder, leva uma licao.")),
            new Choice("Qual o segredo?", S(B, "Treino, respeito pela mesa e cabeca fria. O resto e a bola que conta.")),
            new Choice("Ainda nao to pronto.", S(B, "Sabedoria tambem e jogada. Treina e volta.")));
        return new List<Beat> { first };
    }

    void StartBaianinho()
    {
        Game.I.SetScreen(new CharacterSelect("CONTRA O BAIANINHO: QUEM JOGA?", f =>
            Game.I.SetScreen(new PoolGame(BaianinhoStage, -1, (won, pts) =>
            {
                var B = Cast.Baianinho;
                var beats = new List<Beat>();
                if (won)
                {
                    if (!Game.I.QuestDone(Missions.Baianinho))
                    {
                        Game.I.CompleteQuest(Missions.Baianinho);
                        Game.I.GrantCue(Cues.Legendary);
                        beats.Add(new Beat(Bg.Bar, A, B, B, "Que jogo, taxista. Palavra e palavra: o taco lendario agora e seu."));
                        beats.Add(new Beat(Bg.Bar, A, B, null, "MISSAO COMPLETA! Voce ganhou o " + Cues.All[Cues.Legendary].name + " (ja equipado)."));
                        if (Roster.Unlock(B)) beats.Add(Roster.UnlockBeat(B, Bg.Bar));
                    }
                    else beats.Add(new Beat(Bg.Bar, A, B, B, "De novo! Voce ta ficando perigoso, taxista."));
                }
                else
                {
                    beats.Add(new Beat(Bg.Bar, A, B, B, "Boa partida. Faltou pouco. Volta quando quiser revanche."));
                }
                Talk(beats);
            }, f)), Show));
    }

    List<Beat> TalkBebela()
    {
        var B = Cast.Bebela;
        var first = L(B, B, "Amor, que praia linda! Passa o protetor nas minhas costas? E depois compra um mate?");
        first.Ask(
            new Choice("Mate pra dois! (CAIXINHA -4)", () => { if (Game.I.TaxiCash >= 4) { Game.I.AddTaxiCash(-4); Toast("MATE GELADO: REFRESCANTE"); } },
                L(B, B, "Ai, que homem romantico. Mate e biscoito de polvilho, isso e Copacabana!")),
            new Choice("Vou focar no estadual.", L(B, B, "Ta bom, campeao. Mas a gente vem no por do sol depois.")),
            new Choice("Que tal minha roupa?", L(B, B, Outfits.Current.name == Outfits.All[0].name ? "A estampada de sempre, amor? Passa no brecho da orla!" : "Ficou um charme! " + Outfits.Current.name + " combina com voce.")));
        return new List<Beat> { first };
    }

    List<Beat> TalkMion()
    {
        var R = Cast.Mion;
        bool champ = Game.I.EstadualStage >= Game.Estadual.Length;
        return new List<Beat>
        {
            L(R, R, champ ? "Campeao! Ja falei com a producao: voce e o convidado do meu proximo programa." : "O estadual e no botequim. Sou o campeao atual e te espero na final. Se voce chegar, claro!"),
            L(R, A, champ ? "So se tiver pastel no camarim, Mion." : "Vai aquecendo o microfone pra me entrevistar depois."),
        };
    }

    List<Beat> TalkKratos()
    {
        var K = Cast.Kratos;
        var first = L(K, K, "Taxista. Este lugar... o mar e calmo, mas a areia queima. Lembra minha terra.");
        first.Ask(
            new Choice("Bora uma partida de treino?", L(K, K, "No menu de treino, eu estarei la. E desta vez, eu nao vou conter minha furia."), L(K, A, "Furia contida e taco quebrado, chefe.")),
            new Choice("Ja tomou um mate?", L(K, K, "Bebi tres. Nao sei o que e. Quero mais.")),
            new Choice("Gostou do Rio?", L(K, K, "Os deuses daqui jogam futebol e dancam samba. Sao mais sabios que os meus.")));
        return new List<Beat> { first };
    }

    // ---------------- Desenho ----------------

    int X(float wx) => Mathf.RoundToInt(wx - cam.x);
    int Y(float wy) => Mathf.RoundToInt(wy - cam.y);
    void R(PixelCanvas c, float x, float y, int w, int h, Color32 col) => c.Rect(X(x), Y(y), w, h, col);

    public void Draw(PixelCanvas c)
    {
        c.Clear(new Color32(120, 190, 240, 255));
        // morro ao fundo
        for (int x = 0; x < 320; x++)
        {
            float wx = x + cam.x * 0.4f;
            int h = (int)(34 + Mathf.Sin(wx * 0.013f) * 14 + Mathf.Sin(wx * 0.041f) * 6);
            c.Rect(x, Y(60) - h, 1, h + 20, new Color32(70, 130, 90, 255));
        }

        DrawBuildings(c);
        R(c, cam.x, SidewalkTop, 320, RoadTop - SidewalkTop, new Color32(200, 196, 188, 255));
        R(c, cam.x, RoadTop, 320, RoadBottom - RoadTop, new Color32(80, 80, 86, 255));
        for (float x = Mathf.Floor(cam.x / 30) * 30; x < cam.x + 330; x += 30) R(c, x, (RoadTop + RoadBottom) / 2, 14, 2, Pal.Yellow);
        CopaArt.Calcadao(c, 0, Y(RoadBottom), 320, CalcadaoBottom - RoadBottom, cam.x);
        R(c, cam.x, CalcadaoBottom, 320, SeaTop - CalcadaoBottom, new Color32(238, 216, 164, 255));
        for (int k = 0; k < 60; k++) { uint h = (uint)(k * 2654435761u); R(c, (h % WorldW), CalcadaoBottom + 4 + (h >> 12) % 60, 1, 1, new Color32(210, 186, 130, 255)); }
        int seaY = Y(SeaTop);
        if (seaY < 180) CopaArt.Sea(c, seaY, 180 - seaY + 4, t, cam.x);

        DrawBeachProps(c);
        DrawParkedTaxi(c, 240, 164);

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

    void DrawBuildings(PixelCanvas c)
    {
        // hotel de luxo
        R(c, 20, 20, 190, 122, new Color32(244, 240, 228, 255));
        for (int fy = 30; fy < 120; fy += 14) for (int fx = 30; fx < 200; fx += 16) R(c, fx, fy, 10, 8, new Color32(120, 160, 200, 255));
        R(c, 60, 104, 110, 12, new Color32(160, 30, 40, 255));
        c.TextCenter("HOTEL PALACIO DA ORLA", X(115), Y(107), Pal.Gold);
        // brechó
        R(c, 220, 80, 64, 62, new Color32(230, 120, 170, 255));
        R(c, 222, 84, 60, 10, Pal.Black); c.TextCenter("BRECHO", X(252), Y(86), Pal.Yellow);
        R(c, 232, 100, 40, 42, new Color32(70, 40, 60, 255));
        for (int k = 0; k < 4; k++) R(c, 236 + k * 9, 104, 6, 12, k % 2 == 0 ? Pal.Cyan : Pal.Orange);
        // Botequim da Orla
        R(c, 296, 66, 170, 76, new Color32(250, 240, 200, 255));
        R(c, 296, 110, 170, 32, new Color32(30, 90, 160, 255));
        for (int ty = 110; ty < 142; ty += 4) R(c, 296, ty, 170, 1, new Color32(20, 70, 130, 255));
        bool flick = Mathf.Repeat(t, 2.7f) < 0.1f;
        R(c, 306, 72, 150, 18, Pal.Black);
        c.TextCenter("BOTEQUIM DA ORLA", X(381), Y(75), flick ? Pal.Purple : Pal.Pink);
        c.TextCenter("CAMPEONATO ESTADUAL DE SINUCA", X(381), Y(83), Pal.Cyan);
        R(c, 360, 96, 42, 46, new Color32(40, 30, 28, 255));
        // salão de sinuca
        R(c, 480, 76, 120, 66, new Color32(60, 70, 60, 255));
        R(c, 486, 80, 108, 12, Pal.Black); c.TextCenter("SALAO DA AVENIDA", X(540), Y(83), Pal.Lime);
        R(c, 520, 100, 40, 42, new Color32(30, 30, 30, 255));
        R(c, 526, 116, 28, 10, Pal.Felt);
        // estúdio
        R(c, 612, 70, 80, 72, new Color32(40, 40, 50, 255));
        R(c, 616, 76, 72, 12, Pal.Black); c.TextCenter("ONDA SONORA", X(652), Y(79), Pal.Cyan);
        bool rec = (int)(t * 2) % 2 == 0;
        R(c, 636, 92, 32, 8, rec ? Pal.Red : Pal.DarkRed); c.TextCenter("NO AR", X(652), Y(93), Pal.White);
        R(c, 640, 106, 24, 36, Pal.Purple);
        // ponto de ônibus
        R(c, 740, 128, 40, 3, new Color32(60, 70, 90, 255)); R(c, 742, 131, 2, 13, Pal.Gray); R(c, 776, 131, 2, 13, Pal.Gray);
        R(c, 784, 118, 12, 8, Pal.Yellow); c.Text("BUS", X(784), Y(120), Pal.Black);
        // van do aeroporto
        R(c, 982, 128, 36, 14, Pal.White); R(c, 986, 130, 8, 5, Pal.Cyan); R(c, 996, 130, 8, 5, Pal.Cyan); R(c, 1006, 130, 8, 5, Pal.Cyan);
        R(c, 970, 112, 60, 10, Pal.Navy); c.TextCenter("AEROPORTO", X(1000), Y(114), Game.I.EstadualDone ? Pal.Yellow : Pal.Gray);
        // prédios residenciais
        for (int k = 0; k < 4; k++)
        {
            float bx = 806 + k * 58;
            var col = k % 2 == 0 ? new Color32(220, 200, 170, 255) : new Color32(190, 210, 220, 255);
            R(c, bx, 30 + k % 2 * 14, 52, 112 - k % 2 * 14, col);
            for (int fy = 40 + k % 2 * 14; fy < 132; fy += 12) for (int fx = 4; fx < 48; fx += 12) R(c, bx + fx, fy, 8, 6, new Color32(100, 130, 160, 255));
        }
        DrawMaracana(c, 1040);
    }

    void DrawMaracana(PixelCanvas c, float x)
    {
        var concrete = new Color32(210, 210, 214, 255);
        R(c, x, 40, 460, 104, concrete);
        for (int k = 0; k < 460; k += 14) R(c, x + k, 40, 3, 104, new Color32(180, 180, 186, 255));
        R(c, x, 34, 460, 8, new Color32(160, 160, 168, 255));
        for (int k = 0; k < 6; k++) { R(c, x + 30 + k * 80, 0, 4, 40, Pal.Gray); R(c, x + 22 + k * 80, 0, 20, 6, (int)(t * 2 + k) % 2 == 0 ? Pal.White : Pal.Cream); }
        R(c, x + 150, 60, 160, 20, new Color32(30, 100, 60, 255));
        c.TextCenter("ESTADIO DO MARACANA", X(x + 230), Y(66), Pal.Yellow, 1, true);
        R(c, x + 200, 96, 60, 48, new Color32(40, 40, 46, 255));
        for (int k = 0; k < 60; k += 4) R(c, x + 200 + k, 96, 1, 48, Pal.Gray);
        c.Text("PORTAO 18", X(x + 210), Y(88), Pal.White);
    }

    void DrawBeachProps(PixelCanvas c)
    {
        // quiosque
        R(c, 296, 196, 34, 14, new Color32(180, 120, 60, 255));
        R(c, 292, 186, 42, 6, new Color32(240, 200, 60, 255));
        R(c, 298, 192, 2, 4, Pal.WoodDark); R(c, 326, 192, 2, 4, Pal.WoodDark);
        c.Text("COCO", X(304), Y(200), Pal.White);
        // guarda-sóis e cangas
        foreach (var ux in new[] { 120, 200, 420, 560, 700, 980, 1120, 1300 })
        {
            CopaArt.Umbrella(c, X(ux), Y(226), ux % 3 == 0 ? Pal.Red : ux % 3 == 1 ? Pal.Yellow : Pal.Cyan);
            R(c, ux - 8, 242, 16, 6, ux % 2 == 0 ? Pal.Pink : Pal.Lime);
        }
        // pista de skate
        R(c, 830, 226, 70, 20, new Color32(170, 170, 176, 255));
        R(c, 830, 226, 70, 3, new Color32(200, 200, 206, 255));
        R(c, 832, 230, 10, 14, new Color32(150, 150, 156, 255)); R(c, 888, 230, 10, 14, new Color32(150, 150, 156, 255));
        c.Text("SKATE", X(852), Y(234), Pal.Black);
        // rede de vôlei
        R(c, 1000, 222, 2, 26, Pal.Gray); R(c, 1080, 222, 2, 26, Pal.Gray);
        for (int k = 0; k < 4; k++) R(c, 1002, 224 + k * 3, 78, 1, Pal.A(Pal.White, 200));
        float bx = 1040 + Mathf.Sin(t * 1.7f) * 30, by = 214 - Mathf.Abs(Mathf.Sin(t * 3.4f)) * 18;
        c.Circle(X(bx), Y(by), 2.5f, Pal.White);
    }

    void DrawParkedTaxi(PixelCanvas c, float x, float y)
    {
        R(c, x + 2, y + 21, 44, 3, new Color32(0, 0, 0, 80));
        R(c, x, y + 4, 46, 16, Pal.Taxi); R(c, x + 10, y, 24, 6, Pal.Taxi);
        R(c, x + 12, y + 1, 9, 4, Pal.Cyan); R(c, x + 23, y + 1, 9, 4, Pal.Cyan);
        for (int k = 0; k < 11; k++) { R(c, x + 2 + k * 4, y + 11, 2, 1, Pal.Black); R(c, x + 4 + k * 4, y + 12, 2, 1, Pal.Black); }
        c.Circle(X(x + 10), Y(y + 20), 3.5f, Pal.Black); c.Circle(X(x + 36), Y(y + 20), 3.5f, Pal.Black);
    }

    void DrawHud(PixelCanvas c)
    {
        c.Rect(0, 0, 320, 14, Pal.A(Pal.Black, 200));
        c.Text("COPACABANA", 4, 4, Pal.Cyan, 1, true);
        c.Text("CAIXINHA R$ " + Game.I.TaxiCash, 70, 4, Pal.Gold, 1, true);
        int est = Game.I.EstadualStage;
        string goal = est < Game.Estadual.Length ? "ESTADUAL " + (est + 1) + "/" + Game.Estadual.Length : "CAMPEAO ESTADUAL";
        c.Text(goal, 316 - PixelCanvas.TextWidth(PixelCanvas.Clean(goal)), 4, Pal.White, 1, true);
        for (int k = 0; k < Game.I.PendingPowers.Count; k++) Art.PowerIcon(c, Game.I.PendingPowers[k], 170 + k * 12, 7, t);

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

        if (Input.GetKey(KeyCode.Tab)) Missions.DrawCopacabana(c);
        if (toastTime > 0)
        {
            int w = PixelCanvas.TextWidth(PixelCanvas.Clean(toast)) + 12;
            c.Box(160 - w / 2, 34, w, 13, Pal.DarkRed, Pal.Gold);
            c.TextCenter(toast, 160, 38, Pal.Gold, 1);
        }
    }
}
