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
  
    public class TestType
    {
        public string Name { get; set; }

        public string Notes { get; set; }
    }


    /// <summary>
    /// Device类型和Mode
    /// </summary>
    public class DeviceMode
    {
        public string Name { get; set; }
        public string Mode { get; set; }
    }


    /// <summary>
    /// Site及其URL
    /// </summary>
    public class TestSite
    {
        public string Name { get; set; }
        public string URL { get; set; }
    }
}
