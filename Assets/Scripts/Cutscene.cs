using System.Collections.Generic;
using UnityEngine;

public enum Bg { Street, StreetNight, House, Party, Pastelaria, Bar, Black }

/// <summary>Uma fala: cenário, quem está à esquerda e à direita, e quem fala.</summary>
public class Beat
{
    public Bg bg;
    public Face left, right;
    public Face speaker; // null = narrador
    public string text;
    public bool taxi;

    public Beat(Bg bg, Face left, Face right, Face speaker, string text, bool taxi = false)
    {
        this.bg = bg; this.left = left; this.right = right; this.speaker = speaker; this.text = text; this.taxi = taxi;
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

    public Cutscene(List<Beat> beats, System.Action onDone)
    {
        this.beats = beats;
        this.onDone = onDone;
        Game.I.Music.SetMood(0.45f, false);
    }

    Beat Cur => beats[index];

    public void Update(float dt)
    {
        t += dt;
        int before = (int)typed;
        typed += dt * CharsPerSecond;
        int len = PixelCanvas.Clean(Cur.text).Length;
        if ((int)typed != before && (int)typed < len && (int)typed % 2 == 0) Game.I.Sfx.Play(Game.I.Sfx.type, 0.4f);

        if (Input.GetKeyDown(KeyCode.Escape)) { Finish(); return; }
        if (Game.I.Clicked || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
        {
            if (typed < len) typed = len;
            else if (index + 1 < beats.Count) { index++; typed = 0; Game.I.Sfx.Play(Game.I.Sfx.blip); }
            else Finish();
        }
    }

    void Finish()
    {
        if (done) return;
        done = true;
        onDone();
    }

    public void Draw(PixelCanvas c)
    {
        var b = Cur;
        switch (b.bg)
        {
            case Bg.Street: Art.Street(c, t * 50, t, false); break;
            case Bg.StreetNight: Art.Street(c, t * 50, t, true); break;
            case Bg.House: Art.House(c, t, false); break;
            case Bg.Party: Art.House(c, t, true); break;
            case Bg.Pastelaria: Art.Pastelaria(c, t); break;
            case Bg.Bar: Art.BarRoom(c, t); Art.Crowd(c, t, 150); break;
            default: c.Clear(Pal.Black); break;
        }
        if (b.taxi) Art.Taxi(c, 138, 98, t);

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
    }

    static void DrawActor(PixelCanvas c, Face f, int x, bool speaking, bool talking, bool blink, bool flip)
    {
        int bob = speaking ? Mathf.RoundToInt(Mathf.Sin(Time.time * 8) * 1) : 0;
        Art.Portrait(c, f, x, 56 + bob, 3, speaking && talking, blink, flip);
        if (!speaking) c.Darken(x, 56, 48, 60, 90);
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
                    new Beat(Bg.Bar, A, Cast.Tucao, null, "Oitavas de final. O bar esta lotado e o ventilador de teto ja desistiu."),
                    new Beat(Bg.Bar, A, Cast.Tucao, Cast.Tucao, "Ih, o cunhado! Vai perder ate a bandeirada, Acostinho. Eu treinei a semana toda... no sofa."),
                    new Beat(Bg.Bar, A, Cast.Tucao, A, "Tucao, taxista nao perde. So faz o caminho mais longo ate a vitoria."),
                };
            case 1:
                return new List<Beat>
                {
                    new Beat(Bg.Bar, A, Cast.Lineuzinho, Cast.Lineuzinho, "Acostinho, essa mesa esta 3 milimetros fora do nivel. Isso fere quatro normas da fiscalizacao."),
                    new Beat(Bg.Bar, A, Cast.Lineuzinho, A, "Fiscal, a unica coisa vencida nesse bar hoje vai ser voce."),
                    new Beat(Bg.Bar, A, Cast.Lineuzinho, Cast.Lineuzinho, "Menos fichas e menos tempo por tacada. Regulamento e regulamento."),
                };
            default:
                return new List<Beat>
                {
                    new Beat(Bg.StreetNight, null, Cast.Paulao, null, "A grande final. Do lado de fora, uma Kombi estaciona em cima da calcada.", true),
                    new Beat(Bg.Bar, A, Cast.Paulao, Cast.Paulao, "Eu sou o Paulao da Kombi. Rei da cacapa. Invicto desde o tempo da ficha de telefone."),
                    new Beat(Bg.Bar, A, Cast.Paulao, A, "Kombi contra taxi, Paulao? Ponto final. E o ponto e meu."),
                    new Beat(Bg.Bar, A, Cast.Paulao, null, "Quatro fichas. Doze segundos por tacada. Os pasteis da Dona Nene dependem disso."),
                };
        }
    }

    public static List<Beat> AfterStage(int i, int money)
    {
        var faces = new[] { Cast.Tucao, Cast.Lineuzinho };
        var lines = new[]
        {
            "Perdi pro cunhado... vou ter que pedir dinheiro emprestado pra ele de novo.",
            "Vou registrar uma reclamacao formal. Em tres vias."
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
        new Beat(Bg.Black, null, null, null, "FIM. Obrigado por jogar A Grande Sinuca: Operacao Taxista!"),
    };
}
