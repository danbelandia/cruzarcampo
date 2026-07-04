namespace CruzarCampo.Models;

/// <summary>
/// Una casilla del tablero. Mantiene su tipo de terreno original
/// (no se "consume" al pisar) y, opcionalmente, el id del jugador
/// que la ocupa actualmente.
/// </summary>
public class Casilla
{
    public int Fila { get; init; }
    public int Columna { get; init; }

    /// <summary>
    /// Tipo de terreno base. NO cambia cuando un jugador la pisa;
    /// sólo el render se altera visualmente. Al moverse el jugador,
    /// la casilla origen vuelve a dibujarse como su terreno original.
    /// </summary>
    public TipoCasilla Tipo { get; set; }

    /// <summary>
    /// Id del jugador que ocupa la casilla, o null si está libre.
    /// </summary>
    public string? OcupanteId { get; set; }

    public bool EstaLibre => OcupanteId is null;
    public bool EsMontania => Tipo == TipoCasilla.Montania;

    public Casilla(int fila, int columna, TipoCasilla tipo)
    {
        Fila = fila;
        Columna = columna;
        Tipo = tipo;
    }

    public override string ToString() => $"({Fila},{Columna}) {Tipo}";
}
