namespace CruzarCampo.Models;

/// <summary>
/// Catálogo cerrado de avatares disponibles. Cada avatar se identifica
/// por una clave (ej. "A1") y tiene un nombre legible. El render
/// concreto lo hace <see cref="Forms.AvatarRenderer"/> dibujando
/// figuras geométricas — NO se referencian marcas registradas ni
/// personajes con copyright.
/// </summary>
public static class CatalogoAvatares
{
    public record Avatar(string Key, string Nombre);

    /// <summary>
    /// Las 6 opciones del juego. Se accede por índice en el render.
    /// </summary>
    public static readonly IReadOnlyList<Avatar> Todos = new[]
    {
        new Avatar("A1", "Círculo Rojo"),
        new Avatar("A2", "Triángulo Verde"),
        new Avatar("A3", "Cuadrado Azul"),
        new Avatar("A4", "Rombo Amarillo"),
        new Avatar("A5", "Estrella Violeta"),
        new Avatar("A6", "Hexágono Naranja")
    };

    public static Avatar ObtenerPorIndice(int indice)
        => Todos[Math.Clamp(indice, 0, Todos.Count - 1)];

    public static int IndiceDe(string key)
    {
        for (int i = 0; i < Todos.Count; i++)
        {
            if (Todos[i].Key == key) return i;
        }
        return 0;
    }
}
