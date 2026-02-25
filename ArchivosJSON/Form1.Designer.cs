namespace ArchivosJSON
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvJsonData = new DataGridView();
            dgvProperties = new DataGridView();
            btnAbrir = new Button();
            btnCrear = new Button();
            btnRenombrar = new Button();
            btnEliminar = new Button();
            btnCopiar = new Button();
            btnMover = new Button();
            txtRutaArchivo = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            btnAgregar = new Button();
            btnModificar = new Button();
            btnEliminarLinea = new Button();
            btnGuardar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvJsonData).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvProperties).BeginInit();
            SuspendLayout();
            // 
            // dgvJsonData
            // 
            dgvJsonData.AllowUserToAddRows = false;
            dgvJsonData.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvJsonData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvJsonData.Location = new Point(12, 100);
            dgvJsonData.Name = "dgvJsonData";
            dgvJsonData.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvJsonData.Size = new Size(550, 450);
            dgvJsonData.TabIndex = 0;
            // 
            // dgvProperties
            // 
            dgvProperties.AllowUserToAddRows = false;
            dgvProperties.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            dgvProperties.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProperties.Location = new Point(580, 100);
            dgvProperties.Name = "dgvProperties";
            dgvProperties.Size = new Size(380, 450);
            dgvProperties.TabIndex = 1;
            // 
            // btnAbrir
            // 
            btnAbrir.Location = new Point(12, 556);
            btnAbrir.Name = "btnAbrir";
            btnAbrir.Size = new Size(95, 30);
            btnAbrir.TabIndex = 2;
            btnAbrir.Text = "Abrir JSON";
            btnAbrir.UseVisualStyleBackColor = true;
            btnAbrir.Click += btnAbrir_Click;
            // 
            // btnCrear
            // 
            btnCrear.Location = new Point(113, 556);
            btnCrear.Name = "btnCrear";
            btnCrear.Size = new Size(95, 30);
            btnCrear.TabIndex = 3;
            btnCrear.Text = "Crear JSON";
            btnCrear.UseVisualStyleBackColor = true;
            btnCrear.Click += btnCrear_Click;
            // 
            // btnRenombrar
            // 
            btnRenombrar.Location = new Point(214, 556);
            btnRenombrar.Name = "btnRenombrar";
            btnRenombrar.Size = new Size(95, 30);
            btnRenombrar.TabIndex = 4;
            btnRenombrar.Text = "Renombrar";
            btnRenombrar.UseVisualStyleBackColor = true;
            btnRenombrar.Click += btnRenombrar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(315, 556);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(95, 30);
            btnEliminar.TabIndex = 5;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnCopiar
            // 
            btnCopiar.Location = new Point(416, 556);
            btnCopiar.Name = "btnCopiar";
            btnCopiar.Size = new Size(95, 30);
            btnCopiar.TabIndex = 6;
            btnCopiar.Text = "Copiar";
            btnCopiar.UseVisualStyleBackColor = true;
            btnCopiar.Click += btnCopiar_Click;
            // 
            // btnMover
            // 
            btnMover.Location = new Point(517, 556);
            btnMover.Name = "btnMover";
            btnMover.Size = new Size(95, 30);
            btnMover.TabIndex = 7;
            btnMover.Text = "Mover";
            btnMover.UseVisualStyleBackColor = true;
            btnMover.Click += btnMover_Click;
            // 
            // txtRutaArchivo
            // 
            txtRutaArchivo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtRutaArchivo.Location = new Point(12, 43);
            txtRutaArchivo.Name = "txtRutaArchivo";
            txtRutaArchivo.ReadOnly = true;
            txtRutaArchivo.Size = new Size(948, 23);
            txtRutaArchivo.TabIndex = 8;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 25);
            label1.Name = "label1";
            label1.Size = new Size(103, 15);
            label1.TabIndex = 9;
            label1.Text = "Archivo Actual:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 82);
            label2.Name = "label2";
            label2.Size = new Size(102, 15);
            label2.TabIndex = 10;
            label2.Text = "Contenido JSON:";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.Location = new Point(580, 82);
            label3.Name = "label3";
            label3.Size = new Size(149, 15);
            label3.TabIndex = 11;
            label3.Text = "Propiedades del Archivo:";
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(12, 592);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(120, 30);
            btnAgregar.TabIndex = 12;
            btnAgregar.Text = "Agregar Línea";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(138, 592);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(120, 30);
            btnModificar.TabIndex = 13;
            btnModificar.Text = "Modificar Línea";
            btnModificar.UseVisualStyleBackColor = true;
            btnModificar.Click += btnModificar_Click;
            // 
            // btnEliminarLinea
            // 
            btnEliminarLinea.Location = new Point(264, 592);
            btnEliminarLinea.Name = "btnEliminarLinea";
            btnEliminarLinea.Size = new Size(120, 30);
            btnEliminarLinea.TabIndex = 14;
            btnEliminarLinea.Text = "Eliminar Línea";
            btnEliminarLinea.UseVisualStyleBackColor = true;
            btnEliminarLinea.Click += btnEliminarLinea_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.LightGreen;
            btnGuardar.Location = new Point(390, 592);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(120, 30);
            btnGuardar.TabIndex = 15;
            btnGuardar.Text = "Guardar Cambios";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(972, 634);
            Controls.Add(btnGuardar);
            Controls.Add(btnEliminarLinea);
            Controls.Add(btnModificar);
            Controls.Add(btnAgregar);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtRutaArchivo);
            Controls.Add(btnMover);
            Controls.Add(btnCopiar);
            Controls.Add(btnEliminar);
            Controls.Add(btnRenombrar);
            Controls.Add(btnCrear);
            Controls.Add(btnAbrir);
            Controls.Add(dgvProperties);
            Controls.Add(dgvJsonData);
            MinimumSize = new Size(800, 550);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestor de Archivos JSON";
            ((System.ComponentModel.ISupportInitialize)dgvJsonData).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvProperties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvJsonData;
        private DataGridView dgvProperties;
        private Button btnAbrir;
        private Button btnCrear;
        private Button btnRenombrar;
        private Button btnEliminar;
        private Button btnCopiar;
        private Button btnMover;
        private TextBox txtRutaArchivo;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button btnAgregar;
        private Button btnModificar;
        private Button btnEliminarLinea;
        private Button btnGuardar;
    }
}
