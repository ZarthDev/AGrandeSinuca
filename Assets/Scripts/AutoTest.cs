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
        if (System.Array.IndexOf(args, "-preparesave") >= 0)
        {
            Game.PrepareCopacabanaSave(); // save pronto para testar Copacabana direto
            Application.Quit();
            return;
        }
        if (System.Array.IndexOf(args, "-preparevegas") >= 0)
        {
            Game.PrepareVegasSave(); // save pronto para testar Las Vegas direto
            Application.Quit();
            return;
        }
        if (System.Array.IndexOf(args, "-preparearkham") >= 0)
        {
            Game.PrepareArkhamSave(); // save pronto para testar o Arkham direto
            Application.Quit();
            return;
        }
        if (System.Array.IndexOf(args, "-autotest") < 0) return;
        game.Testing = true;
        var t = game.gameObject.AddComponent<AutoTest>();
        int i = System.Array.IndexOf(args, "-shots");
        t.dir = i >= 0 && i + 1 < args.Length ? args[i + 1] : Application.persistentDataPath;
        Directory.CreateDirectory(t.dir);
    }

    IEnumerator Start()
    {
        yield return new WaitForSeconds(2.5f); Shot("1-menu");
        Game.I.SetScreen(new Cover());
        yield return new WaitForSeconds(0.5f); Shot("00-capa");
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
        pool.DebugBark(false); yield return new WaitForSeconds(0.3f); Shot("6-fala-rival");
        pool.DebugBark(true); yield return new WaitForSeconds(0.3f); Shot("6-fala-acostinho");
        yield return new WaitForSeconds(2f);
        for (int i = 0; i < 3; i++)
        {
            pool.DebugCpuTurn();
            yield return new WaitForSeconds(1.9f); Shot("6b-cpu-mira-" + i);
            yield return new WaitForSeconds(5f); Shot("6c-cpu-depois-" + i);
        }
        pool.DebugEightShot();
        yield return new WaitForSeconds(0.5f); Shot("10-oito-a");
        yield return new WaitForSeconds(1.2f); Shot("10-oito-b");
        yield return new WaitForSeconds(4f); Shot("10-oito-fim");
        var bairro = new Overworld(3);
        Game.I.SetScreen(bairro);
        foreach (var x in new[] { 150, 430, 640 })
        {
            bairro.DebugMoveTo(x, 165);
            yield return new WaitForSeconds(0.6f); Shot("8-bairro-" + x);
        }
        foreach (var (x, y) in new[] { (360, 280), (640, 270), (920, 280), (1000, 165), (1220, 165) })
        {
            bairro.DebugMoveTo(x, y);
            yield return new WaitForSeconds(0.6f); Shot("8b-bairro-" + x + "-" + y);
        }
        bairro.DebugMoveTo(1085, 172);
        yield return new WaitForSeconds(0.3f);
        bairro.DebugTalkNearest();
        yield return new WaitForSeconds(0.2f); Game.I.DebugAdvance();
        yield return new WaitForSeconds(0.4f); Shot("8c-escolha");
        Game.I.DebugAdvance();
        yield return new WaitForSeconds(2.5f); Shot("8d-resposta");
        foreach (var room in new[] { "casa", "pastelaria", "oficina", "bar" })
        {
            var ow = new Overworld(1);
            Game.I.SetScreen(ow);
            var inside = ow.DebugEnter(room);
            inside.DebugMoveTo(160, 150);
            yield return new WaitForSeconds(0.8f); Shot("15-dentro-" + room);
        }
        var duel = new GuitarDuel(() => { });
        Game.I.SetScreen(duel);
        yield return new WaitForSeconds(0.5f); Shot("16-guitarra-menu");
        duel.DebugStart(1);
        yield return new WaitForSeconds(6f); Shot("16-guitarra-tocando");
        var acapulco = new TaxiRide(TaxiMission.Acapulco, ok => { });
        Game.I.SetScreen(acapulco);
        yield return new WaitForSeconds(3f); Shot("17-acapulco");
        acapulco.DebugArrive();
        yield return new WaitForSeconds(1.5f); Shot("17-acapulco-fim");
        var copa = new Copacabana();
        Game.I.SetScreen(copa);
        foreach (var (x, y) in new[] { (160, 200), (380, 170), (620, 180), (870, 240), (1270, 160) })
        {
            copa.DebugMoveTo(x, y);
            yield return new WaitForSeconds(0.6f); Shot("19-copa-" + x);
        }
        Game.I.SetScreen(new Wardrobe("BRECHO DA ORLA", () => { }));
        yield return new WaitForSeconds(0.5f); Shot("20-roupas");
        Game.I.SetScreen(new CharacterSelect("QUEM VAI JOGAR?", f => { }, () => { }));
        yield return new WaitForSeconds(0.5f); Shot("21-personagens");
        Game.I.SetScreen(new PoolGame(Game.Estadual[0], -1, (w, p) => { }, Cast.Paulao));
        yield return new WaitForSeconds(2f); Shot("22-estadual-paulao");
        var bola = new Football(w => { });
        Game.I.SetScreen(bola);
        yield return new WaitForSeconds(2.6f); Shot("23-maracana");
        yield return new WaitForSeconds(1.2f); Shot("23b-penalti-mira");
        bola.DebugKick();
        yield return new WaitForSeconds(0.6f); Shot("23c-penalti-chute");
        yield return new WaitForSeconds(3.4f); Shot("23d-penalti-goleiro");
        Game.I.SetScreen(GuitarDuel.Kurt(() => { }));
        yield return new WaitForSeconds(0.5f); Shot("24-kurt");
        var chorao = new TaxiRide(TaxiMission.Estudio, ok => { });
        Game.I.SetScreen(chorao);
        yield return new WaitForSeconds(2f); chorao.DebugArrive();
        yield return new WaitForSeconds(1.5f); Shot("25-estudio");
        Game.I.SetScreen(new Cutscene(Story.KratosAparece, () => { }));
        yield return new WaitForSeconds(2.5f); Shot("26-kratos");
        Game.I.SetScreen(new CueShop(() => { }, 1));
        yield return new WaitForSeconds(0.5f); Shot("28-tacos-orla");
        Game.I.SetScreen(new MainMenu());
        yield return new WaitForSeconds(0.3f);
        Game.I.SetScreen(new Cutscene(Story.EstadualBefore(3), () => { }));
        yield return new WaitForSeconds(2.5f); Shot("29-mion");
        Game.I.SetScreen(new Cutscene(Story.Chegada, () => { }));
        yield return new WaitForSeconds(2.5f); Shot("27-chegada");
        Game.I.SetScreen(new Training());
        yield return new WaitForSeconds(0.5f); Shot("18-treino");
        var mm = new Overworld(1);
        Game.I.SetScreen(mm);
        mm.DebugEnter("bar").DebugMoveTo(64, 166);
        yield return new WaitForSeconds(0.3f);
        Game.I.SetScreen(new CueShop(() => { }));
        yield return new WaitForSeconds(0.6f); Shot("11-loja");
        Game.I.SetScreen(new TaxiRide(() => { }));
        yield return new WaitForSeconds(3.5f); Shot("12-taxi");
        Game.I.SetScreen(new Cutscene(Story.BeforeStage(2), () => { }));
        yield return new WaitForSeconds(0.4f); Game.I.DebugAdvance(); yield return null; Game.I.DebugAdvance();
        yield return new WaitForSeconds(0.5f); Shot("13-caco");
        Game.I.SetScreen(new Cutscene(Story.BeforeStage(3), () => { }));
        yield return new WaitForSeconds(0.4f); Game.I.DebugAdvance(); yield return null; Game.I.DebugAdvance();
        yield return new WaitForSeconds(0.5f); Shot("13-raimundo");
        Game.I.SetScreen(new Cutscene(Story.Intro, () => { }));
        yield return new WaitForSeconds(0.3f);
        for (int k = 0; k < 2; k++) { Game.I.DebugAdvance(); yield return null; yield return null; Game.I.DebugAdvance(); yield return new WaitForSeconds(0.5f); }
        Shot("14-sala");
        Game.I.SetScreen(new Cutscene(Story.Ending, () => { }));
        yield return new WaitForSeconds(3f); Shot("7-final");
        // ---------- Las Vegas ----------
        Game.I.SetScreen(new PoolGame(Game.Estadual[3], -1, (w, p) => { }));
        Art.World = 1; Game.I.SetScreen(new PoolGame(Game.Estadual[3], -1, (w, p) => { }));
        yield return new WaitForSeconds(1.5f); Shot("30-mesa-copa");
        var vegas = new LasVegas();
        Game.I.SetScreen(vegas);
        foreach (var (x, y) in new[] { (100, 170), (300, 200), (440, 180), (640, 220), (820, 170), (1150, 170) })
        {
            vegas.DebugMoveTo(x, y);
            yield return new WaitForSeconds(0.6f); Shot("31-vegas-" + x);
        }
        Game.I.SetScreen(new Cutscene(Story.ChegadaVegas, () => { }));
        yield return new WaitForSeconds(0.4f); Game.I.DebugAdvance(); yield return null; Game.I.DebugAdvance(); yield return null; Game.I.DebugAdvance();
        yield return new WaitForSeconds(2f); Shot("32-chegada-vegas");
        var slot = new Casino(() => { });
        Game.I.SetScreen(slot);
        slot.DebugSpin();
        yield return new WaitForSeconds(0.5f); Shot("33-cassino");
        var rap = new RapBattle(w => { });
        Game.I.SetScreen(rap);
        yield return new WaitForSeconds(3f); Shot("34-rap-sabotage");
        rap.DebugSkipToMine();
        yield return new WaitForSeconds(0.5f); Shot("34b-rap-voce");
        var flash = new TaxiRide(TaxiMission.Torre, ok => { });
        Game.I.SetScreen(flash);
        yield return new WaitForSeconds(2f); Shot("35-flash");
        flash.DebugArrive();
        yield return new WaitForSeconds(1.5f); Shot("35b-torre");
        for (int i = 0; i < 3; i++)
        {
            Game.I.SetScreen(new Cutscene(Story.IntlBefore(i), () => { }));
            yield return new WaitForSeconds(0.3f); Game.I.DebugAdvance(); yield return null; Game.I.DebugAdvance();
            yield return new WaitForSeconds(2.2f); Shot("36-intl-" + i);
        }
        Art.World = 2;
        var vader = new PoolGame(Game.Internacional[0], -1, (w, p) => { });
        Game.I.SetScreen(vader);
        yield return new WaitForSeconds(2f); Shot("37-mesa-vegas-vader");
        vader.DebugCpuTurn();
        yield return new WaitForSeconds(1.9f); Shot("37b-sabre");
        var joker = new PoolGame(Game.Internacional[2], -1, (w, p) => { });
        Game.I.SetScreen(joker);
        yield return new WaitForSeconds(2f);
        joker.DebugBatman();
        yield return new WaitForSeconds(0.5f); Shot("38-batman-invade");
        Game.I.SetScreen(new Cutscene(Story.BatmanInvade, () => { }));
        yield return new WaitForSeconds(0.3f); for (int k = 0; k < 3; k++) { Game.I.DebugAdvance(); yield return null; Game.I.DebugAdvance(); yield return null; }
        yield return new WaitForSeconds(2.5f); Shot("38b-batman-fala");
        Game.I.SetScreen(new Cutscene(Story.Batcaverna, () => { }));
        yield return new WaitForSeconds(2.5f); Shot("39-batcaverna");
        Art.World = 3;
        Game.I.SetScreen(new PoolGame(new StageInfo { title = "BATCAVERNA", rival = Cast.Batman, cpuError = 0.01f, shotClock = 18 }, -1, (w, p) => { }));
        yield return new WaitForSeconds(2f); Shot("39b-mesa-batcaverna");
        Game.I.SetScreen(new EndCredits(() => { }));
        yield return new WaitForSeconds(4f); Shot("40-creditos-finais");
        Art.Batmobile = true;
        Game.I.SetScreen(new TaxiRide(() => { }));
        yield return new WaitForSeconds(2f); Shot("41-batmovel");
        Art.Batmobile = false;
        Game.I.SetScreen(new CueShop(() => { }, 2));
        yield return new WaitForSeconds(0.5f); Shot("42-tacos-strip");
        Game.I.SetScreen(new CharacterSelect("QUEM VAI JOGAR?", f => { }, () => { }));
        yield return new WaitForSeconds(0.5f); Shot("43-personagens");
        Game.I.SetScreen(new Training());
        yield return new WaitForSeconds(0.5f); Shot("44-treino");
        // ---------- Asilo Arkham ----------
        Game.I.SetScreen(new Cutscene(Story.ChegadaArkham, () => { }));
        yield return new WaitForSeconds(0.3f); for (int k = 0; k < 5; k++) { Game.I.DebugAdvance(); yield return null; Game.I.DebugAdvance(); yield return null; }
        yield return new WaitForSeconds(2f); Shot("50-chegada-arkham");
        var ark = new Arkham();
        Game.I.SetScreen(ark);
        foreach (var (x, y) in new[] { (150, 230), (300, 250), (500, 200), (720, 190), (900, 290), (1100, 300), (1250, 200), (1400, 200), (1600, 260) })
        {
            ark.DebugMoveTo(x, y);
            yield return new WaitForSeconds(0.6f); Shot("51-arkham-" + x);
        }
        Rider.DebugCar(true);
        ark.DebugMoveTo(520, 240);
        yield return new WaitForSeconds(0.5f); Shot("52-arkham-carro");
        Rider.DebugCar(false);
        Rider.NextAvatar();
        yield return new WaitForSeconds(0.5f); Shot("52b-arkham-avatar");
        Rider.Reset();
        ark.DebugTakeAllTrophies();
        ark.DebugMoveTo(900, 272);
        yield return new WaitForSeconds(0.2f);
        ark.DebugUseNearest();
        yield return new WaitForSeconds(2f); Shot("53-bueiro-croc");
        for (int i = 0; i < Game.Prisao.Length; i++)
        {
            Game.I.SetScreen(new Cutscene(Story.ArkBefore(i), () => { }));
            yield return new WaitForSeconds(2.2f); Shot("54-prisao-" + i);
        }
        Art.World = 5;
        var strange = new PoolGame(Game.Prisao[4], -1, (w, p) => { }, Cast.Harley);
        Game.I.SetScreen(strange);
        yield return new WaitForSeconds(2f); Shot("55-mesa-arkham");
        strange.DebugBark(true); yield return new WaitForSeconds(0.3f); Shot("55b-fala-harley");
        strange.DebugBark(false); yield return new WaitForSeconds(0.3f); Shot("55c-fala-strange");
        Art.World = 4;
        Game.I.SetScreen(new PoolGame(new StageInfo { title = "ESGOTO: CROCODILO", rival = Cast.Croc, cpuError = 0.012f, shotClock = 16 }, -1, (w, p) => { }));
        yield return new WaitForSeconds(2f); Shot("56-mesa-esgoto");
        var jason = new Stealth(ok => { });
        Game.I.SetScreen(jason);
        yield return new WaitForSeconds(2.5f); Shot("57-jason");
        jason.DebugWin();
        yield return new WaitForSeconds(0.5f); Shot("57b-jason-fuga");
        var tango = new Tango(ok => { });
        Game.I.SetScreen(tango);
        yield return new WaitForSeconds(4f); Shot("58-tango");
        tango.DebugPerfect();
        yield return new WaitForSeconds(0.5f); Shot("58b-tango-fim");
        Game.I.SetScreen(new Cutscene(Story.ArkFinal, () => { }));
        yield return new WaitForSeconds(2.5f); Shot("59-arkham-final");
        foreach (var r in Roster.All) Roster.Unlock(r.face);
        Game.I.SetScreen(new CharacterSelect("QUEM VAI JOGAR?", f => { }, () => { }));
        yield return new WaitForSeconds(0.5f); Shot("60-personagens-23");
        var bios = new Bios(() => { });
        Game.I.SetScreen(bios);
        yield return new WaitForSeconds(0.5f); Shot("61-bios");
        Game.I.SetScreen(new Training());
        yield return new WaitForSeconds(0.5f); Shot("62-treino");
        Game.I.CompleteQuest("jackpot");
        yield return new WaitForSeconds(1.2f); Shot("63-conquista-toast");
        Game.I.SetScreen(new AchievementsScreen(() => { }));
        yield return new WaitForSeconds(0.5f); Shot("64-conquistas");
        Outfits.UnlockLegendary(); Outfits.Equip(Outfits.Legendary);
        Game.I.SetScreen(new Wardrobe("GUARDA-ROUPA", () => { }));
        yield return new WaitForSeconds(0.5f); Shot("65-rick");
        var rick = new Arkham();
        Game.I.SetScreen(rick);
        rick.DebugMoveTo(1400, 200);
        yield return new WaitForSeconds(0.5f); Shot("65b-rick-arkham");
        Outfits.Equip(0);
        Game.I.DebugHard(true);
        Art.World = 0;
        Game.I.SetScreen(new PoolGame(Game.Stages[4], -1, (w, p) => { }));
        yield return new WaitForSeconds(1.5f); Shot("66-ngp-mesa");
        Game.I.DebugHard(false);
        var mm2 = new MainMenu();
        Game.I.SetScreen(mm2);
        yield return new WaitForSeconds(0.5f); Shot("67-menu-novo");
        mm2.DebugOptions();
        yield return new WaitForSeconds(0.3f); Shot("68-opcoes");
        Debug.Log("AUTOTEST OK");
        Application.Quit();
    }

    void Shot(string name) => File.WriteAllBytes(Path.Combine(dir, name + ".png"), Game.I.Canvas.tex.EncodeToPNG());
}
