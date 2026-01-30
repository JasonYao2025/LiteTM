namespace LiteTM
{
    partial class FrmTestProject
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmTestProject));
            labelProduct = new Label();
            dgvTestProject = new DataGridView();
            labelModule = new Label();
            gbProjectList = new GroupBox();
            tbName = new TextBox();
            rtbModule = new RichTextBox();
            label1 = new Label();
            rtbNote = new RichTextBox();
            groupBox1 = new GroupBox();
            label4 = new Label();
            labelProjectId = new Label();
            btnDel = new Button();
            tbBuild = new TextBox();
            label3 = new Label();
            btnUpdate = new Button();
            label2 = new Label();
            combStatus = new ComboBox();
            btnRefresh = new Button();
            btnNew = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvTestProject).BeginInit();
            gbProjectList.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // labelProduct
            // 
            resources.ApplyResources(labelProduct, "labelProduct");
            labelProduct.Name = "labelProduct";
            // 
            // dgvTestProject
            // 
            dgvTestProject.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            resources.ApplyResources(dgvTestProject, "dgvTestProject");
            dgvTestProject.Name = "dgvTestProject";
            dgvTestProject.RowTemplate.Height = 23;
            dgvTestProject.CellClick += dgvTestProject_CellClick;
            // 
            // labelModule
            // 
            resources.ApplyResources(labelModule, "labelModule");
            labelModule.Name = "labelModule";
            // 
            // gbProjectList
            // 
            gbProjectList.Controls.Add(dgvTestProject);
            resources.ApplyResources(gbProjectList, "gbProjectList");
            gbProjectList.Name = "gbProjectList";
            gbProjectList.TabStop = false;
            // 
            // tbName
            // 
            resources.ApplyResources(tbName, "tbName");
            tbName.Name = "tbName";
            // 
            // rtbModule
            // 
            resources.ApplyResources(rtbModule, "rtbModule");
            rtbModule.Name = "rtbModule";
            // 
            // label1
            // 
            resources.ApplyResources(label1, "label1");
            label1.Name = "label1";
            // 
            // rtbNote
            // 
            resources.ApplyResources(rtbNote, "rtbNote");
            rtbNote.Name = "rtbNote";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(labelProjectId);
            groupBox1.Controls.Add(btnDel);
            groupBox1.Controls.Add(tbBuild);
            groupBox1.Controls.Add(rtbModule);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(btnUpdate);
            groupBox1.Controls.Add(labelModule);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(combStatus);
            groupBox1.Controls.Add(btnRefresh);
            groupBox1.Controls.Add(btnNew);
            groupBox1.Controls.Add(rtbNote);
            resources.ApplyResources(groupBox1, "groupBox1");
            groupBox1.Name = "groupBox1";
            groupBox1.TabStop = false;
            // 
            // label4
            // 
            resources.ApplyResources(label4, "label4");
            label4.ForeColor = Color.IndianRed;
            label4.Name = "label4";
            // 
            // labelProjectId
            // 
            resources.ApplyResources(labelProjectId, "labelProjectId");
            labelProjectId.Name = "labelProjectId";
            // 
            // btnDel
            // 
            resources.ApplyResources(btnDel, "btnDel");
            btnDel.Name = "btnDel";
            btnDel.UseVisualStyleBackColor = true;
            btnDel.Click += btnDel_Click;
            // 
            // tbBuild
            // 
            resources.ApplyResources(tbBuild, "tbBuild");
            tbBuild.Name = "tbBuild";
            // 
            // label3
            // 
            resources.ApplyResources(label3, "label3");
            label3.Name = "label3";
            // 
            // btnUpdate
            // 
            resources.ApplyResources(btnUpdate, "btnUpdate");
            btnUpdate.Name = "btnUpdate";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // label2
            // 
            resources.ApplyResources(label2, "label2");
            label2.Name = "label2";
            // 
            // combStatus
            // 
            combStatus.FormattingEnabled = true;
            resources.ApplyResources(combStatus, "combStatus");
            combStatus.Name = "combStatus";
            combStatus.SelectedIndexChanged += combStatus_SelectedIndexChanged;
            // 
            // btnRefresh
            // 
            resources.ApplyResources(btnRefresh, "btnRefresh");
            btnRefresh.Name = "btnRefresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnNew
            // 
            resources.ApplyResources(btnNew, "btnNew");
            btnNew.Name = "btnNew";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            // 
            // FrmTestProject
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tbName);
            Controls.Add(gbProjectList);
            Controls.Add(labelProduct);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmTestProject";
            ((System.ComponentModel.ISupportInitialize)dgvTestProject).EndInit();
            gbProjectList.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label labelProduct;
        private System.Windows.Forms.DataGridView dgvTestProject;
        private Label labelModule;
        private GroupBox gbProjectList;
        private TextBox tbName;
        private RichTextBox rtbModule;
        private Label label1;
        private RichTextBox rtbNote;
        private GroupBox groupBox1;
        private Button btnRefresh;
        private Button btnNew;
        private Label label2;
        private ComboBox combStatus;
        private Button btnUpdate;
        private TextBox tbBuild;
        private Label label3;
        private Button btnDel;
        private Label labelProjectId;
        private Label label4;
    }
}