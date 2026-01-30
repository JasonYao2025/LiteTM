namespace LiteTM
{
    partial class FrmTestSuiteDetail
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmTestSuiteDetail));
            btnSaveSuite = new Button();
            groupBox2 = new GroupBox();
            dgvTestSuite = new DataGridView();
            btAddCase = new Button();
            btnRemove = new Button();
            btnClearSuite = new Button();
            groupBox4 = new GroupBox();
            combBuild = new ComboBox();
            btnDelSuite = new Button();
            btnSaveAs = new Button();
            labelSplit = new Label();
            tbSuiteName = new TextBox();
            label3 = new Label();
            tbProject = new TextBox();
            tbTestType = new TextBox();
            label1 = new Label();
            labelModule = new Label();
            labelProduct = new Label();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTestSuite).BeginInit();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // btnSaveSuite
            // 
            resources.ApplyResources(btnSaveSuite, "btnSaveSuite");
            btnSaveSuite.Name = "btnSaveSuite";
            btnSaveSuite.UseVisualStyleBackColor = true;
            btnSaveSuite.Click += btnSaveSuite_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dgvTestSuite);
            groupBox2.Controls.Add(btAddCase);
            groupBox2.Controls.Add(btnRemove);
            groupBox2.Controls.Add(btnClearSuite);
            resources.ApplyResources(groupBox2, "groupBox2");
            groupBox2.Name = "groupBox2";
            groupBox2.TabStop = false;
            // 
            // dgvTestSuite
            // 
            dgvTestSuite.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            resources.ApplyResources(dgvTestSuite, "dgvTestSuite");
            dgvTestSuite.Name = "dgvTestSuite";
            dgvTestSuite.RowTemplate.Height = 23;
            dgvTestSuite.CellContentClick += dgvTestSuite_CellContentClick;
            // 
            // btAddCase
            // 
            resources.ApplyResources(btAddCase, "btAddCase");
            btAddCase.Name = "btAddCase";
            btAddCase.UseVisualStyleBackColor = true;
            btAddCase.Click += btAddCase_Click;
            // 
            // btnRemove
            // 
            resources.ApplyResources(btnRemove, "btnRemove");
            btnRemove.Name = "btnRemove";
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += btnRemove_Click;
            // 
            // btnClearSuite
            // 
            resources.ApplyResources(btnClearSuite, "btnClearSuite");
            btnClearSuite.Name = "btnClearSuite";
            btnClearSuite.UseVisualStyleBackColor = true;
            btnClearSuite.Click += btnClearSuite_Click;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(combBuild);
            groupBox4.Controls.Add(btnDelSuite);
            groupBox4.Controls.Add(btnSaveAs);
            groupBox4.Controls.Add(labelSplit);
            groupBox4.Controls.Add(tbSuiteName);
            groupBox4.Controls.Add(label3);
            groupBox4.Controls.Add(tbProject);
            groupBox4.Controls.Add(btnSaveSuite);
            groupBox4.Controls.Add(tbTestType);
            groupBox4.Controls.Add(label1);
            groupBox4.Controls.Add(labelModule);
            groupBox4.Controls.Add(labelProduct);
            resources.ApplyResources(groupBox4, "groupBox4");
            groupBox4.Name = "groupBox4";
            groupBox4.TabStop = false;
            // 
            // combBuild
            // 
            combBuild.DropDownStyle = ComboBoxStyle.DropDownList;
            combBuild.FormattingEnabled = true;
            resources.ApplyResources(combBuild, "combBuild");
            combBuild.Name = "combBuild";
            // 
            // btnDelSuite
            // 
            resources.ApplyResources(btnDelSuite, "btnDelSuite");
            btnDelSuite.Name = "btnDelSuite";
            btnDelSuite.UseVisualStyleBackColor = true;
            btnDelSuite.Click += btnDelSuite_Click;
            // 
            // btnSaveAs
            // 
            resources.ApplyResources(btnSaveAs, "btnSaveAs");
            btnSaveAs.Name = "btnSaveAs";
            btnSaveAs.UseVisualStyleBackColor = true;
            btnSaveAs.Click += btnSaveAs_Click;
            // 
            // labelSplit
            // 
            resources.ApplyResources(labelSplit, "labelSplit");
            labelSplit.Name = "labelSplit";
            // 
            // tbSuiteName
            // 
            resources.ApplyResources(tbSuiteName, "tbSuiteName");
            tbSuiteName.Name = "tbSuiteName";
            // 
            // label3
            // 
            resources.ApplyResources(label3, "label3");
            label3.Name = "label3";
            // 
            // tbProject
            // 
            resources.ApplyResources(tbProject, "tbProject");
            tbProject.Name = "tbProject";
            tbProject.ReadOnly = true;
            // 
            // tbTestType
            // 
            resources.ApplyResources(tbTestType, "tbTestType");
            tbTestType.Name = "tbTestType";
            tbTestType.ReadOnly = true;
            // 
            // label1
            // 
            resources.ApplyResources(label1, "label1");
            label1.Name = "label1";
            // 
            // labelModule
            // 
            resources.ApplyResources(labelModule, "labelModule");
            labelModule.Name = "labelModule";
            // 
            // labelProduct
            // 
            resources.ApplyResources(labelProduct, "labelProduct");
            labelProduct.Name = "labelProduct";
            // 
            // FrmTestSuiteDetail
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(groupBox2);
            Controls.Add(groupBox4);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmTestSuiteDetail";
            FormClosed += FrmTestSuiteDetail_FormClosed;
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTestSuite).EndInit();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ResumeLayout(false);

        }

        #endregion
        private Button btnSaveSuite;
        private GroupBox groupBox2;
        private Button btnClearSuite;
        public DataGridView dgvTestSuite;
        private Label labelSplit;     
        private GroupBox groupBox4;
        private Button btnRemove;
        private Button btAddCase;
        private Label label1;
        private Label labelModule;
        private Label labelProduct;       
        private TextBox tbProject;
        private TextBox tbTestType;
        private Label label3;
        private TextBox tbSuiteName;
        private Button btnDelSuite;
        private Button btnSaveAs;
        private ComboBox combBuild;
    }
}