using System.Collections.Generic;
using UnityEngine;

/// <summary>Preferências do jogador, salvas fora do progresso (valem para qualquer save).</summary>
public static class Options
{
    public static float MusicVolume { get; private set; } = 0.8f;
    public static float SfxVolume { get; private set; } = 0.9f;
    /// <summary>Multiplicador da velocidade da mira pelo teclado.</summary>
    public static float AimSensitivity { get; private set; } = 1f;
    /// <summary>Multiplicador da velocidade do texto das cenas.</summary>
    public static float TextSpeed { get; private set; } = 1f;
    public static bool Fullscreen { get; private set; } = true;

    public static void Load()
    {
        MusicVolume = PlayerPrefs.GetFloat("opt_music", 0.8f);
        SfxVolume = PlayerPrefs.GetFloat("opt_sfx", 0.9f);
        AimSensitivity = PlayerPrefs.GetFloat("opt_aim", 1f);
        TextSpeed = PlayerPrefs.GetFloat("opt_text", 1f);
        Fullscreen = PlayerPrefs.GetInt("opt_full", Screen.fullScreen ? 1 : 0) == 1;
    }

    static void Save()
    {
        PlayerPrefs.SetFloat("opt_music", MusicVolume);
        PlayerPrefs.SetFloat("opt_sfx", SfxVolume);
        PlayerPrefs.SetFloat("opt_aim", AimSensitivity);
        PlayerPrefs.SetFloat("opt_text", TextSpeed);
        PlayerPrefs.SetInt("opt_full", Fullscreen ? 1 : 0);
        PlayerPrefs.Save();
    }

    /// <summary>Muda a opção i em um passo (dir = -1 ou +1).</summary>
    public static void Step(int i, int dir)
    {
        switch (i)
        {
            case 0: MusicVolume = Mathf.Clamp01(Mathf.Round((MusicVolume + dir * 0.1f) * 10) / 10); break;
            case 1: SfxVolume = Mathf.Clamp01(Mathf.Round((SfxVolume + dir * 0.1f) * 10) / 10); break;
            case 2: AimSensitivity = Mathf.Clamp(Mathf.Round((AimSensitivity + dir * 0.25f) * 4) / 4, 0.25f, 3f); break;
            case 3: TextSpeed = Mathf.Clamp(Mathf.Round((TextSpeed + dir * 0.5f) * 2) / 2, 0.5f, 4f); break;
            case 4: Fullscreen = !Fullscreen; Screen.fullScreen = Fullscreen; break;
        }
        Save();
        Game.I.Music.SetMood(0.6f, true);
    }

    public static readonly string[] Names = { "MUSICA", "EFEITOS", "SENSIBILIDADE DA MIRA", "VELOCIDADE DO TEXTO", "TELA CHEIA" };

    public static string ValueText(int i)
    {
        switch (i)
        {
            case 0: return Mathf.RoundToInt(MusicVolume * 100) + "%";
            case 1: return Mathf.RoundToInt(SfxVolume * 100) + "%";
            case 2: return AimSensitivity.ToString("0.00") + "X";
            case 3: return TextSpeed.ToString("0.0") + "X";
            default: return Fullscreen ? "SIM" : "NAO";
        }
    }

    public static float Fraction(int i)
    {
        switch (i)
        {
            case 0: return MusicVolume;
            case 1: return SfxVolume;
            case 2: return (AimSensitivity - 0.25f) / 2.75f;
            case 3: return (TextSpeed - 0.5f) / 3.5f;
            default: return Fullscreen ? 1 : 0;
        }
    }
}

/// <summary>Painel de opções, usado pelo menu principal e pela pausa. Update devolve true ao fechar.</summary>
public class OptionsPanel
{
    int sel;
    float t;

    public bool Update(float dt)
    {
        t += dt;
        int n = Options.Names.Length + 1;
        if (Input.GetKeyDown(KeyCode.Escape)) { Game.I.Sfx.Play(Game.I.Sfx.blip); return true; }
        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S)) { sel = (sel + 1) % n; Game.I.Sfx.Play(Game.I.Sfx.blip); }
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W)) { sel = (sel + n - 1) % n; Game.I.Sfx.Play(Game.I.Sfx.blip); }
        for (int i = 0; i < n; i++)
            if (Game.I.MouseMoved && Mathf.Abs(Game.I.Mouse.y - (RowY(i) + 4)) < 6 && Mathf.Abs(Game.I.Mouse.x - 160) < 120) sel = i;
        if (sel == n - 1)
        {
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space) || Game.I.Clicked) { Game.I.Sfx.Play(Game.I.Sfx.blip); return true; }
            return false;
        }
        int dir = 0;
        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A)) dir = -1;
        if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space)) dir = 1;
        if (Game.I.Clicked && Mathf.Abs(Game.I.Mouse.y - (RowY(sel) + 4)) < 6) dir = Game.I.Mouse.x < 200 ? -1 : 1;
        if (dir != 0) { Options.Step(sel, dir); Game.I.Sfx.Play(Game.I.Sfx.blip); }
        return false;
    }

    static int RowY(int i) => 52 + i * 16;

    public void Draw(PixelCanvas c)
    {
        c.Darken(0, 0, 320, 180, 160);
        c.Box(40, 30, 240, 130, Pal.Navy, Pal.Yellow);
        c.TextCenter("OPCOES", 160, 36, Pal.Yellow, 1, true);
        for (int i = 0; i < Options.Names.Length; i++)
        {
            bool on = i == sel;
            int y = RowY(i);
            c.Text(Options.Names[i], 48, y, on ? Pal.Yellow : Pal.White);
            c.Rect(184, y + 2, 50, 3, Pal.DarkGray);
            c.Rect(184, y + 2, Mathf.RoundToInt(50 * Options.Fraction(i)), 3, on ? Pal.Yellow : Pal.Cyan);
            c.Text(Options.ValueText(i), 240, y, Pal.Gray);
            if (on) c.Text("<", 178, y, Pal.Yellow);
        }
        int by = RowY(Options.Names.Length);
        c.TextCenter("VOLTAR", 160, by, sel == Options.Names.Length ? Pal.Yellow : Pal.White, 1);
        c.TextCenter("A/D OU CLIQUE: AJUSTAR   ESC: VOLTAR", 160, 150, Pal.Gray, 1);
    }
}

/// <summary>
/// Conquistas. Cada uma é uma condição sobre o progresso salvo; o jogo confere de tempos em tempos
/// e mostra um aviso quando uma nova é liberada. Completar todas libera a roupa lendária.
/// </summary>
public static class Achievements
{
    public class Entry { public string id, name, desc; public System.Func<bool> done; }

    static bool Q(string k) => Game.I.QuestDone(k);

    public static readonly Entry[] All =
    {
        new Entry { id = "bairro", name = "REI DO BAIRRO", desc = "VENCER O TORNEIO DO BAIRRO.", done = () => Q("bairro") },
        new Entry { id = "estadual", name = "CAMPEAO ESTADUAL", desc = "VENCER O ESTADUAL EM COPACABANA.", done = () => Game.I.EstadualDone },
        new Entry { id = "fim", name = "LENDA DO STRIP", desc = "TERMINAR A HISTORIA EM LAS VEGAS.", done = () => Q("fim") },
        new Entry { id = "arkham", name = "ALTA MEDICA", desc = "VENCER O TORNEIO DA PRISAO NO ARKHAM.", done = () => Q("arkham_fim") },
        new Entry { id = "bairro_m", name = "VIZINHO PRESTATIVO", desc = "COMPLETAR AS MISSOES DO BAIRRO.", done = () => Q(Missions.Sinuca) && Q(Missions.Acapulco) && Q(Missions.Guitarra) },
        new Entry { id = "copa_m", name = "CARIOCA DE CORACAO", desc = "COMPLETAR AS MISSOES DE COPACABANA.", done = () => Q(Missions.Kurt) && Q(Missions.Chorao) && Q(Missions.Baianinho) && Q(Missions.Maracana) },
        new Entry { id = "vegas_m", name = "TAXISTA DOS HEROIS", desc = "COMPLETAR AS MISSOES DE LAS VEGAS.", done = () => Q(LasVegas.Rap) && Q(LasVegas.FlashKey) && Q(LasVegas.SupermanKey) },
        new Entry { id = "jason", name = "RESGATE NO ASILO", desc = "TIRAR O JASON TODD DO ARKHAM.", done = () => Q(Arkham.JasonKey) },
        new Entry { id = "croc", name = "REI DO ESGOTO", desc = "VENCER O CROCODILO NOS ESGOTOS.", done = () => Q(Arkham.CrocKey) },
        new Entry { id = "tango", name = "DOIS PRA LA, DOIS PRA CA", desc = "DANCAR TANGO COM A MULHER-GATO.", done = () => Q(Arkham.TangoKey) },
        new Entry { id = "charadas", name = "CHARADISTA", desc = "ACHAR TODOS OS TROFEUS DE INTERROGACAO.", done = () => Arkham.TrophiesFound >= Arkham.TrophyCount },
        new Entry { id = "jackpot", name = "JACKPOT!", desc = "TIRAR UM PREMIO GRANDE NO CACA-NIQUEL.", done = () => Q("jackpot") },
        new Entry { id = "rico", name = "CAIXINHA GORDA", desc = "JUNTAR R$ 2000 NA CAIXINHA.", done = () => Game.I.TaxiCash >= 2000 || Q("rico") },
        new Entry { id = "tacos", name = "COLECIONADOR", desc = "TER 8 TACOS DIFERENTES.", done = () => CountCues() >= 8 },
        new Entry { id = "estilo", name = "GUARDA-ROUPA CHEIO", desc = "COMPRAR TODAS AS ROUPAS DA LOJA.", done = AllOutfits },
        new Entry { id = "elenco", name = "ELENCO COMPLETO", desc = "LIBERAR TODOS OS PERSONAGENS.", done = AllRoster },
        new Entry { id = "bio", name = "BIOGRAFO", desc = "ABRIR O ARQUIVO DE BIOGRAFIAS.", done = () => Q("bio") },
        new Entry { id = "ngp", name = "SEM DO NEM PIEDADE", desc = "VENCER UMA PARTIDA NO NEW GAME+.", done = () => Q("ngp_win") },
    };

    static int CountCues() { int n = 0; for (int i = 0; i < Cues.All.Length; i++) if (Game.I.OwnsCue(i)) n++; return n; }

    static bool AllOutfits()
    {
        for (int i = 0; i < Outfits.All.Length; i++) if (Outfits.All[i].price >= 0 && !Outfits.Owns(i)) return false;
        return true;
    }

    static bool AllRoster()
    {
        foreach (var r in Roster.All) if (!Roster.IsUnlocked(r.face)) return false;
        return true;
    }

    public static bool Unlocked(Entry e) => Game.I.QuestDone("ach_" + e.id);

    public static int Count { get { int n = 0; foreach (var e in All) if (Unlocked(e)) n++; return n; } }

    static readonly Queue<string> toasts = new Queue<string>();
    static string toast;
    static float toastTime, checkT;

    /// <summary>Confere as condições (chamado pelo Game a cada quadro; trabalha 2x por segundo).</summary>
    public static void Tick(float dt, bool quiet)
    {
        if (quiet) return; // menu e capa: os avisos esperam o jogo começar
        checkT -= dt;
        if (checkT <= 0)
        {
            checkT = 0.5f;
            foreach (var e in All)
                if (!Unlocked(e) && e.done())
                {
                    Game.I.CompleteQuest("ach_" + e.id);
                    toasts.Enqueue("CONQUISTA: " + e.name);
                }
            if (Count == All.Length && !Outfits.Owns(Outfits.Legendary))
            {
                Outfits.UnlockLegendary();
                toasts.Enqueue("LENDARIA LIBERADA: ACOSTINHO DE RICK SANCHEZ!");
            }
        }
        toastTime -= dt;
        if (toastTime <= 0 && toasts.Count > 0) { toast = toasts.Dequeue(); toastTime = 3.2f; Game.I.Sfx.Play(Game.I.Sfx.win, 0.5f); }
    }

    public static void DrawToast(PixelCanvas c)
    {
        if (toastTime <= 0 || toast == null) return;
        float slide = Mathf.Clamp01((3.2f - toastTime) * 6) * Mathf.Clamp01(toastTime * 6);
        int w = PixelCanvas.TextWidth(PixelCanvas.Clean(toast)) + 26;
        int y = Mathf.RoundToInt(182 - slide * 34);
        c.Box(160 - w / 2, y, w, 14, new Color32(30, 20, 40, 240), Pal.Gold);
        Art.Ball(c, 160 - w / 2 + 9, y + 7, 3.5f, 8);
        c.Text(toast, 160 - w / 2 + 18, y + 4, Pal.Gold);
    }
}

/// <summary>Tela de conquistas: lista com o que já foi liberado e o prêmio lendário.</summary>
public class AchievementsScreen : IScreen
{
    readonly System.Action onDone;
    int scroll;
    float t;
    const int PerPage = 9;

    public AchievementsScreen(System.Action onDone) { this.onDone = onDone; }

    public void Update(float dt)
    {
        t += dt;
        Game.I.Music.Play(Song.Menu, 0.6f, false);
        int max = Mathf.Max(0, Achievements.All.Length - PerPage);
        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S)) scroll = Mathf.Min(max, scroll + 1);
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W)) scroll = Mathf.Max(0, scroll - 1);
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Return) || Game.I.Clicked) { Game.I.Sfx.Play(Game.I.Sfx.blip); onDone(); }
    }

    public void Draw(PixelCanvas c)
    {
        c.Rect(0, 0, 320, 180, new Color32(24, 18, 34, 255));
        for (int k = 0; k < 18; k++) c.Rect(0, k * 10, 320, 1, new Color32(30, 24, 42, 255));
        c.TextCenter("CONQUISTAS", 160, 6, Pal.Gold, 2, true);
        c.TextCenter(Achievements.Count + " DE " + Achievements.All.Length, 160, 24, Pal.White, 1, true);
        for (int i = 0; i < PerPage && i + scroll < Achievements.All.Length; i++)
        {
            var e = Achievements.All[i + scroll];
            bool ok = Achievements.Unlocked(e);
            int y = 34 + i * 14;
            c.Box(20, y, 280, 13, ok ? new Color32(40, 60, 40, 255) : new Color32(36, 30, 44, 255), ok ? Pal.Lime : Pal.DarkGray);
            Art.Ball(c, 28, y + 6, 3.5f, ok ? 8 : 0);
            c.Text(e.name, 36, y + 3, ok ? Pal.Lime : Pal.Gray);
            c.Text(e.desc, 296 - PixelCanvas.TextWidth(PixelCanvas.Clean(e.desc)), y + 3, ok ? Pal.White : Pal.A(Pal.Gray, 160));
        }
        bool leg = Outfits.Owns(Outfits.Legendary);
        c.TextCenter(leg ? "LENDARIA LIBERADA: VISTA NO GUARDA-ROUPA!" : "PREMIO: TODAS LIBERADAS = ROUPA LENDARIA", 160, 162, leg ? Pal.Gold : Pal.Cyan, 1, true);
        c.TextCenter("W/S: ROLAR   ESC: VOLTAR", 160, 172, Pal.Gray, 1);
    }
}
