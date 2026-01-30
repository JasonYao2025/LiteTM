// Copyright (c) 2025 LiteTM. All rights reserved.
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// Author: JasonYao <yaozhikui@sina.com>

using Common;
using LiteTM.BLL;
using LiteTM.Models;
using Newtonsoft.Json;
using NPOI.SS.Formula;
using NPOI.SS.UserModel;
using System.DirectoryServices.ActiveDirectory;

namespace LiteTM
{
    public partial class FrmTestReport : Form
    {
        Dictionary<string, List<string>> Devices;
        Dictionary<string, string> Sites;
        Dictionary<string, List<string>> TestPlans;
        List<TestReport<QuickTestResult>> testReports;

        public static string TestType;
        public static string Project;
        public static string Build;
        private string Device;
        private string Site;


        public static TestEnvironment TestEnv;
        public FrmTestReport()
        {
            InitializeComponent();
            this.Icon = new Icon(System.Environment.CurrentDirectory + @"\LiteTM.ico");

            TestEnv = new TestEnvironment();

            if (TestConfigOperation.GetDeviceConfigFromSQLite(Program.SQLiteHelper, out Devices))
            {
                combDevice.DataSource = new BindingSource(Devices, null);
                combDevice.SelectedIndex = -1;
                combDevice.DisplayMember = "Key";
            }
            if (TestConfigOperation.GetSiteFromSQLite(Program.SQLiteHelper, out Sites))
            {
                combSite.DataSource = new BindingSource(Sites, null);
                combSite.SelectedIndex = -1;
                combSite.DisplayMember = "Key";
            }

            if (TestPlanOperation.GetTestPlanFromSQLite(Program.SQLiteHelper, out TestPlans))
            {
                combProject.DataSource = new BindingSource(TestPlans, null);
                combProject.SelectedIndex = -1;
                combProject.DisplayMember = "Key";
            }

            combBuild.SelectedIndex = -1;
            FilloutCombTestType(-1);

        }

        //Export test report to Excel File
        private void btnExportToExcel_Click(object sender, EventArgs e)
        {
            SaveTestEnvironment(false);

            if (string.IsNullOrEmpty(TestEnv.siteName))
            {
                MessageBox.Show("请先保存测试环境参数", "提示");
                return;
            }

            if (dgvTestReport.Rows.Count <= 0 || string.IsNullOrEmpty(TestEnv.siteName)) { return; }

            string sheetName = "", excelFileName = "";
            if (combTestType.Text.Contains("Web"))
            {
                sheetName = TestEnv.siteName + "_" + TestEnv.siteVersion;
                excelFileName = "VIA_CWorkX_Connect_Quick_Test_For_Web_" + TestEnv.siteName + "_" + TestEnv.siteVersion + "_" + DateTime.Now.ToString("yyyyMMdd"); ;
            }
            else if (combTestType.Text.Contains("Device"))
            {
                sheetName = TestEnv.device + "_" + TestEnv.deviceFW;
                excelFileName = "VIA_CWorkX_Connect_Quick_Test_For_Device_" + TestEnv.device + "_" + TestEnv.deviceFW + "_" + DateTime.Now.ToString("yyyyMMdd");
            }
            else { }

            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "Excel文件 (*.xlsx)|*.xlsx|Excel文件 (*.xls)|*.xls";
            saveDialog.Title = "导出Excel文件";
            saveDialog.FileName = excelFileName;

            ExcelHelper excelHelper = new ExcelHelper();

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {

                //ToastHelper.Show("测试报告导出开始，请耐心等待...", "middle", 1000);

                // 导出测试结果 sheet 并自动合并
                int[] mergeColumns = { 1, 2 }; // 合并列，提供列编号数组即可
                if (excelHelper.ExportToExcelWithMerge(dgvTestReport, saveDialog.FileName, mergeColumns, sheetName))
                {
                    try
                    {

                        string srcPath = System.Environment.CurrentDirectory + @"\docs\Template_For_Device_Quick_Test.xlsx";
                        string dstPath = saveDialog.FileName;

                        // 打开目标工作簿
                        using (var dstWb = NPOIHelper.OpenWorkbook(dstPath))
                        {
                            // 打开源工作簿（只读）
                            using (var srcWb = NPOIHelper.OpenWorkbook(srcPath))
                            {
                                if (srcWb.NumberOfSheets <= 0)
                                {
                                    MessageBox.Show("源文件中没有可用的Sheet", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    return;
                                }

                                var srcSheet = srcWb.GetSheetAt(0); // 默认复制第一个 sheet
                                string copySheetName = srcSheet.SheetName;
                                // 确保目标名称唯一
                                string newName = copySheetName;
                                //int idx = 1;
                                while (dstWb.GetSheet(newName) != null)
                                {
                                    //newName = copySheetName + "_" + idx;
                                    //idx++;
                                    dstWb.RemoveSheetAt(dstWb.GetSheetIndex(newName)); // 直接删除同名sheet，避免重复
                                }

                                // 复制 sheet 内容到目标工作簿
                                NPOIHelper.CopySheet(srcSheet, dstWb, newName);


                                // 保存目标工作簿（覆盖原文件）
                                NPOIHelper.SaveWorkbook(dstWb, dstPath);

                                var sw = string.Format("OS: {0}; Browser：Edge", Environment.OSVersion);

                                var hw = string.Format("Device:" + TestEnv.device + "; Mode: " + TestEnv.deviceMode + "; FW: " + TestEnv.deviceFW);

                                var website = string.Format("WebSite: " + TestEnv.siteName + "; SiteVersion:" + TestEnv.siteVersion + ";\r\nWechat Miniprogram: " + TestEnv.wechatVersion + ";  APP: " + TestEnv.appVersion);

                                //更新TestEnv内容到sheet为Introduction中
                                NPOIHelper.UpdateExcel(dstPath, "Introduction", new string[] { sw, hw, website }, 1, 7); // 从第2列，第8行开始更新

                            }
                        }

                        MessageBox.Show("导出测试报告完成，路径是： " + saveDialog.FileName, "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("导出测试报告发生错误：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void combDevice_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (combDevice.SelectedIndex == -1) return;

            var selectedItem = combDevice.SelectedItem;
            //var key = combDevice;
            Device = ((System.Collections.Generic.KeyValuePair<string, System.Collections.Generic.List<string>>)selectedItem).Key;
            combMode.DataSource = Devices[Device];
        }

        private void combProject_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (combProject.SelectedIndex == -1) return;

            var selectedItem = combProject.SelectedItem;
            //var key = combDevice;
            Project = ((System.Collections.Generic.KeyValuePair<string, System.Collections.Generic.List<string>>)selectedItem).Key;
            combBuild.DataSource = TestPlans[Project];
        }

        private void btnSaveToDB_Click(object sender, EventArgs e)
        {
            SaveTestEnvironment(false);
            if (string.IsNullOrEmpty(Project) || string.IsNullOrEmpty(Build) || string.IsNullOrEmpty(TestType) || string.IsNullOrEmpty(TestEnv.siteName))
            {
                MessageBox.Show("请确保测试类型，产品名,测试版本和测试环境都有值", "提醒");
                return;
            }

            string jsonTestEnv = JsonConvert.SerializeObject(TestEnv);

            //一个报告就是一条记录：没有记录就插入一条；有记录就更新
            if (TestReportOperation.SaveQuickTestReportItemToSQLite(Program.SQLiteHelper, Project, Build, TestType, jsonTestEnv, dgvTestReport))
            {
                ToastHelper.ShowSuccess("保存成功");
            }
        }

        public void saveTestReportToDB()
        {
            btnSaveToDB_Click(null, null);
        }

        public void FilloutDataGridView(DataGridView dataGridView, List<QuickTestResult> testResult)
        {
            dataGridView.Columns.Clear();
            dataGridView.Rows.Clear();

            #region List写入datagridview

            dataGridView.Columns.Add("NoColumn", "序号"); // 添加列并设置标题，下同
            dataGridView.Columns.Add("ItemColumn", "测试项");
            dataGridView.Columns.Add("SubItemColumn", "测试子项");
            dataGridView.Columns.Add("StepsColumn", "测试步骤");
            dataGridView.Columns.Add("ExpectedResultColumn", "期望结果");
            dataGridView.Columns.Add("TestResultColumn", "测试结果");
            dataGridView.Columns.Add("NotesColumn", "备注");

            dataGridView.Columns.Add("CaseIdColumn", "CaseId");
            //dataGridView.Columns.Add("IdColumn", "Id");

            if (testResult != null && testResult.Count > 0)
            {
                foreach (var tc in testResult)
                {
                    int index = dataGridView.Rows.Add(); // 添加新行并获取其索引
                    dataGridView.Rows[index].Cells["NoColumn"].Value = index.ToString();
                    dataGridView.Rows[index].Cells["ItemColumn"].Value = tc.item; // 用实体类给各列赋值，下同
                    dataGridView.Rows[index].Cells["SubItemColumn"].Value = tc.subItem;
                    dataGridView.Rows[index].Cells["StepsColumn"].Value = tc.steps;
                    dataGridView.Rows[index].Cells["ExpectedResultColumn"].Value = tc.expectedResult;
                    dataGridView.Rows[index].Cells["TestResultColumn"].Value = tc.testResult;
                    dataGridView.Rows[index].Cells["NotesColumn"].Value = tc.notes;
                    dataGridView.Rows[index].Cells["CaseIdColumn"].Value = tc.caseId;
                    //dataGridView.Rows[index].Cells["IdColumn"].Value = tc.id;
                }

                dataGridView.Columns["CaseIdColumn"].Visible = false;  //Id列不显示
                //dataGridView.Columns["IdColumn"].Visible = true;  //Id列不显示             
            }

            var dtGridHelper = new DGViewHelper(dataGridView, Color.FromArgb(250, 250, 250),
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
                                        "50;100;100;300;200;80;200",   //设置每列的宽度，用分号分隔
                                        "M;L;L;L;L;M;L"     //设置每列的对齐，用分号分隔
                 );

            //要执行这一句，格式才起效;而且要加载数据以后再执行这一句
            dataGridView.AutoResizeRows();

            #endregion
        }

        private void combBuild_SelectedIndexChanged(object sender, EventArgs e)
        {

            Build = combBuild.SelectedValue as string;

        }

        private void combSite_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (combSite.SelectedIndex == -1) return;

            var selectedItem = combSite.SelectedItem;
            //var key = combDevice;
            Site = ((System.Collections.Generic.KeyValuePair<string, string>)selectedItem).Key;
        }

        private void combTestType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (combTestType.SelectedIndex == -1) return;

            var selectedItem = combTestType.SelectedItem;
            //var key = combDevice;
            TestType = ((System.Collections.Generic.KeyValuePair<string, string>)selectedItem).Key;
        }

        public void FilloutTestEnvironment(TestEnvironment testEnv)
        {
            if (string.IsNullOrEmpty(testEnv.siteName)) return;

            //combSite.SelectedIndex = combSite.Items.IndexOf(testEnv.siteName);
            combSite.Text = testEnv.siteName;
            tbSiteVersion.Text = testEnv.siteVersion;
            combDevice.Text = testEnv.device;
            combMode.Text = testEnv.deviceMode;
            tbFirmware.Text = testEnv.deviceFW;
            tbWechat.Text = testEnv.wechatVersion;
            tbApp.Text = testEnv.appVersion;

        }

        public void ResetTestEnvironment()
        {
            combSite.SelectedIndex = -1;
            tbSiteVersion.Text = "";
            combDevice.SelectedIndex = -1;
            combMode.SelectedIndex = -1;
            tbFirmware.Text = "";
            tbWechat.Text = "";
            tbApp.Text = "";
        }


        private void btnGetTestReport_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(Project) || string.IsNullOrEmpty(Build) || string.IsNullOrEmpty(TestType))
            {
                MessageBox.Show("请先选择测试类型，产品名和测试版本", "提醒");
                return;
            }

            if (TestReportOperation.GetQuickTestReport(Program.SQLiteHelper, Project, Build, TestType, out testReports))
            {
                if (testReports.Count > 0)
                {
                    //有report就直接打开
                    var frmTestReportSelect = new FrmTestReportSelect(Project, Build, TestType, this);
                    frmTestReportSelect.ShowDialog();
                }
                else
                {
                    MessageBox.Show("未找到测试报告，请先设置测试环境并另存来新建测试报告", "提示");
                    return;
                }
            }

        }

        /// <summary>
        /// 填充测试类型下拉框
        /// </summary>
        /// <param name="index"></param>
        private void FilloutCombTestType(int index)
        {
            if (TestConfigOperation.GetTestTypeFromSQLite(Program.SQLiteHelper, out List<TestType> testType))
            {
                var typeDict = new Dictionary<string, string>();
                foreach (var tt in testType)
                {
                    typeDict.Add(tt.Name, tt.Name);
                }
                //先删除change事件，绑定数据后再添加change事件，否则会在绑定数据的时候就触发change事件，在事件中获取的value值出错
                combTestType.SelectedIndexChanged -= combTestType_SelectedIndexChanged;
                //var typeDict = new Dictionary<string, string> { { "WebQuickTest", "WebQuickTest" }, { "DeviceQuickTest", "DeviceQuickTest" } };
                combTestType.DataSource = new BindingSource(typeDict, null);
                combTestType.DisplayMember = "Key";
                combTestType.ValueMember = "Value";
                combTestType.SelectedIndex = index;

                combTestType.SelectedIndexChanged += combTestType_SelectedIndexChanged;
            }
        }

        private void dgvTestReport_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (string.IsNullOrEmpty(combSite.Text))
            {
                MessageBox.Show("请先输入测试环境参数", "提示");
                return;
            }
            if (e.RowIndex >= 0) // 确保点击的是有效行
            {
                // 获取选定行数据并打开编辑窗体
                DataGridViewRow selectedRow = dgvTestReport.Rows[e.RowIndex];

                if (selectedRow != null)
                {
                    var frmTestReportItem = new FrmTestReportItemQuick(dgvTestReport, e.RowIndex, this);  //传递整个DataGridView和当前点击行
                    frmTestReportItem.ShowDialog();
                }

                //如果是detail test，可以判断打开detail test report的窗体

            }
        }

        private void dgvTestReport_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvTestReport.Columns[e.ColumnIndex].Name == "TestResultColumn")
            {
                if (e.Value != null && e.Value.ToString() == "Fail")
                {

                    //e.CellStyle.BackColor = Color.Red; // 例如，当值等于"特定值"时，背景色为红色
                    e.CellStyle.ForeColor = Color.Red; // 文字颜色为红色
                }
                else if (e.Value != null && e.Value.ToString() == "Pass")
                {
                    e.CellStyle.ForeColor = Color.Green; // 文字颜色为绿色
                }
                else
                {
                    //e.CellStyle.BackColor = Color.White; // 默认背景色
                    e.CellStyle.ForeColor = Color.Black; // 默认文字颜色
                }
            }
        }


        private bool SaveTestEnvironment(bool isNewReport)
        {
            if (string.IsNullOrEmpty(Project) || string.IsNullOrEmpty(Build) || string.IsNullOrEmpty(TestType) || string.IsNullOrEmpty(combSite.Text) || string.IsNullOrEmpty(combDevice.Text))
            {
                MessageBox.Show("请先确定测试类型，产品名,测试版本和测试环境都有值", "提醒");
                return false;
            }

            TestEnv.siteName = combSite.Text;
            TestEnv.siteVersion = tbSiteVersion.Text.Trim();
            TestEnv.device = combDevice.Text;
            TestEnv.deviceFW = tbFirmware.Text.Trim();
            TestEnv.deviceMode = combMode.Text.Trim();
            TestEnv.wechatVersion = tbWechat.Text.Trim();
            TestEnv.appVersion = tbApp.Text.Trim();

            string jsonTestEnv = JsonConvert.SerializeObject(TestEnv);

            if (isNewReport)
            {
                //新建报告
                if (TestReportOperation.NewQuickTestReportToSQLite(Program.SQLiteHelper, Project, Build, TestType, jsonTestEnv))
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                if (TestReportOperation.SaveQuickTestReportToSQLiteById(Program.SQLiteHelper, Project, Build, TestType, jsonTestEnv, labelReportId.Text))
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }


        /// <summary>
        /// 保存现有测试环境参数，以便导出测试报告时使用
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSaveTestEnv_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("确定要保存当前测试环境参数吗？", "确认保存", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                if (SaveTestEnvironment(false))
                {
                    ToastHelper.ShowSuccess("保存测试环境参数成功");
                }
                else
                {
                    MessageBox.Show("保存测试环境参数失败,如果要新建报告，请点击另存按钮", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }

        /// <summary>
        /// 新建测试报告，测试报告依赖测试环境参数
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>

        private void btnNewTestEnv_Click(object sender, EventArgs e)
        {


            if (string.IsNullOrEmpty(Project) || string.IsNullOrEmpty(Build) || string.IsNullOrEmpty(TestType) || string.IsNullOrEmpty(combSite.Text) || string.IsNullOrEmpty(combDevice.Text))
            {
                MessageBox.Show("请先确定测试类型，产品名,测试版本和测试环境都有值", "提醒");
                return;
            }

            if (SaveTestEnvironment(true))
            {
                dgvTestReport.Rows.Clear();
                ToastHelper.ShowSuccess("新建测试报告成功,请点击导入测试Suite");
            }
            else
            {
                MessageBox.Show("已有report，请不要重复另存", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void btnDelReport_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("确定要删除当前测试报告吗？", "确认删除", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {

                TestEnv.siteName = combSite.Text;
                TestEnv.siteVersion = tbSiteVersion.Text.Trim();
                TestEnv.device = combDevice.Text;
                TestEnv.deviceFW = tbFirmware.Text.Trim();
                TestEnv.deviceMode = combMode.Text.Trim();
                TestEnv.wechatVersion = tbWechat.Text.Trim();
                TestEnv.appVersion = tbApp.Text.Trim();

                string jsonTestEnv = JsonConvert.SerializeObject(TestEnv);

                if (TestReportOperation.DeleteQuickTestReportFromSQLite(Program.SQLiteHelper, Project, Build, TestType, jsonTestEnv))
                {
                    dgvTestReport.Rows.Clear();
                    dgvTestReport.Columns.Clear();
                    ResetTestEnvironment();
                    ToastHelper.ShowSuccess("删除测试报告成功");
                }
                else
                {
                    MessageBox.Show("删除测试报告失败", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnImportTestSuite_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(Project) || string.IsNullOrEmpty(Build) || string.IsNullOrEmpty(TestType))
            {
                MessageBox.Show("请先选择测试类型，产品名和测试版本", "提醒");
                return;
            }

            var testSuites = new List<TestSuite<QuickTestCase>>();
            TestSuiteOperation.GetTestSuiteFromSQLite(Program.SQLiteHelper, Project, Build, TestType, out testSuites);

            if (testSuites.Count > 0)
            {
                //有test suite 就直接打开
                var frmTestReportSelect = new FrmTestReportSelect(Project, Build, TestType, this, true);
                frmTestReportSelect.ShowDialog();
            }
            else
            {
                MessageBox.Show("请先创建测试Suite", "提示");
                return;
            }

        }

        private void btnImportFromExcel_Click(object sender, EventArgs e)
        {
            string sheetName = "";

            dgvTestReport.Columns.Clear();
            dgvTestReport.Rows.Clear();
            if (string.IsNullOrEmpty(Project) || string.IsNullOrEmpty(Build) || string.IsNullOrEmpty(TestType))
            {
                MessageBox.Show("请先选择测试类型，项目名和测试版本", "提醒");
                return;
            }

            var isDr = MessageBox.Show($"请检查是否要导入【" + combProject.Text + "】项目；测试类型为【" + combTestType.Text + "】的测试报告？", "确认导入", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (isDr == DialogResult.Yes)
            {
                OpenFileDialog openFileDialog = new OpenFileDialog
                {
                    Title = "选择Excel文件",
                    Filter = "Excel文件 (*.xls;*.xlsx)|*.xls;*.xlsx",
                    FilterIndex = 0,
                    InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    Multiselect = false
                };
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string selectedFilePath = openFileDialog.FileName;

                    try
                    {
                        ExcelHelper helper = new ExcelHelper();

                        sheetName = ExcelHelper.GetSheetName(selectedFilePath, 1); // 默认获取第一个sheet名称

                        if (string.IsNullOrEmpty(sheetName))
                        {
                            MessageBox.Show("Excel文件中没有找到test report内容，请检查！", "提醒");
                            return;
                        }


                        var dt = helper.ReadExcelWithMergedCells(selectedFilePath, sheetName, true);

                        // 在现有DataTable中添加序号列到第0列                  
                        //dt.Columns.Add("序号", typeof(int)).SetOrdinal(0);        

                        var testResults = new List<QuickTestResult>();

                        // DataTable转换成List
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            var testResult = new QuickTestResult();

                            testResult.caseId = dt.Rows[i][0].ToString();
                            testResult.item = dt.Rows[i][1].ToString();
                            testResult.subItem = dt.Rows[i][2].ToString();
                            testResult.steps = dt.Rows[i][3].ToString();
                            testResult.expectedResult = dt.Rows[i][4].ToString(); ;
                            testResult.testResult = dt.Rows[i][5].ToString();
                            testResult.notes = dt.Rows[i][6].ToString();

                            testResults.Add(testResult);
                            //dt.Rows[i]["序号"] = i + 1;
                        }

                        FilloutDataGridView(dgvTestReport, testResults);


                        var dtEnv = helper.ReadExcelWithMergedCells(selectedFilePath, "Introduction", false);
                        if (dtEnv.Rows.Count >= 9)
                        {
                            //读取测试环境参数
                            var hw = dtEnv.Rows[8][1].ToString().Split(';');
                            var sw = dtEnv.Rows[9][1].ToString().Split(';');

                            TestEnv.device = hw[0].ToString().Replace("Device:", "").Trim();
                            TestEnv.deviceMode = hw[1].ToString().Replace(" Mode", "").Trim();
                            TestEnv.deviceFW = hw[2].ToString().Replace(" FW:", "").Trim();
                            TestEnv.siteName = sw[0].ToString().Replace("WebSite:", "").Trim();
                            TestEnv.siteVersion = sw[1].ToString().Replace(" SiteVersion:", "").Trim();
                            TestEnv.wechatVersion = sw[2].ToString().Replace("Wechat Miniprogram:", "").Trim();
                            TestEnv.appVersion = sw[3].ToString().Replace(" APP:", "").Trim();

                            FilloutTestEnvironment(TestEnv);

                            SaveTestEnvironment(true);
                        }
                    }
                    catch (Exception ex)
                    {
                        if (ex.Message.Contains("正由另一进程使用"))
                        {
                            MessageBox.Show("请先关闭Excel文件", "提醒");
                        }
                        else
                        {
                            MessageBox.Show("Fail to import Excel" + ex.Message, "提醒");
                        }
                    }

                }            
            }
        }
    }
}