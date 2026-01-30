// Copyright (c) 2025 LiteTM. All rights reserved.
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// Author: JasonYao <yaozhikui@sina.com>

using Common;
using LiteTM.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace LiteTM.BLL
{
    public class TestSuiteOperation
    {

        /// <summary>
        /// 保存Test Suite到SQLite，原来的删除，用最新的覆盖
        /// </summary>
        /// <param name="sQLiteHelper"></param>
        /// <param name="dataGrid"></param>
        /// <param name="project"></param>
        /// <param name="build"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public static bool SaveTestSuiteToSQLite(SQLiteHelper sQLiteHelper, DataGridView dataGrid, string project, string build, string type, string suiteName, out List<QuickTestCase> sortedTestCases)
        {
            string sqliteSQL = "";
            var testCases = new List<QuickTestCase>();
            sortedTestCases = new List<QuickTestCase>();

            if (dataGrid == null || dataGrid.Rows.Count <= 0) { return false; }

            //先删除已有的suite
            sqliteSQL = string.Format("DELETE FROM test_suite WHERE project='{0}' and build='{1}' and test_type='{2}' and suite_name='{3}'", project, build, type, suiteName);
            try
            {
                sQLiteHelper.ExecuteNonQuery(sqliteSQL);
            }
            catch { return false; }


            for (int i = 0; i < dataGrid.Rows.Count; i++)
            {
                if (type.Contains("Quick"))
                {
                    var testCase = new QuickTestCase();

                    testCase.item = dataGrid.Rows[i].Cells[2].Value.ToString();
                    testCase.subItem = dataGrid.Rows[i].Cells[3].Value.ToString();
                    testCase.steps = dataGrid.Rows[i].Cells[4].Value.ToString();
                    testCase.expectedResult = dataGrid.Rows[i].Cells[5].Value.ToString();
                    testCase.testResult = "";
                    testCase.notes = dataGrid.Rows[i].Cells[7].Value.ToString();

                    if (string.IsNullOrEmpty(dataGrid.Rows[i].Cells[8].Value as string))
                    {

                        testCase.caseId = i.ToString();
                    }
                    else
                    {
                        testCase.caseId = dataGrid.Rows[i].Cells[8].Value.ToString();
                    }


                    //project, test_case中的caseId和test_type唯一定位
                    //string json = JsonConvert.SerializeObject(testCase);    
                    testCases.Add(testCase);
                }
            }

            sortedTestCases = testCases.OrderBy(tc => Convert.ToDouble(tc.caseId)).ToList();  //按照转换为double以后再排序


            try
            {
                string jsonCases = JsonConvert.SerializeObject(sortedTestCases);

                sqliteSQL = string.Format("INSERT INTO test_suite(project,build,test_cases,test_type,suite_name) VALUES('{0}','{1}','{2}','{3}','{4}')",
                                  project, build, jsonCases, type, suiteName);

                sQLiteHelper.ExecuteNonQuery(sqliteSQL);

            }
            catch { return false; }

            return true;
        }


        /// <summary>
        /// 保存Test Suite到SQLite，原来的删除，用最新的覆盖
        /// </summary>
        /// <param name="sQLiteHelper"></param>
        /// <param name="dataGrid"></param>
        /// <param name="project"></param>
        /// <param name="build"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public static bool SaveAsTestSuiteToSQLite(SQLiteHelper sQLiteHelper, DataGridView dataGrid, string project, string build, string type, string suiteName, out List<QuickTestCase> sortedTestCases, bool newSuite = false)
        {
            string sqliteSQL = "";
            var testCases = new List<QuickTestCase>();
            sortedTestCases = new List<QuickTestCase>();

            if (!newSuite &&(dataGrid == null || dataGrid.Rows.Count <= 0)) { return false; }

            //先删除已有的suite
            sqliteSQL = string.Format("SELECT id FROM test_suite WHERE project='{0}' and build='{1}' and test_type='{2}' and suite_name='{3}'", project, build, type, suiteName);
            try
            {
                var dataTable = sQLiteHelper.ExecuteDataset(sqliteSQL, null).Tables[0];

                if (dataTable.Rows.Count > 0)
                {
                    //已有同名suite，不能保存
                    return false;
                }
            }
            catch { return false; }


            for (int i = 0; i < dataGrid.Rows.Count; i++)
            {
                if (type.Contains("Quick"))
                {
                    var testCase = new QuickTestCase();

                    testCase.item = dataGrid.Rows[i].Cells[2].Value.ToString();
                    testCase.subItem = dataGrid.Rows[i].Cells[3].Value.ToString();
                    testCase.steps = dataGrid.Rows[i].Cells[4].Value.ToString();
                    testCase.expectedResult = dataGrid.Rows[i].Cells[5].Value.ToString();
                    testCase.testResult = "";
                    testCase.notes = dataGrid.Rows[i].Cells[7].Value.ToString();

                    if (string.IsNullOrEmpty(dataGrid.Rows[i].Cells[8].Value as string))
                    {

                        testCase.caseId = i.ToString();
                    }
                    else
                    {
                        testCase.caseId = dataGrid.Rows[i].Cells[8].Value.ToString();
                    }

                    testCases.Add(testCase);
                }
            }

            sortedTestCases = testCases.OrderBy(tc => Convert.ToDouble(tc.caseId)).ToList();  //按照转换为double以后再排序


            try
            {
                string jsonCases = JsonConvert.SerializeObject(sortedTestCases);

                sqliteSQL = string.Format("INSERT INTO test_suite(project,build,test_cases,test_type,suite_name) VALUES('{0}','{1}','{2}','{3}','{4}')",
                                  project, build, jsonCases, type, suiteName);

                sQLiteHelper.ExecuteNonQuery(sqliteSQL);

            }
            catch { return false; }

            return true;
        }



        /// <summary>
        /// Get Test Suite from SQLite
        /// </summary>
        /// <param name="sQLiteHelper"></param>
        /// <param name="dataGrid"></param>
        /// <param name="project"></param>
        /// <param name="build"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public static bool GetTestSuiteFromSQLite(SQLiteHelper sQLiteHelper, string project, string build, string type, out List<TestSuite<QuickTestCase>> testSuites)
        {
            testSuites = new List<TestSuite<QuickTestCase>>();

            string sqliteSQL = "";

            string whereSQL = string.Format("1==1");
            if (!string.IsNullOrEmpty(project))
            {
                whereSQL += string.Format(" and project = '{0}'", project);
            }
            if (!string.IsNullOrEmpty(type))
            {
                whereSQL += string.Format(" and test_type = '{0}'", type);
            }

            if (!string.IsNullOrEmpty(build))
            {
                whereSQL += string.Format(" and build = '{0}'", build);
            }
            //if (!string.IsNullOrEmpty(note))
            //{
            //    whereSQL += string.Format(" and JSON_EXTRACT(test_case, '$.notes') LIKE '%{0}%'", note);
            //}

            sqliteSQL = string.Format("SELECT id,project,build,test_cases,test_type,detail,statistics,creator,create_time,suite_name FROM test_suite WHERE {0}", whereSQL);


            var dataTable = sQLiteHelper.ExecuteDataset(sqliteSQL, null).Tables[0];

            if (dataTable.Rows.Count > 0)
            //&& !string.IsNullOrEmpty(dataTable.Rows[0][0].ToString()))
            {
                for (int i = 0; i < dataTable.Rows.Count; i++)
                {
                    var ts = new TestSuite<QuickTestCase>();
                    ts.id = dataTable.Rows[i][0].ToString();
                    ts.project = dataTable.Rows[i][1].ToString();
                    ts.build = dataTable.Rows[i][2].ToString();
                    ts.testCases = JsonConvert.DeserializeObject<List<QuickTestCase>>(dataTable.Rows[i][3].ToString());
                    ts.testType = dataTable.Rows[i][4].ToString();
                    ts.detail = dataTable.Rows[i][5].ToString();
                    ts.statistics = dataTable.Rows[i][6].ToString();
                    ts.suiteName = dataTable.Rows[i]["suite_name"].ToString();


                    testSuites.Add(ts);
                }

                //sortedTestCases = testCases.OrderBy(tc => Convert.ToDouble(tc.caseId)).ToList();  //按照转换为double以后再排序
                return true;
            }
            return false;

        }

        /// <summary>
        /// Clear 整个Test Suite
        /// </summary>
        /// <param name="sQLiteHelper"></param>
        /// <param name="project"></param>
        /// <param name="build"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public static bool ClearTestSuite(SQLiteHelper sQLiteHelper, string project, string type, string build)
        {
            string sqliteSQL = "";

            //先删除已有的suite
            sqliteSQL = string.Format("DELETE FROM test_suite WHERE project='{0}' and build='{1}' and test_type='{2}'", project, build, type);
            try
            {
                sQLiteHelper.ExecuteNonQuery(sqliteSQL);
                return true;
            }
            catch { return false; }
        }



        public static bool DelTestSuiteFromSQLite(SQLiteHelper sQLiteHelper, string project, string build, string type, string suiteName)
        {
            string sqliteSQL = string.Format("DELETE FROM test_suite WHERE project='{0}' and build='{1}' and test_type='{2}' and suite_name='{3}'", project, build, type, suiteName);
            try
            {
                sQLiteHelper.ExecuteNonQuery(sqliteSQL);
                return true;
            }
            catch { return false; }


        }
    }
}
