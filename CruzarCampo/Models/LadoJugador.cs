namespace CruzarCampo.Models;

/// <summary>
/// Lado del tablero del que parte cada jugador.
/// Norte: fila 0, avanza hacia el Sur (filas crecientes).
/// Sur: fila 11, avanza hacia el Norte (filas decrecientes).
/// </summary>
public enum LadoJugador
{
    Norte,
    Sur
}
