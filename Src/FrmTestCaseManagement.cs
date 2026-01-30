// Copyright (c) 2025 LiteTM. All rights reserved.
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// Author: JasonYao <yaozhikui@sina.com>

using Common;
using LiteTM.BLL;
using LiteTM.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NPOI.HPSF;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Resources;

using System.Windows.Forms;
using static NPOI.HSSF.Util.HSSFColor;


namespace LiteTM
{
    public partial class FrmTestCaseManagement : Form
    {
        int SelectedRowNumber = -1;  //0是第一行，-1表示没有选中任何行
        Dictionary<string, List<string>> TestPlans;

        private int rowIndexFromMouseDown = -1;
        private Rectangle dragBoxFromMouseDown;
        private bool isDragged = false;
        private bool isCopied = false;

        public FrmTestCaseManagement()
        {
            InitializeComponent();

            // DataGridView设置
            this.dgvTestCase.AllowDrop = true;
            this.dgvTestCase.Dock = DockStyle.Fill;
            this.dgvTestCase.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTestCase.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvTestCase.MultiSelect = true;

            // 事件绑定, 不能重复绑定，否则会多次触发
            //this.dgvTestCase.MouseDown += new MouseEventHandler(this.dgvTestCase_MouseDown);
            //this.dgvTestCase.MouseMove += new MouseEventHandler(this.dgvTestCase_MouseMove);
            //this.dgvTestCase.DragOver += new DragEventHandler(this.dgvTestCase_DragOver);
            //this.dgvTestCase.DragDrop += new DragEventHandler(this.dgvTestCase_DragDrop);

            this.Icon = new Icon(System.Environment.CurrentDirectory + @"\LiteTM.ico");

            this.labelModule.Location = new Point(this.labelProduct.Location.X, this.labelProduct.Location.Y + 43);


            //dgvTestCase.Dock=DockStyle.Fill;
            dgvTestCase.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;  //随着窗口自动变化

            FilloutCombProduct(0);
            FilloutCombImportType(-1);  

            Dictionary<string, string> vehicles = new Dictionary<string, string>();
            Dictionary<string, string> devices = new Dictionary<string, string>();


        }

        /// <summary>
        /// 填充产品下拉框
        /// </summary>
        /// <param name="index"></param>
        private void FilloutCombProduct(int index)
        {

            if (TestPlanOperation.GetTestPlanFromSQLite(Program.SQLiteHelper, out TestPlans))
            {
                //先删除change事件，绑定数据后再添加change事件，否则会在绑定数据的时候就触发change事件，在事件中获取的value值出错
                combProduct.SelectedIndexChanged -= combProduct_SelectedIndexChanged;
                var plans = new Dictionary<string, string>();

                foreach (var tp in TestPlans)
                {
                    plans.Add(tp.Key, tp.Key);
                }
                //var typeDict = new Dictionary<string, string> { { "Serverful", "Serverful" }, { "DeviceQuickTest", "DeviceQuickTest" } };

                combProduct.DataSource = new BindingSource(plans, null);
                combProduct.DisplayMember = "Key";
                combProduct.ValueMember = "Value";

                combProduct.SelectedIndex = index;
                combProduct.SelectedIndexChanged += combProduct_SelectedIndexChanged;



                //导入project也填充
                combProject.SelectedIndexChanged -= combProject_SelectedIndexChanged;

                combProject.DataSource = new BindingSource(plans, null);
                combProject.DisplayMember = "Key";
                combProject.ValueMember = "Value";

                combProject.SelectedIndex = index;
                combProject.SelectedIndexChanged += combProject_SelectedIndexChanged;
            }
        }

        /// <summary>
        /// 填充导入测试类型下拉框
        /// </summary>
        /// <param name="index"></param>
        private void FilloutCombImportType(int index)
        {
            var testType = new List<TestType>();
            if (TestConfigOperation.GetTestTypeFromSQLite(Program.SQLiteHelper, out testType))
            {
                //先删除change事件，绑定数据后再添加change事件，否则会在绑定数据的时候就触发change事件，在事件中获取的value值出错
                combImportType.SelectedIndexChanged -= combImportType_SelectedIndexChanged;
                //var typeDict = new Dictionary<string, string> { { "WebQuickTest", "WebQuickTest" }, { "DeviceQuickTest", "DeviceQuickTest" } };
                var typeDict = new Dictionary<string, string>();
                foreach (var type in testType)
                {
                    typeDict.Add(type.Name, type.Name);
                }
                combImportType.DataSource = new BindingSource(typeDict, null);
                combImportType.DisplayMember = "Key";
                combImportType.ValueMember = "Value";

                combImportType.SelectedIndex = index;
                combImportType.SelectedIndexChanged += combImportType_SelectedIndexChanged;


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


        private void FilloutCombModule(int index)
        {
            var cleanDictionary = new Dictionary<string, string>();
            if (TestCaseOperation.GetTestModuleFromSQLite(Program.SQLiteHelper, combProduct.Text, combSearchType.Text, out cleanDictionary))
            {
                if (cleanDictionary != null && cleanDictionary.Count > 0)
                {
                    combModule.Enabled = true;

                    //先删除change事件，绑定数据后再添加change事件，否则会在绑定数据的时候就触发change事件，在事件中获取的value值出错
                    combModule.SelectedIndexChanged -= combModule_SelectedIndexChanged;
                    var moduleDict = cleanDictionary;
                    combModule.DataSource = new BindingSource(moduleDict, null);
                    combModule.DisplayMember = "Key";

                    combModule.ValueMember = "Value";

                    combModule.SelectedIndex = index;
                    combModule.SelectedIndexChanged += combModule_SelectedIndexChanged;
                }
            }
            else
            {
                combModule.Enabled = false;
            }


        }


        private void btnImportExcel_Click(object sender, EventArgs e)
        {
            dgvTestCase.Columns.Clear();
            dgvTestCase.Rows.Clear();

            if (string.IsNullOrEmpty(combProject.Text) || string.IsNullOrEmpty(combImportType.Text))
            {
                MessageBox.Show("请先选择项目和测试类型", "提示");
                return;
            }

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
                    var dt = helper.ReadExcelWithMergedCells(selectedFilePath, "Quick_Test", true);

                    // 在现有DataTable中添加序号列到第0列                  
                    //dt.Columns.Add("序号", typeof(int)).SetOrdinal(0);

                    var quickTestCases = new List<QuickTestCase>();

                    // DataTable转换成List
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        var testCase = new QuickTestCase();

                        testCase.caseId = i.ToString();
                        testCase.item = dt.Rows[i][1].ToString();
                        testCase.subItem = dt.Rows[i][2].ToString();
                        testCase.steps = dt.Rows[i][3].ToString();
                        testCase.expectedResult = dt.Rows[i][4].ToString(); ;
                        testCase.testResult = "";
                        testCase.notes = dt.Rows[i][6].ToString();
                        quickTestCases.Add(testCase);
                        //dt.Rows[i]["序号"] = i + 1;
                    }

                    var isDr = MessageBox.Show($"请检查是否要导入【" + combProject.Text + "】项目；测试类型为【" + combImportType.Text + "】的case？", "确认导入", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (isDr == DialogResult.Yes)
                    {
                        var totalNumber = TestCaseOperation.GetQuickTestCaseNumberFromSQLite(Program.SQLiteHelper, combProject.Text, combImportType.Text);
                        if (totalNumber > 0)
                        {
                            var dr = MessageBox.Show($"现有的Case将会被全部 \n是否覆盖？", "确认覆盖", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                            if (dr == DialogResult.No)
                            {
                                // 取消整个操作
                                MessageBox.Show("已取消操作", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return;
                            }
                            else
                            {
                                combProduct.Text = combProject.Text; //导入的时候默认选中project
                                combSearchType.Text = combImportType.Text; //导入的时候默认选中importType

                                TestCaseOperation.ImportQuickTestCaseToSQLite(Program.SQLiteHelper, quickTestCases, combProduct.Text, combSearchType.Text);

                                FilloutDataGridView(dgvTestCase, quickTestCases);
                            }
                        }
                        else
                        {
                            combProduct.Text = combProject.Text; //导入的时候默认选中project
                            combSearchType.Text = combImportType.Text; //导入的时候默认选中importType

                            TestCaseOperation.ImportQuickTestCaseToSQLite(Program.SQLiteHelper, quickTestCases, combProduct.Text, combSearchType.Text);

                            FilloutDataGridView(dgvTestCase, quickTestCases);
                        }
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

        private void dgvTestCase_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {

            if (dgvTestCase.Columns[e.ColumnIndex].Name == "Test Result")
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


        private void dgvTestCase_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // 确保点击的是有效行
            {
                // 获取选定行数据并打开编辑窗体
                DataGridViewRow selectedRow = dgvTestCase.Rows[e.RowIndex];

                if (selectedRow != null)
                {
                    FrmTestCaseEdit frmTestCase = new FrmTestCaseEdit(dgvTestCase, e.RowIndex, combProduct.Text, combSearchType.Text);  //传递整个DataGridView和当前点击行
                    frmTestCase.ShowDialog();
                }

            }
        }

        private void btnExportToExcel_Click(object sender, EventArgs e)
        {
            if (dgvTestCase.Rows.Count <= 0) { return; }

            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "Excel文件 (*.xlsx)|*.xlsx|Excel文件 (*.xls)|*.xls";
            saveDialog.Title = "导出Excel文件";
            ExcelHelper helper = new ExcelHelper();

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                int[] mergeColumns = { 1, 2 }; // 合并列，提供列编号数组即可

                dgvTestCase.Columns.Remove("rowSelect"); //导出前移除选择列
                var result = helper.ExportToExcelWithMerge(dgvTestCase, saveDialog.FileName, mergeColumns, "Test Case");
                if (result)
                {
                    ToastHelper.ShowSuccess("导出Excel成功");
                }
                else
                {
                    ToastHelper.ShowError("导出Excel失败");
                }
                btnGetTestCase.PerformClick();

            }
        }

        private void btnGetTestCase_Click(object sender, EventArgs e)
        {
            dgvTestCase.Columns.Clear();
            dgvTestCase.Rows.Clear();

            if (string.IsNullOrEmpty(combProduct.Text) || string.IsNullOrEmpty(combSearchType.Text))
            {
                MessageBox.Show("请先选择项目名称和测试类型", "提示");
                return;
            }

            var testCases = new List<QuickTestCase>();
        
            if (TestCaseOperation.GetTestCaseFromSQLite(Program.SQLiteHelper, combProduct.Text, combSearchType.Text, combModule.Text, tbNote.Text.Trim(), out testCases))
            {
                FilloutDataGridView(dgvTestCase, testCases);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var sortedTestCases = new List<QuickTestCase>();

            if (dgvTestCase.Rows.Count <= 0) { return; }

            if (isDragged||isCopied)  //拖拽或者复制粘贴操作引起的保存,有可能是多条以后才保存的
            {
                //如果是拖拽操作引起的保存，需要全部重新计算DeviceId
                TestCaseOperation.SaveQuickTestCaseToSQLite(Program.SQLiteHelper, dgvTestCase, combProduct.Text, combSearchType.Text,out sortedTestCases);
                             
            }
            else  //其实也是全部重新计算DeviceId，可以和前面的合并
            {
                if (TestCaseOperation.SaveQuickTestCaseToSQLite(Program.SQLiteHelper, dgvTestCase, combProduct.Text, combSearchType.Text, out sortedTestCases))
                {                    
                    //ToastHelper.ShowSuccess("保存数据库成功");
                }
            }

            btnGetTestCase.PerformClick();
            //FilloutDataGridView(dgvTestCase, sortedTestCases);

        }


        private void FilloutDataGridView(DataGridView dataGridView, List<QuickTestCase> testCases)
        {
            #region List写入datagridview         

            if (testCases.Count > 0)
            {
                dataGridView.ReadOnly = false;


                // 添加复选框列（使用自定义表头单元格实现“全选/取消全选”）
                DataGridViewCheckBoxColumn checkColumn = new DataGridViewCheckBoxColumn();
                checkColumn.HeaderText = "全选";
                checkColumn.Name = "rowSelect";
                //checkColumn.DataPropertyName = "选择";
                checkColumn.ReadOnly = false;
                checkColumn.Width = 60;

                dataGridView.Columns.Add(checkColumn);

                dataGridView.Columns.Add("NoColumn", "序号"); // 添加列并设置标题，下同
                dataGridView.Columns.Add("ItemColumn", "测试项");
                dataGridView.Columns.Add("SubItemColumn", "测试子项");
                dataGridView.Columns.Add("StepsColumn", "测试步骤");
                dataGridView.Columns.Add("ExpectedResultColumn", "期望结果");
                //dataGridView.Columns.Add("TestResultColumn", "测试结果");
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
                    // 初始不选中
                    dataGridView.Rows[index].Cells["rowSelect"].Value = false;
                    //dataGridView.Rows[index].Cells["TestResultColumn"].Value = tc.testResult;
                    dataGridView.Rows[index].Cells["NotesColumn"].Value = tc.notes;
                    dataGridView.Rows[index].Cells["CaseIdColumn"].Value = tc.caseId;
                }

                //CaseId和TestResult不显示
                //dataGridView.Columns["CaseIdColumn"].Visible = false; //下面设置宽度为0也可以隐藏，但是visible更彻底，不要重复

                var dtGridHelper = new DGViewHelper(dataGridView,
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
                                           "60;50;100;150;250;250;300;0",   //设置每列的宽度，用分号分隔
                                           "M;M;L;L;L;L;L;L"     //设置每列的对齐，用分号分隔
                    );

                //要执行这一句，格式才起效;而且要加载数据以后再执行这一句
                dataGridView.AutoResizeRows();
            }


            #endregion           
        }


        private void btnInsertAfter_Click(object sender, EventArgs e)
        {
            if (SelectedRowNumber == -1)
            {
                ToastHelper.ShowError("请先选择一行再进行插入操作");
                return;
            }
            else if (SelectedRowNumber < dgvTestCase.Rows.Count)   //如果是最后一行不可以后插入
            {
                var frmTestCaseInsert = new FrmTestCaseInsert(dgvTestCase, SelectedRowNumber, combProduct.Text, combSearchType.Text, "After", this);
                frmTestCaseInsert.ShowDialog();
            }
            else
            {
                return;
            }
        }

        private void btnInsertBefore_Click(object sender, EventArgs e)
        {
            if (SelectedRowNumber == 0)
            {
                ToastHelper.ShowError("已经是第一条了，不能前插入操作");
                return;
            }
            else if (SelectedRowNumber >= 1)
            {
                var frmTestCaseInsert = new FrmTestCaseInsert(dgvTestCase, SelectedRowNumber, combProduct.Text, combSearchType.Text, "Before", this);
                frmTestCaseInsert.ShowDialog();
            }
            else
            {
                ToastHelper.ShowError("请先选择一行再进行插入操作");
                return;
            }

        }

        private void dgvTestCase_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // 确保点击的是有效行
            {
                // 获取选定行数据并打开编辑窗体
                DataGridViewRow selectedRow = dgvTestCase.Rows[e.RowIndex];

                if (selectedRow != null)
                {
                    SelectedRowNumber = e.RowIndex;
                }

            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            btnGetTestCase.PerformClick();
        }


        private void btnDownloadTemplate_Click(object sender, EventArgs e)
        {
            var filePaths = new string[]
            {
                System.Environment.CurrentDirectory + @"\docs\Template_For_Device_Quick_Test.xlsx",
                System.Environment.CurrentDirectory + @"\docs\Template_For_Web_Quick_Test.xlsx",
            };

            using (var folderDlg = new FolderBrowserDialog()
            {
                Description = "请选择保存模板的目标文件夹",
                UseDescriptionForTitle = true
            })
            {
                if (folderDlg.ShowDialog() != DialogResult.OK) return;

                string destFolder = folderDlg.SelectedPath;
                int successCount = 0;
                var failedFiles = new List<string>();

                foreach (var srcPath in filePaths)
                {
                    try
                    {
                        if (string.IsNullOrWhiteSpace(srcPath) || !File.Exists(srcPath))
                        {
                            failedFiles.Add($"{Path.GetFileName(srcPath)} (源文件不存在)");
                            continue;
                        }

                        string fileName = Path.GetFileName(srcPath);
                        string destPath = Path.Combine(destFolder, fileName);

                        // 如果目标文件已存在，询问是否覆盖（只在第一次发生覆盖冲突时询问）
                        bool overwrite = true;
                        if (File.Exists(destPath))
                        {
                            var dr = MessageBox.Show($"目标文件已存在：{fileName}\n是否覆盖？", "确认覆盖", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                            if (dr == DialogResult.Cancel)
                            {
                                // 取消整个操作
                                MessageBox.Show("已取消操作", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return;
                            }
                            overwrite = dr == DialogResult.Yes;
                            if (!overwrite)
                            {
                                failedFiles.Add($"{fileName} (已跳过)");
                                continue;
                            }
                        }

                        File.Copy(srcPath, destPath, overwrite);
                        successCount++;
                    }
                    catch (Exception ex)
                    {
                        failedFiles.Add($"{Path.GetFileName(srcPath)} ({ex.Message})");
                    }
                }

                string message = $"已完成：成功复制 {successCount} 个文件，失败或跳过 {failedFiles.Count} 个。";
                if (failedFiles.Count > 0)
                {
                    message += "\r\n请查看以下文件：\r\n" + string.Join("\r\n", failedFiles);
                }

                MessageBox.Show(message, "下载模板完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            //根据project，testType和caseId来删除
            var project = combProduct.Text;
            var testType = combSearchType.Text;
            int totalRemoved = 0;
            if (string.IsNullOrEmpty(project) || string.IsNullOrEmpty(testType))
            {
                MessageBox.Show("请填写项目，测试类型", "提示");
                return;
            }


            // 收集要删除的 caseId（避免在遍历时直接修改 Rows）
            var idsToDelete = new List<string>();
            for (int i = 0; i < dgvTestCase.Rows.Count; i++)
            {
                var row = dgvTestCase.Rows[i];
                if (row.Cells["rowSelect"].Value != null && (bool)row.Cells["rowSelect"].Value)
                {
                    var id = row.Cells["CaseIdColumn"].Value?.ToString();
                    if (!string.IsNullOrWhiteSpace(id)) idsToDelete.Add(id);
                }
            }

            if (idsToDelete.Count == 0)
            {
                MessageBox.Show("未选择任何用例", "提示");
                return;
            }

            var dr = MessageBox.Show($"要删除：{idsToDelete.Count} 条case \n是否真的删除？", "确认删除", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr != DialogResult.Yes) return;

            // 异步删除数据库，保证 UI 响应
            bool dbSuccess = false;
            try
            {
                // 假设 TestCaseOperation.DeleteTestCasesByIds(...) 返回 bool 并已实现
                dbSuccess = TestCaseOperation.DeleteTestCasesByIds(Program.SQLiteHelper, dgvTestCase, project, testType, idsToDelete);
            }
            catch (Exception ex)
            {
                MessageBox.Show("删除失败：" + ex.Message, "错误");
                return;
            }

            if (dbSuccess)
            {
                // 推荐方式：从数据库重新读取以保证 UI 与 DB 一致
                btnGetTestCase.PerformClick();
                ToastHelper.Show($"已成功删除用例 {idsToDelete.Count} 个", "middle", 1000);
            }
            else
            {
                MessageBox.Show("数据库删除失败", "提示");
            }

        }

        private void dgvTestCase_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // 确保点击的是有效行和CheckBox列
            if (e.RowIndex >= 0 && e.ColumnIndex == 0)  // CheckBox在第一列, 从第0行开始，标题是-1
            {
                DataGridView dgv = (DataGridView)sender;
                DataGridViewCheckBoxCell chkBox = dgv.Rows[e.RowIndex].Cells[0] as DataGridViewCheckBoxCell;

                if (chkBox != null)
                {
                    // 获取当前的选中状态（使用 EditedFormattedValue 更可靠）
                    bool isChecked = Convert.ToBoolean(chkBox.EditedFormattedValue);

                    // 更新行的选中状态（点击checkbox状态相反）
                    dgv.Rows[e.RowIndex].Cells[0].Value = !isChecked;

                    // 可选：根据选中状态更新行样式
                    foreach (DataGridViewRow row in dgv.Rows)
                    {
                        bool isSelected = Convert.ToBoolean(row.Cells[0].Value);
                        row.DefaultCellStyle.BackColor = isSelected ? Color.LightBlue : Color.White;
                    }
                }
            }

            else if (e.RowIndex == -1 && e.ColumnIndex == 0) // 点击了表头的复选框列 全选/反选
            {
                DataGridView dgv = (DataGridView)sender;
                bool allChecked = true;
                // 检查是否所有行都已选中
                foreach (DataGridViewRow row in dgv.Rows)
                {
                    if (row.Cells[0].Value == null || !(bool)row.Cells[0].Value)
                    {
                        allChecked = false;
                        break;
                    }
                }
                // 根据当前状态切换所有行的选中状态
                bool newCheckState = !allChecked;
                foreach (DataGridViewRow row in dgv.Rows)
                {
                    row.Cells[0].Value = newCheckState;
                    // 可选：根据选中状态更新行样式
                    row.DefaultCellStyle.BackColor = newCheckState ? Color.LightBlue : Color.White;
                }

                // 更新表头文字：如果现在所有行被选中，显示"全不选"，否则显示"全选"
                dgv.Columns[0].HeaderText = newCheckState ? "全不选" : "全选";
            }
        }

        private void combProject_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void combModule_SelectedIndexChanged(object sender, EventArgs e)
        {

        }


        private void combImportType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void combSearchType_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilloutCombModule(-1);
        }

        private void combProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilloutCombModule(-1);
        }

        
        private void btnReset_Click(object sender, EventArgs e)
        {
            // 取消事件订阅，避免在重置时触发逻辑
            combSearchType.SelectedIndexChanged -= combSearchType_SelectedIndexChanged;
            combModule.SelectedIndexChanged -= combModule_SelectedIndexChanged;
            combProduct.SelectedIndexChanged -= combProduct_SelectedIndexChanged;
            combProject.SelectedIndexChanged -= combProject_SelectedIndexChanged;
            combImportType.SelectedIndexChanged -= combImportType_SelectedIndexChanged;

            try
            {
                // 清除 combSearchType 的选择（兼容 DataSource/Items/Text 三种情况）
                combSearchType.SelectedItem = null;
                combSearchType.SelectedIndex = -1;
                combSearchType.Text = string.Empty;

                // 如果 combModule 依赖于 combSearchType，清空 combModule 的数据和选择
                // 对于 DataSource 绑定：清空 DataSource；对于 Items：Clear()
                combModule.DataSource = null;
                combModule.Items.Clear();
                combModule.SelectedItem = null;
                combModule.SelectedIndex = -1;
                combModule.Text = string.Empty;

                // 可选：同时重置其他相关 ComboBox（如果期望也清空）
                combProduct.SelectedItem = null;
                combProduct.SelectedIndex = -1;
                combProduct.Text = string.Empty;

                combProject.SelectedItem = null;
                combProject.SelectedIndex = -1;
                combProject.Text = string.Empty;

                combImportType.SelectedItem = null;
                combImportType.SelectedIndex = -1;
                combImportType.Text = string.Empty;

                // 清空备注文本框
                tbNote.Text = string.Empty;
            }
            finally
            {
                // 恢复事件订阅
                combSearchType.SelectedIndexChanged += combSearchType_SelectedIndexChanged;
                combModule.SelectedIndexChanged += combModule_SelectedIndexChanged;
                combProduct.SelectedIndexChanged += combProduct_SelectedIndexChanged;
                combProject.SelectedIndexChanged += combProject_SelectedIndexChanged;
                combImportType.SelectedIndexChanged += combImportType_SelectedIndexChanged;
            }
        }

        private void dgvTestCase_MouseDown(object sender, MouseEventArgs e)
        {
            // 获取点击的行索引
            rowIndexFromMouseDown = dgvTestCase.HitTest(e.X, e.Y).RowIndex;
            if (rowIndexFromMouseDown != -1)
            {
                // 创建拖拽区域
                Size dragSize = SystemInformation.DragSize;
                dragBoxFromMouseDown = new Rectangle(new Point(e.X - (dragSize.Width / 2),
                                                               e.Y - (dragSize.Height / 2)), dragSize);
            }
            else
            {
                dragBoxFromMouseDown = Rectangle.Empty;
            }
        }

        private void dgvTestCase_MouseMove(object sender, MouseEventArgs e)
        {
            // 检查是否应该开始拖拽操作
            if ((e.Button & MouseButtons.Left) == MouseButtons.Left)
            {
                if (dragBoxFromMouseDown != Rectangle.Empty &&
                    !dragBoxFromMouseDown.Contains(e.X, e.Y))
                {
                    if (rowIndexFromMouseDown != -1)
                    {
                        // 开始拖拽操作
                        DragDropEffects dropEffect = dgvTestCase.DoDragDrop(
                            dgvTestCase.Rows[rowIndexFromMouseDown],
                            DragDropEffects.Move);
                    }
                }
            }
        }

        private void dgvTestCase_DragOver(object sender, DragEventArgs e)
        {
            // 设置拖拽效果
            e.Effect = DragDropEffects.Move;
        }

        private void dgvTestCase_DragDrop(object sender, DragEventArgs e)
        {
            // 获取鼠标位置
            Point clientPoint = dgvTestCase.PointToClient(new Point(e.X, e.Y));
            int targetIndex = dgvTestCase.HitTest(clientPoint.X, clientPoint.Y).RowIndex;

            // 检查目标位置是否有效
            if (targetIndex >= 0 && rowIndexFromMouseDown >= 0 && targetIndex != rowIndexFromMouseDown)
            {
                // 获取拖拽的行
                DataGridViewRow rowToMove = e.Data.GetData(typeof(DataGridViewRow)) as DataGridViewRow;

                // 移除原行
                dgvTestCase.Rows.RemoveAt(rowIndexFromMouseDown);

                // 插入到新位置
                if (targetIndex > rowIndexFromMouseDown)
                {
                    dgvTestCase.Rows.Insert(targetIndex - 1, rowToMove);
                }
                else
                {
                    dgvTestCase.Rows.Insert(targetIndex, rowToMove);
                }

                // 选中移动的行
                dgvTestCase.ClearSelection();
                isDragged = true;
                rowToMove.Selected = true;
            }
        }

        private void btnCopyRow_Click(object sender, EventArgs e)
        {
            if (SelectedRowNumber < 0 || SelectedRowNumber >= dgvTestCase.Rows.Count)
            {
                ToastHelper.ShowError("当前选择的行无效");
                return;
            }

            // 获取源行
            DataGridViewRow sourceRow = dgvTestCase.Rows[SelectedRowNumber];
            // 克隆结构
            DataGridViewRow newRow = (DataGridViewRow)sourceRow.Clone();

            // 逐个拷贝单元格的值（深拷贝Value）
            for (int i = 0; i < sourceRow.Cells.Count; i++)
            {
                var srcCell = sourceRow.Cells[i];
                var dstCell = newRow.Cells[i];

                // 对于复选框、文本、对象等直接拷贝Value
                dstCell.Value = srcCell.Value;

                // 如果有需要可以拷贝样式或其它属性，例如:
                // dstCell.Style = srcCell.Style;
            }

            // 插入到选中行之后
            int insertIndex = SelectedRowNumber + 1;
            if (insertIndex > dgvTestCase.Rows.Count) insertIndex = dgvTestCase.Rows.Count;
            dgvTestCase.Rows.Insert(insertIndex, newRow);

           
            // 选中新插入的行并更新 SelectedRowNumber
            dgvTestCase.ClearSelection();
            if (insertIndex < dgvTestCase.Rows.Count)
            {
                dgvTestCase.Rows[insertIndex].Selected = true;
                SelectedRowNumber = -1;

                isCopied= true;
            }
        }
    }
}