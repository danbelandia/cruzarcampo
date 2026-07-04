using System.Collections.Generic;

namespace CruzarCampo.Models;

/// <summary>
/// Contrato del tablero. Define los métodos críticos que cualquier
/// implementación de tablero debe exponer: consulta de coordenadas,
/// liberación de ocupación y enumeración del contenido.
///
/// La clase <see cref="Tablero"/> implementa este contrato.
/// </summary>
public interface I_Tablero
{
    /// <summary>
    /// Acceso seguro a una casilla por coordenadas. Devuelve null
    /// si las coordenadas están fuera del rango del tablero.
    /// </summary>
    Casilla? Obtener(int fila, int columna);

    /// <summary>
    /// Verifica si las coordenadas dadas caen dentro del tablero.
    /// </summary>
    bool CoordValidas(int fila, int columna);

    /// <summary>
    /// Quita al ocupante de la casilla indicada, si lo hubiera.
    /// </summary>
    void Liberar(int fila, int columna);

    /// <summary>
    /// Enumerador sobre todas las casillas del tablero en orden
    /// natural (fila primero, columna después).
    /// </summary>
    IEnumerable<Casilla> EnumararTodas();
}
