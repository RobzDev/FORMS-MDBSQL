namespace FORMS_MDBSQL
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
            dtgData = new DataGridView();
            cbDataBase = new ComboBox();
            cbTables = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dtgData).BeginInit();
            SuspendLayout();
            // 
            // dtgData
            // 
            dtgData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgData.Location = new Point(221, 155);
            dtgData.Margin = new Padding(2, 2, 2, 2);
            dtgData.Name = "dtgData";
            dtgData.RowHeadersWidth = 62;
            dtgData.Size = new Size(659, 440);
            dtgData.TabIndex = 0;
            dtgData.CellValueChanged += dtgData_CellValueChanged;
            // 
            // cbDataBase
            // 
            cbDataBase.FormattingEnabled = true;
            cbDataBase.Items.AddRange(new object[] { "SQL SERVER", "MARIADB" });
            cbDataBase.Location = new Point(734, 112);
            cbDataBase.Margin = new Padding(2, 2, 2, 2);
            cbDataBase.Name = "cbDataBase";
            cbDataBase.Size = new Size(146, 28);
            cbDataBase.TabIndex = 1;
            cbDataBase.SelectedIndexChanged += cbDataBase_SelectedIndexChanged;
            // 
            // cbTables
            // 
            cbTables.FormattingEnabled = true;
            cbTables.Location = new Point(221, 112);
            cbTables.Margin = new Padding(2, 2, 2, 2);
            cbTables.Name = "cbTables";
            cbTables.Size = new Size(146, 28);
            cbTables.TabIndex = 2;
            cbTables.SelectedIndexChanged += cbTables_SelectedIndexChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1154, 651);
            Controls.Add(cbTables);
            Controls.Add(cbDataBase);
            Controls.Add(dtgData);
            Margin = new Padding(2, 2, 2, 2);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dtgData).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dtgData;
        private ComboBox cbDataBase;
        private ComboBox cbTables;
    }
}
