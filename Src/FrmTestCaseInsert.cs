// Copyright (c) 2025 LiteTM. All rights reserved.
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// Author: JasonYao <yaozhikui@sina.com>

using Common;
using LiteTM.BLL;
using LiteTM.Models;
using NPOI.HPSF;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace LiteTM
{
    public partial class FrmTestCaseInsert : Form
    {
        DataGridView DgvTestCase;
        int RowNumber;
        string Project;
        string Type;
        string Position;
        FrmTestCaseManagement parentWindow;

        public FrmTestCaseInsert(DataGridView dgvCase, int currentRow, string project, string type, string position,FrmTestCaseManagement parent)
        {
            InitializeComponent();
            this.Icon = new Icon(System.Environment.CurrentDirectory + @"\LiteTM.ico");

            parentWindow = parent;

            //填充
            if (dgvCase == null) { return; }

            //Dictionary<string, string> originalModule = new Dictionary<string, string>();
            Dictionary<string, string> cleanModule = new Dictionary<string, string>();
            //for (int i = 0; i < dgvCase.Rows.Count; i++)
            //{
            //    originalModule.Add(i.ToString(), dgvCase.Rows[i].Cells[2].Value.ToString());
            //}
            //DictionaryHelper.CleanDictionary(originalModule, out cleanModule); //去重，去空


            if (TestProjectOperation.GetTestModuleFromSQLite(Program.SQLiteHelper, project, type, out cleanModule))
            {
                FilloutComboModule(cleanModule);
            }            

            DgvTestCase= dgvCase;
            RowNumber = currentRow;
            Project = project;
            Type = type;
            Position = position;
        }


        /// <summary>
        /// 填充模块下拉框
        /// </summary>
        /// <param name="index"></param>
        private void FilloutComboModule(Dictionary<string, string> cleanDictionary)
        {
            //先删除change事件，绑定数据后再添加change事件，否则会在绑定数据的时候就触发change事件，在事件中获取的value值出错
            comboModule.SelectedIndexChanged -= comboModule_SelectedIndexChanged;
            var moduleDict = cleanDictionary;
            comboModule.DataSource = new BindingSource(moduleDict, null);
            comboModule.DisplayMember = "Key";

            comboModule.ValueMember = "Value";

            comboModule.SelectedIndex = -1;
            comboModule.SelectedIndexChanged += comboModule_SelectedIndexChanged;          

        }


        private void comboModule_SelectedIndexChanged(object sender, EventArgs e)
        {

        }


        //public enum InsertPosition { First, Last, Before, After }

        private void AddTestCase(DataGridView dataGridView, double caseId, string position)
        {
            if (string.IsNullOrEmpty(tbSubItem.Text.Trim()))
            {
                MessageBox.Show("请输入测试项目");
                return;
            }
            else
            {

                double newID = CalculateNewID(dataGridView, caseId, position);

                var index = dataGridView.Rows.Add();  //动态的index，可以通过id重新排序
                dataGridView.Rows[index].Cells["ItemColumn"].Value = comboModule.Text;
                dataGridView.Rows[index].Cells["SubItemColumn"].Value = tbSubItem.Text.Trim();
                dataGridView.Rows[index].Cells["StepsColumn"].Value = rtbSteps.Text.Trim();
                dataGridView.Rows[index].Cells["ExpectedResultColumn"].Value = tbExpectResult.Text.Trim();
                dataGridView.Rows[index].Cells["NotesColumn"].Value = rtbRemark.Text.Trim();
                dataGridView.Rows[index].Cells["CaseIdColumn"].Value = newID;

                //dataGridView.Rows.Add(dataGridView.Rows[index]);

                if (TestCaseOperation.SaveTestCasesToSQLiteAfertInert(Program.SQLiteHelper, dataGridView, Project, Type))
                {
                    ToastHelper.ShowSuccess("插入数据成功");
                }
            }         


            //RefreshDataGrid(dataGridView);  //按照id重新排序
            //ClearInputs();
        }

        private double CalculateNewID(DataGridView dataGridView, double currentID, string position)
        {
            if (dataGridView.Rows.Count == 0) return 1.0;
            double maxCaseID = 100;
            switch (position)
            {
                case "First":
                    double minCaseID = dataGridView.Rows.Cast<DataGridViewRow>()
                                      .Where(r => !r.IsNewRow && r.Cells["CaseIdColumn"].Value != null)
                                      .Min(r => Convert.ToDouble(r.Cells["CaseIdColumn"].Value));

                    return minCaseID / 2;
                case "Last":
                    maxCaseID = dataGridView.Rows.Cast<DataGridViewRow>()
                                     .Where(r => !r.IsNewRow && r.Cells["CaseIdColumn"].Value != null)
                                     .Max(r => Convert.ToDouble(r.Cells["CaseIdColumn"].Value));
                    return maxCaseID + 1.0;
                case "Before":
                    if (currentID <= 0)
                    {
                        MessageBox.Show("请选择要插入位置的前一条记录");
                        return -1;
                    }

                    // 获取所有符合条件的CaseID值
                    var previousIDs = dataGridView.Rows.Cast<DataGridViewRow>()
                        .Where(row => !row.IsNewRow && row.Cells["CaseIdColumn"].Value != null)
                        .Select(row => Convert.ToDouble(row.Cells["CaseIdColumn"].Value))
                        .Where(id => id < currentID);

                    if (!previousIDs.Any()) return currentID / 2;  //最前面一条w，当前rowID除以2
                    var maxPrevious = previousIDs.Max();  //找出前面最大的rowID
                    return (maxPrevious + currentID) / 2;

                case "After":
                    if (dataGridView.SelectedRows.Count == 0)
                    {
                        MessageBox.Show("请选择要插入位置的后一条记录");
                        return -1;
                    }

                    var nextIDs = dataGridView.Rows.Cast<DataGridViewRow>()
                       .Where(row => !row.IsNewRow && row.Cells["CaseIdColumn"].Value != null)
                       .Select(row => Convert.ToDouble(row.Cells["CaseIdColumn"].Value))
                       .Where(id => id > currentID);

                    if (!nextIDs.Any()) return currentID + 1.0;  //最后一条
                    var minNext = nextIDs.Min();
                    return (currentID + minNext) / 2;

                default:
                    maxCaseID = dataGridView.Rows.Cast<DataGridViewRow>()
                                      .Where(row => !row.IsNewRow && row.Cells["CaseIdColumn"].Value != null)
                                      .Select(row => Convert.ToDouble(row.Cells["CaseIdColumn"].Value)).Max();
                    return maxCaseID + 1.0;
            }
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            double caseId= StringHelper.StringToDouble(DgvTestCase.Rows[RowNumber].Cells["CaseIdColumn"].Value.ToString());

            if (string.IsNullOrEmpty(tbSubItem.Text.Trim()))
            {
                MessageBox.Show("请输入测试项目");
                return;
            }
            AddTestCase(DgvTestCase, caseId, Position);

            //刷新主界面数据
            parentWindow.btnGetTestCase.PerformClick();
            ToastHelper.Show($"插入case成功", "middle", 1000);
            this.Close();
        }
    }
}