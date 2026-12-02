using System.Collections.Generic;
using System.Text;
using UnityEngine;

/// <summary>
/// Puzzle que conta para a vitoria da partida. Cada puzzle regista-se em
/// <see cref="ObjetivosPartida"/> ao acordar e avisa quando fica resolvido.
/// </summary>
public interface IPuzzleObjetivo
{
    /// <summary>Tipo do puzzle (ex.: "Keypad"), igual nos dois PCs. Uma chave por puzzle, nao por instancia.</summary>
    string IdObjetivo { get; }

    /// <summary>Verdadeiro quando o puzzle esta concluido.</summary>
    bool Resolvido { get; }

    /// <summary>Marca como feito sem repetir animacoes (estado vindo do servidor).</summary>
    void AplicarResolvido();
}

/// <summary>
/// Lista dos puzzles da partida e dos que ja estao feitos.
///
/// Em rede o servidor guarda os ids feitos e replica-os, por isso o ecra de vitoria
/// aparece ao mesmo tempo nos dois jogadores, mesmo que cada um tenha resolvido
/// puzzles diferentes. Sem rede a avaliacao e local (VerificadorObjetivos).
/// </summary>
public static class ObjetivosPartida
{
    private static readonly Dictionary<string, IPuzzleObjetivo> puzzles = new Dictionary<string, IPuzzleObjetivo>();
    private static readonly HashSet<string> feitos = new HashSet<string>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void LimparTudo()
    {
        puzzles.Clear();
        feitos.Clear();
    }

    public static int Total => puzzles.Count;

    /// <summary>Só ha vitoria com pelo menos um puzzle e com todos feitos.</summary>
    public static bool TodosResolvidos
    {
        get
        {
            if (puzzles.Count == 0) return false;
            foreach (string id in puzzles.Keys)
                if (!feitos.Contains(id)) return false;
            return true;
        }
    }

    public static bool Contem(string id) => !string.IsNullOrEmpty(id) && puzzles.ContainsKey(id);

    public static void Registar(IPuzzleObjetivo puzzle)
    {
        if (puzzle == null) return;

        string id = puzzle.IdObjetivo;
        if (string.IsNullOrEmpty(id)) return;

        puzzles[id] = puzzle;
        if (puzzle.Resolvido) feitos.Add(id);
    }

    public static void Desregistar(IPuzzleObjetivo puzzle)
    {
        if (puzzle == null || string.IsNullOrEmpty(puzzle.IdObjetivo)) return;
        if (puzzles.TryGetValue(puzzle.IdObjetivo, out IPuzzleObjetivo registado) && registado == puzzle)
            puzzles.Remove(puzzle.IdObjetivo);
    }

    /// <summary>Chamado pelo puzzle ao concluir. Em rede avisa o servidor.</summary>
    public static void MarcarResolvido(string id)
    {
        if (string.IsNullOrEmpty(id) || !feitos.Add(id)) return;
        if (NetMatch.EmPartida) NetMatch.PedirPuzzle(id);
    }

    /// <summary>Servidor: guarda um objetivo reportado por um cliente, sem o reenviar.</summary>
    public static void MarcarNoServidor(string id)
    {
        if (!string.IsNullOrEmpty(id)) feitos.Add(id);
    }

    /// <summary>Aplica a lista replicada pelo servidor ("id|id|...").</summary>
    public static void AplicarFeitos(string lista)
    {
        if (string.IsNullOrEmpty(lista)) return;

        foreach (string id in lista.Split('|'))
        {
            if (id.Length == 0 || !feitos.Add(id)) continue;
            if (puzzles.TryGetValue(id, out IPuzzleObjetivo puzzle) && !puzzle.Resolvido)
                puzzle.AplicarResolvido();
        }
    }

    /// <summary>Estado pronto a enviar no EstadoPartidaMessage.</summary>
    public static string ListaFeitos()
    {
        var sb = new StringBuilder();
        foreach (string id in feitos)
        {
            if (sb.Length > 0) sb.Append('|');
            sb.Append(id);
        }
        return sb.ToString();
    }

    /// <summary>Nova partida: ninguem fez nada, mas os puzzles continuam registados.</summary>
    public static void LimparFeitos() => feitos.Clear();

}
