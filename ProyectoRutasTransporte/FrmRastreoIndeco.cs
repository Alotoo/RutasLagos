using AccesoDatos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoRutasTransporte
{
    public partial class FrmRastreoIndeco : Form
    {
        Conectar c;
        List<string> paradas = new List<string>();
        // -------------------- INICIO DE CAMBIO --------------------
        System.Windows.Forms.Timer tmrActualizar = new System.Windows.Forms.Timer();
        string ultimoIdEscaneo = "";
        // --------------------- FIN DE CAMBIO ----------------------

        public FrmRastreoIndeco()
        {
            InitializeComponent();
            ManejadorDiseno.AplicarRastreo(this, false, btnRegresar_Click_1);
            c = new Conectar("localhost", "root", "", "proyectorutas");

            DataSet ds = c.Consultar("SELECT id,identificador FROM camiones WHERE fk_ruta=1", "camiones");
            cmbCamion.DataSource = ds.Tables["camiones"];
            cmbCamion.DisplayMember = "identificador";
            cmbCamion.ValueMember = "id";
            cmbCamion.SelectedIndex = -1;

            // -------------------- INICIO DE CAMBIO --------------------
            tmrActualizar.Interval = 2000;
            tmrActualizar.Tick += tmrActualizar_Tick;
            tmrActualizar.Start();
            // --------------------- FIN DE CAMBIO ----------------------
        }

        private void MostrarParadas(List<string> paradas, int ultimaParada)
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

                // Azul si ya pasó, gris si todavía no
                indicador.ForeColor = i <= ultimaParada
                    ? Color.FromArgb(0, 89, 193)
                    : Color.LightGray;

                // Nombre de la parada
                Label nombre = new Label();
                nombre.Text = paradas[i];
                nombre.Font = new Font("Arial", 11, FontStyle.Bold);
                nombre.AutoSize = true;
                nombre.Location = new Point(75, y + 10);
                nombre.Text += i == ultimaParada ?
                    $@" hora:{DateTime.Parse(c.ConsultarDato($@"SELECT rp.fecha_hora_escaneo
                    FROM registro_paso rp
                    INNER JOIN paradas p ON p.id_parada = rp.fk_parada
                    INNER JOIN camiones c ON c.id = rp.fk_camion
                    WHERE c.identificador='{cmbCamion.Text}'
                    ORDER BY rp.id desc
                    LIMIT 1;")).ToString("HH:mm:ss")}" : "";

                // Agregar controles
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
            FrmRutaIndeco m = new FrmRutaIndeco();
            m.Show();
            this.Hide();
        }

        private void FrmRastreoIndeco_Load(object sender, EventArgs e)
        {
        }

        // -------------------- INICIO DE CAMBIO --------------------
        private void tmrActualizar_Tick(object sender, EventArgs e)
        {
            if (cmbCamion.SelectedIndex == -1 || string.IsNullOrEmpty(cmbCamion.Text))
                return;

            string idActual = c.ConsultarDato(
                $"SELECT rp.id FROM registro_paso rp INNER JOIN camiones c ON c.id = rp.fk_camion WHERE c.identificador='{cmbCamion.Text}' ORDER BY rp.id DESC LIMIT 1;");

            if (!string.IsNullOrEmpty(idActual) && idActual != "no" && idActual != ultimoIdEscaneo)
            {
                cmbCamion_SelectedValueChanged(null, EventArgs.Empty);
            }
        }
        // --------------------- FIN DE CAMBIO ----------------------

        private void cmbCamion_SelectedValueChanged(object sender, EventArgs e)
        {
            TimeSpan horaActual = new TimeSpan();
            try
            {
                horaActual = DateTime.Parse($"{c.ConsultarDato($"SELECT rp.fecha_hora_escaneo FROM registro_paso rp INNER JOIN paradas p ON p.id_parada = rp.fk_parada INNER JOIN camiones c ON c.id = rp.fk_camion WHERE c.identificador='{cmbCamion.Text}' ORDER BY rp.id DESC LIMIT 1;")}").TimeOfDay;
            }
            catch (Exception)
            {
                cmbCamion.SelectedIndex = -1;
                return;
            }

            // -------------------- INICIO DE CAMBIO --------------------
            ultimoIdEscaneo = c.ConsultarDato(
                $"SELECT rp.id FROM registro_paso rp INNER JOIN camiones c ON c.id = rp.fk_camion WHERE c.identificador='{cmbCamion.Text}' ORDER BY rp.id DESC LIMIT 1;");
            // --------------------- FIN DE CAMBIO ----------------------

            if (cmbCamion.Text.Equals("IND-001") && horaActual > new TimeSpan(5, 59, 0) && horaActual < new TimeSpan(7, 2, 0))
            {
                CargarVuelta("Vuelta 1", "5:59", "7:02");
            }
            else if (cmbCamion.Text.Equals("IND-001") && horaActual > new TimeSpan(7, 3, 0) && horaActual < new TimeSpan(8, 7, 0))
            {
                CargarVuelta("Vuelta 2", "7:03", "8:07");
            }
            else if (cmbCamion.Text.Equals("IND-001") && horaActual > new TimeSpan(8, 8, 0) && horaActual < new TimeSpan(9, 11, 0))
            {
                CargarVuelta("Vuelta 3", "8:08", "9:11");
            }
            else if (cmbCamion.Text.Equals("IND-001") && horaActual > new TimeSpan(9, 12, 0) && horaActual < new TimeSpan(10, 15, 0))
            {
                CargarVuelta("Vuelta 4", "9:12", "10:15");
            }
            else if (cmbCamion.Text.Equals("IND-001") && horaActual > new TimeSpan(10, 16, 0) && horaActual < new TimeSpan(11, 20, 0))
            {
                CargarVuelta("Vuelta 5", "10:16", "11:20");
            }
            else if (cmbCamion.Text.Equals("IND-001") && horaActual > new TimeSpan(11, 21, 0) && horaActual < new TimeSpan(12, 24, 0))
            {
                CargarVuelta("Vuelta 6", "11:21", "12:24");
            }
            else if (cmbCamion.Text.Equals("IND-001") && horaActual > new TimeSpan(12, 25, 0) && horaActual < new TimeSpan(13, 28, 0))
            {
                CargarVuelta("Vuelta 7", "12:25", "13:28");
            }
            else if (cmbCamion.Text.Equals("IND-001") && horaActual > new TimeSpan(13, 39, 0) && horaActual < new TimeSpan(14, 43, 0))
            {
                CargarVuelta("Vuelta 8", "13:39", "14:43");
            }
            else if (cmbCamion.Text.Equals("IND-001") && horaActual > new TimeSpan(14, 44, 0) && horaActual < new TimeSpan(15, 47, 0))
            {
                CargarVuelta("Vuelta 9", "14:44", "15:47");
            }
            else if (cmbCamion.Text.Equals("IND-001") && horaActual > new TimeSpan(15, 48, 0) && horaActual < new TimeSpan(16, 51, 0))
            {
                CargarVuelta("Vuelta 10", "15:48", "16:51");
            }
            else if (cmbCamion.Text.Equals("IND-001") && horaActual > new TimeSpan(16, 52, 0) && horaActual < new TimeSpan(17, 56, 0))
            {
                CargarVuelta("Vuelta 11", "16:52", "17:56");
            }
            else if (cmbCamion.Text.Equals("IND-001") && horaActual > new TimeSpan(17, 57, 0) && horaActual < new TimeSpan(19, 0, 0))
            {
                CargarVuelta("Vuelta 12", "17:57", "19:00");
            }
            else if (cmbCamion.Text.Equals("IND-001") && horaActual > new TimeSpan(19, 1, 0) && horaActual < new TimeSpan(20, 4, 0))
            {
                CargarVuelta("Vuelta 13", "19:01", "20:04");
            }
            else if (cmbCamion.Text.Equals("IND-001") && horaActual > new TimeSpan(20, 5, 0) && horaActual < new TimeSpan(21, 9, 0))
            {
                CargarVuelta("Vuelta 14", "20:05", "21:09");
            }
            else if (cmbCamion.Text.Equals("IND-001") && horaActual > new TimeSpan(21, 10, 0) && horaActual < new TimeSpan(22, 13, 0))
            {
                CargarVuelta("Vuelta 15", "21:10", "22:13");
            }
            else if (cmbCamion.Text.Equals("IND-002") && horaActual > new TimeSpan(5, 59, 0) && horaActual < new TimeSpan(6, 22, 0))
            {
                CargarVuelta("Vuelta 1", "5:59", "6:22");
            }
            else if (cmbCamion.Text.Equals("IND-002") && horaActual > new TimeSpan(6, 21, 0) && horaActual < new TimeSpan(7, 25, 0))
            {
                CargarVuelta("Vuelta 2", "6:21", "7:25");
            }
            else if (cmbCamion.Text.Equals("IND-002") && horaActual > new TimeSpan(7, 25, 0) && horaActual < new TimeSpan(8, 29, 0))
            {
                CargarVuelta("Vuelta 3", "7:25", "8:29");
            }
            else if (cmbCamion.Text.Equals("IND-002") && horaActual > new TimeSpan(8, 29, 0) && horaActual < new TimeSpan(9, 33, 0))
            {
                CargarVuelta("Vuelta 4", "8:29", "9:33");
            }
            else if (cmbCamion.Text.Equals("IND-002") && horaActual > new TimeSpan(9, 33, 0) && horaActual < new TimeSpan(10, 37, 0))
            {
                CargarVuelta("Vuelta 5", "9:33", "10:37");
            }
            else if (cmbCamion.Text.Equals("IND-002") && horaActual > new TimeSpan(10, 37, 0) && horaActual < new TimeSpan(11, 42, 0))
            {
                CargarVuelta("Vuelta 6", "10:37", "11:42");
            }
            else if (cmbCamion.Text.Equals("IND-002") && horaActual > new TimeSpan(11, 42, 0) && horaActual < new TimeSpan(12, 46, 0))
            {
                CargarVuelta("Vuelta 7", "11:42", "12:46");
            }
            else if (cmbCamion.Text.Equals("IND-002") && horaActual > new TimeSpan(12, 46, 0) && horaActual < new TimeSpan(13, 50, 0))
            {
                CargarVuelta("Vuelta 8", "12:46", "13:50");
            }
            else if (cmbCamion.Text.Equals("IND-002") && horaActual > new TimeSpan(14, 0, 0) && horaActual < new TimeSpan(15, 3, 0))
            {
                CargarVuelta("Vuelta 9", "14:00", "15:03");
            }
            else if (cmbCamion.Text.Equals("IND-002") && horaActual > new TimeSpan(15, 4, 0) && horaActual < new TimeSpan(16, 7, 0))
            {
                CargarVuelta("Vuelta 10", "15:04", "16:07");
            }
            else if (cmbCamion.Text.Equals("IND-002") && horaActual > new TimeSpan(16, 8, 0) && horaActual < new TimeSpan(17, 11, 0))
            {
                CargarVuelta("Vuelta 11", "16:08", "17:11");
            }
            else if (cmbCamion.Text.Equals("IND-002") && horaActual > new TimeSpan(17, 12, 0) && horaActual < new TimeSpan(18, 16, 0))
            {
                CargarVuelta("Vuelta 12", "17:12", "18:16");
            }
            else if (cmbCamion.Text.Equals("IND-002") && horaActual > new TimeSpan(18, 16, 0) && horaActual < new TimeSpan(19, 20, 0))
            {
                CargarVuelta("Vuelta 13", "18:16", "19:20");
            }
            else if (cmbCamion.Text.Equals("IND-002") && horaActual > new TimeSpan(19, 20, 0) && horaActual < new TimeSpan(20, 24, 0))
            {
                CargarVuelta("Vuelta 14", "19:20", "20:24");
            }
            else if (cmbCamion.Text.Equals("IND-002") && horaActual > new TimeSpan(20, 24, 0) && horaActual < new TimeSpan(21, 28, 0))
            {
                CargarVuelta("Vuelta 15", "20:24", "21:28");
            }
            // -------------------- INICIO DE CAMBIO --------------------
            // Respaldo para escaneos fuera de horario o en huecos entre vueltas
            else
            {
                CargarVuelta("Vuelta en curso", "00:00", "23:59");
            }
            // --------------------- FIN DE CAMBIO ----------------------
        }

        private void CargarVuelta(string vuelta, string horaInicio, string horaFin)
        {
            // -------------------- INICIO DE CAMBIO --------------------
            // Si entró por el else de respaldo ("00:00" a "23:59"), carga las 18 paradas
            // únicas de Indeco desde ruta_parada para no repetir las 15 vueltas de horarios.
            if (horaInicio == "00:00")
            {
                lblVuelta.Text = vuelta;

                DataTable tabla = c.Consultar($@"
                    SELECT rp.id_parada, p.nombre
                    FROM ruta_parada rp
                    INNER JOIN paradas p ON p.id_parada = rp.id_parada
                    WHERE rp.id_ruta = 1
                    ORDER BY rp.orden ASC;",
                    "horarios"
                ).Tables["horarios"];

                if (tabla == null) return;

                dtgParadas.DataSource = tabla;

                string idParadaStr = c.ConsultarDato(
                    $"SELECT rp.fk_parada FROM registro_paso rp INNER JOIN camiones c ON c.id = rp.fk_camion WHERE c.identificador='{cmbCamion.Text}' ORDER BY rp.id DESC LIMIT 1;");
                int idUltimaParada = -1;
                int tempId;
                if (int.TryParse(idParadaStr, out tempId))
                {
                    idUltimaParada = tempId;
                }

                paradas.Clear();
                int ultimaRespaldo = -1;

                for (int i = 0; i < tabla.Rows.Count; i++)
                {
                    paradas.Add(tabla.Rows[i]["nombre"].ToString());
                    if (Convert.ToInt32(tabla.Rows[i]["id_parada"]) == idUltimaParada)
                    {
                        ultimaRespaldo = i;
                    }
                }

                MostrarParadas(paradas, ultimaRespaldo);
                return;
            }
            // --------------------- FIN DE CAMBIO ----------------------

            lblVuelta.Text = c.ConsultarDato(
                $"SELECT \"{vuelta}\" " +
                $"FROM horarios h " +
                $"JOIN camiones c ON c.id = h.id_camion " +
                $"JOIN paradas p ON p.id_parada = h.id_parada " +
                $"WHERE c.identificador = '{cmbCamion.Text}' " +
                $"AND h.hora > '{horaInicio}' " +
                $"AND h.hora < CURTIME() " +
                $"ORDER BY h.hora ASC LIMIT 1;"
            );

            int ultimaP = int.Parse(c.ConsultarDato(
                $"SELECT COUNT(*) FROM horarios h JOIN camiones c ON c.id = h.id_camion JOIN paradas p ON p.id_parada = h.id_parada WHERE c.identificador = '{cmbCamion.Text}' AND h.hora > '{horaInicio}' AND h.hora < '{horaFin}' AND p.id_parada<(SELECT p.id_parada FROM registro_paso rp INNER JOIN paradas p ON p.id_parada = rp.fk_parada INNER JOIN camiones c ON c.id = rp.fk_camion WHERE c.identificador='{cmbCamion.Text}' ORDER BY rp.id desc LIMIT 1) ORDER BY h.hora;"
            ));

            dtgParadas.DataSource = c.Consultar(
                $"SELECT p.nombre,h.hora " +
                $"FROM horarios h " +
                $"JOIN camiones c ON c.id = h.id_camion " +
                $"JOIN paradas p ON p.id_parada = h.id_parada " +
                $"WHERE c.identificador = '{cmbCamion.Text}' " +
                $"AND h.hora > '{horaInicio}' " +
                $"AND h.hora < '{horaFin}' " +
                $"ORDER BY h.hora ASC;",
                "horarios"
            ).Tables["horarios"];

            paradas.Clear();

            foreach (DataGridViewRow item in dtgParadas.Rows)
            {
                if (item.Cells["nombre"].Value != null)
                    paradas.Add($"{item.Cells["nombre"].Value.ToString()}");
            }

            MostrarParadas(paradas, ultimaP);
        }
    }
}