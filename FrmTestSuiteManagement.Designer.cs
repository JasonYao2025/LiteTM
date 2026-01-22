namespace LiteTM
{
    partial class FrmTestSuiteManagement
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmTestSuiteManagement));
            combProject = new ComboBox();
            labelProduct = new Label();
            btnGetTestSuite = new Button();
            dgvTestSuite = new DataGridView();
            groupBox1 = new GroupBox();
            combBuild = new ComboBox();
            label4 = new Label();
            btnAdd = new Button();
            combSearchType = new ComboBox();
            label1 = new Label();
            groupBox3 = new GroupBox();
            btnReset = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvTestSuite).BeginInit();
            groupBox1.SuspendLayout();
            groupBox3.SuspendLayout();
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
            // labelProduct
            // 
            resources.ApplyResources(labelProduct, "labelProduct");
            labelProduct.Name = "labelProduct";
            // 
            // btnGetTestSuite
            // 
            resources.ApplyResources(btnGetTestSuite, "btnGetTestSuite");
            btnGetTestSuite.Name = "btnGetTestSuite";
            btnGetTestSuite.UseVisualStyleBackColor = true;
            btnGetTestSuite.Click += btnGetTestSuite_Click;
            // 
            // dgvTestSuite
            // 
            dgvTestSuite.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            resources.ApplyResources(dgvTestSuite, "dgvTestSuite");
            dgvTestSuite.Name = "dgvTestSuite";
            dgvTestSuite.RowTemplate.Height = 23;
            dgvTestSuite.CellContentClick += dgvTestSuite_CellContentClick;
            dgvTestSuite.CellDoubleClick += dgvTestSuite_CellDoubleClick;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnReset);
            groupBox1.Controls.Add(combBuild);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(btnAdd);
            groupBox1.Controls.Add(combProject);
            groupBox1.Controls.Add(combSearchType);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(btnGetTestSuite);
            groupBox1.Controls.Add(labelProduct);
            resources.ApplyResources(groupBox1, "groupBox1");
            groupBox1.Name = "groupBox1";
            groupBox1.TabStop = false;
            // 
            // combBuild
            // 
            combBuild.DropDownStyle = ComboBoxStyle.DropDownList;
            resources.ApplyResources(combBuild, "combBuild");
            combBuild.FormattingEnabled = true;
            combBuild.Name = "combBuild";
            // 
            // label4
            // 
            resources.ApplyResources(label4, "label4");
            label4.Name = "label4";
            // 
            // btnAdd
            // 
            resources.ApplyResources(btnAdd, "btnAdd");
            btnAdd.Name = "btnAdd";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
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
            // groupBox3
            // 
            groupBox3.Controls.Add(dgvTestSuite);
            resources.ApplyResources(groupBox3, "groupBox3");
            groupBox3.Name = "groupBox3";
            groupBox3.TabStop = false;
            // 
            // btnReset
            // 
            resources.ApplyResources(btnReset, "btnReset");
            btnReset.Name = "btnReset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // FrmTestSuiteManagement
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(groupBox1);
            Controls.Add(groupBox3);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmTestSuiteManagement";
            ((System.ComponentModel.ISupportInitialize)dgvTestSuite).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ComboBox combProject;
        private System.Windows.Forms.Label labelProduct;
        private System.Windows.Forms.Button btnGetTestSuite;
        private System.Windows.Forms.DataGridView dgvTestSuite;
        private GroupBox groupBox1;
        private ComboBox combSearchType;
        private Label label1;
        private GroupBox groupBox3;
        private TextBox textBox1;
        private ComboBox comboBox1;
        private ComboBox comboBox2;
        private Button btnAdd;
        private Label label3;
        private Label label4;
        private ComboBox combBuild;
        private Button btnReset;
    }
}