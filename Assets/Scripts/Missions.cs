using UnityEngine;

/// <summary>Missões secundárias do bairro: chave salva, título e dica de onde começar.</summary>
public static class Missions
{
    public const string Sinuca = "mordecai", Acapulco = "acapulco", Guitarra = "guitarra";

    static readonly (string key, string title, string hint)[] All =
    {
        (Sinuca, "GANHAR DO MORDECAI E RIGBY NA SINUCA", "ELES ESTAO NO FUNDO DO BAR"),
        (Acapulco, "LEVAR O SEU MADRUGA ATE ACAPULCO", "ELE ESPERA NO PONTO DE ONIBUS"),
        (Guitarra, "GANHAR DO TUCAO NA GUITARRA (3 MUSICAS)", "ELE ENSAIA NO PALCO DO BAR"),
    };

    /// <summary>Painel com as missões, mostrado enquanto TAB estiver pressionado.</summary>
    public static void Draw(PixelCanvas c)
    {
        c.Darken(0, 0, 320, 180, 120);
        c.Box(30, 40, 260, 92, Pal.Navy, Pal.Gold);
        c.TextCenter("MISSOES DO BAIRRO", 160, 47, Pal.Gold, 1, true);
        for (int i = 0; i < All.Length; i++)
        {
            bool done = Game.I.QuestDone(All[i].key);
            int y = 62 + i * 22;
            c.Text(done ? "[X]" : "[ ]", 38, y, done ? Pal.Lime : Pal.White);
            c.Text(All[i].title, 56, y, done ? Pal.Lime : Pal.White);
            c.Text(done ? "CONCLUIDA" : All[i].hint, 56, y + 8, Pal.A(Pal.Cyan, 200));
        }
    }
}
