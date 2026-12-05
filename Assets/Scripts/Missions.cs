using UnityEngine;

/// <summary>Missões secundárias do bairro: chave salva, título e dica de onde começar.</summary>
public static class Missions
{
    public const string Sinuca = "mordecai", Acapulco = "acapulco", Guitarra = "guitarra";
    public const string Kurt = "kurt", Chorao = "chorao", Baianinho = "baianinho", Maracana = "maracana";

    static readonly (string key, string title, string hint)[] All =
    {
        (Sinuca, "GANHAR DO MORDECAI E RIGBY NA SINUCA", "ELES ESTAO NO FUNDO DO BAR"),
        (Acapulco, "LEVAR O SEU MADRUGA ATE ACAPULCO", "ELE ESPERA NO PONTO DE ONIBUS"),
        (Guitarra, "GANHAR DO TUCAO NA GUITARRA (3 MUSICAS)", "ELE ENSAIA NO PALCO DO BAR"),
    };

    static readonly (string key, string title, string hint)[] Copa =
    {
        (Kurt, "DUELO DE GUITARRA COM O KURT COBAIN PAULISTA", "ELE TOCA NO QUIOSQUE DA ORLA"),
        (Chorao, "LEVAR O CHORAO PRO ESTUDIO ENSAIAR", "ELE ESPERA NA PISTA DE SKATE"),
        (Baianinho, "VENCER O BAIANINHO DE MAUA NA SINUCA", "SALAO DE SINUCA DA AVENIDA"),
        (Maracana, "VENCER A SELECAO NOS PENALTIS", "PORTAO DO ESTADIO, NO FIM DA ORLA"),
    };

    static readonly (string key, string title, string hint)[] Vegas =
    {
        (LasVegas.Rap, "VENCER O SABOTAGE NA BATALHA DE RAP", "PALCO DO STRIP"),
        (LasVegas.FlashKey, "LEVAR O FLASH DE TAXI ATE A TORRE DA JUSTICA", "ELE ESPERA NO PONTO DE TAXI"),
        (LasVegas.SupermanKey, "GANHAR DO SUPERMAN NA SINUCA", "SALAO ESTRELA"),
        ("fim", "CAMPEONATO INTERNACIONAL", "MEGA ARENA: VADER, DOCTOR REY E CORINGA"),
    };

    static readonly (string key, string title, string hint)[] Ark =
    {
        (Arkham.JasonKey, "RESGATAR O JASON TODD DO ASILO", "SEGURANCA MAXIMA"),
        (Arkham.CrocKey, "SINUCA NOS ESGOTOS DO CROCODILO", "BUEIRO NO MEIO DO PATIO"),
        (Arkham.TangoKey, "DANCAR TANGO COM A MULHER-GATO", "ALA PSIQUIATRICA"),
        ("arkham_fim", "TORNEIO DA PRISAO", "SALAO DO TORNEIO: 5 DETENTOS"),
    };

    public static void DrawArkham(PixelCanvas c) => Draw(c, Ark, "MISSOES DO ARKHAM  (TROFEUS: " + Arkham.TrophiesFound + "/" + Arkham.TrophyCount + ")");

    public static void DrawVegas(PixelCanvas c) => Draw(c, Vegas, "MISSOES DE LAS VEGAS");

    /// <summary>Painel com as missões, mostrado enquanto TAB estiver pressionado.</summary>
    public static void Draw(PixelCanvas c) => Draw(c, All, "MISSOES DO BAIRRO");

    public static void DrawCopacabana(PixelCanvas c) => Draw(c, Copa, "MISSOES DE COPACABANA");

    static void Draw(PixelCanvas c, (string key, string title, string hint)[] All, string header)
    {
        c.Darken(0, 0, 320, 180, 120);
        int h = 30 + All.Length * 22;
        c.Box(24, 40, 272, h, Pal.Navy, Pal.Gold);
        c.TextCenter(header, 160, 47, Pal.Gold, 1, true);
        for (int i = 0; i < All.Length; i++)
        {
            bool done = Game.I.QuestDone(All[i].key);
            int y = 62 + i * 22;
            c.Text(done ? "[X]" : "[ ]", 30, y, done ? Pal.Lime : Pal.White);
            c.Text(All[i].title, 48, y, done ? Pal.Lime : Pal.White);
            c.Text(done ? "CONCLUIDA" : All[i].hint, 48, y + 8, Pal.A(Pal.Cyan, 200));
        }
    }
}
