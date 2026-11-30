using Restaurante.Negocio;

namespace Restaurante.Presentacion.Login
{
    public partial class FrmLogin : Form
    {
        private readonly AuthService _auth = new AuthService();

        public FrmLogin()
        {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            var r = _auth.Autenticar(txtUsuario.Text, txtClave.Text);
            if (r.Ok)
            {
                DialogResult = DialogResult.OK;   
                return;
            }
            MessageBox.Show(r.Mensaje, "No se pudo iniciar sesión", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtClave.Clear();
            txtClave.Focus();
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {

        }
    }
}
