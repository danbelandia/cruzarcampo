using System.Drawing.Drawing2D;
using CruzarCampo.Helpers;
using CruzarCampo.Logic;
using CruzarCampo.Models;

namespace CruzarCampo.Forms;

/// <summary>
/// Form principal: contiene la grilla 12x12, el panel de estado y los
/// botones de control. Toda la lógica de juego se delega al MotorJuego.
/// </summary>
public class FormPrincipal : Form
{
    private const int CeldaPx = Libreria.CeldaPx;

    private readonly MotorJuego _motor;
    private readonly RandomMapGenerator _generador;
    private string _avatarNorte = string.Empty;
    private string _avatarSur = string.Empty;

    /// <summary>
    /// Si está activo, el render de cada celda ignora el terreno y dibuja
    /// el avatar del ganador (modo victoria).
    /// </summary>
    private bool _modoVictoria;
    private string _avatarGanador = string.Empty;

    // UI
    private readonly TableLayoutPanel _tableroGrid = new() { ColumnCount = Tablero.Tamanio, RowCount = Tablero.Tamanio };
    private readonly Button[,] _botones = new Button[Tablero.Tamanio, Tablero.Tamanio];

    private readonly Panel _panelEstado = new() { Dock = DockStyle.Right, Width = 260, Padding = new Padding(12) };
    private readonly ProgressBar _energiaNorte = new() { Minimum = 0, Maximum = 100, Value = 100, Dock = DockStyle.Top, Height = 22 };
    private readonly Label _lblEnergiaNorte = new() { Dock = DockStyle.Top, Height = 24, Text = Libreria.EtiquetaEnergia(Libreria.EtiquetaNorte, 100), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
    private readonly PictureBox _avatarNorteBox = new() { Dock = DockStyle.Top, Height = Libreria.AvatarBoxPx, SizeMode = PictureBoxSizeMode.CenterImage, BackColor = Color.WhiteSmoke };
    private readonly Label _lblNombreNorte = new() { Dock = DockStyle.Top, Height = 24, Text = Libreria.EtiquetaNorte, Font = new Font("Segoe UI", 11, FontStyle.Bold), TextAlign = ContentAlignment.MiddleCenter };

    private readonly ProgressBar _energiaSur = new() { Minimum = 0, Maximum = 100, Value = 100, Dock = DockStyle.Top, Height = 22 };
    private readonly Label _lblEnergiaSur = new() { Dock = DockStyle.Top, Height = 24, Text = Libreria.EtiquetaEnergia(Libreria.EtiquetaSur, 100), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
    private readonly PictureBox _avatarSurBox = new() { Dock = DockStyle.Top, Height = Libreria.AvatarBoxPx, SizeMode = PictureBoxSizeMode.CenterImage, BackColor = Color.WhiteSmoke };
    private readonly Label _lblNombreSur = new() { Dock = DockStyle.Top, Height = 24, Text = Libreria.EtiquetaSur, Font = new Font("Segoe UI", 11, FontStyle.Bold), TextAlign = ContentAlignment.MiddleCenter };

    private readonly Label _lblTurno = new() { Dock = DockStyle.Top, Height = 32, Text = "Turno: —", Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Color.DarkSlateBlue, TextAlign = ContentAlignment.MiddleCenter };
    private readonly Label _lblInstrucciones = new() { Dock = DockStyle.Fill, Text = "Presione Iniciar para comenzar.", Font = new Font("Segoe UI", 9), ForeColor = Color.DimGray, TextAlign = ContentAlignment.TopLeft };

    private readonly Button _btnIniciar    = new() { Text = "Iniciar",    Dock = DockStyle.Top, Height = 36 };
    private readonly Button _btnAbortar    = new() { Text = "Abortar",    Dock = DockStyle.Top, Height = 36 };
    private readonly Button _btnReiniciar  = new() { Text = "Reiniciar",  Dock = DockStyle.Top, Height = 36 };
    private readonly Button _btnFinalizar  = new() { Text = "Finalizar",  Dock = DockStyle.Top, Height = 36, BackColor = Color.IndianRed, ForeColor = Color.White };

    public FormPrincipal()
    {
        Text = Libreria.TituloVentanaPrincipal;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(Tablero.Tamanio * CeldaPx + 260, Tablero.Tamanio * CeldaPx);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        BackColor = Color.FromArgb(245, 245, 245);

        _motor = new MotorJuego();
        _generador = new RandomMapGenerator();

        ConstruirTablero();
        ConstruirPanelEstado();
        ConectarEventos();
        AplicarEstadoBotones();
    }

    // ----------------- Construcción de UI -----------------

    private void ConstruirTablero()
    {
        _tableroGrid.Dock = DockStyle.Left;
        _tableroGrid.Width = Tablero.Tamanio * CeldaPx;
        _tableroGrid.Height = Tablero.Tamanio * CeldaPx;
        _tableroGrid.Margin = new Padding(0);
        _tableroGrid.Padding = new Padding(0);
        _tableroGrid.BackColor = Color.Black;
        for (int f = 0; f < Tablero.Tamanio; f++)
        {
            _tableroGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, CeldaPx));
            _tableroGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, CeldaPx));
        }

        for (int f = 0; f < Tablero.Tamanio; f++)
        {
            for (int c = 0; c < Tablero.Tamanio; c++)
            {
                var btn = new Button
                {
                    Dock = DockStyle.Fill,
                    Margin = new Padding(0),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = AvatarRenderer.ColorPara(TipoCasilla.Tierra),
                    Tag = (f, c)
                };
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.BorderColor = Color.Black;
                btn.Paint += Boton_Paint;
                btn.Click += Boton_Click;
                _botones[f, c] = btn;
                _tableroGrid.Controls.Add(btn, c, f);
            }
        }

        Controls.Add(_tableroGrid);
    }

    private void ConstruirPanelEstado()
    {
        var contenedor = new Panel { Dock = DockStyle.Fill, Padding = new Padding(8) };

        // Orden visual: Norte arriba, Sur abajo, turno, instrucciones, botones.
        // Como Dock=Top apila en orden inverso, agregamos al revés.
        _panelEstado.Controls.Add(_btnFinalizar);
        _panelEstado.Controls.Add(_btnReiniciar);
        _panelEstado.Controls.Add(_btnAbortar);
        _panelEstado.Controls.Add(_btnIniciar);

        _panelEstado.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 8 });
        _panelEstado.Controls.Add(_lblInstrucciones);

        _panelEstado.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 8 });
        _panelEstado.Controls.Add(_lblTurno);

        _panelEstado.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 8 });
        _panelEstado.Controls.Add(_lblEnergiaSur);
        _panelEstado.Controls.Add(_energiaSur);
        _panelEstado.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 6 });
        _panelEstado.Controls.Add(_avatarSurBox);
        _panelEstado.Controls.Add(_lblNombreSur);

        _panelEstado.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 16 });
        _panelEstado.Controls.Add(_lblEnergiaNorte);
        _panelEstado.Controls.Add(_energiaNorte);
        _panelEstado.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 6 });
        _panelEstado.Controls.Add(_avatarNorteBox);
        _panelEstado.Controls.Add(_lblNombreNorte);

        contenedor.Controls.Add(_panelEstado);
        Controls.Add(contenedor);
    }

    // ----------------- Eventos del motor -----------------

    private void ConectarEventos()
    {
        _motor.EstadoCambiado += (_, e) => { AplicarEstadoBotones(); ActualizarTurno(); };
        _motor.TurnoCambiado += (_, e) => ActualizarTurno();
        _motor.EnergiaCambiada += (_, e) => ActualizarEnergia(e.Lado, e.Energia);
        _motor.CasillaActualizada += (_, e) => RefrescarCasilla(e.Fila, e.Columna);
        _motor.Victoria += (_, e) => OnVictoria(e.Ganador, e.PorAborto);

        _btnIniciar.Click += (_, _) => IniciarPartida();
        _btnAbortar.Click += (_, _) => _motor.Abortar();
        _btnReiniciar.Click += (_, _) => IniciarPartida();
        _btnFinalizar.Click += (_, _) => Close();
    }

    // ----------------- Acciones de botones -----------------

    private void IniciarPartida()
    {
        // Limpiar modo victoria al iniciar/reiniciar.
        _modoVictoria = false;
        _avatarGanador = string.Empty;

        // Selección de avatares (si no hay previos o si se reinicia).
        using (var dlg = new FormSeleccionAvatar(_avatarNorte, _avatarSur))
        {
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            _avatarNorte = dlg.AvatarNorteKey;
            _avatarSur = dlg.AvatarSurKey;
        }

        _motor.Norte.AvatarKey = _avatarNorte;
        _motor.Sur.AvatarKey = _avatarSur;

        _avatarNorteBox.Image?.Dispose();
        _avatarSurBox.Image?.Dispose();
        _avatarNorteBox.Image = GenerarBitmapAvatar(_avatarNorte, 64);
        _avatarSurBox.Image   = GenerarBitmapAvatar(_avatarSur, 64);

        _motor.Iniciar(_generador);
        _lblInstrucciones.Text = "Seleccione la posición inicial del Norte (fila 0) y del Sur (fila 11).";
    }

    // ----------------- Render y clic de celda -----------------

    private void Boton_Click(object? sender, EventArgs e)
    {
        if (_modoVictoria) return; // no permitir clicks tras finalizar
        if (sender is not Button btn || btn.Tag is not ValueTuple<int, int> pos) return;
        var (f, c) = pos;

        if (_motor.Estado == EstadoPartida.ColocandoInicial)
        {
            IntentarColocacionInicial(f, c);
        }
        else if (_motor.Estado == EstadoPartida.EnJuego)
        {
            IntentarMovimiento(f, c);
        }
    }

    private void IntentarColocacionInicial(int f, int c)
    {
        Jugador objetivo = !_motor.Norte.HaIniciado
            ? _motor.Norte
            : (_motor.Sur.HaIniciado ? _motor.Norte : _motor.Sur);

        var resultado = _motor.IntentarPosicionInicial(objetivo, (f, c));
        if (resultado != ValidadorMovimiento.Resultado.Ok)
        {
            MessageBox.Show(this, Libreria.MensajePosicionInvalida(objetivo.Nombre, resultado.ToString()),
                Libreria.TituloDialogoPosicionInvalida, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (_motor.Norte.HaIniciado && _motor.Sur.HaIniciado)
        {
            _lblInstrucciones.Text = "Partida en curso. Turno del jugador resaltado.";
        }
        else
        {
            _lblInstrucciones.Text = "Seleccione la posición inicial del otro jugador.";
        }
    }

    private void IntentarMovimiento(int f, int c)
    {
        var resultado = _motor.IntentarMovimiento((f, c));
        if (resultado != ValidadorMovimiento.Resultado.Ok)
        {
            _lblInstrucciones.Text = Libreria.MensajeMovimientoInvalido(resultado.ToString());
        }
    }

    // ----------------- Pintado de celdas -----------------

    private void Boton_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is not Button btn || btn.Tag is not ValueTuple<int, int> pos) return;
        var (f, c) = pos;
        var casilla = _motor.Tablero[f, c];
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        // MODO VICTORIA: ignorar terreno, dibujar avatar del ganador.
        if (_modoVictoria)
        {
            g.Clear(AvatarRenderer.ColorPara(TipoCasilla.Tierra));
            if (!string.IsNullOrEmpty(_avatarGanador))
            {
                AvatarRenderer.DibujarAvatar(g, btn.ClientRectangle, _avatarGanador);
            }
            return;
        }

        // Fondo: terreno base.
        using (var b = new SolidBrush(AvatarRenderer.ColorPara(casilla.Tipo)))
        {
            g.FillRectangle(b, btn.ClientRectangle);
        }

        // Si está ocupada por un jugador, dibujar su avatar.
        if (casilla.OcupanteId is not null)
        {
            string? avatarKey = null;
            if (casilla.OcupanteId == _motor.Norte.Id) avatarKey = _motor.Norte.AvatarKey;
            else if (casilla.OcupanteId == _motor.Sur.Id) avatarKey = _motor.Sur.AvatarKey;

            if (!string.IsNullOrEmpty(avatarKey))
            {
                AvatarRenderer.DibujarAvatar(g, btn.ClientRectangle, avatarKey);
            }
        }

        // Resaltado de movimientos válidos (verde) o posición inicial elegible (celeste).
        if (DebeResaltar(f, c, out Color borde))
        {
            using (var pen = new Pen(borde, 3))
                g.DrawRectangle(pen, 1, 1, btn.Width - 3, btn.Height - 3);
        }
    }

    private bool DebeResaltar(int f, int c, out Color borde)
    {
        borde = Color.Transparent;
        if (_motor.Estado == EstadoPartida.ColocandoInicial)
        {
            var objetivo = !_motor.Norte.HaIniciado ? _motor.Norte : _motor.Sur;
            if (ValidadorMovimiento.ValidarPosicionInicial(_motor.Tablero, objetivo, (f, c))
                == ValidadorMovimiento.Resultado.Ok)
            {
                borde = Color.DeepSkyBlue;
                return true;
            }
        }
        else if (_motor.Estado == EstadoPartida.EnJuego)
        {
            var jugador = _motor.JugadorActual;
            var rival = _motor.RivalActual;
            if (jugador.Posicion is { } p
                && (Math.Abs(f - p.Fila) + Math.Abs(c - p.Columna)) == 1
                && ValidadorMovimiento.Validar(_motor.Tablero, jugador, rival, (f, c))
                    == ValidadorMovimiento.Resultado.Ok)
            {
                borde = Color.LimeGreen;
                return true;
            }
        }
        return false;
    }

    // ----------------- Refresco selectivo -----------------

    private void RefrescarCasilla(int f, int c)
    {
        if (_botones[f, c] is { } btn) btn.Invalidate();
    }

    private void RefrescarTableroCompleto()
    {
        for (int f = 0; f < Tablero.Tamanio; f++)
        {
            for (int c = 0; c < Tablero.Tamanio; c++)
            {
                _botones[f, c]?.Invalidate();
            }
        }
    }

    // ----------------- Estado y barras -----------------

    private void ActualizarEnergia(LadoJugador lado, int energia)
    {
        if (lado == LadoJugador.Norte)
        {
            _energiaNorte.Value = energia;
            _lblEnergiaNorte.Text = Libreria.EtiquetaEnergia(Libreria.EtiquetaNorte, energia);
        }
        else
        {
            _energiaSur.Value = energia;
            _lblEnergiaSur.Text = Libreria.EtiquetaEnergia(Libreria.EtiquetaSur, energia);
        }
    }

    private void ActualizarTurno()
    {
        string texto = _motor.Estado switch
        {
            EstadoPartida.Inicial => Libreria.EtiquetaTurno(string.Empty),
            EstadoPartida.ColocandoInicial => Libreria.EtiquetaTurno(Libreria.EtiquetaTurnoColocando),
            EstadoPartida.Finalizada => Libreria.EtiquetaTurno(string.Empty),
            EstadoPartida.EnJuego => Libreria.EtiquetaTurno(
                _motor.TurnoActual == LadoJugador.Norte ? Libreria.EtiquetaNorte : Libreria.EtiquetaSur),
            _ => Libreria.EtiquetaTurno(string.Empty)
        };
        _lblTurno.Text = texto;
        RefrescarTableroCompleto();
    }

    private void AplicarEstadoBotones()
    {
        bool enJuegoOColocando = _motor.Estado is EstadoPartida.ColocandoInicial or EstadoPartida.EnJuego;
        _btnIniciar.Enabled = !enJuegoOColocando;
        _btnAbortar.Enabled = enJuegoOColocando;
        _btnReiniciar.Enabled = true;
    }

    // ----------------- Victoria -----------------

    private void OnVictoria(Jugador ganador, bool porAborto)
    {
        _modoVictoria = true;
        _avatarGanador = ganador.AvatarKey;

        RefrescarTableroCompleto();

        string nombreAvatar = string.IsNullOrEmpty(ganador.AvatarKey)
            ? ganador.Nombre
            : CatalogoAvatares.ObtenerPorIndice(CatalogoAvatares.IndiceDe(ganador.AvatarKey)).Nombre;
        string mensaje = porAborto
            ? Libreria.MensajeVictoriaPorAborto(nombreAvatar)
            : Libreria.MensajeVictoria(nombreAvatar);
        MessageBox.Show(this, mensaje,
            Libreria.TituloDialogoFinPartida, MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private static Bitmap GenerarBitmapAvatar(string avatarKey, int size)
    {
        var bmp = new Bitmap(size, size);
        using (var g = Graphics.FromImage(bmp))
        {
            g.Clear(Color.White);
            AvatarRenderer.DibujarAvatar(g, new Rectangle(0, 0, size, size), avatarKey);
        }
        return bmp;
    }
}
