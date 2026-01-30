// Copyright (c) 2025 LiteTM. All rights reserved.
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// Author: JasonYao <yaozhikui@sina.com>

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiteTM.Models
{
    #region Test Environment
    public class TestEnvironment
    {
        /// <summary>
        /// 测试站点
        /// </summary>
        public string siteName { get; set; }

        /// <summary>
        /// 站点版本
        /// </summary>
        public string siteVersion { get; set; }

        /// <summary>
        /// 主机名
        /// </summary>
        public string device { get; set; }

        /// <summary>
        /// 固件版本
        /// </summary>
        public string deviceFW { get; set; }

        /// <summary>
        /// 设备模式
        /// </summary>
        public string deviceMode{ get; set; }


        /// <summary>
        /// 小程序版本
        /// </summary>
        public string wechatVersion { get; set; }

        /// <summary>
        /// 硬件助手版本
        /// </summary>
        public string appVersion { get; set; }

    }
    #endregion


    #region Quick Test Result
    public class QuickTestResult
    {        
        /// <summary>
        /// 测试用例编号
        /// </summary>
        public string caseId { get; set; }
        /// <summary>
        /// 测试项目
        /// </summary>
        public string item { get; set; }

        /// <summary>
        /// 测试详细项目
        /// </summary>
        public string subItem { get; set; }

        /// <summary>
        /// 测试步骤列表，详见对应类
        /// </summary>
        public string steps { get; set; }

        /// <summary>
        /// 期望结果
        /// </summary>
        public string expectedResult { get; set; }

        /// <summary>
        /// 测试结果
        /// </summary>
        public string testResult { get; set; }


        /// <summary>
        /// 测试用例摘要
        /// </summary>
        public string notes { get; set; }

    }
    #endregion
    public class TestReport<T>
    {
        // <summary>
        /// 測試report编号
        /// </summary>
        public string id { get; set; }
        /// <summary>
        /// 测试项目
        /// </summary>
        public string project { get; set; }
        /// <summary>
        /// 测试版本号
        /// </summary>
        public string build { get; set; }

        /// <summary>
        /// 测试环境
        /// </summary>
        public string testEnv { get; set; }

        /// <summary>
        /// 测试类型
        /// </summary>
        public string testType { get; set; }

        /// <summary>
        /// 测试结果
        /// </summary>
        public List<T> testResult { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public string testStatus { get; set; } 
        /// <summary>
        /// 统计
        /// </summary>
        public string testStat { get; set; }
        /// <summary>
        /// 测试人
        /// </summary>
        public string tester { get; set; }

        /// <summary>
        /// 测试时间
        /// </summary>
        public string testTime { get; set; }

    }
    #region Quick Test Report



    #endregion
}
