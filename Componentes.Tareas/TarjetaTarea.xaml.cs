using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace Componentes.Tareas
{
    /// <summary>
    /// Tarjeta reutilizable que muestra una tarea. No se mueve ni se borra sola:
    /// avisa con los eventos AvanzarSolicitado y EliminarSolicitado a quien la contenga.
    /// </summary>
    [DefaultEvent(nameof(AvanzarSolicitado))]
    [DefaultProperty(nameof(Titulo))]
    [Description("Tarjeta de una tarea con botones para avanzarla y eliminarla.")]
    public partial class TarjetaTarea : UserControl
    {
        public TarjetaTarea()
        {
            InitializeComponent();
        }

        // ------------------------------------------------------------------
        // Propiedades (DependencyProperty) con valores por defecto
        // ------------------------------------------------------------------

        public static readonly DependencyProperty TituloProperty =
            DependencyProperty.Register(nameof(Titulo), typeof(string), typeof(TarjetaTarea),
                new PropertyMetadata("Nueva tarea"));

        [Category("Tarea"), Description("Título de la tarea.")]
        public string Titulo
        {
            get => (string)GetValue(TituloProperty);
            set => SetValue(TituloProperty, value);
        }

        public static readonly DependencyProperty DescripcionProperty =
            DependencyProperty.Register(nameof(Descripcion), typeof(string), typeof(TarjetaTarea),
                new PropertyMetadata("Sin descripción"));

        [Category("Tarea"), Description("Descripción de la tarea.")]
        public string Descripcion
        {
            get => (string)GetValue(DescripcionProperty);
            set => SetValue(DescripcionProperty, value);
        }

        public static readonly DependencyProperty EstadoProperty =
            DependencyProperty.Register(nameof(Estado), typeof(EstadoTarea), typeof(TarjetaTarea),
                new PropertyMetadata(EstadoTarea.Pendiente));

        [Category("Tarea"), Description("Estado de la tarea: Pendiente, EnProceso o Hecho.")]
        public EstadoTarea Estado
        {
            get => (EstadoTarea)GetValue(EstadoProperty);
            set => SetValue(EstadoProperty, value);
        }

        // ------------------------------------------------------------------
        // Eventos enrutados (RoutedEvent)
        // ------------------------------------------------------------------

        public static readonly RoutedEvent AvanzarSolicitadoEvent =
            EventManager.RegisterRoutedEvent(nameof(AvanzarSolicitado), RoutingStrategy.Bubble,
                typeof(RoutedEventHandler), typeof(TarjetaTarea));

        [Category("Tarea"), Description("Se lanza al pulsar el botón →.")]
        public event RoutedEventHandler AvanzarSolicitado
        {
            add => AddHandler(AvanzarSolicitadoEvent, value);
            remove => RemoveHandler(AvanzarSolicitadoEvent, value);
        }

        public static readonly RoutedEvent EliminarSolicitadoEvent =
            EventManager.RegisterRoutedEvent(nameof(EliminarSolicitado), RoutingStrategy.Bubble,
                typeof(RoutedEventHandler), typeof(TarjetaTarea));

        [Category("Tarea"), Description("Se lanza al pulsar el botón Eliminar.")]
        public event RoutedEventHandler EliminarSolicitado
        {
            add => AddHandler(EliminarSolicitadoEvent, value);
            remove => RemoveHandler(EliminarSolicitadoEvent, value);
        }

        protected virtual void OnAvanzarSolicitado() =>
            RaiseEvent(new RoutedEventArgs(AvanzarSolicitadoEvent, this));

        protected virtual void OnEliminarSolicitado() =>
            RaiseEvent(new RoutedEventArgs(EliminarSolicitadoEvent, this));

        // Los clics de los botones se reenvían como eventos propios de la tarjeta
        private void btnAvanzar_Click(object sender, RoutedEventArgs e) => OnAvanzarSolicitado();

        private void btnEliminar_Click(object sender, RoutedEventArgs e) => OnEliminarSolicitado();
    }
}
