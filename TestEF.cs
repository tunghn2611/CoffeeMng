using System;
using System.Linq;
using System.Threading.Tasks;
using QuanLiCoffeeShop.MVVM.Model.Services;
using QuanLiCoffeeShop.MVVM.Model;

namespace TestApp
{
    class Program
    {
        static async Task Main(string[] args)
        {
            try
            {
                var from = new DateTime(2020, 1, 1);
                var to = new DateTime(2030, 1, 1);
                
                using (var context = new CoffeeShopDBEntities())
                {
                    var sql = @"
                        SELECT 
                            i.ING_ID   AS IngId,
                            i.ING_NAME AS IngName,
                            i.ING_UNIT AS Unit,
                            ROUND(SUM(CAST(bi.QUANTITY AS float) * pi.QUANTITY), 3) AS TotalUsed
                        FROM BILL_INFO bi
                        INNER JOIN BILL               b  ON bi.BILL_ID = b.BILL_ID
                        INNER JOIN PRODUCT_INGREDIENT pi ON bi.PRO_ID  = pi.PRO_ID
                        INNER JOIN INGREDIENT         i  ON pi.ING_ID  = i.ING_ID
                        WHERE b.CREATE_AT  >= @from
                          AND b.CREATE_AT  <= @to
                          AND bi.IS_DELETED = 0
                          AND b.IS_DELETED  = 0
                        GROUP BY i.ING_ID, i.ING_NAME, i.ING_UNIT
                        ORDER BY i.ING_NAME";

                    var result = context.Database
                        .SqlQuery<QuanLiCoffeeShop.DTOs.IngredientStatDTO>(sql,
                            new System.Data.SqlClient.SqlParameter("@from", from),
                            new System.Data.SqlClient.SqlParameter("@to",   to))
                        .ToList();

                    Console.WriteLine("Success! Count: " + result.Count);
                    if (result.Count > 0) {
                        Console.WriteLine("First item: " + result[0].IngName + " " + result[0].TotalUsed);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("EXCEPTION: " + ex.ToString());
            }
        }
    }
}
