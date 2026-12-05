using UnityEngine;

/// <summary>Habilidade especial de um personagem jogável, aplicada durante a partida de sinuca.</summary>
public class Ability
{
    public string name, desc;
    public float aimBonus;          // pixels a mais na linha de mira
    public float powerMul = 1f;     // força da tacada
    public float spinMul = 1f;      // efeito (seguida/puxada)
    public float clockMul = 1f;     // tempo de tacada
    public float cpuErrorMul = 1f;  // erro de mira do adversário
    public float pocketMul = 1f;    // tamanho das caçapas na vez do jogador
    public bool forgiveFoul;        // primeira falta não dá bola na mão
    public bool extraPower;         // começa com um poder a mais
}

/// <summary>
/// Elenco jogável. Cada adversário vencido entra para o elenco com sua habilidade única,
/// liberado para o modo treino e para o campeonato estadual.
/// </summary>
public static class Roster
{
    public static readonly (Face face, Ability ability)[] All =
    {
        (Cast.Acostinho, new Ability { name = "JEITINHO", desc = "COMECA A PARTIDA COM UM PODER EXTRA.", extraPower = true }),
        (Cast.Tucao, new Ability { name = "SORTE DE CUNHADO", desc = "A PRIMEIRA FALTA E PERDOADA.", forgiveFoul = true }),
        (Cast.Lineuzinho, new Ability { name = "NORMA TECNICA", desc = "LINHA DE MIRA BEM MAIS LONGA.", aimBonus = 200 }),
        (Cast.Caco, new Ability { name = "CLASSE A", desc = "O DOBRO DE TEMPO PARA CADA TACADA.", clockMul = 2f }),
        (Cast.Raimundo, new Ability { name = "GEOMETRIA", desc = "EFEITO EM DOBRO E MIRA MAIS LONGA.", spinMul = 2f, aimBonus = 60 }),
        (Cast.Paulao, new Ability { name = "FORCA DE KOMBI", desc = "TACADAS 30% MAIS FORTES.", powerMul = 1.3f }),
        (Cast.Mordecai, new Ability { name = "ZOEIRA", desc = "O ADVERSARIO ERRA 60% MAIS, DE TANTO RIR.", cpuErrorMul = 1.6f }),
        (Cast.Kratos, new Ability { name = "FURIA ESPARTANA", desc = "CACAPAS 30% MAIORES NA SUA VEZ.", pocketMul = 1.3f }),
        (Cast.Baianinho, new Ability { name = "MAO DE OURO", desc = "MIRA LONGA, FORCA E EFEITO DE MESTRE.", aimBonus = 120, powerMul = 1.15f, spinMul = 1.5f }),
        (Cast.Vader, new Ability { name = "LADO SOMBRIO", desc = "O ADVERSARIO ERRA 40% MAIS E SUA MIRA CRESCE.", cpuErrorMul = 1.4f, aimBonus = 80 }),
        (Cast.Rey, new Ability { name = "BISTURI", desc = "MIRA CIRURGICA: LINHA ENORME E EFEITO FINO.", aimBonus = 160, spinMul = 1.3f }),
        (Cast.Sabotage, new Ability { name = "RIMA NO TEMPO", desc = "MAIS TEMPO E EFEITO DE SOBRA.", clockMul = 1.6f, spinMul = 1.6f }),
        (Cast.Superman, new Ability { name = "SUPERFORCA", desc = "TACADAS 40% MAIS FORTES E CACAPAS MAIORES.", powerMul = 1.4f, pocketMul = 1.15f }),
        (Cast.Coringa, new Ability { name = "CAOS", desc = "PODER EXTRA E O RIVAL ERRA DE TANTO RIR.", extraPower = true, cpuErrorMul = 1.3f }),
        (Cast.Batman, new Ability { name = "CINTO DE UTILIDADES", desc = "PODER EXTRA, MIRA LONGA E 1A FALTA PERDOADA.", extraPower = true, aimBonus = 100, forgiveFoul = true }),
        (Cast.Pinguim, new Ability { name = "GUARDA-CHUVA", desc = "MIRA LONGA E 1A FALTA PERDOADA.", aimBonus = 90, forgiveFoul = true }),
        (Cast.Ras, new Ability { name = "POCO DE LAZARO", desc = "MUITO TEMPO E EFEITO DE MESTRE.", clockMul = 1.8f, spinMul = 1.7f }),
        (Cast.Harley, new Ability { name = "MARRETADA", desc = "TACADAS 35% MAIS FORTES E PODER EXTRA.", powerMul = 1.35f, extraPower = true }),
        (Cast.DuasCaras, new Ability { name = "CARA OU COROA", desc = "CACAPAS MAIORES E O RIVAL ERRA MAIS.", pocketMul = 1.2f, cpuErrorMul = 1.25f }),
        (Cast.Strange, new Ability { name = "PROTOCOLO 10", desc = "PREVE TUDO: MIRA ENORME, RIVAL NERVOSO.", aimBonus = 180, cpuErrorMul = 1.3f }),
        (Cast.Jason, new Ability { name = "CAPUZ VERMELHO", desc = "FORCA, CACAPAS MAIORES E MIRA LONGA.", powerMul = 1.2f, pocketMul = 1.2f, aimBonus = 60 }),
        (Cast.Croc, new Ability { name = "MORDIDA", desc = "TACADAS 50% MAIS FORTES.", powerMul = 1.5f }),
        (Cast.Catwoman, new Ability { name = "SETE VIDAS", desc = "1A FALTA PERDOADA, EFEITO E TEMPO EXTRA.", forgiveFoul = true, spinMul = 1.6f, clockMul = 1.4f }),
    };

    static string Key(Face f) => "unl_" + f.id;

    public static bool IsUnlocked(Face f) => f == Cast.Acostinho || Game.I.QuestDone(Key(f));

    /// <summary>Libera o personagem. Devolve true se ele era novo no elenco.</summary>
    public static bool Unlock(Face f)
    {
        if (IsUnlocked(f)) return false;
        Game.I.CompleteQuest(Key(f));
        return true;
    }

    public static Ability AbilityOf(Face f)
    {
        foreach (var r in All) if (r.face == f) return r.ability;
        return All[0].ability;
    }

    public static string DisplayName(Face f) => f == Cast.Mordecai ? "MORDECAI E RIGBY" : f.name.ToUpperInvariant();

    /// <summary>Cena curta anunciando um novo personagem jogável.</summary>
    public static Beat UnlockBeat(Face f, Bg bg) =>
        new Beat(bg, Cast.Acostinho, f, null, "NOVO PERSONAGEM LIBERADO: " + DisplayName(f) + ". HABILIDADE: " + AbilityOf(f).name + " - " + AbilityOf(f).desc);
}
