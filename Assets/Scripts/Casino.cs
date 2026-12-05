using UnityEngine;

/// <summary>
/// Caça-níquel do Palácio Neon: aposta da caixinha, três rolos que param um a um (ESPAÇO).
/// Três iguais pagam conforme o símbolo; dois pastéis devolvem a aposta.
/// </summary>
public class Casino : IScreen
{
    static readonly string[] Symbols = { "PASTEL", "TAXI", "BOLA 8", "ESTRELA", "SETE", "PORSCHE" };
    static readonly int[] Pays = { 4, 6, 8, 12, 20, 50 };
    static readonly int[] Bets = { 5, 10, 25 };

    readonly System.Action onDone;
    readonly float[] reel = new float[3];
    readonly int[] result = new int[3];
    int stopped = 3, betSel = 1;
    float t, msgTime, lever;
    string msg = "ESPACO: GIRAR   A/D: APOSTA   ESC: SAIR";
    Color32 msgColor = Pal.White;
    int lastWin;

    public Casino(System.Action onDone) { this.onDone = onDone; for (int i = 0; i < 3; i++) reel[i] = Random.Range(0, Symbols.Length); }

    int Bet => Bets[betSel];
    bool Spinning => stopped < 3;

    public void DebugSpin() => Spin();

    public void Update(float dt)
    {
        t += dt; msgTime -= dt; lever = Mathf.Max(0, lever - dt * 3);
        Game.I.Music.Play(Song.Casino, 0.9f, true);
        for (int i = stopped; i < 3; i++) reel[i] = Mathf.Repeat(reel[i] + dt * (14 + i * 3), Symbols.Length);
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Q)) { if (!Spinning) onDone(); return; }
        if (!Spinning)
        {
            if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow)) { betSel = (betSel + Bets.Length - 1) % Bets.Length; Game.I.Sfx.Play(Game.I.Sfx.blip); }
            if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)) { betSel = (betSel + 1) % Bets.Length; Game.I.Sfx.Play(Game.I.Sfx.blip); }
        }
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Game.I.Clicked)
        {
            if (Spinning) StopNext(); else Spin();
        }
    }

    void Spin()
    {
        if (Game.I.TaxiCash < Bet) { Say("CAIXINHA VAZIA! VAI FAZER CORRIDA DE TAXI.", Pal.Red); Game.I.Sfx.Play(Game.I.Sfx.miss); return; }
        Game.I.AddTaxiCash(-Bet);
        stopped = 0; lever = 1; lastWin = 0;
        Game.I.Sfx.Play(Game.I.Sfx.power);
        Say("ESPACO: PARA CADA ROLO", Pal.Cyan);
    }

    /// <summary>Para o próximo rolo. A casa é generosa: às vezes o rolo "escorrega" para combinar.</summary>
    void StopNext()
    {
        int sym = Mathf.FloorToInt(reel[stopped]) % Symbols.Length;
        if (stopped > 0 && Random.value < 0.22f) sym = result[0];
        result[stopped] = sym;
        reel[stopped] = sym;
        stopped++;
        Game.I.Sfx.Play(Game.I.Sfx.clack);
        if (stopped == 3) Pay();
    }

    void Pay()
    {
        int win = 0;
        if (result[0] == result[1] && result[1] == result[2]) win = Bet * Pays[result[0]];
        else if (Count(0) == 2) win = Bet;
        lastWin = win;
        if (win > 0)
        {
            Game.I.AddTaxiCash(win);
            if (win >= Bet * 20) Game.I.CompleteQuest("jackpot");
            Say(win >= Bet * 20 ? "JACKPOT! +R$ " + win : "GANHOU R$ " + win + "!", Pal.Gold);
            Game.I.Sfx.Play(Game.I.Sfx.win);
        }
        else { Say("NAO FOI DESSA VEZ. A CASA AGRADECE.", Pal.Pink); Game.I.Sfx.Play(Game.I.Sfx.miss, 0.6f); }
    }

    int Count(int sym) { int n = 0; foreach (var r in result) if (r == sym) n++; return n; }

    void Say(string s, Color32 col) { msg = s; msgColor = col; msgTime = 3f; }

    public void Draw(PixelCanvas c)
    {
        VegasArt.CasinoRoom(c, t);
        VegasArt.Sign(c, "CACA-NIQUEL DO PASTEL", 160, 30, VegasArt.NeonPink, t, 1);
        // gabinete
        c.Box(70, 44, 180, 100, new Color32(140, 20, 50, 255), Pal.Gold);
        for (int k = 0; k < 12; k++) c.Circle(76 + k * 15, 48, 1.5f, (int)(t * 6 + k) % 2 == 0 ? VegasArt.NeonGold : Pal.White);
        for (int i = 0; i < 3; i++) DrawReel(c, 84 + i * 52, 58, reel[i], i < stopped);
        // alavanca
        int ly = 60 + (int)(lever * 30);
        c.Rect(254, 60, 3, 50, Pal.Gray); c.Circle(255, ly, 4, Pal.Red);
        // tabela de prêmios
        c.Box(4, 44, 62, 100, Pal.A(Pal.Black, 210), VegasArt.NeonCyan);
        c.Text("PAGA x", 10, 48, VegasArt.NeonCyan);
        for (int i = 0; i < Symbols.Length; i++)
        {
            Icon(c, i, 10, 60 + i * 13);
            c.Text("x" + Pays[i], 30, 61 + i * 13, Pal.White);
        }
        c.Text("2 PASTEIS", 6, 136, Pal.Gray);
        // aposta e caixinha
        c.Box(266, 44, 50, 100, Pal.A(Pal.Black, 210), VegasArt.NeonPink);
        c.Text("APOSTA", 270, 50, VegasArt.NeonPink);
        c.TextCenter("R$ " + Bet, 291, 62, Pal.Gold, 1, true);
        c.Text("< A  D >", 270, 74, Pal.Gray);
        c.Text("CAIXA", 270, 94, Pal.White);
        c.TextCenter("R$ " + Game.I.TaxiCash, 291, 106, Pal.Lime, 1, true);
        if (lastWin > 0) c.TextCenter("+" + lastWin, 291, 124, Pal.Gold, 1, true);
        c.TextCenter(msgTime > 0 ? msg : "ESPACO: GIRAR   A/D: APOSTA   ESC: SAIR", 160, 152, msgTime > 0 ? msgColor : Pal.White, 1, true);
        c.TextCenter("JOGUE COM MODERACAO. E SO DINHEIRO DE MENTIRA.", 160, 166, Pal.Gray, 1, true);
    }

    void DrawReel(PixelCanvas c, int x, int y, float pos, bool stoppedReel)
    {
        c.Rect(x, y, 44, 70, Pal.White);
        c.Frame(x - 1, y - 1, 46, 72, Pal.Black);
        float frac = pos - Mathf.Floor(pos);
        for (int k = -1; k <= 1; k++)
        {
            int sym = (int)Mathf.Repeat(Mathf.Floor(pos) + k, Symbols.Length);
            int sy = y + 25 + Mathf.RoundToInt((k - (stoppedReel ? 0 : frac)) * 24);
            if (sy < y - 6 || sy > y + 64) continue;
            Icon(c, sym, x + 12, sy, 2);
        }
        c.Rect(x, y + 33, 44, 1, Pal.A(Pal.Red, 120));
        c.Rect(x, y, 44, 6, Pal.A(Pal.Black, 60)); c.Rect(x, y + 64, 44, 6, Pal.A(Pal.Black, 60));
    }

    /// <summary>Símbolos desenhados em pixel (escala 1 = 16x10).</summary>
    static void Icon(PixelCanvas c, int sym, int x, int y, int s = 1)
    {
        void R(int rx, int ry, int w, int h, Color32 col) => c.Rect(x + rx * s, y + ry * s, w * s, h * s, col);
        switch (sym)
        {
            case 0: R(1, 3, 14, 6, new Color32(236, 176, 70, 255)); R(2, 2, 12, 2, new Color32(250, 210, 120, 255)); for (int k = 0; k < 6; k++) R(2 + k * 2, 8, 1, 1, new Color32(170, 100, 40, 255)); break;
            case 1: R(1, 4, 14, 5, Pal.Taxi); R(4, 1, 8, 4, Pal.Taxi); R(5, 2, 3, 2, Pal.Cyan); R(9, 2, 2, 2, Pal.Cyan); R(3, 9, 3, 1, Pal.Black); R(10, 9, 3, 1, Pal.Black); break;
            case 2: R(4, 0, 8, 10, Pal.Black); R(3, 1, 10, 8, Pal.Black); R(6, 3, 4, 4, Pal.White); R(7, 4, 2, 2, Pal.Black); break;
            case 3: R(7, 0, 2, 10, Pal.Gold); R(3, 3, 10, 3, Pal.Gold); R(5, 6, 2, 3, Pal.Gold); R(9, 6, 2, 3, Pal.Gold); break;
            case 4: R(3, 0, 10, 2, Pal.Red); R(10, 2, 3, 2, Pal.Red); R(8, 4, 3, 2, Pal.Red); R(6, 6, 3, 4, Pal.Red); break;
            case 5: R(1, 4, 14, 4, Pal.Red); R(4, 2, 8, 3, Pal.Red); R(5, 2, 3, 2, new Color32(60, 80, 110, 255)); R(3, 8, 3, 2, Pal.Black); R(10, 8, 3, 2, Pal.Black); break;
        }
    }
}
