# Restaurante DOCUMENTACION CODIGO CLAVE

Autenticación (AuthService.Autenticar) Me busca al usuario por su nombre mediante una consulta parametrizada y compara la contraseña en C# contra el hash guardada ya que la contraseña nunca viaja en una consulta SQL y el mensaje de error es el mismo si falla el usuario o la clave, para no revelar qué usuarios hay y si es que la cuenta está inactiva niega el ingreso

Seguridad de contraseñas (PasswordHasher). Las contraseñas no se guardan en texto plano sino que se usa PBKDF2 con SHA-256, 100.000 iteraciones y una sal aleatoria de 16 bytes y la cual se guarda en iteraciones.sal.hash en una sola columna. La verificación usa comparación en tiempo constante lo cual evita ataques de temporización

Validación y reglas (UsuariosService.Validar y Guardar) justo antes de guardar se valida usuario si es que tiene 3 a 50 caracteres, letras, números, punto y guion bajo, nombre completo, correo con formato válido, rol obligatorio y contraseña de al menos 8 caracteres con letra y número para despues revisar que el usuario y correo no estén repetidos y en la parte de editar me permite si la contraseña va vacía se conserva la anterior y tambien con el hecho de que usuario no puede desactivarse ni eliminarse a sí mismo solo el administrador

Integridad de datos (RestauranteDbContext.OnModelCreating). Define índices únicos en nombre de rol, usuario y correo, tambien la relación entre Usuarios y Roles está en modo Restrict, así la base impide borrar un rol que tenga usuarios y RolesService.Eliminar lo revisa antes y muestra un mensaje claro

Enlace de datos (FrmRoles y FrmUsuarios). La grilla se llena con un BindingSource conectado a la lista que devuelve el servicio y al momento de seleccionar una fila, sus datos pasan a los controles de edición. El combo de roles usa DisplayMember = Nombre y ValueMember = Id. y al guardar el formulario llama primero a Validar y marca con ErrorProvider cada campo con error y después llama a Guardar para consecuente mostrar el mensaje de éxito o de error

Arranque (Program) Si no hay ningun admin el codigo crea el usuario admin, muestra el login y, si es correcto, abre el menú. Al cerrar sesión vuelve al login pero el apartado de usuarios y roles solo aparecen para el rol Administrador ningun otro lo tiene y los demas solo tiene la opcion de Producto

