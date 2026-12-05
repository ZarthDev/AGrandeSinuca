using UnityEngine;

/// <summary>
/// Quem anda pelo mundo aberto e como: a pé ou de carro (F), com o Acostinho ou com
/// outro personagem liberado no elenco (C). Vale para todos os mundos abertos.
/// </summary>
public static class Rider
{
    public const float CarSpeed = 2.6f;

    public static bool InCar { get; private set; }
    static bool faceLeft;
    static Face avatar;

    /// <summary>Personagem que o jogador controla no mundo aberto.</summary>
    public static Face Avatar
    {
        get
        {
            if (avatar == null)
            {
                string id = PlayerPrefs.GetString("avatar", "acostinho");
                avatar = Cast.Acostinho;
                foreach (var r in Roster.All) if (r.face.id == id && Roster.IsUnlocked(r.face)) avatar = r.face;
            }
            return avatar;
        }
    }

    public static void DebugCar(bool on) => InCar = on;

    public static float SpeedMul => InCar ? CarSpeed : 1f;

    /// <summary>Teclas F (carro) e C (trocar personagem). Devolve um aviso para mostrar, ou null.</summary>
    public static string HandleKeys(int facing)
    {
        if (facing == 2) faceLeft = true;
        if (facing == 3) faceLeft = false;
        if (Input.GetKeyDown(KeyCode.F))
        {
            InCar = !InCar;
            Game.I.Sfx.Play(InCar ? Game.I.Sfx.power : Game.I.Sfx.blip);
            return InCar ? (Art.Batmobile ? "BATMOVEL: F PARA DESCER" : "TAXI: F PARA DESCER") : "A PE DE NOVO";
        }
        if (Input.GetKeyDown(KeyCode.C)) return NextAvatar();
        return null;
    }

    /// <summary>Passa para o próximo personagem liberado do elenco.</summary>
    public static string NextAvatar()
    {
        var all = Roster.All;
        int cur = 0;
        for (int i = 0; i < all.Length; i++) if (all[i].face == Avatar) cur = i;
        for (int k = 1; k <= all.Length; k++)
        {
            var f = all[(cur + k) % all.Length].face;
            if (!Roster.IsUnlocked(f)) continue;
            avatar = f;
            if (!Game.I.Testing) { PlayerPrefs.SetString("avatar", f.id); PlayerPrefs.Save(); }
            Game.I.Sfx.Play(Game.I.Sfx.blip);
            return "AGORA VOCE E: " + Roster.DisplayName(f);
        }
        return null;
    }

    /// <summary>Volta para o Acostinho (missões de história pedem o taxista).</summary>
    public static void Reset() { avatar = Cast.Acostinho; InCar = false; }

    /// <summary>Desenha o jogador com os pés em (px, py), na tela.</summary>
    public static void Draw(PixelCanvas c, int px, int py, int facing, float walk, float t)
    {
        if (InCar) { Art.Taxi(c, px - 22, py - 18, walk > 0 ? t : 0, faceLeft); return; }
        Overworld.Walker(c, Avatar, px, py, facing, walk);
    }

    public const string Hint = "WASD: ANDAR  E: USAR  F: CARRO  C: PERSONAGEM  TAB: MISSOES";
}
