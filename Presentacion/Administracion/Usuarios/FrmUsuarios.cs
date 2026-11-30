using Restaurante.Datos.Entidades;
using Restaurante.Negocio;

namespace Restaurante.Presentacion.Administracion.Usuarios
{
 
    public partial class FrmUsuarios : Form
    {
        private readonly UsuariosService _usuarios = new UsuariosService();
        private readonly RolesService _roles = new RolesService();
        private readonly BindingSource _bs = new();
        private readonly ErrorProvider _ep = new() { BlinkStyle = ErrorBlinkStyle.NeverBlink };
        private Usuario _actual = new();

        public FrmUsuarios()
        {
            InitializeComponent();
            dgvUsuarios.AutoGenerateColumns = false;    
            dgvUsuarios.DataSource = _bs;
        }

        private void FrmUsuarios_Load(object sender, EventArgs e) { CargarRoles(); Recargar(); }

        private void dgvUsuarios_SelectionChanged(object sender, EventArgs e) => CargarSeleccion();
        private void btnNuevo_Click(object sender, EventArgs e) => NuevoRegistro();
        private void btnGuardar_Click(object sender, EventArgs e) => Guardar();
        private void btnEliminar_Click(object sender, EventArgs e) => Eliminar();

        private void CargarRoles()
        {
            try
            {
                cmbRol.DisplayMember = nameof(Rol.Nombre);
                cmbRol.ValueMember = nameof(Rol.Id);
                cmbRol.DataSource = _roles.Todos().Where(r => r.Activo).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudieron cargar los roles:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void Recargar(int? seleccionarId = null)
        {
            try
            {
                _bs.DataSource = _usuarios.Todos();
                if (seleccionarId is int id)
                {
                    int idx = _bs.List.Cast<Usuario>().ToList().FindIndex(u => u.Id == id);
                    if (idx >= 0) _bs.Position = idx;
                }
                CargarSeleccion();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudieron cargar los usuarios:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarSeleccion()
        {
            _ep.Clear();
            if (_bs.Current is not Usuario u) { NuevoRegistro(); return; }
            _actual = new Usuario { Id = u.Id };
            txtUsuario.Text = u.NombreUsuario;
            txtNombre.Text = u.NombreCompleto;
            txtEmail.Text = u.Email;
            AsegurarRolEnCombo(u);
            cmbRol.SelectedValue = u.RolId;
            chkActivo.Checked = u.Activo;
            txtClave.Clear();
            lblAyudaClave.Text = "Déjala vacía para no cambiarla";
            btnEliminar.Enabled = true;
        }

        private void AsegurarRolEnCombo(Usuario u)
        {
            if (cmbRol.DataSource is not List<Rol> lista || lista.Any(r => r.Id == u.RolId)) return;
            var nueva = new List<Rol>(lista) { new Rol { Id = u.RolId, Nombre = u.NombreRol + " (inactivo)" } };
            cmbRol.DataSource = nueva;
        }

        private void NuevoRegistro()
        {
            _ep.Clear();
            _actual = new Usuario();
            txtUsuario.Clear(); txtNombre.Clear(); txtEmail.Clear(); txtClave.Clear();
            if (cmbRol.Items.Count > 0) cmbRol.SelectedIndex = 0;
            chkActivo.Checked = true;
            lblAyudaClave.Text = "Obligatoria para un usuario nuevo";
            btnEliminar.Enabled = false;
            txtUsuario.Focus();
        }


        private void Guardar()
        {
            _actual.NombreUsuario = txtUsuario.Text;
            _actual.NombreCompleto = txtNombre.Text;
            _actual.Email = txtEmail.Text;
            _actual.RolId = cmbRol.SelectedValue is int id ? id : 0;
            _actual.Activo = chkActivo.Checked;

            _ep.Clear();
            var errores = _usuarios.Validar(_actual, txtClave.Text);
            if (errores.Count > 0)
            {
                Marcar(errores, "NombreUsuario", txtUsuario);
                Marcar(errores, "NombreCompleto", txtNombre);
                Marcar(errores, "Email", txtEmail);
                Marcar(errores, "RolId", cmbRol);
                Marcar(errores, "Clave", txtClave);
                MessageBox.Show("Corrige los campos marcados.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var r = _usuarios.Guardar(_actual, txtClave.Text);
            MessageBox.Show(r.Mensaje, r.Ok ? "Éxito" : "Error", MessageBoxButtons.OK,
                r.Ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);
            if (r.Ok) Recargar(_actual.Id);
        }

        private void Marcar(Dictionary<string, string> errores, string campo, Control c)
        {
            if (errores.TryGetValue(campo, out var msg)) _ep.SetError(c, msg);
        }

        private void Eliminar()
        {
            if (_actual.Id == 0) return;
            if (MessageBox.Show($"¿Eliminar al usuario '{txtUsuario.Text}'?", "Confirmar",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            var r = _usuarios.Eliminar(_actual.Id);
            MessageBox.Show(r.Mensaje, r.Ok ? "Éxito" : "Error", MessageBoxButtons.OK,
                r.Ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);
            if (r.Ok) Recargar();
        }

        private void cmbRol_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
