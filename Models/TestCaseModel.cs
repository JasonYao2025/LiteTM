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
    #region test case
    public class StepsItem
    {
        /// <summary>
        /// 测试步骤编号
        /// </summary>
        public int step_number { get; set; }

        /// <summary>
        /// 测试步骤内容
        /// </summary>
        public string actions { get; set; }

        /// <summary>
        /// 预期结果
        /// </summary>
        public string expectedresults { get; set; }

        /// <summary>
        /// 执行类型（1：手动，2：自动）
        /// </summary>
        public int execution_type { get; set; }

    }

    public class TestCase
    {
        /// <summary>
        /// 测试用例标题
        /// </summary>
        public string name { get; set; }

        /// <summary>
        /// 测试用例版本
        /// </summary>
        public string version { get; set; }

        /// <summary>
        /// 测试用例摘要
        /// </summary>
        public string summary { get; set; }

        /// <summary>
        /// 前置条件
        /// </summary>
        public string preconditions { get; set; }

        /// <summary>
        /// 用例执行类型（1：手动、2：自动）
        /// </summary>
        public int execution_type { get; set; }

        /// <summary>
        /// 优先级（1：高、2：中、3：低）
        /// </summary>
        public int importance { get; set; }

        /// <summary>
        /// 预计执行时间（分钟）
        /// </summary>
        public int estimated_exec_duration { get; set; }

        /// <summary>
        /// 用例状态（1：草稿、2：待评审、3：评审中、4：重做、5、废弃、6：feature、7：终稿）
        /// </summary>
        public int status { get; set; }

        /// <summary>
        /// 测试步骤列表，详见对应类
        /// </summary>
        public List<StepsItem> steps { get; set; }

        /// <summary>
        /// 产品名称
        /// </summary>
        public string product { get; set; }

        /// <summary>
        /// 模块名(测试集)
        /// </summary>
        public string suite { get; set; }

    }
    #endregion

    

    #region Quick Test Case
    public class QuickTestCase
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
}
