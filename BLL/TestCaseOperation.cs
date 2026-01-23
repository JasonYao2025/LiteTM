// Copyright (c) 2025 LiteTM. All rights reserved.
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// Author: JasonYao <yaozhikui@sina.com>


using Common;
using LiteTM.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NPOI.HPSF;
using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.SS.Formula.Functions;
using Org.BouncyCastle.Utilities.Zlib;
using System;
using System.Collections.Generic;
using System.DirectoryServices.ActiveDirectory;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Markup;
using static NPOI.HSSF.Util.HSSFColor;
using static System.ComponentModel.Design.ObjectSelectorEditor;

namespace LiteTM.BLL
{
    public class TestCaseOperation
    {
       #region 获取Test Case

        public static bool GetTestCaseFromSQLite(SQLiteHelper sQLiteHelper, string project, string type, string module, string note,out List<QuickTestCase> sortedTestCases)
        {
            var testCases = new List<QuickTestCase>();
            sortedTestCases = null;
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
            //if (!string.IsNullOrEmpty(module))
            //{
            //    whereSQL += string.Format(" and module = '{0}'", module);
            //}
            //if(!string.IsNullOrEmpty(note))
            //{
            //    whereSQL += string.Format(" and JSON_EXTRACT(test_case, '$.notes') LIKE '%{0}%'", note);
            //}         

            sqliteSQL = string.Format("SELECT test_case FROM test_case WHERE {0}", whereSQL);


            var dataTable = sQLiteHelper.ExecuteDataset(sqliteSQL, null).Tables[0];

            if (dataTable.Rows.Count == 1)
            //&& !string.IsNullOrEmpty(dataTable.Rows[0][0].ToString()))
            {
                //for(int i = 0; i < dataTable.Rows.Count; i++)
                //{
                testCases = JsonConvert.DeserializeObject<List<QuickTestCase>>(dataTable.Rows[0][0].ToString());

                for (int i = testCases.Count - 1; i >= 0; i--)
                {
                    if (!string.IsNullOrEmpty(module))
                    {
                        if (testCases[i].item == module)
                        {
                            continue;
                        }
                        else
                        {
                            testCases.RemoveAt(i);
                        }
                    }
                }

                for (int i = testCases.Count - 1; i >= 0; i--)
                {
                    if (!string.IsNullOrEmpty(note))
                    {
                        if (testCases[i].notes.Contains(note))
                        {
                            continue;
                        }
                        else
                        {
                            testCases.RemoveAt(i);
                        }
                    }
                }

                //}

                sortedTestCases = testCases.OrderBy(tc => Convert.ToDouble(tc.caseId)).ToList();  //按照转换为double以后再排序
                return true;
            }
            return false;
        }     


        public static bool GetTestCaseFromSQLite(SQLiteHelper sQLiteHelper, string project,out List<string> jsonTestCases)
        {   
            jsonTestCases = new List<string>();
            string sqliteSQL = string.Format("SELECT test_case FROM test_case WHERE project='{0}'", project);
            var dataTable = sQLiteHelper.ExecuteDataset(sqliteSQL, null).Tables[0];

            if (dataTable.Rows.Count > 0)
            //&& !string.IsNullOrEmpty(dataTable.Rows[0][0].ToString()))
            {
                for (int i = 0; i < dataTable.Rows.Count; i++)
                {
                    jsonTestCases.Add(dataTable.Rows[i][0].ToString());                   

                }
                return true;
            }
            return false;
        }

        #endregion


        public static bool GetTestModuleFromSQLite(SQLiteHelper sQLiteHelper, string project, string type, out Dictionary<string, string> modules)
        {

            modules = new Dictionary<string, string>();

            string sqliteSQL = string.Format("SELECT test_case FROM test_case WHERE project='{0}' and test_type='{1}'", project, type);
            //string sqliteSQL = string.Format("SELECT JSON_EXTRACT(test_case, '$.item') as module FROM test_case WHERE project='{0}' and test_type='{1}'", project, type);
            var dataTable = sQLiteHelper.ExecuteDataset(sqliteSQL, null).Tables[0];

            if (dataTable.Rows.Count > 0)
            {
                for (int i = 0; i < dataTable.Rows.Count; i++)  //每一行是一个json数组，其实一个project和type只有一行
                {
                    var cases = JsonConvert.DeserializeObject<List<QuickTestCase>>(dataTable.Rows[i][0].ToString());
                    foreach (var testCase in cases)
                    {
                        var moduleName = testCase.item;
                        if (!modules.ContainsKey(moduleName))
                        {
                            modules.Add(moduleName, moduleName);
                        }
                    }                    
                }
                return true;
            }
            return false;
        }


        /// <summary>
        /// 删除当前project和type的所有case，然后重新insert
        /// </summary>
        /// <param name="sQLiteHelper"></param>
        /// <param name="dataGrid"></param>
        /// <param name="project"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public static bool SaveQuickTestCaseToSQLite(SQLiteHelper sQLiteHelper, DataGridView dataGrid, string project, string type,out List<QuickTestCase> sortedTestCases)
        {
            var testCases = new List<QuickTestCase>();
            sortedTestCases = null;

            if (dataGrid == null || dataGrid.Rows.Count <= 0) { return false; }

            string sqliteSQL = string.Format("SELECT test_case FROM test_case WHERE project='{0}' AND test_type='{1}'", project, type);
            var dataTable = sQLiteHelper.ExecuteDataset(sqliteSQL, null).Tables[0];

            if (dataTable.Rows.Count > 0)
            {
                sqliteSQL = string.Format("DELETE FROM test_case WHERE project='{0}' AND test_type='{1}'", project, type);

                try
                {
                    sQLiteHelper.ExecuteNonQuery(sqliteSQL);
                }
                catch { return false; }
            }

          
            //再逐行插入
            for (int i = 0; i < dataGrid.Rows.Count; i++)
            {
                
                var testCase = new QuickTestCase();

                testCase.item = dataGrid.Rows[i].Cells[2].Value.ToString();
                testCase.subItem = dataGrid.Rows[i].Cells[3].Value.ToString();
                testCase.steps = dataGrid.Rows[i].Cells[4].Value.ToString();
                testCase.expectedResult = dataGrid.Rows[i].Cells[5].Value.ToString();
                testCase.testResult = "";
                testCase.notes = dataGrid.Rows[i].Cells[6].Value.ToString();

                //重新赋值caseId                  
                testCase.caseId = i.ToString();     

                testCases.Add(testCase);
            }

            //project, test_case中的caseId和test_type唯一定位
            string json = JsonConvert.SerializeObject(testCases);
            sqliteSQL = string.Format("INSERT INTO test_case(project,test_case,test_type) VALUES('{0}','{1}','{2}')",project, json, type);

            try
            {
                sQLiteHelper.ExecuteNonQuery(sqliteSQL);
                sortedTestCases = testCases.OrderBy(tc => Convert.ToDouble(tc.caseId)).ToList();  //按照转换为double以后再排序

                return true;
            }
            catch { return false; }
            
        }


        /// <summary>
        /// 存DataGridView至SQLite，这个方法给导入test case用，先删除所有该project和type的case，然后给每个新case，CaseId,最后insert
        /// </summary>
        /// <param name="sQLiteHelper"></param>
        /// <param name="dataGrid"></param>
        /// <returns></returns>

        public static bool ImportQuickTestCaseToSQLite(SQLiteHelper sQLiteHelper, List<QuickTestCase> testCases, string project, string type)
        {
            
            if (testCases == null || testCases.Count <= 0) { return false; }

            string sqliteSQL = string.Format("SELECT test_case FROM test_case WHERE project='{0}' AND test_type='{1}'", project,type);
            var dataTable = sQLiteHelper.ExecuteDataset(sqliteSQL, null).Tables[0];

            if (dataTable.Rows.Count > 0)
            {
                sqliteSQL= string.Format("DELETE FROM test_case WHERE project='{0}' AND test_type='{1}'", project, type);

                try
                {
                    sQLiteHelper.ExecuteNonQuery(sqliteSQL);
                }
                catch { return false; }
            }
            
            //foreach (var testCase in testCases) 
            //{
                string json = JsonConvert.SerializeObject(testCases);
                sqliteSQL = string.Format("INSERT INTO test_case(project,test_case,test_type) VALUES('{0}','{1}','{2}')", project, json, type);


            try
            {
                sQLiteHelper.ExecuteNonQuery(sqliteSQL);
                return true;
            }
            catch { return false; }
            //}        

            
        }

        public static int GetQuickTestCaseNumberFromSQLite(SQLiteHelper sQLiteHelper, string project, string type)
        {           
            var testCases = new List<QuickTestCase>();
            string sqliteSQL = string.Format("SELECT test_case FROM test_case WHERE project='{0}' AND test_type='{1}'", project, type);
            var dataTable = sQLiteHelper.ExecuteDataset(sqliteSQL, null).Tables[0];

            if (dataTable.Rows.Count ==1)
            {
                testCases = JsonConvert.DeserializeObject<List<QuickTestCase>>(dataTable.Rows[0][0].ToString());
                return testCases.Count;
            }
            else
            {
                return 0;
            }
        }


        /// <summary>
        /// 单个DataGridView保存至SQLite，这个方法一定有CaseId，导入采用另外一个方法
        /// </summary>
        /// <param name="sQLiteHelper"></param>
        /// <param name="dataGrid"></param>
        /// <returns></returns>

        public static bool SaveTestCasesToSQLiteAfertInert(SQLiteHelper sQLiteHelper, DataGridView dataGrid, string project, string type)
        {
            var testCases = new List<QuickTestCase>();
                     
            if(dataGrid.Rows.Count <= 0 || dataGrid==null) { return false; }

            //再逐行插入或者更新
            foreach (DataGridViewRow dataGridRow in dataGrid.Rows)
            {
                var testCase = new QuickTestCase();

                testCase.item = dataGridRow.Cells[2].Value.ToString();  //0是checkbox；1是序号
                testCase.subItem = dataGridRow.Cells[3].Value.ToString();
                testCase.steps = dataGridRow.Cells[4].Value.ToString();
                testCase.expectedResult = dataGridRow.Cells[5].Value.ToString();
                testCase.testResult = "";
                testCase.notes = dataGridRow.Cells[6].Value.ToString();
                testCase.caseId = dataGridRow.Cells[7].Value.ToString();

                testCases.Add(testCase);
            }

            try
            {
                string json = JsonConvert.SerializeObject(testCases);
                string sqliteSQL = string.Format("UPDATE test_case SET test_case='{0}' WHERE project='{1}' and test_type='{2}'", json, project,  type);
                sQLiteHelper.ExecuteNonQuery(sqliteSQL);
                return true;
            }
            catch { return false; }

            
        }

        /// <summary>
        /// 暂时不用
        /// </summary>
        /// <param name="sQLiteHelper"></param>
        /// <param name="dataGrid"></param>
        /// <param name="project"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public static bool DeleteAllTestCaseFromSQLite(SQLiteHelper sQLiteHelper, DataGridView dataGrid, string project, string type)
        {
            if (dataGrid.Rows.Count <= 0)
            {
                string sqliteSQL = string.Format("DELETE FROM test_case WHERE project='{0}' and test_type='{1}'", project, type);
                try
                {
                    sQLiteHelper.ExecuteNonQuery(sqliteSQL);
                    return true;
                }
                catch { return false; }

            }

            return false;
        }

        /// <summary>
        /// 按照project，testType和caseId列表删除测试用例
        /// </summary>
        /// <param name="sQLiteHelper"></param>
        /// <param name="project"></param>
        /// <param name="testType"></param>
        /// <param name="idsToDelete"></param>
        /// <returns></returns>
        public static bool DeleteTestCasesByIds(SQLiteHelper sQLiteHelper, DataGridView dataGrid,string project, string testType, List<string> idsToDelete)
        {
            var testCases = new List<QuickTestCase>();

            if (idsToDelete == null || idsToDelete.Count == 0)
            {
                return false;
            }
            foreach (DataGridViewRow row in dataGrid.Rows)
            {
                string caseId = row.Cells[7].Value.ToString();
                if (idsToDelete.Contains(caseId))
                {
                    dataGrid.Rows.RemoveAt(row.Index);
                }
            }

            //remove以后，重新构建testCases列表
            foreach (DataGridViewRow dataGridRow in dataGrid.Rows) 
            {          

                var testCase = new QuickTestCase();

                testCase.item = dataGridRow.Cells[2].Value.ToString();  //0是checkbox；1是序号
                testCase.subItem = dataGridRow.Cells[3].Value.ToString();
                testCase.steps = dataGridRow.Cells[4].Value.ToString();
                testCase.expectedResult = dataGridRow.Cells[5].Value.ToString();
                testCase.testResult = "";
                testCase.notes = dataGridRow.Cells[6].Value.ToString();
                testCase.caseId = dataGridRow.Cells[7].Value.ToString();

                testCases.Add(testCase);               
            }

            try
            {
                //string sqliteSQL = string.Format("DELETE FROM test_case  WHERE project='{0}' and test_type='{1}' and JSON_EXTRACT(test_case, '$.caseId') ='{2}'",
                //           project, testType, id);
                string json = JsonConvert.SerializeObject(testCases);
                string sqliteSQL = string.Format("UPDATE test_case SET test_case='{0}' WHERE project='{1}' and test_type='{2}'", json, project, testType);
                sQLiteHelper.ExecuteNonQuery(sqliteSQL);
                return true;
            }
            catch { return false; }   

        }
        
    }
}
