namespace LiteTM
{
    partial class FrmMain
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMain));
            menuStrip1 = new MenuStrip();
            文件ToolStripMenuItem = new ToolStripMenuItem();
            导入ToolStripMenuItem = new ToolStripMenuItem();
            导出ToolStripMenuItem = new ToolStripMenuItem();
            TestReportToolStripMenuItem = new ToolStripMenuItem();
            测试报告ToolStripMenuItem1 = new ToolStripMenuItem();
            tsmQuickTestReport = new ToolStripMenuItem();
            测试计划ToolStripMenuItem = new ToolStripMenuItem();
            testSuiteToolStripMenuItem = new ToolStripMenuItem();
            测试用例管理ToolStripMenuItem = new ToolStripMenuItem();
            QuickTestCaseToolStripMenuItem = new ToolStripMenuItem();
            完整测试用例ToolStripMenuItem = new ToolStripMenuItem();
            测试项目ToolStripMenuItem = new ToolStripMenuItem();
            项目列表ToolStripMenuItem = new ToolStripMenuItem();
            TestConfigToolStripMenuItem = new ToolStripMenuItem();
            关于ToolStripMenuItem = new ToolStripMenuItem();
            关于ToolStripMenuItem1 = new ToolStripMenuItem();
            toolTip1 = new ToolTip(components);
            toolStrip1 = new ToolStrip();
            tsbTestReport = new ToolStripButton();
            tsbTestSuite = new ToolStripButton();
            tsbTestCase = new ToolStripButton();
            menuStrip1.SuspendLayout();
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { 文件ToolStripMenuItem, TestReportToolStripMenuItem, 测试计划ToolStripMenuItem, 测试用例管理ToolStripMenuItem, 测试项目ToolStripMenuItem, 关于ToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(7, 3, 0, 3);
            menuStrip1.Size = new Size(1575, 27);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // 文件ToolStripMenuItem
            // 
            文件ToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { 导入ToolStripMenuItem, 导出ToolStripMenuItem });
            文件ToolStripMenuItem.Name = "文件ToolStripMenuItem";
            文件ToolStripMenuItem.Size = new Size(44, 21);
            文件ToolStripMenuItem.Text = "文件";
            // 
            // 导入ToolStripMenuItem
            // 
            导入ToolStripMenuItem.Name = "导入ToolStripMenuItem";
            导入ToolStripMenuItem.Size = new Size(141, 22);
            导入ToolStripMenuItem.Text = "导入DB文件";
            导入ToolStripMenuItem.Click += 导入ToolStripMenuItem_Click;
            // 
            // 导出ToolStripMenuItem
            // 
            导出ToolStripMenuItem.Name = "导出ToolStripMenuItem";
            导出ToolStripMenuItem.Size = new Size(141, 22);
            导出ToolStripMenuItem.Text = "导出DB文件";
            导出ToolStripMenuItem.Click += 导出ToolStripMenuItem_Click;
            // 
            // TestReportToolStripMenuItem
            // 
            TestReportToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { 测试报告ToolStripMenuItem1, tsmQuickTestReport });
            TestReportToolStripMenuItem.Name = "TestReportToolStripMenuItem";
            TestReportToolStripMenuItem.Size = new Size(68, 21);
            TestReportToolStripMenuItem.Text = "测试报告";
            // 
            // 测试报告ToolStripMenuItem1
            // 
            测试报告ToolStripMenuItem1.Name = "测试报告ToolStripMenuItem1";
            测试报告ToolStripMenuItem1.Size = new Size(180, 22);
            测试报告ToolStripMenuItem1.Text = "测试报告";
            测试报告ToolStripMenuItem1.Click += 测试报告ToolStripMenuItem1_Click;
            // 
            // tsmQuickTestReport
            // 
            tsmQuickTestReport.Enabled = false;
            tsmQuickTestReport.Name = "tsmQuickTestReport";
            tsmQuickTestReport.Size = new Size(180, 22);
            tsmQuickTestReport.Text = "快速测试报告";
            tsmQuickTestReport.Visible = false;
            tsmQuickTestReport.Click += tsmTestReport_Click;
            // 
            // 测试计划ToolStripMenuItem
            // 
            测试计划ToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { testSuiteToolStripMenuItem });
            测试计划ToolStripMenuItem.Name = "测试计划ToolStripMenuItem";
            测试计划ToolStripMenuItem.Size = new Size(68, 21);
            测试计划ToolStripMenuItem.Text = "测试计划";
            // 
            // testSuiteToolStripMenuItem
            // 
            testSuiteToolStripMenuItem.Name = "testSuiteToolStripMenuItem";
            testSuiteToolStripMenuItem.Size = new Size(132, 22);
            testSuiteToolStripMenuItem.Text = "Test Suite";
            testSuiteToolStripMenuItem.Click += testSuiteToolStripMenuItem_Click;
            // 
            // 测试用例管理ToolStripMenuItem
            // 
            测试用例管理ToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { QuickTestCaseToolStripMenuItem, 完整测试用例ToolStripMenuItem });
            测试用例管理ToolStripMenuItem.Name = "测试用例管理ToolStripMenuItem";
            测试用例管理ToolStripMenuItem.Size = new Size(68, 21);
            测试用例管理ToolStripMenuItem.Text = "测试用例";
            // 
            // QuickTestCaseToolStripMenuItem
            // 
            QuickTestCaseToolStripMenuItem.Name = "QuickTestCaseToolStripMenuItem";
            QuickTestCaseToolStripMenuItem.Size = new Size(180, 22);
            QuickTestCaseToolStripMenuItem.Text = "快速测试用例";
            QuickTestCaseToolStripMenuItem.Click += QuickTestCaseToolStripMenuItem_Click;
            // 
            // 完整测试用例ToolStripMenuItem
            // 
            完整测试用例ToolStripMenuItem.Name = "完整测试用例ToolStripMenuItem";
            完整测试用例ToolStripMenuItem.Size = new Size(180, 22);
            完整测试用例ToolStripMenuItem.Text = "完整测试用例";
            完整测试用例ToolStripMenuItem.Visible = false;
            // 
            // 测试项目ToolStripMenuItem
            // 
            测试项目ToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { 项目列表ToolStripMenuItem, TestConfigToolStripMenuItem });
            测试项目ToolStripMenuItem.Name = "测试项目ToolStripMenuItem";
            测试项目ToolStripMenuItem.Size = new Size(92, 21);
            测试项目ToolStripMenuItem.Text = "测试项目设置";
            // 
            // 项目列表ToolStripMenuItem
            // 
            项目列表ToolStripMenuItem.Name = "项目列表ToolStripMenuItem";
            项目列表ToolStripMenuItem.Size = new Size(148, 22);
            项目列表ToolStripMenuItem.Text = "项目列表";
            项目列表ToolStripMenuItem.Click += 项目列表ToolStripMenuItem_Click;
            // 
            // TestConfigToolStripMenuItem
            // 
            TestConfigToolStripMenuItem.Name = "TestConfigToolStripMenuItem";
            TestConfigToolStripMenuItem.Size = new Size(148, 22);
            TestConfigToolStripMenuItem.Text = "测试环境设置";
            TestConfigToolStripMenuItem.Click += TestConfigToolStripMenuItem_Click;
            // 
            // 关于ToolStripMenuItem
            // 
            关于ToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { 关于ToolStripMenuItem1 });
            关于ToolStripMenuItem.Name = "关于ToolStripMenuItem";
            关于ToolStripMenuItem.Size = new Size(44, 21);
            关于ToolStripMenuItem.Text = "帮助";
            // 
            // 关于ToolStripMenuItem1
            // 
            关于ToolStripMenuItem1.Name = "关于ToolStripMenuItem1";
            关于ToolStripMenuItem1.Size = new Size(139, 22);
            关于ToolStripMenuItem1.Text = "关于LiteTM";
            关于ToolStripMenuItem1.Click += 关于ToolStripMenuItem1_Click;
            // 
            // toolStrip1
            // 
            toolStrip1.ImageScalingSize = new Size(32, 32);
            toolStrip1.Items.AddRange(new ToolStripItem[] { tsbTestReport, tsbTestSuite, tsbTestCase });
            toolStrip1.Location = new Point(0, 27);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(1575, 39);
            toolStrip1.TabIndex = 1;
            toolStrip1.Text = "toolStrip1";
            // 
            // tsbTestReport
            // 
            tsbTestReport.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tsbTestReport.Image = (Image)resources.GetObject("tsbTestReport.Image");
            tsbTestReport.ImageTransparentColor = Color.Magenta;
            tsbTestReport.Name = "tsbTestReport";
            tsbTestReport.Size = new Size(36, 36);
            tsbTestReport.Text = "测试报告";
            // 
            // tsbTestSuite
            // 
            tsbTestSuite.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tsbTestSuite.Image = (Image)resources.GetObject("tsbTestSuite.Image");
            tsbTestSuite.ImageTransparentColor = Color.Magenta;
            tsbTestSuite.Name = "tsbTestSuite";
            tsbTestSuite.Size = new Size(36, 36);
            tsbTestSuite.Text = "test suite";
          
            // 
            // tsbTestCase
            // 
            tsbTestCase.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tsbTestCase.Image = (Image)resources.GetObject("tsbTestCase.Image");
            tsbTestCase.ImageTransparentColor = Color.Magenta;
            tsbTestCase.Name = "tsbTestCase";
            tsbTestCase.Size = new Size(36, 36);
            tsbTestCase.Text = "Test case";
            
            // 
            // FrmMain
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1575, 894);
            Controls.Add(toolStrip1);
            Controls.Add(menuStrip1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip1;
            Margin = new Padding(4);
            Name = "FrmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "测试管理系统主窗口";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem 文件ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 导入ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 导出ToolStripMenuItem;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripMenuItem 关于ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 关于ToolStripMenuItem1;
        private ToolStripMenuItem TestReportToolStripMenuItem;
        private ToolStripMenuItem tsmQuickTestReport;
        private ToolStripMenuItem 测试用例管理ToolStripMenuItem;
        private ToolStripMenuItem QuickTestCaseToolStripMenuItem;
        private ToolStripMenuItem 测试项目ToolStripMenuItem;
        private ToolStripMenuItem 项目列表ToolStripMenuItem;
        private ToolStripButton tsbTestReport;
        private ToolStripMenuItem 完整测试用例ToolStripMenuItem;
        private ToolStripMenuItem 测试计划ToolStripMenuItem;
        private ToolStripMenuItem testSuiteToolStripMenuItem;
        private ToolStripMenuItem 测试报告ToolStripMenuItem1;
        private ToolStripMenuItem TestConfigToolStripMenuItem;
        private ToolStripButton tsbTestSuite;
        private ToolStripButton tsbTestCase;
    }
}