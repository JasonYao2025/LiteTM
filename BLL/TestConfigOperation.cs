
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
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Markup;

namespace LiteTM.BLL
{
    public class TestConfigOperation
    {
        /// <summary>
        /// 获取Device及其mode
        /// </summary>
        /// <param name="sQLiteHelper"></param>
        /// <param name="devices"></param>
        /// <returns></returns>
        public static bool GetDeviceConfigFromSQLite(SQLiteHelper sQLiteHelper, out Dictionary<string, List<string>> sortedDevices)
        {
            sortedDevices = new Dictionary<string, List<string>>();
            var originDevices = new Dictionary<string, List<string>>();

            string sqliteSQL = string.Format("SELECT config FROM test_config WHERE type='{0}'", "device");
            var dataTable = sQLiteHelper.ExecuteDataset(sqliteSQL, null).Tables[0];

            if (dataTable.Rows.Count > 0 && !string.IsNullOrEmpty(dataTable.Rows[0][0].ToString()))
            {
                var json = dataTable.Rows[0][0].ToString();
                var deviceModes = JsonConvert.DeserializeObject<List<DeviceMode>>(json);

                foreach (var dev in deviceModes)
                {
                    List<string> mode = dev.Mode.Split(",").Where(x => !string.IsNullOrEmpty(x)).ToList();
                    originDevices.Add(dev.Name, mode);
                }

                // 按 key（站点名称）排序（不区分大小写，汉字按拼音首字母）
                sortedDevices = originDevices.OrderBy(kv =>
                {
                    var name = kv.Key ?? string.Empty;
                    if (string.IsNullOrEmpty(name)) return string.Empty;
                    var key = StringHelper.GetFirstPinyin(name) ?? string.Empty;
                    return key.ToUpperInvariant();
                })
                   .ToDictionary(kv => kv.Key, kv => kv.Value);

                //Dictionary<string, List<string>> data = new Dictionary<string, List<string>>()
                //{
                //        { "水果", new List<string> { "苹果", "香蕉", "橙子" } },
                //        { "蔬菜", new List<string> { "菠菜", "西红柿", "胡萝卜" } }
                //};

                return true;
            }
            return false;
        }

        /// <summary>
        /// 获取Device及其mode
        /// </summary>
        /// <param name="sQLiteHelper"></param>
        /// <param name="devices"></param>
        /// <returns></returns>
        public static bool GetDeviceConfigFromSQLite(SQLiteHelper sQLiteHelper, out List<DeviceMode> devices)
        {
            devices = new List<DeviceMode>();

            string sqliteSQL = string.Format("SELECT config FROM test_config WHERE type='{0}'", "device");
            var dataTable = sQLiteHelper.ExecuteDataset(sqliteSQL, null).Tables[0];

            if (dataTable.Rows.Count > 0 && !string.IsNullOrEmpty(dataTable.Rows[0][0].ToString()))
            {
                var json = dataTable.Rows[0][0].ToString();
                var deviceModes = JsonConvert.DeserializeObject<List<DeviceMode>>(json);

                foreach (var dev in deviceModes)
                {
                   
                    devices.Add(dev);
                }             

                return true;
            }
            return false;
        }


        /// <summary>
        /// 保存Device及其mode
        /// </summary>
        /// <param name="sQLiteHelper"></param>
        /// <param name="devices"></param>
        /// <returns></returns>
        public static bool SaveDeviceConfigToSQLite(SQLiteHelper sQLiteHelper, List<DeviceMode> devices)
        {          

            string sqliteSQL = string.Format("SELECT config FROM test_config WHERE type='{0}'", "device");
            var dataTable = sQLiteHelper.ExecuteDataset(sqliteSQL, null).Tables[0];

            if (dataTable.Rows.Count > 0 && !string.IsNullOrEmpty(dataTable.Rows[0][0].ToString()))
            {
                //有值，转换成json插入
                sqliteSQL = string.Format("UPDATE test_config SET config='{0}' WHERE type='{1}'", JsonConvert.SerializeObject(devices), "device");
            }
            else
            {
                //无值，直接插入
                sqliteSQL = string.Format("INSERT INTO test_config (type, config) VALUES ('{0}', '{1}')", "device", JsonConvert.SerializeObject(devices));
            }
            try
            {
                int result = sQLiteHelper.ExecuteNonQuery(sqliteSQL);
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
        public static bool GetSiteFromSQLite(SQLiteHelper sQLiteHelper, out Dictionary<string, string> sortedSites)
        {
            var originSites = new Dictionary<string, string>();
            sortedSites = new Dictionary<string, string>();

            string sqliteSQL = string.Format("SELECT config FROM test_config WHERE type='{0}'", "site");
            var dataTable = sQLiteHelper.ExecuteDataTable(sqliteSQL);

            if (dataTable.Rows.Count > 0 && !string.IsNullOrEmpty(dataTable.Rows[0][0].ToString()))
            {
                var json = dataTable.Rows[0][0].ToString();
                var testSites = JsonConvert.DeserializeObject<List<TestSite>>(json);

                foreach (var site in testSites)
                {
                    originSites.Add(site.Name, site.URL);
                }


                // 按 key（站点名称）排序（不区分大小写，汉字按拼音首字母）
                sortedSites = originSites.OrderBy(kv =>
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

        /// <summary>
        /// 获取site及其url
        /// </summary>
        /// <param name="sQLiteHelper"></param>
        /// <param name="devices"></param>
        /// <returns></returns>
        public static bool GetSiteFromSQLite(SQLiteHelper sQLiteHelper, out List<TestSite> sites)
        {
            sites = new List<TestSite>();

            string sqliteSQL = string.Format("SELECT config FROM test_config WHERE type='{0}'", "site");
            var dataTable = sQLiteHelper.ExecuteDataTable(sqliteSQL);

            if (dataTable.Rows.Count > 0 && !string.IsNullOrEmpty(dataTable.Rows[0][0].ToString()))
            {
                var json = dataTable.Rows[0][0].ToString();
                var testSites = JsonConvert.DeserializeObject<List<TestSite>>(json);

                foreach (var site in testSites)
                {
                    sites.Add(site);
                }

                return true;
            }
            return false;
        }

        /// <summary>
        /// 保存Site
        /// </summary>
        /// <param name="sQLiteHelper"></param>
        /// <param name="devices"></param>
        /// <returns></returns>
        public static bool SaveSiteToSQLite(SQLiteHelper sQLiteHelper, List<TestSite> testSites)
        {

            string sqliteSQL = string.Format("SELECT config FROM test_config WHERE type='{0}'", "site");
            var dataTable = sQLiteHelper.ExecuteDataset(sqliteSQL, null).Tables[0];

            if (dataTable.Rows.Count > 0 && !string.IsNullOrEmpty(dataTable.Rows[0][0].ToString()))
            {
                //有值，转换成json插入
                sqliteSQL = string.Format("UPDATE test_config SET config='{0}' WHERE type='{1}'", JsonConvert.SerializeObject(testSites), "site");
            }
            else
            {
                //无值，直接插入
                sqliteSQL = string.Format("INSERT INTO test_config (type, config) VALUES ('{0}', '{1}')", "site", JsonConvert.SerializeObject(testSites));
            }
            try
            {
                int result = sQLiteHelper.ExecuteNonQuery(sqliteSQL);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }


        }

        /// <summary>
        /// 获取Test Type
        /// </summary>
        /// <param name="sQLiteHelper"></param>
        /// <param name="devices"></param>
        /// <returns></returns>
        public static bool GetTestTypeFromSQLite(SQLiteHelper sQLiteHelper, out List<TestType> testType)
        {
            testType = new List<TestType>();

            string sqliteSQL = string.Format("SELECT config FROM test_config WHERE type='{0}'", "testtype");
            var dataTable = sQLiteHelper.ExecuteDataset(sqliteSQL, null).Tables[0];

            if (dataTable.Rows.Count > 0 && !string.IsNullOrEmpty(dataTable.Rows[0][0].ToString()))
            {
                var json = dataTable.Rows[0][0].ToString();
                var testTypes= JsonConvert.DeserializeObject<List<TestType>>(json);

                foreach (var tt in testTypes)
                {
                    testType.Add(tt);
                }

                return true;
            }
            return false;
        }


        /// <summary>
        /// 保持test type
        /// </summary>
        /// <param name="sQLiteHelper"></param>
        /// <param name="devices"></param>
        /// <returns></returns>
        public static bool SaveTestTypeConfigToSQLite(SQLiteHelper sQLiteHelper, List<TestType> testTypes)
        {

            string sqliteSQL = string.Format("SELECT config FROM test_config WHERE type='{0}'", "testtype");
            var dataTable = sQLiteHelper.ExecuteDataset(sqliteSQL, null).Tables[0];

            if (dataTable.Rows.Count > 0 && !string.IsNullOrEmpty(dataTable.Rows[0][0].ToString()))
            {
                //有值，转换成json插入
                sqliteSQL = string.Format("UPDATE test_config SET config='{0}' WHERE type='{1}'", JsonConvert.SerializeObject(testTypes), "testtype");
            }
            else
            {
                //无值，直接插入
                sqliteSQL = string.Format("INSERT INTO test_config (type, config) VALUES ('{0}', '{1}')", "testtype", JsonConvert.SerializeObject(testTypes));
            }
            try
            {
                int result = sQLiteHelper.ExecuteNonQuery(sqliteSQL);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public static string GetStringFromJson(string json)
        {
            string returnString = string.Empty;
            try
            {
                var jObject = JObject.Parse(json);
                if (jObject.ContainsKey("siteName"))
                {
                    returnString += "站点名："+ jObject["siteName"]?.ToString() ?? string.Empty+" 站点版本："+ jObject["siteVersion"]?.ToString() ?? string.Empty;
                }
                if (jObject.ContainsKey("siteVersion"))
                {
                    returnString += " 站点版本：" + jObject["siteVersion"]?.ToString() ?? string.Empty;
                }
                if (jObject.ContainsKey("device"))
                {
                    returnString += " AI主机：" + jObject["device"]?.ToString() ?? string.Empty ;
                }
                if (jObject.ContainsKey("deviceFW"))
                {
                    returnString += " 主机FW版本：" + jObject["deviceFW"]?.ToString() ?? string.Empty; ;
                }
                if (jObject.ContainsKey("deviceMode"))
                {
                    returnString += " 主机Mode：" + jObject["deviceMode"]?.ToString() ?? string.Empty; ;
                }
            }
            catch (JsonReaderException)
            {
                // 处理 JSON 解析错误
                returnString = "无效的 JSON 格式";
            }
            return returnString;
        }

    }
}
