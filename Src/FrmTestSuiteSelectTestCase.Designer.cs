namespace LiteTM
{
    partial class FrmTestSuiteSelectTestCase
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmTestSuiteSelectTestCase));
            labelProduct = new Label();
            btnGetTestCase = new Button();
            dgvTestCase = new DataGridView();
            combModule = new ComboBox();
            labelModule = new Label();
            groupBox1 = new GroupBox();
            tbTestType = new TextBox();
            tbProject = new TextBox();
            label1 = new Label();
            btnAddToSuite = new Button();
            btnAddAllToSuite = new Button();
            groupBox3 = new GroupBox();
            label3 = new Label();
            tbNotes = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvTestCase).BeginInit();
            groupBox1.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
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
            // dgvTestCase
            // 
            dgvTestCase.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            resources.ApplyResources(dgvTestCase, "dgvTestCase");
            dgvTestCase.Name = "dgvTestCase";
            dgvTestCase.RowTemplate.Height = 23;
            dgvTestCase.CellContentClick += dgvTestCase_CellContentClick;
            dgvTestCase.CellDoubleClick += dgvTestCase_CellDoubleClick;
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
            // groupBox1
            // 
            groupBox1.Controls.Add(tbNotes);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(tbTestType);
            groupBox1.Controls.Add(tbProject);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(combModule);
            groupBox1.Controls.Add(btnGetTestCase);
            groupBox1.Controls.Add(labelModule);
            groupBox1.Controls.Add(labelProduct);
            resources.ApplyResources(groupBox1, "groupBox1");
            groupBox1.Name = "groupBox1";
            groupBox1.TabStop = false;
            // 
            // tbTestType
            // 
            resources.ApplyResources(tbTestType, "tbTestType");
            tbTestType.Name = "tbTestType";
            tbTestType.ReadOnly = true;
            // 
            // tbProject
            // 
            resources.ApplyResources(tbProject, "tbProject");
            tbProject.Name = "tbProject";
            tbProject.ReadOnly = true;
            // 
            // label1
            // 
            resources.ApplyResources(label1, "label1");
            label1.Name = "label1";
            // 
            // btnAddToSuite
            // 
            resources.ApplyResources(btnAddToSuite, "btnAddToSuite");
            btnAddToSuite.Name = "btnAddToSuite";
            btnAddToSuite.UseVisualStyleBackColor = true;
            btnAddToSuite.Click += btnAddToSuite_Click;
            // 
            // btnAddAllToSuite
            // 
            resources.ApplyResources(btnAddAllToSuite, "btnAddAllToSuite");
            btnAddAllToSuite.Name = "btnAddAllToSuite";
            btnAddAllToSuite.UseVisualStyleBackColor = true;
            btnAddAllToSuite.Click += btnAddAllToSuite_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(btnAddAllToSuite);
            groupBox3.Controls.Add(dgvTestCase);
            groupBox3.Controls.Add(btnAddToSuite);
            resources.ApplyResources(groupBox3, "groupBox3");
            groupBox3.Name = "groupBox3";
            groupBox3.TabStop = false;
            // 
            // label3
            // 
            resources.ApplyResources(label3, "label3");
            label3.Name = "label3";
            // 
            // tbNotes
            // 
            resources.ApplyResources(tbNotes, "tbNotes");
            tbNotes.Name = "tbNotes";
            // 
            // FrmTestSuiteSelectTestCase
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(groupBox1);
            Controls.Add(groupBox3);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmTestSuiteSelectTestCase";
            ((System.ComponentModel.ISupportInitialize)dgvTestCase).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox3.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label labelProduct;
        private System.Windows.Forms.Button btnGetTestCase;
        private System.Windows.Forms.DataGridView dgvTestCase;
        private ComboBox combModule;
        private Label labelModule;
        private GroupBox groupBox1;
        private Label label1;
        private GroupBox groupBox3;
        private Button btnAddToSuite;
        private Button btnAddAllToSuite;
        private Label label2;
        private TextBox tbBuild;
        private TextBox tbTestType;
        private TextBox tbProject;
        private TextBox tbNotes;
        private Label label3;
    }
}