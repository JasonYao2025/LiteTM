// Copyright (c) 2025 LiteTM. All rights reserved.
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// Author: JasonYao <yaozhikui@sina.com>

using Common;
using LiteTM.BLL;
using LiteTM.Models;
using Newtonsoft.Json;
using System.Data;
using System.Windows.Forms;

namespace LiteTM
{
    public partial class FrmTestSuiteDetail : Form
    {
        private ContextMenuStrip ctxMenu;
        DGViewHelper dtGridHelper;
        Dictionary<string, List<string>> TestPlans;

        List<int> SelectedRows = new List<int>(); //记录多选的行号        

        public FrmTestSuiteDetail(DataGridViewRow dataGridRow, string project, string testType, string build)
        {
            InitializeComponent();

            
            //用Lable做分割线
            //labelSplit.AutoSize= false;
            labelSplit.Width = 1;
            labelSplit.Height = 70;
            labelSplit.BorderStyle = BorderStyle.FixedSingle;
            labelSplit.BackColor = Color.LightGray;

            this.Icon = new Icon(System.Environment.CurrentDirectory + @"\LiteTM.ico");

            var targetTestCase = new List<QuickTestCase>();
            
            

            if (dataGridRow != null && dataGridRow.Cells.Count > 0)
            {
                tbProject.Text = dataGridRow.Cells["ProjectColumn"].Value.ToString();
                tbTestType.Text = dataGridRow.Cells["TypeColumn"].Value.ToString();

                if (TestPlanOperation.GetTestPlanFromSQLite(Program.SQLiteHelper, out TestPlans))
                {
                    combBuild.DataSource = TestPlans[tbProject.Text];
                }

                combBuild.Text = dataGridRow.Cells["BuildColumn"].Value.ToString();
             
                tbSuiteName.Text = dataGridRow.Cells["SuiteNameColumn"].Value.ToString();

                string json = JsonConvert.SerializeObject(dataGridRow.Cells["TestCasesColumn"].Value);
                List<QuickTestCase> testCases = JsonConvert.DeserializeObject<List<QuickTestCase>>(json).OrderBy(e => decimal.Parse(e.caseId)).ToList();

                FilloutDataGridView(dgvTestSuite, testCases);
            }
            else
            {
                tbProject.Text = project;
                tbTestType.Text = testType;

                if (TestPlanOperation.GetTestPlanFromSQLite(Program.SQLiteHelper, out TestPlans))
                {
                    combBuild.DataSource = TestPlans[project];
                }
                combBuild.Text = build;
                //如果没有传入数据，则创建一个空的DataGridView
                FilloutDataGridView(dgvTestSuite, targetTestCase);
            }

        }

        /// <summary>
        /// 保存Test Suite
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSaveSuite_Click(object sender, EventArgs e)
        {
            var sortedTestCases = new List<QuickTestCase>();
            if (dgvTestSuite.Rows.Count > 0)
            {
                var build = combBuild.Text.Trim();  
                var project = tbProject.Text.Trim();
                var testType = tbTestType.Text.Trim();
                var suiteName = tbSuiteName.Text.Trim();
                if (string.IsNullOrEmpty(build) || string.IsNullOrEmpty(project) || string.IsNullOrEmpty(testType) || string.IsNullOrEmpty(suiteName))
                {
                    MessageBox.Show("请填写项目，测试类型，Build信息和套件名", "提示");
                    return;
                }
                if (TestSuiteOperation.SaveTestSuiteToSQLite(Program.SQLiteHelper, dgvTestSuite, project, build, testType, suiteName, out sortedTestCases))
                {
                    //按照CaseId重新排序，如下只是string比较
                    //dgvTestSuite.Sort(dgvTestSuite.Columns["CaseIdColumn"], System.ComponentModel.ListSortDirection.Ascending); 

                    FilloutDataGridView(dgvTestSuite, sortedTestCases);

                    ToastHelper.Show("Test Suite 已成功保存到数据库", "middle", 1000);
                }
            }
            else
            {
                MessageBox.Show("没有可保存的Test Suite", "提示");
            }
        }


        /// <summary>
        /// 填充DataGridView的方法
        /// </summary>
        /// <param name="dataGridView"></param>
        /// <param name="testCases"></param>
        private void FilloutDataGridView(DataGridView dataGridView, List<QuickTestCase> testCases)
        {
            dataGridView.Rows.Clear();
            dataGridView.Columns.Clear();

            //if (testCases == null || testCases.Count == 0)
            //{
            //    MessageBox.Show("没有可用的测试用例", "提示");
            //    return;
            //}

            #region List写入datagridview
            //if (testCases.Count > 0)   //允许创建空列，所以不判断
            //{
            dataGridView.ReadOnly = false;

            // 添加复选框列
            DataGridViewCheckBoxColumn checkColumn = new DataGridViewCheckBoxColumn();
            checkColumn.HeaderText = "选择";
            checkColumn.Name = "rowSelect";
            checkColumn.DataPropertyName = "选择";
            checkColumn.ReadOnly = false;
            dataGridView.Columns.Add(checkColumn);

            dataGridView.Columns.Add("NoColumn", "序号"); // 添加列并设置标题，下同
            dataGridView.Columns.Add("ItemColumn", "测试项");
            dataGridView.Columns.Add("SubItemColumn", "测试子项");
            dataGridView.Columns.Add("StepsColumn", "测试步骤");
            dataGridView.Columns.Add("ExpectedResultColumn", "期望结果");
            dataGridView.Columns.Add("TestResultColumn", "测试结果");
            dataGridView.Columns.Add("NotesColumn", "备注");

            dataGridView.Columns.Add("CaseIdColumn", "CaseId");


            foreach (var tc in testCases)
            {
                int index = dataGridView.Rows.Add(); // 添加新行并获取其索引
                dataGridView.Rows[index].Cells["NoColumn"].Value = index + 1;
                dataGridView.Rows[index].Cells["ItemColumn"].Value = tc.item; // 用实体类给各列赋值，下同
                dataGridView.Rows[index].Cells["SubItemColumn"].Value = tc.subItem;
                dataGridView.Rows[index].Cells["StepsColumn"].Value = tc.steps;
                dataGridView.Rows[index].Cells["ExpectedResultColumn"].Value = tc.expectedResult;
                dataGridView.Rows[index].Cells["TestResultColumn"].Value = tc.testResult;
                dataGridView.Rows[index].Cells["NotesColumn"].Value = tc.notes;
                dataGridView.Rows[index].Cells["CaseIdColumn"].Value = tc.caseId;

            }

            //CaseId和TestResult不显示
            dataGridView.Columns["CaseIdColumn"].Visible = false;
            dataGridView.Columns["TestResultColumn"].Visible = false;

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
                                       "50;50;80;100;300;250;1;350;1",   //设置每列的宽度，用分号分隔
                                       "M;L;L;L;L;L;L;L"     //设置每列的对齐，用分号分隔
             );

            //要执行这一句，格式才起效;而且要加载数据以后再执行这一句
            dataGridView.AutoResizeRows();


            // 注册事件
            dataGridView.CurrentCellDirtyStateChanged += DataGridView_CurrentCellDirtyStateChanged;
            dataGridView.CellValueChanged += DataGridView_CellValueChanged;
        }
        #endregion
        //}

        public void UpdateDataGridView(DataGridView dataGridView)
        {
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
                                          "50;50;80;100;300;250;1;350;1",   //设置每列的宽度，用分号分隔
                                          "M;L;L;L;L;L;L;L"     //设置每列的对齐，用分号分隔
                );

            //要执行这一句，格式才起效;而且要加载数据以后再执行这一句
            dataGridView.AutoResizeRows();


            // 注册事件
            dataGridView.CurrentCellDirtyStateChanged += DataGridView_CurrentCellDirtyStateChanged;
            dataGridView.CellValueChanged += DataGridView_CellValueChanged;

        }

        private void DataGridView_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            //if (dataGridView.IsCurrentCellDirty)
            //{
            //    dataGridView.CommitEdit(DataGridViewDataErrorContexts.Commit);
            //}
        }

        private void DataGridView_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            // 可以在这里添加选择状态改变时的逻辑
            //ToastHelper.Show("选择状态已更改", "middle", 500);
        }



        private void btnClearSuite_Click(object sender, EventArgs e)
        {
            var build = combBuild.Text.Trim();
            var project = tbProject.Text.Trim();
            var testType = tbTestType.Text.Trim();
            if (string.IsNullOrEmpty(build) || string.IsNullOrEmpty(project) || string.IsNullOrEmpty(testType))
            {
                MessageBox.Show("请填写项目，测试类型和Build信息", "提示");
                return;
            }

            if (dgvTestSuite.Rows.Count <= 0)
            {
                ToastHelper.Show("没有可清空的测试套件", "middle", 1000);
                return;
            }

            // 询问是否真的清空
            DialogResult result = MessageBox.Show(text: "确定要清空Test Suite吗", caption: "确认", buttons: MessageBoxButtons.YesNo, icon: MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                dgvTestSuite.Rows.Clear();
                //dgvTestSuite.Columns.Clear();

                //要调用后端代码清空
                if (TestSuiteOperation.ClearTestSuite(Program.SQLiteHelper, project, testType, build))
                {
                    ToastHelper.Show("成功清空Test Suite", "middle", 1000);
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

        /// <summary>
        /// 添加用例到Test Suite
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btAddCase_Click(object sender, EventArgs e)
        {
            var build = combBuild.Text.Trim();
            var project = tbProject.Text.Trim();
            var testType = tbTestType.Text.Trim();
            if (string.IsNullOrEmpty(build) || string.IsNullOrEmpty(project) || string.IsNullOrEmpty(testType))
            {
                MessageBox.Show("请填写项目，测试类型和Build信息", "提示");
                return;
            }

            FrmTestSuiteSelectTestCase frmSelectCase = new FrmTestSuiteSelectTestCase(dgvTestSuite, project, testType, this);
            frmSelectCase.ShowDialog();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            var build = combBuild.Text.Trim();
            var project = tbProject.Text.Trim();
            var testType = tbTestType.Text.Trim();
            var suiteName = tbSuiteName.Text.Trim();
            var sortedTestCases = new List<QuickTestCase>();
            int totalRemoved = 0;
            if (string.IsNullOrEmpty(build) || string.IsNullOrEmpty(project) || string.IsNullOrEmpty(testType))
            {
                MessageBox.Show("请填写项目，测试类型和Build信息", "提示");
                return;
            }
                        

            //反向遍历以避免索引问题，如果是正序调用了Remove会导致DataGridView的长度发生变化从而跳过某些行
            for (int i = dgvTestSuite.Rows.Count - 1; i >= 0; i--)
            {
                var row = dgvTestSuite.Rows[i];
                if (row.Cells["rowSelect"].Value != null && (bool)row.Cells["rowSelect"].Value)
                {
                    dgvTestSuite.Rows.RemoveAt(i);
                    totalRemoved++;
                }
            }

            if (totalRemoved > 0)
            {
                //调用保存方法来更新数据库，否则只是DataGridView里面删除
                if (TestSuiteOperation.SaveTestSuiteToSQLite(Program.SQLiteHelper, dgvTestSuite, project, build, testType, suiteName, out sortedTestCases))
                {
                    FilloutDataGridView(dgvTestSuite, sortedTestCases);

                    ToastHelper.Show("Test Suite 已成功删除用例" + totalRemoved + "个", "middle", 1000);
                }
            }
            else
            {
                ToastHelper.Show("没有选中任何用例，请先选择要删除的用例", "middle", 1000);
                return;
            }



        }

        private void FrmTestSuiteDetail_FormClosed(object sender, FormClosedEventArgs e)
        {

            if (e.CloseReason == CloseReason.UserClosing) // 判断是否通过右上角的 X 关闭子窗口
            {
                var parentForm = Application.OpenForms["FrmTestSuiteManagement"] as FrmTestSuiteManagement; // 获取主窗口实例
                if (parentForm != null)
                {
                    parentForm.btnGetTestSuite_Click(null, null); // 调用主窗口的查询按钮事件
                }
            }
        }

        private void btnSaveAs_Click(object sender, EventArgs e)
        {
            //tbBuild.ReadOnly = false;

            var sortedTestCases = new List<QuickTestCase>();
            //if (dgvTestSuite.Rows.Count > 0)
            //{
            var build = combBuild.Text.Trim();
            var project = tbProject.Text.Trim();
            var testType = tbTestType.Text.Trim();
            var suiteName = tbSuiteName.Text.Trim();
            if (string.IsNullOrEmpty(build) || string.IsNullOrEmpty(project) || string.IsNullOrEmpty(testType) || string.IsNullOrEmpty(suiteName))
            {
                MessageBox.Show("请填写项目，测试类型，Build信息和套件名", "提示");
                return;
            }
            if (TestSuiteOperation.SaveAsTestSuiteToSQLite(Program.SQLiteHelper, dgvTestSuite, project, build, testType, suiteName, out sortedTestCases, true))
            {
                //按照CaseId重新排序，如下只是string比较
                //dgvTestSuite.Sort(dgvTestSuite.Columns["CaseIdColumn"], System.ComponentModel.ListSortDirection.Ascending); 

                FilloutDataGridView(dgvTestSuite, sortedTestCases);

                ToastHelper.Show("Test Suite 已成功保存到数据库", "middle", 1000);
            }
            
            else
            {
                ToastHelper.Show("Test Suite已存在，不能另存", "middle", 1000);
            }

        }

        private void btnDelSuite_Click(object sender, EventArgs e)
        {
            var result= MessageBox.Show("确定要删除该Test Suite吗？", "确认删除", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes) 
            {                 
                var build = combBuild.Text.Trim();
                var project = tbProject.Text.Trim();
                var testType = tbTestType.Text.Trim();
                var suiteName = tbSuiteName.Text.Trim();
                if (TestSuiteOperation.DelTestSuiteFromSQLite(Program.SQLiteHelper, project, build, testType, suiteName))
                {
                    ToastHelper.Show("Test Suite 已成功从数据库删除", "middle", 1000);
                    this.Close();
                }
            }   

        }
    }
}