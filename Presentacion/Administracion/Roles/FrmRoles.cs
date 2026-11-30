using Restaurante.Datos.Entidades;
using Restaurante.Negocio;

namespace Restaurante.Presentacion.Administracion.Roles
{
    public partial class FrmRoles : Form
    {
        private readonly RolesService _roles = new RolesService();
        private readonly BindingSource _bs = new();      
        private readonly ErrorProvider _ep = new() { BlinkStyle = ErrorBlinkStyle.NeverBlink };
        private Rol _actual = new();                     

        public FrmRoles()
        {
            InitializeComponent();
            dgvRoles.AutoGenerateColumns = false;        
            dgvRoles.DataSource = _bs;
        }

        private void FrmRoles_Load(object sender, EventArgs e) => Recargar();

        private void dgvRoles_SelectionChanged(object sender, EventArgs e) => CargarSeleccion();
        private void btnNuevo_Click(object sender, EventArgs e) => NuevoRegistro();
        private void btnGuardar_Click(object sender, EventArgs e) => Guardar();
        private void btnEliminar_Click(object sender, EventArgs e) => Eliminar();

        private void Recargar(int? seleccionarId = null)
        {
            try
            {
                _bs.DataSource = _roles.Todos();
                if (seleccionarId is int id)
                {
                    int idx = _bs.List.Cast<Rol>().ToList().FindIndex(r => r.Id == id);
                    if (idx >= 0) _bs.Position = idx;
                }
                CargarSeleccion();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudieron cargar los roles:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void CargarSeleccion()
        {
            _ep.Clear();
            if (_bs.Current is not Rol r) { NuevoRegistro(); return; }
            _actual = new Rol { Id = r.Id, Nombre = r.Nombre, Descripcion = r.Descripcion, Activo = r.Activo };
            txtNombre.Text = r.Nombre;
            txtDescripcion.Text = r.Descripcion ?? "";
            chkActivo.Checked = r.Activo;
            btnEliminar.Enabled = true;
        }

        private void NuevoRegistro()
        {
            _ep.Clear();
            _actual = new Rol();
            txtNombre.Clear(); txtDescripcion.Clear(); chkActivo.Checked = true;
            btnEliminar.Enabled = false;
            txtNombre.Focus();
        }

        private void Guardar()
        {
            _actual.Nombre = txtNombre.Text;
            _actual.Descripcion = txtDescripcion.Text;
            _actual.Activo = chkActivo.Checked;

            _ep.Clear();
            var errores = _roles.Validar(_actual);
            if (errores.Count > 0)
            {
                if (errores.TryGetValue("Nombre", out var m1)) _ep.SetError(txtNombre, m1);
                if (errores.TryGetValue("Descripcion", out var m2)) _ep.SetError(txtDescripcion, m2);
                MessageBox.Show("Corrige los campos marcados.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var r = _roles.Guardar(_actual);
            MessageBox.Show(r.Mensaje, r.Ok ? "Éxito" : "Error", MessageBoxButtons.OK,
                r.Ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);
            if (r.Ok) Recargar(_actual.Id);
        }

        private void Eliminar()
        {
            if (_actual.Id == 0) return;
            if (MessageBox.Show($"¿Eliminar el rol '{_actual.Nombre}'?", "Confirmar",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            var r = _roles.Eliminar(_actual.Id);
            MessageBox.Show(r.Mensaje, r.Ok ? "Éxito" : "Error", MessageBoxButtons.OK,
                r.Ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);
            if (r.Ok) Recargar();
        }
    }
}
