using Newtonsoft.Json;
using System;
using System.IO;
using System.Text;

namespace tContentPatch.Utils
{
    /// <summary>
    /// Json的简易操作
    /// </summary>
    public static class MyJson1
    {
        #region
        /// <summary>
        /// 字符串转对象
        /// </summary>
        /// <exception cref="Exception"></exception>
        public static T StringToObject<T>(string str, JsonSerializerSettings settings = null)
        {
            return JsonConvert.DeserializeObject<T>(str, settings);
        }
        /// <summary>
        /// 字符串转对象
        /// </summary>
        /// <exception cref="Exception"></exception>
        public static T StringToObj<T>(string str) => StringToObject<T>(str, null);

        /// <summary>
        /// 字符串转对象
        /// </summary>
        /// <exception cref="Exception"></exception>
        public static object StringToObject(string str, Type type, JsonSerializerSettings settings = null)
        {
            return JsonConvert.DeserializeObject(str, type, settings);
        }
        /// <summary>
        /// 字符串转对象
        /// </summary>
        /// <exception cref="Exception"></exception>
        public static object StringToObj(string str, Type type) => StringToObject(str, type, null);

        /// <summary>
        /// 对象转字符串
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="indented">缩进</param>
        /// <param name="settings"></param>
        /// <exception cref="Exception"></exception>
        public static string ObjectToString(object obj, bool indented = false, JsonSerializerSettings settings = null)
        {
            if (indented) return JsonConvert.SerializeObject(obj, Formatting.Indented, settings);

            return JsonConvert.SerializeObject(obj, settings);
        }
        /// <summary>
        /// 对象转字符串
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="indented">缩进</param>
        /// <exception cref="Exception"></exception>
        public static string ObjToString(object obj, bool indented = false) => ObjectToString(obj, indented, null);
        #endregion

        /// <summary>
        /// 保存数据
        /// </summary>
        /// <param name="val">要保存的对象</param>
        /// <param name="filePath">文件路径</param>
        /// <param name="indented">缩进</param>
        /// <param name="settings"></param>
        /// <exception cref="Exception"></exception>
        public static void Save(object val, string filePath, bool indented = false, JsonSerializerSettings settings = null)
        {
            string directory = Path.GetDirectoryName(filePath);

            if (Directory.Exists(directory) != true) throw new DirectoryNotFoundException($"目录不存在:{directory}");

            File.WriteAllText(filePath, ObjectToString(val, indented, settings), Encoding.UTF8);
        }

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <typeparam name="T">将数据转为该类型的对象</typeparam>
        /// <param name="filePath">文件路径</param>
        /// <param name="settings"></param>
        /// <returns>指定类型的对象</returns>
        /// <exception cref="Exception"></exception>
        public static T Get2<T>(string filePath, JsonSerializerSettings settings = null)
        {
            if (File.Exists(filePath) != true) throw new FileNotFoundException($"文件不存在:{filePath}");

            return StringToObject<T>(File.ReadAllText(filePath, Encoding.UTF8), settings);
        }

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="filePath">文件路径</param>
        /// <param name="type">数据类型</param>
        /// <param name="settings"></param>
        /// <returns>指定类型的对象</returns>
        /// <exception cref="Exception"></exception>
        public static object Get2(string filePath, Type type, JsonSerializerSettings settings = null)
        {
            if (File.Exists(filePath) != true) throw new FileNotFoundException($"文件不存在:{filePath}");

            return StringToObject(File.ReadAllText(filePath, Encoding.UTF8), type, settings);
        }
    }
}
