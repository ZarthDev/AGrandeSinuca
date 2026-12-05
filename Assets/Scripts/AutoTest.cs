using System.Collections;
using System.IO;
using UnityEngine;

/// <summary>Com o argumento -autotest, passeia pelas telas, dá uma tacada e salva capturas em -shots &lt;pasta&gt;.</summary>
public class AutoTest : MonoBehaviour
{
    string dir;

    public static void TryStart(Game game)
    {
        var args = System.Environment.GetCommandLineArgs();
        if (System.Array.IndexOf(args, "-autotest") < 0) return;
        var t = game.gameObject.AddComponent<AutoTest>();
        int i = System.Array.IndexOf(args, "-shots");
        t.dir = i >= 0 && i + 1 < args.Length ? args[i + 1] : Application.persistentDataPath;
        Directory.CreateDirectory(t.dir);
    }

    IEnumerator Start()
    {
        yield return new WaitForSeconds(2.5f); Shot("1-menu");
        Game.I.NewGame();
        yield return new WaitForSeconds(3f); Shot("2-cutscene");
        Game.I.StartStage(0);
        yield return new WaitForSeconds(2f); Shot("3-cutscene-fase");
        var pool = new PoolGame(Game.Stages[0], 0, (w, p) => { });
        Game.I.SetScreen(pool);
        yield return new WaitForSeconds(3f); Shot("4-mesa");
        pool.DebugShoot(0f, 1f);
        yield return new WaitForSeconds(0.25f); Shot("5-break");
        yield return new WaitForSeconds(4f); Shot("6-depois");
        yield return new WaitForSeconds(2f);
        for (int i = 0; i < 3; i++)
        {
            pool.DebugCpuTurn();
            yield return new WaitForSeconds(1.9f); Shot("6b-cpu-mira-" + i);
            yield return new WaitForSeconds(5f); Shot("6c-cpu-depois-" + i);
        }
        Game.I.SetScreen(new Cutscene(Story.Ending, () => { }));
        yield return new WaitForSeconds(3f); Shot("7-final");
        Debug.Log("AUTOTEST OK");
        Application.Quit();
    }

    void Shot(string name) => File.WriteAllBytes(Path.Combine(dir, name + ".png"), Game.I.Canvas.tex.EncodeToPNG());
}
