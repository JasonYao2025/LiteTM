namespace LiteTM
{
    partial class FrmTestReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmTestReport));
            combProject = new ComboBox();
            btnSaveTestEnv = new Button();
            btnExportToExcel = new Button();
            combSite = new ComboBox();
            groupBox1 = new GroupBox();
            btnImportFromExcel = new Button();
            labelReportId = new Label();
            btnImportTestSuite = new Button();
            dgvTestReport = new DataGridView();
            btnSaveToDB = new Button();
            groupBox2 = new GroupBox();
            btnNewTestEnv = new Button();
            combMode = new ComboBox();
            tbSiteVersion = new TextBox();
            combDevice = new ComboBox();
            tbFirmware = new TextBox();
            tbApp = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            tbWechat = new TextBox();
            label2 = new Label();
            label1 = new Label();
            btnGetTestReport = new Button();
            label9 = new Label();
            combTestType = new ComboBox();
            label8 = new Label();
            combBuild = new ComboBox();
            labelProduct = new Label();
            btnDelReport = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTestReport).BeginInit();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // combProject
            // 
            combProject.DropDownStyle = ComboBoxStyle.DropDownList;
            resources.ApplyResources(combProject, "combProject");
            combProject.FormattingEnabled = true;
            combProject.Name = "combProject";
            combProject.SelectedIndexChanged += combProject_SelectedIndexChanged;
            // 
            // btnSaveTestEnv
            // 
            resources.ApplyResources(btnSaveTestEnv, "btnSaveTestEnv");
            btnSaveTestEnv.Name = "btnSaveTestEnv";
            btnSaveTestEnv.UseVisualStyleBackColor = true;
            btnSaveTestEnv.Click += btnSaveTestEnv_Click;
            // 
            // btnExportToExcel
            // 
            resources.ApplyResources(btnExportToExcel, "btnExportToExcel");
            btnExportToExcel.Name = "btnExportToExcel";
            btnExportToExcel.UseVisualStyleBackColor = true;
            btnExportToExcel.Click += btnExportToExcel_Click;
            // 
            // combSite
            // 
            combSite.DropDownStyle = ComboBoxStyle.DropDownList;
            resources.ApplyResources(combSite, "combSite");
            combSite.FormattingEnabled = true;
            combSite.Name = "combSite";
            combSite.SelectedIndexChanged += combSite_SelectedIndexChanged;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnImportFromExcel);
            groupBox1.Controls.Add(labelReportId);
            groupBox1.Controls.Add(btnImportTestSuite);
            groupBox1.Controls.Add(dgvTestReport);
            groupBox1.Controls.Add(btnSaveToDB);
            groupBox1.Controls.Add(btnExportToExcel);
            resources.ApplyResources(groupBox1, "groupBox1");
            groupBox1.Name = "groupBox1";
            groupBox1.TabStop = false;
            // 
            // btnImportFromExcel
            // 
            resources.ApplyResources(btnImportFromExcel, "btnImportFromExcel");
            btnImportFromExcel.Name = "btnImportFromExcel";
            btnImportFromExcel.UseVisualStyleBackColor = true;
            btnImportFromExcel.Click += btnImportFromExcel_Click;
            // 
            // labelReportId
            // 
            resources.ApplyResources(labelReportId, "labelReportId");
            labelReportId.Name = "labelReportId";
            // 
            // btnImportTestSuite
            // 
            resources.ApplyResources(btnImportTestSuite, "btnImportTestSuite");
            btnImportTestSuite.Name = "btnImportTestSuite";
            btnImportTestSuite.UseVisualStyleBackColor = true;
            btnImportTestSuite.Click += btnImportTestSuite_Click;
            // 
            // dgvTestReport
            // 
            dgvTestReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            resources.ApplyResources(dgvTestReport, "dgvTestReport");
            dgvTestReport.Name = "dgvTestReport";
            dgvTestReport.CellDoubleClick += dgvTestReport_CellDoubleClick;
            dgvTestReport.CellFormatting += dgvTestReport_CellFormatting;
            // 
            // btnSaveToDB
            // 
            resources.ApplyResources(btnSaveToDB, "btnSaveToDB");
            btnSaveToDB.Name = "btnSaveToDB";
            btnSaveToDB.UseVisualStyleBackColor = true;
            btnSaveToDB.Click += btnSaveToDB_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnNewTestEnv);
            groupBox2.Controls.Add(combMode);
            groupBox2.Controls.Add(tbSiteVersion);
            groupBox2.Controls.Add(combDevice);
            groupBox2.Controls.Add(tbFirmware);
            groupBox2.Controls.Add(btnSaveTestEnv);
            groupBox2.Controls.Add(tbApp);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(tbWechat);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(combSite);
            resources.ApplyResources(groupBox2, "groupBox2");
            groupBox2.Name = "groupBox2";
            groupBox2.TabStop = false;
            // 
            // btnNewTestEnv
            // 
            resources.ApplyResources(btnNewTestEnv, "btnNewTestEnv");
            btnNewTestEnv.Name = "btnNewTestEnv";
            btnNewTestEnv.UseVisualStyleBackColor = true;
            btnNewTestEnv.Click += btnNewTestEnv_Click;
            // 
            // combMode
            // 
            combMode.DropDownStyle = ComboBoxStyle.DropDownList;
            resources.ApplyResources(combMode, "combMode");
            combMode.FormattingEnabled = true;
            combMode.Name = "combMode";
            // 
            // tbSiteVersion
            // 
            resources.ApplyResources(tbSiteVersion, "tbSiteVersion");
            tbSiteVersion.Name = "tbSiteVersion";
            // 
            // combDevice
            // 
            combDevice.DropDownStyle = ComboBoxStyle.DropDownList;
            resources.ApplyResources(combDevice, "combDevice");
            combDevice.FormattingEnabled = true;
            combDevice.Name = "combDevice";
            combDevice.SelectedIndexChanged += combDevice_SelectedIndexChanged;
            // 
            // tbFirmware
            // 
            resources.ApplyResources(tbFirmware, "tbFirmware");
            tbFirmware.Name = "tbFirmware";
            // 
            // tbApp
            // 
            resources.ApplyResources(tbApp, "tbApp");
            tbApp.Name = "tbApp";
            // 
            // label7
            // 
            resources.ApplyResources(label7, "label7");
            label7.Name = "label7";
            // 
            // label6
            // 
            resources.ApplyResources(label6, "label6");
            label6.Name = "label6";
            // 
            // label5
            // 
            resources.ApplyResources(label5, "label5");
            label5.Name = "label5";
            // 
            // label4
            // 
            resources.ApplyResources(label4, "label4");
            label4.Name = "label4";
            // 
            // label3
            // 
            resources.ApplyResources(label3, "label3");
            label3.Name = "label3";
            // 
            // tbWechat
            // 
            resources.ApplyResources(tbWechat, "tbWechat");
            tbWechat.Name = "tbWechat";
            // 
            // label2
            // 
            resources.ApplyResources(label2, "label2");
            label2.Name = "label2";
            // 
            // label1
            // 
            resources.ApplyResources(label1, "label1");
            label1.Name = "label1";
            // 
            // btnGetTestReport
            // 
            resources.ApplyResources(btnGetTestReport, "btnGetTestReport");
            btnGetTestReport.Name = "btnGetTestReport";
            btnGetTestReport.UseVisualStyleBackColor = true;
            btnGetTestReport.Click += btnGetTestReport_Click;
            // 
            // label9
            // 
            resources.ApplyResources(label9, "label9");
            label9.Name = "label9";
            // 
            // combTestType
            // 
            combTestType.DropDownStyle = ComboBoxStyle.DropDownList;
            resources.ApplyResources(combTestType, "combTestType");
            combTestType.FormattingEnabled = true;
            combTestType.Name = "combTestType";
            combTestType.SelectedIndexChanged += combTestType_SelectedIndexChanged;
            // 
            // label8
            // 
            resources.ApplyResources(label8, "label8");
            label8.Name = "label8";
            // 
            // combBuild
            // 
            combBuild.DropDownStyle = ComboBoxStyle.DropDownList;
            resources.ApplyResources(combBuild, "combBuild");
            combBuild.FormattingEnabled = true;
            combBuild.Name = "combBuild";
            combBuild.SelectedIndexChanged += combBuild_SelectedIndexChanged;
            // 
            // labelProduct
            // 
            resources.ApplyResources(labelProduct, "labelProduct");
            labelProduct.Name = "labelProduct";
            // 
            // btnDelReport
            // 
            resources.ApplyResources(btnDelReport, "btnDelReport");
            btnDelReport.ForeColor = Color.Red;
            btnDelReport.Name = "btnDelReport";
            btnDelReport.UseVisualStyleBackColor = true;
            btnDelReport.Click += btnDelReport_Click;
            // 
            // FrmTestReport
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnDelReport);
            Controls.Add(btnGetTestReport);
            Controls.Add(groupBox1);
            Controls.Add(label9);
            Controls.Add(groupBox2);
            Controls.Add(combTestType);
            Controls.Add(combProject);
            Controls.Add(labelProduct);
            Controls.Add(label8);
            Controls.Add(combBuild);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmTestReport";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTestReport).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ComboBox combProject;
        private System.Windows.Forms.Button btnSaveTestEnv;
        private System.Windows.Forms.Button btnExportToExcel;
        private ComboBox combSite;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Label label1;
        private Label label4;
        private Label label3;
        private TextBox tbWechat;
        private Label label2;
        private Label label7;
        private Label label6;
        private Label label5;
        private ComboBox combDevice;
        private TextBox tbFirmware;
        private TextBox tbApp;
        private TextBox tbSiteVersion;
        private ComboBox combMode;
        private Label label8;
        private ComboBox combBuild;
        private Button btnSaveToDB;
        private Label labelProduct;
        private ComboBox combTestType;
        private Label label9;
        private Button btnGetTestReport;
        public DataGridView dgvTestReport;
        private Button btnNewTestEnv;
        private Button btnDelReport;
        private Button btnImportTestSuite;
        public Label labelReportId;
        private Button btnImportFromExcel;
    }
}