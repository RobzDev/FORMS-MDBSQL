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
            dtgData.Location = new Point(276, 194);
            dtgData.Name = "dtgData";
            dtgData.RowHeadersWidth = 62;
            dtgData.Size = new Size(824, 550);
            dtgData.TabIndex = 0;
            // 
            // cbDataBase
            // 
            cbDataBase.FormattingEnabled = true;
            cbDataBase.Items.AddRange(new object[] { "SQL SERVER", "MARIADB" });
            cbDataBase.Location = new Point(918, 140);
            cbDataBase.Name = "cbDataBase";
            cbDataBase.Size = new Size(182, 33);
            cbDataBase.TabIndex = 1;
            cbDataBase.SelectedIndexChanged += cbDataBase_SelectedIndexChanged;
            // 
            // cbTables
            // 
            cbTables.FormattingEnabled = true;
            cbTables.Location = new Point(276, 140);
            cbTables.Name = "cbTables";
            cbTables.Size = new Size(182, 33);
            cbTables.TabIndex = 2;
            cbTables.SelectedIndexChanged += cbTables_SelectedIndexChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1443, 814);
            Controls.Add(cbTables);
            Controls.Add(cbDataBase);
            Controls.Add(dtgData);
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
