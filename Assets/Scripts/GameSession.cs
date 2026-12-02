using UnityEngine;

/// <summary>Sala escolhida no menu, lida pela partida depois do carregamento da cena.</summary>
public static class GameSession
{
    public static int room; // 0 = sem sala escolhida; 1 ou 2 = sala escolhida no multiplayer

    // Com "Reload Domain" desativado, os estaticos persistem entre sessoes de Play Mode.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Repor()
    {
        room = 0;
    }
}
