// Copyright (c) 2025 LiteTM. All rights reserved.
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// Author: JasonYao <yaozhikui@sina.com>

using Common;
using LiteTM.Models;
using Newtonsoft.Json;
namespace LiteTM.BLL
{
    public class TestProjectOperation
    {
       #region 获取Test Project

        public static bool GetTestProjectFromSQLite(SQLiteHelper sQLiteHelper, out List<ProjectModel> projects)
        {
            projects = new List<ProjectModel>();
            string sqliteSQL = string.Format("SELECT id,name,status,build,note,module,creator,create_time FROM project");
            var dataTable = sQLiteHelper.ExecuteDataset(sqliteSQL, null).Tables[0];

            if (dataTable.Rows.Count > 0 )
            {
                for (int i = 0; i < dataTable.Rows.Count; i++)
                {
                    ProjectModel project = new ProjectModel();

                    //project = JsonConvert.DeserializeObject<ProjectModel>(dataTable.Rows[i][1].ToString());
                    project.Id = dataTable.Rows[i][0].ToString();  //放后面不会被冲掉
                    project.Name = dataTable.Rows[i][1].ToString();
                    project.Status = dataTable.Rows[i][2].ToString();
                    project.Build = dataTable.Rows[i][3].ToString();
                    project.Note = dataTable.Rows[i][4].ToString();
                    project.Module = dataTable.Rows[i][5].ToString();
                    project.Creator = dataTable.Rows[i][6].ToString();
                    project.CreateTime = dataTable.Rows[i][7].ToString();
                    projects.Add(project);
                }
                return true;
            }
            return false;
        }

        #endregion

        /// <summary>
        /// 保存project，包括更新和新建
        /// </summary>
        /// <param name="sQLiteHelper"></param>
        /// <param name="project"></param>
        /// <returns></returns>
        public static bool SaveTestProjectToSQLite(SQLiteHelper sQLiteHelper, ProjectModel p)
        {
            string sqliteSQL = "";
            int projectId = 0;
            
            //int id = StringHelper.StringToInt(p.Id);

            if (p == null) { return false; }

            if(!string.IsNullOrEmpty(p.Id)) 
            {
                projectId= StringHelper.StringToInt(p.Id);
            }                              
          

            if (projectId > 0)  //说明已存在project
            {
                sqliteSQL = string.Format("UPDATE project SET name='{0}', build='{1}', status='{2}', note='{3}', module='{4}', creator='{5}', create_time='{6}' "
                            + "WHERE id={7}", p.Name, p.Build, p.Status, p.Note, p.Module, p.Creator, p.CreateTime, projectId);
            }
            else 
            {
                sqliteSQL = string.Format("INSERT INTO project(name,status,build,note,module,creator,create_time) VALUES('{0}','{1}','{2}','{3}','{4}','{5}','{6}')", 
                                 p.Name,p.Status,p.Build,p.Note,p.Module,p.Creator,p.CreateTime);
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
        /// 
        /// </summary>
        /// <param name="sQLiteHelper"></param>
        /// <param name="p"></param>
        /// <returns></returns>
        public static bool RemoveTestProjectFromSQLite(SQLiteHelper sQLiteHelper, ProjectModel p)
        {
            if (p == null) { return false; }    

            string sqliteSQL = string.Format("DELETE FROM project WHERE name='{0}' and build='{1}'",p.Name, p.Build);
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


        public static bool GetTestModuleFromSQLite(SQLiteHelper sQLiteHelper, string project, string type, out Dictionary<string, string> sortedModules)
        {

            var modules = new Dictionary<string, string>();
            sortedModules = new Dictionary<string, string>();

            string sqliteSQL = string.Format("SELECT module FROM project WHERE name='{0}'", project);
            //string sqliteSQL = string.Format("SELECT JSON_EXTRACT(test_case, '$.item') as module FROM test_case WHERE project='{0}' and test_type='{1}'", project, type);
            var dataTable = sQLiteHelper.ExecuteDataset(sqliteSQL, null).Tables[0];

            if (dataTable.Rows.Count > 0)
            {
                for (int i = 0; i < dataTable.Rows.Count; i++)  //每一行是一个json数组，其实一个project和type只有一行
                {
                    var cases = dataTable.Rows[i][0].ToString().Split(';').ToList<string>();
                    foreach (var testCase in cases)
                    {
                        var moduleName = testCase;
                        if (!modules.ContainsKey(moduleName))
                        {
                            modules.Add(moduleName, moduleName);
                        }
                    }
                }


                // 按module排序（不区分大小写，汉字按拼音首字母）
                sortedModules = modules.OrderBy(kv =>
                {
                    var name = kv.Key ?? string.Empty;
                    if (string.IsNullOrEmpty(name)) return string.Empty;
                    var key = StringHelper.GetFirstPinyin(name) ?? string.Empty;
                    return key.ToUpperInvariant();
                })
                   .ToDictionary(kv => kv.Key, kv => kv.Value);


                return true;
            }
            return false;
        }


        public static bool GetTestBuildFromSQLite(SQLiteHelper sQLiteHelper, string project, string type, out Dictionary<string, string> sortedBuilds)
        {

            var builds = new Dictionary<string, string>();
            sortedBuilds = new Dictionary<string, string>();

            string sqliteSQL = string.Format("SELECT build FROM project WHERE name='{0}'", project);
           
            var dataTable = sQLiteHelper.ExecuteDataset(sqliteSQL, null).Tables[0];

            if (dataTable.Rows.Count > 0)
            {
                for (int i = 0; i < dataTable.Rows.Count; i++)  //每一行是一个json数组，其实一个project和type只有一行
                {
                    var build = dataTable.Rows[i][0].ToString();

                    if (!builds.ContainsKey(build))
                    {
                        builds.Add(build, build);
                    }

                }
                return true;
            }
            return false;
        }
    }
}
