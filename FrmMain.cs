// Copyright (c) 2025 LiteTM. All rights reserved.
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// Author: JasonYao <yaozhikui@sina.com>

using Common;
using LiteTM.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LiteTM
{
    public partial class FrmMain : Form
    {

        public FrmMain()
        {
            InitializeComponent();

            tsbTestCase.ToolTipText = "测试用例管理";
            tsbTestSuite.ToolTipText = "测试套件管理";    
            tsbTestReport.ToolTipText = "测试报告";
            tsbTestReport.Size = new Size(128, 128);
            tsbTestCase.Size = new Size(128, 128);
            tsbTestSuite.Size = new Size(128, 128);

            //绑定菜单项click事件，不要在设计器中再绑定，否则会重复绑定多次
            tsbTestReport.Click += tsmTestReport_Click;
            tsbTestCase.Click += tsbTestCase_Click;
            tsbTestSuite.Click += tsbTestSuite_Click;
        }

        private void 关于ToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FrmAbout frmAbout = new FrmAbout();
            frmAbout.ShowDialog();
        }

       

        private void QuickTestCaseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmTestCaseManagement testManagement = new FrmTestCaseManagement();
            testManagement.ShowDialog();
        }

        private void tsbTestCase_Click(object sender, EventArgs e)
        {
            FrmTestCaseManagement testManagement = new FrmTestCaseManagement();
            testManagement.ShowDialog();
        }

        private void testSuiteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmTestSuiteManagement frmTestSuite = new FrmTestSuiteManagement();
            frmTestSuite.ShowDialog();
        }

        private void tsbTestSuite_Click(object sender, EventArgs e)
        {
            FrmTestSuiteManagement frmTestSuite = new FrmTestSuiteManagement();
            frmTestSuite.ShowDialog();
        }


        private void 测试报告ToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FrmTestReport testReport = new FrmTestReport();
            testReport.ShowDialog();
        }

        private void tsmTestReport_Click(object sender, EventArgs e)
        {
            FrmTestReport testReport = new FrmTestReport();
            testReport.ShowDialog();
        }


        private void 项目列表ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmTestProject testProject = new FrmTestProject();
            testProject.ShowDialog();
        }

        private void 导入ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string dbFile = Path.Combine(Environment.CurrentDirectory, "LiteTM.db");
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "选择要导入的DB文件";
            openFileDialog.Filter = "DB文件|*.db";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    File.Copy(openFileDialog.FileName, dbFile, true);
                    ToastHelper.Show("数据库文件导入成功" + openFileDialog.FileName, "middle", 1000);
                }
                catch (Exception ex)
                {
                    ToastHelper.Show("导入的数据库文件失败", "middle", 1000);
                }
            }
        }

        private void 导出ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string dbFile = Path.Combine(Environment.CurrentDirectory, "LiteTM.db");
            if (!File.Exists(dbFile))
            {
                ToastHelper.Show("没有可导出的数据库文件", "middle", 1000);
                return;
            }


            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "选择导出位置";
            saveFileDialog.FileName = Path.GetFileName(dbFile);
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    File.Copy(dbFile, saveFileDialog.FileName, true);
                    ToastHelper.Show("数据库文件导出成功" + saveFileDialog.FileName, "middle", 1000);
                }
                catch (Exception ex)
                {
                    ToastHelper.Show("导出的数据库文件失败", "middle", 1000);
                }
            }
        }

        private void TestConfigToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmTestConfig frmTestConfig = new FrmTestConfig();
            frmTestConfig.ShowDialog();
        }      
       
    }
}
