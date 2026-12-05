using System.Collections.Generic;
using UnityEngine;

public interface IScreen
{
    void Update(float dt);
    void Draw(PixelCanvas c);
}

/// <summary>Telas que aceitam pausa com Esc (partida e mapa do bairro).</summary>
public interface IPausable { }

/// <summary>
/// Ponto de entrada: cria tudo por código ao dar Play em qualquer cena,
/// guarda o progresso da campanha e troca as telas.
/// </summary>
public class Game : MonoBehaviour
{
    public static Game I { get; private set; }

    public PixelCanvas Canvas { get; private set; }
    public SambaSynth Music { get; private set; }
    public Sfx Sfx { get; private set; }

    public Vector2 Mouse { get; private set; }
    public bool MouseMoved { get; private set; }
    public bool Clicked { get; private set; }

    public const int Goal = 1500;
    public int Money { get; private set; }
    int moneyAtStageStart;

    /// <summary>Campeonato estadual, no Botequim da Orla em Copacabana (liberado após o bairro).</summary>
    public static readonly StageInfo[] Estadual =
    {
        new StageInfo { title = "OITAVAS: ANA MARIA BRAGA", rival = Cast.AnaMaria, cpuError = 0.03f, shotClock = 20, prize = 200 },
        new StageInfo { title = "QUARTAS: RENATO GAUCHO", rival = Cast.Renato, cpuError = 0.024f, shotClock = 18, prize = 250 },
        new StageInfo { title = "SEMI: SALTITAO COLORADO", rival = Cast.Saltitao, cpuError = 0.018f, shotClock = 17, prize = 300 },
        new StageInfo { title = "FINAL: MARCOS MION", rival = Cast.Mion, cpuError = 0.012f, shotClock = 15, prize = 600 },
    };

    /// <summary>Campeonato internacional na Mega Arena de Las Vegas. Prêmio: uma Porsche (ou quase).</summary>
    public static readonly StageInfo[] Internacional =
    {
        new StageInfo { title = "1A FASE: DARTH VADER", rival = Cast.Vader, cpuError = 0.011f, shotClock = 16, prize = 500 },
        new StageInfo { title = "SEMI: DOCTOR REY", rival = Cast.Rey, cpuError = 0.009f, shotClock = 15, prize = 700 },
        new StageInfo { title = "FINAL: CORINGA", rival = Cast.Coringa, cpuError = 0.008f, shotClock = 15, prize = 0, batmanCrash = true },
    };

    /// <summary>Torneio da prisão no Asilo Arkham (pós-jogo). O chefe final é o Hugo Strange.</summary>
    public static readonly StageInfo[] Prisao =
    {
        new StageInfo { title = "1A RODADA: PINGUIM", rival = Cast.Pinguim, cpuError = 0.0095f, shotClock = 15, prize = 400 },
        new StageInfo { title = "2A RODADA: RA'S AL GHUL", rival = Cast.Ras, cpuError = 0.0085f, shotClock = 15, prize = 450 },
        new StageInfo { title = "QUARTAS: HARLEY QUINN", rival = Cast.Harley, cpuError = 0.008f, shotClock = 14, prize = 500 },
        new StageInfo { title = "SEMI: DUAS-CARAS", rival = Cast.DuasCaras, cpuError = 0.0072f, shotClock = 14, prize = 600 },
        new StageInfo { title = "FINAL: HUGO STRANGE", rival = Cast.Strange, cpuError = 0.006f, shotClock = 13, prize = 1000 },
    };

    public static readonly StageInfo[] Stages =
    {
        new StageInfo { title = "1A RODADA: TUCAO", rival = Cast.Tucao, cpuError = 0.09f, shotClock = 30, prize = 150 },
        new StageInfo { title = "2A RODADA: LINEUZINHO", rival = Cast.Lineuzinho, cpuError = 0.065f, shotClock = 25, prize = 250 },
        new StageInfo { title = "QUARTAS: CACO ANTIBES", rival = Cast.Caco, cpuError = 0.048f, shotClock = 22, prize = 300 },
        new StageInfo { title = "SEMI: PROF. RAIMUNDO", rival = Cast.Raimundo, cpuError = 0.034f, shotClock = 19, prize = 350 },
        new StageInfo { title = "FINAL: PAULAO DA KOMBI", rival = Cast.Paulao, cpuError = 0.02f, shotClock = 16, prize = 450 },
    };

    IScreen screen;
    float fade;
    Vector3 lastMouse;
    bool paused;
    int pauseSel;
    float pauseT;
    static readonly string[] PauseOptions = { "CONTINUAR", "OPCOES", "MENU PRINCIPAL" };
    OptionsPanel pauseOptions;

    /// <summary>Poderes ganhos no bairro, entregues no início da próxima partida.</summary>
    public readonly System.Collections.Generic.List<int> PendingPowers = new System.Collections.Generic.List<int>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if (I != null) return;
        foreach (var cam in Object.FindObjectsByType<Camera>()) Destroy(cam.gameObject);
        new GameObject("A Grande Sinuca").AddComponent<Game>();
    }

    void Awake()
    {
        I = this;
        DontDestroyOnLoad(gameObject);
        Application.targetFrameRate = 60;

        var cam = gameObject.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Color.black;
        cam.cullingMask = 0;
        gameObject.AddComponent<AudioListener>();

        Canvas = new PixelCanvas();
        Options.Load();

        var musicGo = new GameObject("Samba");
        musicGo.transform.SetParent(transform);
        Music = musicGo.AddComponent<SambaSynth>();

        var sfxGo = new GameObject("Sfx");
        sfxGo.transform.SetParent(transform);
        Sfx = sfxGo.AddComponent<Sfx>();

        LoadWallet();
        GoToMenu();
        AutoTest.TryStart(this);
        Trailer.TryStart(this);
    }

    // ---------------- Fluxo da campanha ----------------

    public void SetScreen(IScreen s) { screen = s; fade = 1f; paused = false; pauseOptions = null; }

    public void GoToMenu() => SetScreen(new MainMenu());

    /// <summary>Autoteste: não grava progresso.</summary>
    public bool Testing;

    public void DebugAdvance() { if (screen is Cutscene cs) cs.Advance(); }

    // ---------------- Caixinha do táxi e tacos ----------------

    public int TaxiCash { get; private set; }
    public int OwnedCues { get; private set; } = 1;
    public int EquippedCue { get; private set; }

    void LoadWallet()
    {
        TaxiCash = PlayerPrefs.GetInt("taxi", 0);
        OwnedCues = PlayerPrefs.GetInt("cues", 1) | 1;
        EquippedCue = PlayerPrefs.GetInt("cue", 0);
        foreach (var field in typeof(Cast).GetFields())
            if (field.GetValue(null) is Face face) Photos.ApplyLook(face);
        Outfits.Load();
        Art.Batmobile = PlayerPrefs.GetInt("carro", 0) == 1 && PlayerPrefs.GetInt("q_batmovel", 0) == 1;
    }

    void SaveWallet()
    {
        if (Testing) return;
        PlayerPrefs.SetInt("taxi", TaxiCash);
        PlayerPrefs.SetInt("cues", OwnedCues);
        PlayerPrefs.SetInt("cue", EquippedCue);
        PlayerPrefs.Save();
    }

    // ---------------- Missões secundárias ----------------

    readonly HashSet<string> questsThisRun = new HashSet<string>();

    public bool QuestDone(string key) => questsThisRun.Contains(key) || (!Testing && PlayerPrefs.GetInt("q_" + key, 0) == 1);

    public void CompleteQuest(string key)
    {
        questsThisRun.Add(key);
        if (Testing) return;
        PlayerPrefs.SetInt("q_" + key, 1);
        PlayerPrefs.Save();
    }

    public void AddTaxiCash(int v) { TaxiCash = Mathf.Max(0, TaxiCash + v); SaveWallet(); }
    public bool OwnsCue(int i) => (OwnedCues & (1 << i)) != 0;

    public bool BuyCue(int i)
    {
        if (OwnsCue(i) || TaxiCash < Cues.All[i].price) return false;
        TaxiCash -= Cues.All[i].price;
        OwnedCues |= 1 << i;
        EquippedCue = i;
        SaveWallet();
        return true;
    }

    /// <summary>Dá um taco de presente (prêmio de missão) e já equipa.</summary>
    public void GrantCue(int i) { OwnedCues |= 1 << i; EquippedCue = i; SaveWallet(); }

    public void EquipCue(int i) { if (OwnsCue(i)) { EquippedCue = i; SaveWallet(); } }

    public static bool HasSave => PlayerPrefs.HasKey("stage");

    // ---------------- Copacabana ----------------

    public bool BairroDone => QuestDone("bairro");
    public int EstadualStage => Testing ? estTest : PlayerPrefs.GetInt("est", 0);
    int estTest;

    void SetEstadualStage(int v)
    {
        estTest = v;
        if (Testing) return;
        PlayerPrefs.SetInt("est", v);
        PlayerPrefs.Save();
    }

    // ---------------- Las Vegas ----------------

    public bool EstadualDone => EstadualStage >= Estadual.Length;
    public bool GameFinished => QuestDone("fim");
    public int IntlStage => Testing ? intlTest : PlayerPrefs.GetInt("intl", 0);
    int intlTest;

    void SetIntlStage(int v)
    {
        intlTest = v;
        if (Testing) return;
        PlayerPrefs.SetInt("intl", v);
        PlayerPrefs.Save();
    }

    /// <summary>Vai para o Strip de Las Vegas. Na primeira vez passa a cutscene de chegada.</summary>
    public void GoToVegas()
    {
        Art.World = 2;
        Remember("vegas");
        if (!QuestDone("vegas"))
        {
            CompleteQuest("vegas");
            SetScreen(new Cutscene(Story.ChegadaVegas, () => SetScreen(new LasVegas())));
        }
        else SetScreen(new LasVegas());
    }

    void BackToVegas() { Art.World = 2; SetScreen(new LasVegas()); }

    /// <summary>Escolhe o personagem e joga a fase atual do internacional.</summary>
    public void StartInternacional()
    {
        int i = IntlStage;
        if (i >= Internacional.Length) return;
        Art.World = 2;
        SetScreen(new Cutscene(Story.IntlBefore(i), () =>
            SetScreen(new CharacterSelect("INTERNACIONAL: QUEM VAI JOGAR?", f =>
                SetScreen(new PoolGame(Internacional[i], -1, (won, pts) => FinishInternacional(i, won), f)), BackToVegas))));
    }

    void FinishInternacional(int i, bool won)
    {
        if (!won) { SetScreen(new Cutscene(Story.IntlDefeat(i), BackToVegas)); return; }
        SetIntlStage(i + 1);
        var rival = Internacional[i].rival;
        if (i < Internacional.Length - 1)
        {
            AddTaxiCash(Internacional[i].prize);
            var beats = Story.IntlAfter(i);
            if (i == 0) { GrantCue(Cues.Sabre); beats.Insert(1, new Beat(Bg.Arena, Cast.Acostinho, rival, null, "PREMIO: " + Cues.All[Cues.Sabre].name + " (ja equipado)!")); }
            if (Roster.Unlock(rival)) beats.Add(Roster.UnlockBeat(rival, Bg.Arena));
            SetScreen(new Cutscene(beats, BackToVegas));
            return;
        }
        // final: o Batman invade, revela o esquema dos pastéis e leva o taxista para a Batcaverna
        CompleteQuest("batmovel");
        SetScreen(new Cutscene(Story.BatmanInvade, () => SetScreen(new Cutscene(Story.Batcaverna, PlayBatcave))));
    }

    static readonly StageInfo BatcaveStage = new StageInfo { title = "BATCAVERNA: BATMAN", rival = Cast.Batman, cpuError = 0.012f, shotClock = 18, prize = 0 };

    /// <summary>Partida amistosa contra o Batman na Batcaverna, seguida do final e dos créditos.</summary>
    public void PlayBatcave()
    {
        Art.World = 3;
        SetScreen(new PoolGame(BatcaveStage, -1, (won, pts) =>
        {
            Art.World = 2;
            bool first = !GameFinished;
            CompleteQuest("fim");
            var beats = Story.FimDeJogo(won);
            foreach (var f in new[] { Cast.Coringa, Cast.Batman })
                if (Roster.Unlock(f)) beats.Insert(beats.Count - 1, Roster.UnlockBeat(f, Bg.Batcave));
            SetScreen(new Cutscene(beats, () => SetScreen(first ? (IScreen)new EndCredits(BackToVegas) : new LasVegas())));
        }));
    }

    /// <summary>Depois do final: revanche avulsa contra um dos três rivais, mais difícil e valendo caixinha.</summary>
    public void StartRevanche(int i)
    {
        var s = Internacional[i];
        var info = new StageInfo { title = "TORNEIO DOS CAMPEOES: " + s.rival.name.ToUpperInvariant(), rival = s.rival, cpuError = s.cpuError * 0.75f, shotClock = s.shotClock - 2, prize = 300 + i * 150 };
        Art.World = 2;
        SetScreen(new CharacterSelect("REVANCHE: QUEM VAI JOGAR?", f =>
            SetScreen(new PoolGame(info, -1, (won, pts) =>
            {
                if (won) AddTaxiCash(info.prize);
                SetScreen(new Cutscene(new List<Beat>
                {
                    new Beat(Bg.Arena, Cast.Acostinho, s.rival, won ? Cast.Acostinho : s.rival, won ? "Revanche vencida! Caixinha +R$ " + info.prize + "." : "Hoje nao, taxista. A arena espera a proxima."),
                }, BackToVegas));
            }, f)), BackToVegas));
    }

    // ---------------- Asilo Arkham (pós-jogo) ----------------

    public int ArkStage => Testing ? arkTest : PlayerPrefs.GetInt("ark", 0);
    int arkTest;

    void SetArkStage(int v)
    {
        arkTest = v;
        if (Testing) return;
        PlayerPrefs.SetInt("ark", v);
        PlayerPrefs.Save();
    }

    public bool ArkhamDone => QuestDone("arkham_fim");

    void Remember(string world) { if (!Testing) { PlayerPrefs.SetString("lastworld", world); PlayerPrefs.Save(); } }

    /// <summary>Vai para o Asilo Arkham de Batwing. Na primeira vez passa a cutscene de chegada.</summary>
    public void GoToArkham()
    {
        Remember("arkham");
        if (!QuestDone("arkham"))
        {
            CompleteQuest("arkham");
            SetScreen(new Cutscene(Story.ChegadaArkham, () => SetScreen(new Arkham())));
        }
        else SetScreen(new Arkham());
    }

    public void BackToArkham() => SetScreen(new Arkham());

    /// <summary>Escolhe o personagem e joga a fase atual do torneio da prisão.</summary>
    public void StartPrisao()
    {
        int i = ArkStage;
        if (i >= Prisao.Length) return;
        SetScreen(new Cutscene(Story.ArkBefore(i), () =>
            SetScreen(new CharacterSelect("TORNEIO DA PRISAO: QUEM JOGA?", f =>
            {
                Art.World = 5;
                SetScreen(new PoolGame(Prisao[i], -1, (won, pts) => FinishPrisao(i, won), f));
            }, BackToArkham))));
    }

    void FinishPrisao(int i, bool won)
    {
        if (!won) { SetScreen(new Cutscene(Story.ArkDefeat(i), BackToArkham)); return; }
        SetArkStage(i + 1);
        AddTaxiCash(Prisao[i].prize);
        var rival = Prisao[i].rival;
        var beats = Story.ArkAfter(i);
        beats.Insert(1, new Beat(Bg.Arkham, Cast.Acostinho, rival, null, "VITORIA! Caixinha +R$ " + Prisao[i].prize + "."));
        if (Roster.Unlock(rival)) beats.Add(Roster.UnlockBeat(rival, Bg.Arkham));
        if (i == Prisao.Length - 1)
        {
            CompleteQuest("arkham_fim");
            beats.AddRange(Story.ArkFinal);
        }
        SetScreen(new Cutscene(beats, BackToArkham));
    }

    /// <summary>Partida avulsa numa mesa do Arkham (missões do Crocodilo e afins).</summary>
    public void PlayArkhamMatch(StageInfo info, int world, System.Action<bool> done)
    {
        SetScreen(new CharacterSelect(info.title + ": QUEM JOGA?", f =>
        {
            Art.World = world;
            SetScreen(new PoolGame(info, -1, (won, pts) => done(won), f));
        }, BackToArkham));
    }

    // ---------------- New Game+ ----------------

    /// <summary>New Game+: a CPU erra bem menos e o relógio é mais curto. Elenco, tacos, roupas e conquistas ficam.</summary>
    public bool Hard => Testing ? hardTest : PlayerPrefs.GetInt("ngp", 0) == 1;
    bool hardTest;
    public void DebugHard(bool on) => hardTest = on;

    static readonly string[] StoryKeys = { "stage", "money", "est", "intl", "ark", "lastworld", "q_bairro", "q_chegada", "q_vegas", "q_fim", "q_arkham", "q_arkham_fim" };

    public void StartNewGamePlus()
    {
        foreach (var k in StoryKeys) PlayerPrefs.DeleteKey(k);
        PlayerPrefs.SetInt("ngp", 1);
        PlayerPrefs.Save();
        NewGame();
    }

    /// <summary>Vai para a orla de Copacabana. Na primeira vez passa a cutscene de chegada.</summary>
    public void GoToCopacabana()
    {
        Art.World = 1;
        if (!QuestDone("chegada"))
        {
            CompleteQuest("chegada");
            SetScreen(new Cutscene(Story.Chegada, () => SetScreen(new Copacabana())));
        }
        else SetScreen(new Copacabana());
    }

    public void BackToBairro() => SetScreen(new Cutscene(Story.VoltaBairro, () => GoToBairro(Stages.Length - 1)));

    /// <summary>Escolhe o personagem e joga a fase atual do estadual.</summary>
    public void StartEstadual()
    {
        int i = EstadualStage;
        if (i >= Estadual.Length) return;
        SetScreen(new Cutscene(Story.EstadualBefore(i), () =>
            SetScreen(new CharacterSelect("ESTADUAL: QUEM VAI JOGAR?", f =>
                SetScreen(new PoolGame(Estadual[i], -1, (won, pts) => FinishEstadual(i, won), f)), () => SetScreen(new Copacabana())))));
    }

    void FinishEstadual(int i, bool won)
    {
        if (!won) { SetScreen(new Cutscene(Story.EstadualDefeat(i), () => SetScreen(new Copacabana()))); return; }
        AddTaxiCash(Estadual[i].prize);
        SetEstadualStage(i + 1);
        var beats = Story.EstadualAfter(i);
        if (i + 1 >= Estadual.Length)
        {
            GrantCue(Cues.Champion);
            beats.Add(new Beat(Bg.Beach, Cast.Acostinho, null, null, "PREMIO: " + Cues.All[Cues.Champion].name + " (ja equipado)."));
            beats.AddRange(Story.EstadualEnding);
        }
        SetScreen(new Cutscene(beats, () => SetScreen(new Copacabana())));
    }

    /// <summary>
    /// Grava um save pronto para testar Copacabana: bairro concluído, rivais do bairro liberados,
    /// estadual no começo e um pouco de caixinha para o guarda-roupa.
    /// </summary>
    /// <summary>Save pronto para Las Vegas: bairro e estadual concluídos.</summary>
    public static void PrepareVegasSave()
    {
        PrepareCopacabanaSave();
        PlayerPrefs.SetInt("q_chegada", 1);
        PlayerPrefs.SetInt("est", Estadual.Length);
        foreach (var s in Estadual) PlayerPrefs.SetInt("q_unl_" + s.rival.id, 1);
        PlayerPrefs.SetInt("intl", 0);
        PlayerPrefs.DeleteKey("q_vegas");
        PlayerPrefs.SetInt("taxi", Mathf.Max(PlayerPrefs.GetInt("taxi", 0), 600));
        PlayerPrefs.Save();
    }

    /// <summary>Save pronto para o Arkham: história de Vegas terminada.</summary>
    public static void PrepareArkhamSave()
    {
        PrepareVegasSave();
        PlayerPrefs.SetInt("q_vegas", 1);
        PlayerPrefs.SetInt("intl", Internacional.Length);
        PlayerPrefs.SetInt("q_fim", 1);
        PlayerPrefs.SetInt("q_batmovel", 1);
        foreach (var s in Internacional) PlayerPrefs.SetInt("q_unl_" + s.rival.id, 1);
        PlayerPrefs.SetInt("q_unl_batman", 1);
        PlayerPrefs.SetInt("ark", 0);
        PlayerPrefs.DeleteKey("q_arkham");
        PlayerPrefs.SetInt("taxi", Mathf.Max(PlayerPrefs.GetInt("taxi", 0), 1200));
        PlayerPrefs.Save();
    }

    public static void PrepareCopacabanaSave()
    {
        PlayerPrefs.SetInt("stage", Stages.Length - 1);
        PlayerPrefs.SetInt("money", Goal);
        PlayerPrefs.SetInt("q_bairro", 1);
        foreach (var s in Stages) PlayerPrefs.SetInt("q_unl_" + s.rival.id, 1);
        PlayerPrefs.SetInt("est", 0);
        PlayerPrefs.DeleteKey("q_chegada");
        PlayerPrefs.SetInt("taxi", Mathf.Max(PlayerPrefs.GetInt("taxi", 0), 300));
        PlayerPrefs.Save();
    }

    public void NewGame()
    {
        Money = 0;
        PendingPowers.Clear();
        SetScreen(new Cutscene(Story.Intro, () => GoToBairro(0)));
    }

    public void ContinueGame()
    {
        Money = PlayerPrefs.GetInt("money", 0);
        PendingPowers.Clear();
        if (QuestDone("arkham") && PlayerPrefs.GetString("lastworld", "") == "arkham") { GoToArkham(); return; }
        if (QuestDone("vegas")) { GoToVegas(); return; }
        if (BairroDone) { GoToCopacabana(); return; }
        GoToBairro(Mathf.Clamp(PlayerPrefs.GetInt("stage", 0), 0, Stages.Length - 1));
    }

    /// <summary>Mapa do bairro entre as partidas. Salva o progresso ao chegar.</summary>
    public void GoToBairro(int nextStage)
    {
        if (!Testing)
        {
            PlayerPrefs.SetInt("stage", nextStage);
            PlayerPrefs.SetInt("money", Money);
            PlayerPrefs.Save();
        }
        Art.World = 0;
        SetScreen(new Overworld(nextStage));
    }

    public bool GivePower(int type)
    {
        if (PendingPowers.Count >= 3) return false;
        PendingPowers.Add(type);
        return true;
    }

    public void StartStage(int i)
    {
        moneyAtStageStart = Money;
        SetScreen(new Cutscene(Story.BeforeStage(i), () => SetScreen(new PoolGame(Stages[i], i, (won, pts) => FinishStage(i, won, pts)))));
    }

    void FinishStage(int i, bool won, int points)
    {
        if (!won)
        {
            Money = moneyAtStageStart;
            SetScreen(new Cutscene(Story.Defeat(i), () => GoToBairro(i)));
            return;
        }
        Money += Stages[i].prize;
        var rival = Stages[i].rival;
        bool fresh = Roster.Unlock(rival);
        if (i + 1 < Stages.Length)
        {
            var beats = Story.AfterStage(i, Money);
            if (fresh) beats.Add(Roster.UnlockBeat(rival, Bg.Bar));
            SetScreen(new Cutscene(beats, () => GoToBairro(i + 1)));
        }
        else
        {
            var beats = Story.Ending;
            if (fresh) beats.Insert(1, Roster.UnlockBeat(rival, Bg.Bar));
            beats.AddRange(Story.Convite);
            SetScreen(new Cutscene(beats, () =>
            {
                CompleteQuest("bairro");
                if (!Testing) { PlayerPrefs.SetInt("stage", Stages.Length - 1); PlayerPrefs.SetInt("money", Money); PlayerPrefs.Save(); }
                GoToCopacabana();
            }));
        }
    }

    // ---------------- Loop ----------------

    void Update()
    {
        float scale = PixelScale(out var offset);
        var mp = Input.mousePosition;
        Mouse = new Vector2((mp.x - offset.x) / scale, (Screen.height - mp.y - offset.y) / scale);
        MouseMoved = (mp - lastMouse).sqrMagnitude > 0.01f;
        lastMouse = mp;
        Clicked = Input.GetMouseButtonDown(0);

        float dt = Mathf.Min(Time.deltaTime, 1f / 20f);
        if (screen is IPausable && Input.GetKeyDown(KeyCode.Escape)) { paused = !paused; pauseSel = 0; Sfx.Play(Sfx.blip); }
        if (paused) UpdatePause(dt);
        else screen?.Update(dt);
        screen?.Draw(Canvas);
        if (paused) DrawPause(Canvas);
        Achievements.Tick(dt, screen is MainMenu || screen is Cover);
        Achievements.DrawToast(Canvas);

        if (fade > 0)
        {
            Canvas.Darken(0, 0, PixelCanvas.W, PixelCanvas.H, (byte)(fade * 255));
            fade -= dt * 3f;
        }
        Canvas.Apply();
    }

    void UpdatePause(float dt)
    {
        pauseT += dt;
        if (pauseOptions != null) { if (pauseOptions.Update(dt)) pauseOptions = null; return; }
        int prev = pauseSel;
        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S)) pauseSel = (pauseSel + 1) % PauseOptions.Length;
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W)) pauseSel = (pauseSel + PauseOptions.Length - 1) % PauseOptions.Length;
        bool mouseOn = false;
        for (int i = 0; i < PauseOptions.Length; i++)
            if (Mathf.Abs(Mouse.y - (82 + i * 14 + 3)) < 6 && Mathf.Abs(Mouse.x - 160) < 50)
            {
                if (MouseMoved) pauseSel = i;
                mouseOn = pauseSel == i;
            }
        if (prev != pauseSel) Sfx.Play(Sfx.blip);
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space) || (Clicked && mouseOn))
        {
            Sfx.Play(Sfx.power);
            if (pauseSel == 1) { pauseOptions = new OptionsPanel(); return; }
            paused = false;
            if (pauseSel == 2) GoToMenu();
        }
    }

    void DrawPause(PixelCanvas c)
    {
        c.Darken(0, 0, PixelCanvas.W, PixelCanvas.H, 150);
        if (pauseOptions != null) { pauseOptions.Draw(c); return; }
        c.Box(100, 56, 120, 76, Pal.Navy, Pal.Yellow);
        c.TextCenter("PAUSADO", 160, 62, Pal.Yellow, 2);
        for (int i = 0; i < PauseOptions.Length; i++)
        {
            bool on = i == pauseSel;
            c.TextCenter(PauseOptions[i], 160, 82 + i * 14, on ? Pal.Yellow : Pal.White, 1);
            if (on) Art.Ball(c, 160 - PixelCanvas.TextWidth(PauseOptions[i]) / 2 - 9 + Mathf.RoundToInt(Mathf.Sin(pauseT * 10) * 2), 84 + i * 14, 3.5f, 0);
        }
        c.TextCenter(Hard ? "NEW GAME+ ATIVO" : "PROGRESSO SALVO AUTOMATICAMENTE", 160, 124, Hard ? Pal.Red : Pal.Gray, 1);
    }

    /// <summary>Maior escala inteira que cabe na janela, para pixels nítidos.</summary>
    float PixelScale(out Vector2 offset)
    {
        float s = Mathf.Min(Screen.width / (float)PixelCanvas.W, Screen.height / (float)PixelCanvas.H);
        if (s >= 1) s = Mathf.Floor(s);
        offset = new Vector2((Screen.width - PixelCanvas.W * s) / 2f, (Screen.height - PixelCanvas.H * s) / 2f);
        return s;
    }

    void OnGUI()
    {
        if (Event.current.type != EventType.Repaint) return;
        float s = PixelScale(out var o);
        GUI.DrawTexture(new Rect(o.x, o.y, PixelCanvas.W * s, PixelCanvas.H * s), Canvas.tex);
    }
}
