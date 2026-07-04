using System;

namespace CruzarCampo.Logic;

/// <summary>
/// Librería estática de constantes, mensajes y helpers compartidos
/// del juego "Cruzar Campo". Centraliza cadenas de texto, formatos
/// y valores de configuración que de otro modo quedarían dispersos
/// por la UI y la lógica.
/// </summary>
public static class Libreria
{
    // -------- Identidad del juego --------
    public const string NombreJuego = "Cruzar Campo";
    public const string VersionJuego = "1.0.0";

    // -------- Formato de mensajes de UI --------
    public const string FormatoVictoria = "¡¡Gana {0}!!";
    public const string FormatoVictoriaPorAborto = "¡¡Gana {0}!! (partida abortada — gana el más cercano)";
    public const string FormatoPosicionInvalida = "No se puede colocar {0} aquí: {1}";
    public const string FormatoMovimientoInvalido = "Movimiento inválido: {0}";
    public const string FormatoEnergia = "Energía {0}: {1}%";
    public const string FormatoTurno = "Turno: {0}";
    public const string FormatoDistanciaMeta = "Distancia a la meta: {0} casillas";

    // -------- Constantes de configuración de UI --------
    public const int CeldaPx = 48;
    public const int AvatarBoxPx = 80;
    public const int AvatarRenderPx = 64;

    // -------- Títulos --------
    public const string TituloVentanaPrincipal = "Cruzar Campo";
    public const string TituloDialogoAvatares = "Selección de avatares";
    public const string TituloDialogoPosicionInvalida = "Posición inválida";
    public const string TituloDialogoFinPartida = "Fin de partida";

    // -------- Etiquetas de jugadores --------
    public const string EtiquetaNorte = "Norte";
    public const string EtiquetaSur = "Sur";
    public const string EtiquetaTurnoColocando = "Colocando posición inicial";
    public const string EtiquetaTurnoVacio = "—";

    // -------- Helpers --------

    /// <summary>
    /// Formatea el mensaje estándar de victoria.
    /// </summary>
    public static string MensajeVictoria(string nombreGanador)
        => string.Format(FormatoVictoria, nombreGanador);

    /// <summary>
    /// Formatea el mensaje de victoria cuando la partida terminó por aborto.
    /// </summary>
    public static string MensajeVictoriaPorAborto(string nombreGanador)
        => string.Format(FormatoVictoriaPorAborto, nombreGanador);

    /// <summary>
    /// Mensaje estándar cuando un jugador intenta ocupar una casilla
    /// que no le está permitida como posición inicial.
    /// </summary>
    public static string MensajePosicionInvalida(string nombreJugador, string motivo)
        => string.Format(FormatoPosicionInvalida, nombreJugador, motivo);

    /// <summary>
    /// Mensaje estándar cuando un movimiento es rechazado.
    /// </summary>
    public static string MensajeMovimientoInvalido(string motivo)
        => string.Format(FormatoMovimientoInvalido, motivo);

    /// <summary>
    /// Etiqueta de barra de energía: "Energía Norte: 85%".
    /// </summary>
    public static string EtiquetaEnergia(string nombreJugador, int energia)
        => string.Format(FormatoEnergia, nombreJugador, energia);

    /// <summary>
    /// Etiqueta de turno: "Turno: Norte" o "Turno: —".
    /// </summary>
    public static string EtiquetaTurno(string nombreJugador)
        => string.Format(FormatoTurno, string.IsNullOrEmpty(nombreJugador) ? EtiquetaTurnoVacio : nombreJugador);
}
