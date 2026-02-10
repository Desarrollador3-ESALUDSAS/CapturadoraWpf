using System.Configuration;
using System.Data;
using System.Windows;
using MessageBox = System.Windows.MessageBox;

namespace CapturadoraWpf
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : System.Windows.Application
    {

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            if (e.Args.Length != 4)
            {
                MessageBox.Show(
                    "Debe ejecutar la aplicación con 4 parámetros:\n\n" +
                    "CapturadoraWpf.exe /paciente /historia /historiaTemp /amsion\n\n" +
                    "Ejemplo:\nCapturadoraWpf.exe /1 /2 /3 /4",
                    "Parámetros inválidos",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                Shutdown();
                return;
            }

            var mainWindow = new MainWindow();

            // Parse CLI args
            mainWindow.ApplyCliArguments(e.Args);

            mainWindow.Show();
        }
    }

}
