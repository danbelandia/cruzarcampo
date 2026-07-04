using CruzarCampo.Helpers;
using CruzarCampo.Models;

namespace CruzarCampo.Logic;

/// <summary>
/// Estado lógico de la partida. La UI lo consume para decidir qué
/// habilitar (clics en tablero, botones de control, etc.).
/// </summary>
public enum EstadoPartida
{
    Inicial,         // Antes de Iniciar
    ColocandoInicial,// Esperando posición inicial de ambos jugadores
    EnJuego,         // Turnos activos
    Finalizada       // Alguien ganó o se abortó
}

/// <summary>
/// Evento de cambio genérico: el motor publica y la UI escucha.
/// Se mantienen tipos concretos para evitar reflexión y mejorar DX.
/// </summary>
public class EnergiaCambiadaEventArgs : EventArgs
{
    public LadoJugador Lado { get; init; }
    public int Energia { get; init; }
}

public class TurnoCambiadoEventArgs : EventArgs
{
    public LadoJugador TurnoActual { get; init; }
}

public class EstadoCambiadoEventArgs : EventArgs
{
    public EstadoPartida Estado { get; init; }
}

public class VictoriaEventArgs : EventArgs
{
    public required Jugador Ganador { get; init; }
    public bool PorAborto { get; init; }
}

/// <summary>
/// Orquesta la partida: gestiona jugadores, turnos, validaciones
/// y delega las reglas a ValidadorMovimiento y EvaluadorVictoria.
///
/// Es 100% agnóstico de UI: la UI pregunta y reacciona a eventos.
/// </summary>
public class MotorJuego
{
    public Tablero Tablero { get; }
    public Jugador Norte { get; }
    public Jugador Sur { get; }

    public EstadoPartida Estado { get; private set; } = EstadoPartida.Inicial;
    public LadoJugador TurnoActual { get; private set; } = LadoJugador.Norte;

    public event EventHandler<EstadoCambiadoEventArgs>? EstadoCambiado;
    public event EventHandler<TurnoCambiadoEventArgs>? TurnoCambiado;
    public event EventHandler<EnergiaCambiadaEventArgs>? EnergiaCambiada;
    public event EventHandler<CasillaActualizadaEventArgs>? CasillaActualizada;
    public event EventHandler<VictoriaEventArgs>? Victoria;

    public MotorJuego()
    {
        Tablero = new Tablero();
        Norte = new Jugador(LadoJugador.Norte, "Norte");
        Sur = new Jugador(LadoJugador.Sur, "Sur");
    }

    // -------- Inicialización --------

    /// <summary>
    /// Inicia una partida: regenera el mapa, resetea energías y
    /// transiciona a ColocandoInicial. Llamado por el botón Iniciar.
    /// </summary>
    public void Iniciar(RandomMapGenerator generador)
    {
        if (generador is null) throw new ArgumentNullException(nameof(generador));

        generador.Generar(Tablero);
        ResetearJugadores();
        TurnoActual = LadoJugador.Norte;
        Estado = EstadoPartida.ColocandoInicial;

        PublicarEstado();
        PublicarTurno();
        PublicarEnergia(LadoJugador.Norte);
        PublicarEnergia(LadoJugador.Sur);

        // Notificar repintado completo del tablero.
        PublicarTodasLasCasillas();
    }

    /// <summary>
    /// Reinicia con un mapa nuevo. Igual a Iniciar pero llamado por
    /// el botón Reiniciar en cualquier momento, incluso tras victoria.
    /// </summary>
    public void Reiniciar(RandomMapGenerator generador) => Iniciar(generador);

    private void ResetearJugadores()
    {
        Norte.Energia = EnergiaConfig.Inicial;
        Sur.Energia = EnergiaConfig.Inicial;
        Norte.Posicion = null;
        Sur.Posicion = null;
    }

    // -------- Selección inicial --------

    public ValidadorMovimiento.Resultado IntentarPosicionInicial(Jugador jugador, (int Fila, int Columna) destino)
    {
        if (Estado != EstadoPartida.ColocandoInicial)
            return ValidadorMovimiento.Resultado.PosicionInicialNoValida;

        var resultado = ValidadorMovimiento.ValidarPosicionInicial(Tablero, jugador, destino);
        if (resultado != ValidadorMovimiento.Resultado.Ok) return resultado;

        jugador.Posicion = destino;
        Tablero[destino.Fila, destino.Columna].OcupanteId = jugador.Id;
        PublicarCasilla(destino.Fila, destino.Columna);

        // Si ambos ya eligieron, arrancan los turnos.
        if (Norte.HaIniciado && Sur.HaIniciado)
        {
            Estado = EstadoPartida.EnJuego;
            TurnoActual = LadoJugador.Norte;
            PublicarEstado();
            PublicarTurno();
        }
        return resultado;
    }

    // -------- Turnos --------

    public Jugador JugadorActual => TurnoActual == LadoJugador.Norte ? Norte : Sur;
    public Jugador? RivalActual => TurnoActual == LadoJugador.Norte ? Sur : Norte;

    /// <summary>
    /// Intenta un movimiento del jugador en turno. Devuelve Ok o motivo.
    /// Si el movimiento es Ok, aplica delta de energía, alterna turno,
    /// evalúa victoria.
    /// </summary>
    public ValidadorMovimiento.Resultado IntentarMovimiento((int Fila, int Columna) destino)
    {
        if (Estado != EstadoPartida.EnJuego)
            return ValidadorMovimiento.Resultado.PosicionInicialNoValida;

        var jugador = JugadorActual;
        var rival = RivalActual;
        var resultado = ValidadorMovimiento.Validar(Tablero, jugador, rival, destino);
        if (resultado != ValidadorMovimiento.Resultado.Ok) return resultado;

        // Liberar origen.
        if (jugador.Posicion is { } origen)
        {
            Tablero.Liberar(origen.Fila, origen.Columna);
            PublicarCasilla(origen.Fila, origen.Columna);
        }

        // Ocupar destino.
        jugador.Posicion = destino;
        Tablero[destino.Fila, destino.Columna].OcupanteId = jugador.Id;
        PublicarCasilla(destino.Fila, destino.Columna);

        // Aplicar energía.
        var delta = EnergiaConfig.DeltaPorTipo(Tablero[destino.Fila, destino.Columna].Tipo);
        jugador.Energia = EnergiaConfig.Clamp(jugador.Energia + delta);
        PublicarEnergia(jugador.Lado);

        // ¿Ganó?
        if (EvaluadorVictoria.HaLlegado(jugador))
        {
            Estado = EstadoPartida.Finalizada;
            PublicarEstado();
            Victoria?.Invoke(this, new VictoriaEventArgs { Ganador = jugador, PorAborto = false });
            return resultado;
        }

        // Si el rival ya está en 0 y el actual también, fin por aborto implícito
        // (regla: si ambos están en 0, sigue alternando hasta victoria; lo dejamos correr).

        AlternarTurno();
        return resultado;
    }

    private void AlternarTurno()
    {
        TurnoActual = TurnoActual == LadoJugador.Norte ? LadoJugador.Sur : LadoJugador.Norte;
        PublicarTurno();
    }

    // -------- Abortar --------

    /// <summary>
    /// Aborta la partida. Si nadie llegó, gana quien esté más cerca
    /// de su meta. Si nadie se había posicionado aún, no hay ganador.
    /// </summary>
    public void Abortar()
    {
        if (Estado == EstadoPartida.Finalizada) return;

        if (!Norte.HaIniciado && !Sur.HaIniciado)
        {
            // No hay posiciones: tratar como finalizada sin ganador.
            Estado = EstadoPartida.Finalizada;
            PublicarEstado();
            return;
        }

        var ganador = EvaluadorVictoria.DeterminarGanadorPorAborto(Norte, Sur);
        Estado = EstadoPartida.Finalizada;
        PublicarEstado();
        if (ganador is not null)
        {
            Victoria?.Invoke(this, new VictoriaEventArgs { Ganador = ganador, PorAborto = true });
        }
    }

    // -------- Helpers de notificación --------

    private void PublicarEstado()
        => EstadoCambiado?.Invoke(this, new EstadoCambiadoEventArgs { Estado = Estado });

    private void PublicarTurno()
        => TurnoCambiado?.Invoke(this, new TurnoCambiadoEventArgs { TurnoActual = TurnoActual });

    private void PublicarEnergia(LadoJugador lado)
    {
        var j = lado == LadoJugador.Norte ? Norte : Sur;
        EnergiaCambiada?.Invoke(this, new EnergiaCambiadaEventArgs { Lado = lado, Energia = j.Energia });
    }

    private void PublicarCasilla(int f, int c)
        => CasillaActualizada?.Invoke(this, new CasillaActualizadaEventArgs { Fila = f, Columna = c });

    private void PublicarTodasLasCasillas()
    {
        for (int f = 0; f < Tablero.Tamanio; f++)
        {
            for (int c = 0; c < Tablero.Tamanio; c++)
            {
                PublicarCasilla(f, c);
            }
        }
    }
}

/// <summary>
/// Argumentos de actualización de una casilla individual.
/// Se publica cuando el motor cambia el contenido lógico de una celda.
/// </summary>
public class CasillaActualizadaEventArgs : EventArgs
{
    public int Fila { get; init; }
    public int Columna { get; init; }
}
