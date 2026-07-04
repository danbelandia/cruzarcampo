namespace CruzarCampo.Models;

/// <summary>
/// Constantes de energía. Mantener centralizadas facilita los tests
/// y cualquier ajuste futuro del balance del juego.
/// </summary>
public static class EnergiaConfig
{
    public const int Inicial = 100;
    public const int Agua = +15;
    public const int Muro = -10;
    public const int Tierra = -5;

    public const int Max = 100;
    public const int Min = 0;

    /// <summary>
    /// Aplica el clamp [Min, Max] a un valor de energía.
    /// </summary>
    public static int Clamp(int valor) => Math.Max(Min, Math.Min(Max, valor));

    /// <summary>
    /// Devuelve el delta de energía asociado al tipo de casilla.
    /// Montania nunca debería llegar aquí (es bloqueada por validación).
    /// </summary>
    public static int DeltaPorTipo(TipoCasilla tipo) => tipo switch
    {
        TipoCasilla.Agua => Agua,
        TipoCasilla.Muro => Muro,
        TipoCasilla.Tierra => Tierra,
        TipoCasilla.Montania => 0,
        _ => 0
    };
}
