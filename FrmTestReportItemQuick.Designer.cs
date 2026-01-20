namespace LiteTM
{
    partial class FrmTestReportItemQuick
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmTestReportItemQuick));
            groupBox1 = new GroupBox();
            groupBoxAR = new GroupBox();
            comboActualResult = new ComboBox();
            rtbRemark = new RichTextBox();
            rtbSteps = new RichTextBox();
            tbExpectResult = new TextBox();
            tbSubItem = new TextBox();
            comboModule = new ComboBox();
            label6 = new Label();
            label8 = new Label();
            label9 = new Label();
            label1 = new Label();
            label2 = new Label();
            btnNextCase = new Button();
            btnPreviousCase = new Button();
            btnSaveToDgv = new Button();
            gbBugInfo = new GroupBox();
            btnCpTestConfig = new Button();
            btnCpBugTitle = new Button();
            label4 = new Label();
            label3 = new Label();
            rtbTestConfig = new RichTextBox();
            tbBugTitle = new TextBox();
            labelNo = new Label();
            label7 = new Label();
            groupBox1.SuspendLayout();
            groupBoxAR.SuspendLayout();
            gbBugInfo.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(labelNo);
            groupBox1.Controls.Add(groupBoxAR);
            groupBox1.Controls.Add(rtbRemark);
            groupBox1.Controls.Add(rtbSteps);
            groupBox1.Controls.Add(tbExpectResult);
            groupBox1.Controls.Add(tbSubItem);
            groupBox1.Controls.Add(comboModule);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(label2);
            resources.ApplyResources(groupBox1, "groupBox1");
            groupBox1.Name = "groupBox1";
            groupBox1.TabStop = false;
            // 
            // groupBoxAR
            // 
            groupBoxAR.Controls.Add(comboActualResult);
            resources.ApplyResources(groupBoxAR, "groupBoxAR");
            groupBoxAR.Name = "groupBoxAR";
            groupBoxAR.TabStop = false;
            // 
            // comboActualResult
            // 
            comboActualResult.DropDownStyle = ComboBoxStyle.DropDownList;
            resources.ApplyResources(comboActualResult, "comboActualResult");
            comboActualResult.FormattingEnabled = true;
            comboActualResult.Name = "comboActualResult";            
            comboActualResult.SelectedIndexChanged += comboActualResult_SelectedIndexChanged;
            // 
            // rtbRemark
            // 
            resources.ApplyResources(rtbRemark, "rtbRemark");
            rtbRemark.Name = "rtbRemark";
            // 
            // rtbSteps
            // 
            resources.ApplyResources(rtbSteps, "rtbSteps");
            rtbSteps.Name = "rtbSteps";
            // 
            // tbExpectResult
            // 
            resources.ApplyResources(tbExpectResult, "tbExpectResult");
            tbExpectResult.Name = "tbExpectResult";
            // 
            // tbSubItem
            // 
            resources.ApplyResources(tbSubItem, "tbSubItem");
            tbSubItem.Name = "tbSubItem";
            // 
            // comboModule
            // 
            comboModule.DropDownStyle = ComboBoxStyle.DropDownList;
            resources.ApplyResources(comboModule, "comboModule");
            comboModule.FormattingEnabled = true;
            comboModule.Name = "comboModule";
            comboModule.SelectedIndexChanged += comboModule_SelectedIndexChanged;
            // 
            // label6
            // 
            resources.ApplyResources(label6, "label6");
            label6.Name = "label6";
            // 
            // label8
            // 
            resources.ApplyResources(label8, "label8");
            label8.Name = "label8";
            // 
            // label9
            // 
            resources.ApplyResources(label9, "label9");
            label9.Name = "label9";
            // 
            // label1
            // 
            resources.ApplyResources(label1, "label1");
            label1.Name = "label1";
            // 
            // label2
            // 
            resources.ApplyResources(label2, "label2");
            label2.Name = "label2";
            // 
            // btnNextCase
            // 
            resources.ApplyResources(btnNextCase, "btnNextCase");
            btnNextCase.Name = "btnNextCase";
            btnNextCase.UseVisualStyleBackColor = true;
            btnNextCase.Click += btnNextCase_Click;
            // 
            // btnPreviousCase
            // 
            resources.ApplyResources(btnPreviousCase, "btnPreviousCase");
            btnPreviousCase.Name = "btnPreviousCase";
            btnPreviousCase.UseVisualStyleBackColor = true;
            btnPreviousCase.Click += btnPreviousCase_Click;
            // 
            // btnSaveToDgv
            // 
            resources.ApplyResources(btnSaveToDgv, "btnSaveToDgv");
            btnSaveToDgv.Name = "btnSaveToDgv";
            btnSaveToDgv.UseVisualStyleBackColor = true;
            btnSaveToDgv.Click += btnSaveToDgv_Click;
            // 
            // gbBugInfo
            // 
            gbBugInfo.Controls.Add(btnCpTestConfig);
            gbBugInfo.Controls.Add(btnCpBugTitle);
            gbBugInfo.Controls.Add(label4);
            gbBugInfo.Controls.Add(label3);
            gbBugInfo.Controls.Add(rtbTestConfig);
            gbBugInfo.Controls.Add(tbBugTitle);
            resources.ApplyResources(gbBugInfo, "gbBugInfo");
            gbBugInfo.Name = "gbBugInfo";
            gbBugInfo.TabStop = false;
            // 
            // btnCpTestConfig
            // 
            resources.ApplyResources(btnCpTestConfig, "btnCpTestConfig");
            btnCpTestConfig.Name = "btnCpTestConfig";
            btnCpTestConfig.UseVisualStyleBackColor = true;
            btnCpTestConfig.Click += btnCpTestConfig_Click;
            // 
            // btnCpBugTitle
            // 
            resources.ApplyResources(btnCpBugTitle, "btnCpBugTitle");
            btnCpBugTitle.Name = "btnCpBugTitle";
            btnCpBugTitle.UseVisualStyleBackColor = true;
            btnCpBugTitle.Click += btnCpBugTitle_Click;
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
            // rtbTestConfig
            // 
            resources.ApplyResources(rtbTestConfig, "rtbTestConfig");
            rtbTestConfig.Name = "rtbTestConfig";
            // 
            // tbBugTitle
            // 
            resources.ApplyResources(tbBugTitle, "tbBugTitle");
            tbBugTitle.Name = "tbBugTitle";
            // 
            // labelNo
            // 
            resources.ApplyResources(labelNo, "labelNo");
            labelNo.Name = "labelNo";
            // 
            // label7
            // 
            resources.ApplyResources(label7, "label7");
            label7.Name = "label7";
            // 
            // FrmTestReportItemQuick
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(gbBugInfo);
            Controls.Add(btnSaveToDgv);
            Controls.Add(btnNextCase);
            Controls.Add(btnPreviousCase);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmTestReportItemQuick";
            FormClosing += FrmTestReportItemQuick_FormClosing;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBoxAR.ResumeLayout(false);
            gbBugInfo.ResumeLayout(false);
            gbBugInfo.PerformLayout();
            ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnPreviousCase;
        private System.Windows.Forms.Button btnNextCase;
        private System.Windows.Forms.ComboBox comboActualResult;
        private System.Windows.Forms.TextBox tbExpectResult;
        private System.Windows.Forms.TextBox tbSubItem;
        private System.Windows.Forms.ComboBox comboModule;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RichTextBox rtbSteps;
        private System.Windows.Forms.RichTextBox rtbRemark;
        private System.Windows.Forms.Button btnSaveToDgv;
        private GroupBox gbBugInfo;
        private RichTextBox rtbTestConfig;
        private TextBox tbBugTitle;
        private Label label4;
        private Label label3;
        private Button btnCpTestConfig;
        private Button btnCpBugTitle;
        private GroupBox groupBoxAR;
        private Label label7;
        private Label labelNo;
    }
}