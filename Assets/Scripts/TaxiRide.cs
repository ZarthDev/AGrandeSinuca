using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Turno de táxi: três faixas, trânsito vindo, passageiros acenando na calçada.
/// Passe devagar na faixa de cima perto de quem acena para embarcar; o taxímetro
/// roda até o destino. Bateu, perde gorjeta. O que sobra vai para a caixinha.
/// </summary>
public class TaxiRide : IScreen, IPausable
{
    const float ShiftLength = 60f;
    const int TaxiX = 50;
    static readonly int[] LaneY = { 112, 136, 160 };

    class Car { public float x; public int lane, kind; public float speed; }
    class Fare { public float x; public Face face; }

    readonly System.Action onDone;
    readonly List<Car> cars = new List<Car>();
    readonly List<Fare> waiting = new List<Fare>();
    static readonly Face[] Passengers = { Cast.Bebela, Cast.Nene, Cast.Tucao, Cast.Lineuzinho, Cast.Beicola, Cast.Caco, Cast.Raimundo };

    int lane = 1;
    float laneY = 136;
    float speed = 90, scroll, t, timeLeft = ShiftLength, spawnCar = 1f, spawnFare = 2f;
    float invuln, shake;
    Face passenger;
    float rideLeft, meter;
    int earned, hits, rides;
    bool finished;
    string msg; float msgTime;

    // missão Acapulco: um passageiro só, distância longa, poucas batidas permitidas
    const float AcapulcoDistance = 9000f;
    const int AcapulcoMaxHits = 5;
    static readonly string[] MadrugaLines =
    {
        "MADRUGA: SO MAIS UM POUQUINHO, TAXISTA!",
        "MADRUGA: ISSO E QUE E VIDA. VENTO NA CARA!",
        "MADRUGA: SE APARECER COBRADOR, ACELERA!",
        "MADRUGA: OLHA O BURACO! OLHA O BURACO!",
        "MADRUGA: JA DA PRA SENTIR O CHEIRO DO MAR?",
    };
    readonly System.Action<bool> onMission;
    bool missionOk;
    float lineTimer = 4f;

    bool Mission => onMission != null;

    public TaxiRide(System.Action onDone)
    {
        this.onDone = onDone;
        Game.I.Music.SetMood(0.6f, true);
    }

    /// <summary>Corrida especial até Acapulco com o Seu Madruga. onMission recebe se ele chegou.</summary>
    public TaxiRide(System.Action<bool> onMission)
    {
        this.onMission = onMission;
        passenger = Cast.Madruga;
        rideLeft = AcapulcoDistance;
        timeLeft = 80f;
        Game.I.Music.SetMood(0.6f, true);
    }

    public void DebugArrive() { rideLeft = 1; }

    public void Update(float dt)
    {
        t += dt; msgTime -= dt; invuln -= dt; shake = Mathf.Max(0, shake - dt * 8);
        if (finished)
        {
            if (t > 1f && (Game.I.Clicked || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.E)))
                if (Mission) onMission(missionOk); else onDone();
            return;
        }

        timeLeft -= dt;
        if (timeLeft <= 0 || Input.GetKeyDown(KeyCode.Q)) { EndShift(); return; }

        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) lane = Mathf.Max(0, lane - 1);
        if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow)) lane = Mathf.Min(2, lane + 1);
        float target = 90;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) target = 170;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) target = 30;
        speed = Mathf.MoveTowards(speed, target, dt * 120);
        laneY = Mathf.MoveTowards(laneY, LaneY[lane], dt * 140);
        scroll += speed * dt;

        // trânsito
        spawnCar -= dt;
        if (spawnCar <= 0)
        {
            spawnCar = Random.Range(0.7f, 1.6f) * (90f / Mathf.Max(speed, 40));
            int kind = Random.Range(0, 4);
            cars.Add(new Car { x = 340, lane = Random.Range(0, 3), kind = kind, speed = kind == 3 ? 0 : Random.Range(20, 60) });
        }
        for (int i = cars.Count - 1; i >= 0; i--)
        {
            var car = cars[i];
            car.x -= (speed - car.speed) * dt;
            if (car.x < -80) { cars.RemoveAt(i); continue; }
            if (invuln <= 0 && Mathf.Abs(LaneY[car.lane] - laneY) < 10 && car.x < TaxiX + 42 && car.x + CarLength(car.kind) > TaxiX + 2)
                Crash(car);
        }

        // passageiros acenando
        spawnFare -= dt;
        if (!Mission && spawnFare <= 0 && passenger == null && waiting.Count < 2)
        {
            spawnFare = Random.Range(2.5f, 5f);
            waiting.Add(new Fare { x = 340, face = Passengers[Random.Range(0, Passengers.Length)] });
        }
        for (int i = waiting.Count - 1; i >= 0; i--)
        {
            var f = waiting[i];
            f.x -= speed * dt;
            if (f.x < -20) { waiting.RemoveAt(i); continue; }
            if (passenger == null && lane == 0 && Mathf.Abs(f.x - (TaxiX + 22)) < 16 && speed < 60)
            {
                passenger = f.face;
                rideLeft = Random.Range(600, 1100);
                meter = 5; // bandeirada
                waiting.RemoveAt(i);
                Say("EMBARCOU: " + passenger.name.ToUpperInvariant(), Pal.Lime);
                Game.I.Sfx.Play(Game.I.Sfx.power);
            }
        }

        if (Mission)
        {
            rideLeft -= speed * dt;
            lineTimer -= dt;
            if (lineTimer <= 0) { lineTimer = Random.Range(5f, 8f); Say(MadrugaLines[Random.Range(0, MadrugaLines.Length)], Pal.Cyan); }
            if (rideLeft <= 0) { missionOk = true; finished = true; t = 0; Game.I.Sfx.Play(Game.I.Sfx.win); }
            return;
        }

        // taxímetro
        if (passenger != null)
        {
            meter += speed * dt * 0.02f;
            rideLeft -= speed * dt;
            if (rideLeft <= 0)
            {
                int tip = Mathf.Max(0, 8 - hits * 3);
                int pay = Mathf.RoundToInt(meter) + tip;
                earned += pay;
                Game.I.AddTaxiCash(pay); // corrida paga já vai para a caixinha
                rides++;
                Say("CORRIDA PAGA: R$ " + pay + (tip > 0 ? " (GORJETA " + tip + ")" : ""), Pal.Gold);
                Game.I.Sfx.Play(Game.I.Sfx.win, 0.6f);
                passenger = null;
                hits = 0;
            }
        }
    }

    static int CarLength(int kind) => kind == 1 ? 70 : kind == 3 ? 16 : 40;

    void Crash(Car car)
    {
        invuln = 1.2f; shake = 1f; hits++;
        speed = 20;
        if (Mission)
        {
            Say("MADRUGA: AI, MINHA COLUNA! (" + hits + "/" + AcapulcoMaxHits + ")", Pal.Red);
            Game.I.Sfx.Play(Game.I.Sfx.miss);
            if (hits >= AcapulcoMaxHits) { finished = true; t = 0; Game.I.Sfx.Play(Game.I.Sfx.lose); }
            return;
        }
        int loss = Mathf.Min(passenger != null ? 5 : 3, Game.I.TaxiCash);
        earned -= loss;
        Game.I.AddTaxiCash(-loss);
        Say(car.kind == 3 ? "BURACO! -R$ " + loss : "BATEU! -R$ " + loss, Pal.Red);
        Game.I.Sfx.Play(Game.I.Sfx.miss);
    }

    void EndShift()
    {
        finished = true; t = 0;
        if (Mission) { Game.I.Sfx.Play(Game.I.Sfx.lose); return; }
        if (passenger != null)
        {
            int partial = Mathf.RoundToInt(meter);
            earned += partial;
            Game.I.AddTaxiCash(partial); // passageiro desce no meio do caminho e paga o que deu
        }
        Game.I.Sfx.Play(Game.I.Sfx.win);
    }

    void Say(string s, Color32 c) { msg = s; msgTime = 2f; msgColor = c; }
    Color32 msgColor;

    public void Draw(PixelCanvas c)
    {
        Art.Street(c, scroll * 0.5f, t, false);
        c.ShiftUp(48);
        // calçada de cima, rua com três faixas, calçada de baixo
        c.Rect(0, 94, 320, 8, new Color32(196, 186, 170, 255));
        for (int x = -(int)(scroll % 16); x < 320; x += 16) c.Rect(x, 94, 1, 8, new Color32(160, 150, 136, 255));
        c.Rect(0, 102, 320, 70, new Color32(64, 62, 72, 255));
        for (int k = 0; k < 2; k++)
            for (int x = -(int)(scroll % 32); x < 320; x += 32) c.Rect(x, 124 + k * 24, 16, 2, Pal.White);
        c.Rect(0, 172, 320, 8, new Color32(196, 186, 170, 255));

        foreach (var f in waiting)
        {
            int fx = (int)f.x, fy = 80;
            bool wave = ((int)(t * 6)) % 2 == 0;
            c.Rect(fx - 3, fy + 6, 7, 8, f.face.shirt); c.Rect(fx - 2, fy, 5, 6, f.face.skin); c.Rect(fx - 2, fy, 5, 2, f.face.hair);
            c.Rect(fx + 4, fy + (wave ? -2 : 1), 2, 5, f.face.skin);
            c.Rect(fx - 2, fy + 14, 2, 4, Pal.Navy); c.Rect(fx + 1, fy + 14, 2, 4, Pal.Navy);
            if (passenger == null) c.Text("!", fx - 1, fy - 9, Pal.Yellow, 1, true);
        }

        foreach (var car in cars) DrawCar(c, car);

        int sx = shake > 0 ? Mathf.RoundToInt(Mathf.Sin(t * 60) * 2 * shake) : 0;
        if (invuln <= 0 || ((int)(t * 12)) % 2 == 0) Art.Taxi(c, TaxiX + sx, (int)laneY - 14, t * speed / 90f);

        if (Mission) { DrawMissionHud(c); return; }

        // HUD
        c.Rect(0, 0, 320, 16, Pal.A(Pal.Black, 210));
        c.Text("TURNO DE TAXI", 4, 5, Pal.Yellow, 1, true);
        c.Text("TEMPO " + Mathf.CeilToInt(Mathf.Max(0, timeLeft)), 80, 5, Pal.White, 1, true);
        c.Text("TURNO R$ " + earned, 134, 5, Pal.Lime, 1, true);
        c.Text("CAIXINHA R$ " + Game.I.TaxiCash, 220, 5, Pal.Gold, 1, true);
        // taxímetro
        c.Box(4, 20, 92, 22, Pal.Black, passenger != null ? Pal.Red : Pal.DarkGray);
        c.Text(passenger != null ? "LIVRE: NAO" : "LIVRE", 8, 23, passenger != null ? Pal.Red : Pal.Lime);
        c.Text("R$ " + (passenger != null ? meter.ToString("0.00") : "0,00"), 8, 32, Pal.Red);
        if (passenger != null) Art.Portrait(c, passenger, 100, 18, 1, ((int)(t * 4)) % 3 == 0);

        if (passenger == null && !finished) c.TextCenter("PASSE DEVAGAR NA FAIXA DE CIMA PERTO DE QUEM ACENA", 160, 172, Pal.Black, 1, false);
        if (msgTime > 0) c.TextCenter(msg, 160, 48, msgColor, 2);
        if (t < 4 && !finished) c.TextCenter("W/S: FAIXA   A/D: FREIA/ACELERA   Q: ENCERRAR TURNO", 160, 60, Pal.White, 1);
        if (!finished) c.Text("Q: ENCERRAR", 270, 22, Pal.A(Pal.White, 200), 1, true);

        if (finished)
        {
            c.Darken(0, 0, 320, 180, 150);
            c.Box(70, 50, 180, 74, Pal.Navy, Pal.Gold);
            c.TextCenter("FIM DO TURNO", 160, 58, Pal.Gold, 2);
            c.TextCenter("CORRIDAS: " + rides, 160, 78, Pal.White, 1);
            c.TextCenter("GANHOU R$ " + earned, 160, 88, Pal.Lime, 1);
            c.TextCenter("CAIXINHA: R$ " + Game.I.TaxiCash, 160, 98, Pal.Gold, 1);
            if (t > 1f && ((int)(t * 2)) % 2 == 0) c.TextCenter("CLIQUE PARA VOLTAR AO BAIRRO", 160, 112, Pal.White, 1);
        }
    }

    void DrawMissionHud(PixelCanvas c)
    {
        float progress = 1f - Mathf.Clamp01(rideLeft / AcapulcoDistance);
        c.Rect(0, 0, 320, 16, Pal.A(Pal.Black, 210));
        c.Text("RUMO A ACAPULCO", 4, 5, Pal.Yellow, 1, true);
        c.Text("TEMPO " + Mathf.CeilToInt(Mathf.Max(0, timeLeft)), 90, 5, Pal.White, 1, true);
        c.Text("BATIDAS " + hits + "/" + AcapulcoMaxHits, 150, 5, hits >= 3 ? Pal.Red : Pal.White, 1, true);
        c.Box(4, 20, 200, 10, Pal.Black, Pal.DarkGray);
        c.Rect(6, 22, (int)(196 * progress), 6, Pal.Cyan);
        c.Text("ACAPULCO", 210, 22, Pal.Cyan, 1, true);
        Art.Portrait(c, Cast.Madruga, 270, 18, 1, msgTime > 0 && (int)(t * 8) % 2 == 0);
        if (msgTime > 0) c.TextCenter(msg, 160, 40, msgColor, 1, true);
        if (t < 4 && !finished) c.TextCenter("W/S: FAIXA   A/D: FREIA/ACELERA   NAO BATA O TAXI!", 160, 52, Pal.White, 1);
        if (!finished) return;

        c.Darken(0, 0, 320, 180, 120);
        if (missionOk)
        {
            DrawBeach(c);
            c.Box(60, 34, 200, 46, Pal.Navy, Pal.Gold);
            c.TextCenter("ACAPULCO!", 160, 40, Pal.Gold, 2);
            c.TextCenter("O SEU MADRUGA CHEGOU AO PARAISO", 160, 58, Pal.White);
            c.TextCenter("(SEM PAGAR A CORRIDA, CLARO)", 160, 67, Pal.Gray);
        }
        else
        {
            c.Box(60, 50, 200, 50, Pal.Navy, Pal.Red);
            c.TextCenter("MADRUGA DESISTIU", 160, 58, Pal.Red, 2);
            c.TextCenter(hits >= AcapulcoMaxHits ? "BATIDA DEMAIS. ELE DESCEU NO MEIO DO CAMINHO." : "DEMOROU DEMAIS. ELE FOI DE ONIBUS.", 160, 78, Pal.White);
        }
        if (t > 1f && ((int)(t * 2)) % 2 == 0) c.TextCenter("CLIQUE PARA CONTINUAR", 160, 166, Pal.White, 1);
    }

    /// <summary>Praia de Acapulco ao pôr do sol: mar, areia, coqueiro e o Madruga de rede.</summary>
    void DrawBeach(PixelCanvas c)
    {
        c.VGradient(0, 0, 320, 110, new Color32(250, 140, 90, 255), new Color32(250, 210, 120, 255));
        c.Circle(240, 96, 18, new Color32(255, 230, 150, 255));
        c.Rect(0, 100, 320, 40, new Color32(40, 130, 190, 255));
        for (int k = 0; k < 12; k++) c.Rect((int)Mathf.Repeat(k * 37 + t * 12, 330) - 10, 108 + (k % 4) * 8, 14, 1, Pal.A(Pal.White, 160));
        c.Rect(0, 140, 320, 40, new Color32(236, 210, 150, 255));
        c.Rect(48, 96, 5, 50, Pal.WoodDark);
        for (int k = 0; k < 5; k++) c.Line(50, 96, 50 + Mathf.Cos(k * 1.3f) * 26, 100 + Mathf.Sin(k * 1.3f) * 8 + 4, new Color32(40, 140, 60, 255));
        c.Line(53, 132, 110, 134, Pal.Cream); c.Line(53, 136, 110, 134, Pal.Cream);
        Art.Portrait(c, Cast.Madruga, 132, 104, 2, (int)(t * 3) % 2 == 0);
    }

    void DrawCar(PixelCanvas c, Car car)
    {
        int x = (int)car.x, y = LaneY[car.lane];
        switch (car.kind)
        {
            case 0: // carro popular
            case 2:
                var body = car.kind == 0 ? new Color32(70, 110, 200, 255) : new Color32(200, 60, 60, 255);
                c.Rect(x + 2, y + 4, 38, 2, Pal.A(Pal.Black, 80));
                c.Rect(x, y - 6, 40, 10, body); c.Rect(x + 8, y - 12, 22, 7, body); c.Rect(x + 10, y - 11, 8, 5, Pal.Cyan); c.Rect(x + 20, y - 11, 8, 5, Pal.Cyan);
                c.Circle(x + 9, y + 4, 3.5f, Pal.Black); c.Circle(x + 31, y + 4, 3.5f, Pal.Black);
                c.Rect(x, y - 3, 2, 2, Pal.White);
                break;
            case 1: // ônibus
                c.Rect(x, y - 18, 70, 22, new Color32(230, 230, 220, 255)); c.Rect(x, y - 4, 70, 6, new Color32(60, 140, 90, 255));
                for (int k = 0; k < 6; k++) c.Rect(x + 4 + k * 11, y - 15, 8, 7, Pal.Cyan);
                c.Rect(x + 2, y - 22, 26, 4, Pal.Black); c.Text("CENTRAL", x + 3, y - 22, Pal.Orange);
                c.Circle(x + 12, y + 4, 4, Pal.Black); c.Circle(x + 56, y + 4, 4, Pal.Black);
                break;
            default: // buraco
                c.Rect(x, y - 2, 16, 6, new Color32(30, 28, 34, 255)); c.Rect(x + 2, y - 3, 12, 1, new Color32(40, 38, 44, 255));
                c.Rect(x + 3, y - 1, 4, 1, new Color32(70, 90, 130, 255));
                break;
        }
    }
}
