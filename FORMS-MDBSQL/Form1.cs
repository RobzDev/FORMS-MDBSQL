using Microsoft.Data.SqlClient;
using MySqlConnector;
using System.Data;
using System.Windows.Forms;

namespace FORMS_MDBSQL
{
    public partial class Form1 : Form
    {
        // ─── Connection strings ──────────────────────────────────────────────
        private const string SQL_CONNECTION =
            "Server=localhost,1433;Database=db_access;User Id=sa;Password=bennyPERRY97?;TrustServerCertificate=True";
        private const string MARIA_CONNECTION =
            "Server=localhost;Port=3306;Database=db_access;Uid=root;Pwd=bennyPERRY97?;";

        // DataTable en memoria que respalda el grid
        private DataTable _dataTable = new();

        // Guarda qué columna es la PK (se detecta automáticamente como col[0])
        private string _pkColumn = string.Empty;

        public Form1()
        {
            InitializeComponent();
            PoblarCbDataBase();
            PoblarCbTables();
            ConfigurarGrid();
        }

        // ─── Configuración inicial del DataGridView ──────────────────────────
        private void ConfigurarGrid()
        {
            dtgData.AllowUserToAddRows = false; // filas nuevas las gestionamos nosotros
            dtgData.AllowUserToDeleteRows = false;
            
        }

        // ─── Combos ──────────────────────────────────────────────────────────
        private void PoblarCbDataBase()
        {
            cbDataBase.Items.Clear();
            cbDataBase.Items.Add("SQL SERVER");
            cbDataBase.Items.Add("MARIA DB");
            cbDataBase.SelectedIndex = 0;
        }

        private void PoblarCbTables()
        {
            try
            {
                cbTables.Items.Clear();
                using var conn = new SqlConnection(SQL_CONNECTION);
                conn.Open();

                string query = @"
                    SELECT TABLE_NAME
                    FROM INFORMATION_SCHEMA.TABLES
                    WHERE TABLE_TYPE = 'BASE TABLE' AND TABLE_SCHEMA = 'dbo'
                    ORDER BY TABLE_NAME";

                using var cmd = new SqlCommand(query, conn);
                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                    cbTables.Items.Add(reader["TABLE_NAME"].ToString());

                if (cbTables.Items.Count > 0)
                    cbTables.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar tablas: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ─── Helpers ─────────────────────────────────────────────────────────
        private IDbConnection CrearConexion(string database) => database switch
        {
            "SQL SERVER" => new SqlConnection(SQL_CONNECTION),
            "MARIA DB" => new MySqlConnection(MARIA_CONNECTION),
            _ => throw new ArgumentException($"BD no soportada: {database}")
        };

        private string ValidarTabla()
        {
            if (cbTables.SelectedItem == null)
            {
                MessageBox.Show("Selecciona una tabla.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return string.Empty;
            }

            string tabla = cbTables.SelectedItem.ToString()!;
            if (!tabla.All(c => char.IsLetterOrDigit(c) || c == '_') || tabla.Length > 128)
            {
                MessageBox.Show("Nombre de tabla inválido.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return string.Empty;
            }
            return tabla;
        }

        private string DbActual => cbDataBase.SelectedItem?.ToString() ?? "SQL SERVER";

        /// <summary>Envuelve un identificador según el motor.</summary>
        private string Q(string nombre) =>
            DbActual == "SQL SERVER" ? $"[{nombre}]" : $"`{nombre}`";

        // ─── Carga de datos ───────────────────────────────────────────────────
        private void CargarDatos(string database, string tabla)
        {
            try
            {
                using var conn = CrearConexion(database);
                conn.Open();

                _dataTable = new DataTable();

                switch (conn)
                {
                    case SqlConnection sql:
                        new SqlDataAdapter($"SELECT * FROM [{tabla}]", sql).Fill(_dataTable);
                        break;
                    case MySqlConnection my:
                        new MySqlDataAdapter($"SELECT * FROM `{tabla}`", my).Fill(_dataTable);
                        break;
                }

                // La primera columna se asume como PK
                _pkColumn = _dataTable.Columns.Count > 0
                    ? _dataTable.Columns[0].ColumnName
                    : string.Empty;

                dtgData.DataSource = _dataTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RecargarDatos()
        {
            string tabla = ValidarTabla();
            if (string.IsNullOrEmpty(tabla)) return;
            CargarDatos(DbActual, tabla);
        }

        // ─── Eventos de combos ────────────────────────────────────────────────
        private void cbDataBase_SelectedIndexChanged(object sender, EventArgs e) => RecargarDatos();
        private void cbTables_SelectedIndexChanged(object sender, EventArgs e) => RecargarDatos();

        // ─── BOTÓN REFRESH ────────────────────────────────────────────────────
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            PoblarCbTables();
            RecargarDatos();
        }

        // ═════════════════════════════════════════════════════════════════════
        //  CRUD — INSERT
        // ═════════════════════════════════════════════════════════════════════
        /// <summary>
        /// Muestra un diálogo con un campo por columna (excepto la PK si es identity)
        /// y ejecuta INSERT en la BD activa.
        /// </summary>
        private void btnInsertar_Click(object sender, EventArgs e)
        {
            string tabla = ValidarTabla();
            if (string.IsNullOrEmpty(tabla) || _dataTable.Columns.Count == 0) return;

            // Construir formulario dinámico
            using var dlg = new InsertDialog(_dataTable, _pkColumn);
            if (dlg.ShowDialog() != DialogResult.OK) return;

            // dlg.Valores contiene columna -> valor (sin la PK)
            var valores = dlg.Valores;

            // Validar que no haya campos vacíos
            if (valores.Any(v => string.IsNullOrWhiteSpace(v.Value?.ToString())))
            {
                MessageBox.Show("Todos los campos son obligatorios.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Construir INSERT
            var columnas = string.Join(", ", valores.Keys.Select(c => Q(c)));
            var parametros = string.Join(", ", valores.Keys.Select(c => "@" + c));
            string sql = $"INSERT INTO {Q(tabla)} ({columnas}) VALUES ({parametros})";

            try
            {
                using var conn = CrearConexion(DbActual);
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = sql;

                foreach (var (col, val) in valores)
                    AgregarParametro(cmd, "@" + col, val ?? DBNull.Value);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Registro insertado correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                RecargarDatos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al insertar: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ═════════════════════════════════════════════════════════════════════
        //  CRUD — UPDATE
        // ═════════════════════════════════════════════════════════════════════
        /// <summary>
        /// Toma la fila seleccionada en el grid, muestra un diálogo con los valores
        /// actuales y ejecuta UPDATE usando la PK como condición.
        /// </summary>
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            string tabla = ValidarTabla();
            if (string.IsNullOrEmpty(tabla) || string.IsNullOrEmpty(_pkColumn)) return;

            if (dtgData.CurrentRow == null || dtgData.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Selecciona una fila para actualizar.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Obtener DataRow subyacente
            var dataRow = ((DataRowView)dtgData.CurrentRow.DataBoundItem).Row;
            var pkValue = dataRow[_pkColumn];

            // Mostrar diálogo con valores actuales
            using var dlg = new InsertDialog(_dataTable, _pkColumn, dataRow);
            if (dlg.ShowDialog() != DialogResult.OK) return;

            var valores = dlg.Valores;

            if (valores.Any(v => string.IsNullOrWhiteSpace(v.Value?.ToString())))
            {
                MessageBox.Show("Todos los campos son obligatorios.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // SET col1=@col1, col2=@col2 ...
            var setClause = string.Join(", ", valores.Keys.Select(c => $"{Q(c)} = @{c}"));
            string sql = $"UPDATE {Q(tabla)} SET {setClause} WHERE {Q(_pkColumn)} = @__pk";

            try
            {
                using var conn = CrearConexion(DbActual);
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = sql;

                foreach (var (col, val) in valores)
                    AgregarParametro(cmd, "@" + col, val ?? DBNull.Value);

                AgregarParametro(cmd, "@__pk", pkValue);

                int rows = cmd.ExecuteNonQuery();
                MessageBox.Show($"{rows} registro(s) actualizado(s).", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                RecargarDatos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ═════════════════════════════════════════════════════════════════════
        //  CRUD — DELETE
        // ═════════════════════════════════════════════════════════════════════
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            string tabla = ValidarTabla();
            if (string.IsNullOrEmpty(tabla) || string.IsNullOrEmpty(_pkColumn)) return;

            if (dtgData.CurrentRow == null || dtgData.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Selecciona una fila para eliminar.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var dataRow = ((DataRowView)dtgData.CurrentRow.DataBoundItem).Row;
            var pkValue = dataRow[_pkColumn];

            var confirm = MessageBox.Show(
                $"¿Eliminar el registro con {_pkColumn} = {pkValue}?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            string sql = $"DELETE FROM {Q(tabla)} WHERE {Q(_pkColumn)} = @__pk";

            try
            {
                using var conn = CrearConexion(DbActual);
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = sql;
                AgregarParametro(cmd, "@__pk", pkValue);

                int rows = cmd.ExecuteNonQuery();
                MessageBox.Show($"{rows} registro(s) eliminado(s).", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                RecargarDatos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ─── Helper: agregar parámetro independiente del driver ──────────────
        private static void AgregarParametro(IDbCommand cmd, string nombre, object? valor)
        {
            var p = cmd.CreateParameter();
            p.ParameterName = nombre;
            p.Value = valor ?? DBNull.Value;
            cmd.Parameters.Add(p);
        }

        // ─── Detalle en doble clic (sin cambios) ─────────────────────────────
        private void dtgData_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dtgData.Rows[e.RowIndex];
            var vals = string.Join(" | ",
                row.Cells.Cast<DataGridViewCell>()
                   .Select(c => $"{c.OwningColumn.HeaderText}: {c.Value}"));
            MessageBox.Show(vals, "Detalle", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // CellValueChanged ya no es necesario con este enfoque, se puede dejar vacío
        private void dtgData_CellValueChanged(object sender, DataGridViewCellEventArgs e) { }
    }


    // ═════════════════════════════════════════════════════════════════════════
    //  DIÁLOGO GENÉRICO — INSERT / UPDATE
    // ═════════════════════════════════════════════════════════════════════════
    /// <summary>
    /// Genera dinámicamente un formulario con Label + TextBox por cada columna
    /// editable de la tabla (excluye la PK en modo INSERT).
    /// </summary>
    public class InsertDialog : Form
    {
        public Dictionary<string, object?> Valores { get; } = new();

        private readonly List<(string columna, TextBox tb)> _campos = new();

        /// <param name="dt">DataTable de referencia para saber columnas y tipos.</param>
        /// <param name="pkColumn">Nombre de la columna PK (se omite en INSERT).</param>
        /// <param name="fila">Si se pasa, modo UPDATE: precarga valores actuales.</param>
        public InsertDialog(DataTable dt, string pkColumn, DataRow? fila = null)
        {
            bool esUpdate = fila != null;
            Text = esUpdate ? "Actualizar Registro" : "Insertar Registro";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            int y = 16;
            int width = 380;
            int lw = 130;
            int tbw = 200;
            int rowH = 32;

            foreach (DataColumn col in dt.Columns)
            {
                // En INSERT omitimos la PK (asumimos IDENTITY / AUTO_INCREMENT)
                if (!esUpdate && col.ColumnName == pkColumn) continue;

                var lbl = new Label
                {
                    Text = col.ColumnName + ":",
                    Location = new Point(12, y + 4),
                    Width = lw,
                    Font = new Font("Segoe UI", 9)
                };

                var tb = new TextBox
                {
                    Location = new Point(lw + 16, y),
                    Width = tbw,
                    Font = new Font("Segoe UI", 9),
                    Tag = col,
                    // En UPDATE: prellenar con valor actual
                    Text = esUpdate ? fila![col.ColumnName]?.ToString() ?? "" : ""
                };

                // PK en UPDATE: solo lectura
                if (esUpdate && col.ColumnName == pkColumn)
                    tb.ReadOnly = true;

                Controls.Add(lbl);
                Controls.Add(tb);
                _campos.Add((col.ColumnName, tb));
                y += rowH;
            }

            // Botones
            var btnOk = new Button
            {
                Text = esUpdate ? "Actualizar" : "Insertar",
                DialogResult = DialogResult.None,    // lo manejamos nosotros
                Location = new Point(width - 200, y + 8),
                Width = 90
            };
            btnOk.Click += (_, _) =>
            {
                // Validar campos obligatorios (excepto PK en UPDATE que es readOnly)
                foreach (var (col, tb) in _campos)
                {
                    if (esUpdate && col == pkColumn) continue; // PK no se valida en update

                    if (string.IsNullOrWhiteSpace(tb.Text))
                    {
                        MessageBox.Show($"El campo '{col}' es obligatorio.", "Validación",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        tb.Focus();
                        return;
                    }
                }

                // Llenar resultado
                Valores.Clear();
                foreach (var (colNombre, tb) in _campos)
                {
                    // Intentar convertir al tipo de la columna
                    var col = (DataColumn)tb.Tag!;
                    try
                    {
                        Valores[colNombre] = string.IsNullOrWhiteSpace(tb.Text)
                            ? DBNull.Value
                            : Convert.ChangeType(tb.Text.Trim(), col.DataType);
                    }
                    catch
                    {
                        MessageBox.Show(
                            $"El valor '{tb.Text}' no es válido para '{colNombre}' (tipo {col.DataType.Name}).",
                            "Tipo inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        tb.Focus();
                        return;
                    }
                }

                DialogResult = DialogResult.OK;
                Close();
            };

            var btnCancel = new Button
            {
                Text = "Cancelar",
                DialogResult = DialogResult.Cancel,
                Location = new Point(width - 100, y + 8),
                Width = 80
            };

            Controls.Add(btnOk);
            Controls.Add(btnCancel);
            AcceptButton = btnOk;
            CancelButton = btnCancel;

            ClientSize = new Size(width + 20, y + 48);
        }
    }
}