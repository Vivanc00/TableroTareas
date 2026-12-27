using System.ComponentModel;
using System.IO;
using System.Text.Json;
using System.Windows;

namespace AppTablero
{
    /// <summary>
    /// Ventana principal: usa el TableroTareas de la biblioteca Componentes.Tareas.
    /// Las tareas se cargan al abrir la ventana y se guardan al cerrarla.
    /// </summary>
    public partial class MainWindow : Window
    {
        // El archivo queda en la misma carpeta que el ejecutable
        private static readonly string RutaTareas = Path.Combine(AppContext.BaseDirectory, "tareas.json");

        public MainWindow()
        {
            InitializeComponent();
            CargarTareas();
            txtTitulo.Focus();
        }

        private void btnAnadir_Click(object sender, RoutedEventArgs e)
        {
            string titulo = txtTitulo.Text.Trim();
            if (titulo == "")
            {
                MessageBox.Show(this, "Escribe un título para la tarea.", Title, MessageBoxButton.OK, MessageBoxImage.Information);
                txtTitulo.Focus();
                return;
            }

            tablero.AgregarTarea(titulo, txtDescripcion.Text.Trim());
            txtTitulo.Clear();
            txtDescripcion.Clear();
            txtTitulo.Focus();
        }

        private void CargarTareas()
        {
            if (!File.Exists(RutaTareas)) return;

            try
            {
                tablero.Cargar(RutaTareas);
            }
            catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
            {
                MessageBox.Show($"No se han podido cargar las tareas guardadas:\n{ex.Message}", Title,
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Window_Closing(object? sender, CancelEventArgs e)
        {
            try
            {
                tablero.Guardar(RutaTareas);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // Si no se puede guardar, se pregunta antes de cerrar para no perder las tareas
                e.Cancel = MessageBox.Show(this, $"No se han podido guardar las tareas:\n{ex.Message}\n\n¿Cerrar de todas formas?",
                    Title, MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.No;
            }
        }
    }
}
