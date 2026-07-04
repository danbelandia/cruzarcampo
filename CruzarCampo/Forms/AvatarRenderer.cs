using System.Drawing.Drawing2D;
using CruzarCampo.Models;

namespace CruzarCampo.Forms;

/// <summary>
/// Render centralizado de avatares y terrenos sobre un <see cref="Graphics"/>.
/// Dibuja figuras geométricas genéricas en runtime, sin recursos externos.
/// </summary>
public static class AvatarRenderer
{
    // Paleta de terrenos (también usada por el FormPrincipal).
    public static readonly Color ColorMontania = Color.FromArgb(107, 107, 107); // gris oscuro
    public static readonly Color ColorTierra    = Color.FromArgb(200, 168, 120); // beige
    public static readonly Color ColorAgua      = Color.FromArgb(74, 144, 226);  // azul
    public static readonly Color ColorMuro      = Color.FromArgb(139, 115, 85);  // piedra

    // Paleta de avatares.
    private static readonly Color[] _coloresAvatar =
    {
        Color.FromArgb(220,  60,  60),  // A1 rojo
        Color.FromArgb( 80, 170,  90),  // A2 verde
        Color.FromArgb( 70, 130, 220),  // A3 azul
        Color.FromArgb(235, 200,  60),  // A4 amarillo
        Color.FromArgb(150,  90, 200),  // A5 violeta
        Color.FromArgb(235, 130,  50),  // A6 naranja
    };

    /// <summary>
    /// Dibuja un avatar sobre el rectángulo dado, con un pequeño
    /// padding para que la figura no toque los bordes.
    /// </summary>
    public static void DibujarAvatar(Graphics g, Rectangle bounds, string avatarKey)
    {
        int idx = CatalogoAvatares.IndiceDe(avatarKey);
        Color color = _coloresAvatar[idx];
        var inner = Rectangle.Inflate(bounds, -6, -6);

        g.SmoothingMode = SmoothingMode.AntiAlias;

        switch (idx)
        {
            case 0: // Círculo
                using (var b = new SolidBrush(color))
                    g.FillEllipse(b, inner);
                break;
            case 1: // Triángulo equilátero
                DibujarPoligono(g, inner, 3, color, rotacionGrados: 0);
                break;
            case 2: // Cuadrado
                using (var b = new SolidBrush(color))
                    g.FillRectangle(b, inner);
                break;
            case 3: // Rombo (cuadrado rotado 45°)
                DibujarPoligono(g, inner, 4, color, rotacionGrados: 45);
                break;
            case 4: // Estrella de 5 puntas
                DibujarEstrella(g, inner, 5, color);
                break;
            case 5: // Hexágono
                DibujarPoligono(g, inner, 6, color, rotacionGrados: 30);
                break;
        }
    }

    private static void DibujarPoligono(Graphics g, Rectangle bounds, int lados, Color color, double rotacionGrados)
    {
        if (lados < 3) return;
        var cx = bounds.X + bounds.Width / 2f;
        var cy = bounds.Y + bounds.Height / 2f;
        var radio = Math.Min(bounds.Width, bounds.Height) / 2f;
        var pts = new PointF[lados];
        double baseAngulo = rotacionGrados * Math.PI / 180.0;
        for (int i = 0; i < lados; i++)
        {
            double ang = baseAngulo + i * 2 * Math.PI / lados;
            pts[i] = new PointF(
                cx + (float)(radio * Math.Cos(ang)),
                cy + (float)(radio * Math.Sin(ang)));
        }
        using (var b = new SolidBrush(color))
            g.FillPolygon(b, pts);
    }

    private static void DibujarEstrella(Graphics g, Rectangle bounds, int puntas, Color color)
    {
        if (puntas < 3) return;
        var cx = bounds.X + bounds.Width / 2f;
        var cy = bounds.Y + bounds.Height / 2f;
        var radioExt = Math.Min(bounds.Width, bounds.Height) / 2f;
        var radioInt = radioExt * 0.45f;
        var pts = new PointF[puntas * 2];
        for (int i = 0; i < puntas * 2; i++)
        {
            double ang = -Math.PI / 2 + i * Math.PI / puntas;
            float r = (i % 2 == 0) ? radioExt : radioInt;
            pts[i] = new PointF(
                cx + (float)(r * Math.Cos(ang)),
                cy + (float)(r * Math.Sin(ang)));
        }
        using (var b = new SolidBrush(color))
            g.FillPolygon(b, pts);
    }

    /// <summary>
    /// Color de fondo de un terreno.
    /// </summary>
    public static Color ColorPara(TipoCasilla tipo) => tipo switch
    {
        TipoCasilla.Montania => ColorMontania,
        TipoCasilla.Tierra   => ColorTierra,
        TipoCasilla.Agua     => ColorAgua,
        TipoCasilla.Muro     => ColorMuro,
        _ => Color.LightGray
    };
}
