namespace CruzarCampo.Models;

/// <summary>
/// Tipos de casilla del tablero. El orden importa para iteración de
/// distribución aleatoria uniforme en el generador de mapa.
/// </summary>
public enum TipoCasilla
{
    Tierra = 0,
    Agua = 1,
    Muro = 2,
    Montania = 3
}
