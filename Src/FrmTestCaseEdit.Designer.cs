namespace LiteTM
{
    partial class FrmTestCaseEdit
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmTestCaseEdit));
            groupBox1 = new GroupBox();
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
            groupBox2 = new GroupBox();
            label3 = new Label();
            lableNo = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lableNo);
            groupBox1.Controls.Add(label3);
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
            // groupBox2
            // 
            groupBox2.Controls.Add(btnSaveToDgv);
            groupBox2.Controls.Add(btnPreviousCase);
            groupBox2.Controls.Add(btnNextCase);
            resources.ApplyResources(groupBox2, "groupBox2");
            groupBox2.Name = "groupBox2";
            groupBox2.TabStop = false;
            // 
            // label3
            // 
            resources.ApplyResources(label3, "label3");
            label3.Name = "label3";
            // 
            // lableNo
            // 
            resources.ApplyResources(lableNo, "lableNo");
            lableNo.Name = "lableNo";
            // 
            // FrmTestCaseEdit
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(groupBox1);
            Controls.Add(groupBox2);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmTestCaseEdit";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnPreviousCase;
        private System.Windows.Forms.Button btnNextCase;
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
        private GroupBox groupBox2;
        private Label lableNo;
        private Label label3;
    }
}