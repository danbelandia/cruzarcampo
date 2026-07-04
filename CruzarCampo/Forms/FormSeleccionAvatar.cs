using System.Drawing.Drawing2D;
using CruzarCampo.Models;

namespace CruzarCampo.Forms;

/// <summary>
/// Diálogo modal de selección de avatares para los dos jugadores.
/// Impide que Norte y Sur elijan el mismo avatar.
/// </summary>
public class FormSeleccionAvatar : Form
{
    private const int CeldaAvatarPx = 56;
    private const int AvataresPorFila = 3;

    private readonly Button[] _botonesNorte = new Button[CatalogoAvatares.Todos.Count];
    private readonly Button[] _botonesSur   = new Button[CatalogoAvatares.Todos.Count];

    private int _seleccionNorte = -1;
    private int _seleccionSur   = -1;

    private readonly Label _lblEstado = new()
    {
        Dock = DockStyle.Bottom,
        Height = 28,
        TextAlign = ContentAlignment.MiddleCenter,
        Font = new Font("Segoe UI", 10, FontStyle.Bold),
        ForeColor = Color.DarkRed
    };

    private readonly Button _btnAceptar = new() { Text = "Aceptar", Dock = DockStyle.Bottom, Height = 38 };
    private readonly Button _btnCancelar = new() { Text = "Cancelar", Dock = DockStyle.Bottom, Height = 32 };

    public string AvatarNorteKey { get; private set; } = string.Empty;
    public string AvatarSurKey { get; private set; } = string.Empty;

    public FormSeleccionAvatar(string avatarNortePrevio, string avatarSurPrevio)
    {
        Text = "Selección de avatares";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MinimizeBox = false;
        MaximizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(AvataresPorFila * (CeldaAvatarPx + 18) + 40, 360);
        BackColor = Color.FromArgb(250, 250, 250);

        // Pre-seleccionar previos si los hay.
        _seleccionNorte = string.IsNullOrEmpty(avatarNortePrevio) ? -1 : CatalogoAvatares.IndiceDe(avatarNortePrevio);
        _seleccionSur   = string.IsNullOrEmpty(avatarSurPrevio)   ? -1 : CatalogoAvatares.IndiceDe(avatarSurPrevio);

        ConstruirUI();
        ActualizarEstado();

        _btnAceptar.Click += (_, _) => Aceptar();
        _btnCancelar.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        AcceptButton = _btnAceptar;
        CancelButton = _btnCancelar;
    }

    private void ConstruirUI()
    {
        var tituloNorte = new Label
        {
            Text = "Jugador NORTE",
            Font = new Font("Segoe UI", 12, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Top,
            Height = 30
        };
        var tituloSur = new Label
        {
            Text = "Jugador SUR",
            Font = new Font("Segoe UI", 12, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Top,
            Height = 30
        };
        var ayuda = new Label
        {
            Text = "Haga clic en una figura para NORTE y luego otra (distinta) para SUR.",
            Dock = DockStyle.Top,
            Height = 24,
            ForeColor = Color.DimGray,
            TextAlign = ContentAlignment.MiddleCenter
        };

        // Fila de Norte
        var panelNorte = CrearPanelAvatares(_botonesNorte, Lado.Norte);
        // Fila de Sur
        var panelSur   = CrearPanelAvatares(_botonesSur, Lado.Sur);

        Controls.Add(_lblEstado);
        Controls.Add(_btnCancelar);
        Controls.Add(_btnAceptar);
        Controls.Add(panelSur);
        Controls.Add(tituloSur);
        Controls.Add(panelNorte);
        Controls.Add(tituloNorte);
        Controls.Add(ayuda);
    }

    private enum Lado { Norte, Sur }

    private Panel CrearPanelAvatares(Button[] botones, Lado lado)
    {
        var panel = new Panel { Dock = DockStyle.Top, Height = 90, Padding = new Padding(8) };
        var tlp = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = AvataresPorFila,
            RowCount = 1
        };
        for (int i = 0; i < AvataresPorFila; i++)
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / AvataresPorFila));

        for (int i = 0; i < CatalogoAvatares.Todos.Count; i++)
        {
            var btn = new Button
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(4),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                Tag = i
            };
            btn.FlatAppearance.BorderSize = 2;
            btn.FlatAppearance.BorderColor = Color.LightGray;
            btn.Paint += (_, e) =>
            {
                if (btn.Tag is not int idx) return;
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                var avatar = CatalogoAvatares.Todos[idx];
                g.Clear(btn.BackColor);
                AvatarRenderer.DibujarAvatar(g, btn.ClientRectangle, avatar.Key);
            };
            btn.Click += (_, _) => Seleccionar(lado, (int)btn.Tag);
            botones[i] = btn;
            tlp.Controls.Add(btn, i, 0);
        }

        panel.Controls.Add(tlp);
        return panel;
    }

    private void Seleccionar(Lado lado, int indice)
    {
        if (lado == Lado.Norte)
        {
            _seleccionNorte = indice;
        }
        else
        {
            // No se permite repetir el avatar del Norte.
            if (_seleccionNorte == indice)
            {
                _lblEstado.Text = "SUR no puede usar el mismo avatar que NORTE.";
                return;
            }
            _seleccionSur = indice;
        }
        RefrescarSelecciones();
        ActualizarEstado();
    }

    private void RefrescarSelecciones()
    {
        for (int i = 0; i < CatalogoAvatares.Todos.Count; i++)
        {
            _botonesNorte[i].FlatAppearance.BorderColor = (i == _seleccionNorte) ? Color.DodgerBlue : Color.LightGray;
            _botonesNorte[i].FlatAppearance.BorderSize   = (i == _seleccionNorte) ? 4 : 2;
            _botonesSur[i].FlatAppearance.BorderColor   = (i == _seleccionSur)   ? Color.OrangeRed : Color.LightGray;
            _botonesSur[i].FlatAppearance.BorderSize     = (i == _seleccionSur)   ? 4 : 2;
        }
    }

    private void ActualizarEstado()
    {
        if (_seleccionNorte < 0)
            _lblEstado.Text = "Seleccione un avatar para NORTE.";
        else if (_seleccionSur < 0)
            _lblEstado.Text = "Ahora seleccione un avatar distinto para SUR.";
        else
            _lblEstado.Text = "Listo. Presione Aceptar para iniciar.";
        _btnAceptar.Enabled = _seleccionNorte >= 0 && _seleccionSur >= 0;
    }

    private void Aceptar()
    {
        if (_seleccionNorte < 0 || _seleccionSur < 0)
        {
            _lblEstado.Text = "Debe elegir un avatar para cada jugador.";
            return;
        }
        if (_seleccionNorte == _seleccionSur)
        {
            _lblEstado.Text = "Los avatares deben ser distintos.";
            return;
        }
        AvatarNorteKey = CatalogoAvatares.Todos[_seleccionNorte].Key;
        AvatarSurKey   = CatalogoAvatares.Todos[_seleccionSur].Key;
        DialogResult = DialogResult.OK;
        Close();
    }
}
