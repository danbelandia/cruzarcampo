using CruzarCampo.Models;

namespace CruzarCampo.Logic;

/// <summary>
/// Centraliza las reglas de victoria:
///   - Gana el primer jugador en llegar al lado contrario del tablero.
///   - Si se aborta, gana quien esté más cerca de su meta
///     (criterio de distancia restante en filas).
/// </summary>
public static class EvaluadorVictoria
{
    /// <summary>
    /// Distancia en filas que le faltan al jugador para llegar al
    /// lado contrario. Norte quiere llegar a fila 11; Sur quiere fila 0.
    /// </summary>
    public static int DistanciaRestante(Jugador jugador)
    {
        if (jugador.Posicion is not { } pos) return int.MaxValue;
        return jugador.Lado == LadoJugador.Norte
            ? Tablero.UltimaFila - pos.Fila
            : pos.Fila;
    }

    public static bool HaLlegado(Jugador jugador)
    {
        if (jugador.Posicion is not { } pos) return false;
        return jugador.Lado == LadoJugador.Norte
            ? pos.Fila == Tablero.UltimaFila
            : pos.Fila == 0;
    }

    /// <summary>
    /// Determina el ganador en una partida abortada.
    /// Gana quien tenga MENOR distancia restante; en empate, gana Norte
    /// (regla implícita del documento: "gana quien esté más cerca").
    /// </summary>
    public static Jugador? DeterminarGanadorPorAborto(Jugador norte, Jugador sur)
    {
        int dN = DistanciaRestante(norte);
        int dS = DistanciaRestante(sur);

        if (dN == dS) return norte;   // desempate: Norte
        return dN < dS ? norte : sur;
    }
}
