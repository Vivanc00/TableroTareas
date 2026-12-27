namespace Componentes.Tareas
{
    /// <summary>Datos de una tarea que se guardan en el archivo JSON.</summary>
    public record DatosTarea(string Titulo, string Descripcion, EstadoTarea Estado);
}
