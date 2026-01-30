namespace LiteTM
{
    partial class FrmTestReportSelect
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmTestReportSelect));
            dgvTestSuite = new DataGridView();
            gbTestSuite = new GroupBox();
            gbTestReport = new GroupBox();
            dgvTestReport = new DataGridView();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvTestSuite).BeginInit();
            gbTestSuite.SuspendLayout();
            gbTestReport.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTestReport).BeginInit();
            SuspendLayout();
            // 
            // dgvTestSuite
            // 
            dgvTestSuite.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            resources.ApplyResources(dgvTestSuite, "dgvTestSuite");
            dgvTestSuite.Name = "dgvTestSuite";
            dgvTestSuite.RowTemplate.Height = 23;
            dgvTestSuite.CellDoubleClick += dgvTestSuite_CellDoubleClick;
            // 
            // gbTestSuite
            // 
            gbTestSuite.Controls.Add(dgvTestSuite);
            resources.ApplyResources(gbTestSuite, "gbTestSuite");
            gbTestSuite.Name = "gbTestSuite";
            gbTestSuite.TabStop = false;
            // 
            // gbTestReport
            // 
            gbTestReport.Controls.Add(dgvTestReport);
            resources.ApplyResources(gbTestReport, "gbTestReport");
            gbTestReport.Name = "gbTestReport";
            gbTestReport.TabStop = false;
            // 
            // dgvTestReport
            // 
            dgvTestReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            resources.ApplyResources(dgvTestReport, "dgvTestReport");
            dgvTestReport.Name = "dgvTestReport";
            dgvTestReport.RowTemplate.Height = 23;
            dgvTestReport.CellContentClick += dgvTestSuite_CellContentClick;
            dgvTestReport.CellDoubleClick += dgvTestReport_CellDoubleClick;
            dgvTestReport.CellFormatting += dgvTestReport_CellFormatting;
            // 
            // label1
            // 
            resources.ApplyResources(label1, "label1");
            label1.Name = "label1";
            // 
            // FrmTestReportSelect
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label1);
            Controls.Add(gbTestSuite);
            Controls.Add(gbTestReport);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmTestReportSelect";
            ((System.ComponentModel.ISupportInitialize)dgvTestSuite).EndInit();
            gbTestSuite.ResumeLayout(false);
            gbTestReport.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTestReport).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion
        private System.Windows.Forms.DataGridView dgvTestSuite;
        private GroupBox gbTestSuite;
        private GroupBox gbTestReport;
        private DataGridView dgvTestReport;
        private Label label2;
        private TextBox tbBuild;
        private Label label1;
    }
}