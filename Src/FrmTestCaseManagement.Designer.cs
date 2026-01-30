namespace LiteTM
{
    partial class FrmTestCaseManagement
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmTestCaseManagement));
            combProduct = new ComboBox();
            labelProduct = new Label();
            btnGetTestCase = new Button();
            btnImportExcel = new Button();
            btnExportToExcel = new Button();
            dgvTestCase = new DataGridView();
            combModule = new ComboBox();
            labelModule = new Label();
            btnSave = new Button();
            groupBox1 = new GroupBox();
            btnReset = new Button();
            tbNote = new TextBox();
            combSearchType = new ComboBox();
            label1 = new Label();
            groupBox2 = new GroupBox();
            combProject = new ComboBox();
            btnDownloadTemplate = new Button();
            combImportType = new ComboBox();
            label2 = new Label();
            label3 = new Label();
            groupBox3 = new GroupBox();
            btnCopyRow = new Button();
            btnRemove = new Button();
            btnRefresh = new Button();
            btnInsertAfter = new Button();
            btnInsertBefore = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvTestCase).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // combProduct
            // 
            combProduct.DropDownStyle = ComboBoxStyle.DropDownList;
            resources.ApplyResources(combProduct, "combProduct");
            combProduct.FormattingEnabled = true;
            combProduct.Name = "combProduct";
            combProduct.SelectedIndexChanged += combProduct_SelectedIndexChanged;
            // 
            // labelProduct
            // 
            resources.ApplyResources(labelProduct, "labelProduct");
            labelProduct.Name = "labelProduct";
            // 
            // btnGetTestCase
            // 
            resources.ApplyResources(btnGetTestCase, "btnGetTestCase");
            btnGetTestCase.Name = "btnGetTestCase";
            btnGetTestCase.UseVisualStyleBackColor = true;
            btnGetTestCase.Click += btnGetTestCase_Click;
            // 
            // btnImportExcel
            // 
            resources.ApplyResources(btnImportExcel, "btnImportExcel");
            btnImportExcel.Name = "btnImportExcel";
            btnImportExcel.UseVisualStyleBackColor = true;
            btnImportExcel.Click += btnImportExcel_Click;
            // 
            // btnExportToExcel
            // 
            resources.ApplyResources(btnExportToExcel, "btnExportToExcel");
            btnExportToExcel.Name = "btnExportToExcel";
            btnExportToExcel.UseVisualStyleBackColor = true;
            btnExportToExcel.Click += btnExportToExcel_Click;
            // 
            // dgvTestCase
            // 
            dgvTestCase.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            resources.ApplyResources(dgvTestCase, "dgvTestCase");
            dgvTestCase.Name = "dgvTestCase";
            dgvTestCase.RowTemplate.Height = 23;
            dgvTestCase.CellClick += dgvTestCase_CellClick;
            dgvTestCase.CellContentClick += dgvTestCase_CellContentClick;
            dgvTestCase.CellDoubleClick += dgvTestCase_CellDoubleClick;
            dgvTestCase.CellFormatting += dgvTestCase_CellFormatting;
            dgvTestCase.DragDrop += dgvTestCase_DragDrop;
            dgvTestCase.DragOver += dgvTestCase_DragOver;
            dgvTestCase.MouseDown += dgvTestCase_MouseDown;
            dgvTestCase.MouseMove += dgvTestCase_MouseMove;
            // 
            // combModule
            // 
            combModule.DropDownStyle = ComboBoxStyle.DropDownList;
            resources.ApplyResources(combModule, "combModule");
            combModule.FormattingEnabled = true;
            combModule.Name = "combModule";
            combModule.SelectedIndexChanged += combModule_SelectedIndexChanged;
            // 
            // labelModule
            // 
            resources.ApplyResources(labelModule, "labelModule");
            labelModule.Name = "labelModule";
            // 
            // btnSave
            // 
            resources.ApplyResources(btnSave, "btnSave");
            btnSave.Name = "btnSave";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnReset);
            groupBox1.Controls.Add(tbNote);
            groupBox1.Controls.Add(combProduct);
            groupBox1.Controls.Add(combSearchType);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(combModule);
            groupBox1.Controls.Add(btnGetTestCase);
            groupBox1.Controls.Add(labelModule);
            groupBox1.Controls.Add(labelProduct);
            resources.ApplyResources(groupBox1, "groupBox1");
            groupBox1.Name = "groupBox1";
            groupBox1.TabStop = false;
            // 
            // btnReset
            // 
            resources.ApplyResources(btnReset, "btnReset");
            btnReset.Name = "btnReset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // tbNote
            // 
            resources.ApplyResources(tbNote, "tbNote");
            tbNote.Name = "tbNote";
            // 
            // combSearchType
            // 
            combSearchType.DropDownStyle = ComboBoxStyle.DropDownList;
            resources.ApplyResources(combSearchType, "combSearchType");
            combSearchType.FormattingEnabled = true;
            combSearchType.Name = "combSearchType";
            combSearchType.SelectedIndexChanged += combSearchType_SelectedIndexChanged;
            // 
            // label1
            // 
            resources.ApplyResources(label1, "label1");
            label1.Name = "label1";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(combProject);
            groupBox2.Controls.Add(btnDownloadTemplate);
            groupBox2.Controls.Add(combImportType);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(btnImportExcel);
            resources.ApplyResources(groupBox2, "groupBox2");
            groupBox2.Name = "groupBox2";
            groupBox2.TabStop = false;
            // 
            // combProject
            // 
            combProject.DropDownStyle = ComboBoxStyle.DropDownList;
            resources.ApplyResources(combProject, "combProject");
            combProject.FormattingEnabled = true;
            combProject.Name = "combProject";
            combProject.SelectedIndexChanged += combProject_SelectedIndexChanged;
            // 
            // btnDownloadTemplate
            // 
            resources.ApplyResources(btnDownloadTemplate, "btnDownloadTemplate");
            btnDownloadTemplate.Name = "btnDownloadTemplate";
            btnDownloadTemplate.UseVisualStyleBackColor = true;
            btnDownloadTemplate.Click += btnDownloadTemplate_Click;
            // 
            // combImportType
            // 
            combImportType.DropDownStyle = ComboBoxStyle.DropDownList;
            resources.ApplyResources(combImportType, "combImportType");
            combImportType.FormattingEnabled = true;
            combImportType.Name = "combImportType";
            combImportType.SelectedIndexChanged += combImportType_SelectedIndexChanged;
            // 
            // label2
            // 
            resources.ApplyResources(label2, "label2");
            label2.Name = "label2";
            // 
            // label3
            // 
            resources.ApplyResources(label3, "label3");
            label3.Name = "label3";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(btnCopyRow);
            groupBox3.Controls.Add(btnRemove);
            groupBox3.Controls.Add(btnRefresh);
            groupBox3.Controls.Add(dgvTestCase);
            groupBox3.Controls.Add(btnInsertAfter);
            groupBox3.Controls.Add(btnInsertBefore);
            groupBox3.Controls.Add(btnSave);
            groupBox3.Controls.Add(btnExportToExcel);
            resources.ApplyResources(groupBox3, "groupBox3");
            groupBox3.Name = "groupBox3";
            groupBox3.TabStop = false;
            // 
            // btnCopyRow
            // 
            resources.ApplyResources(btnCopyRow, "btnCopyRow");
            btnCopyRow.Name = "btnCopyRow";
            btnCopyRow.UseVisualStyleBackColor = true;
            btnCopyRow.Click += btnCopyRow_Click;
            // 
            // btnRemove
            // 
            resources.ApplyResources(btnRemove, "btnRemove");
            btnRemove.Name = "btnRemove";
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += btnRemove_Click;
            // 
            // btnRefresh
            // 
            resources.ApplyResources(btnRefresh, "btnRefresh");
            btnRefresh.Name = "btnRefresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnInsertAfter
            // 
            resources.ApplyResources(btnInsertAfter, "btnInsertAfter");
            btnInsertAfter.Name = "btnInsertAfter";
            btnInsertAfter.UseVisualStyleBackColor = true;
            btnInsertAfter.Click += btnInsertAfter_Click;
            // 
            // btnInsertBefore
            // 
            resources.ApplyResources(btnInsertBefore, "btnInsertBefore");
            btnInsertBefore.Name = "btnInsertBefore";
            btnInsertBefore.UseVisualStyleBackColor = true;
            btnInsertBefore.Click += btnInsertBefore_Click;
            // 
            // FrmTestCaseManagement
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(groupBox1);
            Controls.Add(groupBox2);
            Controls.Add(groupBox3);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmTestCaseManagement";
            ((System.ComponentModel.ISupportInitialize)dgvTestCase).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ComboBox combProduct;
        private System.Windows.Forms.Label labelProduct;
        public System.Windows.Forms.Button btnGetTestCase;
        private System.Windows.Forms.Button btnImportExcel;
        private System.Windows.Forms.Button btnExportToExcel;
        private System.Windows.Forms.DataGridView dgvTestCase;
        private ComboBox combModule;
        private Label labelModule;
        private Button btnSave;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private TextBox tbNote;
        private ComboBox combSearchType;
        private Label label1;
        private Label label2;
        private ComboBox combImportType;
        private Label label3;
        private GroupBox groupBox3;
        private Button btnInsertAfter;
        private Button btnInsertBefore;
        private Button btnRefresh;
        private Button btnDownloadTemplate;
        private Button btnRemove;
        private ComboBox combProject;
        public Button btnReset;
        private Button btnCopyRow;
    }
}