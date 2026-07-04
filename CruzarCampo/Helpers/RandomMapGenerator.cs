using CruzarCampo.Models;

namespace CruzarCampo.Helpers;

/// <summary>
/// Genera mapas aleatorios uniformes para el tablero de Cruzar Campo.
///
/// Garantías:
///   - Distribución uniforme entre los 4 tipos de casilla.
///   - En la fila 0 y fila 11 siempre hay al menos una casilla
///     distinta de Montaña (para que ambos jugadores puedan posicionarse).
///   - Se inyecta <see cref="Random"/> para que sea testeable.
/// </summary>
public class RandomMapGenerator
{
    private readonly Random _random;

    public RandomMapGenerator() : this(new Random()) { }

    public RandomMapGenerator(Random random)
    {
        _random = random ?? throw new ArgumentNullException(nameof(random));
    }

    public TipoCasilla GenerarTipoAleatorio()
    {
        var valores = (TipoCasilla[])Enum.GetValues(typeof(TipoCasilla));
        return valores[_random.Next(valores.Length)];
    }

    /// <summary>
    /// Genera un mapa completo y lo aplica al tablero, garantizando
    /// que las filas 0 y 11 tengan al menos una casilla pisable.
    /// </summary>
    public void Generar(Tablero tablero)
    {
        if (tablero is null) throw new ArgumentNullException(nameof(tablero));

        // Paso 1: distribución uniforme por todo el tablero.
        tablero.ReemplazarTipos((_, _) => GenerarTipoAleatorio());

        // Paso 2: garantizar al menos una casilla pisable en fila 0.
        AsegurarFilaPisable(tablero, fila: 0);

        // Paso 3: garantizar al menos una casilla pisable en fila 11.
        AsegurarFilaPisable(tablero, fila: Tablero.UltimaFila);
    }

    /// <summary>
    /// Si toda la fila es Montaña, reemplaza una posición aleatoria
    /// por Tierra. Es un caso borde improbable con 25% Montaña, pero
    /// la probabilidad de fila completa de 12 Montañas es ~1/16M, así
    /// que igualmente lo blindamos para evitar partidas injugables.
    /// </summary>
    private void AsegurarFilaPisable(Tablero tablero, int fila)
    {
        bool hayPisable = false;
        for (int c = 0; c < Tablero.Tamanio; c++)
        {
            if (tablero[fila, c].Tipo != TipoCasilla.Montania)
            {
                hayPisable = true;
                break;
            }
        }

        if (!hayPisable)
        {
            int col = _random.Next(Tablero.Tamanio);
            tablero[fila, col].Tipo = TipoCasilla.Tierra;
        }
    }
}
