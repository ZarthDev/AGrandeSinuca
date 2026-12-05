using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Quinto mundo (pós-jogo): o Asilo Arkham sob chuva. Em cima, as alas do asilo; embaixo,
/// o pátio com o bueiro do Crocodilo, a mesa de chá do Chapeleiro, o tanque de veneno do Bane,
/// o espantalho no milharal, a estátua do fundador e dez troféus da Charada escondidos.
/// Torneio da prisão no salão central; missões do Jason, do Crocodilo e da Mulher-Gato.
/// </summary>
public class Arkham : IScreen, IPausable
{
    const int WorldW = 1700, WorldH = 340;
    const int WallBottom = 150;
    const float Speed = 66f;

    public const string JasonKey = "jason", CrocKey = "croc", TangoKey = "tango";

    class Place { public string prompt; public Vector2 door; public System.Action action; }
    class Npc { public Face face; public Vector2 p; public System.Func<List<Beat>> talk; }

    readonly List<RectInt> solids = new List<RectInt>();
    readonly List<Place> places = new List<Place>();
    readonly List<Npc> npcs = new List<Npc>();

    Vector2 pos = new Vector2(150, 200);
    int facing;
    float t, walkT;
    bool moving;
    Vector2 cam;
    string toast; float toastTime;

    static Face A => Cast.Acostinho;

    // ---------------- Troféus da Charada ----------------

    static readonly Vector2[] Trophies =
    {
        new Vector2(30, 330), new Vector2(240, 300), new Vector2(470, 330), new Vector2(610, 175), new Vector2(860, 320),
        new Vector2(1010, 180), new Vector2(1180, 330), new Vector2(1300, 250), new Vector2(1460, 320), new Vector2(1680, 180),
    };
    public static int TrophyCount => Trophies.Length;
    static int trophyTest;
    static int TrophyMask => Game.I.Testing ? trophyTest : PlayerPrefs.GetInt("trofeus", 0);
    public static int TrophiesFound { get { int n = 0, m = TrophyMask; for (int i = 0; i < Trophies.Length; i++) if ((m & (1 << i)) != 0) n++; return n; } }

    static void TakeTrophy(int i)
    {
        int m = TrophyMask | (1 << i);
        trophyTest = m;
        if (Game.I.Testing) return;
        PlayerPrefs.SetInt("trofeus", m);
        PlayerPrefs.Save();
    }

    public Arkham()
    {
        Art.World = 5;
        Build(); Follow();
    }

    public void DebugMoveTo(float x, float y) { pos = new Vector2(x, y); Follow(); }
    public void DebugTalkNearest() { var n = NearNpc(); if (n != null) Talk(n.talk()); }
    public void DebugUseNearest() { var p = NearPlace(); p?.action(); }
    public void DebugTakeAllTrophies() { for (int i = 0; i < Trophies.Length; i++) TakeTrophy(i); }

    void Build()
    {
        solids.Add(new RectInt(0, 0, WorldW, WallBottom - 2));
        solids.Add(new RectInt(60, 196, 70, 22));     // Batwing
        solids.Add(new RectInt(290, 262, 54, 16));    // mesa de chá
        solids.Add(new RectInt(640, 286, 30, 30));    // tanque do Bane
        solids.Add(new RectInt(1100, 280, 60, 40));   // milharal
        solids.Add(new RectInt(1560, 220, 26, 18));   // estátua

        places.Add(new Place { door = new Vector2(95, 222), prompt = "E: BATWING (VOLTAR PARA LAS VEGAS)", action = Batwing });
        places.Add(new Place { door = new Vector2(280, WallBottom + 4), prompt = "E: ALA PSIQUIATRICA", action = () => Talk(TalkCatwoman()) });
        places.Add(new Place { door = new Vector2(500, WallBottom + 4), prompt = HallPrompt(), action = Hall });
        places.Add(new Place { door = new Vector2(720, WallBottom + 4), prompt = "E: SEGURANCA MAXIMA", action = () => Talk(TalkJason()) });
        places.Add(new Place { door = new Vector2(890, WallBottom + 4), prompt = "E: ESTUFA BOTANICA", action = () => Talk(Estufa()) });
        places.Add(new Place { door = new Vector2(1050, WallBottom + 4), prompt = "E: LABORATORIO CRIOGENICO", action = () => Talk(Frio()) });
        places.Add(new Place { door = new Vector2(1220, WallBottom + 4), prompt = "E: ESCRITORIO DO DIRETOR", action = () => Talk(Escritorio()) });
        places.Add(new Place { door = new Vector2(1400, WallBottom + 4), prompt = "E: ARQUIVO DO ASILO (BIOGRAFIAS)", action = () => Game.I.SetScreen(new Bios(Show)) });
        places.Add(new Place { door = new Vector2(1600, WallBottom + 4), prompt = "E: MANSAO ARKHAM", action = () => Talk(Mansao()) });
        places.Add(new Place { door = new Vector2(900, 272), prompt = "E: BUEIRO DOS ESGOTOS", action = () => Talk(TalkCroc()) });
        places.Add(new Place { door = new Vector2(317, 284), prompt = "E: MESA DE CHA ABANDONADA", action = () => Talk(Cha()) });
        places.Add(new Place { door = new Vector2(655, 322), prompt = "E: TANQUE DE VENENO", action = () => Talk(Veneno()) });
        places.Add(new Place { door = new Vector2(1130, 326), prompt = "E: MILHARAL", action = () => Talk(Milharal()) });
        places.Add(new Place { door = new Vector2(1573, 244), prompt = "E: ESTATUA DO FUNDADOR", action = () => Talk(Estatua()) });

        npcs.Add(new Npc { face = Cast.Batman, p = new Vector2(160, 236), talk = TalkBatman });
        npcs.Add(new Npc { face = Cast.Catwoman, p = new Vector2(250, 176), talk = TalkCatwoman });
        npcs.Add(new Npc { face = Cast.Pinguim, p = new Vector2(430, 230), talk = () => Yard(Cast.Pinguim) });
        npcs.Add(new Npc { face = Cast.Ras, p = new Vector2(800, 236), talk = () => Yard(Cast.Ras) });
        npcs.Add(new Npc { face = Cast.Harley, p = new Vector2(560, 196), talk = () => Yard(Cast.Harley) });
        npcs.Add(new Npc { face = Cast.DuasCaras, p = new Vector2(990, 250), talk = () => Yard(Cast.DuasCaras) });
        npcs.Add(new Npc { face = Cast.Coringa, p = new Vector2(760, 176), talk = TalkCoringa });
        if (!Game.I.ArkhamDone) npcs.Add(new Npc { face = Cast.Strange, p = new Vector2(1250, 180), talk = TalkStrange });
        if (Game.I.QuestDone(JasonKey)) npcs.Add(new Npc { face = Cast.Jason, p = new Vector2(690, 240), talk = TalkJasonFree });
        if (Game.I.QuestDone(CrocKey)) npcs.Add(new Npc { face = Cast.Croc, p = new Vector2(940, 300), talk = TalkCrocFree });
        npcs.Add(new Npc { face = Cast.Bebela, p = new Vector2(1350, 290), talk = TalkBebela });
    }

    static string HallPrompt()
    {
        var g = Game.I;
        return g.ArkStage < Game.Prisao.Length ? "E: TORNEIO DA PRISAO (" + Game.Prisao[g.ArkStage].title + ")" : "E: SALAO DO TORNEIO (REVANCHES)";
    }

    void Show() => Game.I.SetScreen(this);
    void Talk(List<Beat> beats) => Game.I.SetScreen(new Cutscene(beats, Show));
    void Toast(string s) { toast = s; toastTime = 3f; }

    // ---------------- Atualização ----------------

    public void Update(float dt)
    {
        t += dt; toastTime -= dt;
        Game.I.Music.Play(Song.Arkham, 0.7f, true);
        Art.World = 5;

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
        CheckTrophies();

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

    void CheckTrophies()
    {
        int m = TrophyMask;
        for (int i = 0; i < Trophies.Length; i++)
            if ((m & (1 << i)) == 0 && (Trophies[i] - pos).sqrMagnitude < 12 * 12)
            {
                TakeTrophy(i);
                Game.I.Sfx.Play(Game.I.Sfx.win, 0.6f);
                Toast("TROFEU DA CHARADA " + TrophiesFound + "/" + Trophies.Length + (TrophiesFound == Trophies.Length ? ": CHARADA RESOLVIDA!" : ""));
                if (TrophiesFound == Trophies.Length && Game.I.TaxiCash >= 0) Game.I.AddTaxiCash(300);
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

    static Beat L(Face npc, Face speaker, string text, Bg bg = Bg.Arkham) => new Beat(bg, A, npc, speaker, text);

    void Batwing()
    {
        var ask = L(Cast.Batman, null, "BATWING. O piloto automatico conhece o caminho de volta.");
        ask.Ask(
            new Choice("Voar para Las Vegas", () => Cutscene.After = Game.I.GoToVegas),
            new Choice("Ficar no Arkham"));
        Talk(new List<Beat> { ask });
    }

    void Hall()
    {
        var g = Game.I;
        if (g.ArkStage < Game.Prisao.Length) { g.StartPrisao(); return; }
        var ask = new Beat(Bg.Hall, A, null, null, "SALAO DO TORNEIO. Os detentos querem revanche, valendo caixinha. Contra quem?");
        var opts = new List<Choice>();
        for (int i = 0; i < Game.Prisao.Length; i++)
        {
            int k = i;
            opts.Add(new Choice(Game.Prisao[k].rival.name + " (R$ " + (200 + k * 80) + ")", () => Cutscene.After = () => Revanche(k)));
        }
        opts.Add(new Choice("Agora nao."));
        ask.Ask(opts.ToArray());
        Talk(new List<Beat> { ask });
    }

    void Revanche(int i)
    {
        var s = Game.Prisao[i];
        var info = new StageInfo { title = "REVANCHE: " + s.rival.name.ToUpperInvariant(), rival = s.rival, cpuError = s.cpuError * 0.8f, shotClock = s.shotClock - 1, prize = 200 + i * 80 };
        Game.I.PlayArkhamMatch(info, 5, won =>
        {
            if (won) Game.I.AddTaxiCash(info.prize);
            Talk(new List<Beat> { new Beat(Bg.Hall, A, s.rival, won ? A : s.rival, won ? "Revanche vencida! Caixinha +R$ " + info.prize + "." : Lines.Pick(Lines.Of(s.rival).taunt)) });
        });
    }

    // ---------------- Missões ----------------

    List<Beat> TalkJason()
    {
        var J = Cast.Jason;
        if (Game.I.QuestDone(JasonKey))
            return new List<Beat> { L(null, null, "SEGURANCA MAXIMA. A cela do Jason esta vazia, com um capuz vermelho riscado na parede.", Bg.Ward) };
        var first = new Beat(Bg.Ward, A, J, J, "Ei! Taxista! O Strange me trancou aqui pra estudar 'o filho perdido do morcego'. Me tira daqui?");
        first.Ask(
            new Choice("Bora. Corrida de fuga!", () => Cutscene.After = StartJason,
                new Beat(Bg.Ward, A, J, A, "Os guardas fazem ronda com lanterna. Eu passo na sombra. Pega a chave e volta pra porta."),
                new Beat(Bg.Ward, A, J, J, "Se a luz te pegar, volta pro comeco. Tres chances. Sem barulho.")),
            new Choice("Quem e voce?", new Beat(Bg.Ward, A, J, J, "Jason Todd. Ja fui Robin. Hoje eu uso capacete vermelho e nao peco desculpa. Longa historia.")),
            new Choice("Depois eu volto.", new Beat(Bg.Ward, A, J, J, "Tudo bem. Nao vou a lugar nenhum. Literalmente.")));
        return new List<Beat> { first };
    }

    void StartJason()
    {
        Game.I.SetScreen(new Stealth(ok =>
        {
            var J = Cast.Jason;
            var beats = new List<Beat>();
            if (ok)
            {
                if (!Game.I.QuestDone(JasonKey))
                {
                    Game.I.CompleteQuest(JasonKey);
                    Game.I.AddTaxiCash(250);
                    beats.Add(new Beat(Bg.Arkham, A, J, null, "MISSAO COMPLETA! Caixinha +R$ 250."));
                    if (Roster.Unlock(J)) beats.Add(Roster.UnlockBeat(J, Bg.Arkham));
                }
                beats.Add(new Beat(Bg.Arkham, A, J, J, "Devo uma, taxista. E eu sempre pago as minhas dividas. Do meu jeito."));
            }
            else beats.Add(new Beat(Bg.Ward, A, J, J, "Os guardas apertaram a ronda. Respira e tenta de novo."));
            Talk(beats);
        }));
    }

    static readonly StageInfo CrocStage = new StageInfo { title = "ESGOTO: CROCODILO", rival = Cast.Croc, cpuError = 0.012f, shotClock = 16, prize = 0 };

    List<Beat> TalkCroc()
    {
        var C = Cast.Croc;
        var first = new Beat(Bg.Sewer, A, C, C, Game.I.QuestDone(CrocKey)
            ? "Taxista volta? Croc quer revanche. Croc treinou com rato."
            : "HRRR. Quem desce no esgoto do Croc? Uma mesa. Uma partida. Perde, vira jantar.");
        first.Ask(
            new Choice("Topo! (VALE R$ 250)", () => Cutscene.After = StartCroc, new Beat(Bg.Sewer, A, C, A, "Jantar so se for pastel. Pode arrumar as bolas.")),
            new Choice("Tem mesa no esgoto?", new Beat(Bg.Sewer, A, C, C, "Mesa caiu da cantina. Croc arrumou. Feltro meio verde, meio gosma.")),
            new Choice("Melhor nao.", new Beat(Bg.Sewer, A, C, C, "Covarde cheira a medo. Croc sente daqui.")));
        return new List<Beat> { first };
    }

    void StartCroc()
    {
        Game.I.PlayArkhamMatch(CrocStage, 4, won =>
        {
            var C = Cast.Croc;
            var beats = new List<Beat>();
            if (won)
            {
                if (!Game.I.QuestDone(CrocKey))
                {
                    Game.I.CompleteQuest(CrocKey);
                    Game.I.AddTaxiCash(250);
                    beats.Add(new Beat(Bg.Sewer, A, C, null, "MISSAO COMPLETA! Caixinha +R$ 250."));
                    if (Roster.Unlock(C)) beats.Add(Roster.UnlockBeat(C, Bg.Sewer));
                }
                beats.Add(new Beat(Bg.Sewer, A, C, C, "Grrr... taxista e duro de mastigar. Croc respeita."));
            }
            else beats.Add(new Beat(Bg.Sewer, A, C, C, "HAHA! Croc venceu. Mas Croc sem fome hoje. Volta outra vez."));
            Talk(beats);
        });
    }

    List<Beat> TalkCatwoman()
    {
        var G = Cast.Catwoman;
        var first = new Beat(Bg.Ward, A, G, G, Game.I.QuestDone(TangoKey)
            ? "Voce tem pe leve para um taxista. Mais uma danca? Prometo nao roubar sua carteira. Desta vez."
            : "Um taxista na ala psiquiatrica? Que charme. Me tira pra dancar, e eu te conto como sair daqui.");
        first.Ask(
            new Choice("Um tango, entao!", () => Cutscene.After = StartTango,
                new Beat(Bg.Ward, A, G, G, "Siga as setas no tempo da musica. Pise no meu pe e eu sumo com seu taximetro.")),
            new Choice("O que faz aqui?", new Beat(Bg.Ward, A, G, G, "Vim buscar um diamante que o Strange confiscou. Ele guarda tudo na ala psiquiatrica. Ate segredo.")),
            new Choice("Nao sei dancar.", new Beat(Bg.Ward, A, G, G, "Todo mundo sabe. So precisa de alguem que conduza.")));
        return new List<Beat> { first };
    }

    void StartTango()
    {
        Game.I.SetScreen(new Tango(ok =>
        {
            var G = Cast.Catwoman;
            var beats = new List<Beat>();
            if (ok)
            {
                if (!Game.I.QuestDone(TangoKey))
                {
                    Game.I.CompleteQuest(TangoKey);
                    Game.I.AddTaxiCash(200);
                    beats.Add(new Beat(Bg.Ward, A, G, null, "MISSAO COMPLETA! Caixinha +R$ 200."));
                    if (Roster.Unlock(G)) beats.Add(Roster.UnlockBeat(G, Bg.Ward));
                }
                beats.Add(new Beat(Bg.Ward, A, G, G, "Miau. Nada mal. A saida secreta fica atras da terceira cela. Mas acho que voce prefere a porta da frente."));
            }
            else beats.Add(new Beat(Bg.Ward, A, G, G, "Pisou no meu pe duas vezes. Vou deixar passar. Tenta de novo."));
            Talk(beats);
        }));
    }

    // ---------------- Conversas e referências ----------------

    List<Beat> TalkBatman()
    {
        var B = Cast.Batman;
        var first = L(B, B, Game.I.ArkhamDone ? "O Arkham esta calmo. Por enquanto. Aproveite para explorar." : "O Strange esta no escritorio do diretor. O torneio e no salao central. Cuidado com a chuva e com os detentos.");
        first.Ask(
            new Choice("Dica para o torneio?", L(B, B, "Cada detento tem uma mania. O Duas-Caras joga no cara ou coroa; o Strange preve. Seja imprevisivel.")),
            new Choice("Que pontos de interrogacao sao esses?", L(B, B, "O Charada escondeu trofeus pelo patio. Ache todos e ele perde a graca por um mes.")),
            new Choice("Valeu, morcegao.", L(B, B, "...Nao me chame assim.")));
        return new List<Beat> { first };
    }

    List<Beat> TalkCoringa()
    {
        var J = Cast.Coringa;
        return new List<Beat>
        {
            new Beat(Bg.Ward, A, J, J, "Ora, ora! O taxista dos pasteis! Gostou da minha nova cela de vidro? Vista privilegiada pro patio!"),
            new Beat(Bg.Ward, A, J, A, "Gostei mais do pastel a tres reais. Grande abraco pra voce, ai dentro."),
            new Beat(Bg.Ward, A, J, J, "HAHAHA! Um dia eu saio, e o primeiro passageiro sou eu. Corrida longa, sem gorjeta!"),
        };
    }

    List<Beat> TalkStrange()
    {
        var S = Cast.Strange;
        return new List<Beat>
        {
            L(S, S, "Senhor Carrara. Sua frequencia cardiaca subiu 12% quando entrou no patio. Interessante."),
            L(S, A, "E porque o senhor fica atras de mim falando baixo, doutor. Assusta qualquer um."),
            L(S, S, "Termine as rodadas. A final e comigo. Eu ja sei o placar."),
        };
    }

    List<Beat> Yard(Face f)
    {
        switch (f.id)
        {
            case "pinguim": return new List<Beat> { L(f, f, Game.I.ArkStage > 0 ? "Perdi para um taxista. Meus capangas nunca vao me deixar esquecer. Uenk." : "Aposto cem passaros de origami que voce cai na primeira rodada, taxista."), L(f, A, "Aposta aceita. Mas pago em pastel.") };
            case "ras": return new List<Beat> { L(f, f, Game.I.ArkStage > 1 ? "Voce me venceu com o caos de quem nao planeja. Isso tambem e uma forma de disciplina." : "Ja ouviu falar do Poco de Lazaro? Um banho e voce volta mais jovem. Vou precisar dele depois de te vencer."), L(f, A, "Banho quente e o que eu quero, com essa chuva.") };
            case "harley": return new List<Beat> { L(f, f, Game.I.ArkStage > 2 ? "Voce me venceu, mas eu te perdoo. Voce tem cara de quem gosta de hiena!" : "Oi, docinho! Ja viu o Sr. C? Ele ta na cela de vidro fazendo careta pro guarda. Tao fofo!"), L(f, A, "Fofo nao e bem a palavra que eu usaria, moca.") };
            case "duascaras": return new List<Beat> { L(f, f, "Eu deixo a moeda decidir se falo com voce."), L(f, null, "(Ele joga a moeda. Cai de pe. Ele fica em silencio, sem saber o que fazer.)"), L(f, A, "Isso nunca aconteceu antes, ne?") };
            default: return new List<Beat> { L(f, f, "...") };
        }
    }

    List<Beat> TalkJasonFree() => new List<Beat> { L(Cast.Jason, Cast.Jason, "Fico por perto ate o torneio acabar. Se alguem tentar fugir, eu resolvo. Do meu jeito, mas sem exagero, prometi pro velho.") };

    List<Beat> TalkCrocFree() => new List<Beat> { L(Cast.Croc, Cast.Croc, "Croc subiu pra tomar chuva. Esgoto ta muito cheio de rato fofoqueiro.") };

    List<Beat> TalkBebela()
    {
        var B = Cast.Bebela;
        return new List<Beat>
        {
            L(B, B, "Amor! Voce me trouxe pra um MANICOMIO de lua de mel? Pelo menos tem jardim, ne."),
            L(B, A, "E so trabalho, Bebela. Depois a gente vai pra Copacabana, eu juro pela Dona Nene."),
        };
    }

    List<Beat> Estufa() => new List<Beat>
    {
        L(null, null, "ESTUFA BOTANICA. Trepadeiras enormes cobrem o vidro. Uma rosa vermelha se vira quando voce passa."),
        L(null, A, "Planta que olha pra gente? Nao rego, nao encosto, nao comento."),
    };

    List<Beat> Frio() => new List<Beat>
    {
        L(null, null, "LABORATORIO CRIOGENICO. Uma camara de vidro congelada e um bilhete: 'Nao desligar. Por ela.'"),
        L(null, A, "Ar-condicionado desses no taxi e eu ficava rico no verao do Rio."),
    };

    List<Beat> Escritorio() => new List<Beat>
    {
        new Beat(Bg.Office, A, null, null, "ESCRITORIO DO DIRETOR. Monitores mostram cada cela. Na mesa, uma pasta: 'PROTOCOLO SINUCA - SUJEITO: CARRARA, A.'"),
        new Beat(Bg.Office, A, null, A, "Ele anotou ate que eu como pastel de queijo com catchup. Isso e invasao de privacidade!"),
    };

    List<Beat> Mansao() => new List<Beat>
    {
        L(null, null, "MANSAO ARKHAM. O fundador construiu o asilo no lugar da casa da familia. Os quadros parecem seguir voce com os olhos."),
        L(null, A, "Casa assombrada eu so entro com o taximetro ligado."),
    };

    List<Beat> Cha() => new List<Beat>
    {
        L(null, null, "Uma mesa de cha posta na chuva, com cartola, bule rachado e um cartao: 'Todo dia e desaniversario. Menos hoje.'"),
        L(null, A, "Quem deixa cha na chuva nao merece biscoito."),
    };

    List<Beat> Veneno() => new List<Beat>
    {
        L(null, null, "Um tanque com liquido verde borbulhando e tubos saindo. A placa diz: 'NAO E ISOTONICO'."),
        L(null, A, "Ja tomei coisa pior em posto de estrada."),
    };

    List<Beat> Milharal() => new List<Beat>
    {
        L(null, null, "Um milharal seco no meio do patio. Um espantalho de saco na cabeca. Voce poderia jurar que ele piscou."),
        L(null, A, "Medo? Eu? Eu sou taxista no Rio, rapaz. Espantalho e fichinha."),
    };

    List<Beat> Estatua() => new List<Beat>
    {
        L(null, null, "ESTATUA DO FUNDADOR. Na base, alguem riscou um ponto de interrogacao verde e escreveu: 'Quem constroi uma prisao para salvar a mente?'"),
        L(null, A, "Sei la. Mas quem constroi taxi pra salvar a familia sou eu."),
    };

    // ---------------- Desenho ----------------

    int X(float wx) => Mathf.RoundToInt(wx - cam.x);
    int Y(float wy) => Mathf.RoundToInt(wy - cam.y);
    void R(PixelCanvas c, float x, float y, int w, int h, Color32 col) => c.Rect(X(x), Y(y), w, h, col);

    public void Draw(PixelCanvas c)
    {
        ArkhamArt.Sky(c, 120, t);
        // ilha ao fundo e Gotham do outro lado da baía
        for (int k = 0; k < 12; k++)
        {
            int bx = (int)Mathf.Repeat(k * 60 - cam.x * 0.3f, 720) - 40, bh = 30 + (k * 37) % 40;
            c.Rect(bx, Y(60) - bh + 20, 34, bh, new Color32(30, 30, 44, 255));
            for (int w = 0; w < bh - 6; w += 6) c.Rect(bx + 4 + (w % 12), Y(60) - bh + 24 + w, 2, 2, new Color32(170, 150, 90, 255));
        }
        DrawBuildings(c);
        // pátio: pedra e grama molhada
        for (int y = WallBottom; y < WorldH; y += 10)
            for (float x = Mathf.Floor(cam.x / 10) * 10; x < cam.x + 330; x += 10)
                R(c, x, y, 10, 10, ((int)(x / 10) * 7 + y / 10 * 3) % 5 == 0 ? new Color32(48, 60, 40, 255) : new Color32(56, 58, 54, 255));
        R(c, cam.x, WallBottom, 320, 3, ArkhamArt.StoneDark);
        // caminho de pedra
        R(c, cam.x, 214, 320, 14, new Color32(76, 74, 80, 255));
        for (float x = Mathf.Floor(cam.x / 14) * 14; x < cam.x + 330; x += 14) R(c, x, 214, 1, 14, ArkhamArt.StoneDark);
        DrawCourtyard(c);

        var actors = new List<(float y, System.Action draw)>();
        actors.Add((pos.y, () => Rider.Draw(c, X(pos.x), Y(pos.y), facing, moving ? walkT : 0, t)));
        foreach (var n in npcs)
        {
            var nn = n;
            actors.Add((n.p.y, () => Overworld.Walker(c, nn.face, X(nn.p.x), Y(nn.p.y), 0, 0)));
        }
        actors.Sort((a, b) => a.y.CompareTo(b.y));
        foreach (var a in actors) a.draw();

        for (int i = 0; i < 4; i++) ArkhamArt.Searchlight(c, X(200 + i * 420), Y(260), t, i);
        ArkhamArt.Rain(c, t);
        DrawHud(c);
    }

    void Facade(PixelCanvas c, float x, int y, int w, string sign, Color32 signCol, float doorX)
    {
        ArkhamArt.Wall(c, X(x), Y(y), w, WallBottom - y, t);
        R(c, doorX - 11, WallBottom - 22, 22, 22, new Color32(16, 14, 18, 255));
        R(c, doorX - 9, WallBottom - 20, 18, 20, new Color32(50, 40, 34, 255));
        R(c, doorX - 1, WallBottom - 20, 2, 20, new Color32(30, 24, 20, 255));
        R(c, doorX - 14, WallBottom - 26, 4, 4, ArkhamArt.Lamp); R(c, doorX + 10, WallBottom - 26, 4, 4, ArkhamArt.Lamp);
        int sw = PixelCanvas.TextWidth(PixelCanvas.Clean(sign)) + 8;
        R(c, x + w / 2 - sw / 2, WallBottom - 40, sw, 11, new Color32(20, 18, 22, 255));
        c.TextCenter(sign, X(x + w / 2), Y(WallBottom - 38), signCol, 1, false);
    }

    void DrawBuildings(PixelCanvas c)
    {
        // portão com o heliponto
        R(c, 20, 70, 150, WallBottom - 70, ArkhamArt.StoneDark);
        R(c, 50, 60, 6, 90, Pal.Black); R(c, 134, 60, 6, 90, Pal.Black);
        for (int k = 0; k < 10; k++) R(c, 60 + k * 7, 80, 2, 70, new Color32(30, 30, 34, 255));
        c.TextCenter("ASILO ARKHAM", X(95), Y(66), new Color32(200, 190, 160, 255), 1, true);
        Facade(c, 190, 60, 170, "ALA PSIQUIATRICA", new Color32(200, 220, 220, 255), 280);
        // salão do torneio com relógio
        Facade(c, 380, 40, 240, "SALAO DO TORNEIO", ArkhamArt.Warning, 500);
        R(c, 480, 10, 40, 30, ArkhamArt.StoneDark); c.Circle(X(500), Y(24), 8, new Color32(220, 210, 170, 255));
        c.Line(X(500), Y(24), X(500), Y(19), Pal.Black); c.Line(X(500), Y(24), X(504), Y(26), Pal.Black);
        Facade(c, 640, 50, 160, "SEGURANCA MAXIMA", ArkhamArt.Blood, 720);
        // estufa de vidro
        R(c, 820, 70, 140, WallBottom - 70, new Color32(40, 70, 50, 255));
        for (int k = 0; k < 7; k++) R(c, 826 + k * 20, 76, 16, 50, new Color32(80, 140, 90, 160));
        for (int k = 0; k < 12; k++) R(c, 822 + k * 11, 70 + (k * 13) % 30, 3, 20, new Color32(40, 120, 50, 255));
        R(c, 880, WallBottom - 22, 20, 22, new Color32(20, 40, 24, 255));
        c.TextCenter("ESTUFA", X(890), Y(WallBottom - 38), new Color32(140, 220, 120, 255), 1, false);
        Facade(c, 980, 60, 140, "CRIOGENIA", new Color32(140, 220, 255, 255), 1050);
        for (int k = 0; k < 8; k++) R(c, 990 + k * 16, 60, 3, 4 + k % 3, new Color32(200, 240, 255, 255));
        Facade(c, 1140, 30, 160, "DIRETORIA", new Color32(230, 200, 140, 255), 1220);
        Facade(c, 1320, 60, 160, "ARQUIVO", new Color32(220, 220, 200, 255), 1400);
        Facade(c, 1500, 20, 190, "MANSAO ARKHAM", new Color32(200, 160, 120, 255), 1600);
        // telhado pontudo da mansão
        for (int k = 0; k < 30; k++) R(c, 1530 + k, 20 - k / 2, 130 - k * 2 > 0 ? 130 - k * 2 : 1, 1, ArkhamArt.StoneDark);
    }

    void DrawCourtyard(PixelCanvas c)
    {
        // Batwing pousado
        R(c, 60, 204, 70, 8, new Color32(26, 26, 32, 255));
        R(c, 50, 208, 90, 3, new Color32(36, 36, 44, 255));
        R(c, 86, 198, 18, 8, new Color32(26, 26, 32, 255)); R(c, 90, 199, 10, 3, new Color32(60, 150, 220, 255));
        R(c, 60, 212, 4, 6, Pal.Black); R(c, 126, 212, 4, 6, Pal.Black);
        // mesa de chá do Chapeleiro
        R(c, 290, 266, 54, 10, new Color32(210, 200, 180, 255)); R(c, 292, 276, 3, 6, new Color32(90, 60, 40, 255)); R(c, 339, 276, 3, 6, new Color32(90, 60, 40, 255));
        R(c, 300, 260, 6, 6, new Color32(200, 80, 120, 255)); R(c, 316, 254, 10, 10, Pal.Black); R(c, 313, 263, 16, 2, Pal.Black); R(c, 316, 260, 10, 1, Pal.Red);
        R(c, 332, 261, 5, 5, new Color32(240, 240, 240, 255));
        // bueiro do Crocodilo
        c.Circle(X(900), Y(266), 9, new Color32(40, 40, 44, 255));
        c.Ring(X(900), Y(266), 9, new Color32(90, 90, 96, 255));
        for (int k = -6; k <= 6; k += 3) R(c, 900 + k, 260, 1, 12, new Color32(20, 20, 22, 255));
        if ((int)(t * 2) % 5 == 0) { c.Circle(X(898), Y(262), 1.5f, ArkhamArt.Warning); c.Circle(X(903), Y(262), 1.5f, ArkhamArt.Warning); }
        // tanque de veneno do Bane
        R(c, 640, 286, 30, 30, new Color32(60, 60, 66, 255));
        R(c, 644, 290, 22, 22, new Color32(60, 160, 60, 255));
        for (int k = 0; k < 3; k++) c.Circle(X(650 + k * 6), Y(310 - Mathf.Repeat(t * 12 + k * 7, 18)), 1.5f, new Color32(140, 230, 120, 255));
        R(c, 668, 296, 12, 2, new Color32(90, 90, 96, 255));
        // milharal com o espantalho
        for (int k = 0; k < 12; k++) R(c, 1100 + k * 5, 280 + (k % 3) * 4, 2, 40 - (k % 3) * 4, new Color32(170, 150, 80, 255));
        R(c, 1128, 270, 2, 30, new Color32(90, 60, 40, 255)); R(c, 1120, 278, 18, 2, new Color32(90, 60, 40, 255));
        R(c, 1124, 262, 10, 10, new Color32(190, 170, 120, 255)); R(c, 1126, 266, 2, 2, Pal.Black); R(c, 1130, 266, 2, 2, Pal.Black); R(c, 1126, 269, 6, 1, Pal.Black);
        R(c, 1123, 272, 12, 10, new Color32(100, 80, 60, 255));
        // estátua do fundador
        R(c, 1560, 226, 26, 12, ArkhamArt.StoneLight);
        R(c, 1566, 196, 14, 30, ArkhamArt.Stone); R(c, 1568, 188, 10, 10, ArkhamArt.Stone);
        R(c, 1562, 236, 22, 2, ArkhamArt.StoneDark);
        // troféus
        int m = TrophyMask;
        for (int i = 0; i < Trophies.Length; i++)
            if ((m & (1 << i)) == 0) ArkhamArt.Trophy(c, X(Trophies[i].x), Y(Trophies[i].y), t);
        // poças
        foreach (var px in new[] { 200, 520, 980, 1330, 1640 }) R(c, px, 296, 26, 4, new Color32(80, 96, 120, 160));
    }

    void DrawHud(PixelCanvas c)
    {
        c.Rect(0, 0, 320, 14, Pal.A(Pal.Black, 200));
        c.Text("ASILO ARKHAM", 4, 4, new Color32(200, 190, 160, 255), 1, true);
        c.Text("CAIXINHA R$ " + Game.I.TaxiCash, 72, 4, Pal.Gold, 1, true);
        c.Text("? " + TrophiesFound + "/" + Trophies.Length, 160, 4, ArkhamArt.Riddler, 1, true);
        int s = Game.I.ArkStage;
        string goal = s < Game.Prisao.Length ? "PRISAO " + (s + 1) + "/" + Game.Prisao.Length : "ALTA MEDICA";
        c.Text(goal, 316 - PixelCanvas.TextWidth(PixelCanvas.Clean(goal)), 4, Pal.White, 1, true);

        string prompt = null;
        var npc = NearNpc();
        if (npc != null) prompt = "E: FALAR COM " + npc.face.name.ToUpperInvariant();
        else { var pl = NearPlace(); if (pl != null) prompt = pl.prompt; }
        if (prompt != null)
        {
            int w = PixelCanvas.TextWidth(PixelCanvas.Clean(prompt)) + 12;
            c.Box(160 - w / 2, 164, w, 13, Pal.Navy, Pal.Yellow);
            c.TextCenter(prompt, 160, 168, Pal.Yellow, 1);
        }
        else c.TextCenter(Rider.Hint, 160, 170, Pal.A(Pal.White, 220), 1, true);

        if (Input.GetKey(KeyCode.Tab)) Missions.DrawArkham(c);
        if (toastTime > 0)
        {
            int w = PixelCanvas.TextWidth(PixelCanvas.Clean(toast)) + 12;
            c.Box(160 - w / 2, 34, w, 13, Pal.DarkRed, Pal.Gold);
            c.TextCenter(toast, 160, 38, Pal.Gold, 1);
        }
    }
}
