namespace LiteTM
{
    partial class FrmTestCaseInsert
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmTestCaseInsert));
            groupBox1 = new GroupBox();
            rtbRemark = new RichTextBox();
            rtbSteps = new RichTextBox();
            tbExpectResult = new TextBox();
            tbSubItem = new TextBox();
            comboModule = new ComboBox();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label1 = new Label();
            label2 = new Label();
            btnInsert = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rtbRemark);
            groupBox1.Controls.Add(rtbSteps);
            groupBox1.Controls.Add(tbExpectResult);
            groupBox1.Controls.Add(tbSubItem);
            groupBox1.Controls.Add(comboModule);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label7);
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
            // label7
            // 
            resources.ApplyResources(label7, "label7");
            label7.Name = "label7";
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
            // btnInsert
            // 
            resources.ApplyResources(btnInsert, "btnInsert");
            btnInsert.Name = "btnInsert";
            btnInsert.UseVisualStyleBackColor = true;
            btnInsert.Click += btnInsert_Click;
            // 
            // FrmTestCaseInsert
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnInsert);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmTestCaseInsert";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.GroupBox groupBox1;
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
        private Label label7;
        private Button btnInsert;
    }
}