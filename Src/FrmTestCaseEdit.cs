// Copyright (c) 2025 LiteTM. All rights reserved.
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// Author: JasonYao <yaozhikui@sina.com>

using Common;
using LiteTM.BLL;
using LiteTM.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace LiteTM
{
    public partial class FrmTestCaseEdit : Form
    {
        DataGridView DgvTestCase;
        int RowNumber;
        string Project;
        string Type;
        
        public FrmTestCaseEdit(DataGridView dgvCase, int currentRow, string project,string type)
        {
            InitializeComponent();

            this.Icon = new Icon(System.Environment.CurrentDirectory + @"\LiteTM.ico");

            //填充
            if (dgvCase == null) { return; }

            Dictionary<string, string> originalModule = new Dictionary<string, string>();
            Dictionary<string, string> cleanModule = new Dictionary<string, string>();
            for (int i = 0; i < dgvCase.Rows.Count; i++)
            {
                originalModule.Add(i.ToString(), dgvCase.Rows[i].Cells[2].Value.ToString());
            }

            DictionaryHelper.CleanDictionary(originalModule, out cleanModule); //去重，去空

            FilloutComboModule(cleanModule);

            FillOutTestCase(dgvCase.Rows[currentRow]);

            DgvTestCase = dgvCase;
            RowNumber = currentRow;
            Project = project;
            Type = type;


        }

        private void btnPreviousCase_Click(object sender, EventArgs e)
        {
            if (RowNumber >= 1)
            {
                SaveDataGridViewRow(DgvTestCase, RowNumber);  //先保存当前，然后再看前一个
                RowNumber--;
                FillOutTestCase(DgvTestCase.Rows[RowNumber]);


            }
            else if (RowNumber == 0)
            {
                MessageBox.Show("已经是最前面一个case", "提示");
                return;
            }
            else return;
        }

        private void btnNextCase_Click(object sender, EventArgs e)
        {
            if (RowNumber < DgvTestCase.Rows.Count - 1)
            {
                SaveDataGridViewRow(DgvTestCase, RowNumber);  //先保存当前，然后再看后一个
                RowNumber++;
                FillOutTestCase(DgvTestCase.Rows[RowNumber]);

            }
            else if (RowNumber == DgvTestCase.Rows.Count - 1)
            {
                MessageBox.Show("已经是最后一个case", "提示");
                return;
            }
            else return;
        }


        private void FillOutTestCase(DataGridViewRow row)
        {
            //row.Cells[1]是序号,row.Cells[0]是checkBox列
            lableNo.Text = row.Cells[1].Value.ToString();
            comboModule.SelectedValue = row.Cells[2].Value.ToString();
            tbSubItem.Text = row.Cells[3].Value.ToString();
            rtbSteps.Text = row.Cells[4].Value.ToString();
            tbExpectResult.Text = row.Cells[5].Value.ToString();
            //if (string.IsNullOrEmpty(row.Cells[5].Value as string))
            //{
            //    comboActualResult.SelectedValue = "";
            //}
            //else
            //{
            //    comboActualResult.SelectedValue = row.Cells[5].Value as String;
            //}
            rtbRemark.Text = row.Cells[6].Value.ToString();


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

            comboModule.SelectedIndex = 0;
            comboModule.SelectedIndexChanged += comboModule_SelectedIndexChanged;
        }

       
        private void comboModule_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        
        private void btnSaveToDgv_Click(object sender, EventArgs e)
        {
            SaveDataGridViewRow(DgvTestCase, RowNumber);

            DgvTestCase.ClearSelection();  // 先清除所有选中行
            DgvTestCase.Rows[RowNumber].Selected = true; //导航到选中行
            //ToastForm toast = new ToastForm("保存成功", 3000); // 显示时长为3秒
            ToastHelper.ShowSuccess("保存成功");

            this.Close();
        }


        private void SaveDataGridViewRow(DataGridView dgv, int rowNumber)
        {
            //dgv.Rows[rowNumber].Cells[1]为序号，忽略
            dgv.Rows[rowNumber].Cells[2].Value = comboModule.SelectedValue;
            dgv.Rows[rowNumber].Cells[3].Value = tbSubItem.Text.Trim();
            dgv.Rows[rowNumber].Cells[4].Value = rtbSteps.Text.Trim();
            dgv.Rows[rowNumber].Cells[5].Value = tbExpectResult.Text.Trim();
            //dgv.Rows[rowNumber].Cells[5].Value = comboActualResult.SelectedValue;
            dgv.Rows[rowNumber].Cells[6].Value = rtbRemark.Text.Trim();
        }     

    }
}