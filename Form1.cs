using Restaurante.Negocio;
using Restaurante.Presentacion.Administracion.Productos;
using Restaurante.Presentacion.Administracion.Roles;
using Restaurante.Presentacion.Administracion.Usuarios;

namespace Restaurante
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            var u = Sesion.UsuarioActual;
            lblUsuario.Text = $"{u?.NombreCompleto} ({u?.NombreRol})";

            btnUsuarios.Visible = Sesion.EsAdministrador;
            btnRoles.Visible = Sesion.EsAdministrador;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var frmProductos = new FrmListaProductos();
            frmProductos.FormClosed += (_, _) => this.Show();   
            frmProductos.Show();
            this.Hide();
        }

        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            using var frm = new FrmUsuarios();
            frm.ShowDialog(this);
        }

        private void btnRoles_Click(object sender, EventArgs e)
        {
            using var frm = new FrmRoles();
            frm.ShowDialog(this);
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Sesion.Cerrar();
            Close();   
        }
    }
}
