using AlmacenesPorAhi.Services;

namespace AlmacenesPorAhi.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private string _email = string.Empty;
        private string _password = string.Empty;
        private string _mensajeError = string.Empty;
        private bool _isLoading;

        public string Email
        {
            get => _email;
            set => SetProperty(ref _email, value);
        }

        public string Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }

        public string MensajeError
        {
            get => _mensajeError;
            set => SetProperty(ref _mensajeError, value);
        }

        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        public RelayCommand LoginCommand { get; }

        public LoginViewModel()
        {
            LoginCommand = new RelayCommand(async _ => await EjecutarLogin());
        }

        private async Task EjecutarLogin()
        {
            if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
            {
                MensajeError = "Ingresa tu correo y contraseña.";
                return;
            }

            IsLoading = true;
            MensajeError = string.Empty;

            await Task.Delay(400); // Simula latencia de autenticación

            bool ok = DataService.Instance.Login(Email, Password);
            IsLoading = false;

            if (ok)
                await Shell.Current.GoToAsync("//MainPage");
            else
                MensajeError = "Correo o contraseña incorrectos.";
        }
    }
}
