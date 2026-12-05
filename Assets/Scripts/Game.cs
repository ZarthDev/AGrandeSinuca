using UnityEngine;

public interface IScreen
{
    void Update(float dt);
    void Draw(PixelCanvas c);
}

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
        new StageInfo { title = "OITAVAS: TUCAO", rival = Cast.Tucao, cpuError = 0.09f, shotClock = 30, prize = 300 },
        new StageInfo { title = "SEMIFINAL: LINEUZINHO", rival = Cast.Lineuzinho, cpuError = 0.05f, shotClock = 22, prize = 500 },
        new StageInfo { title = "FINAL: PAULAO DA KOMBI", rival = Cast.Paulao, cpuError = 0.022f, shotClock = 16, prize = 700 },
    };

    IScreen screen;
    float fade;
    Vector3 lastMouse;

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

        GoToMenu();
        AutoTest.TryStart(this);
    }

    // ---------------- Fluxo da campanha ----------------

    public void SetScreen(IScreen s) { screen = s; fade = 1f; }

    public void GoToMenu() => SetScreen(new MainMenu());

    public void NewGame()
    {
        Money = 0;
        SetScreen(new Cutscene(Story.Intro, () => StartStage(0)));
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
            SetScreen(new Cutscene(Story.Defeat(i), () => StartStage(i)));
            return;
        }
        Money += Stages[i].prize;
        if (i + 1 < Stages.Length) SetScreen(new Cutscene(Story.AfterStage(i, Money), () => StartStage(i + 1)));
        else SetScreen(new Cutscene(Story.Ending, GoToMenu));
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
        screen?.Update(dt);
        screen?.Draw(Canvas);

        if (fade > 0)
        {
            Canvas.Darken(0, 0, PixelCanvas.W, PixelCanvas.H, (byte)(fade * 255));
            fade -= dt * 3f;
        }
        Canvas.Apply();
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
