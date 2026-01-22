using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    public class DictionaryHelper
    {
        /// <summary>
        /// 去重，去空
        /// </summary>
        /// <param name="originalDictionary"></param>
        /// <param name="cleanDictionary"></param>
        public static void CleanDictionary(Dictionary<string, string> originalDictionary, out Dictionary<string, string> cleanDictionary)
        {

            var tmpDictionary = new Dictionary<string, string>();
            // 第一步：移除空值（null、空字符串、空白字符串）            
            var nonEmptyDict = originalDictionary
            .Where(kv => !string.IsNullOrWhiteSpace(kv.Value))
            .ToDictionary(kv => kv.Key, kv => kv.Value);
            // 第二步：移除重复值            
            var seenValues = new HashSet<string>();
            foreach (var kvp in nonEmptyDict)
            {
                if (!seenValues.Contains(kvp.Value))
                {
                    seenValues.Add(kvp.Value);
                    //tmpDictionary.Add(kvp.Key, kvp.Value);
                    tmpDictionary.Add(kvp.Value, kvp.Value);  //都用value，不用key
                }
            }

            cleanDictionary = tmpDictionary;
        }
    }
}
