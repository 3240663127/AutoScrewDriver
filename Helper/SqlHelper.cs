using AutoScrewDriver.Events;
using Dapper;
using Microsoft.Data.SqlClient;
using AutoScrewDriver.Models;
using System.Windows.Converters;

namespace AutoScrewDriver.Helper
{
    public static class DB
    {
        private static readonly string connString =
           "Server=localhost;" +  // 或者 "Server=."
            "Database=AutoScrewDriver;" +
            "Integrated Security=True;" +
            "TrustServerCertificate=True;";

        /// <summary>
        /// 异步查询，返回List&lt;T&gt;
        /// </summary>
        public static async Task<List<T>> QueryAsync<T>(string sql, object param = null)
        {
            try
            {
                using (var conn = new SqlConnection(connString))
                {
                    await conn.OpenAsync();
                    var result = await conn.QueryAsync<T>(sql, param);
                    return result.AsList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"数据库查询失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 异步查询，返回单个对象
        /// </summary>
        public static async Task<T> QueryFirstOrDefaultAsync<T>(string sql, object param = null)
        {
            try
            {
                using (var conn = new SqlConnection(connString))
                {
                    try
                    {
                        await conn.OpenAsync();
                        return await conn.QueryFirstOrDefaultAsync<T>(sql, param);
                    }
                    catch (Exception ex)
                    {
                        GlobalEvents.OnEvent(null, new EventHandlerArgs("链接错误" + ex.Message));
                        return default(T);
                    }

                    
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"数据库查询失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 异步执行增删改，返回受影响行数
        /// </summary>
        public static async Task<int> ExecuteAsync(string sql, object param = null)
        {
            int res = 0;
            try
            {
                
                using (var conn = new SqlConnection(connString))
                {
                    try
                    {
                        await conn.OpenAsync();
                    }
                    catch (Exception ex)
                    {
                        GlobalEvents.OnEvent(null, new EventHandlerArgs("链接错误"+ex.Message));
                    }
                    try
                    {
                        res = await conn.ExecuteAsync(sql, param);
                    }
                    catch(Exception ex)
                    {
                        GlobalEvents.OnEvent(null, new EventHandlerArgs("添加错误" + ex.Message));
                    }
                }
            }
            catch (Exception ex)
            {
                GlobalEvents.OnEvent(null, new EventHandlerArgs(ex.Message));
                return 0;
            }
            return res;
        }

    }
}