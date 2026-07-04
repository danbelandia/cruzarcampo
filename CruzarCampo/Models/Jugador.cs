namespace CruzarCampo.Models;

/// <summary>
/// Estado y configuración de un jugador. Vive en el motor de juego
/// y se proyecta a la UI mediante suscripción a eventos.
/// </summary>
public class Jugador
{
    public string Id { get; }
    public LadoJugador Lado { get; }
    public string Nombre { get; set; }

    /// <summary>
    /// Clave de avatar elegida. Actúa como índice en el catálogo
    /// de avatares disponibles (catálogo gestionado por la UI).
    /// </summary>
    public string AvatarKey { get; set; } = string.Empty;

    public int Energia { get; set; } = EnergiaConfig.Inicial;
    public (int Fila, int Columna)? Posicion { get; set; }

    /// <summary>
    /// Indica si el jugador ya eligió su casilla inicial.
    /// </summary>
    public bool HaIniciado => Posicion is not null;

    public Jugador(LadoJugador lado, string nombre)
    {
        Id = Guid.NewGuid().ToString();
        Lado = lado;
        Nombre = nombre;
    }
}
