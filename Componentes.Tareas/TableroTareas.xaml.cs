using System.ComponentModel;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Unicode;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace Componentes.Tareas
{
    /// <summary>
    /// Tablero Kanban de tres columnas (Pendiente, En proceso y Hecho) formado por TarjetaTarea.
    /// </summary>
    [Description("Tablero de tareas con las columnas Pendiente, En proceso y Hecho.")]
    public partial class TableroTareas : UserControl
    {
        private static readonly JsonSerializerOptions OpcionesJson = new()
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),   // tildes y eñes legibles en el archivo
            Converters = { new JsonStringEnumConverter() }   // guarda "Pendiente" en vez de 0
        };

        // Paneles en el mismo orden que el enum EstadoTarea
        private readonly StackPanel[] paneles;

        // Tarjeta sobre la que se ha pulsado el ratón y punto donde se pulsó (para arrastrar)
        private TarjetaTarea? tarjetaPulsada;
        private Point puntoInicial;

        public TableroTareas()
        {
            InitializeComponent();
            paneles = [panelPendiente, panelEnProceso, panelHecho];
        }

        // ------------------------------------------------------------------
        // Métodos públicos
        // ------------------------------------------------------------------

        /// <summary>Añade una tarea nueva en la columna «Pendiente».</summary>
        public void AgregarTarea(string titulo, string descripcion) =>
            AgregarTarjeta(titulo, descripcion, EstadoTarea.Pendiente);

        /// <summary>Guarda todas las tareas del tablero en un archivo JSON.</summary>
        public void Guardar(string ruta)
        {
            var tareas = paneles
                .SelectMany(panel => panel.Children.OfType<TarjetaTarea>())
                .Select(t => new DatosTarea(t.Titulo, t.Descripcion, t.Estado));

            File.WriteAllText(ruta, JsonSerializer.Serialize(tareas, OpcionesJson));
        }

        /// <summary>Sustituye las tareas del tablero por las del archivo JSON.</summary>
        public void Cargar(string ruta)
        {
            // Se lee todo antes de vaciar: si el archivo está mal, el tablero se queda como estaba
            var tareas = JsonSerializer.Deserialize<List<DatosTarea>>(File.ReadAllText(ruta), OpcionesJson) ?? [];

            foreach (var panel in paneles) panel.Children.Clear();
            foreach (var t in tareas) AgregarTarjeta(t.Titulo, t.Descripcion, t.Estado);
        }

        // ------------------------------------------------------------------
        // Gestión de las tarjetas
        // ------------------------------------------------------------------

        private void AgregarTarjeta(string titulo, string descripcion, EstadoTarea estado)
        {
            var tarjeta = new TarjetaTarea
            {
                Titulo = titulo,
                Descripcion = descripcion,
                Estado = estado,
                Margin = new Thickness(8, 8, 8, 0)
            };

            tarjeta.AvanzarSolicitado += Tarjeta_AvanzarSolicitado;
            tarjeta.EliminarSolicitado += Tarjeta_EliminarSolicitado;
            tarjeta.PreviewMouseLeftButtonDown += Tarjeta_PreviewMouseLeftButtonDown;
            tarjeta.MouseMove += Tarjeta_MouseMove;

            paneles[(int)estado].Children.Add(tarjeta);
        }

        private void MoverTarjeta(TarjetaTarea tarjeta, EstadoTarea destino)
        {
            paneles[(int)tarjeta.Estado].Children.Remove(tarjeta);
            tarjeta.Estado = destino;
            paneles[(int)destino].Children.Add(tarjeta);
        }

        private void Tarjeta_AvanzarSolicitado(object sender, RoutedEventArgs e)
        {
            var tarjeta = (TarjetaTarea)sender;
            if (tarjeta.Estado != EstadoTarea.Hecho)
                MoverTarjeta(tarjeta, tarjeta.Estado + 1);
        }

        private void Tarjeta_EliminarSolicitado(object sender, RoutedEventArgs e)
        {
            var tarjeta = (TarjetaTarea)sender;
            paneles[(int)tarjeta.Estado].Children.Remove(tarjeta);
        }

        // ------------------------------------------------------------------
        // Arrastrar y soltar
        // ------------------------------------------------------------------

        private void Tarjeta_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            // Si se pulsa un botón de la tarjeta no se inicia el arrastre
            tarjetaPulsada = EstaEnBoton(e.OriginalSource) ? null : (TarjetaTarea)sender;
            puntoInicial = e.GetPosition(this);
        }

        private void Tarjeta_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton != MouseButtonState.Pressed || sender != tarjetaPulsada) return;

            // Se espera a que el ratón se mueva un poco para no confundir un clic con un arrastre
            Vector recorrido = e.GetPosition(this) - puntoInicial;
            if (Math.Abs(recorrido.X) < SystemParameters.MinimumHorizontalDragDistance &&
                Math.Abs(recorrido.Y) < SystemParameters.MinimumVerticalDragDistance) return;

            var tarjeta = tarjetaPulsada;
            tarjetaPulsada = null;
            tarjeta.Opacity = 0.5;
            DragDrop.DoDragDrop(tarjeta, new DataObject(typeof(TarjetaTarea), tarjeta), DragDropEffects.Move);
            tarjeta.Opacity = 1;
        }

        private void Columna_DragOver(object sender, DragEventArgs e)
        {
            e.Effects = TarjetaArrastrada(e) != null ? DragDropEffects.Move : DragDropEffects.None;
            e.Handled = true;
        }

        private void Columna_Drop(object sender, DragEventArgs e)
        {
            var destino = (EstadoTarea)((FrameworkElement)sender).Tag;
            if (TarjetaArrastrada(e) is { } tarjeta && tarjeta.Estado != destino)
                MoverTarjeta(tarjeta, destino);
            e.Handled = true;
        }

        /// <summary>Devuelve la tarjeta arrastrada, o null si lo que se arrastra no es de este tablero.</summary>
        private TarjetaTarea? TarjetaArrastrada(DragEventArgs e) =>
            e.Data.GetData(typeof(TarjetaTarea)) is TarjetaTarea tarjeta &&
            paneles[(int)tarjeta.Estado].Children.Contains(tarjeta) ? tarjeta : null;

        private static bool EstaEnBoton(object origen)
        {
            var elemento = origen as DependencyObject;
            while (elemento is Visual and not TarjetaTarea)
            {
                if (elemento is ButtonBase) return true;
                elemento = VisualTreeHelper.GetParent(elemento);
            }
            return false;
        }
    }
}
