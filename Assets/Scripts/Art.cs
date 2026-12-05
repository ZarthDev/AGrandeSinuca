using UnityEngine;

public enum HairStyle { Slick, Bald, Bun, Curly, Cap, Short, Spiky, Swept, Long }

/// <summary>Descrição de um retrato 16x20 desenhado proceduralmente.</summary>
public class Face
{
    public string name;
    public string id; // nome do arquivo da foto em StreamingAssets/Retratos
    public Color32 skin = Pal.Skin, hair = Pal.Black, shirt = Pal.Blue, accent = Pal.Gold;
    public HairStyle style = HairStyle.Short;
    public bool mustache, glasses, bigLips, chain, doubleChin, earrings, blush, apron;
    public bool handmade;
    public Color32? pants; // calça própria (senão é escolhida pela cor da camisa) // cores escolhidas à mão a partir da pesquisa: a foto não sobrescreve
}

public static class Cast
{
    public static readonly Face Acostinho = new Face { id = "acostinho", name = "Acostinho", handmade = true, skin = new Color32(232, 168, 124, 255), hair = new Color32(150, 104, 66, 255), style = HairStyle.Slick, shirt = new Color32(120, 62, 30, 255) };
    public static readonly Face Bebela = new Face { id = "bebela", name = "Bebela", handmade = true, skin = new Color32(244, 200, 170, 255), hair = new Color32(250, 214, 110, 255), style = HairStyle.Curly, earrings = true, blush = true, shirt = new Color32(236, 90, 150, 255) };
    public static readonly Face Nene = new Face { id = "nene", name = "Dona Nene", handmade = true, skin = new Color32(236, 190, 156, 255), hair = new Color32(110, 66, 44, 255), style = HairStyle.Short, earrings = true, shirt = new Color32(120, 170, 220, 255) };
    public static readonly Face Beicola = new Face { pants = new Color32(200, 180, 140, 255), id = "beicola", name = "Beicola", handmade = true, skin = new Color32(232, 176, 136, 255), hair = new Color32(34, 28, 26, 255), style = HairStyle.Short, glasses = true, shirt = new Color32(200, 180, 140, 255) };
    public static readonly Face Tucao = new Face { id = "tucao", name = "Tucao", handmade = true, skin = new Color32(226, 170, 128, 255), hair = new Color32(40, 30, 24, 255), style = HairStyle.Curly, shirt = new Color32(60, 60, 70, 255) };
    public static readonly Face Lineuzinho = new Face { id = "lineuzinho", name = "Lineuzinho", handmade = true, skin = new Color32(234, 186, 150, 255), hair = new Color32(120, 110, 100, 255), style = HairStyle.Short, glasses = true, mustache = true, shirt = new Color32(214, 222, 236, 255), accent = Pal.Navy };
    public static readonly Face Caco = new Face { id = "caco", name = "Caco Antibes", handmade = true, skin = new Color32(236, 190, 154, 255), hair = new Color32(150, 110, 70, 255), style = HairStyle.Slick, shirt = new Color32(40, 44, 60, 255), accent = Pal.Red };
    public static readonly Face Raimundo = new Face { id = "raimundo", name = "Professor Raimundo", handmade = true, skin = new Color32(226, 172, 132, 255), hair = new Color32(236, 236, 230, 255), style = HairStyle.Bald, mustache = true, shirt = new Color32(110, 90, 70, 255) };
    // vizinhança original do jogo (sem foto: retrato desenhado)
    public static readonly Face Marta = new Face { id = "marta", name = "Dona Marta", skin = new Color32(214, 160, 126, 255), hair = new Color32(150, 60, 50, 255), style = HairStyle.Bun, earrings = true, glasses = true, shirt = new Color32(190, 90, 150, 255) };
    public static readonly Face Picole = new Face { id = "picole", name = "Ze do Picole", skin = new Color32(170, 112, 76, 255), hair = new Color32(30, 24, 20, 255), style = HairStyle.Cap, accent = Pal.White, mustache = true, apron = true, shirt = new Color32(240, 240, 240, 255) };
    public static readonly Face Padre = new Face { id = "padre", name = "Padre Severino", hair = new Color32(160, 156, 150, 255), style = HairStyle.Bald, glasses = true, shirt = new Color32(24, 24, 30, 255) };
    public static readonly Face Pedrinho = new Face { id = "pedrinho", name = "Pedrinho", skin = new Color32(140, 90, 60, 255), hair = new Color32(20, 16, 14, 255), style = HairStyle.Short, shirt = new Color32(250, 210, 40, 255) };
    public static readonly Face Carteiro = new Face { id = "carteiro", name = "Carteiro Cicero", skin = new Color32(190, 130, 90, 255), hair = new Color32(40, 30, 24, 255), style = HairStyle.Cap, accent = new Color32(40, 80, 160, 255), mustache = true, shirt = new Color32(250, 214, 60, 255) };
    // participações especiais das missões secundárias
    public static readonly Face Madruga = new Face { id = "madruga", name = "Seu Madruga", handmade = true, skin = new Color32(222, 172, 130, 255), hair = new Color32(40, 30, 26, 255), style = HairStyle.Cap, accent = new Color32(70, 110, 170, 255), mustache = true, shirt = new Color32(60, 80, 120, 255) };
    public static readonly Face Mordecai = new Face { id = "mordecai", name = "Mordecai", handmade = true, skin = new Color32(70, 130, 220, 255), hair = new Color32(40, 90, 190, 255), style = HairStyle.Short, shirt = new Color32(70, 130, 220, 255) };
    public static readonly Face Rigby = new Face { id = "rigby", name = "Rigby", handmade = true, skin = new Color32(150, 108, 70, 255), hair = new Color32(90, 62, 40, 255), style = HairStyle.Short, shirt = new Color32(150, 108, 70, 255) };
    // segundo mundo: Copacabana
    public static readonly Face Kratos = new Face { id = "kratos", name = "Kratos", handmade = true, skin = new Color32(222, 222, 214, 255), hair = new Color32(30, 26, 24, 255), style = HairStyle.Bald, shirt = new Color32(222, 222, 214, 255) };
    public static readonly Face Kurt = new Face { id = "kurt", name = "Kurt Cobain Paulista", handmade = true, skin = new Color32(238, 200, 170, 255), hair = new Color32(236, 204, 110, 255), style = HairStyle.Long, shirt = new Color32(70, 110, 70, 255) };
    public static readonly Face Chorao = new Face { id = "chorao", name = "Chorao", handmade = true, skin = new Color32(226, 176, 136, 255), hair = new Color32(40, 30, 24, 255), style = HairStyle.Cap, accent = new Color32(26, 26, 30, 255), shirt = new Color32(240, 240, 240, 255) };
    public static readonly Face Baianinho = new Face { id = "baianinho", name = "Baianinho de Maua", handmade = true, skin = new Color32(176, 120, 84, 255), hair = new Color32(30, 24, 20, 255), style = HairStyle.Cap, accent = new Color32(30, 40, 80, 255), mustache = true, shirt = new Color32(36, 40, 44, 255) };
    // rivais do campeonato estadual
    public static readonly Face AnaMaria = new Face { id = "anamaria", name = "Ana Maria Braga", handmade = true, skin = new Color32(240, 196, 166, 255), hair = new Color32(250, 244, 220, 255), style = HairStyle.Spiky, earrings = true, shirt = new Color32(60, 90, 150, 255) };
    public static readonly Face Renato = new Face { id = "renato", name = "Renato Gaucho", handmade = true, skin = new Color32(214, 150, 104, 255), hair = new Color32(206, 206, 206, 255), style = HairStyle.Swept, shirt = new Color32(30, 40, 70, 255) };
    public static readonly Face Saltitao = new Face { id = "saltitao", name = "Saltitao Colorado", handmade = true, skin = new Color32(200, 196, 190, 255), hair = new Color32(246, 244, 236, 255), style = HairStyle.Long, shirt = new Color32(220, 30, 40, 255) };
    public static readonly Face Mion = new Face { id = "mion", name = "Marcos Mion", handmade = true, skin = new Color32(226, 180, 146, 255), hair = new Color32(56, 50, 48, 255), style = HairStyle.Curly, shirt = new Color32(24, 24, 28, 255) };
    // terceiro mundo: Las Vegas
    public static readonly Face Vader = new Face { pants = new Color32(20, 20, 24, 255), id = "vader", name = "Darth Vader", handmade = true, skin = new Color32(30, 30, 36, 255), hair = new Color32(20, 20, 24, 255), style = HairStyle.Bald, shirt = new Color32(26, 26, 30, 255) };
    public static readonly Face Rey = new Face { pants = new Color32(80, 52, 36, 255), id = "rey", name = "Doctor Rey", handmade = true, skin = new Color32(214, 150, 100, 255), hair = new Color32(46, 30, 22, 255), style = HairStyle.Swept, shirt = new Color32(80, 52, 36, 255) };
    public static readonly Face Coringa = new Face { pants = new Color32(110, 50, 130, 255), id = "coringa", name = "Coringa", handmade = true, skin = new Color32(236, 236, 226, 255), hair = new Color32(120, 150, 60, 255), style = HairStyle.Curly, shirt = new Color32(110, 50, 130, 255) };
    public static readonly Face Batman = new Face { pants = new Color32(40, 40, 46, 255), id = "batman", name = "Batman", handmade = true, skin = new Color32(222, 176, 140, 255), hair = new Color32(40, 40, 46, 255), style = HairStyle.Bald, shirt = new Color32(46, 46, 52, 255) };
    public static readonly Face Sabotage = new Face { pants = new Color32(40, 50, 90, 255), id = "sabotage", name = "Sabotage", handmade = true, skin = new Color32(110, 70, 46, 255), hair = new Color32(30, 22, 18, 255), style = HairStyle.Spiky, mustache = true, shirt = new Color32(236, 228, 206, 255) };
    public static readonly Face Flash = new Face { pants = new Color32(190, 24, 34, 255), id = "flash", name = "Flash", handmade = true, skin = new Color32(236, 190, 156, 255), hair = new Color32(180, 20, 30, 255), style = HairStyle.Bald, shirt = new Color32(190, 24, 34, 255) };
    public static readonly Face Superman = new Face { pants = new Color32(30, 50, 120, 255), id = "superman", name = "Superman", handmade = true, skin = new Color32(236, 196, 166, 255), hair = new Color32(20, 20, 30, 255), style = HairStyle.Slick, shirt = new Color32(30, 50, 120, 255) };
    // quinto mundo: Asilo Arkham
    public static readonly Face Pinguim = new Face { pants = new Color32(24, 24, 30, 255), id = "pinguim", name = "Pinguim", handmade = true, skin = new Color32(224, 184, 156, 255), hair = new Color32(40, 34, 30, 255), style = HairStyle.Bald, shirt = new Color32(24, 24, 30, 255) };
    public static readonly Face Ras = new Face { pants = new Color32(30, 60, 50, 255), id = "ras", name = "Ra's al Ghul", handmade = true, skin = new Color32(196, 150, 110, 255), hair = new Color32(70, 60, 56, 255), style = HairStyle.Swept, mustache = true, shirt = new Color32(30, 70, 56, 255) };
    public static readonly Face Harley = new Face { pants = new Color32(200, 30, 50, 255), id = "harley", name = "Harley Quinn", handmade = true, skin = new Color32(246, 222, 206, 255), hair = new Color32(250, 236, 180, 255), style = HairStyle.Long, earrings = true, shirt = new Color32(240, 240, 240, 255) };
    public static readonly Face DuasCaras = new Face { pants = new Color32(40, 40, 50, 255), id = "duascaras", name = "Duas-Caras", handmade = true, skin = new Color32(226, 180, 150, 255), hair = new Color32(70, 56, 46, 255), style = HairStyle.Slick, shirt = new Color32(60, 60, 70, 255) };
    public static readonly Face Strange = new Face { pants = new Color32(60, 60, 66, 255), id = "strange", name = "Hugo Strange", handmade = true, skin = new Color32(220, 182, 150, 255), hair = new Color32(180, 180, 176, 255), style = HairStyle.Bald, glasses = true, mustache = true, shirt = new Color32(236, 236, 232, 255) };
    public static readonly Face Jason = new Face { pants = new Color32(40, 40, 46, 255), id = "jason", name = "Jason Todd", handmade = true, skin = new Color32(222, 180, 146, 255), hair = new Color32(30, 26, 24, 255), style = HairStyle.Short, shirt = new Color32(50, 50, 58, 255) };
    public static readonly Face Croc = new Face { pants = new Color32(70, 60, 44, 255), id = "croc", name = "Crocodilo", handmade = true, skin = new Color32(96, 120, 70, 255), hair = new Color32(70, 90, 50, 255), style = HairStyle.Bald, shirt = new Color32(96, 120, 70, 255) };
    public static readonly Face Catwoman = new Face { pants = new Color32(20, 20, 26, 255), id = "catwoman", name = "Mulher-Gato", handmade = true, skin = new Color32(236, 200, 176, 255), hair = new Color32(30, 26, 30, 255), style = HairStyle.Short, shirt = new Color32(22, 22, 28, 255) };
    public static readonly Face Paulao = new Face { id = "paulao", name = "Paulao da Kombi", skin = new Color32(150, 96, 64, 255), hair = new Color32(24, 18, 16, 255), style = HairStyle.Bald, mustache = true, chain = true, doubleChin = true, shirt = Pal.Purple };
}

public static class Art
{
    static void P(PixelCanvas c, int x, int y, int s, int gx, int gy, Color32 col) => c.Rect(x + gx * s, y + gy * s, s, s, col);
    static void PR(PixelCanvas c, int x, int y, int s, int gx, int gy, int gw, int gh, Color32 col) => c.Rect(x + gx * s, y + gy * s, gw * s, gh * s, col);

    /// <summary>Retrato 16x20 na escala s. talk alterna a boca, blink fecha os olhos.</summary>
    public static void Portrait(PixelCanvas c, Face f, int x, int y, int s, bool talk = false, bool blink = false, bool flip = false)
    {
        if (Photos.Has(f.id)) { Photos.Draw(c, f.id, x, y, s, talk, flip); return; }

        var shade = Color32.Lerp(f.skin, Pal.Black, 0.25f);
        var shirtDark = Color32.Lerp(f.shirt, Pal.Black, 0.3f);

        // corpo
        PR(c, x, y, s, 1, 15, 14, 5, f.shirt);
        PR(c, x, y, s, 2, 14, 12, 1, f.shirt);
        PR(c, x, y, s, 1, 18, 14, 2, shirtDark);
        if (f.apron) { PR(c, x, y, s, 4, 15, 8, 5, Pal.Cream); PR(c, x, y, s, 5, 17, 6, 1, Pal.Red); }
        // pescoço / decote aberto (estilo taxista malandro)
        PR(c, x, y, s, 7, 13, 2, 2, shade);
        if (f.chain) { PR(c, x, y, s, 6, 14, 4, 2, f.skin); PR(c, x, y, s, 6, 15, 4, 1, f.accent); P(c, x, y, s, 7, 16, f.skin); P(c, x, y, s, 8, 16, f.accent); }
        if (f.doubleChin) PR(c, x, y, s, 5, 12, 6, 2, shade);

        // cabeça
        PR(c, x, y, s, 5, 3, 6, 1, f.skin);
        PR(c, x, y, s, 4, 4, 8, 8, f.skin);
        PR(c, x, y, s, 5, 12, 6, 1, f.skin);
        P(c, x, y, s, 3, 7, f.skin); P(c, x, y, s, 12, 7, f.skin);
        P(c, x, y, s, 3, 8, shade); P(c, x, y, s, 12, 8, shade);
        PR(c, x, y, s, 11, 5, 1, 7, shade);

        // cabelo
        switch (f.style)
        {
            case HairStyle.Slick:
                PR(c, x, y, s, 4, 1, 8, 3, f.hair); PR(c, x, y, s, 3, 2, 2, 5, f.hair); PR(c, x, y, s, 11, 2, 2, 5, f.hair);
                PR(c, x, y, s, 5, 4, 3, 1, f.hair); P(c, x, y, s, 6, 1, Pal.Gray); P(c, x, y, s, 7, 1, Pal.Gray);
                break;
            case HairStyle.Bald:
                P(c, x, y, s, 6, 4, Color32.Lerp(f.skin, Pal.White, 0.4f));
                PR(c, x, y, s, 3, 5, 1, 3, f.hair); PR(c, x, y, s, 12, 5, 1, 3, f.hair);
                break;
            case HairStyle.Bun:
                PR(c, x, y, s, 6, 0, 4, 2, f.hair); PR(c, x, y, s, 4, 2, 8, 2, f.hair); PR(c, x, y, s, 3, 3, 2, 5, f.hair); PR(c, x, y, s, 11, 3, 2, 5, f.hair);
                break;
            case HairStyle.Curly:
                PR(c, x, y, s, 3, 0, 10, 4, f.hair); PR(c, x, y, s, 2, 2, 3, 12, f.hair); PR(c, x, y, s, 11, 2, 3, 12, f.hair);
                PR(c, x, y, s, 5, 4, 2, 1, f.hair); P(c, x, y, s, 9, 4, f.hair);
                P(c, x, y, s, 4, 1, Color32.Lerp(f.hair, Pal.White, 0.5f)); P(c, x, y, s, 12, 6, Color32.Lerp(f.hair, Pal.Black, 0.3f));
                break;
            case HairStyle.Cap:
                PR(c, x, y, s, 4, 1, 8, 3, f.accent); PR(c, x, y, s, 2, 4, 9, 1, Color32.Lerp(f.accent, Pal.Black, 0.3f));
                P(c, x, y, s, 7, 2, Pal.White); PR(c, x, y, s, 11, 4, 2, 3, f.hair);
                break;
            default:
                PR(c, x, y, s, 4, 2, 8, 2, f.hair); PR(c, x, y, s, 3, 3, 2, 4, f.hair); PR(c, x, y, s, 11, 3, 2, 4, f.hair);
                break;
        }

        // olhos e sobrancelhas
        PR(c, x, y, s, 5, 6, 2, 1, f.hair); PR(c, x, y, s, 9, 6, 2, 1, f.hair);
        if (blink) { PR(c, x, y, s, 5, 7, 2, 1, shade); PR(c, x, y, s, 9, 7, 2, 1, shade); }
        else
        {
            PR(c, x, y, s, 5, 7, 2, 1, Pal.White); PR(c, x, y, s, 9, 7, 2, 1, Pal.White);
            P(c, x, y, s, flip ? 5 : 6, 7, Pal.Black); P(c, x, y, s, flip ? 9 : 10, 7, Pal.Black);
        }
        if (f.glasses)
        {
            var g = Pal.Black;
            PR(c, x, y, s, 4, 6, 4, 1, g); PR(c, x, y, s, 8, 6, 4, 1, g);
            P(c, x, y, s, 4, 7, g); P(c, x, y, s, 7, 7, g); P(c, x, y, s, 8, 7, g); P(c, x, y, s, 11, 7, g);
            PR(c, x, y, s, 4, 8, 4, 1, g); PR(c, x, y, s, 8, 8, 4, 1, g);
        }
        // nariz
        PR(c, x, y, s, 7, 8, 1, 2, shade);
        if (f.blush) { P(c, x, y, s, 5, 9, Pal.Pink); P(c, x, y, s, 10, 9, Pal.Pink); }
        if (f.earrings) { P(c, x, y, s, 3, 9, Pal.Gold); P(c, x, y, s, 12, 9, Pal.Gold); }

        // boca
        var lip = f.bigLips ? new Color32(200, 80, 90, 255) : Pal.DarkRed;
        if (f.bigLips)
        {
            PR(c, x, y, s, 6, 10, 4, 1, lip);
            PR(c, x, y, s, 5, 11, 6, 1, talk ? Pal.Black : lip);
            PR(c, x, y, s, 6, 12, 4, 1, lip);
        }
        else if (talk) { PR(c, x, y, s, 6, 11, 3, 1, Pal.Black); P(c, x, y, s, 7, 12, Pal.DarkRed); }
        else PR(c, x, y, s, 6, 11, 3, 1, lip);
        if (f.mustache) { PR(c, x, y, s, 5, 10, 6, 1, f.hair); P(c, x, y, s, 4, 11, f.hair); P(c, x, y, s, 11, 11, f.hair); }
    }

    /// <summary>Táxi amarelo de 44x20 com o Acostinho ao volante.</summary>
    /// <summary>Quando ligado, o táxi do Acostinho é desenhado como o Batmóvel.</summary>
    public static bool Batmobile;

    public static void Taxi(PixelCanvas c, int x, int y, float t, bool faceLeft = false)
    {
        if (Batmobile) { BatCar(c, x, y, t, faceLeft); return; }
        int bob = ((int)(t * 12) % 2);
        y += bob;
        // sombra
        c.Rect(x + 2, y + 19 - bob, 40, 2, new Color32(0, 0, 0, 90));
        // carroceria
        c.Rect(x + 10, y + 2, 22, 7, Pal.Taxi);
        c.Rect(x + 1, y + 8, 42, 8, Pal.Taxi);
        c.Rect(x + 1, y + 15, 42, 1, Color32.Lerp(Pal.Taxi, Pal.Black, 0.35f));
        // faixa xadrez
        for (int i = 0; i < 20; i++) c.Rect(x + 2 + i * 2, y + 11 + (i % 2), 2, 1, Pal.Black);
        for (int i = 0; i < 20; i++) c.Rect(x + 2 + i * 2, y + 12 - (i % 2), 2, 1, Pal.White);
        // janelas
        c.Rect(x + 12, y + 3, 8, 5, Pal.Cyan); c.Rect(x + 22, y + 3, 8, 5, Pal.Cyan);
        // motorista
        int hx = faceLeft ? x + 14 : x + 24;
        c.Rect(hx, y + 4, 4, 4, Pal.Skin); c.Rect(hx, y + 3, 4, 2, Cast.Acostinho.hair); c.Rect(hx, y + 6, 4, 1, Cast.Acostinho.hair);
        // luminoso TAXI
        c.Rect(x + 16, y - 2, 10, 4, Pal.Red);
        c.Set(x + 18, y - 1, Pal.White); c.Set(x + 20, y - 1, Pal.White); c.Set(x + 22, y - 1, Pal.White);
        // faróis
        int front = faceLeft ? x + 1 : x + 41;
        int back = faceLeft ? x + 41 : x + 1;
        c.Rect(front, y + 9, 2, 2, Pal.White); c.Rect(back, y + 9, 2, 2, Pal.Red);
        // rodas
        for (int k = 0; k < 2; k++)
        {
            int wx = x + 10 + k * 22, wy = y + 16;
            c.Circle(wx, wy, 3.6f, Pal.Black);
            c.Circle(wx, wy, 1.5f, Pal.Gray);
            int spin = (int)(t * 20) % 4;
            c.Set(wx - 1 + (spin % 2) * 2 - 1, wy - 1 + (spin / 2) * 2 - 1, Pal.White);
        }
    }

    static uint Hash(int n)
    {
        uint h = (uint)n * 2654435761u;
        h ^= h >> 13; h *= 0x5bd1e995; h ^= h >> 15;
        return h;
    }

    static readonly string[] Signs = { "PASTEL", "BAR", "SALAO", "BOTECO", "PADARIA", "TAXI", "AÇOUGUE", "FARMACIA", "BICHO?" };
    static readonly Color32[] HouseColors =
    {
        new Color32(236,170,90,255), new Color32(120,190,170,255), new Color32(230,120,110,255), new Color32(170,150,220,255),
        new Color32(240,220,140,255), new Color32(140,200,110,255), new Color32(230,160,190,255), new Color32(180,180,170,255)
    };

    /// <summary>Rua do bairro ao entardecer com paralaxe. scroll em pixels.</summary>
    public static void Street(PixelCanvas c, float scroll, float t, bool night = false)
    {
        var skyTop = night ? new Color32(20, 18, 60, 255) : new Color32(70, 50, 140, 255);
        var skyBot = night ? new Color32(90, 40, 110, 255) : new Color32(250, 150, 80, 255);
        c.VGradient(0, 0, 320, 120, skyTop, skyBot, 10);
        // sol / lua
        if (night) { c.Circle(270, 26, 10, Pal.Cream); c.Circle(274, 23, 9, skyTop); }
        else { c.Circle(250, 92, 22, new Color32(255, 210, 90, 255)); c.Rect(220, 80, 60, 1, skyBot); c.Rect(220, 86, 60, 2, skyBot); }
        // estrelas
        if (night) for (int i = 0; i < 40; i++) { uint h = Hash(i + 99); if ((h >> 8) % 7 != (uint)(t * 3) % 7) c.Set((int)(h % 320), (int)((h >> 9) % 70), Pal.White); }

        // morro ao fundo com casinhas acesas
        float s1 = scroll * 0.2f;
        for (int x = 0; x < 320; x++)
        {
            float wx = x + s1;
            int hgt = 40 + (int)(Mathf.Sin(wx * 0.02f) * 14 + Mathf.Sin(wx * 0.053f) * 6);
            c.Rect(x, 120 - hgt, 1, hgt, night ? new Color32(30, 26, 60, 255) : new Color32(110, 60, 110, 255));
        }
        for (int i = -2; i < 60; i++)
        {
            int baseX = i * 7 - (int)(s1 % 7);
            uint h = Hash(i + (int)(s1 / 7));
            int wx = baseX, wy = 86 + (int)(h % 26);
            if (h % 3 == 0) continue;
            c.Rect(wx, wy, 5, 4, night ? new Color32(60, 50, 90, 255) : new Color32(170, 110, 120, 255));
            if (night || h % 5 == 0) c.Set(wx + 2, wy + 1, (h >> 4) % 4 == 0 ? Pal.Gold : Pal.Yellow);
        }

        // fileira de casas e comércios
        float s2 = scroll * 0.6f;
        int bw = 46;
        int first = Mathf.FloorToInt(s2 / bw) - 1;
        for (int i = first; i < first + 10; i++)
        {
            uint h = Hash(i);
            int bx = i * bw - (int)s2;
            int bh = 38 + (int)(h % 26);
            int by = 142 - bh;
            var col = HouseColors[h % (uint)HouseColors.Length];
            var dark = Color32.Lerp(col, Pal.Black, night ? 0.55f : 0.25f);
            if (night) col = Color32.Lerp(col, Pal.Navy, 0.45f);
            c.Rect(bx, by, bw - 2, bh, col);
            c.Rect(bx, by, bw - 2, 3, dark);
            c.Rect(bx + bw - 4, by, 2, bh, dark);
            // janelas
            for (int wy = by + 7; wy < 122; wy += 12)
                for (int wxk = 0; wxk < 3; wxk++)
                {
                    bool lit = night ? ((h >> (wxk + wy)) & 1) == 1 : false;
                    c.Rect(bx + 5 + wxk * 13, wy, 7, 7, lit ? Pal.Yellow : new Color32(60, 70, 110, 255));
                    c.Rect(bx + 5 + wxk * 13, wy + 3, 7, 1, dark);
                }
            // porta de enrolar e letreiro
            if (h % 2 == 0)
            {
                var sign = Signs[(h >> 3) % (uint)Signs.Length];
                c.Rect(bx + 4, 128, bw - 10, 14, Pal.Gray);
                for (int k = 0; k < 7; k++) c.Rect(bx + 4, 129 + k * 2, bw - 10, 1, Pal.DarkGray);
                c.Rect(bx + 2, 120, bw - 6, 8, Pal.Red);
                c.Text(sign, bx + 4, 122, Pal.White);
            }
            else c.Rect(bx + 18, 128, 8, 14, Pal.WoodDark);
            // fios de luz
            c.Line(bx, by - 4, bx + bw, by - 2, Pal.Black);
        }

        // calçada e rua
        c.Rect(0, 142, 320, 6, new Color32(180, 170, 160, 255));
        for (int x = -(int)(scroll % 16); x < 320; x += 16) c.Rect(x, 142, 1, 6, new Color32(140, 130, 120, 255));
        c.Rect(0, 148, 320, 32, new Color32(56, 54, 62, 255));
        for (int x = -(int)(scroll % 30); x < 320; x += 30) c.Rect(x, 163, 14, 2, Pal.Yellow);
        // postes
        for (int x = -(int)(scroll % 120); x < 330; x += 120)
        {
            c.Rect(x, 100, 2, 42, Pal.DarkGray); c.Rect(x, 100, 10, 2, Pal.DarkGray);
            c.Rect(x + 8, 102, 4, 2, night ? Pal.Yellow : Pal.Cream);
            if (night) c.Rect(x + 2, 104, 18, 38, new Color32(255, 220, 120, 26));
        }
    }

    /// <summary>Interior do boteco do campeonato (sem a mesa).</summary>
    public static void BarRoom(PixelCanvas c, float t, bool neon = true)
    {
        // parede de tijolinho
        c.Rect(0, 0, 320, 180, Pal.Brick);
        for (int y = 0; y < 120; y += 6)
        {
            c.Rect(0, y, 320, 1, Pal.BrickDark);
            int off = (y / 6) % 2 == 0 ? 0 : 6;
            for (int x = off; x < 320; x += 12) c.Rect(x, y, 1, 6, Pal.BrickDark);
        }
        // azulejo embaixo
        c.Rect(0, 120, 320, 60, new Color32(200, 220, 210, 255));
        for (int y = 120; y < 180; y += 8) c.Rect(0, y, 320, 1, new Color32(150, 170, 160, 255));
        for (int x = 0; x < 320; x += 8) c.Rect(x, 120, 1, 60, new Color32(150, 170, 160, 255));
        c.Rect(0, 118, 320, 3, Pal.WoodDark);
        // prateleira com garrafas
        c.Rect(10, 34, 300, 3, Pal.WoodDark);
        c.Rect(10, 70, 300, 3, Pal.WoodDark);
        Color32[] bottle = { Pal.Green, new Color32(140, 90, 40, 255), Pal.Cyan, Pal.DarkRed, Pal.Cream, Pal.Lime };
        for (int i = 0; i < 46; i++)
        {
            uint h = Hash(i + 7);
            var bc = bottle[h % 6];
            int bx = 12 + i * 6 + (int)(h % 3);
            for (int sh = 0; sh < 2; sh++)
            {
                int top = sh == 0 ? 22 : 58;
                int bh = 10 + (int)((h >> 4) % 4);
                c.Rect(bx, top + 12 - bh, 4, bh, bc);
                c.Rect(bx + 1, top + 12 - bh - 3, 2, 3, bc);
                c.Set(bx + 1, top + 13 - bh, Pal.White);
                h = Hash((int)h);
                bc = bottle[h % 6];
            }
        }
        // ventilador de teto
        int fan = (int)(t * 14) % 2;
        c.Rect(158, 0, 4, 10, Pal.DarkGray);
        c.Rect(fan == 0 ? 136 : 146, 10, fan == 0 ? 48 : 28, 2, Pal.DarkGray);

        if (neon)
        {
            bool flick = Mathf.Repeat(t, 4f) < 0.12f || Mathf.Repeat(t + 0.3f, 7f) < 0.08f;
            var nc = flick ? new Color32(90, 30, 60, 255) : Pal.Pink;
            c.TextOutline("CAMPEONATO DO BAIRRO", 160 - PixelCanvas.TextWidth("CAMPEONATO DO BAIRRO", 2) / 2, 80, nc, flick ? Pal.Black : Pal.Purple, 2);
        }
    }

    /// <summary>Plateia balançando no ritmo do samba (faixa de baixo).</summary>
    public static void Crowd(PixelCanvas c, float t, int y = 168)
    {
        for (int i = 0; i < 22; i++)
        {
            uint h = Hash(i + 300);
            int x = i * 15 + (int)(h % 6);
            int bob = Mathf.RoundToInt(Mathf.Sin(t * 7.3f + i * 1.7f) * 1.5f);
            var shirt = HouseColors[h % (uint)HouseColors.Length];
            var skin = (h & 1) == 0 ? Pal.Skin : Pal.SkinDark;
            c.Rect(x, y + 4 + bob, 12, 14, Color32.Lerp(shirt, Pal.Black, 0.35f));
            c.Circle(x + 6, y + bob, 4, skin);
            c.Rect(x + 2, y - 4 + bob, 8, 2, (h & 2) == 0 ? Pal.Black : new Color32(120, 80, 40, 255));
        }
    }

    /// <summary>Sala da família: cortinas floridas, sofá com manta de crochê, mesinha de mármore, relógio de parede.</summary>
    public static void House(PixelCanvas c, float t, bool party)
    {
        var wall = new Color32(236, 222, 190, 255);
        c.Rect(0, 0, 320, 180, wall);
        c.Rect(0, 118, 320, 62, new Color32(150, 104, 66, 255));
        // tapete estampado
        c.Rect(40, 140, 240, 40, new Color32(214, 186, 140, 255));
        for (int y = 142; y < 180; y += 6) for (int x = 44 + (y / 6 % 2) * 6; x < 276; x += 12) { c.Set(x, y, Pal.DarkRed); c.Set(x + 1, y, Pal.Orange); }
        c.Frame(40, 140, 240, 40, Pal.DarkRed);
        // janelão com o táxi lá fora
        c.Rect(150, 10, 150, 86, new Color32(220, 220, 214, 255));
        c.Rect(154, 14, 142, 78, new Color32(176, 196, 210, 255));
        c.Rect(154, 50, 142, 8, Pal.Yellow); c.Rect(154, 58, 142, 4, Pal.Black);
        int taxiX = 210 + (int)(Mathf.Sin(t * 0.3f) * 4);
        c.Rect(taxiX, 40, 70, 22, Pal.White); c.Rect(taxiX + 10, 32, 44, 10, Pal.White); c.Rect(taxiX + 14, 34, 16, 7, Pal.Cyan);
        for (int k = 0; k < 4; k++) c.Rect(154 + k * 36, 14, 2, 78, new Color32(220, 220, 214, 255));
        // cortinas floridas
        for (int side = 0; side < 2; side++)
        {
            int cx = side == 0 ? 128 : 290;
            c.Rect(cx, 4, 26, 108, new Color32(232, 210, 170, 255));
            for (int y = 8; y < 110; y += 7) for (int x = cx + 2 + (y / 7 % 2) * 4; x < cx + 24; x += 8)
            {
                c.Set(x, y, Pal.Red); c.Set(x + 1, y, Pal.DarkRed); c.Set(x, y + 1, Pal.Orange); c.Set(x + 2, y + 2, new Color32(80, 120, 60, 255));
            }
            for (int k = 0; k < 4; k++) c.Rect(cx + 4 + k * 6, 4, 1, 108, new Color32(210, 186, 146, 255));
        }
        c.Rect(124, 2, 196, 3, Pal.WoodDark);
        // relógio de parede e abajur
        c.Rect(60, 14, 18, 30, Pal.WoodDark); c.Circle(69, 24, 6, Pal.Cream); c.Set(69, 21, Pal.Black); c.Set(69, 22, Pal.Black); c.Set(70, 24, Pal.Black);
        c.Rect(68, 34, 2, 6 + (int)(Mathf.Sin(t * 3) * 2), Pal.Gold);
        c.Rect(98, 72, 4, 30, Pal.WoodDark); c.Rect(90, 58, 20, 14, Pal.Cream); c.Rect(92, 60, 16, 2, Pal.White);
        c.Rect(84, 100, 34, 6, Pal.WoodDark); c.Rect(88, 92, 6, 8, new Color32(60, 30, 30, 255));
        // biombo
        c.Rect(4, 24, 40, 96, Pal.WoodDark);
        for (int y = 28; y < 116; y += 4) for (int x = 6 + (y / 4 % 2) * 2; x < 42; x += 4) c.Set(x, y, Pal.Wood);
        // sofá bege com manta de crochê
        c.Rect(122, 84, 190, 20, new Color32(206, 186, 140, 255));
        c.Rect(116, 100, 202, 22, new Color32(214, 196, 150, 255));
        for (int x = 118; x < 316; x += 6) c.Rect(x, 112, 3, 10, new Color32(176, 120, 90, 255));
        Color32[] croche = { Pal.Red, Pal.Yellow, new Color32(40, 120, 60, 255), Pal.Orange };
        for (int j = 0; j < 4; j++) for (int i = 0; i < 12; i++)
        {
            int x = 160 + i * 8, y = 80 + j * 7;
            c.Rect(x, y, 8, 7, Pal.Black); c.Rect(x + 1, y + 1, 6, 5, croche[(i + j) % 4]); c.Rect(x + 3, y + 3, 2, 1, Pal.Yellow);
        }
        for (int k = 0; k < 5; k++) { int px = 126 + k * 38; c.Rect(px, 92, 22, 14, k % 2 == 0 ? Pal.DarkRed : Pal.Red); c.Set(px + 8, 97, Pal.Gold); c.Set(px + 14, 101, Pal.Gold); }
        // mesinha de mármore
        c.Rect(100, 126, 130, 8, new Color32(230, 226, 220, 255)); c.Rect(100, 133, 130, 2, new Color32(170, 166, 160, 255));
        c.Rect(106, 135, 4, 22, Pal.WoodDark); c.Rect(220, 135, 4, 22, Pal.WoodDark);
        c.Rect(140, 120, 40, 7, Pal.Wood); c.Frame(140, 120, 40, 7, Pal.WoodDark); // caixa de dominó
        c.Rect(196, 122, 16, 5, new Color32(220, 90, 90, 255)); // fruteira
        // TV de costas em primeiro plano
        c.Rect(0, 112, 66, 58, new Color32(36, 36, 40, 255)); c.Rect(4, 116, 4, 4, Pal.DarkGray);
        if (((int)(t * 8)) % 2 == 0) c.Set(60, 118, Pal.Lime);
        if (party)
        {
            Color32[] fl = { Pal.Red, Pal.Yellow, Pal.Blue, Pal.Green, Pal.Pink };
            for (int i = 0; i < 32; i++)
            {
                int x = i * 10, y = 6 + (int)(Mathf.Sin(i * 0.6f) * 3);
                var col = fl[i % fl.Length];
                c.Rect(x + 2, y, 7, 2, col); c.Rect(x + 3, y + 2, 5, 2, col); c.Rect(x + 4, y + 4, 3, 2, col); c.Set(x + 5, y + 6, col);
            }
            c.Rect(112, 108, 30, 16, Pal.Pink); c.Rect(112, 108, 30, 3, Pal.White);
            for (int k = 0; k < 5; k++) { c.Rect(116 + k * 6, 102, 1, 6, Pal.Cyan); if (((int)(t * 10) + k) % 2 == 0) c.Set(116 + k * 6, 101, Pal.Orange); }
            for (int k = 0; k < 9; k++) Pastel(c, 152 + (k % 3) * 14, 110 + (k / 3) * 5, 1);
        }
    }

    /// <summary>Pastelaria do Beiçola: balcão, estufa e letreiro.</summary>
    public static void Pastelaria(PixelCanvas c, float t)
    {
        c.Rect(0, 0, 320, 180, new Color32(250, 240, 200, 255));
        for (int y = 0; y < 110; y += 10) for (int x = (y / 10) % 2 * 10; x < 320; x += 20) c.Rect(x, y, 10, 10, new Color32(240, 200, 120, 255));
        c.Rect(0, 0, 320, 22, Pal.Red);
        c.TextCenter("PASTELARIA DO BEICOLA", 160, 5, Pal.Yellow, 2);
        c.Rect(0, 110, 320, 70, new Color32(170, 60, 40, 255));
        c.Rect(0, 108, 320, 4, Pal.Gray);
        // estufa
        c.Rect(40, 76, 120, 34, Pal.Gray); c.Rect(43, 79, 114, 28, new Color32(255, 230, 170, 255));
        for (int k = 0; k < 12; k++) Pastel(c, 48 + (k % 6) * 18, 84 + (k / 6) * 10, 1);
        // tabela de preços
        c.Rect(200, 36, 90, 56, Pal.Black);
        c.Text("PASTEL CARNE 8,00", 204, 42, Pal.White);
        c.Text("PASTEL QUEIJO 8,00", 204, 52, Pal.White);
        c.Text("PASTEL VENTO 0,50", 204, 62, Pal.Yellow);
        c.Text("FIADO SO AMANHA", 204, 78, Pal.Red);
        // fumacinha
        for (int k = 0; k < 4; k++) { float ph = t * 1.4f + k * 0.7f; int sy = 74 - (int)(Mathf.Repeat(ph, 1f) * 30); c.Set(60 + k * 25 + (int)(Mathf.Sin(ph * 6) * 2), sy, Pal.White); }
    }

    /// <summary>Oficina do Paulão: parede de ferramentas, Kombi no elevador, pneus.</summary>
    public static void Oficina(PixelCanvas c, float t)
    {
        c.Rect(0, 0, 320, 180, new Color32(120, 126, 140, 255));
        for (int x = 0; x < 320; x += 16) c.Rect(x, 0, 1, 120, new Color32(100, 106, 120, 255));
        c.Rect(0, 120, 320, 60, new Color32(70, 70, 76, 255));
        c.Rect(60, 140, 40, 6, new Color32(40, 40, 44, 180)); c.Rect(200, 150, 50, 5, new Color32(40, 40, 44, 180)); // manchas de óleo
        c.Rect(0, 0, 320, 18, Pal.Navy);
        c.TextCenter("OFICINA DO PAULAO - KOMBI E AFINS", 160, 6, Pal.Orange, 1);
        // painel de ferramentas
        c.Rect(20, 28, 90, 50, new Color32(200, 170, 120, 255));
        for (int k = 0; k < 6; k++) { c.Rect(26 + k * 14, 34, 3, 18, Pal.Gray); c.Rect(24 + k * 14, 34, 7, 4, Pal.DarkGray); }
        for (int k = 0; k < 4; k++) c.Rect(28 + k * 20, 60, 12, 4, Pal.Red);
        // Kombi de lado
        int kx = 150, ky = 60 + (int)(Mathf.Sin(t * 2) * 1);
        c.Rect(kx, ky, 120, 28, Pal.White); c.Rect(kx, ky + 28, 120, 26, new Color32(70, 120, 200, 255));
        c.Rect(kx + 6, ky + 6, 20, 16, Pal.Cyan); c.Rect(kx + 32, ky + 6, 26, 16, Pal.Cyan); c.Rect(kx + 64, ky + 6, 26, 16, Pal.Cyan);
        c.Text("VW", kx + 106, ky + 36, Pal.White);
        c.Circle(kx + 22, ky + 56, 9, Pal.Black); c.Circle(kx + 98, ky + 56, 9, Pal.Black);
        c.Circle(kx + 22, ky + 56, 4, Pal.Gray); c.Circle(kx + 98, ky + 56, 4, Pal.Gray);
        c.Rect(kx - 10, ky + 66, 140, 4, Pal.Yellow); // elevador
        for (int k = 0; k < 3; k++) { c.Circle(290, 150 - k * 8, 10, Pal.Black); c.Circle(290, 150 - k * 8, 4, Pal.DarkGray); }
        if ((int)(t * 3) % 2 == 0) c.Set(kx + 120, ky + 40, Pal.Orange); // pisca-alerta
    }

    public static void Pastel(PixelCanvas c, int x, int y, int s)
    {
        var gold = new Color32(236, 176, 70, 255);
        var crust = new Color32(196, 128, 40, 255);
        c.Rect(x + 2 * s, y, 6 * s, s, gold); c.Rect(x + s, y + s, 8 * s, 2 * s, gold); c.Rect(x, y + 3 * s, 10 * s, s, crust);
        for (int k = 0; k < 4; k++) c.Set(x + (1 + k * 2) * s, y + 3 * s, gold);
    }

    // ---------------- Mesa e bolas ----------------

    public static readonly Color32[] BallColors =
    {
        Pal.White, Pal.Yellow, Pal.Blue, Pal.Red, Pal.Purple, Pal.Orange, Pal.Green, Pal.Maroon, Pal.Black,
        Pal.Yellow, Pal.Blue, Pal.Red, Pal.Purple, Pal.Orange, Pal.Green, Pal.Maroon
    };

    public static void Ball(PixelCanvas c, float cx, float cy, float r, int n)
    {
        bool stripe = n >= 9;
        var band = BallColors[n];
        var baseCol = stripe ? Pal.White : band;
        var dark = Color32.Lerp(band, Pal.Black, 0.4f);
        int x0 = Mathf.FloorToInt(cx - r), x1 = Mathf.CeilToInt(cx + r);
        int y0 = Mathf.FloorToInt(cy - r), y1 = Mathf.CeilToInt(cy + r);
        for (int j = y0; j <= y1; j++)
            for (int i = x0; i <= x1; i++)
            {
                float dx = i + 0.5f - cx, dy = j + 0.5f - cy;
                if (dx * dx + dy * dy > r * r) continue;
                var col = baseCol;
                if (stripe && Mathf.Abs(dy) < r * 0.5f) col = band;
                if (dx + dy > r * 0.75f) col = n == 0 ? new Color32(190, 186, 176, 255) : dark;
                c.Set(i, j, col);
            }
        c.Set(Mathf.FloorToInt(cx - r * 0.4f), Mathf.FloorToInt(cy - r * 0.45f), Pal.White);
        if (n > 0 && !stripe && r >= 3.5f) c.Set(Mathf.FloorToInt(cx), Mathf.FloorToInt(cy), Pal.White);
    }

    /// <summary>Mundo atual: muda o visual da mesa (0 bairro, 1 Copacabana, 2 Las Vegas).</summary>
    public static int World;

    /// <summary>Mesas com neon (Las Vegas e Batcaverna).</summary>
    public static bool Neon => World == 2 || World == 3;

    public static Color32 FeltColor => World == 1 ? new Color32(30, 90, 200, 255) : Neon ? new Color32(70, 20, 110, 255) : World == 4 ? new Color32(62, 78, 40, 255) : World == 5 ? new Color32(110, 22, 28, 255) : Pal.Felt;

    public static void Table(PixelCanvas c, float L, float T, float R, float B, float pocketR)
    {
        int l = (int)L, tp = (int)T, r = (int)R, b = (int)B;
        Color32 rail = Pal.Wood, railDark = Pal.WoodDark, railLight = Pal.WoodLight, cushion = Pal.FeltDark, felt = Pal.Felt, feltLight = Pal.FeltLight;
        if (World == 1) { rail = new Color32(24, 24, 28, 255); railDark = new Color32(8, 8, 10, 255); railLight = new Color32(70, 70, 80, 255); cushion = new Color32(20, 60, 150, 255); felt = FeltColor; feltLight = new Color32(44, 110, 220, 255); }
        if (Neon) { rail = new Color32(20, 16, 24, 255); railDark = Pal.Gold; railLight = new Color32(255, 60, 200, 255); cushion = new Color32(40, 10, 70, 255); felt = FeltColor; feltLight = new Color32(96, 34, 140, 255); }
        if (World == 4) { rail = new Color32(74, 52, 36, 255); railDark = new Color32(30, 24, 20, 255); railLight = new Color32(140, 96, 52, 255); cushion = new Color32(40, 56, 28, 255); felt = FeltColor; feltLight = new Color32(80, 96, 50, 255); }
        if (World == 5) { rail = new Color32(62, 64, 72, 255); railDark = new Color32(20, 20, 24, 255); railLight = new Color32(160, 160, 170, 255); cushion = new Color32(70, 12, 16, 255); felt = FeltColor; feltLight = new Color32(136, 34, 40, 255); }
        // sombra e borda
        c.Rect(l - 14, tp - 10, r - l + 28, b - tp + 26, new Color32(0, 0, 0, 90));
        if (Neon) { c.Rect(l - 16, tp - 16, r - l + 32, b - tp + 32, new Color32(255, 40, 200, 50)); c.Rect(l - 14, tp - 14, r - l + 28, b - tp + 28, new Color32(60, 230, 255, 70)); }
        c.Rect(l - 12, tp - 12, r - l + 24, b - tp + 24, rail);
        c.Frame(l - 12, tp - 12, r - l + 24, b - tp + 24, railDark);
        c.Rect(l - 11, tp - 11, r - l + 22, Neon ? 1 : 2, railLight);
        if (Neon)
        {   // neon ciano e rosa na borda, com filete dourado
            c.Frame(l - 10, tp - 10, r - l + 20, b - tp + 20, new Color32(60, 230, 255, 255));
            c.Rect(l - 11, b + 10, r - l + 22, 1, railLight);
            c.Frame(l - 6, tp - 6, r - l + 12, b - tp + 12, Pal.Gold);
        }
        if (World == 1) c.Frame(l - 10, tp - 10, r - l + 20, b - tp + 20, new Color32(200, 200, 210, 255));
        if (World == 5)
        {   // aço com rebites e faixa de perigo amarela e preta
            for (int k = l - 8; k < r + 8; k += 12) { c.Set(k, tp - 8, railLight); c.Set(k, b + 7, railLight); }
            for (int k = l - 11; k < r + 11; k += 4) c.Rect(k, b + 10, 2, 1, (k / 4) % 2 == 0 ? Pal.Gold : Pal.Black);
        }
        if (World == 4)
        {   // ferrugem pingando gosma verde
            for (int k = l - 10; k < r + 10; k += 17) c.Rect(k, b + 10, 1, 2 + (k % 5), new Color32(120, 170, 60, 255));
        }
        // tabelas (borracha)
        c.Rect(l - 4, tp - 4, r - l + 8, b - tp + 8, cushion);
        // feltro com textura sutil
        for (int y = tp; y < b; y++)
            for (int x = l; x < r; x++)
            {
                uint h = Hash(x * 977 + y * 131);
                c.Set(x, y, h % 11 == 0 ? feltLight : felt);
            }
        if (Neon) { c.Circle((l + r) / 2, (tp + b) / 2, 14, new Color32(255, 255, 255, 18)); c.Ring((l + r) / 2, (tp + b) / 2, 14, new Color32(250, 196, 40, 60)); }
        // marcações
        for (int k = 1; k < 8; k++)
        {
            int dx = l + (r - l) * k / 8;
            if (k != 4) { c.Set(dx, tp - 8, Pal.Cream); c.Set(dx, b + 7, Pal.Cream); }
        }
        for (int k = 1; k < 4; k++) { int dy = tp + (b - tp) * k / 4; c.Set(l - 8, dy, Pal.Cream); c.Set(r + 7, dy, Pal.Cream); }
        int headX = l + (r - l) / 4;
        c.Line(headX, tp, headX, b - 1, Pal.A(Pal.White, 40));
        c.Set(l + (r - l) * 3 / 4, (tp + b) / 2, Pal.A(Pal.White, 120));
    }

    /// <summary>Batmóvel: preto, baixo, com aletas e turbina azul.</summary>
    public static void BatCar(PixelCanvas c, int x, int y, float t, bool faceLeft = false)
    {
        int bob = ((int)(t * 12) % 2);
        y += bob;
        var body = new Color32(30, 30, 36, 255); var edge = new Color32(70, 70, 84, 255);
        c.Rect(x + 2, y + 19 - bob, 40, 2, new Color32(0, 0, 0, 90));
        c.Rect(x, y + 9, 44, 7, body); c.Rect(x + 8, y + 5, 24, 5, body); c.Rect(x + 14, y + 4, 12, 3, new Color32(40, 60, 90, 255));
        c.Rect(x, y + 9, 44, 1, edge);
        int tail = faceLeft ? x + 38 : x; int nose = faceLeft ? x : x + 40;
        c.Rect(tail, y + 3, 6, 7, body); c.Rect(tail + (faceLeft ? 4 : 0), y + 1, 2, 3, body);
        c.Rect(nose, y + 11, 4, 2, new Color32(250, 220, 120, 255));
        bool flame = (int)(t * 20) % 2 == 0;
        c.Rect(faceLeft ? x + 44 : x - 4, y + 11, 4, 3, flame ? new Color32(80, 180, 255, 255) : new Color32(250, 140, 40, 255));
        int hx = faceLeft ? x + 16 : x + 22;
        c.Rect(hx, y + 5, 4, 3, Pal.Skin); c.Rect(hx, y + 4, 4, 1, Cast.Acostinho.hair);
        for (int k = 0; k < 2; k++) { int wx = x + 9 + k * 25, wy = y + 16; c.Circle(wx, wy, 4f, Pal.Black); c.Circle(wx, wy, 1.5f, new Color32(80, 180, 255, 255)); }
        c.Rect(x + 18, y + 11, 8, 2, Pal.Black); c.Set(x + 20, y + 10, Pal.Black); c.Set(x + 23, y + 10, Pal.Black);
    }

    public static void Pocket(PixelCanvas c, float x, float y, float r)
    {
        c.Circle(x, y, r + 1, Neon ? Pal.Gold : World == 5 ? new Color32(160, 160, 170, 255) : World == 4 ? new Color32(74, 52, 36, 255) : World == 1 ? new Color32(190, 190, 200, 255) : Pal.WoodDark);
        c.Circle(x, y, r, Pal.Black);
    }

    // ---------------- Ícones de poder ----------------

    public static readonly string[] PowerNames = { "MIRA DO TAXIMETRO", "PASTEL TURBO", "CACAPA LARGA", "BOLA GORDA", "BANDEIRA 2", "BUZINACO" };
    public static readonly string[] PowerShort = { "MIRA", "PASTEL", "CACAPA", "GORDA", "BANDEIRA", "BUZINA" };
    public static readonly string[] PowerDesc =
    {
        "Mostra a rota completa com tabelas.",
        "Encacapou? Some mais uma bola sua.",
        "Cacapas bem maiores na proxima tacada.",
        "A branca fica gigante na proxima tacada.",
        "Errou sem falta? Joga de novo.",
        "Bi-bi! Empurra as suas bolas para a cacapa."
    };

    public static void PowerIcon(PixelCanvas c, int type, int cx, int cy, float t)
    {
        c.Circle(cx, cy, 5, Pal.Black);
        c.Circle(cx, cy, 4.2f, new Color32(60, 40, 90, 255));
        switch (type)
        {
            case 0: // mira
                c.Ring(cx, cy, 2.6f, Pal.Cyan); c.Rect(cx - 3, cy, 7, 1, Pal.Cyan); c.Rect(cx, cy - 3, 1, 7, Pal.Cyan); break;
            case 1: // pastel
                c.Rect(cx - 2, cy - 1, 5, 1, Pal.Gold); c.Rect(cx - 3, cy, 7, 2, Pal.Gold); c.Rect(cx - 3, cy + 2, 7, 1, Pal.Orange); break;
            case 2: // caçapa larga
                c.Circle(cx, cy, 3, Pal.Black); c.Ring(cx, cy, 3.4f, Pal.Lime); break;
            case 3: // bola gorda
                c.Circle(cx, cy, 3.4f, Pal.White); c.Set(cx - 1, cy - 2, Pal.Cyan); break;
            case 4: // ficha
                c.Circle(cx, cy, 3.2f, Pal.Gold); c.Rect(cx, cy - 2, 1, 5, Pal.Orange); break;
            case 5: // buzina
                c.Rect(cx - 3, cy - 1, 2, 3, Pal.Red); c.Rect(cx - 1, cy - 2, 1, 5, Pal.Red); c.Rect(cx, cy - 3, 2, 7, Pal.Yellow);
                if (((int)(t * 6)) % 2 == 0) c.Set(cx + 3, cy, Pal.White);
                break;
        }
    }
}
