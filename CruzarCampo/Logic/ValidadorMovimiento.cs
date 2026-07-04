using CruzarCampo.Models;

namespace CruzarCampo.Logic;

/// <summary>
/// Encapsula las reglas de validación de movimientos. No muta estado;
/// sólo responde "¿se puede?" o "¿cuáles son válidas?".
/// </summary>
public static class ValidadorMovimiento
{
    public enum Resultado
    {
        Ok,
        FueraDeTablero,
        CasillaOcupadaPorRival,
        EsMontania,
        PosicionInicialNoValida,
        CasillaEsOrigen,
        DireccionNoPermitida
    }

    /// <summary>
    /// Valida si un jugador puede moverse a la casilla destino.
    /// </summary>
    public static Resultado Validar(
        Tablero tablero,
        Jugador jugador,
        Jugador? rival,
        (int Fila, int Columna) destino)
    {
        if (!tablero.CoordValidas(destino.Fila, destino.Columna))
            return Resultado.FueraDeTablero;

        var c = tablero[destino.Fila, destino.Columna];
        if (c.EsMontania) return Resultado.EsMontania;

        if (jugador.Posicion is { } pos && pos == destino)
            return Resultado.CasillaEsOrigen;

        if (rival is not null && rival.Posicion == destino)
            return Resultado.CasillaOcupadaPorRival;

        if (!EsDireccionPermitida(jugador.Lado, jugador.Posicion, destino))
            return Resultado.DireccionNoPermitida;

        return Resultado.Ok;
    }

    /// <summary>
    /// Determina si un movimiento entre origen (opcional) y destino
    /// está en el conjunto de direcciones permitidas para ese lado.
    /// Norte: Sur (+1 fila), Este (+1 col), Oeste (-1 col). Nunca Norte.
    /// Sur: Norte (-1 fila), Este (+1 col), Oeste (-1 col). Nunca Sur.
    /// </summary>
    public static bool EsDireccionPermitida(
        LadoJugador lado,
        (int Fila, int Columna)? origen,
        (int Fila, int Columna) destino)
    {
        // En selección inicial, no hay origen: se valida la fila destino aparte.
        if (origen is null) return true;

        int df = destino.Fila - origen.Value.Fila;
        int dc = destino.Columna - origen.Value.Columna;

        // Sólo movimientos de 1 casilla (contiguos, sin diagonales).
        if (Math.Abs(df) + Math.Abs(dc) != 1) return false;

        return lado switch
        {
            LadoJugador.Norte => df == +1 && dc == 0   // Sur
                              || df == 0 && dc == +1   // Este
                              || df == 0 && dc == -1,  // Oeste
            LadoJugador.Sur   => df == -1 && dc == 0   // Norte
                              || df == 0 && dc == +1
                              || df == 0 && dc == -1,
            _ => false
        };
    }

    /// <summary>
    /// Devuelve las casillas adyacentes válidas para el jugador,
    /// respetando todas las reglas (adyacencia, dirección, terreno,
    /// ocupación rival).
    /// </summary>
    public static IEnumerable<(int Fila, int Columna)> MovimientosValidos(
        Tablero tablero,
        Jugador jugador,
        Jugador? rival)
    {
        if (jugador.Posicion is not { } pos) yield break;

        // 4 vecinos ortogonales.
        var vecinos = new (int, int)[]
        {
            (pos.Fila - 1, pos.Columna),     // Norte
            (pos.Fila + 1, pos.Columna),     // Sur
            (pos.Fila, pos.Columna - 1),     // Oeste
            (pos.Fila, pos.Columna + 1)      // Este
        };

        foreach (var v in vecinos)
        {
            if (Validar(tablero, jugador, rival, v) == Resultado.Ok)
                yield return v;
        }
    }

    /// <summary>
    /// Valida una posición inicial para el jugador:
    ///   - Norte: fila 0, no Montaña.
    ///   - Sur:   fila 11, no Montaña.
    /// </summary>
    public static Resultado ValidarPosicionInicial(Tablero tablero, Jugador jugador, (int Fila, int Columna) destino)
    {
        if (!tablero.CoordValidas(destino.Fila, destino.Columna))
            return Resultado.FueraDeTablero;

        bool filaCorrecta = jugador.Lado == LadoJugador.Norte
            ? destino.Fila == 0
            : destino.Fila == Tablero.UltimaFila;

        if (!filaCorrecta) return Resultado.PosicionInicialNoValida;

        var c = tablero[destino.Fila, destino.Columna];
        if (c.EsMontania) return Resultado.EsMontania;

        return Resultado.Ok;
    }
}
