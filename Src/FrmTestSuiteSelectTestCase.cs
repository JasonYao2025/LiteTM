// Copyright (c) 2025 LiteTM. All rights reserved.
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// Author: JasonYao <yaozhikui@sina.com>

using Common;
using LiteTM.BLL;
using LiteTM.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NPOI.SS.Formula.Functions;
using NPOI.XSSF.Streaming.Values;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Resources;

using System.Windows.Forms;
using static System.ComponentModel.Design.ObjectSelectorEditor;


namespace LiteTM
{
    public partial class FrmTestSuiteSelectTestCase : Form
    {
        private ContextMenuStrip ctxMenu;
        DGViewHelper dtGridHelper;
        List<QuickTestCase> sourceTestCase;
        //int SelectedRowNumber = -1;  //记录当前选中行的行号
        List<int> SelectedRows = new List<int>(); //记录多选的行号
       
        private DataGridView targetDgvTestCase;

        FrmTestSuiteDetail parentWindow;
        public FrmTestSuiteSelectTestCase(DataGridView dataGrid,string project, string testType, FrmTestSuiteDetail frmTestSuiteDetail)
        {
            InitializeComponent();
            this.Icon = new Icon(System.Environment.CurrentDirectory + @"\LiteTM.ico");

            if (string.IsNullOrEmpty(project) || string.IsNullOrEmpty(testType))
            {                
                return;
            }
           
            tbProject.Text = project;
            tbTestType.Text = testType;
            parentWindow = frmTestSuiteDetail; //保存父窗体引用

            FilloutComboModule(project, testType);

            sourceTestCase =new List<QuickTestCase>();
            targetDgvTestCase = dataGrid;  //传入的DataGridView      

        }      
        
      
        /// <summary>
        /// 填充模块下拉框
        /// </summary>
        /// <param name="index"></param>
        private void FilloutComboModule(string project, string type)
        {
            if (string.IsNullOrEmpty(type) || string.IsNullOrEmpty(project)) { return; }

            ////先删除change事件，绑定数据后再添加change事件，否则会在绑定数据的时候就触发change事件，在事件中获取的value值出错
            //combModule.SelectedIndexChanged -= combModule_SelectedIndexChanged;
            //DataTable dt = null;
            //string sql = string.Format("SELECT DISTINCT module FROM test_case WHERE project = '{0}' and test_type = '{1}'", project, type);
            //try
            //{
            //    dt = Program.SQLiteHelper.ExecuteDataTable(sql);

            //}
            //catch { }
            //combModule.DataSource = dt;
            //combModule.DisplayMember = "module";  //显示列名
            //combModule.ValueMember = "module";

            //combModule.SelectedIndex = -1;
            //combModule.SelectedIndexChanged += combModule_SelectedIndexChanged;


            var cleanDictionary = new Dictionary<string, string>();
            if (TestCaseOperation.GetTestModuleFromSQLite(Program.SQLiteHelper, project, type, out cleanDictionary))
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

                    combModule.SelectedIndex = -1;
                    combModule.SelectedIndexChanged += combModule_SelectedIndexChanged;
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
                    FrmTestCaseEdit frmTestCase = new FrmTestCaseEdit(dgvTestCase, e.RowIndex, tbProject.Text, tbTestType.Text);  //传递整个DataGridView和当前点击行
                    frmTestCase.ShowDialog();
                }

            }
        }
              
        private void btnGetTestCase_Click(object sender, EventArgs e)
        {
            dgvTestCase.Columns.Clear();
            dgvTestCase.Rows.Clear();

            //ResourceManager rm = new ResourceManager("LiteTM.FrmTestCaseManagement", Assembly.GetExecutingAssembly());
            //string text = rm.GetString("MessageBoxContent");  // 获取字符串
            //string caption = rm.GetString("MessageBoxCaption");
            //MessageBox.Show(text, caption, MessageBoxButtons.OK, MessageBoxIcon.Information);


            if (TestCaseOperation.GetTestCaseFromSQLite(Program.SQLiteHelper, tbProject.Text, tbTestType.Text, combModule.Text.Trim(),tbNotes.Text.Trim(), out sourceTestCase))
            {
                FilloutDataGridView(dgvTestCase, sourceTestCase);
            }
        }      

        private void combModule_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
       
        /// <summary>
        /// 批量添加Test Case 至 Test Suite
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnAddAllToSuite_Click(object sender, EventArgs e)
        {
            if (dgvTestCase.Rows.Count <= 0)
            {
                MessageBox.Show("没有可添加的测试用例", "提示");
                return;
            }

            // 获取源DataGridView的数据
            try
            {
                foreach (DataGridViewRow row in dgvTestCase.Rows) 
                {
                    // 检查是否已存在相同的测试用例
                    string testCaseID = row.Cells["CaseIdColumn"].Value.ToString();
                    bool exists = false;


                    foreach (DataGridViewRow targetRow in targetDgvTestCase.Rows)
                    {
                        if (targetRow.Cells["CaseIdColumn"].Value.ToString() == testCaseID)
                        {
                            exists = true;
                            break;
                        }
                    }

                    if (!exists)
                    {
                        CloneAndCopyRow(row, targetDgvTestCase);                        
                    }                   
                }
                             
                parentWindow.UpdateDataGridView(targetDgvTestCase);
                ToastHelper.Show("已成功添加所有测试用例到Test Suite", "middle", 1000);
            }
            catch (Exception ex)
            {
                MessageBox.Show("选择全部数据时出错: " + ex.Message, "错误");
            }

        }

        /// <summary>
        /// 填充DataGridView的方法
        /// </summary>
        /// <param name="dataGridView"></param>
        /// <param name="testCases"></param>

        private void FilloutDataGridView(DataGridView dataGridView, List<QuickTestCase> testCases)
        {
            if (testCases == null || testCases.Count == 0)
            {
                MessageBox.Show("没有可用的测试用例", "提示");
                return;
            }

            #region List写入datagridview
            if (testCases.Count > 0)
            {
                dataGridView.ReadOnly = false;

                // 添加复选框列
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
                dataGridView.Columns.Add("TestResultColumn", "测试结果");
                dataGridView.Columns.Add("NotesColumn", "备注");

                dataGridView.Columns.Add("CaseIdColumn", "CaseId");


                foreach (var tc in testCases)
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
                                           "60;50;80;100;200;200;1;300;1",   //设置每列的宽度，用分号分隔
                                           "M;L;L;L;L;L;L;L"     //设置每列的对齐，用分号分隔
                 );

                //要执行这一句，格式才起效;而且要加载数据以后再执行这一句
                dataGridView.AutoResizeRows();           


                // 注册事件
                dataGridView.CurrentCellDirtyStateChanged += DataGridView_CurrentCellDirtyStateChanged;
                dataGridView.CellValueChanged += DataGridView_CellValueChanged;
            }
            #endregion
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

      
        //点击checkbox列的处理
        private void dgvTestCase_CellContentClick(object sender, DataGridViewCellEventArgs e)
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

       
        /// <summary>
        /// 选中case添加到test suite中
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnAddToSuite_Click(object sender, EventArgs e)
        {
            try
            {
                bool hasSelected = false;

                foreach (DataGridViewRow row in dgvTestCase.Rows)
                {
                    if (row.Cells["rowSelect"].Value != null && (bool)row.Cells["rowSelect"].Value)
                    {
                        // 检查是否已存在相同的测试用例
                        string testCaseID = row.Cells["CaseIdColumn"].Value.ToString();
                        bool exists = false;

                        
                        foreach (DataGridViewRow targetRow in targetDgvTestCase.Rows)
                        {
                            if (targetRow.Cells["CaseIdColumn"].Value.ToString() == testCaseID)
                            {
                                exists = true;
                                break;
                            }
                        }

                        if (!exists)
                        {                    
                            CloneAndCopyRow(row, targetDgvTestCase);
                            hasSelected = true;// 标记有选中的行
                        }
                        
                    }
                }

                parentWindow.UpdateDataGridView(targetDgvTestCase);
              
                if (hasSelected)
                {
                    ToastHelper.Show("已成功添加选中的测试用例到测试套件", "middle", 1000);                  
                }
                else
                {
                    MessageBox.Show("请先选择要添加的测试用例或者选择的用例已经在Test Suite中了", "提示");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("选择数据时出错: " + ex.Message, "错误");
            }
        }


        private void CloneAndCopyRow(DataGridViewRow sourceRow,DataGridView targetDataGridView)
        {
            //将一个已经属于某个DataGridView控件的行添加到另一个DataGridView控件时，会引发异常。
            //这是因为DataGridView控件的行对象是与特定控件绑定的，不能直接在另一个控件中使用。 这么写会报错targetDgvTestCase.Rows.Add(sourceRow);
            //解决办法：克隆行对象，以下4行实现
            DataGridViewRow clonedRow = (DataGridViewRow)sourceRow.Clone();

            // 将数据从原始行复制到克隆行
            foreach (DataGridViewCell cell in sourceRow.Cells)
            {
                clonedRow.Cells[cell.ColumnIndex].Value = cell.Value;
            }
            // 添加克隆行到目标DataGridView
            targetDataGridView.Rows.Add(clonedRow);

            
        }

       
    }
}