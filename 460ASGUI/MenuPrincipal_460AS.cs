using _460ASBLL;
using _460ASDAL;
using _460ASServicios;
using _460ASServicios.Composite;
using _460ASServicios.Observer;
using _460ASServicios.Singleton;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
//using System.Media;

namespace _460ASGUI
{
    public partial class MenuPrincipal_460AS : Form, IIdiomaObserver_460AS
    {
        BLL460AS_Usuario bllUsuario_460AS;
        private MenuPrincipal_460AS _menu;
        private readonly Image _logoFondoOriginal = Properties.Resources.aviago;
        private Bitmap? _logoFondoEscalado;

        public MenuPrincipal_460AS()
        {
            InitializeComponent();
            bllUsuario_460AS = new BLL460AS_Usuario();
            //var rol = new Perfil_460AS("SUPERADMIN", "SuperAdmin");
            //bllUsuario_460AS.GuardarUsuario_460AS(new Usuario_460AS("12345678", "Agustin", "Soria", "123Agustin",
            //    "123Soria", rol, 42419672, false, true, 0, DateTime.Now, "Español"));
            ConfigurarFondoMdi_460AS();
            menuStrip1.BackColor = Color.SlateGray;
            //menuStrip1.ForeColor = Color.White;
            statusStrip1.BackColor = Color.DimGray;
            statusStrip1.ForeColor = Color.WhiteSmoke;

            IdiomaManager_460AS.Instancia.RegistrarObserver(this);
            IdiomaManager_460AS.Instancia.CargarIdioma("español");
            ActualizarIdioma();
            ValidarMenuPrincipal_460AS();

            this.FormClosed += (s, e) =>
            {
                _logoFondoEscalado?.Dispose();
                _logoFondoOriginal.Dispose();
            };
        }

        private void ConfigurarFondoMdi_460AS()
        {
            foreach (Control ctl in this.Controls)
            {
                if (ctl is MdiClient mdiClient)
                {
                    mdiClient.BackColor = Color.LightSteelBlue;
                    typeof(Control)
                        .GetProperty("DoubleBuffered", BindingFlags.NonPublic | BindingFlags.Instance)
                        ?.SetValue(mdiClient, true, null);

                    mdiClient.Paint += (s, e) =>
                    {
                        int maxAncho = Math.Min(480, (int)(mdiClient.ClientSize.Width * 0.55));
                        int maxAlto = Math.Min(380, (int)(mdiClient.ClientSize.Height * 0.60));
                        if (maxAncho <= 0 || maxAlto <= 0)
                            return;

                        float escala = Math.Min(
                            (float)maxAncho / _logoFondoOriginal.Width,
                            (float)maxAlto / _logoFondoOriginal.Height);

                        int ancho = Math.Max(1, (int)(_logoFondoOriginal.Width * escala));
                        int alto = Math.Max(1, (int)(_logoFondoOriginal.Height * escala));

                        if (_logoFondoEscalado == null || _logoFondoEscalado.Width != ancho || _logoFondoEscalado.Height != alto)
                        {
                            _logoFondoEscalado?.Dispose();
                            _logoFondoEscalado = new Bitmap(ancho, alto);
                            using (Graphics g = Graphics.FromImage(_logoFondoEscalado))
                            {
                                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                                g.SmoothingMode = SmoothingMode.HighQuality;
                                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                                g.CompositingQuality = CompositingQuality.HighQuality;
                                g.DrawImage(_logoFondoOriginal, 0, 0, ancho, alto);
                            }
                        }

                        int x = (mdiClient.ClientSize.Width - ancho) / 2;
                        int y = (mdiClient.ClientSize.Height - alto) / 2;
                        e.Graphics.DrawImageUnscaled(_logoFondoEscalado, x, y);
                    };

                    mdiClient.Resize += (s, e) => mdiClient.Invalidate();
                    break;
                }
            }
        }

        public void ValidarMenuPrincipal_460AS()
        {
            usuarioToolStripMenuItem.Visible = true;
            idiomaToolStripMenuItem.Visible = true;
            ayudaToolStripMenuItem.Visible = true;

            if (SessionManager_460AS.Instancia.IsLogged_460AS())
            {
                ActualizarEstadoSesion();
                cambiarContraseñaToolStripMenuItem.Enabled = true;
                cerrarSesiónToolStripMenuItem.Enabled = true;

                var perfilActual = SessionManager_460AS.Instancia.Usuario.Rol_460AS;

                if (perfilActual != null && string.Equals(perfilActual.Codigo_460AS, "SUPERADMIN", StringComparison.OrdinalIgnoreCase))
                {
                    administradorToolStripMenuItem.Visible = true;
                    gestionarUsuariosToolStripMenuItem.Visible = true;
                    gestionarPerfilesToolStripMenuItem.Visible = true;
                    gestionarFamiliasToolStripMenuItem.Visible = true;
                    auditarEventosToolStripMenuItem.Visible = true;
                    backupYRestoreToolStripMenuItem.Visible = true;

                    maestroToolStripMenuItem.Visible = true;
                    gestionarVuelosToolStripMenuItem.Visible = true;
                    gestionarAsientosToolStripMenuItem.Visible = true;
                    gestionarClientesToolStripMenuItem.Visible = true;
                    auditoriaDeCambiosToolStripMenuItem.Visible = true;

                    reservasToolStripMenuItem.Visible = true;
                    registrarReservaToolStripMenuItem.Visible = true;
                    serviciosAdicionalesToolStripMenuItem.Visible = true;

                    reportesToolStripMenuItem.Visible = true;
                    verComprobantesToolStripMenuItem.Visible = true;
                    comprobantesServiciosToolStripMenuItem.Visible = true;
                }
                else
                {
                    administradorToolStripMenuItem.Visible = false;
                    maestroToolStripMenuItem.Visible = false;
                    reservasToolStripMenuItem.Visible = false;
                    reportesToolStripMenuItem.Visible = false;
                    backupYRestoreToolStripMenuItem.Visible = false;
                    auditarEventosToolStripMenuItem.Visible = false;
                    serviciosAdicionalesToolStripMenuItem.Visible = false;
                    auditoriaDeCambiosToolStripMenuItem.Visible = false;

                    ValidarMenuPorPerfil_460AS();
                }
            }
            else
            {
                cambiarContraseñaToolStripMenuItem.Enabled = false;
                cerrarSesiónToolStripMenuItem.Enabled = false;

                administradorToolStripMenuItem.Visible = false;
                maestroToolStripMenuItem.Visible = false;
                reservasToolStripMenuItem.Visible = false;
                reportesToolStripMenuItem.Visible = false;

                toolStripStatusLabel2.Text = "";
            }
        }

        private void ValidarMenuPorPerfil_460AS()
        {
            if (!SessionManager_460AS.Instancia.IsLogged_460AS())
                return;

            var perfilActual = SessionManager_460AS.Instancia.Usuario.Rol_460AS;
            var bllPerfil = new BLL460AS_Perfil();

            var permisos = bllPerfil.ObtenerTodosLosPermisosDelPerfil_460AS(perfilActual.Codigo_460AS);

            bool tieneGestionarPerfiles = permisos.Any(p => p.Nombre_460AS == "Gestionar Perfiles");
            bool tieneAuditarEventos = permisos.Any(p => p.Nombre_460AS == "Auditar Eventos");
            bool tieneGuardarRestaurar = permisos.Any(p => p.Nombre_460AS == "Guardar y Restaurar");

            administradorToolStripMenuItem.Visible = tieneGestionarPerfiles || tieneAuditarEventos || tieneGuardarRestaurar;
            gestionarUsuariosToolStripMenuItem.Visible = tieneGestionarPerfiles;
            gestionarPerfilesToolStripMenuItem.Visible = tieneGestionarPerfiles;
            gestionarFamiliasToolStripMenuItem.Visible = tieneGestionarPerfiles;
            auditarEventosToolStripMenuItem.Visible = tieneAuditarEventos;
            backupYRestoreToolStripMenuItem.Visible = tieneGuardarRestaurar;

            bool tieneGestionarVuelos = permisos.Any(p => p.Nombre_460AS == "Gestionar Vuelos");
            bool tieneGestionarClientes = permisos.Any(p => p.Nombre_460AS == "Gestionar Clientes");

            maestroToolStripMenuItem.Visible = tieneGestionarVuelos || tieneGestionarClientes;
            gestionarVuelosToolStripMenuItem.Visible = tieneGestionarVuelos;
            gestionarAsientosToolStripMenuItem.Visible = tieneGestionarVuelos;
            gestionarClientesToolStripMenuItem.Visible = tieneGestionarClientes;
            auditoriaDeCambiosToolStripMenuItem.Visible = tieneGestionarClientes;

            bool tieneRegistrarReserva = permisos.Any(p => p.Nombre_460AS == "Registrar Reserva");
            bool tieneRegistrarServicios = permisos.Any(p => p.Nombre_460AS == "Registrar Servicios");

            reservasToolStripMenuItem.Visible = tieneRegistrarReserva || tieneRegistrarServicios;
            registrarReservaToolStripMenuItem.Visible = tieneRegistrarReserva;
            serviciosAdicionalesToolStripMenuItem.Visible = tieneRegistrarServicios;

            bool tieneGestionarReportes = permisos.Any(p => p.Nombre_460AS == "Gestionar Reportes");
            reportesToolStripMenuItem.Visible = tieneGestionarReportes;
            verComprobantesToolStripMenuItem.Visible = tieneGestionarReportes;
            comprobantesServiciosToolStripMenuItem.Visible = tieneGestionarReportes;
        }

        private void AbrirForm<T>() where T : Form, new()
        {
            Form form = Application.OpenForms.OfType<T>().FirstOrDefault();
            if (form != null) form.BringToFront();
            else
            {
                form = new T();
                form.MdiParent = this;
                form.Show();
            }
        }

        private void CerrarForm()
        {
            foreach (Form form in this.MdiChildren.ToArray())
            {
                if (form != _menu)
                    form.Close();
            }
        }

        public void CerrarVentanasHijas_460AS()
        {
            CerrarForm();
        }

        private void iniciarSesiónToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirForm<Login_460AS>();
        }

        private void cambiarContraseñaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CambiarContraseña_460AS form = new CambiarContraseña_460AS(this);
            form.MdiParent = this;
            form.Show();
        }

        private void cerrarSesiónToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //SoundPlayer player = new SoundPlayer(Properties.Resources.clash_royale_prince_charge);
            //player.Play();
            string mensaje = IdiomaManager_460AS.Instancia.Traducir("msg_confirmar_cierre_sesion");
            string titulo = IdiomaManager_460AS.Instancia.Traducir("msg_titulo_confirmacion");
            if (MessageBox.Show(mensaje, titulo, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                bllUsuario_460AS.Logout_460AS();

                IdiomaManager_460AS.Instancia.CargarIdioma("español");

                ValidarMenuPrincipal_460AS();
                ActualizarIdioma();
                CerrarForm();
            }
        }

        private void MenuPrincipal_460AS_Load(object sender, EventArgs e)
        {
            ValidarMenuPrincipal_460AS();
        }

        private void gestionarUsuariosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GestionUsuarios_460AS gestionUsuariosForm = new GestionUsuarios_460AS();
            gestionUsuariosForm.MdiParent = this;
            gestionUsuariosForm.WindowState = FormWindowState.Maximized;
            menuStrip1.Enabled = false;
            gestionUsuariosForm.Show();

            gestionUsuariosForm.FormClosed += (s, ev) =>
            {
                menuStrip1.Enabled = true;
            };

            gestionUsuariosForm.Deactivate += (s, ev) =>
            {
                if (this.ActiveMdiChild == null)
                {
                    menuStrip1.Enabled = true;
                }
            };
        }

        private void vuelosDisponiblesToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        public void ActualizarIdioma()
        {
            iniciarSesiónToolStripMenuItem.Text = IdiomaManager_460AS.Instancia.Traducir("menu_usuario_iniciar");
            cambiarContraseñaToolStripMenuItem.Text = IdiomaManager_460AS.Instancia.Traducir("menu_usuario_cambiar");
            cerrarSesiónToolStripMenuItem.Text = IdiomaManager_460AS.Instancia.Traducir("menu_usuario_cerrar");
            usuarioToolStripMenuItem.Text = IdiomaManager_460AS.Instancia.Traducir("menu_usuario");
            administradorToolStripMenuItem.Text = IdiomaManager_460AS.Instancia.Traducir("menu_administrador");
            gestionarUsuariosToolStripMenuItem.Text = IdiomaManager_460AS.Instancia.Traducir("menu_gestionar");
            maestroToolStripMenuItem.Text = IdiomaManager_460AS.Instancia.Traducir("menu_maestro");
            reservasToolStripMenuItem.Text = IdiomaManager_460AS.Instancia.Traducir("menu_reservas");
            reportesToolStripMenuItem.Text = IdiomaManager_460AS.Instancia.Traducir("menu_reportes");
            idiomaToolStripMenuItem.Text = IdiomaManager_460AS.Instancia.Traducir("menu_idiomas");
            ayudaToolStripMenuItem.Text = IdiomaManager_460AS.Instancia.Traducir("menu_ayuda");
            gestionarVuelosToolStripMenuItem.Text = IdiomaManager_460AS.Instancia.Traducir("menu_abm_vuelos");
            gestionarAsientosToolStripMenuItem.Text = IdiomaManager_460AS.Instancia.Traducir("menu_abm_asientos");
            gestionarClientesToolStripMenuItem.Text = IdiomaManager_460AS.Instancia.Traducir("menu_abm_clientes");
            registrarReservaToolStripMenuItem.Text = IdiomaManager_460AS.Instancia.Traducir("menu_registrar_reserva");
            españolToolStripMenuItem.Text = IdiomaManager_460AS.Instancia.Traducir("menu_español");
            inglesToolStripMenuItem.Text = IdiomaManager_460AS.Instancia.Traducir("menu_ingles");
            gestionarPerfilesToolStripMenuItem.Text = IdiomaManager_460AS.Instancia.Traducir("menu_perfiles");
            gestionarFamiliasToolStripMenuItem.Text = IdiomaManager_460AS.Instancia.Traducir("menu_familias");
            verComprobantesToolStripMenuItem.Text = IdiomaManager_460AS.Instancia.Traducir("menu_comprobantes");
            backupYRestoreToolStripMenuItem.Text = IdiomaManager_460AS.Instancia.Traducir("menu_backup");
            auditarEventosToolStripMenuItem.Text = IdiomaManager_460AS.Instancia.Traducir("menu_auditoria");
            serviciosAdicionalesToolStripMenuItem.Text = IdiomaManager_460AS.Instancia.Traducir("menu_servicios");
            auditoriaDeCambiosToolStripMenuItem.Text = IdiomaManager_460AS.Instancia.Traducir("menu_cambios");
            comprobantesServiciosToolStripMenuItem.Text = IdiomaManager_460AS.Instancia.Traducir("menu_comprobantes2");
            if (!SessionManager_460AS.Instancia.IsLogged_460AS())
            {
                toolStripStatusLabel1.Text = IdiomaManager_460AS.Instancia.Traducir("Sesion_no_iniciada");
                toolStripStatusLabel2.Text = "";
            }
            else
            {
                ActualizarEstadoSesion();
            }
        }

        private void ActualizarEstadoSesion()
        {
            if (SessionManager_460AS.Instancia.IsLogged_460AS())
            {
                string rol = SessionManager_460AS.Instancia.Usuario.Rol_460AS?.Nombre_460AS;

                if (!string.IsNullOrEmpty(rol))
                {
                    string rolTraducido = IdiomaManager_460AS.Instancia.Traducir(rol);
                    toolStripStatusLabel1.Text = rolTraducido == $"[{rol}]" ? rol : rolTraducido;
                }
                else
                {
                    toolStripStatusLabel1.Text = "[Rol no definido]";
                }

                string nombreCompleto = $"{SessionManager_460AS.Instancia.Usuario.Nombre_460AS} {SessionManager_460AS.Instancia.Usuario.Apellido_460AS}";
                toolStripStatusLabel2.Text = nombreCompleto;
            }
            else
            {
                toolStripStatusLabel1.Text = IdiomaManager_460AS.Instancia.Traducir("Sesion_no_iniciada");
                toolStripStatusLabel2.Text = "";
            }
        }

        private void españolToolStripMenuItem_Click(object sender, EventArgs e)
        {
            IdiomaManager_460AS.Instancia.CargarIdioma("español");
            if (SessionManager_460AS.Instancia.IsLogged_460AS())
            {
                var usuario = SessionManager_460AS.Instancia.Usuario;
                usuario.Idioma_460AS = "Español";
                bllUsuario_460AS.ActualizarIdioma_460AS(usuario);
            }
        }

        private void inglesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            IdiomaManager_460AS.Instancia.CargarIdioma("ingles");
            if (SessionManager_460AS.Instancia.IsLogged_460AS())
            {
                var usuario = SessionManager_460AS.Instancia.Usuario;
                usuario.Idioma_460AS = "Ingles";
                bllUsuario_460AS.ActualizarIdioma_460AS(usuario);
            }
        }

        private void registrarReservaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirForm<ReservaVuelos_460AS>();
        }

        private void gestionarVuelosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirForm<GestionVuelos_460AS>();
        }

        private void gestionarAsientosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirForm<GestionAsientos_460AS>();
        }

        private void gestionarClientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirForm<GestionClientes_460AS>();
        }

        private void gestionarPerfilesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirForm<GestionPerfiles_460AS>();
        }

        private void gestionarFamiliasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirForm<GestionFamilias_460AS>();
        }

        private void verComprobantesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirForm<GestionReportes_460AS>();
        }

        private void backupYRestoreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirForm<BackUpRestore_460AS>();
        }

        private void auditarEventosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirForm<AuditoriaEventos_460AS>();
        }

        private void serviciosAdicionalesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirForm<GestionServiciosAdicionales_460AS>();
        }

        private void auditoriaDeCambiosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirForm<AuditoriaCambios_460AS>();
        }

        private void comprobantesServiciosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirForm<GestionPagoServicios_460AS>();
        }

        private void ayudaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                string idiomaActual = IdiomaManager_460AS.Instancia.IdiomaActual.ToLower();
                string nombreManual = idiomaActual.Contains("ingl")
                    ? "Manual_AviaGo_Ingles.pdf"   
                    : "Manual_AviaGo.pdf";          
                string rutaTemporal = Path.Combine(Path.GetTempPath(), nombreManual);

                if (nombreManual == "Manual_AviaGo_Ingles.pdf")
                    File.WriteAllBytes(rutaTemporal, Properties.Resources.Manual_AviaGo_Ingles);
                else
                    File.WriteAllBytes(rutaTemporal, Properties.Resources.Manual_AviaGo);
                var psi = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = rutaTemporal,
                    UseShellExecute = true
                };
                System.Diagnostics.Process.Start(psi);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo abrir el manual de ayuda.\n" + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
