// Copyright (c) 2025 LiteTM. All rights reserved.
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// Author: JasonYao <yaozhikui@sina.com>

using Common;
using LiteTM.BLL;
using LiteTM.Models;


namespace LiteTM
{
    public partial class FrmTestSuiteManagement : Form
    {
        private ContextMenuStrip ctxMenu;
        DGViewHelper dtGridHelper;
        List<TestSuite<QuickTestCase>> TestSuites;
        //List<QuickTestCase> targetTestCase;
        int SelectedRowNumber = -1;  //记录当前选中行的行号
        Dictionary<string, List<string>> TestPlans;

        public FrmTestSuiteManagement()
        {
            InitializeComponent();
            this.Icon = new Icon(System.Environment.CurrentDirectory + @"\LiteTM.ico");


            FilloutCombProject(-1);  //默认为-1，即为空
            FilloutCombSearchType(-1);

        }

        /// <summary>
        /// 填充项目名下拉框
        /// </summary>
        /// <param name="index"></param>
        private void FilloutCombProject(int index)
        {

            if (TestPlanOperation.GetTestPlanFromSQLite(Program.SQLiteHelper, out TestPlans))
            {
                //先删除change事件，绑定数据后再添加change事件，否则会在绑定数据的时候就触发change事件，在事件中获取的value值出错
                combProject.SelectedIndexChanged -= combProject_SelectedIndexChanged;
                combProject.DataSource = new BindingSource(TestPlans, null);

                combProject.DisplayMember = "Key";
                //combProject.ValueMember = "Value";

                combProject.SelectedIndex = index;
                combProject.SelectedIndexChanged += combProject_SelectedIndexChanged;
            }
        }


        /// <summary>
        /// 填充搜索测试类型下拉框
        /// </summary>
        /// <param name="index"></param>
        private void FilloutCombSearchType(int index)
        {
            if (TestConfigOperation.GetTestTypeFromSQLite(Program.SQLiteHelper, out List<TestType> testType))
            {
                var typeDict = new Dictionary<string, string>();
                foreach (var tt in testType)
                {
                    typeDict.Add(tt.Name, tt.Name);
                }
                //先删除change事件，绑定数据后再添加change事件，否则会在绑定数据的时候就触发change事件，在事件中获取的value值出错
                combSearchType.SelectedIndexChanged -= combSearchType_SelectedIndexChanged;
                //var typeDict = new Dictionary<string, string> { { "WebQuickTest", "WebQuickTest" }, { "DeviceQuickTest", "DeviceQuickTest" } };
                combSearchType.DataSource = new BindingSource(typeDict, null);
                combSearchType.DisplayMember = "Key";
                combSearchType.ValueMember = "Value";
                combSearchType.SelectedIndex = index;

                combSearchType.SelectedIndexChanged += combSearchType_SelectedIndexChanged;
            }
        }

        private void combProject_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (combProject.SelectedIndex == -1) return;

            var selectedItem = combProject.SelectedItem;
            //var key = combDevice;
            var project = ((System.Collections.Generic.KeyValuePair<string, System.Collections.Generic.List<string>>)selectedItem).Key;
            combBuild.DataSource = TestPlans[project];
            combBuild.SelectedIndex = -1;
        }


        private void combSearchType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (combSearchType.SelectedIndex == -1) return;

            //var selectedItem = combSearchType.SelectedItem;
            ////var key = combDevice;
            //TestType = ((System.Collections.Generic.KeyValuePair<string, string>)selectedItem).Key;

        }

        /// <summary>
        /// 填充DataGridView的方法
        /// </summary>
        /// <param name="dataGridView"></param>
        /// <param name="testSuite"></param>

        private void FilloutDataGridView(DataGridView dataGridView, List<TestSuite<QuickTestCase>> testSuite)
        {
            dataGridView.Columns.Clear();
            dataGridView.Rows.Clear();

            if (testSuite == null || testSuite.Count == 0)
            {
                MessageBox.Show("没有可用的Test Suite", "提示");
                return;
            }

            #region List写入datagridview
            if (testSuite.Count > 0)
            {
                dataGridView.ReadOnly = false;

                // 添加复选框列
                //DataGridViewCheckBoxColumn checkColumn = new DataGridViewCheckBoxColumn();
                //checkColumn.HeaderText = "选择";
                //checkColumn.Name = "rowSelect";
                //checkColumn.DataPropertyName = "选择";
                //checkColumn.ReadOnly = false;
                //dataGridView.Columns.Add(checkColumn);

                dataGridView.Columns.Add("NoColumn", "序号"); // 添加列并设置标题，下同
                dataGridView.Columns.Add("ProjectColumn", "项目");
                dataGridView.Columns.Add("BuildColumn", "Build");
                dataGridView.Columns.Add("TestCasesColumn", "测试用例");
                dataGridView.Columns.Add("TypeColumn", "测试类型");
                dataGridView.Columns.Add("DetailColumn", "详情");
                dataGridView.Columns.Add("StatColumn", "统计");
                dataGridView.Columns.Add("suiteNameColumn","套件名"); 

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
                    dataGridView.Rows[index].Cells["SuiteIdColumn"].Value = tc.id;
                    dataGridView.Rows[index].Cells["suiteNameColumn"].Value= tc.suiteName;

                }

                //CaseId和TestResult不显示
                dataGridView.Columns["SuiteIdColumn"].Visible = false;
                dataGridView.Columns["TestCasesColumn"].Visible = false;
                dataGridView.Columns["StatColumn"].Visible = false;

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
                                           "50;100;100;0;200;0;0;200;0",   //设置每列的宽度，用分号分隔；注意不显示的列也占宽度的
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

        public void btnGetTestSuite_Click(object sender, EventArgs e)
        {
            dgvTestSuite.Columns.Clear();
            dgvTestSuite.Rows.Clear();

            //ResourceManager rm = new ResourceManager("LiteTM.FrmTestCaseManagement", Assembly.GetExecutingAssembly());
            //string text = rm.GetString("MessageBoxContent");  // 获取字符串
            //string caption = rm.GetString("MessageBoxCaption");
            //MessageBox.Show(text, caption, MessageBoxButtons.OK, MessageBoxIcon.Information);

            if (TestSuiteOperation.GetTestSuiteFromSQLite(Program.SQLiteHelper, combProject.Text, combBuild.Text, combSearchType.Text, out TestSuites))
            {
                FilloutDataGridView(dgvTestSuite, TestSuites);
            }
        }

        /// <summary>
        /// 双击编辑Test Suite
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>

        private void dgvTestSuite_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0) // 确保点击的是有效行
            {
                // 获取选定行数据并打开编辑窗体
                DataGridViewRow selectedRow = dgvTestSuite.Rows[e.RowIndex];

                if (selectedRow != null)
                {
                    var testSuiteDetail = new FrmTestSuiteDetail(selectedRow, "", "", "");

                    testSuiteDetail.ShowDialog();
                }

            }
        }
        /// <summary>
        /// 点击新增Test Suite
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnAdd_Click(object sender, EventArgs e)
        {
            //给子窗口传Project, TestType和Build
            string project = combProject.Text, testType = combSearchType.Text;
            string build = combBuild.Text.Trim();
            if (string.IsNullOrEmpty(project) || string.IsNullOrEmpty(testType) || string.IsNullOrEmpty(build))
            {
                MessageBox.Show("请先选择项目、测试类型和Build", "提示");
                return;
            }

            var testSuiteDetail = new FrmTestSuiteDetail(null, project, testType, build);

            testSuiteDetail.ShowDialog();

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

        private void btnReset_Click(object sender, EventArgs e)
        {
            combBuild.SelectedIndex = -1;
            combProject.SelectedIndex = -1;
            combSearchType.SelectedIndex = -1;
        }
    }
}