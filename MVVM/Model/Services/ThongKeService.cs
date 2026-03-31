using QuanLiCoffeeShop.DTOs;
using QuanLiCoffeeShop.MVVM.View.Message;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace QuanLiCoffeeShop.MVVM.Model.Services
{
    public class ThongKeService
    {
        private ThongKeService() { }
        private static ThongKeService _ins;
        public static ThongKeService Ins
        {
            get
            {
                if (_ins == null)
                    _ins = new ThongKeService();
                return _ins;
            }
            private set => _ins = value;
        }

        internal async Task<List<ProductDTO>> GetTop10SalerBetween(DateTime from, DateTime to)
        {
            try
            {
                using (var context = new CoffeeShopDBEntities())
                {
                    var prodStatistic = await context.BILL_INFO
                        .Where(b => b.BILL.CREATE_AT >= from && b.BILL.CREATE_AT <= to && b.IS_DELETED == false)
                        .GroupBy(pBill => pBill.PRO_ID)
                        .Select(gr => new
                        {
                            IDProduct = gr.Key,
                            Revenue = gr.Sum(pBill => (decimal?)pBill.PRICE_ITEM) ?? 0,
                            Quantity = gr.Sum(pBill => (int?)pBill.QUANTITY) ?? 0
                        })
                        .OrderByDescending(m => m.Quantity)
                        .Take(10)
                        .Join(
                            context.PRODUCTs,
                            statis => statis.IDProduct,
                            prod => prod.PRO_ID,
                            (statis, prod) => new ProductDTO
                            {
                                PRO_ID = prod.PRO_ID,
                                PRO_NAME = prod.PRO_NAME,
                                PRO_PRICE = statis.Revenue,
                                PRO_DESCRIPTION = prod.PRO_DESCRIPTION,
                                PRO_IMG = prod.PRO_IMG,
                                GP_ID = prod.GP_ID,
                                IS_DELETED = prod.IS_DELETED,
                                QUANTITY = statis.Quantity
                            }
                        )
                        .ToListAsync();

                    return prodStatistic;
                }
            }
            catch (Exception ex)
            {
                MessageBoxCustom.Show(MessageBoxCustom.Error, $"Xảy ra lỗi: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Thống kê nguyên liệu tiêu thụ theo khoảng ngày.
        /// Dùng raw SQL vì PRODUCT_INGREDIENT không có trong EDMX.
        /// </summary>
        public async Task<List<IngredientStatDTO>> GetIngredientUsageByDateRange(DateTime from, DateTime to)
        {
            try
            {
                using (var context = new CoffeeShopDBEntities())
                {
                    string sql = @"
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

                    var result = await context.Database
                        .SqlQuery<IngredientStatDTO>(sql,
                            new SqlParameter("@from", from),
                            new SqlParameter("@to",   to))
                        .ToListAsync();

                    return result;
                }
            }
            catch (Exception ex)
            {
                MessageBoxCustom.Show(MessageBoxCustom.Error, $"Xảy ra lỗi: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Thống kê nguyên liệu tiêu thụ theo tháng/năm.
        /// </summary>
        public async Task<List<IngredientStatDTO>> GetIngredientUsageByMonth(int month, int year)
        {
            var from = new DateTime(year, month, 1);
            var to   = from.AddMonths(1).AddSeconds(-1);
            return await GetIngredientUsageByDateRange(from, to);
        }
    }
}
