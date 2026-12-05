using UnityEngine;

/// <summary>
/// Arquivo de biografias, no estilo de ficha de arquivo: retrato, alcunha, perfil e
/// como cada personagem veio parar na história. Fichas de personagens jogáveis ainda não
/// liberados aparecem lacradas.
/// </summary>
public class Bios : IScreen
{
    class Entry { public Face face; public string alias, profile, plot; }

    static Entry E(Face f, string alias, string profile, string plot) => new Entry { face = f, alias = alias, profile = profile, plot = plot };

    static readonly Entry[] All =
    {
        E(Cast.Acostinho, "O TAXISTA EMPREENDEDOR", "Taxista do suburbio carioca, marido da Bebela e genro da Dona Nene. Tem um plano infalivel por dia e um jeitinho para cada problema.",
            "Entrou no torneio do bairro para pagar o aumento do pastel. A sinuca o levou a Copacabana, Las Vegas, a Batcaverna e, por fim, ao Arkham."),
        E(Cast.Bebela, "A ESPOSA SONHADORA", "Doce, otimista e fa de novela. Acredita no marido mais do que ele mesmo acredita.",
            "Acompanha o Acostinho em todas as viagens. Em Vegas, descobriu o buffet livre; no Arkham, a pior lua de mel da historia."),
        E(Cast.Nene, "A MATRIARCA", "Dona de casa, cozinheira de mao cheia e juiza suprema da familia.",
            "Foi a primeira a reclamar do preco do pastel. Sem ela, o Acostinho nunca teria pegado no taco."),
        E(Cast.Beicola, "O PASTELEIRO", "Dono da pastelaria do bairro, entre o balcao e as fofocas do bairro.",
            "Subiu o preco do pastel e virou o estopim da historia. Depois do final, voltou a vender a tres reais."),
        E(Cast.Tucao, "O CUNHADO", "Irmao da Bebela, mestre do sofa e campeao de fliperama.",
            "Primeiro adversario do torneio do bairro. Garante que deixou o Acostinho ganhar. Ninguem acredita."),
        E(Cast.Lineuzinho, "O BUROCRATA", "Funcionario publico exemplar. Joga sinuca como preenche formulario: em tres vias.",
            "Segunda rodada do bairro. Ainda esta redigindo o recurso contra a derrota."),
        E(Cast.Caco, "O ESNOBE", "Elegancia acima de tudo, mesmo quando a conta nao fecha.",
            "Quartas de final do bairro. Diz que so perdeu porque o giz era nacional."),
        E(Cast.Raimundo, "O PROFESSOR", "Professor de escola com bigode de respeito e didatica de giz.",
            "Semifinal do bairro. Transformou a partida em aula de geometria."),
        E(Cast.Paulao, "O REI DA KOMBI", "Dono da Kombi mais famosa da regiao e campeao invicto do boteco.",
            "Final do bairro. Perder para o Acostinho foi a primeira multa da carreira."),
        E(Cast.Mordecai, "A DUPLA DO PARQUE", "Um gaio-azul e um guaxinim que trabalham num parque e fogem do trabalho sempre que podem.",
            "Apareceram no bar do bairro procurando uma mesa livre. Viraram fregueses fieis."),
        E(Cast.Kratos, "O ESPARTANO", "Guerreiro de poucas palavras e muita furia.",
            "Veio a Copacabana de ferias, dizem que para fugir dos deuses. Achou na sinuca um campo de batalha."),
        E(Cast.Baianinho, "O MESTRE", "Lenda viva da sinuca brasileira. Joga de olho fechado e conversa enquanto encacapa.",
            "Desafiado no salao da avenida em Copacabana. Quem vence ganha o taco lendario."),
        E(Cast.AnaMaria, "A APRESENTADORA", "Acorda o Brasil com receitas e bom humor.",
            "Abriu o Estadual em Copacabana. Trocou o avental pelo taco e jurou revanche com bolo de cenoura."),
        E(Cast.Renato, "O CRAQUE", "Ex-jogador e tecnico, garante que foi melhor que qualquer um em qualquer esporte.",
            "Quartas do Estadual. Desafiou o Acostinho para uma pelada depois da partida."),
        E(Cast.Saltitao, "O MASCOTE", "Mascote do Colorado que nunca para de pular.",
            "Semifinal do Estadual. Pulou de alegria ate na derrota."),
        E(Cast.Mion, "O ANIMADOR", "Apresentador de auditorio, transforma tudo em programa ao vivo.",
            "Final do Estadual. Depois de perder, foi ele quem entregou o convite misterioso de Las Vegas."),
        E(Cast.Vader, "O LORDE SOMBRIO", "Comandante imperial de respiracao pesada e capa impecavel.",
            "Primeira fase do Internacional em Vegas. Entregou o Sabre de Luz ao taxista e nunca mais tocou em pastel."),
        E(Cast.Rey, "O CIRURGIAO", "Cirurgiao plastico de Beverly Hills, simpatia em pessoa.",
            "Semifinal do Internacional. Foi o primeiro a notar o cheiro de pastel no dinheiro do Coringa."),
        E(Cast.Sabotage, "O POETA DA QUEBRADA", "Rapper de rimas verdadeiras e respeito conquistado na palavra.",
            "Comandava o palco do Strip. Desafiou o taxista numa batalha de rima limpa."),
        E(Cast.Superman, "O HOMEM DE ACO", "Reporter de dia, heroi o tempo todo. Joga limpo, sem poderes.",
            "Estava em Vegas fazendo uma materia sobre o taxista brasileiro. Perdeu a partida e ganhou a manchete."),
        E(Cast.Flash, "O VELOCISTA", "O homem mais rapido do mundo, sempre atrasado.",
            "Torceu o tornozelo correndo e precisou de taxi ate a Torre da Justica."),
        E(Cast.Coringa, "O PALHACO DO CRIME", "Rei do caos, das piadas e dos planos mirabolantes.",
            "Dono da J. Corp, lavava dinheiro com pastel superfaturado. Desmascarado na final em Vegas, voltou para o Arkham."),
        E(Cast.Batman, "O CAVALEIRO DAS TREVAS", "Detetive, estrategista e dono do melhor carro do mundo.",
            "Invadiu a final em Vegas para expor o Coringa. Emprestou o Batmovel e chamou o taxista para o Arkham."),
        E(Cast.Pinguim, "O CAVALHEIRO DO CRIME", "Empresario do submundo, dono de clube noturno e de uma colecao de guarda-chuvas armados.",
            "Detento do Arkham. Entrou no torneio do Strange para voltar ao seu clube. Primeira rodada."),
        E(Cast.Ras, "O IMORTAL", "Lider de uma liga secreta, rejuvenesce num poco misterioso e pensa em seculos.",
            "Preso no Arkham por acaso, diz ele. Viu no torneio uma licao de paciencia. Segunda rodada."),
        E(Cast.Harley, "A ARLEQUINA", "Ex-psiquiatra do asilo, hoje a mais animada e imprevisivel das detentas.",
            "Entrou no torneio pela diversao. Quartas de final, e muita marreta."),
        E(Cast.DuasCaras, "O PROMOTOR DIVIDIDO", "Ex-promotor de Gotham que deixa uma moeda decidir o destino.",
            "Semifinal do torneio da prisao. A moeda mandou jogar; a moeda mandou perder."),
        E(Cast.Strange, "O PSIQUIATRA", "Medico brilhante e obcecado por prever cada mente que estuda.",
            "Assumiu o Arkham e criou o Protocolo Sinuca para provar que conseguia prever um campeao. Chefe final."),
        E(Cast.Jason, "O CAPUZ VERMELHO", "Ex-Robin, voltou de um passado sombrio com capacete vermelho e metodos proprios.",
            "Estava trancado na seguranca maxima como objeto de estudo do Strange. Resgatado pelo taxista."),
        E(Cast.Croc, "O REI DO ESGOTO", "Pele de escamas, forca bruta e mau humor de quem vive no subsolo.",
            "Arrumou uma mesa de sinuca que caiu da cantina e desafia quem ousa descer pelo bueiro."),
        E(Cast.Catwoman, "A LADRA FELINA", "Ladra elegante, agil e com codigo proprio.",
            "Infiltrou-se na ala psiquiatrica atras de um diamante confiscado. Trocou a saida secreta por um tango."),
    };

    readonly System.Action onDone;
    int sel, scroll;
    float t;
    const int Visible = 14;

    public Bios(System.Action onDone) { this.onDone = onDone; Game.I.CompleteQuest("bio"); }

    static bool Open(Face f)
    {
        foreach (var r in Roster.All) if (r.face == f) return Roster.IsUnlocked(f);
        return true;
    }

    public void Update(float dt)
    {
        t += dt;
        Game.I.Music.SetMood(0.5f, false);
        int prev = sel;
        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S)) sel = (sel + 1) % All.Length;
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W)) sel = (sel + All.Length - 1) % All.Length;
        for (int i = 0; i < Visible && i + scroll < All.Length; i++)
            if (Game.I.MouseMoved && Game.I.Mouse.x < 96 && Mathf.Abs(Game.I.Mouse.y - (RowY(i) + 3)) < 5) sel = i + scroll;
        if (sel < scroll) scroll = sel;
        if (sel >= scroll + Visible) scroll = sel - Visible + 1;
        if (prev != sel) Game.I.Sfx.Play(Game.I.Sfx.type, 0.5f);
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Q)) { Game.I.Sfx.Play(Game.I.Sfx.blip); onDone(); }
    }

    static int RowY(int i) => 26 + i * 10;

    public void Draw(PixelCanvas c)
    {
        // pasta de arquivo sobre mesa escura
        c.Clear(new Color32(20, 18, 22, 255));
        c.Rect(0, 0, 320, 18, new Color32(14, 12, 16, 255));
        c.Text("ARQUIVO DO ASILO", 6, 5, new Color32(200, 190, 160, 255), 1, true);
        c.Text("FICHAS DE PERSONAGENS", 314 - PixelCanvas.TextWidth("FICHAS DE PERSONAGENS"), 5, Pal.Gray, 1, true);
        // lista
        c.Rect(4, 22, 94, 148, new Color32(30, 28, 34, 255));
        for (int i = 0; i < Visible && i + scroll < All.Length; i++)
        {
            int k = i + scroll;
            var e = All[k];
            bool on = k == sel, open = Open(e.face);
            if (on) c.Rect(5, RowY(i) - 1, 92, 9, new Color32(120, 30, 40, 255));
            string name = open ? Roster.DisplayName(e.face) : "?????";
            c.Text(name.Length > 18 ? name.Substring(0, 18) : name, 8, RowY(i), on ? Pal.White : open ? Pal.Gray : Pal.DarkGray);
        }
        if (scroll > 0) c.TextCenter("^", 51, 20, Pal.Gray, 1, false);
        if (scroll + Visible < All.Length) c.TextCenter("V", 51, 164, Pal.Gray, 1, false);

        // ficha
        var cur = All[sel];
        bool o = Open(cur.face);
        c.Rect(104, 22, 212, 148, new Color32(214, 204, 176, 255));
        c.Rect(104, 22, 212, 3, new Color32(150, 30, 40, 255));
        c.Frame(104, 22, 212, 148, new Color32(120, 110, 90, 255));
        c.Rect(110, 30, 36, 44, new Color32(40, 36, 34, 255));
        if (o) Art.Portrait(c, cur.face, 112, 32, 2, (int)(t * 4) % 5 == 0);
        else c.TextCenter("?", 128, 46, Pal.Gray, 2, false);
        var ink = new Color32(40, 30, 26, 255);
        c.Text(o ? Roster.DisplayName(cur.face) : "FICHA LACRADA", 152, 32, ink, 1, false);
        c.Text(o ? cur.alias : "LIBERE O PERSONAGEM PARA LER", 152, 42, new Color32(150, 30, 40, 255), 1, false);
        c.Rect(152, 52, 156, 1, new Color32(120, 110, 90, 255));
        if (o)
        {
            c.Text("PERFIL", 110, 80, new Color32(150, 30, 40, 255), 1, false);
            int y = 90;
            foreach (var line in PixelCanvas.Wrap(cur.profile.ToUpperInvariant(), 48)) { c.Text(line, 110, y, ink, 1, false); y += 8; }
            y += 4;
            c.Text("NA HISTORIA", 110, y, new Color32(150, 30, 40, 255), 1, false); y += 10;
            foreach (var line in PixelCanvas.Wrap(cur.plot.ToUpperInvariant(), 48)) { c.Text(line, 110, y, ink, 1, false); y += 8; }
        }
        else
        {
            for (int k = 0; k < 5; k++) c.Rect(110, 84 + k * 12, 190 - k * 20, 6, new Color32(30, 26, 24, 255));
        }
        // carimbo
        if (o) { c.Frame(262, 30, 48, 14, new Color32(170, 40, 50, 200)); c.TextCenter("ARQUIVO", 286, 34, new Color32(170, 40, 50, 220), 1, false); }
        c.TextCenter("W/S: FICHA   ESC: VOLTAR", 210, 172, Pal.Gray, 1, true);
    }
}
