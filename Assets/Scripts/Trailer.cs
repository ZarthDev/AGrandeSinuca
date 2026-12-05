using System.Collections;
using System.IO;
using UnityEngine;

/// <summary>
/// Com o argumento -trailer &lt;pasta&gt;, roda um roteiro de cenas a 30 quadros por segundo e grava cada
/// quadro em PNG (frames/00000.png...) e a música do jogo em audio.wav, em sincronia com o tempo do jogo.
/// A montagem do vídeo fica com o ffmpeg (scripts/trailer.sh).
/// </summary>
public class Trailer : MonoBehaviour
{
    const int Fps = 30;

    string dir;
    int frame;
    BinaryWriter wav;
    int samplesWritten;
    double sampleDebt;
    float[] audioBuf = new float[0];

    public static void TryStart(Game game)
    {
        var args = System.Environment.GetCommandLineArgs();
        int i = System.Array.IndexOf(args, "-trailer");
        if (i < 0 || i + 1 >= args.Length) return;
        game.Testing = true;
        var t = game.gameObject.AddComponent<Trailer>();
        t.dir = args[i + 1];
        Directory.CreateDirectory(Path.Combine(t.dir, "frames"));
    }

    IEnumerator Start()
    {
        Time.captureFramerate = Fps;
        Game.I.Music.Offline = true;
        wav = new BinaryWriter(File.Create(Path.Combine(dir, "audio.wav")));
        WriteWavHeader();
        yield return Script();
        FinishWav();
        Debug.Log("TRAILER OK: " + frame + " quadros");
        Application.Quit();
    }

    // ---------------- Roteiro ----------------

    IEnumerator Script()
    {
        Game.I.Music.Play(Song.Menu, 1f, true);
        yield return Card(2.6f, Pal.Gray, "ARTHUR MARTINS APRESENTA");
        Game.I.SetScreen(new Cover());
        yield return Hold(3.2f);

        yield return Card(2.4f, Pal.Gold, "UM TAXISTA DO SUBURBIO.", "UMA DIVIDA DE 100 PASTEIS.");
        var bairro = new Overworld(3);
        Game.I.SetScreen(bairro);
        yield return Walk(p => bairro.DebugMoveTo(p.x, p.y), new Vector2(150, 165), new Vector2(640, 165), 3f);

        yield return Card(2f, Pal.Lime, "E UMA SINUCA COM PODERES.");
        Art.World = 0;
        var pool = new PoolGame(Game.Stages[0], 0, (w, p) => { });
        Game.I.SetScreen(pool);
        yield return Hold(1.2f);
        pool.DebugShoot(0f, 1f);
        yield return Hold(2.6f);
        pool.DebugBark(true);
        yield return Hold(1.4f);

        yield return Card(2f, Pal.Cyan, "DE COPACABANA...");
        var copa = new Copacabana();
        Game.I.SetScreen(copa);
        yield return Walk(p => copa.DebugMoveTo(p.x, p.y), new Vector2(160, 200), new Vector2(620, 180), 2.6f);
        var bola = new Football(w => { });
        Game.I.SetScreen(bola);
        yield return Hold(2f);
        bola.DebugKick();
        yield return Hold(1.8f);

        yield return Card(1.8f, Pal.Pink, "...A LAS VEGAS!");
        var vegas = new LasVegas();
        Game.I.SetScreen(vegas);
        yield return Walk(p => vegas.DebugMoveTo(p.x, p.y), new Vector2(300, 200), new Vector2(820, 170), 2.6f);
        var slot = new Casino(() => { });
        Game.I.SetScreen(slot);
        slot.DebugSpin();
        yield return Hold(1.8f);
        Game.I.SetScreen(new RapBattle(w => { }));
        yield return Hold(2.2f);
        var duel = new GuitarDuel(() => { });
        Game.I.SetScreen(duel);
        duel.DebugStart(1);
        yield return Hold(2.6f);
        Game.I.SetScreen(new TaxiRide(() => { }));
        yield return Hold(2.4f);

        yield return Card(2.2f, Pal.Red, "E UM CERTO ASILO", "DEBAIXO DE CHUVA...");
        var ark = new Arkham();
        Game.I.SetScreen(ark);
        yield return Walk(p => ark.DebugMoveTo(p.x, p.y), new Vector2(150, 230), new Vector2(720, 190), 2.4f);
        Rider.DebugCar(true);
        yield return Walk(p => ark.DebugMoveTo(p.x, p.y), new Vector2(720, 240), new Vector2(1250, 200), 1.6f);
        Rider.DebugCar(false);
        Game.I.SetScreen(new Stealth(ok => { }));
        yield return Hold(2.2f);
        Game.I.SetScreen(new Tango(ok => { }));
        yield return Hold(3.4f);
        Art.World = 5;
        var strange = new PoolGame(Game.Prisao[4], -1, (w, p) => { }, Cast.Harley);
        Game.I.SetScreen(strange);
        yield return Hold(1.4f);
        strange.DebugBark(false);
        yield return Hold(1.6f);

        yield return Card(2.6f, Pal.Gold, "23 PERSONAGENS", "4 MUNDOS  -  18 CONQUISTAS", "NEW GAME+");
        foreach (var r in Roster.All) Roster.Unlock(r.face);
        Game.I.SetScreen(new CharacterSelect("QUEM VAI JOGAR?", f => { }, () => { }));
        yield return Hold(2f);

        Art.World = 0;
        var final = new PoolGame(Game.Stages[4], -1, (w, p) => { });
        Game.I.SetScreen(final);
        yield return Hold(1f);
        final.DebugEightShot();
        yield return Hold(3f);

        Game.I.SetScreen(new Cover());
        yield return Hold(1.5f);
        Game.I.SetScreen(new TitleCard(new[] { "GRATIS NO ITCH.IO", "", "ZARTHDEV.ITCH.IO/A-GRANDE-SINUCA" }, Pal.Gold, true));
        yield return Hold(4.5f);
    }

    // ---------------- Blocos do roteiro ----------------

    IEnumerator Card(float seconds, Color32 color, params string[] lines)
    {
        Game.I.SetScreen(new TitleCard(lines, color, false));
        yield return Hold(seconds);
    }

    IEnumerator Walk(System.Action<Vector2> move, Vector2 from, Vector2 to, float seconds)
    {
        int frames = Mathf.RoundToInt(seconds * Fps);
        for (int f = 0; f < frames; f++)
        {
            move(Vector2.Lerp(from, to, f / (float)(frames - 1)));
            yield return Capture();
        }
    }

    IEnumerator Hold(float seconds)
    {
        int frames = Mathf.RoundToInt(seconds * Fps);
        for (int f = 0; f < frames; f++) yield return Capture();
    }

    /// <summary>Espera o quadro ser desenhado e grava a imagem e o pedaço de áudio correspondente.</summary>
    IEnumerator Capture()
    {
        yield return new WaitForEndOfFrame();
        File.WriteAllBytes(Path.Combine(dir, "frames", frame.ToString("00000") + ".png"), Game.I.Canvas.tex.EncodeToPNG());
        frame++;
        WriteAudioForFrame();
    }

    // ---------------- WAV ----------------

    void WriteAudioForFrame()
    {
        sampleDebt += Game.I.Music.SampleRate / (double)Fps;
        int n = (int)sampleDebt;
        sampleDebt -= n;
        if (audioBuf.Length != n * 2) audioBuf = new float[n * 2];
        Game.I.Music.RenderOffline(audioBuf);
        foreach (var s in audioBuf) wav.Write((short)(Mathf.Clamp(s, -1f, 1f) * 32767));
        samplesWritten += n;
    }

    void WriteWavHeader()
    {
        int sr = Game.I.Music.SampleRate;
        wav.Write(System.Text.Encoding.ASCII.GetBytes("RIFF")); wav.Write(0);
        wav.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt ")); wav.Write(16);
        wav.Write((short)1); wav.Write((short)2); wav.Write(sr); wav.Write(sr * 4); wav.Write((short)4); wav.Write((short)16);
        wav.Write(System.Text.Encoding.ASCII.GetBytes("data")); wav.Write(0);
    }

    void FinishWav()
    {
        int dataBytes = samplesWritten * 4;
        wav.Seek(4, SeekOrigin.Begin); wav.Write(36 + dataBytes);
        wav.Seek(40, SeekOrigin.Begin); wav.Write(dataBytes);
        wav.Close();
    }
}

/// <summary>Cartela de texto do trailer: fundo da noite do menu, escurecido, com as frases no centro.</summary>
public class TitleCard : IScreen
{
    readonly string[] lines;
    readonly Color32 color;
    readonly bool showTitle;
    float t;

    public TitleCard(string[] lines, Color32 color, bool showTitle)
    {
        this.lines = lines; this.color = color; this.showTitle = showTitle;
    }

    public void Update(float dt) => t += dt;

    public void Draw(PixelCanvas c)
    {
        MainMenu.Backdrop(c, t + 3f, 40 + t * 60, 1);
        c.Darken(0, 0, 320, 180, 200);
        int y0 = showTitle ? 96 : 90 - lines.Length * 10;
        if (showTitle)
        {
            c.TextOutline("A GRANDE SINUCA", 160 - PixelCanvas.TextWidth("A GRANDE SINUCA", 3) / 2, 40, Pal.Yellow, Pal.DarkRed, 3);
            c.TextCenter("OPERACAO TAXISTA", 160, 70, Pal.Orange, 1);
        }
        int shown = Mathf.Min(lines.Length, 1 + (int)(t / 0.5f)); // uma linha a cada meio segundo
        for (int k = 0; k < shown; k++)
        {
            int scale = PixelCanvas.TextWidth(lines[k], 2) <= 300 ? 2 : 1;
            c.TextCenter(lines[k], 160, y0 + k * 18, color, scale);
        }
    }
}
