using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using ExamenU2.Models;

namespace ExamenU2.ViewModels
{
    public class MetaAhorroViewModel : INotifyPropertyChanged
    {
        private string _metaAhorroInput = string.Empty;
        private string _ahorroActualInput = string.Empty;
        private string _nuevaAportacionInput = string.Empty;

        private string _ahorroAcumuladoTexto = string.Empty;
        private string _porcentajeAvanceTexto = string.Empty;
        private string _categoriaTexto = string.Empty;
        private string _mensajeValidacion = string.Empty;
        private bool _tieneResultados;

        public event PropertyChangedEventHandler? PropertyChanged;

        public MetaAhorroViewModel()
        {
            CalcularCommand = new Command(EjecutarCalculo);
        }

        public string MetaAhorroInput
        {
            get => _metaAhorroInput;
            set => SetProperty(ref _metaAhorroInput, value);
        }

        public string AhorroActualInput
        {
            get => _ahorroActualInput;
            set => SetProperty(ref _ahorroActualInput, value);
        }

        public string NuevaAportacionInput
        {
            get => _nuevaAportacionInput;
            set => SetProperty(ref _nuevaAportacionInput, value);
        }

        public string AhorroAcumuladoTexto
        {
            get => _ahorroAcumuladoTexto;
            private set => SetProperty(ref _ahorroAcumuladoTexto, value);
        }

        public string PorcentajeAvanceTexto
        {
            get => _porcentajeAvanceTexto;
            private set => SetProperty(ref _porcentajeAvanceTexto, value);
        }

        public string CategoriaTexto
        {
            get => _categoriaTexto;
            private set => SetProperty(ref _categoriaTexto, value);
        }

        public string MensajeValidacion
        {
            get => _mensajeValidacion;
            private set
            {
                if (SetProperty(ref _mensajeValidacion, value))
                {
                    OnPropertyChanged(nameof(TieneError));
                }
            }
        }

        public bool TieneError => !string.IsNullOrWhiteSpace(MensajeValidacion);

        public bool TieneResultados
        {
            get => _tieneResultados;
            private set => SetProperty(ref _tieneResultados, value);
        }

        public ICommand CalcularCommand { get; }

        private void EjecutarCalculo()
        {
            LimpiarResultados();
            MensajeValidacion = string.Empty;

            if (!IntentarParsearDecimal(MetaAhorroInput, out decimal meta) || meta <= 0m)
            {
                MensajeValidacion = "La meta de ahorro debe ser un número válido mayor que cero.";
                return;
            }

            if (!IntentarParsearDecimal(AhorroActualInput, out decimal actual) || actual < 0m)
            {
                MensajeValidacion = "El ahorro actual debe ser un número válido mayor o igual que cero.";
                return;
            }

            if (!IntentarParsearDecimal(NuevaAportacionInput, out decimal aportacion) || aportacion < 0m)
            {
                MensajeValidacion = "La nueva aportación debe ser un número válido mayor o igual que cero.";
                return;
            }

            var modelo = new MetaAhorroModel
            {
                MetaAhorro = meta,
                AhorroActual = actual,
                NuevaAportacion = aportacion
            };

            modelo.Calcular();

            CategoriaTexto = DeterminarCategoria(modelo.PorcentajeAvance);
            AhorroAcumuladoTexto = $"${modelo.AhorroAcumulado:N2}";
            PorcentajeAvanceTexto = $"{modelo.PorcentajeAvance:N2} %";
            TieneResultados = true;
        }

        private static string DeterminarCategoria(decimal porcentajeCompleto)
        {
            if (porcentajeCompleto < 25m)
                return "Inicial";
            if (porcentajeCompleto < 50m)
                return "En progreso";
            if (porcentajeCompleto < 100m)
                return "Avanzado";

            return "Meta cumplida";
        }

        private static bool IntentarParsearDecimal(string? entrada, out decimal resultado)
        {
            resultado = 0m;
            if (string.IsNullOrWhiteSpace(entrada))
                return false;

            string normalizado = entrada.Trim().Replace(',', '.');
            return decimal.TryParse(normalizado, NumberStyles.Number, CultureInfo.InvariantCulture, out resultado);
        }

        private void LimpiarResultados()
        {
            AhorroAcumuladoTexto = string.Empty;
            PorcentajeAvanceTexto = string.Empty;
            CategoriaTexto = string.Empty;
            TieneResultados = false;
        }

        protected bool SetProperty<T>(ref T backingStore, T value, [CallerMemberName] string propertyName = "")
        {
            if (EqualityComparer<T>.Default.Equals(backingStore, value))
                return false;

            backingStore = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}