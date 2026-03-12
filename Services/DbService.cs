using AutoScrewDriver.Events;
using AutoScrewDriver.Helper;
using AutoScrewDriver.Models;
namespace AutoScrewDriver.Services
{
    public static class DbService
    {
        // ====================== 报警记录 ======================
        public static async Task<int> AddAlarm(AlarmLog alarm)
        {
            return await DB.ExecuteAsync(@"
            INSERT INTO AlarmLog(AlarmMsg,AlarmTime,Status)
            VALUES(@AlarmTime, @AlarmMsg,@Status)",
            alarm);
        }

        public static async Task<int> AddAlarms(List<AlarmLog> alarms)
        {
            string sql = @"
                INSERT INTO AlarmLog(CreateTime, AlarmMsg, Status) 
                VALUES(@CreateTime, @AlarmMsg, @Status)";

            return await DB.ExecuteAsync(sql, alarms);
        }

        public static async Task<List<AlarmLog>> GetAllAlarms()
        {
            return await DB.QueryAsync<AlarmLog>(@"
            SELECT * FROM AlarmLog 
            ORDER BY CreateTime DESC");
        }

        public static async Task<List<AlarmLog>> GetLastThreeAlarms()
        {
            return await DB.QueryAsync<AlarmLog>(@"
            SELECT TOP 3 * FROM AlarmLog 
            ORDER BY CreateTime DESC");
        }

        // ====================== 生产记录 ======================
        public static async Task<int> AddProduct(ProductLog product)
        {
            DateOnly today = DateOnly.FromDateTime(DateTime.Now);
            int? id = await DB.QueryFirstOrDefaultAsync<int?>(@"
                                SELECT ID
                                FROM ProductLog 
                                WHERE Date = @Date", new { Date = today.ToDateTime(TimeOnly.MinValue) });
            try
            {
                if (id != null)
                {
                    return await DB.ExecuteAsync(@"
                UPDATE ProductLog
                SET Date=@Date, Production=@Production, GoodProduction=@GoodProduction, BadProduction=@BadProduction
                WHERE Date = @Date",
                    product);
                }
                else
                {
                    return await DB.ExecuteAsync(@"
                INSERT INTO ProductLog(Date, Production, GoodProduction, BadProDuction)
                VALUES(@Date, @Production, @GoodProduction, @BadProDuction)",
                    product);
                }
            }
            catch (Exception ex)
            {
                GlobalEvents.OnEvent(null, new EventHandlerArgs("添加错误"+ex.Message));
                return 0;
            }
        }

        public static async Task<List<ProductLog>> GetLast7DaysProducts()
        {
            return await DB.QueryAsync<ProductLog>(@"
                    SELECT * FROM ProductLog 
                    WHERE Date >= DATEADD(day, -6, CAST(GETDATE() AS DATE))
                      AND Date <= GETDATE()
                    ORDER BY Date ASC");
        }

        // ====================== 参数 ======================
        public static async Task<ParamModel> GetParam()
        {
            return await DB.QueryFirstOrDefaultAsync<ParamModel>(@"
            SELECT * FROM Param WHERE ID=1");
        }

        public static async Task<int> UpdateParam(ParamModel param)
        {
            int? id = await DB.QueryFirstOrDefaultAsync<int?>(@"
                                SELECT ID
                                FROM Param
                                WHERE ID=1");
            if (id != null)
            {
                return await DB.ExecuteAsync(@"
                UPDATE Param 
                SET TargetTorque=@TargetTorque,MaxTorque=@MaxTorque, MinTorque=@MinTorque, 
                TargetDepth=@TargetDepth, MaxDepth=@MaxDepth, MinDepth=@MinDepth,
                ScrewLockSpeed=@ScrewLockSpeed, ScrewDropSpeed=@ScrewDropSpeed, ScrewUpSpeed=@ScrewUpSpeed, ScrewLockTimeout=@ScrewLockTimeout
                WHERE ID=1",
                param);
            }
            else
            {
                return await DB.ExecuteAsync(@"
                INSERT INTO Param(TargetTorque, MaxTorque, MinTorque, TargetDepth, MaxDepth, MinDepth,
                ScrewLockSpeed, ScrewDropSpeed, ScrewUpSpeed, ScrewLockTimeout)
                VALUES(@TargetTorque, @MaxTorque ,@MinTorque, @TargetDepth, @MaxDepth, @MinDepth,
                @ScrewLockSpeed, @ScrewDropSpeed, @ScrewUpSpeed, @ScrewLockTimeout)",
                param);
            }
        }
    }

}
