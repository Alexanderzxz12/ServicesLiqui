using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace ServicesLiqui
{
    public partial class Form1 : Form
    {
        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        private const int SW_RESTORE = 9;

        //CONSTRUCTOR DE MI SISTEMA
        public Form1()
        {
            InitializeComponent();
        }

        //FUNCIOON PARA HACER VISIBLE MI FORMULARIO
        public void MostrarOtraVez()
        {
            IntPtr handle = this.Handle;
            ShowWindow(handle, SW_RESTORE);
            SetForegroundWindow(handle);
            this.Show();
        }

        //INIICO DEL FORMULARIO
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        //FUNCION PARA CARGAR MIS TIEMPO DE MI BASE DE DATOS
        public void CargarLiquidacionesOchoDias()
        {
            try
            {
                DataTable dt = new DataTable();
                SqlDataAdapter da;
                SqlConnection con = new SqlConnection();
                con.ConnectionString = Conexion.ConexionMaestra.conexion;
                con.Open();
                da = new SqlDataAdapter("SELECT LV.IdLiquidacion, LV.FechaTermino, USU.Nombres + ' ' + USU.Apellidos AS [RESPONSABLE],USU.Correo, USU.Sucursal FROM LiquidacionVenta LV INNER JOIN Usuarios USU ON USU.IdUsuarios = LV.IdVendedor WHERE DATEADD(DAY, 8, FechaInicio) = CAST(GETDATE() AS DATE) AND CorreoEnviado1 = 0 AND EstadoActas = 0", con);
                da.Fill(dt);
                datalistadoLiqui8.DataSource = dt;
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        //FUNCION PARA CARGAR MIS TIEMPO DE MI BASE DE DATOS
        public void CargarLiquidacionesNueveDias()
        {
            try
            {
                DataTable dt = new DataTable();
                SqlDataAdapter da;
                SqlConnection con = new SqlConnection();
                con.ConnectionString = Conexion.ConexionMaestra.conexion;
                con.Open();
                da = new SqlDataAdapter("SELECT LV.IdLiquidacion, LV.FechaTermino, USU.Nombres + ' ' + USU.Apellidos AS [RESPONSABLE],USU.Correo, USU.Sucursal FROM LiquidacionVenta LV INNER JOIN Usuarios USU ON USU.IdUsuarios = LV.IdVendedor WHERE DATEADD(DAY, 10, FechaInicio) = CAST(GETDATE() AS DATE) AND CorreoEnviado2 = 0 AND EstadoActas = 0", con);
                da.Fill(dt);
                datalistadoLiqui9.DataSource = dt;
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        //FUNCION PARA CARGAR MIS TIEMPO DE MI BASE DE DATOS
        public void CargarLiquidacionesDiesDias()
        {
            try
            {
                DataTable dt = new DataTable();
                SqlDataAdapter da;
                SqlConnection con = new SqlConnection();
                con.ConnectionString = Conexion.ConexionMaestra.conexion;
                con.Open();
                da = new SqlDataAdapter("SELECT LV.IdLiquidacion, LV.FechaTermino, USU.Nombres + ' ' + USU.Apellidos AS [RESPONSABLE],USU.Correo, USU.Sucursal FROM LiquidacionVenta LV INNER JOIN Usuarios USU ON USU.IdUsuarios = LV.IdVendedor WHERE DATEADD(DAY, 12, FechaInicio) = CAST(GETDATE() AS DATE) AND CorreoEnviado3 = 0 AND EstadoActas = 0", con);
                da.Fill(dt);
                datalistadoLiqui10.DataSource = dt;
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        //TIMER PARA OCULTAR MI FORM, ES EL PRIMER TIMER
        private void timerOcultarSistema_Tick(object sender, EventArgs e)
        {
            timerOcultarSistema.Enabled = false;
            //timerEjecutar.Interval = 120000;
            timerEjecutar.Interval = 1800000;
            timerEjecutar.Enabled = true;
            this.Hide();
        }

        //TIMER PARA EJECUTAR MI ALERTA
        private void timerEjecutar_Tick(object sender, EventArgs e)
        {
            int horaActual = DateTime.Now.Hour;

            if (horaActual >= 8 && horaActual < 9)
            {
                CargarLiquidacionesOchoDias();
                CargarLiquidacionesNueveDias();
                CargarLiquidacionesDiesDias();

                foreach (DataGridViewRow row in datalistadoLiqui8.Rows)
                {
                    string IdLiqui = row.Cells[0].Value.ToString();
                    string nombreResponsable = row.Cells[2].Value.ToString();
                    string correoPara = row.Cells[3].Value.ToString();
                    string sucursal = row.Cells[4].Value.ToString();

                    string asunto = "RECORDATORIO - GENERACIÓN DE ACTA DE LA LIQUIDACIÓN N°" + IdLiqui;
                    string mensaje = "Estimado(a)  " + nombreResponsable + "\n\n" +
                                     "Por medio del presente correo, se le recuerda que cuenta con un plazo de dos(2) días para generar el acta correspondiente a la liquidación número " + IdLiqui + "." + "\n\n" +
                                     "Agradeceré se sirva tomar las acciones necesarias dentro del plazo indicado.";

                    Enviar(correoPara, asunto, mensaje, 0, sucursal);
                    CambiarEstadoLiqui(Convert.ToInt32(IdLiqui), true, false, false, false);
                }

                foreach (DataGridViewRow row in datalistadoLiqui9.Rows)
                {
                    string IdLiqui = row.Cells[0].Value.ToString();
                    string nombreResponsable = row.Cells[2].Value.ToString();
                    string correoPara = row.Cells[3].Value.ToString();
                    string sucursal = row.Cells[4].Value.ToString();

                    string asunto = "RECORDATORIO - GENERACIÓN DE ACTA DE LA LIQUIDACIÓN N°" + IdLiqui;
                    string mensaje = "Estimado(a)  " + nombreResponsable + "\n\n" +
                                     "Por medio del presente correo, se le recuerda que hoy vence el plazo para generar el acta correspondiente a la liquidación número " + IdLiqui + "." + "\n\n" +
                                     "Agradeceré se sirva tomar las acciones necesarias dentro del plazo indicado.";

                    Enviar(correoPara, asunto, mensaje, 0, sucursal);
                    CambiarEstadoLiqui(Convert.ToInt32(IdLiqui), false, true, false, false);
                }

                foreach (DataGridViewRow row in datalistadoLiqui10.Rows)
                {
                    string IdLiqui = row.Cells[0].Value.ToString();
                    string nombreResponsable = row.Cells[2].Value.ToString();
                    string correoPara = row.Cells[3].Value.ToString();
                    string sucursal = row.Cells[4].Value.ToString();

                    string asunto = "RECORDATORIO - GENERACIÓN DE ACTA DE LA LIQUIDACIÓN N°" + IdLiqui;
                    string mensaje = "Estimado(a)  " + nombreResponsable + "\n\n" +
                                     "Por medio del presente correo se le recuerda que ya venció el plazo para generar el acta correspondiente a la liquidación número " + IdLiqui + "." + "\n\n" +
                                     "Agradeceré se sirva tomar las acciones necesarias dentro de plazo indicado.\n\n" +
                                     "Estimado Dr. Gustavo San Martín\n\n" +
                                     "Para su conocimiento.";

                    Enviar(correoPara, asunto, mensaje, 1, sucursal);
                    CambiarEstadoLiqui(Convert.ToInt32(IdLiqui), false, false, true, false);
                }
            }
            timerEjecutar.Enabled = true;
        }

        //MÉTODO PARA ENVIAR CORREOS POR LA ANULACIÓN DE UN REQUERIMIENTO
        public static void Enviar(string para, string asunto, string mensaje, int gerencia, string sucursal)
        {
            try
            {
                var outlokkApp = new Microsoft.Office.Interop.Outlook.Application();
                var mailItem = (Microsoft.Office.Interop.Outlook.MailItem)outlokkApp.CreateItem(Microsoft.Office.Interop.Outlook.OlItemType.olMailItem);

                if (gerencia == 1 && sucursal == "LIMA")
                {
                    mailItem.To = para + ";gsanmartin@arenassrl.com.pe;jtorreblanca@arenassrl.com.pe";
                }
                else if (gerencia == 1 && sucursal == "AREQUIPA")
                {
                    mailItem.To = para + ";gsanmartin@arenassrl.com.pe;administradoraqp@arenassrl.com.pe";
                }
                else if (sucursal == "LIMA")
                {
                    mailItem.To = para + ";jtorreblanca@arenassrl.com.pe";
                }
                else if (sucursal == "AREQUIPA")
                {
                    mailItem.To = para + ";administradoraqp@arenassrl.com.pe";
                }

                // 📌 Aquí agregas los correos en copia oculta
                mailItem.BCC = "sistemas@arenassrl.com.pe;arenassoft@arenassrl.com.pe";

                mailItem.Subject = asunto;
                mailItem.Body = mensaje;

                mailItem.Send();
                System.Runtime.InteropServices.Marshal.FinalReleaseComObject(mailItem);
                System.Runtime.InteropServices.Marshal.FinalReleaseComObject(outlokkApp);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        //FUNCION PARA CAMBAUIR EL ESTADO DEL MENSAJE
        public void CambiarEstadoLiqui(int idLiquidaicon, bool estado1, bool estado2, bool estado3, bool estado4)
        {
            try
            {
                SqlConnection con = new SqlConnection();
                con.ConnectionString = Conexion.ConexionMaestra.conexion;
                con.Open();
                SqlCommand cmd = new SqlCommand();
                cmd = new SqlCommand("LiquidacionVenta_EstadoCorreo", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idLiquidacion", idLiquidaicon);
                cmd.Parameters.AddWithValue("@estado1", estado1);
                cmd.Parameters.AddWithValue("@estado2", estado2);
                cmd.Parameters.AddWithValue("@estado3", estado3);
                cmd.ExecuteNonQuery();
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}