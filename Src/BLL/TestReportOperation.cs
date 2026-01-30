// Copyright (c) 2025 LiteTM. All rights reserved.
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// Author: JasonYao <yaozhikui@sina.com>


using Common;
using Newtonsoft.Json;
using LiteTM.Models;

namespace LiteTM.BLL
{
    public class TestReportOperation
    {
         /// <summary>
        /// 存测试报告内容至SQLite
        /// </summary>
        /// <param name="sQLiteHelper"></param>
        /// <param name="dataGrid"></param>
        /// <returns></returns>

        public static bool SaveQuickTestReportItemToSQLite(SQLiteHelper sQLiteHelper, string project, string build, string type, string jsonTestEnv,DataGridView dataGrid)
        {
            if (dataGrid == null || dataGrid.Rows.Count <= 0) { return false; }

            var testResult = new List<QuickTestResult>();          
            int reportId = 0;
            string sqliteSQL = string.Format("SELECT id FROM test_report WHERE project='{0}' and build='{1}' and test_type='{2}' and test_env='{3}'", project, build,type,jsonTestEnv);

            try
            {
                var dt = sQLiteHelper.ExecuteDataTable(sqliteSQL);
                
                if (dt != null && dt.Rows.Count > 0)
                {
                    var obj = dt.Rows[0][0];
                    if (obj != null && obj != DBNull.Value)
                    {
                        // 只有在非 null / 非 DBNull 时才调用 ToString 并传入 StringToInt
                        reportId = StringHelper.StringToInt(obj.ToString());
                        
                    }
                }
            }
            catch { return false; }

            for (int i = 0; i < dataGrid.Rows.Count; i++)
            {
                var resultItem = new QuickTestResult();

                //第一列是序号，不用管

                resultItem.item = dataGrid.Rows[i].Cells[1].Value.ToString();
                resultItem.subItem = dataGrid.Rows[i].Cells[2].Value.ToString();
                resultItem.steps = dataGrid.Rows[i].Cells[3].Value.ToString();
                resultItem.expectedResult = dataGrid.Rows[i].Cells[4].Value.ToString();
               
                if (string.IsNullOrEmpty(dataGrid.Rows[i].Cells[5].Value as string))
                {
                    resultItem.testResult = "";
                }
                else
                {
                    resultItem.testResult = dataGrid.Rows[i].Cells[5].Value.ToString();
                }

                if (string.IsNullOrEmpty(dataGrid.Rows[i].Cells[6].Value as string))
                {
                    resultItem.notes = "";
                }
                else
                {
                    resultItem.notes = dataGrid.Rows[i].Cells[6].Value.ToString();
                }               

                if (string.IsNullOrEmpty(dataGrid.Rows[i].Cells[7].Value as string))
                {
                    resultItem.caseId = "";
                }
                else
                {
                    resultItem.caseId = dataGrid.Rows[i].Cells[7].Value.ToString(); 
                }
                                
                testResult.Add(resultItem);              
            }

            try
            {
                string jsonResult = JsonConvert.SerializeObject(testResult);  //以Json格式存入数据库               
                                                                              //int id = StringHelper.StringToInt(reportItem.id);
                sqliteSQL = string.Format("UPDATE test_report SET test_env='{0}',test_result='{1}' WHERE id={2}", jsonTestEnv, jsonResult, reportId);

                sQLiteHelper.ExecuteNonQuery(sqliteSQL);

            }
            catch { return false; }
            return true;
        }

        /// <summary>
        /// 存Test Report至SQLite,其实就是更新Report的测试环境
        /// </summary>
        /// <param name="sQLiteHelper"></param>
        /// <param name="dataGrid"></param>
        /// <returns></returns>

        public static bool SaveQuickTestReportToSQLiteById(SQLiteHelper sQLiteHelper, string project, string build, string type, string jsonTestEnv, string reportId)
        {
            string sqliteSQL = "";

            if (string.IsNullOrEmpty(reportId))
            {
                return false;
            }

            try
            {
                int id = StringHelper.StringToInt(reportId);

                //更新测试报告的测试环境
                sqliteSQL = string.Format("UPDATE test_report SET test_env='{0}' WHERE id={1}", jsonTestEnv, id);
                sQLiteHelper.ExecuteNonQuery(sqliteSQL);
                return true;

            }
            catch { return false; }            
        }

        /// <summary>
        /// 新建测试报告至SQLite
        /// </summary>
        /// <param name="sQLiteHelper"></param>
        /// <param name="project"></param>
        /// <param name="build"></param>
        /// <param name="type"></param>
        /// <param name="jsonTestEnv"></param>
        /// <returns></returns>
        public static bool NewQuickTestReportToSQLite(SQLiteHelper sQLiteHelper, string project, string build, string type, string jsonTestEnv)
        {
            string sqliteSQL = "";

            sqliteSQL = string.Format("SELECT id FROM test_report WHERE project='{0}' and build='{1}' and test_type='{2}' and test_env='{3}' ", project, build, type, jsonTestEnv);

            try
            {
                var dt = sQLiteHelper.ExecuteDataTable(sqliteSQL);

                if (dt != null && dt.Rows.Count > 0)
                {
                    //已经存在该测试报告，不能新增
                    return false;
                }
                else
                {
                    //新增测试报告

                    sqliteSQL = string.Format("INSERT INTO test_report(project,test_env,build,test_type) VALUES('{0}','{1}','{2}','{3}')", project, jsonTestEnv, build, type);
                    try
                    {
                        sQLiteHelper.ExecuteNonQuery(sqliteSQL);
                        return true;
                    }
                    catch { return false; }
                }
            }
            catch { return false; }           
        }

        public static bool DeleteQuickTestReportFromSQLite(SQLiteHelper sQLiteHelper, string project, string build, string type, string jsonTestEnv)
        {
            string sqliteSQL = "";

            sqliteSQL = string.Format("SELECT id FROM test_report WHERE project='{0}' and build='{1}' and test_type='{2}' ", project, build, type);

            try
            {
                var dt = sQLiteHelper.ExecuteDataTable(sqliteSQL);

                if (dt != null && dt.Rows.Count > 0)
                {
                    var obj = dt.Rows[0][0];
                    if (obj != null && obj != DBNull.Value)
                    {
                        // 只有在非 null / 非 DBNull 时才调用 ToString 并传入 StringToInt
                        int reportId = StringHelper.StringToInt(obj.ToString());
                        sqliteSQL = string.Format("DELETE FROM test_report WHERE id={0}", reportId);

                        sQLiteHelper.ExecuteNonQuery(sqliteSQL);
                    }

                }

            }
            catch { return false; }
            return true;
        }

        /// <summary>
        /// 根据project，build 和 test type 获取test report
        /// </summary>
        /// <param name="sQLiteHelper"></param>
        /// <param name="project"></param>
        /// <param name="build"></param>
        /// <param name="dataGrid"></param>
        /// <returns></returns>
        public static bool GetQuickTestReport(SQLiteHelper sQLiteHelper, string project, string build, string type, out List<TestReport<QuickTestResult>>  testReports)
        {
            testReports = new List<TestReport<QuickTestResult>>();

            //使用 CAST 函数进行类型转换，确保小数按照数学意义上的数值大小进行正确排序，而不是按照字符串的字典序排列
            //string sqliteSQL = string.Format("SELECT id,test_result FROM test_report WHERE project='{0}' and build='{1}' and test_type='{2}' ORDER BY CAST(JSON_EXTRACT(test_result,'$.caseId') AS REAL) ASC",
            //               project, build,type);
            string sqliteSQL = string.Format("SELECT * FROM test_report WHERE project='{0}' and build='{1}' and test_type='{2}'",
                           project, build, type);

            try
            {
                var dataTable = sQLiteHelper.ExecuteDataset(sqliteSQL, null).Tables[0];

                if (dataTable.Rows.Count > 0)
                {
                    for (int i = 0; i < dataTable.Rows.Count; i++)
                    {  
                        var tr= new TestReport<QuickTestResult>();
                        tr.id= dataTable.Rows[i][0].ToString();
                        tr.project= dataTable.Rows[i][1].ToString();
                        tr.build=dataTable.Rows[i][2].ToString();
                        tr.testEnv = dataTable.Rows[i][3].ToString();
                        tr.testType = dataTable.Rows[i][4].ToString();
                        tr.testResult = JsonConvert.DeserializeObject<List<QuickTestResult>>(dataTable.Rows[i][5].ToString());
                        tr.tester = dataTable.Rows[i][6].ToString();
                        tr.testTime = dataTable.Rows[i][7].ToString();
                        tr.testStatus = dataTable.Rows[i][8].ToString();
                        tr.testStat = dataTable.Rows[i][9].ToString();

                        testReports.Add(tr);                                              
                    }
                }
            }
            catch { return false; }
            return true;
        }
    }
}
