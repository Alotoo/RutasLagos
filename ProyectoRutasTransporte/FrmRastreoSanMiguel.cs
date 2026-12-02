using AccesoDatos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace ProyectoRutasTransporte
{
    public partial class FrmRastreoSanMiguel : Form
    {
        Conectar c;
        List<string> paradas = new List<string>();
        bool cargando = true;
        // -------------------- INICIO DE CAMBIO --------------------
        System.Windows.Forms.Timer tmrActualizar = new System.Windows.Forms.Timer();
        string ultimoIdEscaneo = "";
        // --------------------- FIN DE CAMBIO ----------------------

        public FrmRastreoSanMiguel()
        {
            InitializeComponent();
            ManejadorDiseno.AplicarRastreo(this, true, btnRegresar_Click_1);
            c = new Conectar("localhost", "root", "", "proyectorutas");

            DataSet ds = c.Consultar("SELECT id, identificador FROM camiones WHERE fk_ruta = 2;", "camiones");

            cmbCamion.DisplayMember = "identificador";
            cmbCamion.ValueMember = "id";
            cmbCamion.DataSource = ds.Tables["camiones"];
            cmbCamion.SelectedIndex = -1;
            cargando = false;

            // -------------------- INICIO DE CAMBIO --------------------
            tmrActualizar.Interval = 2000;
            tmrActualizar.Tick += tmrActualizar_Tick;
            tmrActualizar.Start();
            // --------------------- FIN DE CAMBIO ----------------------
        }

        private void MostrarParadas(List<string> paradas, int ultimaParada, string horaPaso)
        {
            // -------------------- INICIO DE CAMBIO --------------------
            pnlEstado.AutoScrollPosition = new Point(0, 0);
            // --------------------- FIN DE CAMBIO ----------------------
            pnlEstado.Controls.Clear();

            int y = 10;

            for (int i = 0; i < paradas.Count; i++)
            {
                // Indicador de estado
                Label indicador = new Label();
                indicador.Text = "●";
                indicador.Font = new Font("Arial", 25, FontStyle.Bold);
                indicador.AutoSize = true;
                indicador.Location = new Point(20, y);

                // Verde si ya pasó, gris si todavía no
                indicador.ForeColor = i <= ultimaParada
                    ? Color.LimeGreen
                    : Color.LightGray;

                // Nombre de la parada + hora exacta solo en la última escaneada
                Label nombre = new Label();
                nombre.Text = paradas[i];
                if (i == ultimaParada && !string.IsNullOrEmpty(horaPaso))
                {
                    nombre.Text += $" hora:{horaPaso}";
                }
                nombre.Font = new Font("Arial", 11, FontStyle.Bold);
                nombre.AutoSize = true;
                nombre.Location = new Point(75, y + 10);

                pnlEstado.Controls.Add(indicador);
                pnlEstado.Controls.Add(nombre);

                // Línea de conexión
                if (i < paradas.Count - 1)
                {
                    Panel linea = new Panel();
                    linea.BackColor = Color.LightGray;
                    linea.Size = new Size(4, 20);
                    linea.Location = new Point(32, y + 32);

                    pnlEstado.Controls.Add(linea);
                }

                y += 60;
            }
        }

        private void btnRegresar_Click_1(object sender, EventArgs e)
        {
            // -------------------- INICIO DE CAMBIO --------------------
            tmrActualizar.Stop();
            // --------------------- FIN DE CAMBIO ----------------------
            FrmRutaSanMiguel m = new FrmRutaSanMiguel();
            m.Show();
            this.Hide();
        }

        // -------------------- INICIO DE CAMBIO --------------------
        private void tmrActualizar_Tick(object sender, EventArgs e)
        {
            if (cmbCamion.SelectedIndex == -1 || string.IsNullOrEmpty(cmbCamion.Text))
                return;

            string idActual = c.ConsultarDato(
                $"SELECT rp.id FROM registro_paso rp INNER JOIN camiones cam ON cam.id = rp.fk_camion WHERE cam.identificador = '{cmbCamion.Text}' ORDER BY rp.id DESC LIMIT 1;");

            if (!string.IsNullOrEmpty(idActual) && idActual != "no" && idActual != ultimoIdEscaneo)
            {
                cmbCamion_SelectedValueChanged(null, EventArgs.Empty);
            }
        }
        // --------------------- FIN DE CAMBIO ----------------------

        private void cmbCamion_SelectedValueChanged(object sender, EventArgs e)
        {
            if (cargando || cmbCamion.SelectedIndex == -1 || string.IsNullOrEmpty(cmbCamion.Text))
                return;

            // -------------------- INICIO DE CAMBIO --------------------
            ultimoIdEscaneo = c.ConsultarDato(
                $"SELECT rp.id FROM registro_paso rp INNER JOIN camiones cam ON cam.id = rp.fk_camion WHERE cam.identificador = '{cmbCamion.Text}' ORDER BY rp.id DESC LIMIT 1;");
            // --------------------- FIN DE CAMBIO ----------------------

            // Obtener el último escaneo registrado de la unidad seleccionada
            DataSet dsUltimo = c.Consultar($@"
                SELECT rp.fk_parada, rp.fecha_hora_escaneo
                FROM registro_paso rp
                INNER JOIN camiones cam ON cam.id = rp.fk_camion
                WHERE cam.identificador = '{cmbCamion.Text}'
                ORDER BY rp.id DESC
                LIMIT 1;", "ultimo");

            if (!dsUltimo.Tables.Contains("ultimo") || dsUltimo.Tables["ultimo"].Rows.Count == 0)
            {
                pnlEstado.Controls.Clear();
                lblVuelta.Text = "";
                cargando = true;
                cmbCamion.SelectedIndex = -1;
                cargando = false;
                return;
            }

            int idUltimaParada = Convert.ToInt32(dsUltimo.Tables["ultimo"].Rows[0]["fk_parada"]);
            DateTime fechaEscaneo = Convert.ToDateTime(dsUltimo.Tables["ultimo"].Rows[0]["fecha_hora_escaneo"]);
            TimeSpan horaActual = fechaEscaneo.TimeOfDay;
            string horaFormateada = fechaEscaneo.ToString("HH:mm:ss");

            if (cmbCamion.Text.Equals("SAM-001") && horaActual > new TimeSpan(5, 59, 0) && horaActual < new TimeSpan(8, 4, 0))
                CargarVuelta("Vuelta 1", "5:59", "8:04", idUltimaParada, horaFormateada);
            else if (cmbCamion.Text.Equals("SAM-001") && horaActual > new TimeSpan(8, 3, 0) && horaActual < new TimeSpan(10, 8, 0))
                CargarVuelta("Vuelta 2", "8:03", "10:08", idUltimaParada, horaFormateada);
            else if (cmbCamion.Text.Equals("SAM-001") && horaActual > new TimeSpan(10, 7, 0) && horaActual < new TimeSpan(12, 12, 0))
                CargarVuelta("Vuelta 3", "10:07", "12:12", idUltimaParada, horaFormateada);
            else if (cmbCamion.Text.Equals("SAM-001") && horaActual > new TimeSpan(12, 11, 0) && horaActual < new TimeSpan(14, 16, 0))
                CargarVuelta("Vuelta 4", "12:11", "14:16", idUltimaParada, horaFormateada);
            else if (cmbCamion.Text.Equals("SAM-001") && horaActual > new TimeSpan(14, 15, 0) && horaActual < new TimeSpan(16, 30, 0))
                CargarVuelta("Vuelta 5", "14:15", "16:30", idUltimaParada, horaFormateada);
            else if (cmbCamion.Text.Equals("SAM-001") && horaActual > new TimeSpan(16, 29, 0) && horaActual < new TimeSpan(18, 34, 0))
                CargarVuelta("Vuelta 6", "16:29", "18:34", idUltimaParada, horaFormateada);
            else if (cmbCamion.Text.Equals("SAM-001") && horaActual > new TimeSpan(18, 33, 0) && horaActual < new TimeSpan(20, 11, 0))
                CargarVuelta("Vuelta 7", "18:33", "20:11", idUltimaParada, horaFormateada);

            else if (cmbCamion.Text.Equals("SAM-002") && horaActual > new TimeSpan(6, 30, 0) && horaActual < new TimeSpan(8, 35, 0))
                CargarVuelta("Vuelta 1", "6:30", "8:35", idUltimaParada, horaFormateada);
            else if (cmbCamion.Text.Equals("SAM-002") && horaActual > new TimeSpan(8, 34, 0) && horaActual < new TimeSpan(10, 39, 0))
                CargarVuelta("Vuelta 2", "8:34", "10:39", idUltimaParada, horaFormateada);
            else if (cmbCamion.Text.Equals("SAM-002") && horaActual > new TimeSpan(10, 38, 0) && horaActual < new TimeSpan(12, 43, 0))
                CargarVuelta("Vuelta 3", "10:38", "12:43", idUltimaParada, horaFormateada);
            else if (cmbCamion.Text.Equals("SAM-002") && horaActual > new TimeSpan(12, 42, 0) && horaActual < new TimeSpan(14, 47, 0))
                CargarVuelta("Vuelta 4", "12:42", "14:47", idUltimaParada, horaFormateada);
            else if (cmbCamion.Text.Equals("SAM-002") && horaActual > new TimeSpan(14, 46, 0) && horaActual < new TimeSpan(17, 1, 0))
                CargarVuelta("Vuelta 5", "14:46", "17:01", idUltimaParada, horaFormateada);
            else if (cmbCamion.Text.Equals("SAM-002") && horaActual > new TimeSpan(17, 0, 0) && horaActual < new TimeSpan(19, 5, 0))
                CargarVuelta("Vuelta 6", "17:00", "19:05", idUltimaParada, horaFormateada);
            else if (cmbCamion.Text.Equals("SAM-002") && horaActual > new TimeSpan(19, 4, 0) && horaActual < new TimeSpan(20, 42, 0))
                CargarVuelta("Vuelta 7", "19:04", "20:42", idUltimaParada, horaFormateada);

            else if (cmbCamion.Text.Equals("SAM-003") && horaActual > new TimeSpan(7, 1, 0) && horaActual < new TimeSpan(9, 6, 0))
                CargarVuelta("Vuelta 1", "7:01", "9:06", idUltimaParada, horaFormateada);
            else if (cmbCamion.Text.Equals("SAM-003") && horaActual > new TimeSpan(9, 5, 0) && horaActual < new TimeSpan(11, 10, 0))
                CargarVuelta("Vuelta 2", "9:05", "11:10", idUltimaParada, horaFormateada);
            else if (cmbCamion.Text.Equals("SAM-003") && horaActual > new TimeSpan(11, 9, 0) && horaActual < new TimeSpan(13, 14, 0))
                CargarVuelta("Vuelta 3", "11:09", "13:14", idUltimaParada, horaFormateada);
            else if (cmbCamion.Text.Equals("SAM-003") && horaActual > new TimeSpan(13, 13, 0) && horaActual < new TimeSpan(15, 28, 0))
                CargarVuelta("Vuelta 4", "13:13", "15:28", idUltimaParada, horaFormateada);
            else if (cmbCamion.Text.Equals("SAM-003") && horaActual > new TimeSpan(15, 27, 0) && horaActual < new TimeSpan(17, 32, 0))
                CargarVuelta("Vuelta 5", "15:27", "17:32", idUltimaParada, horaFormateada);
            else if (cmbCamion.Text.Equals("SAM-003") && horaActual > new TimeSpan(17, 31, 0) && horaActual < new TimeSpan(19, 36, 0))
                CargarVuelta("Vuelta 6", "17:31", "19:36", idUltimaParada, horaFormateada);
            else if (cmbCamion.Text.Equals("SAM-003") && horaActual > new TimeSpan(19, 35, 0) && horaActual < new TimeSpan(21, 13, 0))
                CargarVuelta("Vuelta 7", "19:35", "21:13", idUltimaParada, horaFormateada);

            else if (cmbCamion.Text.Equals("SAM-004") && horaActual > new TimeSpan(7, 32, 0) && horaActual < new TimeSpan(9, 37, 0))
                CargarVuelta("Vuelta 1", "7:32", "9:37", idUltimaParada, horaFormateada);
            else if (cmbCamion.Text.Equals("SAM-004") && horaActual > new TimeSpan(9, 36, 0) && horaActual < new TimeSpan(11, 41, 0))
                CargarVuelta("Vuelta 2", "9:36", "11:41", idUltimaParada, horaFormateada);
            else if (cmbCamion.Text.Equals("SAM-004") && horaActual > new TimeSpan(11, 40, 0) && horaActual < new TimeSpan(13, 45, 0))
                CargarVuelta("Vuelta 3", "11:40", "13:45", idUltimaParada, horaFormateada);
            else if (cmbCamion.Text.Equals("SAM-004") && horaActual > new TimeSpan(13, 44, 0) && horaActual < new TimeSpan(15, 59, 0))
                CargarVuelta("Vuelta 4", "13:44", "15:59", idUltimaParada, horaFormateada);
            else if (cmbCamion.Text.Equals("SAM-004") && horaActual > new TimeSpan(15, 58, 0) && horaActual < new TimeSpan(18, 3, 0))
                CargarVuelta("Vuelta 5", "15:58", "18:03", idUltimaParada, horaFormateada);
            else if (cmbCamion.Text.Equals("SAM-004") && horaActual > new TimeSpan(18, 2, 0) && horaActual < new TimeSpan(20, 7, 0))
                CargarVuelta("Vuelta 6", "18:02", "20:07", idUltimaParada, horaFormateada);
            else if (cmbCamion.Text.Equals("SAM-004") && horaActual > new TimeSpan(20, 6, 0) && horaActual < new TimeSpan(21, 44, 0))
                CargarVuelta("Vuelta 7", "20:06", "21:44", idUltimaParada, horaFormateada);
            else
                CargarVuelta("Vuelta en curso", "00:00", "23:59", idUltimaParada, horaFormateada);
        }

        private void CargarVuelta(string vuelta, string horaInicio, string horaFin, int idUltimaParada, string horaPaso)
        {
            lblVuelta.Text = vuelta;

            // Obtiene las 20 paradas únicas de San Miguel en orden exacto de recorrido (sin duplicar base ni cierre)
            DataSet dsParadas = c.Consultar($@"
                SELECT rp.id_parada, p.nombre, MIN(h.hora) AS hora
                FROM ruta_parada rp
                INNER JOIN paradas p ON p.id_parada = rp.id_parada
                LEFT JOIN horarios h ON h.id_ruta = rp.id_ruta
                    AND h.id_parada = rp.id_parada
                    AND h.id_camion = (SELECT id FROM camiones WHERE identificador = '{cmbCamion.Text}' LIMIT 1)
                    AND h.hora > '{horaInicio}'
                    AND h.hora < '{horaFin}'
                WHERE rp.id_ruta = 2
                GROUP BY rp.id_parada, p.nombre, rp.orden
                ORDER BY rp.orden ASC;", "horarios");

            DataTable tabla = dsParadas.Tables["horarios"];
            dtgParadas.DataSource = tabla;

            paradas.Clear();
            int ultimaP = -1;

            for (int i = 0; i < tabla.Rows.Count; i++)
            {
                paradas.Add(tabla.Rows[i]["nombre"].ToString());
                if (Convert.ToInt32(tabla.Rows[i]["id_parada"]) == idUltimaParada)
                {
                    ultimaP = i;
                }
            }

            MostrarParadas(paradas, ultimaP, horaPaso);
        }
    }
}