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
    static readonly string[] PauseOptions = { "CONTINUAR", "MENU PRINCIPAL" };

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

        var musicGo = new GameObject("Samba");
        musicGo.transform.SetParent(transform);
        Music = musicGo.AddComponent<SambaSynth>();

        var sfxGo = new GameObject("Sfx");
        sfxGo.transform.SetParent(transform);
        Sfx = sfxGo.AddComponent<Sfx>();

        LoadWallet();
        GoToMenu();
        AutoTest.TryStart(this);
    }

    // ---------------- Fluxo da campanha ----------------

    public void SetScreen(IScreen s) { screen = s; fade = 1f; paused = false; }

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

    public void EquipCue(int i) { if (OwnsCue(i)) { EquippedCue = i; SaveWallet(); } }

    public static bool HasSave => PlayerPrefs.HasKey("stage");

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
        if (i + 1 < Stages.Length) SetScreen(new Cutscene(Story.AfterStage(i, Money), () => GoToBairro(i + 1)));
        else
        {
            PlayerPrefs.DeleteKey("stage");
            PlayerPrefs.DeleteKey("money");
            SetScreen(new Cutscene(Story.Ending, GoToMenu));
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
        int prev = pauseSel;
        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S)) pauseSel = (pauseSel + 1) % PauseOptions.Length;
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W)) pauseSel = (pauseSel + PauseOptions.Length - 1) % PauseOptions.Length;
        bool mouseOn = false;
        for (int i = 0; i < PauseOptions.Length; i++)
            if (Mathf.Abs(Mouse.y - (88 + i * 14 + 3)) < 6 && Mathf.Abs(Mouse.x - 160) < 50)
            {
                if (MouseMoved) pauseSel = i;
                mouseOn = pauseSel == i;
            }
        if (prev != pauseSel) Sfx.Play(Sfx.blip);
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space) || (Clicked && mouseOn))
        {
            Sfx.Play(Sfx.power);
            paused = false;
            if (pauseSel == 1) GoToMenu();
        }
    }

    void DrawPause(PixelCanvas c)
    {
        c.Darken(0, 0, PixelCanvas.W, PixelCanvas.H, 150);
        c.Box(100, 60, 120, 64, Pal.Navy, Pal.Yellow);
        c.TextCenter("PAUSADO", 160, 66, Pal.Yellow, 2);
        for (int i = 0; i < PauseOptions.Length; i++)
        {
            bool on = i == pauseSel;
            c.TextCenter(PauseOptions[i], 160, 88 + i * 14, on ? Pal.Yellow : Pal.White, 1);
            if (on) Art.Ball(c, 160 - PixelCanvas.TextWidth(PauseOptions[i]) / 2 - 9 + Mathf.RoundToInt(Mathf.Sin(pauseT * 10) * 2), 90 + i * 14, 3.5f, 0);
        }
        c.TextCenter("PROGRESSO SALVO NO BAIRRO", 160, 115, Pal.Gray, 1);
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
