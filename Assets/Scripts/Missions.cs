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
        (Maracana, "JOGAR CONTRA A SELECAO NO MARACANA", "PORTAO DO ESTADIO, NO FIM DA ORLA"),
    };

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
