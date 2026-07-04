namespace CruzarCampo.Models;

/// <summary>
/// Tablero 12x12. Encapsula la matriz de casillas, su inicialización
/// en "Tierra" y la regeneración aleatoria delegada en el helper.
/// Implementa el contrato <see cref="I_Tablero"/>.
/// </summary>
public class Tablero : I_Tablero
{
    public const int Tamanio = 12;
    public const int UltimaFila = Tamanio - 1; // 11

    private readonly Casilla[,] _casillas;

    public Tablero()
    {
        _casillas = new Casilla[Tamanio, Tamanio];
        for (int f = 0; f < Tamanio; f++)
        {
            for (int c = 0; c < Tamanio; c++)
            {
                _casillas[f, c] = new Casilla(f, c, TipoCasilla.Tierra);
            }
        }
    }

    public Casilla this[int fila, int columna] => _casillas[fila, columna];

    /// <summary>
    /// Acceso seguro. Devuelve null si las coordenadas están fuera de rango.
    /// </summary>
    public Casilla? Obtener(int fila, int columna)
    {
        if (fila < 0 || fila >= Tamanio) return null;
        if (columna < 0 || columna >= Tamanio) return null;
        return _casillas[fila, columna];
    }

    public IEnumerable<Casilla> EnumararTodas()
    {
        for (int f = 0; f < Tamanio; f++)
        {
            for (int c = 0; c < Tamanio; c++)
            {
                yield return _casillas[f, c];
            }
        }
    }

    /// <summary>
    /// Reemplaza los tipos de cada casilla usando la función provista.
    /// Se usa tras una generación aleatoria.
    /// </summary>
    public void ReemplazarTipos(Func<int, int, TipoCasilla> proveedor)
    {
        for (int f = 0; f < Tamanio; f++)
        {
            for (int c = 0; c < Tamanio; c++)
            {
                _casillas[f, c].Tipo = proveedor(f, c);
                _casillas[f, c].OcupanteId = null;
            }
        }
    }

    /// <summary>
    /// Libera la casilla de cualquier ocupante.
    /// </summary>
    public void Liberar(int fila, int columna)
    {
        var c = Obtener(fila, columna);
        if (c is not null) c.OcupanteId = null;
    }

    public bool CoordValidas(int fila, int columna)
        => fila >= 0 && fila < Tamanio && columna >= 0 && columna < Tamanio;
}
