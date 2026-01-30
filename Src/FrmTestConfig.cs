// Copyright (c) 2025 LiteTM. All rights reserved.
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// Author: JasonYao <yaozhikui@sina.com>

using ABI.System;
using LiteTM.BLL;
using LiteTM.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.DirectoryServices.ActiveDirectory;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.WebRequestMethods;

namespace LiteTM
{
    public partial class FrmTestConfig : Form
    {

        // UI controls
        private TabControl tabControl;
        private DataGridView siteGrid, deviceGrid, testTypeGrid;
        private Button addSiteBtn, editSiteBtn, deleteSiteBtn;
        private Button addDeviceBtn, editDeviceBtn, deleteDeviceBtn;
        private Button addTestTypeBtn, editTestTypeBtn, deleteTestTypeBtn;
        private TextBox searchSiteBox, searchDeviceBox, searchTestTypeBox;

        // In-memory data stores (local view models to avoid dependency mismatch)
        private List<TestSite> sites = new ();
        private List<DeviceMode> deviceModels = new List<DeviceMode>();
        private List<TestType> testTypes = new List<TestType>();

        public FrmTestConfig()
        {
            InitializeComponent();

            this.Text = "测试环境管理";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // 创建选项卡控件
            tabControl = new TabControl { Dock = DockStyle.Fill };
            this.Controls.Add(tabControl);

            // 站点管理选项卡
            var siteTab = new TabPage("站点管理");
            InitializeSiteTab(siteTab);
            tabControl.TabPages.Add(siteTab);

            // 设备型号选项卡
            var deviceTab = new TabPage("设备型号");
            InitializeDeviceTab(deviceTab);
            tabControl.TabPages.Add(deviceTab);

            // 测试类型选项卡
            var testTypeTab = new TabPage("测试类型");
            InitializeTestTypeTab(testTypeTab);
            tabControl.TabPages.Add(testTypeTab);

            LoadSampleData();
            RefreshAllGrids();
        }

        // ------------- 初始化各选项卡 -------------
        private void InitializeSiteTab(TabPage tab)
        {
            searchSiteBox = new TextBox { Location = new Point(10, 10), Width = 200 };
            searchSiteBox.TextChanged += (s, e) => RefreshSiteGrid();
            tab.Controls.Add(searchSiteBox);

            var buttonPanel = new Panel { Location = new Point(220, 10), Size = new Size(200, 30) };
            addSiteBtn = new Button { Text = "添加", Size = new Size(60, 25), Location = new Point(0, 0) };
            editSiteBtn = new Button { Text = "编辑", Size = new Size(60, 25), Location = new Point(70, 0) };
            deleteSiteBtn = new Button { Text = "删除", Size = new Size(60, 25), Location = new Point(140, 0) };
            addSiteBtn.Click += (s, e) => AddSite();
            editSiteBtn.Click += (s, e) => EditSite();
            deleteSiteBtn.Click += (s, e) => DeleteSite();
            buttonPanel.Controls.AddRange(new Control[] { addSiteBtn, editSiteBtn, deleteSiteBtn });
            tab.Controls.Add(buttonPanel);

            siteGrid = new DataGridView
            {
                Location = new Point(10, 50),
                Size = new Size(850, 450),
                AutoGenerateColumns = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true,
                AllowUserToAddRows = false,
                Dock = DockStyle.None
            };

            siteGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "SiteName", HeaderText = "站点名称", Width = 200 });
            siteGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "URL", HeaderText = "URL", Width = 300 });
       

            tab.Controls.Add(siteGrid);
        }

        private void InitializeDeviceTab(TabPage tab)
        {
            searchDeviceBox = new TextBox { Location = new Point(10, 10), Width = 200 };
            searchDeviceBox.TextChanged += (s, e) => RefreshDeviceGrid();
            tab.Controls.Add(searchDeviceBox);

            var buttonPanel = new Panel { Location = new Point(220, 10), Size = new Size(200, 30) };
            addDeviceBtn = new Button { Text = "添加", Size = new Size(60, 25), Location = new Point(0, 0) };
            editDeviceBtn = new Button { Text = "编辑", Size = new Size(60, 25), Location = new Point(70, 0) };
            deleteDeviceBtn = new Button { Text = "删除", Size = new Size(60, 25), Location = new Point(140, 0) };
            addDeviceBtn.Click += (s, e) => AddDevice();
            editDeviceBtn.Click += (s, e) => EditDevice();
            deleteDeviceBtn.Click += (s, e) => DeleteDevice();
            buttonPanel.Controls.AddRange(new Control[] { addDeviceBtn, editDeviceBtn, deleteDeviceBtn });
            tab.Controls.Add(buttonPanel);

            deviceGrid = new DataGridView
            {
                Location = new Point(10, 50),
                Size = new Size(850, 450),
                AutoGenerateColumns = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true,
                AllowUserToAddRows = false,
                Dock = DockStyle.None
            };

            deviceGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Device", HeaderText = "设备名称", Width =100 });
            deviceGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "DeviceMode", HeaderText = "设备类型", Width = 700 });
          

            tab.Controls.Add(deviceGrid);
        }

        private void InitializeTestTypeTab(TabPage tab)
        {
            searchTestTypeBox = new TextBox { Location = new Point(10, 10), Width = 200 };
            searchTestTypeBox.TextChanged += (s, e) => RefreshTestTypeGrid();
            tab.Controls.Add(searchTestTypeBox);

            var buttonPanel = new Panel { Location = new Point(220, 10), Size = new Size(200, 30) };
            addTestTypeBtn = new Button { Text = "添加", Size = new Size(60, 25), Location = new Point(0, 0) };
            editTestTypeBtn = new Button { Text = "编辑", Size = new Size(60, 25), Location = new Point(70, 0) };
            deleteTestTypeBtn = new Button { Text = "删除", Size = new Size(60, 25), Location = new Point(140, 0) };
            addTestTypeBtn.Click += (s, e) => AddTestType();
            editTestTypeBtn.Click += (s, e) => EditTestType();
            deleteTestTypeBtn.Click += (s, e) => DeleteTestType();
            buttonPanel.Controls.AddRange(new Control[] { addTestTypeBtn, editTestTypeBtn, deleteTestTypeBtn });
            tab.Controls.Add(buttonPanel);

            testTypeGrid = new DataGridView
            {
                Location = new Point(10, 50),
                Size = new Size(850, 450),
                AutoGenerateColumns = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true,
                AllowUserToAddRows = false,
                Dock = DockStyle.None
            };

            testTypeGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "TypeName", HeaderText = "测试类型", Width = 200 });            
            testTypeGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Notes", HeaderText = "描述", Width = 250 });

            tab.Controls.Add(testTypeGrid);
        }

        // ------------- 加载示例数据 -------------
        private void LoadSampleData()
        {
            TestConfigOperation.GetSiteFromSQLite(Program.SQLiteHelper, out sites);

            TestConfigOperation.GetDeviceConfigFromSQLite(Program.SQLiteHelper, out deviceModels);       

            TestConfigOperation.GetTestTypeFromSQLite(Program.SQLiteHelper, out testTypes);
        }

        // ------------- 刷新表格（带 Tag 以保持与原始数据的映射） -------------
        private void RefreshAllGrids()
        {
            RefreshSiteGrid();
            RefreshDeviceGrid();
            RefreshTestTypeGrid();
        }

        private void RefreshSiteGrid()
        {
            var query = (searchSiteBox?.Text ?? "").ToLower();
            var filtered = string.IsNullOrWhiteSpace(query) ? sites :
                sites.Where(s =>
                    (s.Name ?? "").ToLower().Contains(query) ||
                    (s.URL ?? "").ToLower().Contains(query)
                ).ToList();

            siteGrid.Rows.Clear();
            foreach (var site in filtered)
            {
                var idx = siteGrid.Rows.Add(site.Name, site.URL);
                siteGrid.Rows[idx].Tag = site;
            }
        }

        private void RefreshDeviceGrid()
        {
            var query = (searchDeviceBox?.Text ?? "").ToLower();
            var filtered = string.IsNullOrWhiteSpace(query) ? deviceModels :
                deviceModels.Where(d =>
                    (d.Name ?? "").ToLower().Contains(query) ||
                    (d.Mode ?? "").ToLower().Contains(query)
                    ).ToList();

            deviceGrid.Rows.Clear();
            foreach (var d in filtered)
            {
                var idx = deviceGrid.Rows.Add(d.Name, d.Mode);
                deviceGrid.Rows[idx].Tag = d;
            }
        }

        private void RefreshTestTypeGrid()
        {
            var query = (searchTestTypeBox?.Text ?? "").ToLower();
            var filtered = string.IsNullOrWhiteSpace(query) ? testTypes :
                testTypes.Where(t =>
                    (t.Name ?? "").ToLower().Contains(query) ||
                    
                    (t.Notes ?? "").ToLower().Contains(query)
                ).ToList();

            testTypeGrid.Rows.Clear();
            foreach (var t in filtered)
            {
                var idx = testTypeGrid.Rows.Add(t.Name,  t.Notes);
                testTypeGrid.Rows[idx].Tag = t;
            }
        }

        // ------------- 站点操作 -------------
        private void AddSite()
        {
            string[] labels = { "站点名称", "URL" };
            if (TryEditValues("添加站点", labels, new string[4], out var results))
            {
              
                sites.Add(new TestSite { Name = results[0], URL = results[1] });              

                TestConfigOperation.SaveSiteToSQLite(Program.SQLiteHelper, sites);
                RefreshSiteGrid();
            }
            else
            {
                return;
            }
        }

        private void EditSite()
        {
            if (siteGrid.SelectedRows.Count == 0) return;
            var row = siteGrid.SelectedRows[0];
            if (row.Tag is not TestSite site) return;

            string[] labels = { "站点名称", "URL" };
            string[] initial = { site.Name, site.URL };
            if (TryEditValues("编辑站点", labels, initial, out var results))
            {
                site.Name = results[0];
                site.URL = results[1];

                TestConfigOperation.SaveSiteToSQLite(Program.SQLiteHelper, sites);
                RefreshSiteGrid();
            }
            else
            {
                return;
            }

            
        }

        private void DeleteSite()
        {
            if (siteGrid.SelectedRows.Count == 0) return;
            var row = siteGrid.SelectedRows[0];
            if (row.Tag is not TestSite site) return;

            var result = MessageBox.Show("确定删除选中的站点吗？", "确认删除", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                sites.Remove(site);
                TestConfigOperation.SaveSiteToSQLite(Program.SQLiteHelper, sites);
                RefreshSiteGrid();
            }
        }

        // ------------- 设备操作 -------------
        private void AddDevice()
        {
            string[] labels = { "设备名称", "设备型号" };
            if (TryEditValues("添加设备型号", labels, new string[4], out var results))
            {
                deviceModels.Add(new DeviceMode { Name = results[0], Mode = results[1] });

                TestConfigOperation.SaveDeviceConfigToSQLite(Program.SQLiteHelper, deviceModels);
                RefreshDeviceGrid();
            }
        }

        private void EditDevice()
        {
            if (deviceGrid.SelectedRows.Count == 0) return;
            var row = deviceGrid.SelectedRows[0];
            if (row.Tag is not DeviceMode d) return;

            string[] labels = { "设备名称", "设备型号" };
            string[] initial = { d.Name, d.Mode };
            if (TryEditValues("编辑设备型号", labels, initial, out var results))
            {
                d.Name = results[0];
                d.Mode = results[1];

                TestConfigOperation.SaveDeviceConfigToSQLite(Program.SQLiteHelper, deviceModels);
                RefreshDeviceGrid();
            }

           
        }

        private void DeleteDevice()
        {
            if (deviceGrid.SelectedRows.Count == 0) return;
            var row = deviceGrid.SelectedRows[0];
            if (row.Tag is not DeviceMode d) return;

            var result = MessageBox.Show("确定删除选中的设备型号吗？", "确认删除", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                deviceModels.Remove(d);
                TestConfigOperation.SaveDeviceConfigToSQLite(Program.SQLiteHelper, deviceModels);
                RefreshDeviceGrid();
            }
        }

        // ------------- 测试类型操作 -------------
        private void AddTestType()
        {
            string[] labels = { "测试类型", "描述" };
            if (TryEditValues("添加测试类型", labels, new string[4], out var results))
            {
                testTypes.Add(new TestType { Name = results[0], Notes = results[1] });

                TestConfigOperation.SaveTestTypeConfigToSQLite(Program.SQLiteHelper, testTypes);
                RefreshTestTypeGrid();
            }
        }

        private void EditTestType()
        {
            if (testTypeGrid.SelectedRows.Count == 0) return;
            var row = testTypeGrid.SelectedRows[0];
            if (row.Tag is not TestType t) return;

            string[] labels = { "测试类型", "描述" };
            string[] initial = { t.Name, t.Notes };
            if (TryEditValues("编辑测试类型", labels, initial, out var results))
            {
                t.Name = results[0];
                t.Notes = results[1];

                TestConfigOperation.SaveTestTypeConfigToSQLite(Program.SQLiteHelper, testTypes);
                RefreshTestTypeGrid();
            }
           
        }

        private void DeleteTestType()
        {
            if (testTypeGrid.SelectedRows.Count == 0) return;
            var row = testTypeGrid.SelectedRows[0];
            if (row.Tag is not TestType t) return;

            var result = MessageBox.Show("确定删除选中的测试类型吗？", "确认删除", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                testTypes.Remove(t);
                TestConfigOperation.SaveTestTypeConfigToSQLite(Program.SQLiteHelper, testTypes);

                RefreshTestTypeGrid();
            }
        }

        // ------------- 通用动态编辑对话框 -------------
        // labels: 标签数组， initialValues 长度应相同
        private bool TryEditValues(string title, string[] labels, string[] initialValues, out string[] results)
        {
            results = null;
            bool isResult = true;
            using (var form = new Form())
            {
                form.Text = title;
                form.StartPosition = FormStartPosition.CenterParent;
                form.FormBorderStyle = FormBorderStyle.FixedDialog;
                form.ClientSize = new Size(520, Math.Max(160, 26 * labels.Length + 120));
                form.MinimizeBox = false;
                form.MaximizeBox = false;
                form.ShowInTaskbar = false;

                // 内容区域（可滚动）放中间
                var contentPanel = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(8) };
                form.Controls.Add(contentPanel);

                // 底部按钮栏
                var buttonPanel = new Panel { Dock = DockStyle.Bottom, Height = 48 };
                form.Controls.Add(buttonPanel);

                var controls = new List<TextBox>();
                int y = 10;
                for (int i = 0; i < labels.Length; i++)
                {
                    var lbl = new Label { Text = labels[i], Location = new Point(10, y + 3), Size = new Size(100, 20) };
                    var tb = new TextBox { Location = new Point(120, y), Size = new Size(360, 20) };
                    if (initialValues != null && i < initialValues.Length) tb.Text = initialValues[i] ?? "";
                    contentPanel.Controls.Add(lbl);
                    contentPanel.Controls.Add(tb);
                    controls.Add(tb);
                    y += 26;
                }

                // 确认/取消按钮放在底部栏，右对齐
                var okBtn = new Button { Text = "确定", DialogResult = DialogResult.OK, Size = new Size(80, 28) };
                var cancelBtn = new Button { Text = "取消", DialogResult = DialogResult.Cancel, Size = new Size(80, 28) };
                okBtn.Anchor = AnchorStyles.Right | AnchorStyles.Top;
                cancelBtn.Anchor = AnchorStyles.Right | AnchorStyles.Top;
                okBtn.Location = new Point(buttonPanel.ClientSize.Width - 180, 10);
                cancelBtn.Location = new Point(buttonPanel.ClientSize.Width - 90, 10);
                // 因为控件位置基于 ClientSize，添加后再调整一次以防大小变化
                buttonPanel.Controls.Add(okBtn);
                buttonPanel.Controls.Add(cancelBtn);
                buttonPanel.Resize += (s, e) =>
                {
                    okBtn.Location = new Point(buttonPanel.ClientSize.Width - 180, 10);
                    cancelBtn.Location = new Point(buttonPanel.ClientSize.Width - 90, 10);
                };

                form.AcceptButton = okBtn;
                form.CancelButton = cancelBtn;

                var dr = form.ShowDialog();
                if (dr == DialogResult.OK)
                {
                    results = controls.Select(t => t.Text ?? "").ToArray();

                    foreach(var r in results)
                    {
                        if (string.IsNullOrEmpty(r)) 
                        {
                            isResult = false; 
                            break; 
                        }

                        if (!string.IsNullOrEmpty(labels[1])&& labels[1] == "URL")
                        {
                            string pattern = @"https ?://(?:www\.)?[a-zA-Z0-9-]+(\.[a-zA-Z]{2,})+(/[^\s]*)?";
                            if (!Regex.IsMatch(results[1], pattern, RegexOptions.IgnoreCase))
                            {
                                
                                ToastHelper.ShowError("请输入有效的URL地址");
                                isResult = false;
                                break;
                            }

                        }
                    }
                    
                    return isResult;
                }
                isResult = false;
                return isResult;
            }
        }
    }
}
