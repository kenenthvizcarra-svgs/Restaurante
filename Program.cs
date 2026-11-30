using Restaurante.Negocio;
using Restaurante.Presentacion.Login;

namespace Restaurante
{
    internal static class Program
    {
   
        [STAThread]
        static void Main()
        {

            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

      
            try
            {
                new AuthService().CrearAdminInicial();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo preparar la base de datos:\n" + ex.Message +
                    "\n\nEjecuta Update-Database en la Consola del Administrador de paquetes.",
                    "Error de base de datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            while (true)
            {
                using (var login = new FrmLogin())
                {
                    if (login.ShowDialog() != DialogResult.OK) break;   
                }

                Application.Run(new Form1());

                if (Sesion.UsuarioActual != null) break;  
            }
        }
    }
}
