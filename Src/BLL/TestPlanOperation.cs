// Copyright (c) 2025 LiteTM. All rights reserved.
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// Author: JasonYao <yaozhikui@sina.com>

using Common;
using LiteTM.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Markup;

namespace LiteTM.BLL
{
    public class TestPlanOperation
    {   

        public static bool GetTestPlanFromSQLite(SQLiteHelper sQLiteHelper, out Dictionary<string, List<string>> testPlans)
        {
            testPlans = new Dictionary<string, List<string>>();

            string sqliteSQL = string.Format("SELECT name FROM project where status='{0}'", "On-going");
            try
            {
                var dataTable = sQLiteHelper.ExecuteDataset(sqliteSQL, null).Tables[0];

                var originProjects = new Dictionary<string, string>();
                var cleanProjects = new Dictionary<string, string>();
                if (dataTable.Rows.Count > 0 && !string.IsNullOrEmpty(dataTable.Rows[0][0].ToString()))
                {
                    for (int i = 0; i < dataTable.Rows.Count; i++)
                    {
                        string projectName = dataTable.Rows[i][0].ToString();
                        originProjects.Add(i.ToString(), projectName);
                    }

                    DictionaryHelper.CleanDictionary(originProjects, out cleanProjects); //去重，去空


                    // 按 英文首字母 / 汉字拼音首字母 排序（不区分大小写）
                    var sortedProjects = cleanProjects
                        .OrderBy(kv =>
                        {
                            var name = kv.Value ?? string.Empty;
                            if (string.IsNullOrEmpty(name)) return string.Empty;
                            // 使用已有的工具将汉字转换为拼音首字母序列，英文字符保持不变
                            var key = StringHelper.GetFirstPinyin(name) ?? string.Empty;
                            return key.ToUpperInvariant();
                        })
                        .ToList();

                    foreach (var project in sortedProjects)
                    {
                        List<string> builds = new List<string>();
                        sqliteSQL = string.Format("SELECT build FROM project WHERE name='{0}' ORDER BY build DESC", project.Value);
                        var dt = sQLiteHelper.ExecuteDataset(sqliteSQL, null).Tables[0];
                        for (int j = 0; j < dt.Rows.Count; j++)
                        {
                            string projectBuild = dt.Rows[j][0].ToString();
                            builds.Add(projectBuild);

                        }
                        testPlans.Add(project.Value, builds);
                    }
                }


                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }


        /// <summary>
        /// 保存test environment，包括更新和新建
        /// </summary>
        /// <param name="sQLiteHelper"></param>
        /// <param name="project"></param>
        /// <returns></returns>
        public static bool SaveTestEnvironmentToSQLite(SQLiteHelper sQLiteHelper, string project, string build, string type, string jsonTestEnv)
        {
            string sqliteSQL = "";
            bool isNew = true;
            if (project == null) { return false; }

            sqliteSQL = string.Format("SELECT count(*) FROM test_report WHERE project='{0}' and build='{1}' and test_type='{2}'", project, build, type);

            try
            {
                var dt = sQLiteHelper.ExecuteDataTable(sqliteSQL);
                int count = StringHelper.StringToInt(dt.Rows[0][0].ToString());
                if (count > 0)
                {
                    isNew = false;
                }
            }
            catch { }

            if (isNew)
            {
                sqliteSQL = string.Format("INSERT INTO test_report(project,build,test_env,test_type) VALUES('{0}','{1}','{2}','{3}')", project, build, jsonTestEnv, type);
            }
            else
            {
                sqliteSQL = string.Format("UPDATE test_report SET test_env='{0}' WHERE project='{1}' and build='{2}' and test_type='{3}'", jsonTestEnv, project, build, type);
            }


            try
            {
                sQLiteHelper.ExecuteNonQuery(sqliteSQL);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }


        /// <summary>
        /// 获取site及其url
        /// </summary>
        /// <param name="sQLiteHelper"></param>
        /// <param name="devices"></param>
        /// <returns></returns>
        public static bool GetTestEnvironmentFromSQLite(SQLiteHelper sQLiteHelper, string project, string build, string type, out TestEnvironment testEnv)
        {
            testEnv = new TestEnvironment();
            if (string.IsNullOrEmpty(project)) { return false; }

            string sqliteSQL = string.Format("SELECT test_env FROM test_report WHERE project='{0}' and build='{1}' and test_type='{2}'", project, build, type);

            try
            {
                var dt = sQLiteHelper.ExecuteDataTable(sqliteSQL);
                if (dt.Rows.Count > 0)
                {
                    var json = dt.Rows[0][0].ToString();
                    testEnv = JsonConvert.DeserializeObject<TestEnvironment>(json);
                }
            }

            catch { return false; }

            return true;
        }
       
    }
}
