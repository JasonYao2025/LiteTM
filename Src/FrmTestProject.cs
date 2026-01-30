// Copyright (c) 2025 LiteTM. All rights reserved.
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// Author: JasonYao <yaozhikui@sina.com>

using Common;
using LiteTM.BLL;
using LiteTM.Models;
using Newtonsoft.Json.Linq;
using System.DirectoryServices.ActiveDirectory;



namespace LiteTM
{
    public partial class FrmTestProject : Form
    {
        private ContextMenuStrip ctxMenu;
        DGViewHelper dtGridHelper;

        public FrmTestProject()
        {
            InitializeComponent();

            this.Icon = new Icon(System.Environment.CurrentDirectory + @"\LiteTM.ico");

            dtGridHelper = new DGViewHelper(dgvTestProject,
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
                "80;80;400;100;300",   //设置每列的宽度，用分号分隔
                "M;M;L;M;L"     //设置每列的对齐，用分号分隔
            );

            //dgvTestCase.Dock=DockStyle.Fill;
            dgvTestProject.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;  //随着窗口自动变化

            FilloutComboStatus(0);

            RefreshDgvTestProject();
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        private void FilloutComboStatus(int index)
        {
            //先删除change事件，绑定数据后再添加change事件，否则会在绑定数据的时候就触发change事件，在事件中获取的value值出错
            combStatus.SelectedIndexChanged -= combStatus_SelectedIndexChanged;
            var statusDict = new Dictionary<string, string> { { "On-going", "On-going" }, { "Pend", "Pend" }, { "Stop", "Stop" }, { "Closed", "Closed" } };
            combStatus.DataSource = new BindingSource(statusDict, null);
            combStatus.DisplayMember = "Key";
            combStatus.ValueMember = "Value";

            combStatus.SelectedIndex = index;
            combStatus.SelectedIndexChanged += combStatus_SelectedIndexChanged;
        }

        private void combStatus_SelectedIndexChanged(object sender, EventArgs e)
        {

        }


        private void dgvTestProject_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // 确保点击的是有效行,标题行是-1
            {
                // 获取选定行数据并打开编辑窗体
                DataGridViewRow selectedRow = dgvTestProject.Rows[e.RowIndex];

                tbName.Text = selectedRow.Cells[0].Value.ToString();
                tbBuild.Text = selectedRow.Cells[1].Value.ToString();
                rtbModule.Text = selectedRow.Cells[2].Value.ToString();
                combStatus.SelectedValue = selectedRow.Cells[3].Value.ToString();
                rtbNote.Text = selectedRow.Cells[4].Value.ToString();
                labelProjectId.Text=selectedRow.Cells[5].Value.ToString();

            }
        }

        private void RefreshDgvTestProject()
        {
            dgvTestProject.Rows.Clear();
            dgvTestProject.Columns.Clear();

            #region 实体类解析json并写入datagridview
            var testProjects = new List<ProjectModel>();
            if (TestProjectOperation.GetTestProjectFromSQLite(Program.SQLiteHelper, out testProjects))
            {
                //方法1
                //dgvTestCase.DataSource = users; // 直接关联List数据，自动创建列和行

                //方法2
                if (testProjects.Count > 0)
                {
                    dgvTestProject.Columns.Add("NameColumn", "项目名称"); // 添加列并设置标题，下同                    
                    dgvTestProject.Columns.Add("BuildColumn", "Build");
                    dgvTestProject.Columns.Add("ModuleColumn", "模块");
                    dgvTestProject.Columns.Add("StatusColumn", "状态");
                    dgvTestProject.Columns.Add("NoteColumn", "备注");
                    dgvTestProject.Columns.Add("IdColumn", "Id");

                    foreach (var tp in testProjects)
                    {
                        int index = dgvTestProject.Rows.Add(); // 添加新行并获取其索引
                        dgvTestProject.Rows[index].Cells["NameColumn"].Value = tp.Name; // 用实体类给各列赋值，下同                      
                        dgvTestProject.Rows[index].Cells["ModuleColumn"].Value = tp.Module;
                        dgvTestProject.Rows[index].Cells["BuildColumn"].Value = tp.Build;
                        dgvTestProject.Rows[index].Cells["StatusColumn"].Value = tp.Status;
                        dgvTestProject.Rows[index].Cells["NoteColumn"].Value = tp.Note;
                        dgvTestProject.Rows[index].Cells["IdColumn"].Value = tp.Id;

                    }

                    dgvTestProject.Columns["IdColumn"].Visible = false;
                }
            }

            #endregion

            dtGridHelper.ReSetStyle();  //要执行这一句，格式才起效;而且要加载数据以后再执行这一句

            dgvTestProject.AutoResizeRows();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            string name = tbName.Text.Trim();
            string build = tbBuild.Text.Trim();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(build)) return;

            var project = new ProjectModel();
            project.Id = "";
            project.Name = name;

            #region 解析Module并赋值
            //List<string> module=new List<string>();
            //if (!string.IsNullOrEmpty(rtbModule.Text.Trim()))
            //{
            //    module = rtbModule.Text.Trim().Split(";").Where(x=>!string.IsNullOrEmpty(x)).ToList();

            //}
            project.Module = rtbModule.Text.Trim();
            #endregion
            project.Build = build;
            project.Status = combStatus.SelectedValue.ToString();
            project.Note = rtbNote.Text.Trim();


            if (TestProjectOperation.SaveTestProjectToSQLite(Program.SQLiteHelper, project))
            {
                ToastHelper.ShowSuccess("新增项目成功");
                RefreshDgvTestProject();
                ClearInputs();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string name = tbName.Text.Trim();
            string build = tbBuild.Text.Trim();
            if (string.IsNullOrEmpty(name)) return;

            var project = new ProjectModel();
            project.Name = name;
            project.Module = rtbModule.Text.Trim();
            project.Build = tbBuild.Text.Trim();
            project.Status = combStatus.SelectedValue.ToString();
            project.Note = rtbNote.Text.Trim();
            project.Id = labelProjectId.Text.Trim();

            if (TestProjectOperation.SaveTestProjectToSQLite(Program.SQLiteHelper, project))
            {
                ToastHelper.ShowSuccess("更新项目成功");
                RefreshDgvTestProject();
                ClearInputs();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshDgvTestProject();
            ClearInputs();
        }

        private void btnDel_Click(object sender, EventArgs e)
        {
            string name = tbName.Text.Trim();
            if (string.IsNullOrEmpty(name)) return;

            var project = new ProjectModel();
            project.Name = name;
            project.Module = rtbModule.Text.Trim();
            project.Build = tbBuild.Text.Trim();
            project.Status = combStatus.SelectedValue.ToString();
            project.Note = rtbNote.Text.Trim();         


            // 询问是否真的删除项目
            DialogResult result = MessageBox.Show(text: "确定要删除名为：【 "+project.Name+" 】，Build为：【 "+project.Build+"】 的Project吗", caption: "确认", buttons: MessageBoxButtons.YesNo, icon: MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                if (TestProjectOperation.RemoveTestProjectFromSQLite(Program.SQLiteHelper, project))
                {
                    ToastHelper.ShowSuccess("删除项目成功");
                    RefreshDgvTestProject();
                    ClearInputs();
                }
            }
        }

        private void ClearInputs()
        {
            tbName.Text = string.Empty;
            tbBuild.Text= string.Empty;
            rtbModule.Text = string.Empty;
            combStatus.Text= string.Empty;
            rtbNote.Text = string.Empty;
        }
    }
}