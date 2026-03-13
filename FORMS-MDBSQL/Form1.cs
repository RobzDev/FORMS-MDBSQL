using Microsoft.Data.SqlClient;
using MySqlConnector;
using System.Data;
using System.Windows.Forms;

namespace FORMS_MDBSQL
{
    public partial class Form1 : Form
    {
        // Constantes para connection strings
        private const string SQL_CONNECTION = "Server=localhost,1433;Database=db_access;User Id=sa;Password=bennyPERRY97?;TrustServerCertificate=True";
        private const string MARIA_CONNECTION = "Server=localhost;Port=3306;Database=db_access;Uid=root;Pwd=bennyPERRY97?;";

        public Form1()
        {
            InitializeComponent();
            PoblarCbDataBase();
            PoblarCbTables();
        }

        // Poblar combo de bases de datos disponibles
        private void PoblarCbDataBase()
        {
            cbDataBase.Items.Clear();
            cbDataBase.Items.Add("SQL SERVER");
            cbDataBase.Items.Add("MARIA DB");
            cbDataBase.SelectedIndex = 0;
        }

        // Obtener connection string según selección
        private string GetConnectionString(string database) => database switch
        {
            "SQL SERVER" => SQL_CONNECTION,
            "MARIA DB" => MARIA_CONNECTION,
            _ => throw new ArgumentException($"Base de datos no soportada: {database}")
        };

        // Crear conexión según tipo
        private IDbConnection CrearConexion(string database)
        {
            return database switch
            {
                "SQL SERVER" => new SqlConnection(SQL_CONNECTION),
                "MARIA DB" => new MySqlConnection(MARIA_CONNECTION),
                _ => throw new ArgumentException($"Base de datos no soportada: {database}")
            };
        }

        // Poblar combo de tablas desde SQL Server (referencia)
        private void PoblarCbTables()
        {
            try
            {
                cbTables.Items.Clear();

                using var conn = new SqlConnection(SQL_CONNECTION);
                conn.Open();

                // Query para obtener tablas de usuario (excluye system tables)
                string query = @"
                    SELECT TABLE_NAME 
                    FROM INFORMATION_SCHEMA.TABLES 
                    WHERE TABLE_TYPE = 'BASE TABLE' 
                    AND TABLE_SCHEMA = 'dbo'
                    ORDER BY TABLE_NAME";

                using var cmd = new SqlCommand(query, conn);
                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    cbTables.Items.Add(reader["TABLE_NAME"].ToString());
                }

                if (cbTables.Items.Count > 0)
                    cbTables.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar tablas: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Validar que haya tabla seleccionada
        private string ValidateCbTables()
        {
            if (cbTables.SelectedItem == null)
            {
                MessageBox.Show("Selecciona una tabla", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return string.Empty;
            }

            string tabla = cbTables.SelectedItem.ToString();

            // Sanitización básica contra SQL Injection
            if (!EsNombreTablaValido(tabla))
            {
                MessageBox.Show("Nombre de tabla inválido", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return string.Empty;
            }

            return tabla;
        }

        // Validar que el nombre de tabla solo contenga caracteres permitidos
        private bool EsNombreTablaValido(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre)) return false;

            // Solo letras, números y guion bajo, máximo 128 caracteres
            return nombre.Length <= 128 &&
                   nombre.All(c => char.IsLetterOrDigit(c) || c == '_');
        }

        // Evento: cambio de base de datos
        private void cbDataBase_SelectedIndexChanged(object sender, EventArgs e)
        {
            RecargarDatos();
        }

        // Evento: cambio de tabla (agregar este evento al designer)
        private void cbTables_SelectedIndexChanged(object sender, EventArgs e)
        {
            RecargarDatos();
        }

        // Método central para recargar datos
        private void RecargarDatos()
        {
            string db = cbDataBase.SelectedItem?.ToString() ?? "";
            string tabla = ValidateCbTables();

            if (string.IsNullOrEmpty(tabla)) return;

            CargarDatos(db, tabla);
        }

        // Cargar datos en el DataGridView
        private void CargarDatos(string database, string tabla)
        {
            try
            {
                using var conn = CrearConexion(database);
                conn.Open();

                var dt = new DataTable();

                // Usar el adapter correcto según el tipo de conexión
                switch (conn)
                {
                    case SqlConnection sqlConn:
                        new SqlDataAdapter($"SELECT * FROM [{tabla}]", sqlConn).Fill(dt);
                        break;

                    case MySqlConnection myConn:
                        new MySqlDataAdapter($"SELECT * FROM `{tabla}`", myConn).Fill(dt);
                        break;
                }

                dtgData.DataSource = dt;

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Método para refrescar manualmente (botón opcional)
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            PoblarCbTables();
            RecargarDatos();
        }

        // Doble clic en celda para ver detalle (opcional)
        private void dtgData_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dtgData.Rows[e.RowIndex];
            var valores = string.Join(" | ",
                row.Cells.Cast<DataGridViewCell>()
                    .Select(c => $"{c.OwningColumn.HeaderText}: {c.Value}"));

            MessageBox.Show(valores, "Detalle de Registro",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

    }
}