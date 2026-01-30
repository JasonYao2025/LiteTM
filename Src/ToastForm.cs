// Copyright (c) 2025 LiteTM. All rights reserved.
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// Author: JasonYao <yaozhikui@sina.com>

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;


namespace LiteTM
{
    public partial class ToastForm : Form
    {
        private Timer timer = new Timer();

        public ToastForm(string message, int duration,string location)
        {
            InitializeComponent();
            // 窗体基本设置
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            ShowInTaskbar = false;
            TopMost = true;

            // 设置消息标签
            var lblMessage = new Label
            {
                Text = message,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("微软雅黑", 10),
                ForeColor = Color.White,
                Padding = new Padding(10)
            };

            Controls.Add(lblMessage);
            Size = new Size(300, 80);
            BackColor = Color.FromArgb(80, 80, 80);
            Opacity = 0.9;

            switch (location)
            {
                case "middle":  //居中
                    this.Location = new Point((Screen.PrimaryScreen.WorkingArea.Width - this.Width) / 2,(Screen.PrimaryScreen.WorkingArea.Height - this.Height) / 2);
                    break;
                 case "rightbottom":  //右下角
                    this.Location = new Point(Screen.PrimaryScreen.WorkingArea.Width - Width - 10,Screen.PrimaryScreen.WorkingArea.Height - Height - 10 );
                    break;
                default:
                    break;
            }
                       

            // 定时关闭
            timer = new Timer();
            timer.Interval = duration;
            timer.Tick += (s, e) => Close();
            timer.Start();
        }
    }

    public static class ToastHelper
    {
        public static void Show(string message, string location, int duration = 2000 )
        {
            var toast = new ToastForm(message, duration,location);
            toast.Show();
        }

        public static void ShowSuccess(string message)
        {
            Show(message, "middle",2000);
        }

        public static void ShowError(string message)
        {
            Show(message, "middle", 3000);
        }
    }
}
