// Copyright (c) 2025 LiteTM. All rights reserved.
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// Author: JasonYao <yaozhikui@sina.com>

using Common;
using LiteTM.BLL;
using LiteTM.Models;


namespace LiteTM
{
    public partial class FrmTestReportItemQuick : Form
    {
        DataGridView DgvTestCase;
        int RowNumber;

        private RadioButton[] radioButtons;
        private Color[] Colors = { Color.Green, Color.Red, Color.Gray, Color.Black };
        string TestResult = "Pass";
        FrmTestReport parentWindow;

        public FrmTestReportItemQuick(DataGridView dgvCase, int currentRow, FrmTestReport parent)
        {
            InitializeComponent();
            this.Icon = new Icon(System.Environment.CurrentDirectory + @"\LiteTM.ico");

            parentWindow = parent;

            //填充
            if (dgvCase == null) { return; }

            Dictionary<string, string> originalDictionary = new Dictionary<string, string>();
            Dictionary<string, string> cleanDictionary = new Dictionary<string, string>();
            for (int i = 0; i < dgvCase.Rows.Count; i++)
            {
                originalDictionary.Add(i.ToString(), dgvCase.Rows[i].Cells[1].Value.ToString());
            }

            DictionaryHelper.CleanDictionary(originalDictionary, out cleanDictionary); //去重，去空

            FilloutComboModule(cleanDictionary);

            comboActualResult.DrawMode = DrawMode.OwnerDrawFixed;   //系统会允许你自定义绘制每个下拉项，在DrawItem事件里面每个下拉项的背景色和文字颜色
                                                                    //FilloutComboActualResult(0);          



            // 模拟ComboBox数据源
            string[] items = { "Pass", "Fail", "NS", "NT" };
            radioButtons = new RadioButton[items.Length];

            // 创建RadioButton控件
            for (int i = 0; i < items.Length; i++)
            {
                radioButtons[i] = new RadioButton
                {
                    Text = items[i],
                    ForeColor = Colors[i],
                    AutoCheck = true,
                    Checked = i == 0, // 默认选中第一个
                    Location = new System.Drawing.Point(120 + i * 70, 20), // 横向排列
                    Size = new System.Drawing.Size(60, 20)
                };
                radioButtons[i].CheckedChanged += RadioButton_CheckedChanged;
                groupBoxAR.Controls.Add(radioButtons[i]);
            }


            FillOutTestCase(dgvCase.Rows[currentRow]);

            DgvTestCase = dgvCase;
            RowNumber = currentRow;
            gbBugInfo.Visible = false;
        }

        private void RadioButton_CheckedChanged(object sender, EventArgs e)
        {
            // 选中状态变化时触发
            RadioButton rb = sender as RadioButton;
            if (rb.Checked)
            {
                TestResult = rb.Text;

                if (TestResult == "Fail")
                {
                    ShowBugInfo("Fail");
                }
                else
                {
                    gbBugInfo.Visible = false;

                }
            }
        }

        private void btnPreviousCase_Click(object sender, EventArgs e)
        {
            if (RowNumber >= 1)
            {
                SaveDataGridViewRow(DgvTestCase, RowNumber);  //先保存当前，然后再看前一个
                RowNumber--;
                FillOutTestCase(DgvTestCase.Rows[RowNumber]);

                gbBugInfo.Visible = false;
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

                gbBugInfo.Visible = false;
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
            //row.Cells[0]是序号
            labelNo.Text = row.Cells[0].Value.ToString();
            comboModule.SelectedValue = row.Cells[1].Value.ToString();
            tbSubItem.Text = row.Cells[2].Value.ToString();
            rtbSteps.Text = row.Cells[3].Value.ToString();
            tbExpectResult.Text = row.Cells[4].Value.ToString();
            foreach (var radio in radioButtons)  //把结果对应的radio选中
            {
                if (radio.Text == row.Cells[5].Value.ToString())
                {
                    radio.Checked = true;
                    //if (radio.Text == "Fail") { ShowBugInfo("Fail"); }
                    break;
                }
            }
          
            rtbRemark.Text = row.Cells[6].Value.ToString();

            gbBugInfo.Visible = false;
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

        private void comboActualResult_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboActualResult.SelectedValue == "Fail")
            {
                ShowBugInfo("Fail");

            }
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
            //dgv.Rows[rowNumber].Cells[0]为序号，忽略
            dgv.Rows[rowNumber].Cells[1].Value = comboModule.SelectedValue;
            dgv.Rows[rowNumber].Cells[2].Value = tbSubItem.Text.Trim();
            dgv.Rows[rowNumber].Cells[3].Value = rtbSteps.Text.Trim();
            dgv.Rows[rowNumber].Cells[4].Value = tbExpectResult.Text.Trim();
            dgv.Rows[rowNumber].Cells[5].Value = TestResult;
            dgv.Rows[rowNumber].Cells[6].Value = rtbRemark.Text.Trim();
        }

        private void btnCpBugTitle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(tbBugTitle.Text.Trim()))
            {
                ToastHelper.Show("请先填写Bug标题内容", "middle", 1000);
                return;
            }
            Clipboard.SetText(tbBugTitle.Text.Trim());
            ToastHelper.Show("成功复制Bug标题内容至剪贴板", "middle", 1000);
        }

        private void btnCpTestConfig_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(rtbTestConfig.Text.Trim()))
            {
                ToastHelper.Show("请先填写测试环境内容", "middle", 1000);
                return;
            }
            Clipboard.SetText(rtbTestConfig.Text.Trim());
            ToastHelper.Show("成功复制测试环境内容至剪贴板", "middle", 1000);
        }

        private void ShowBugInfo(string result)
        {
            TestEnvironment testEnv = new TestEnvironment();
            if (result == "Fail")
            {
                gbBugInfo.Visible = true;

                if (TestPlanOperation.GetTestEnvironmentFromSQLite(Program.SQLiteHelper, FrmTestReport.Project, FrmTestReport.Build, FrmTestReport.TestType, out testEnv))
                {
                    string module = comboModule.Text;   //不能直接取DataGridView的数据，这个时候DataGridView还是null状态
                    string bugModule = "";
                    if (module.Contains("Device"))
                    {
                        bugModule = testEnv.device;
                    }
                    else if (module.Contains("Wechat"))
                    {
                        bugModule = "Applet";
                    }
                    else
                    {
                        bugModule = "Web";
                    }
                    tbBugTitle.Text = string.Format("[Serverful][{0}]", bugModule);

                    if (string.IsNullOrEmpty(testEnv.deviceMode))
                    {
                        rtbTestConfig.Text = string.Format("站点：[{0}] Version:[{1}]  Device：[{2}] FW:[{3}] Applet：[{4}] APP：[{5}]",
                                             testEnv.siteName, testEnv.siteVersion, testEnv.device, testEnv.deviceFW, testEnv.wechatVersion, testEnv.appVersion);
                    }
                    else
                    {
                        rtbTestConfig.Text = string.Format("站点：[{0}] Version:[{1}] Device：[{1}] FW:[{2}] Mode：[{3}] Applet：[{4}] APP：[{5}]",
                                              testEnv.siteName, testEnv.siteVersion, testEnv.device, testEnv.deviceFW, testEnv.deviceMode, testEnv.wechatVersion, testEnv.appVersion);
                    }

                }
            }
        }

        private void FrmTestReportItemQuick_FormClosing(object sender, FormClosingEventArgs e)
        {
            //触发父窗体的暂存事件
            parentWindow.saveTestReportToDB();
        }
    }
}