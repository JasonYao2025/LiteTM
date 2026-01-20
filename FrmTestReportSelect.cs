// Copyright (c) 2025 LiteTM. All rights reserved.
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// Author: JasonYao <yaozhikui@sina.com>

using Common;
using LiteTM.BLL;
using LiteTM.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NPOI.POIFS.Properties;
using NPOI.SS.Formula.Functions;
using NPOI.XSSF.Streaming.Values;
using System;
using System.Collections.Generic;
using System.Data;
using System.DirectoryServices.ActiveDirectory;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Resources;

using System.Windows.Forms;
using static System.ComponentModel.Design.ObjectSelectorEditor;


namespace LiteTM
{
    public partial class FrmTestReportSelect : Form
    {
        private ContextMenuStrip ctxMenu;
        DGViewHelper dtGridHelper;
        List<TestSuite<QuickTestCase>> testSuites;
        List<TestReport<QuickTestResult>> testReports;
        //int SelectedRowNumber = -1;  //记录当前选中行的行号
        FrmTestReport parentWindow;

        // 列权重（对应以前的宽度字符串），用于 AutoSizeColumnsMode.Fill
        private readonly float[] suiteColumnWeights = new float[] { 50f, 50f, 100f, 100f, 450f, 100f, 350f, 5f, 5f };
        private readonly float[] reportColumnWeights = new float[] { 50f, 50f, 80f, 80f, 200f, 100f, 350f, 100f, 150f };

        public FrmTestReportSelect(string project, string build, string testType, FrmTestReport parent, bool isNew = false)
        {
            InitializeComponent();
            this.Icon = new Icon(System.Environment.CurrentDirectory + @"\LiteTM.ico");

            this.parentWindow = parent;

            // 设置窗体最小尺寸，允许更大（最大根据屏幕或手动放大）
            this.Size = new Size(1300, 500);


            if (string.IsNullOrEmpty(project) || string.IsNullOrEmpty(build) || string.IsNullOrEmpty(testType))
            {
                MessageBox.Show("请先选择测试类型，产品名和测试版本", "提醒");
                return;
            }

            if (isNew)
            {
                gbTestReport.Visible = false;
                gbTestSuite.Visible = true;

                gbTestSuite.Location = new Point(12, 99);
                dgvTestSuite.Dock = DockStyle.Fill;
                dgvTestSuite.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
                dgvTestSuite.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                label1.Text = "请双击选择Test Suite添加测试项目";

                if (TestSuiteOperation.GetTestSuiteFromSQLite(Program.SQLiteHelper, project, build, testType, out testSuites))
                {
                    FilloutDataGridView(dgvTestSuite, testSuites);
                }
            }
            else
            {
                gbTestReport.Visible = true;
                gbTestSuite.Visible = false;

                gbTestReport.Location = new Point(12, 99);

                dgvTestReport.Dock = DockStyle.Fill;
                dgvTestReport.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
                dgvTestReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                label1.Text = "请直接双击选择Test Report";

                if (TestReportOperation.GetQuickTestReport(Program.SQLiteHelper, project, build, testType, out testReports))
                {
                    FilloutDataGridView(dgvTestReport, testReports);
                }
            }
        }    


        private void dgvTestSuite_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // 确保点击的是有效行和CheckBox列
            if (e.RowIndex >= 0 && e.ColumnIndex == 0)  // 假设CheckBox在第一列
            {
                DataGridView dgv = (DataGridView)sender;
                DataGridViewCheckBoxCell chkBox = dgv.Rows[e.RowIndex].Cells[0] as DataGridViewCheckBoxCell;

                if (chkBox != null)
                {
                    // 获取当前的选中状态
                    bool isChecked = Convert.ToBoolean(chkBox.EditedFormattedValue);

                    // 更新行的选中状态
                    dgv.Rows[e.RowIndex].Cells[0].Value = !isChecked;  //点击checkbox状态相反

                    // 可选：根据选中状态更新行样式
                    foreach (DataGridViewRow row in dgv.Rows)
                    {
                        bool isSelected = Convert.ToBoolean(row.Cells[0].Value);
                        row.DefaultCellStyle.BackColor = isSelected ? Color.LightBlue : Color.White;
                    }
                }
            }

        }

        private void ApplyColumnWeights(DataGridView dgv, float[] weights)
        {
            if (dgv == null || weights == null) return;

            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            int colCount = dgv.Columns.Count;
            for (int i = 0; i < colCount; i++)
            {
                var col = dgv.Columns[i];
                // 设置最小宽度，保证在最小分辨率下可读
                col.MinimumWidth = 50;

                // 为重点列设更大的最小宽度
                if (col.Name.Contains("Detail") || col.Name.Contains("Result") || col.Name.Contains("Stat"))
                {
                    col.MinimumWidth = 120;
                }

                if (i < weights.Length)
                {
                    col.FillWeight = Math.Max(1f, weights[i]); // 避免 0 或负值
                }
            }
        }

        private void FilloutDataGridView(DataGridView dataGridView, List<TestSuite<QuickTestCase>> testSuite)
        {
            if (testSuite == null || testSuite.Count == 0)
            {
                MessageBox.Show("没有可用的Test Suite", "提示");
                return;
            }

            #region List写入datagridview
            if (testSuite.Count > 0)
            {
                dataGridView.ReadOnly = false;

                dataGridView.Columns.Clear();

                dataGridView.Columns.Add("NoColumn", "序号"); // 添加列并设置标题，下同
                dataGridView.Columns.Add("ProjectColumn", "项目");
                dataGridView.Columns.Add("BuildColumn", "Build");
                dataGridView.Columns.Add("TestCasesColumn", "测试用例");
                dataGridView.Columns.Add("TypeColumn", "测试类型");
                dataGridView.Columns.Add("SuiteNameColumn", "套件名");
                dataGridView.Columns.Add("DetailColumn", "详情");
                dataGridView.Columns.Add("StatColumn", "统计");                
                dataGridView.Columns.Add("SuiteIdColumn", "SuiteId");


                foreach (var tc in testSuite)
                {
                    int index = dataGridView.Rows.Add(); // 添加新行并获取其索引
                    dataGridView.Rows[index].Cells["NoColumn"].Value = index + 1;
                    dataGridView.Rows[index].Cells["ProjectColumn"].Value = tc.project; // 用实体类给各列赋值，下同
                    dataGridView.Rows[index].Cells["BuildColumn"].Value = tc.build;
                    dataGridView.Rows[index].Cells["TestCasesColumn"].Value = tc.testCases;
                    dataGridView.Rows[index].Cells["TypeColumn"].Value = tc.testType;
                    dataGridView.Rows[index].Cells["DetailColumn"].Value = tc.detail;
                    dataGridView.Rows[index].Cells["StatColumn"].Value = tc.statistics;                    
                    dataGridView.Rows[index].Cells["SuiteNameColumn"].Value = tc.suiteName;
                    dataGridView.Rows[index].Cells["SuiteIdColumn"].Value = tc.id;

                }

                //CaseId和TestResult不显示
                dataGridView.Columns["SuiteIdColumn"].Visible = false;
                dataGridView.Columns["StatColumn"].Visible = false;
                dataGridView.Columns["TestCasesColumn"].Visible = false;

                // 使用 Fill 模式并按权重分配列宽
                dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                ApplyColumnWeights(dataGridView, suiteColumnWeights);

                dtGridHelper = new DGViewHelper(dataGridView,
                                           Color.FromArgb(250, 250, 250),
                                           new Font("微软雅黑", 10),
                                           30,
                                           Color.FromArgb(159, 210, 235),
                                           Color.FromArgb(0, 0, 0),
                                           24,  //和ColumnWidth有关联（保留以兼容样式设置）
                                           new Font("微软雅黑", 9),
                                           30,
                                           Color.FromArgb(250, 250, 250),
                                           Color.FromArgb(225, 225, 225),
                                           Color.FromArgb(0, 0, 0),
                                           "50;100;100;0;200;150;200;0;0",   //设置每列的宽度（保留，实际以 FillWeight 为准）
                                           "M;M;L;L;L;L;L;L;M"     //设置每列的对齐，用分号分隔
                 );

                //要执行这一句，格式才起效;而且要加载数据以后再执行这一句
                dataGridView.AutoResizeRows();


                //// 注册事件
                //dataGridView.CurrentCellDirtyStateChanged += DataGridView_CurrentCellDirtyStateChanged;
                //dataGridView.CellValueChanged += DataGridView_CellValueChanged;
            }
            #endregion
        }

        private void FilloutDataGridView(DataGridView dataGridView, List<TestReport<QuickTestResult>> testReports)
        {
            if (testReports == null || testReports.Count == 0)
            {
                //MessageBox.Show("没有可用的Test Suite", "提示");
                return;
            }

            #region List写入datagridview
            if (testReports.Count > 0)
            {
                dataGridView.ReadOnly = false;

                dataGridView.Columns.Clear();

                dataGridView.Columns.Add("NoColumn", "序号"); // 添加列并设置标题，下同
                dataGridView.Columns.Add("ProjectColumn", "项目");
                dataGridView.Columns.Add("BuildColumn", "Build");
                dataGridView.Columns.Add("TestEnvColumn", "测试环境");
                dataGridView.Columns.Add("TypeColumn", "测试类型");
                dataGridView.Columns.Add("ResultColumn", "测试结果");  //具体到每个case的结果
                dataGridView.Columns.Add("StatusColumn", "状态");
                dataGridView.Columns.Add("StatColumn", "统计");
                //dataGridView.Columns.Add("StatColumn", "统计");

                dataGridView.Columns.Add("ReportIdColumn", "ReportId");


                foreach (var tc in testReports)
                {
                    int index = dataGridView.Rows.Add(); // 添加新行并获取其索引
                    dataGridView.Rows[index].Cells["NoColumn"].Value = index + 1;
                    dataGridView.Rows[index].Cells["ProjectColumn"].Value = tc.project; // 用实体类给各列赋值，下同
                    dataGridView.Rows[index].Cells["BuildColumn"].Value = tc.build;
                    dataGridView.Rows[index].Cells["TestEnvColumn"].Value = tc.testEnv;
                    //dataGridView.Rows[index].Cells["TestEnvColumn"].Value = TestConfigOperation.GetStringFromJson(tc.testEnv);
                    dataGridView.Rows[index].Cells["TypeColumn"].Value = tc.testType;
                    dataGridView.Rows[index].Cells["ResultColumn"].Value = tc.testResult;
                    dataGridView.Rows[index].Cells["StatusColumn"].Value = tc.testStatus;
                    dataGridView.Rows[index].Cells["StatColumn"].Value = tc.testStat;
                    //dataGridView.Rows[index].Cells["StatColumn"].Value = tc.statistics;
                    dataGridView.Rows[index].Cells["ReportIdColumn"].Value = tc.id;

                }

                //CaseId和TestResult不显示
                dataGridView.Columns["ReportIdColumn"].Visible = false;
                //dataGridView.Columns["TestEnvColumn"].Visible = false;
                dataGridView.Columns["ResultColumn"].Visible = false;

                // 使用 Fill 模式并按权重分配列宽
                dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                ApplyColumnWeights(dataGridView, reportColumnWeights);

                dtGridHelper = new DGViewHelper(dataGridView,
                                           Color.FromArgb(250, 250, 250),
                                           new Font("微软雅黑", 10),
                                           30,
                                           Color.FromArgb(159, 210, 235),
                                           Color.FromArgb(0, 0, 0),
                                           24,  //和ColumnWidth有关联
                                           new Font("微软雅黑", 9),
                                           30,
                                           Color.FromArgb(250, 250, 250),
                                           Color.FromArgb(225, 225, 225),
                                           Color.FromArgb(0, 0, 0),
                                           "50;100;50;500;150;0;0;200;0",   //设置每列的宽度，用分号分隔；注意不显示的列也占宽度的
                                           "M;M;L;L;L;L;L;M;L"     //设置每列的对齐，用分号分隔
                 );

                //要执行这一句，格式才起效;而且要加载数据以后再执行这一句
                dataGridView.AutoResizeRows();


                //// 注册事件
                //dataGridView.CurrentCellDirtyStateChanged += DataGridView_CurrentCellDirtyStateChanged;
                //dataGridView.CellValueChanged += DataGridView_CellValueChanged;
            }
            #endregion
        }

        private void dgvTestReport_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // 确保点击的是有效行
            {
                // 获取选定行数据并打开编辑窗体
                DataGridViewRow selectedRow = dgvTestReport.Rows[e.RowIndex];

                if (selectedRow != null)
                {

                    var testResults = new List<QuickTestResult>();

                    var temp = selectedRow.Cells["ResultColumn"].Value;

                    if (temp == null)
                    {
                        parentWindow.FilloutDataGridView(parentWindow.dgvTestReport, null);
                        MessageBox.Show("该Test Report没有测试结果，请先导入Suite", "提示");                        
                    }
                    else
                    {
                        testResults = JsonConvert.DeserializeObject<List<QuickTestResult>>(JsonConvert.SerializeObject(temp));

                        var sortedTestResults = testResults.OrderBy(tc => Convert.ToDouble(tc.caseId)).ToList();  //按照转换为double以后再排序

                        //parentWindow.dgvTestReport.DataSource = testResults;

                        parentWindow.FilloutDataGridView(parentWindow.dgvTestReport, sortedTestResults);
                       
                    }

                    if (string.IsNullOrEmpty(selectedRow.Cells["TestEnvColumn"].Value.ToString()) || selectedRow.Cells["TestEnvColumn"].Value.ToString() == "0")
                    {
                        parentWindow.ResetTestEnvironment();

                    }
                    else
                    {
                        var TestEnv = JsonConvert.DeserializeObject<TestEnvironment>(selectedRow.Cells["TestEnvColumn"].Value.ToString());

                        parentWindow.FilloutTestEnvironment(TestEnv);
                    }

                    var reportId = selectedRow.Cells["ReportIdColumn"].Value.ToString();
                    parentWindow.labelReportId.Text = reportId;

                    this.Close();
                }

            }
        }

        private void dgvTestSuite_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if(parentWindow.dgvTestReport.Rows.Count >0)
            {
                var result = MessageBox.Show("当前Test Report已有数据，是否确认替换为选定的Test Suite？", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result != DialogResult.Yes)
                {
                    return;
                }
            }

            if (e.RowIndex >= 0) // 确保点击的是有效行
            {
                // 获取选定行数据并打开编辑窗体
                DataGridViewRow selectedRow = dgvTestSuite.Rows[e.RowIndex];

                if (selectedRow != null)
                {

                    var testResults = new List<QuickTestResult>();

                    var temp = selectedRow.Cells["TestCasesColumn"].Value;

                    testResults = JsonConvert.DeserializeObject<List<QuickTestResult>>(JsonConvert.SerializeObject(temp));


                    parentWindow.FilloutDataGridView(parentWindow.dgvTestReport, testResults);
                                    
                    this.Close();
                }

            }
        }

        private void dgvTestReport_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 3) // 目标显示列
            {
                if (e.Value != null)
                {
                    // 自定义转换逻辑
                    e.Value = TestConfigOperation.GetStringFromJson(e.Value.ToString());  // 转换为可读string
                    e.FormattingApplied = true; // 标记已处理

                }
            }
        }
    }
}