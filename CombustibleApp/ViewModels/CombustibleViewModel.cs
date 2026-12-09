using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using CombustibleApp.Models;

namespace CombustibleApp.ViewModels
{
    public class CombustibleViewModel : INotifyPropertyChanged
    {
        private string _kilometrosTexto;
        private string _litrosTexto;
        private string _rendimientoResultado;
        private string _nivelResultado;
        private string _mensajeError;

        public string KilometrosTexto
        {
            get => _kilometrosTexto;
            set { _kilometrosTexto = value; OnPropertyChanged(); }
        }

        public string LitrosTexto
        {
            get => _litrosTexto;
            set { _litrosTexto = value; OnPropertyChanged(); }
        }

        public string RendimientoResultado
        {
            get => _rendimientoResultado;
            set { _rendimientoResultado = value; OnPropertyChanged(); }
        }

        public string NivelResultado
        {
            get => _nivelResultado;
            set { _nivelResultado = value; OnPropertyChanged(); }
        }

        public string MensajeError
        {
            get => _mensajeError;
            set { _mensajeError = value; OnPropertyChanged(); }
        }

        public ICommand CalcularCommand { get; }

        public CombustibleViewModel()
        {
            CalcularCommand = new Command(Calcular);
        }

        private void Calcular()
        {
            // Limpiamos resultados anteriores
            RendimientoResultado = string.Empty;
            NivelResultado = string.Empty;
            MensajeError = string.Empty;

            // Validar que sean números
            bool esKmValido = double.TryParse(KilometrosTexto, out double km);
            bool esLitrosValido = double.TryParse(LitrosTexto, out double litros);

            if (!esKmValido || !esLitrosValido)
            {
                MensajeError = "Por favor, ingresa valores numéricos válidos.";
                return;
            }

            // Validar que ambos sean mayores que cero (evita división entre cero y negativos)
            if (km <= 0 || litros <= 0)
            {
                MensajeError = "Los kilómetros y los litros deben ser mayores que cero.";
                return;
            }

            // Usar el Model para calcular
            CombustibleModel modelo = new CombustibleModel
            {
                Kilometros = km,
                Litros = litros
            };

            double rendimiento = modelo.CalcularRendimiento();

            // Determinar el nivel usando el valor completo (sin redondear)
            if (rendimiento < 10)
                NivelResultado = "Nivel: Bajo";
            else if (rendimiento < 15)
                NivelResultado = "Nivel: Medio";
            else
                NivelResultado = "Nivel: Alto";

            // Mostrar el rendimiento redondeado a 2 decimales con su unidad
            RendimientoResultado = $"Rendimiento: {rendimiento:F2} km/L";
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string nombrePropiedad = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nombrePropiedad));
        }
    }
}