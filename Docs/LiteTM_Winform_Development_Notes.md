## 一、整体架构

整体架构采用MVC来实现。

多语言



Winform

Winform+WebAPI

Web+WebAPI

数据共享，teamwork怎么做？



Excel, Xmind <----> Json

DataGridView<-----> Json<-----> SQLite

​          

.NET 项目中使用 System.Data.SQLite，可能需要安装以下 NuGet 包：

```
System.Data.SQLite
System.Data.SQLite.Core
SourceGear.sqlite3      
```

​                      



## 二、需求

测试用例库（基础资产） → 测试套件（静态分类） → 测试计划（动态组织） → 测试执行 → 测试报告（结果产出）



### 2.1 产品管理模块

- 产品的增删改查，产品有版本
- 产品模块的增删改查

### 2.2 测试管理模块

- 测试计划管理  

- 测试执行管理

- 测试报告

  - 导入要测试的用例

  - 填写配置信息，包括Device类型，Mode，FW版本信息

  - Bug标题： [Product]-[Module]-[Device]-[随机]

  - Bug环境信息：

    ```
    【测试环境】：
    Web：https://dev-crane.workxconnect.cn/  v1.8.2
    R390 Firmware：VIA_Mobile360_R390_STD_OTA_v0.1.2_20250807
    APP：v1.3.9_CWorkXFlutter.apk
    【详情】：
    
    ```

    


### 2.3 测试用例管理模块



- 测试suite

```
[
 {                                                 # XMind画布（Sheet)列表
   "name": "我是产品名",                             # 产品名称
   "details": null,                                 # 产品摘要
   "testcase_list": [],                             # 用例列表
   "sub_suites": [                                  # 用例集列表
      {
         "name": "我是模块名(测试集1)",                  # 用例集1名称（模块名）
         "details": null,                             # 用例集摘要
         "testcase_list": [... ]                          # 用例列表
	     "sub_suites":[],
	     "statistics":
	         {
	            "case_num":3,
	            "non_execution":3,
	            "pass":0,
	            "failed":0,
	            "blocked":0,
	            "skipped":0
	         }
	   }
	]
	"statistics":
	{
	"case_num":3,
	"non_execution":3,
	"pass":0,
	"failed":0,
	"blocked":0,
	"skipped":0
	}
  }
]
```

测试用例库

- 来源：Excel，程序添加，xmind
- 字段：

```
[
  {                                          # 测试用例
    "name": "测试用例1",                       # 用例标题
    "version": 1,                            # 用例版本
    "summary": "测试用例1",                    # 用例摘要
    "preconditions": "前置条件",               # 前置条件
    "execution_type": 1,                      # 用例执行类型（1：手动、2：自动）
    "importance": 1,                          # 优先级（1：高、2：中、3：低）
    "estimated_exec_duration": 3,             # 预计执行时间（分钟）
    "status": 7,    # 用例状态（1：草稿、2：待评审、3：评审中、4：重做、5、废弃、6：feature、7：终稿）
    "result":2,                               #0-未执行，1-通过，2-失败，3-阻塞，4-忽略
    "steps": [                                # 测试步骤列表
        {
            "step_number": 1,                     # 编号
            "actions": "测试步骤1",                 # 步骤内容
            "expectedresults": "预期结果1",         # 预期结果
            "execution_type": 1,                    # 执行类型（1：手动，2：自动）
		    "result":2 
        }, 
        {
            "step_number": 2, 
            "actions": "测试步骤2", 
            "expectedresults": "预期结果2", 
            "execution_type": 1,
            "result":1 
        }
    ], 
    "product": "我是产品名",                          # 产品名称
    "suite": "我是模块名(测试集1)"                     # 测试集（模块名）
  } 
]
```



不同的case类型用不同的实体类：

#### 2.3.1 Quick Test

Quick tes分为for Device和for Web两类，column的数目和命名都一样；case存为json格式，其中caseId为string型，不过在代码里面计算采用double类型，前插和后插的时候，拿最近的两个caseId计算生成一个小数，这样case可以直接插入，不用挪动其他case。DataGridView里面按照caseId的大小排序，在SQL语句里面要先转换，如下面的语句，排序直接转换成SQLite里面的real格式。

```sql
SELECT * FROM test_case WHERE JSON_EXTRACT(test_case, '$.caseId') = '3.75'; //数据库函数JSON_EXTRACT操作json比较方便

SELECT id,test_result FROM test_report_detail WHERE project='Serverful' and build='1.9.0.1' and test_type='WebQuickTest' ORDER BY CAST(JSON_EXTRACT(test_result, '$.caseId') AS REAL) ASC 
//CAST(JSON_EXTRACT(test_result, '$.caseId') AS REAL) 使用 CAST 函数进行类型转换
，确保小数按照数学意义上的数值大小进行正确排序，而不是按照字符串的字典序排列
```



#### 2.3.2 Detail Test



## 三、数据库操作

### 3.1 删除数据

```sql
-- 1. 删除表中所有数据
DELETE FROM 表名;

-- 2. 重置自增序列
UPDATE sqlite_sequence SET seq = 0 WHERE name = '表名';
```

### 3.2 动态查询

```sql
SELECT count(*) 
FROM test_report 
WHERE 1=1  
AND (@project IS NULL OR project = @project)  
AND (@build IS NULL OR build = @build)  
AND (@test_type IS NULL OR test_type = @test_type)
```



## 四、C#知识升级

### 4.1 链式写法

链式编程（Fluent API）在C#中广泛应用于以下场景，通过连续调用方法实现代码流式操作：

------

#### 1. ‌**对象构建与配置**‌

设备数据采集‌：通过链式调用连续设置参数和执行操作。

```c#
var device = new Device().Connect().CollectData().ProcessResults().Export();
```

UI组件初始化‌：简化控件属性设置。

```c#
var button = new Button() .SetText("点击") .SetEnabled(true) .SetBackgroundColor(Color.Blue);
```

------

#### 2. ‌**数据处理与查询**‌

LINQ 查询：链式操作实现复杂查询。

```c#
var results = context.Employees.Where(e => e.Age > 30).OrderBy(e => decimal.Parse(e.caseId)).Select(e => e.FirstName);
```

集合操作：如 List<T>的链式方法。

```c#
var names = new List<string> { "Alice", "Bob" }.Add("Charlie").Sort().Distinct();
```

------

#### 3. ‌**接口与多态实现**‌

接口测试‌：通过链式调用验证行为。

```c#
var result = new CheckResult() .CheckName()  .CheckAge() .GetCheckResult();
```

------

#### 4. ‌**空安全操作**‌

空传播链式调用：安全访问嵌套属性。

```c#
var name = user?.Profile?.Name ?? "匿名";
```

------

#### 5. ‌**建造者模式**‌

复杂对象构建：逐步设置属性。

```c#
var builder = new ReportBuilder().SetTitle("月度报告").AddSection("收入分析").AddSection("成本分析").Generate();
```

------

#### 6. ‌**日志与回调**‌

日志记录：链式设置日志级别。

```c#
var logger = new Logger().SetLevel(LogLevel.Debug).AddFileOutput("log.txt").AddConsoleOutput();
```

------

#### 7. ‌**流式接口设计**‌

API 设计：提供流畅的用户交互。

```c#
var api = new ApiService().SetEndpoint("https://api.example.com").SetTimeout(30).Authenticate("token");
```

------

> ‌**总结**‌：链式编程适用于对象构建、数据处理、接口测试、空安全操作和复杂对象构建等场景，通过连续调用方法实现代码流式操作，提升可读性和简洁性。



### 4.2 泛型

声明的时候用T来指代，实例化的时候用具体的数据类型来替代，比如下面的类声明。

```c#
  //声明的时候，类后面要带<T>, 否认 List<T> testCases  这边会报错
  public class TestSuite<T>
  {      
      public string id { get; set; }     
      public List<T> testCases { get; set; } 
      ......
  }
  
 实例化类的时候，T换成具体的实体类 QuickTestCase
 List<TestSuite<QuickTestCase>> TestSuites;  
 同样，类里面的List中的T也换成具体的实体类：
 List<QuickTestCase> testCases
```



**应用：**测试类型不同，定义不同的实体类。

**存入数据表：**序列化成json存入数据表：如test suite中的test case；test report中test result。

**读取数据表：**反序列化json并转变成List<T>显示到DataGridView





### Issue1：复制DataGridViewRow错误

将一个已经属于某个DataGridView控件的行添加到另一个DataGridView控件时，会引发异常。

```c#
//这是因为DataGridView控件的行对象是与特定控件绑定的，不能直接在另一个控件中使用。 这么写会报错targetDgvTestCase.Rows.Add(row);
//解决办法：克隆行对象，以下4行实现
//DataGridViewRow clonedRow = (DataGridViewRow)row.Clone();

//// 将数据从原始行复制到克隆行
//foreach (DataGridViewCell cell in row.Cells)
//{
//    clonedRow.Cells[cell.ColumnIndex].Value = cell.Value;
//}
//// 添加克隆行到目标DataGridView
//targetDgvTestCase.Rows.Add(clonedRow);
```



### Issue2： 从test suite移出测试用例会出错

因为调用了Remove以后，dgvTestSuite.Rows.Count总数就变少了 

```c#
//foreach (DataGridViewRow row in dgvTestSuite.Rows)
 //{
 //    if (row.Cells["rowSelect"].Value != null && (bool)row.Cells["rowSelect"].Value)
 //    {
 //        dgvTestSuite.Rows.Remove(row);
 //        totalRemoved++;
 //    }
 //}
```

 //反向遍历以避免索引问题，如果是正序调用了Remove会导致DataGridView的长度发生变化从而跳过某些行

```c#
 for (int i = dgvTestSuite.Rows.Count - 1; i >= 0; i--)
 {
     var row = dgvTestSuite.Rows[i];
     if (row.Cells["rowSelect"].Value != null && (bool)row.Cells["rowSelect"].Value)
     {
         dgvTestSuite.Rows.RemoveAt(i);
         totalRemoved++;
     }
 }
```



### Issue3： 导入以后会有重复的test case

因为导入的时候，CaseId为空，系统认为是新case，直接用了插入操作。

如果是导入case，询问是否真的导入，原有的case会被全部覆盖掉？

方法中处理：先全部删除当前项目和测试类型的case，然后再插入操作



### Issue4：test case可以拖动

要设置成可以拖动

```c#
 this.dgvTestCase.AllowDrop = true;
 this.dgvTestCase.Dock = DockStyle.Fill;
 this.dgvTestCase.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
 this.dgvTestCase.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
 this.dgvTestCase.MultiSelect = true;
```

然后在MouseDown，MouseMove，DragOver里面处理，见test case的移动。一次可能会有多次移动，所以移动以后，caseId全部重新编号，而不是采用插入那种处理方式了。

### Issue5：DataGridView cell内容和显示不同

在CellFormatting里面处理 ，同样测试结果，比如Fail，Pass设置不同颜色，也在这个里面处理

```c#
private void dgvTestReport_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
 {
            if (e.ColumnIndex == 3) // 目标显示列
            {
                if (e.Value != null)     
                {
                    // 自定义转换逻辑
                    e.Value = TestConfigOperation.GetStringFromJson(e.Value.ToString());  // 转换为可读string
                    e.FormattingApplied = true; // 标记已处理

                }
             }
             
             if (e.ColumnIndex == 4) // 目标显示列
            {
              if (e.Value != null && e.Value.ToString() == "Fail")
              {
                e.CellStyle.ForeColor = Color.Red; // 文字颜色为红色
              }
            }
}
```



### Issue6:  按照名称首字母排序

```
 // 按module排序（不区分大小写，汉字按拼音首字母）
 sortedModules = modules.OrderBy(kv =>
 {
     var name = kv.Key ?? string.Empty;
     if (string.IsNullOrEmpty(name)) return string.Empty;
     var key = StringHelper.GetFirstPinyin(name) ?? string.Empty;
     return key.ToUpperInvariant();
 })
    .ToDictionary(kv => kv.Key, kv => kv.Value);
```



## 五、制作安装包

https://blog.csdn.net/u013488847/article/details/83348422  自定义安装包制作

‌版本升级‌：要实现软件的自动升级，需要确保新版本的 Upgrade Code 与旧版本相同，同时 Product Code 不同。
‌版本控制‌：确保新版本的 Version 比旧版本大，以触发升级机制。
‌唯一性‌：每个版本的 Product Code 必须唯一，而 Upgrade Code 在同一软件的不同版本间保持一致。



## 六、开源相关

选定协议后，记得在项目根目录添加 LICENSE 文件，并在源码文件头注明版权和许可信息。

```JavaScript
// Copyright (c) 2025 LiteTM. All rights reserved.
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// Author: JasonYao <yaozhikui@sina.com>
```

