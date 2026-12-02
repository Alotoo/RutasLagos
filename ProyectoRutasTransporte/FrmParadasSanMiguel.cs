using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AccesoDatos;

namespace ProyectoRutasTransporte
{
    public partial class FrmParadasSanMiguel : Form
    {
        Conectar conexion = new Conectar("localhost", "root", "", "proyectorutas");
        bool cargando = true;
        public FrmParadasSanMiguel()
        {
            InitializeComponent();
            ManejadorDiseno.AplicarParadas(this, true, btnRegresar_Click_1);
            this.Load += FrmParadasSanMiguel_Load;
            cmbUnidad.SelectedIndexChanged += Filtro_Changed;
            cmbHorario.SelectedIndexChanged += Filtro_Changed;
        }


        private void btnRegresar_Click_1(object sender, EventArgs e)
        {
            FrmRutaSanMiguel m = new FrmRutaSanMiguel();
            m.Show();
            this.Hide();
        }


        private void FrmParadasSanMiguel_Load(object sender, EventArgs e)
        {
            CargarUnidades();
            CargarHorarios();
            CargarHorarios2();
            cargando = false;
            MostrarDatos();
        }

        private void CargarUnidades()
        {
            string consulta = @"
                SELECT 0 AS id, 'Todas las unidades' AS identificador
                UNION ALL
                SELECT c.id, c.identificador
                FROM camiones c
                INNER JOIN rutas r ON c.fk_ruta = r.id_ruta
                WHERE r.nombre = 'San Miguel'
                ORDER BY id ASC, identificador ASC";

            DataSet ds = conexion.Consultar(consulta, "camiones");

            cmbUnidad.DataSource = ds.Tables["camiones"];
            cmbUnidad.DisplayMember = "identificador";
            cmbUnidad.ValueMember = "id";
            cmbUnidad.SelectedIndex = 0;
        }

        private void CargarHorarios()
        {
            List<string> horasCerradas = new List<string> { "Todos" };
            for (int h = 6; h <= 22; h++)
            {
                horasCerradas.Add($"{h:D2}:00:00");
            }

            cmbHorario.DataSource = horasCerradas;
            cmbHorario.SelectedIndex = 0;
        }

        private void CargarHorarios2()
        {
            List<string> horasCerradas = new List<string> { "Todos" };
            for (int h = 6; h <= 22; h++)
            {
                horasCerradas.Add($"{h:D2}:00:00");
            }

            cmbHorario2.DataSource = horasCerradas;
            cmbHorario2.SelectedIndex = 0;
        }

        private void Filtro_Changed(object sender, EventArgs e)
        {
            if (cargando) return;
            MostrarDatos();
        }

        private void MostrarDatos()
        {
            if (cargando) return;

            string filtroUnidad = "";
            if (!string.IsNullOrEmpty(cmbUnidad.Text) && cmbUnidad.Text != "Todas las unidades")
            {
                filtroUnidad = $" AND c.identificador = '{cmbUnidad.Text}'";
            }

            string filtroHoraInicio = "";
            if (!string.IsNullOrEmpty(cmbHorario.Text) && cmbHorario.Text != "Todos")
            {
                filtroHoraInicio = $" AND h.hora >= '{cmbHorario.Text}'";
            }

            string filtroHoraFin = "";
            if (!string.IsNullOrEmpty(cmbHorario2.Text) && cmbHorario2.Text != "Todos")
            {
                filtroHoraFin = $" AND h.hora <= '{cmbHorario2.Text}'";
            }

            string consulta = $@"
                SELECT
                    c.identificador AS Unidad,
                    p.nombre AS Parada,
                    TIME_FORMAT(h.hora, '%H:%i') AS Horario
                FROM horarios h
                JOIN rutas r ON r.id_ruta = h.id_ruta
                JOIN paradas p ON p.id_parada = h.id_parada
                JOIN ruta_parada rp ON rp.id_ruta = h.id_ruta AND rp.id_parada = h.id_parada
                JOIN camiones c ON c.id = h.id_camion
                WHERE r.nombre = 'San Miguel'
                  {filtroUnidad}
                  {filtroHoraInicio}
                  {filtroHoraFin}
                ORDER BY h.hora ASC;";

            DataSet ds = conexion.Consultar(consulta, "horarios");

            dtgDatos.DataSource = ds.Tables["horarios"];
            dtgDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            foreach (DataGridViewColumn columna in dtgDatos.Columns)
            {
                columna.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }

        private void cmbUnidad_SelectedValueChanged(object sender, EventArgs e)
        {
            MostrarDatos();
        }

        private void cmbHorario_SelectedValueChanged(object sender, EventArgs e)
        {
            MostrarDatos();
        }

        private void cmbHorario2_SelectedValueChanged(object sender, EventArgs e)
        {
            MostrarDatos();
        }
    }

}