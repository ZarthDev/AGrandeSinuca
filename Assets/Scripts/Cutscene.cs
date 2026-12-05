using System.Collections.Generic;
using UnityEngine;

public enum Bg { Street, StreetNight, House, Party, Pastelaria, Bar, Oficina, Black, Beach, Stadium, Studio, Vegas, Casino, Arena, Batcave, Arkham, Ward, Sewer, Office, Hall }

/// <summary>Uma fala: cenário, quem está à esquerda e à direita, e quem fala.</summary>
public class Beat
{
    public Bg bg;
    public Face left, right;
    public Face speaker; // null = narrador
    public string text;
    public bool taxi;
    public List<Choice> choices; // opções de resposta mostradas ao fim desta fala

    public Beat Ask(params Choice[] options) { choices = new List<Choice>(options); return this; }

    public Beat(Bg bg, Face left, Face right, Face speaker, string text, bool taxi = false)
    {
        this.bg = bg; this.left = left; this.right = right; this.speaker = speaker; this.text = text; this.taxi = taxi;
    }
}

/// <summary>Uma resposta que o jogador pode escolher: efeito opcional e as falas que vêm depois.</summary>
public class Choice
{
    public string text;
    public System.Action effect;
    public List<Beat> reply;

    public Choice(string text, params Beat[] reply) : this(text, null, reply) { }

    public Choice(string text, System.Action effect, params Beat[] reply)
    {
        this.text = text; this.effect = effect; this.reply = new List<Beat>(reply);
    }
}

/// <summary>Cutscene com texto datilografado, retratos falando e cenário animado.</summary>
public class Cutscene : IScreen
{
    const float CharsPerSecond = 38f;

    readonly List<Beat> beats;
    readonly System.Action onDone;
    int index;
    float t, typed;
    bool done;
    int choiceSel;

    bool Choosing => Cur.choices != null && typed >= PixelCanvas.Clean(Cur.text).Length;
    static int ChoiceY(int i, int n) => 112 - (n - i) * 12;

    public Cutscene(List<Beat> beats, System.Action onDone)
    {
        this.beats = beats;
        this.onDone = onDone;
        Game.I.Music.Play(Song.Cutscene, 0.45f, false);
    }

    Beat Cur => beats[index];

    public void Update(float dt)
    {
        t += dt;
        int before = (int)typed;
        typed += dt * CharsPerSecond * Options.TextSpeed;
        int len = PixelCanvas.Clean(Cur.text).Length;
        if ((int)typed != before && (int)typed < len && (int)typed % 2 == 0) Game.I.Sfx.Play(Game.I.Sfx.type, 0.4f);

        if (Input.GetKeyDown(KeyCode.Escape)) { Finish(); return; }
        if (Choosing) { UpdateChoice(); return; }
        if (Game.I.Clicked || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return)) Advance();
    }

    void UpdateChoice()
    {
        var ch = Cur.choices;
        int prev = choiceSel;
        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S)) choiceSel = (choiceSel + 1) % ch.Count;
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W)) choiceSel = (choiceSel + ch.Count - 1) % ch.Count;
        bool click = false;
        for (int i = 0; i < ch.Count; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i)) { choiceSel = i; Pick(); return; }
            if (Mathf.Abs(Game.I.Mouse.y - (ChoiceY(i, ch.Count) + 4)) < 6 && Game.I.Mouse.x > 40)
            {
                if (Game.I.MouseMoved) choiceSel = i;
                if (Game.I.Clicked && choiceSel == i) click = true;
            }
        }
        if (prev != choiceSel) Game.I.Sfx.Play(Game.I.Sfx.blip);
        if (click || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return)) Pick();
    }

    /// <summary>Aplica a resposta escolhida e insere as falas seguintes logo depois desta.</summary>
    void Pick()
    {
        var choice = Cur.choices[choiceSel];
        Cur.choices = null;
        choice.effect?.Invoke();
        beats.InsertRange(index + 1, choice.reply);
        choiceSel = 0;
        Game.I.Sfx.Play(Game.I.Sfx.power);
        Advance();
    }

    /// <summary>Completa o texto da fala ou passa para a próxima.</summary>
    public void Advance()
    {
        if (Choosing) { Pick(); return; }
        int len = PixelCanvas.Clean(Cur.text).Length;
        if (typed < len) typed = len;
        else if (index + 1 < beats.Count) { index++; typed = 0; Game.I.Sfx.Play(Game.I.Sfx.blip); }
        else Finish();
    }

    /// <summary>
    /// Tela a abrir quando a conversa atual terminar, no lugar do retorno normal.
    /// Uma escolha pode marcar isso para começar uma missão (partida, corrida, duelo).
    /// </summary>
    public static System.Action After;

    void Finish()
    {
        if (done) return;
        done = true;
        var after = After;
        After = null;
        if (after != null) after(); else onDone();
    }

    public void Draw(PixelCanvas c)
    {
        var b = Cur;
        switch (b.bg)
        {
            case Bg.Street: Art.Street(c, t * 50, t, false); c.ShiftUp(30); break;
            case Bg.StreetNight: Art.Street(c, t * 50, t, true); c.ShiftUp(30); break;
            case Bg.House: Art.House(c, t, false); break;
            case Bg.Party: Art.House(c, t, true); break;
            case Bg.Pastelaria: Art.Pastelaria(c, t); break;
            case Bg.Oficina: Art.Oficina(c, t); break;
            case Bg.Bar: Art.BarRoom(c, t); Art.Crowd(c, t, 150); break;
            case Bg.Beach: CopaArt.Beach(c, t); break;
            case Bg.Stadium: CopaArt.Stadium(c, t); break;
            case Bg.Studio: CopaArt.Studio(c, t); break;
            case Bg.Vegas: VegasArt.Strip(c, t); break;
            case Bg.Casino: VegasArt.Casino(c, t); break;
            case Bg.Arena: VegasArt.Arena(c, t); break;
            case Bg.Batcave: VegasArt.Batcave(c, t); break;
            case Bg.Arkham: ArkhamArt.Courtyard(c, t); break;
            case Bg.Ward: ArkhamArt.Ward(c, t); break;
            case Bg.Sewer: ArkhamArt.Sewer(c, t); break;
            case Bg.Office: ArkhamArt.Office(c, t); break;
            case Bg.Hall: ArkhamArt.Hall(c, t); break;
            default: c.Clear(Pal.Black); break;
        }
        if (b.taxi) Art.Taxi(c, 138, 100, t);

        bool talking = (int)typed < PixelCanvas.Clean(b.text).Length && (int)(t * 10) % 2 == 0;
        bool blink = Mathf.Repeat(t, 2.9f) < 0.12f;
        if (b.left != null) DrawActor(c, b.left, 16, b.speaker == b.left, talking, blink, false);
        if (b.right != null) DrawActor(c, b.right, 256, b.speaker == b.right, talking, blink, true);

        // caixa de diálogo
        c.Box(6, 120, 308, 56, Pal.A(Pal.Navy, 235), Pal.Yellow);
        string who = b.speaker != null ? b.speaker.name : "NARRADOR";
        int nw = PixelCanvas.TextWidth(PixelCanvas.Clean(who), 1) + 10;
        c.Box(12, 113, nw, 11, Pal.DarkRed, Pal.Yellow);
        c.Text(who, 17, 116, Pal.Yellow);

        var clean = PixelCanvas.Clean(b.text);
        var lines = PixelCanvas.Wrap(clean, 72);
        int budget = (int)typed;
        for (int i = 0; i < lines.Count && i < 4 && budget > 0; i++)
        {
            var line = lines[i].Substring(0, Mathf.Min(budget, lines[i].Length));
            c.Text(line, 16, 130 + i * 10, Pal.White, 1, true);
            budget -= lines[i].Length + 1;
        }
        if ((int)typed >= clean.Length && (int)(t * 3) % 2 == 0) c.Text(">", 300, 166, Pal.Yellow);
        c.Text("ESC PULA", 268, 4, Pal.A(Pal.White, 140));

        if (Choosing)
        {
            var ch = b.choices;
            int w = 0;
            foreach (var o in ch) w = Mathf.Max(w, PixelCanvas.TextWidth(PixelCanvas.Clean(o.text)));
            w += 26;
            int x = 160 - w / 2;
            c.Box(x, ChoiceY(0, ch.Count) - 4, w, ch.Count * 12 + 6, Pal.A(Pal.Black, 230), Pal.Cyan);
            for (int i = 0; i < ch.Count; i++)
            {
                bool on = i == choiceSel;
                int y = ChoiceY(i, ch.Count);
                c.Text((i + 1) + ". " + ch[i].text, x + 8, y, on ? Pal.Yellow : Pal.White);
                if (on && (int)(t * 4) % 2 == 0) c.Text(">", x + 3, y, Pal.Yellow);
            }
        }
    }

    static void DrawActor(PixelCanvas c, Face f, int x, bool speaking, bool talking, bool blink, bool flip)
    {
        int bob = speaking ? Mathf.RoundToInt(Mathf.Sin(Time.time * 8) * 1) : 0;
        Art.Portrait(c, f, x, (speaking ? 56 : 60) + bob, 3, speaking && talking, blink, flip);
    }
}

/// <summary>Roteiro da campanha.</summary>
public static class Story
{
    static Face A => Cast.Acostinho;

    public static List<Beat> Intro => new List<Beat>
    {
        new Beat(Bg.Street, null, null, null, "Suburbio do Rio. Sexta-feira, 40 graus a sombra, e a sombra cobrando taxa.", true),
        new Beat(Bg.Street, A, null, A, "Acostinho Carrara: taxista, empresario, visionario... e liso que nem bola branca.", true),
        new Beat(Bg.House, A, Cast.Bebela, Cast.Bebela, "Acostinho! Sabado e o aniversario da mamae e voce PROMETEU os pasteis do Beicola!"),
        new Beat(Bg.House, A, Cast.Bebela, A, "Prometi, Bebela. Promessa de taxista e que nem bandeira dois: vale ate depois da meia-noite."),
        new Beat(Bg.House, A, Cast.Nene, Cast.Nene, "Ai, Acostinho... cem pasteizinhos. Do Beicola. Sem vento dentro, viu?"),
        new Beat(Bg.Pastelaria, A, Cast.Beicola, Cast.Beicola, "Cem pasteis caprichados? R$ 1.500, Acostinho. Adiantado. Fiado eu so faco amanha."),
        new Beat(Bg.Pastelaria, A, Cast.Beicola, A, "R$ 1.500?! Isso e corrida de taxi ate a Disney, Beicola!"),
        new Beat(Bg.StreetNight, A, null, A, "Peraí... o campeonato de sinuca do bairro paga exatamente R$ 1.500 ao campeao!", true),
        new Beat(Bg.StreetNight, A, null, A, "Bebela que nao me ouca: OPERACAO TAXISTA... iniciada!", true),
    };

    public static List<Beat> BeforeStage(int i)
    {
        switch (i)
        {
            case 0:
                return new List<Beat>
                {
                    new Beat(Bg.Bar, A, Cast.Tucao, null, "Primeira rodada. O bar esta lotado e o ventilador de teto ja desistiu."),
                    new Beat(Bg.Bar, A, Cast.Tucao, Cast.Tucao, "Ih, o cunhado! Vai perder ate a bandeirada, Acostinho. Eu treinei a semana toda... no sofa."),
                    new Beat(Bg.Bar, A, Cast.Tucao, A, "Tucao, taxista nao perde. So faz o caminho mais longo ate a vitoria."),
                };
            case 1:
                return new List<Beat>
                {
                    new Beat(Bg.Bar, A, Cast.Lineuzinho, Cast.Lineuzinho, "Acostinho, essa mesa esta 3 milimetros fora do nivel. Isso fere quatro normas da fiscalizacao."),
                    new Beat(Bg.Bar, A, Cast.Lineuzinho, A, "Fiscal, a unica coisa vencida nesse bar hoje vai ser voce."),
                    new Beat(Bg.Bar, A, Cast.Lineuzinho, Cast.Lineuzinho, "Bola 8, menos tempo por tacada. E eu nao erro: calculo o angulo com regua."),
                };
            case 2:
                return new List<Beat>
                {
                    new Beat(Bg.Bar, A, Cast.Caco, null, "Quartas de final. Um homem de terno entra no bar segurando o nariz."),
                    new Beat(Bg.Bar, A, Cast.Caco, Cast.Caco, "Sinuca de suburbio, mesa de feltro gasto, taco de cabo de vassoura... Que programa mais popular!"),
                    new Beat(Bg.Bar, A, Cast.Caco, Cast.Caco, "Eu so vim porque o meu Rolex quebrou e o motorista sumiu. Voce dirige, por acaso?"),
                    new Beat(Bg.Bar, A, Cast.Caco, A, "Dirijo, Caco. E hoje eu vou te levar pra casa: derrotado, com bandeira dois."),
                };
            case 3:
                return new List<Beat>
                {
                    new Beat(Bg.Bar, A, Cast.Raimundo, null, "Semifinal. Alguem colocou um quadro-negro do lado da mesa."),
                    new Beat(Bg.Bar, A, Cast.Raimundo, Cast.Raimundo, "Aluno Acostinho! Pergunta valendo ponto: quantos graus tem o angulo da tabela?"),
                    new Beat(Bg.Bar, A, Cast.Raimundo, A, "Professor, eu so sei o angulo da curva da Avenida Brasil. Serve?"),
                    new Beat(Bg.Bar, A, Cast.Raimundo, Cast.Raimundo, "Zero! Vai ter que provar na mesa. Senta que hoje tem prova oral... e de sinuca."),
                };
            default:
                return new List<Beat>
                {
                    new Beat(Bg.StreetNight, null, Cast.Paulao, null, "A grande final. Do lado de fora, uma Kombi estaciona em cima da calcada.", true),
                    new Beat(Bg.Bar, A, Cast.Paulao, Cast.Paulao, "Eu sou o Paulao da Kombi. Rei da cacapa. Invicto desde o tempo da ficha de telefone."),
                    new Beat(Bg.Bar, A, Cast.Paulao, A, "Kombi contra taxi, Paulao? Ponto final. E o ponto e meu."),
                    new Beat(Bg.Bar, A, Cast.Paulao, null, "Bola 8. O Paulao quase nao erra. Os pasteis da Dona Nene dependem disso."),
                };
        }
    }

    public static List<Beat> AfterStage(int i, int money)
    {
        var faces = new[] { Cast.Tucao, Cast.Lineuzinho, Cast.Caco, Cast.Raimundo };
        var lines = new[]
        {
            "Perdi pro cunhado... vou ter que pedir dinheiro emprestado pra ele de novo.",
            "Vou registrar uma reclamacao formal. Em tres vias.",
            "Perder para um taxista. Isso nao sai do bar, entendeu? Nem da novela.",
            "Muito bem, aluno. Nota dez. Mas o diploma eu so entrego mes que vem."
        };
        return new List<Beat>
        {
            new Beat(Bg.Bar, A, faces[i], faces[i], lines[i]),
            new Beat(Bg.Bar, A, faces[i], A, "Orcamento do Beicola: R$ " + money + " de R$ " + Game.Goal + ". O taximetro ta rodando!"),
        };
    }

    public static List<Beat> Defeat(int i) => new List<Beat>
    {
        new Beat(Bg.Bar, A, Game.Stages[i].rival, Game.Stages[i].rival, "Hahaha! Volta pro ponto de taxi, Acostinho!"),
        new Beat(Bg.Bar, A, Game.Stages[i].rival, A, "A cacapa estava torta, isso e sabotagem! Exijo revanche! Bebela nao pode saber disso."),
    };

    public static List<Beat> Ending => new List<Beat>
    {
        new Beat(Bg.Bar, A, Cast.Paulao, Cast.Paulao, "Perdi... pra um taxi. Vou vender a Kombi e comprar uma bicicleta."),
        new Beat(Bg.Bar, A, null, A, "CAMPEAO DO BAIRRO! R$ 1.500 na mao! Taxista, empresario, visionario... e agora atleta!"),
        new Beat(Bg.Pastelaria, A, Cast.Beicola, Cast.Beicola, "Dinheiro contado, pastel garantido. Cem pasteis, nenhum de vento. Palavra de Beicola."),
        new Beat(Bg.Party, Cast.Nene, Cast.Bebela, Cast.Bebela, "Acostinho... os pasteis do Beicola! Voce cumpriu a promessa!"),
        new Beat(Bg.Party, Cast.Nene, A, Cast.Nene, "Ai, meu genro... voce e um genro de ouro. Quer um pastelzinho?"),
        new Beat(Bg.Party, Cast.Nene, A, A, "Eu sempre disse, Dona Nene. Agora... alguem viu o meu taco? Tem campeonato estadual mes que vem!"),
        new Beat(Bg.Black, null, null, null, "FIM DO CAMPEONATO DO BAIRRO. Mas a historia continua..."),
    };

    /// <summary>Depois do título do bairro: o convite para o estadual em Copacabana.</summary>
    public static List<Beat> Convite => new List<Beat>
    {
        new Beat(Bg.House, A, Cast.Carteiro, Cast.Carteiro, "Acostinho! Carta registrada. Dessa vez nao e do Detran: e da Federacao de Sinuca!"),
        new Beat(Bg.House, A, Cast.Carteiro, A, "'O campeao do bairro esta convidado para o CAMPEONATO ESTADUAL, na orla de Copacabana.'"),
        new Beat(Bg.House, A, Cast.Bebela, Cast.Bebela, "Copacabana?! Amor, me leva! Eu quero ver o mar, o calcadao, o Maracana!"),
        new Beat(Bg.House, A, Cast.Nene, Cast.Nene, "Vai, meu filho. Mas o bairro continua aqui. Volta pra comer pastel."),
        new Beat(Bg.Street, A, null, A, "Taxi abastecido, taco no porta-malas. Rumo a zona sul!", true),
    };

    /// <summary>Primeira chegada a Copacabana.</summary>
    public static List<Beat> Chegada => new List<Beat>
    {
        new Beat(Bg.Beach, A, null, A, "Copacabana! O mar, o calcadao de ondinha, o Cristo la de longe... e eu de taxi!"),
        new Beat(Bg.Beach, A, Cast.Mion, Cast.Mion, "Olha so quem chegou! O campeao do suburbio! Eu sou o apresentador e o campeao atual do estadual. Te vejo na final... se voce chegar!"),
        new Beat(Bg.Beach, A, Cast.Mion, A, "Pode separar o microfone, Mion. Na final quem vai falar e o taco."),
        new Beat(Bg.Beach, A, null, null, "DICA: o Botequim da Orla sedia o estadual. Ha missoes pela orla (TAB). O onibus leva de volta ao bairro."),
    };

    public static List<Beat> VoltaBairro => new List<Beat>
    {
        new Beat(Bg.Street, A, Cast.Tucao, Cast.Tucao, "Olha quem voltou! O turista de Copacabana! Trouxe lembrancinha, cunhado?"),
        new Beat(Bg.Street, A, Cast.Tucao, A, "Trouxe areia no sapato, Tucao. Serve?"),
    };

    public static List<Beat> EstadualBefore(int i)
    {
        var rival = Game.Estadual[i].rival;
        string line = i == 0 ? "Bom dia, taxista! Hoje no cardapio: sinuca ao ponto, com uma pitada de humilhacao. Vamos cozinhar?"
            : i == 1 ? "Taxista, no meu tempo eu jogava melhor que todo mundo. Na sinuca tambem. Pode perguntar pra qualquer um."
            : i == 2 ? "(O Saltitao pula tres vezes, bate no peito e aponta pro taco. Nao diz nada. Nem precisa.)"
            : "Senhoras e senhores, a GRANDE FINAL! E o desafiante e... um taxista! Sera que ele aguenta a pressao do palco?";
        return new List<Beat>
        {
            new Beat(Bg.Beach, A, rival, null, "CAMPEONATO ESTADUAL - " + Game.Estadual[i].title),
            new Beat(Bg.Bar, A, rival, rival, line),
            new Beat(Bg.Bar, A, rival, A, i == 3 ? "Aguento sim, Mion. Taxista vive sob pressao: a do pneu e a da sogra." : "Vamos nessa. O taximetro ta rodando."),
        };
    }

    public static List<Beat> EstadualAfter(int i) => new List<Beat>
    {
        new Beat(Bg.Bar, A, Game.Estadual[i].rival, Game.Estadual[i].rival, i == 0 ? "Perdi, mas a receita foi boa! Volta aqui que eu faco um bolo pra comemorar."
            : i == 1 ? "Hoje o adversario teve sorte. So isso. No meu tempo..."
            : i == 2 ? "(O Saltitao abaixa a cabeca e da um abraco de urso no taxista. Esportividade.)"
            : "Que final! Eu perdi o titulo, mas ganhei um amigo. E um programa novo: 'O Taxista Campeao'!"),
        new Beat(Bg.Beach, A, null, A, "Mais uma! Premio na caixinha: R$ " + Game.Estadual[i].prize + "."),
    };

    public static List<Beat> EstadualDefeat(int i) => new List<Beat>
    {
        new Beat(Bg.Bar, A, Game.Estadual[i].rival, Game.Estadual[i].rival, "Volta pra orla e treina mais, taxista."),
        new Beat(Bg.Beach, A, null, A, "Perdi uma batalha, nao a guerra. Volto no botequim quando estiver pronto."),
    };

    public static List<Beat> EstadualEnding => new List<Beat>
    {
        new Beat(Bg.Bar, A, Cast.Mion, Cast.Mion, "Atencao, Brasil! O novo campeao estadual de sinuca e um taxista do suburbio! Que historia!"),
        new Beat(Bg.Beach, A, Cast.Bebela, Cast.Bebela, "CAMPEAO ESTADUAL! Amor, voce e o maior taxista-atleta do Rio de Janeiro!"),
        new Beat(Bg.Beach, A, Cast.Nene, Cast.Nene, "Meu genro na televisao! Vou contar pra rua inteira. Duas vezes."),
        new Beat(Bg.Beach, A, null, A, "E agora? Brasileiro? Mundial? Primeiro, um pastel do Beicola."),
        new Beat(Bg.Beach, A, null, null, "Na saida do botequim, um envelope dourado com cheiro de perfume caro e uma carta de baralho: um CORINGA."),
        new Beat(Bg.Beach, A, null, null, "'CAMPEONATO INTERNACIONAL DE SINUCA - LAS VEGAS. PREMIO: UMA PORSCHE MACAN ZERO. PATROCINIO: J. CORP.'"),
        new Beat(Bg.Beach, A, Cast.Bebela, Cast.Bebela, "LAS VEGAS?! Amor, cassino, show, neon... e uma Porsche! Eu ja vou fazer a mala!"),
        new Beat(Bg.Beach, A, null, A, "Taxista internacional. Quem diria. A van do aeroporto sai do fim da orla."),
        new Beat(Bg.Black, null, null, null, "CAMPEAO ESTADUAL! Pegue a VAN DO AEROPORTO (perto do Maracana) para Las Vegas. O bairro e Copacabana continuam abertos."),
    };

    public static List<Beat> KratosAparece => new List<Beat>
    {
        new Beat(Bg.Bar, A, Cast.Kratos, null, "As luzes do bar piscam. Um trovao. Um homem enorme, careca e barbudo entra pela porta."),
        new Beat(Bg.Bar, A, Cast.Kratos, Cast.Kratos, "Vi voce derrotar a ave e a criatura. Garoto... voce luta com um bastao de madeira. Me ensine."),
        new Beat(Bg.Bar, A, Cast.Kratos, A, "Bastao nao, chefe: TACO. E aqui no bairro a gente resolve tudo na sinuca."),
        new Beat(Bg.Bar, A, Cast.Kratos, Cast.Kratos, "Entao que seja. Nos encontraremos na orla."),
    };

    // ---------------- Las Vegas ----------------

    public static List<Beat> ChegadaVegas => new List<Beat>
    {
        new Beat(Bg.Vegas, A, null, null, "LAS VEGAS. Onze horas de voo, tres pasteis contrabandeados na mala e um taxista com os olhos brilhando."),
        new Beat(Bg.Vegas, A, Cast.Bebela, Cast.Bebela, "Amor, olha esse neon! Parece o bar do Beicola, so que com mais dinheiro."),
        new Beat(Bg.Vegas, A, Cast.Rey, Cast.Rey, "Welcome, my friend! Doctor Rey, cirurgiao das estrelas e jogador de sinuca nas horas vagas. Voce e o taxista brasileiro?"),
        new Beat(Bg.Vegas, A, Cast.Rey, A, "Sou eu. Vim buscar a Porsche. E, se sobrar tempo, conhecer o cassino."),
        new Beat(Bg.Vegas, A, Cast.Rey, Cast.Rey, "O torneio e na MEGA ARENA. Mas cuidado: o dono do patrocinio e... diferente. Ninguem nunca viu o rosto dele sem maquiagem."),
        new Beat(Bg.Black, null, null, null, "NOVO MUNDO: LAS VEGAS! Arena (campeonato), cassino, palco de rap, salao do Superman e o ponto de taxi."),
    };

    public static List<Beat> IntlBefore(int i)
    {
        var r = Game.Internacional[i].rival;
        var line = i == 0 ? new Beat(Bg.Arena, A, r, r, "(Respiracao pesada) Eu sou o seu adversario. O meu taco... e um sabre de luz. Junte-se ao lado sombrio da sinuca.")
            : i == 1 ? new Beat(Bg.Arena, A, r, r, "Na semi, taxista, eu opero a mesa com precisao de bisturi. Depois te dou um desconto na harmonizacao facial.")
            : new Beat(Bg.Arena, A, r, r, "Ha ha ha! Finalmente o taxista! Sabe por que eu patrocino sinuca? Porque e tudo... uma questao de ANGULO. HA HA HA!");
        return new List<Beat>
        {
            new Beat(Bg.Arena, A, r, null, "MEGA ARENA - " + Game.Internacional[i].title),
            line,
            new Beat(Bg.Arena, A, r, A, i == 0 ? "Lado sombrio eu ja conheco: e o bairro sem pastel. Bora jogar." : i == 1 ? "Nao precisa, doutor. Meu rosto e patrimonio do suburbio." : "Eu so vim pela Porsche, palhaco. Bora jogar."),
        };
    }

    public static List<Beat> IntlAfter(int i)
    {
        var r = Game.Internacional[i].rival;
        return new List<Beat>
        {
            new Beat(Bg.Arena, A, r, r, i == 0 ? "Impressionante. A Forca e intensa neste taxista. Fique com o meu sabre... voce o mereceu." : "Voce tem maos de cirurgiao, taxista. Se cansar do taxi, tem vaga na minha clinica."),
            new Beat(Bg.Vegas, A, null, A, "Mais uma! Premio na caixinha: R$ " + Game.Internacional[i].prize + "."),
        };
    }

    public static List<Beat> IntlDefeat(int i) => new List<Beat>
    {
        new Beat(Bg.Arena, A, Game.Internacional[i].rival, Game.Internacional[i].rival, i == 2 ? "HA HA HA! A Porsche fica comigo. Volte quando aprender a rir de si mesmo!" : "Treine mais, taxista. A arena estara aqui."),
        new Beat(Bg.Vegas, A, null, A, "Perdi uma, nao a guerra. Volto na arena quando estiver pronto."),
    };

    /// <summary>A final é interrompida: o Batman invade a arena quando só falta a 8.</summary>
    public static List<Beat> BatmanInvade => new List<Beat>
    {
        new Beat(Bg.Arena, A, Cast.Coringa, null, "So falta a bola 8. A arena prende a respiracao. De repente, as luzes se apagam."),
        new Beat(Bg.Arena, A, Cast.Batman, null, "Um morcego gigante surge no telao. Uma capa preta desce do teto e cai em cima da mesa."),
        new Beat(Bg.Arena, A, Cast.Batman, Cast.Batman, "A partida acabou, Coringa."),
        new Beat(Bg.Arena, Cast.Batman, Cast.Coringa, Cast.Coringa, "Morcegao! Logo agora que eu ia perder com estilo? Ha ha... ha?"),
        new Beat(Bg.Arena, Cast.Batman, Cast.Coringa, Cast.Batman, "A J. Corp nao patrocina sinuca. Ela lava dinheiro. E o dinheiro vem de um lugar que voce conhece bem, taxista."),
        new Beat(Bg.Arena, A, Cast.Batman, A, "De onde? Do jogo do bicho? Da Kombi do Paulao?"),
        new Beat(Bg.Arena, A, Cast.Batman, Cast.Batman, "Dos pasteis. O superfaturamento dos pasteis do seu bairro. Era ele o tempo todo."),
        new Beat(Bg.Arena, A, Cast.Coringa, Cast.Coringa, "Ha ha ha! Um pastel de vento por quinze reais, vezes um bairro inteiro, vezes trinta anos! E ninguem desconfia de quem joga sinuca!"),
        new Beat(Bg.Arena, A, Cast.Coringa, A, "Entao foi voce! O Beicola jurava que era a inflacao do oleo!"),
        new Beat(Bg.Arena, Cast.Batman, Cast.Coringa, Cast.Coringa, "Pode me levar, morcego. Mas a piada... a piada fica. HA HA HA!"),
        new Beat(Bg.Arena, A, Cast.Batman, null, "O Coringa e levado algemado. O torneio e anulado: a Porsche era comprada com dinheiro de pastel. Vai para leilao beneficente."),
        new Beat(Bg.Arena, A, Cast.Batman, Cast.Batman, "Sem voce chegando a final, ele nunca teria aparecido em publico. Gotham agradece, taxista. E o Rio tambem."),
        new Beat(Bg.Arena, A, Cast.Batman, Cast.Batman, "Fiquei sabendo que voce perdeu a Porsche. Tenho um carro reserva. Ele faz curva bem e nao paga pedagio."),
        new Beat(Bg.Arena, A, Cast.Batman, null, "VOCE GANHOU O BATMOVEL! (Troque entre taxi e Batmovel na GARAGEM do Strip.)"),
        new Beat(Bg.Arena, A, Cast.Batman, Cast.Batman, "Agora venha comigo. Quero te mostrar um lugar. E dizem que voce joga bem."),
    };

    public static List<Beat> Batcaverna => new List<Beat>
    {
        new Beat(Bg.Batcave, A, Cast.Batman, null, "BATCAVERNA. Morcegos, um computador do tamanho de uma Kombi e, no meio de tudo... uma mesa de sinuca."),
        new Beat(Bg.Batcave, A, Cast.Batman, A, "O senhor tem uma mesa de sinuca no esconderijo secreto?!"),
        new Beat(Bg.Batcave, A, Cast.Batman, Cast.Batman, "Sinuca e geometria, paciencia e leitura do adversario. E o melhor treino de detetive que existe."),
        new Beat(Bg.Batcave, A, Cast.Batman, Cast.Batman, "Uma partida. Sem premio, sem aposta. So pela honra."),
        new Beat(Bg.Batcave, A, Cast.Batman, A, "Valendo um pastel. Honesto, sem superfaturamento."),
    };

    public static List<Beat> FimDeJogo(bool won) => new List<Beat>
    {
        new Beat(Bg.Batcave, A, Cast.Batman, Cast.Batman, won ? "Voce venceu o Batman na Batcaverna. Isso nao vai sair no jornal." : "Boa partida. Volte quando quiser revanche: a Batcaverna estara aqui."),
        new Beat(Bg.Batcave, A, Cast.Batman, A, "Sabe, Batman, eu comecei no suburbio, rodando de taxi pra comprar pastel. E olha onde eu vim parar."),
        new Beat(Bg.Batcave, A, Cast.Batman, Cast.Batman, "Nao importa de onde voce vem. Importa o que voce faz quando a bola 8 esta na mesa."),
        new Beat(Bg.House, A, Cast.Nene, Cast.Nene, "No bairro, a noticia corre: os pasteis voltaram ao preco justo. A dona Nene chora de alegria."),
        new Beat(Bg.Pastelaria, A, Cast.Beicola, Cast.Beicola, "PASTEL A TRES REAIS! Por conta do Acostinho, o taxista que derrubou o Coringa!"),
        new Beat(Bg.Black, null, null, null, "FIM. Obrigado por jogar! O mundo continua aberto: revanches no Torneio dos Campeoes, missoes, cassino e o Batmovel te esperam."),
    };

    // ---------------- Asilo Arkham (pós-jogo) ----------------

    public static List<Beat> ChegadaArkham => new List<Beat>
    {
        new Beat(Bg.Batcave, A, Cast.Batman, Cast.Batman, "Taxista. O Hugo Strange assumiu o Asilo Arkham. Ele montou um torneio de sinuca entre os detentos."),
        new Beat(Bg.Batcave, A, Cast.Batman, Cast.Batman, "Quem vencer ganha a liberdade. Se um deles levar o titulo, Gotham inteira paga a conta."),
        new Beat(Bg.Batcave, A, Cast.Batman, A, "E por que eu? Eu sou taxista, Batman. Meu superpoder e achar atalho no transito."),
        new Beat(Bg.Batcave, A, Cast.Batman, Cast.Batman, "Porque o Strange convidou voce pelo nome. Ele estudou cada tacada sua. Quer provar que pode prever o campeao."),
        new Beat(Bg.Arkham, A, null, null, "Uma viagem de Batwing depois, a chuva nao para. Os portoes do Arkham rangem como freio de onibus velho."),
        new Beat(Bg.Arkham, A, Cast.Strange, Cast.Strange, "Senhor Carrara. Bem-vindo ao meu laboratorio. Cinco partidas. Cada detento que voce vencer volta para a cela."),
        new Beat(Bg.Arkham, A, Cast.Strange, Cast.Strange, "Perca uma vez e ele sai pela porta da frente. Fascinante, nao? Nao ha pressao maior para uma mente comum."),
        new Beat(Bg.Arkham, A, Cast.Strange, A, "Mente comum? Doutor, eu negocio corrida com bebado as quatro da manha. Pressao e meu cafe."),
        new Beat(Bg.Black, null, null, null, "TORNEIO DA PRISAO NO PATIO CENTRAL. Explore o asilo: ha missoes, trofeus da Charada escondidos e muitas celas curiosas."),
    };

    public static List<Beat> ArkBefore(int i)
    {
        var r = Game.Prisao[i].rival;
        switch (i)
        {
            case 0: return new List<Beat>
            {
                new Beat(Bg.Hall, A, r, r, "Uenk! Um taxista? Eu tenho frota de submarino, rapaz. Vamos ver quem domina as aguas desta mesa."),
                new Beat(Bg.Hall, A, r, A, "Submarino nao pega passageiro na Avenida Brasil. Bora."),
            };
            case 1: return new List<Beat>
            {
                new Beat(Bg.Hall, A, r, r, "Vivi seculos, taxista. Ja joguei sinuca com reis. Voce e apenas uma nota de rodape."),
                new Beat(Bg.Hall, A, r, A, "Nota de rodape e o que meu taximetro cobra a mais. Senta que a corrida ja comecou."),
            };
            case 2: return new List<Beat>
            {
                new Beat(Bg.Hall, A, r, r, "Ooolha so, o taxista que pegou o Pudinzinho! Vou te dar uma marretada de taco, docinho!"),
                new Beat(Bg.Hall, A, r, A, "Moca, com todo respeito: o seu namorado ainda me deve uma corrida."),
            };
            case 3: return new List<Beat>
            {
                new Beat(Bg.Hall, A, r, r, "Cara, eu jogo. Coroa, voce joga. A moeda decide quem comeca. A moeda decide tudo."),
                new Beat(Bg.Hall, A, r, A, "Eu tambem decido tudo no cara ou coroa. Ate o sabor do pastel. Da a moeda."),
            };
            default: return new List<Beat>
            {
                new Beat(Bg.Office, A, r, r, "Analisei cada partida sua. Voce mira para a direita quando esta nervoso. Voce esta nervoso agora."),
                new Beat(Bg.Office, A, r, A, "Doutor, eu tenho tique na direita porque o retrovisor do taxi e quebrado. Nao e nervoso. E mecanica."),
                new Beat(Bg.Office, A, r, r, "Se eu vencer, o Protocolo Sinuca se espalha por Gotham. Mesas em cada esquina, e eu prevendo cada tacada."),
            };
        }
    }

    public static List<Beat> ArkAfter(int i)
    {
        var r = Game.Prisao[i].rival;
        string line;
        switch (i)
        {
            case 0: line = "Uenk... meu guarda-chuva vai ter que esperar mais um pouco. De volta ao Iceberg da cela."; break;
            case 1: line = "Impressionante. Nem o Poco de Lazaro me ensinou a perder com dignidade. Ate a proxima vida."; break;
            case 2: line = "Ah, que sem graca! Mas voce tem estilo, taxista. Vou desenhar um coracaozinho na sua placa."; break;
            case 3: line = "A moeda caiu do seu lado. Desta vez. Uma face de mim concorda, a outra vai querer revanche."; break;
            default: line = "Impossivel... meus calculos... A variavel taxista nao estava no modelo."; break;
        }
        return new List<Beat> { new Beat(i == 4 ? Bg.Office : Bg.Hall, A, r, r, line) };
    }

    public static List<Beat> ArkDefeat(int i)
    {
        var r = Game.Prisao[i].rival;
        return new List<Beat>
        {
            new Beat(Bg.Hall, A, r, r, i == 4 ? "Exatamente como previ. Volte quando quiser ser estudado de novo." : "Hahaha! A porta da frente fica pra outro dia, mas o titulo e meu... por enquanto."),
            new Beat(Bg.Hall, A, Cast.Batman, Cast.Batman, "Os guardas seguraram a saida. Voce tem outra chance. Respire e volte ao patio."),
        };
    }

    public static List<Beat> ArkFinal => new List<Beat>
    {
        new Beat(Bg.Office, A, Cast.Batman, Cast.Batman, "Protocolo Sinuca cancelado. Os detentos ficam. O Strange vai para uma cela com vista para a parede."),
        new Beat(Bg.Office, A, Cast.Batman, A, "Batman, se precisar de taxi em Gotham, liga. Faco preco de heroi."),
        new Beat(Bg.Office, A, Cast.Batman, Cast.Batman, "Ja tenho carro. Mas Gotham precisa de gente que nao desiste da mesa. Obrigado, Acostinho."),
        new Beat(Bg.Arkham, A, null, null, "ALTA MEDICA! Torneio da prisao vencido. O Arkham segue aberto para explorar, com revanches no salao do torneio."),
    };
}
