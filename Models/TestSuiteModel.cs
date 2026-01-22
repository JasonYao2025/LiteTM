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
    #region Test Suite,采用泛型定义，实例化的时候，把T替换成对应的实体类
    public class TestSuite<T>
    {
        // <summary>
        /// Test Suite Id
        /// </summary>
        public string id { get; set; }
        /// <summary>
        /// 产品/项目名
        /// </summary>
        public string project { get; set; }
        /// <summary>
        /// Build
        /// </summary>
        public string build { get; set; }

        /// <summary>
        /// 测试用例List
        /// </summary>
        public List<T> testCases { get; set; } 

        /// <summary>
        /// 测试类型
        /// </summary>
        public string testType { get; set; }

        /// <summary>
        /// 详情
        /// </summary>
        public string detail { get; set; }
              
        /// <summary>
        /// 统计
        /// </summary>
        public string statistics { get; set; }

        /// <summary>
        /// 套件名
        /// </summary>
        public string suiteName { get; set; }

    }
    #endregion
}
