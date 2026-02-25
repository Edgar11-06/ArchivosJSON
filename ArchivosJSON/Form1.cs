using System.Data;
using System.Text.Json;

namespace ArchivosJSON
{
    public partial class Form1 : Form
    {
        private string currentFilePath = string.Empty;
        private bool datosModificados = false;

        public Form1()
        {
            InitializeComponent();
            InicializarDataGridViews();
        }

        private void InicializarDataGridViews()
        {
            // Configurar DataGridView de propiedades
            dgvProperties.AutoGenerateColumns = false;
            dgvProperties.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Propiedad",
                HeaderText = "Propiedad",
                DataPropertyName = "Propiedad",
                Width = 150
            });
            dgvProperties.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Valor",
                HeaderText = "Valor",
                DataPropertyName = "Valor",
                Width = 200,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            // Permitir edición en dgvJsonData
            dgvJsonData.ReadOnly = false;
            dgvJsonData.CellValueChanged += (s, e) => datosModificados = true;
        }

        private void btnAbrir_Click(object sender, EventArgs e)
        {
            using OpenFileDialog openFileDialog = new()
            {
                Filter = "Archivos JSON (*.json)|*.json|Todos los archivos (*.*)|*.*",
                Title = "Seleccionar archivo JSON"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                CargarArchivoJson(openFileDialog.FileName);
            }
        }

        private void CargarArchivoJson(string filePath)
        {
            try
            {
                currentFilePath = filePath;
                txtRutaArchivo.Text = filePath;

                string jsonContent = File.ReadAllText(filePath);

                // Deserializar y mostrar en DataGridView
                using JsonDocument document = JsonDocument.Parse(jsonContent);
                JsonElement root = document.RootElement;

                if (root.ValueKind == JsonValueKind.Array)
                {
                    MostrarJsonArray(root);
                }
                else if (root.ValueKind == JsonValueKind.Object)
                {
                    MostrarJsonObject(root);
                }

                // Mostrar propiedades del archivo
                MostrarPropiedadesArchivo(filePath);

                datosModificados = false;

                MessageBox.Show("Archivo JSON cargado correctamente.", "Éxito", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar el archivo: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MostrarJsonArray(JsonElement jsonArray)
        {
            DataTable dt = new();
            bool columnsCreated = false;

            foreach (JsonElement item in jsonArray.EnumerateArray())
            {
                if (item.ValueKind == JsonValueKind.Object)
                {
                    DataRow row = dt.NewRow();

                    foreach (JsonProperty property in item.EnumerateObject())
                    {
                        if (!columnsCreated)
                        {
                            dt.Columns.Add(property.Name);
                        }
                        row[property.Name] = ObtenerValorJson(property.Value);
                    }

                    columnsCreated = true;
                    dt.Rows.Add(row);
                }
            }

            dgvJsonData.DataSource = dt;
        }

        private void MostrarJsonObject(JsonElement jsonObject)
        {
            DataTable dt = new();
            dt.Columns.Add("Propiedad");
            dt.Columns.Add("Valor");

            foreach (JsonProperty property in jsonObject.EnumerateObject())
            {
                DataRow row = dt.NewRow();
                row["Propiedad"] = property.Name;
                row["Valor"] = ObtenerValorJson(property.Value);
                dt.Rows.Add(row);
            }

            dgvJsonData.DataSource = dt;
        }

        private string ObtenerValorJson(JsonElement element)
        {
            return element.ValueKind switch
            {
                JsonValueKind.String => element.GetString() ?? string.Empty,
                JsonValueKind.Number => element.ToString(),
                JsonValueKind.True => "true",
                JsonValueKind.False => "false",
                JsonValueKind.Null => "null",
                JsonValueKind.Array => $"[Array con {element.GetArrayLength()} elementos]",
                JsonValueKind.Object => "[Objeto]",
                _ => element.ToString()
            };
        }

        private void MostrarPropiedadesArchivo(string filePath)
        {
            FileInfo fileInfo = new(filePath);
            List<PropiedadArchivo> propiedades = new()
            {
                new PropiedadArchivo { Propiedad = "Nombre", Valor = fileInfo.Name },
                new PropiedadArchivo { Propiedad = "Ruta Completa", Valor = fileInfo.FullName },
                new PropiedadArchivo { Propiedad = "Directorio", Valor = fileInfo.DirectoryName ?? "" },
                new PropiedadArchivo { Propiedad = "Extensión", Valor = fileInfo.Extension },
                new PropiedadArchivo { Propiedad = "Tamaño", Valor = $"{fileInfo.Length:N0} bytes" },
                new PropiedadArchivo { Propiedad = "Fecha Creación", Valor = fileInfo.CreationTime.ToString("dd/MM/yyyy HH:mm:ss") },
                new PropiedadArchivo { Propiedad = "Fecha Modificación", Valor = fileInfo.LastWriteTime.ToString("dd/MM/yyyy HH:mm:ss") },
                new PropiedadArchivo { Propiedad = "Fecha Acceso", Valor = fileInfo.LastAccessTime.ToString("dd/MM/yyyy HH:mm:ss") },
                new PropiedadArchivo { Propiedad = "Atributos", Valor = fileInfo.Attributes.ToString() },
                new PropiedadArchivo { Propiedad = "Solo Lectura", Valor = fileInfo.IsReadOnly ? "Sí" : "No" }
            };

            dgvProperties.DataSource = propiedades;
        }

        private void btnCrear_Click(object sender, EventArgs e)
        {
            using SaveFileDialog saveFileDialog = new()
            {
                Filter = "Archivos JSON (*.json)|*.json",
                Title = "Crear nuevo archivo JSON",
                DefaultExt = "json"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Preguntar cuántas columnas quiere
                    string? cantidadStr = Microsoft.VisualBasic.Interaction.InputBox(
                        "¿Cuántas columnas desea crear?",
                        "Número de Columnas",
                        "3");

                    if (string.IsNullOrWhiteSpace(cantidadStr))
                        return;

                    if (!int.TryParse(cantidadStr, out int cantidad) || cantidad <= 0)
                    {
                        MessageBox.Show("Debe ingresar un número válido mayor a 0.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Pedir el nombre de cada columna
                    List<string> columnas = new();
                    for (int i = 0; i < cantidad; i++)
                    {
                        string? nombreColumna = Microsoft.VisualBasic.Interaction.InputBox(
                            $"Ingrese el nombre de la columna {i + 1}:",
                            "Nombre de Columna",
                            $"columna{i + 1}");

                        if (string.IsNullOrWhiteSpace(nombreColumna))
                        {
                            MessageBox.Show("El nombre de la columna no puede estar vacío.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        columnas.Add(nombreColumna.Trim());
                    }

                    // Crear JSON array vacío
                    var jsonArray = new List<Dictionary<string, string>>();

                    string jsonString = JsonSerializer.Serialize(jsonArray, new JsonSerializerOptions
                    {
                        WriteIndented = true,
                        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                    });

                    File.WriteAllText(saveFileDialog.FileName, jsonString);
                    
                    // Cargar y crear estructura de DataTable con las columnas
                    currentFilePath = saveFileDialog.FileName;
                    txtRutaArchivo.Text = currentFilePath;
                    
                    DataTable dt = new();
                    foreach (var col in columnas)
                    {
                        dt.Columns.Add(col);
                    }
                    dgvJsonData.DataSource = dt;
                    
                    MostrarPropiedadesArchivo(currentFilePath);
                    datosModificados = false;

                    MessageBox.Show($"Archivo JSON creado correctamente con {cantidad} columnas:\n{string.Join(", ", columnas)}", 
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al crear el archivo: {ex.Message}", "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (dgvJsonData.DataSource is not DataTable dt)
            {
                MessageBox.Show("No hay un archivo JSON cargado.", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dt.Columns.Count == 0)
            {
                MessageBox.Show("El archivo no tiene columnas definidas.", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataRow newRow = dt.NewRow();
            
            // Pedir valores para cada columna
            foreach (DataColumn column in dt.Columns)
            {
                string? valor = Microsoft.VisualBasic.Interaction.InputBox(
                    $"Ingrese el valor para '{column.ColumnName}':",
                    "Agregar Línea",
                    "");

                newRow[column.ColumnName] = valor ?? string.Empty;
            }

            dt.Rows.Add(newRow);
            datosModificados = true;
            
            MessageBox.Show("Línea agregada correctamente. No olvide guardar los cambios.", "Éxito",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgvJsonData.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una línea para modificar.", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvJsonData.DataSource is not DataTable dt)
                return;

            int rowIndex = dgvJsonData.CurrentRow.Index;
            DataRow row = dt.Rows[rowIndex];

            // Pedir nuevos valores para cada columna
            foreach (DataColumn column in dt.Columns)
            {
                string valorActual = row[column.ColumnName]?.ToString() ?? string.Empty;
                
                string? nuevoValor = Microsoft.VisualBasic.Interaction.InputBox(
                    $"Modificar '{column.ColumnName}':",
                    "Modificar Línea",
                    valorActual);

                if (nuevoValor != null)
                {
                    row[column.ColumnName] = nuevoValor;
                }
            }

            datosModificados = true;
            dgvJsonData.Refresh();
            
            MessageBox.Show("Línea modificada correctamente. No olvide guardar los cambios.", "Éxito",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnEliminarLinea_Click(object sender, EventArgs e)
        {
            if (dgvJsonData.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una línea para eliminar.", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "¿Está seguro de que desea eliminar la línea seleccionada?",
                "Confirmar Eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (dgvJsonData.DataSource is DataTable dt)
                {
                    int rowIndex = dgvJsonData.CurrentRow.Index;
                    dt.Rows.RemoveAt(rowIndex);
                    datosModificados = true;
                    
                    MessageBox.Show("Línea eliminada correctamente. No olvide guardar los cambios.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath) || !File.Exists(currentFilePath))
            {
                MessageBox.Show("No hay un archivo cargado para guardar.", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvJsonData.DataSource is not DataTable dt)
            {
                MessageBox.Show("No hay datos para guardar.", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Convertir DataTable a lista de diccionarios
                var listaObjetos = new List<Dictionary<string, object>>();

                foreach (DataRow row in dt.Rows)
                {
                    var objeto = new Dictionary<string, object>();
                    foreach (DataColumn column in dt.Columns)
                    {
                        objeto[column.ColumnName] = row[column.ColumnName] ?? string.Empty;
                    }
                    listaObjetos.Add(objeto);
                }

                // Serializar a JSON
                string jsonString = JsonSerializer.Serialize(listaObjetos, new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                });

                // Guardar en el archivo
                File.WriteAllText(currentFilePath, jsonString);
                datosModificados = false;

                // Actualizar propiedades del archivo
                MostrarPropiedadesArchivo(currentFilePath);

                MessageBox.Show("Cambios guardados correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar el archivo: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRenombrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath) || !File.Exists(currentFilePath))
            {
                MessageBox.Show("No hay un archivo seleccionado o el archivo no existe.", "Advertencia", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string directorio = Path.GetDirectoryName(currentFilePath) ?? "";
            string nombreActual = Path.GetFileNameWithoutExtension(currentFilePath);
            string extension = Path.GetExtension(currentFilePath);

            string? nuevoNombre = Microsoft.VisualBasic.Interaction.InputBox(
                "Ingrese el nuevo nombre del archivo (sin extensión):",
                "Renombrar Archivo",
                nombreActual);

            if (!string.IsNullOrWhiteSpace(nuevoNombre))
            {
                try
                {
                    string nuevoPath = Path.Combine(directorio, nuevoNombre + extension);
                    
                    if (File.Exists(nuevoPath))
                    {
                        MessageBox.Show("Ya existe un archivo con ese nombre.", "Error", 
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    File.Move(currentFilePath, nuevoPath);
                    CargarArchivoJson(nuevoPath);

                    MessageBox.Show("Archivo renombrado correctamente.", "Éxito", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al renombrar el archivo: {ex.Message}", "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath) || !File.Exists(currentFilePath))
            {
                MessageBox.Show("No hay un archivo seleccionado o el archivo no existe.", "Advertencia", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                $"¿Está seguro de que desea eliminar el archivo?\n\n{currentFilePath}",
                "Confirmar Eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    File.Delete(currentFilePath);
                    currentFilePath = string.Empty;
                    txtRutaArchivo.Clear();
                    dgvJsonData.DataSource = null;
                    dgvProperties.DataSource = null;
                    datosModificados = false;

                    MessageBox.Show("Archivo eliminado correctamente.", "Éxito", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar el archivo: {ex.Message}", "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnCopiar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath) || !File.Exists(currentFilePath))
            {
                MessageBox.Show("No hay un archivo seleccionado o el archivo no existe.", "Advertencia", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using SaveFileDialog saveFileDialog = new()
            {
                Filter = "Archivos JSON (*.json)|*.json",
                Title = "Copiar archivo como...",
                FileName = Path.GetFileName(currentFilePath),
                DefaultExt = "json"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    File.Copy(currentFilePath, saveFileDialog.FileName, overwrite: true);
                    
                    MessageBox.Show("Archivo copiado correctamente.", "Éxito", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    DialogResult loadCopy = MessageBox.Show(
                        "¿Desea cargar el archivo copiado?",
                        "Cargar Copia",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (loadCopy == DialogResult.Yes)
                    {
                        CargarArchivoJson(saveFileDialog.FileName);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al copiar el archivo: {ex.Message}", "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnMover_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath) || !File.Exists(currentFilePath))
            {
                MessageBox.Show("No hay un archivo seleccionado o el archivo no existe.", "Advertencia", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using SaveFileDialog saveFileDialog = new()
            {
                Filter = "Archivos JSON (*.json)|*.json",
                Title = "Mover archivo a...",
                FileName = Path.GetFileName(currentFilePath),
                DefaultExt = "json"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    File.Move(currentFilePath, saveFileDialog.FileName, overwrite: true);
                    CargarArchivoJson(saveFileDialog.FileName);

                    MessageBox.Show("Archivo movido correctamente.", "Éxito", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al mover el archivo: {ex.Message}", "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private class PropiedadArchivo
        {
            public string Propiedad { get; set; } = string.Empty;
            public string Valor { get; set; } = string.Empty;
        }
    }
}
