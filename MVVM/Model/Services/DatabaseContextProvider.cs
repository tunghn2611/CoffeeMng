using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLiCoffeeShop.MVVM.Model.Services
{
    /// <summary>
    /// Thu thập dữ liệu realtime từ database và tạo bản snapshot dạng text
    /// để cung cấp ngữ cảnh cho AI (Gemini) trả lời chính xác.
    /// </summary>
    public class DatabaseContextProvider
    {
        private static DatabaseContextProvider _ins;
        public static DatabaseContextProvider Ins
        {
            get
            {
                if (_ins == null)
                    _ins = new DatabaseContextProvider();
                return _ins;
            }
        }

        private DatabaseContextProvider() { }

        /// <summary>
        /// Truy vấn toàn bộ database và trả về chuỗi text mô tả dữ liệu hiện tại.
        /// </summary>
        public async Task<string> GetDatabaseSnapshotAsync()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"=== DỮ LIỆU THỰC TẾ TỪ DATABASE (cập nhật lúc {DateTime.Now:HH:mm dd/MM/yyyy}) ===");
            sb.AppendLine();

            try
            {
                using (var db = new CoffeeShopDBEntities())
                {
                    await CollectEmployeeData(db, sb);
                    await CollectProductData(db, sb);
                    await CollectCustomerData(db, sb);
                    await CollectTableData(db, sb);
                    await CollectBillData(db, sb);
                    await CollectReservationData(db, sb);
                    await CollectIngredientData(db, sb);
                    await CollectSupplierData(db, sb);
                    await CollectImportData(db, sb);
                    await CollectExportData(db, sb);
                    await CollectErrorData(db, sb);
                    await CollectWorkShiftData(db, sb);
                    await CollectRequestData(db, sb);
                }
            }
            catch (Exception ex)
            {
                sb.AppendLine($"[LỖI THU THẬP DỮ LIỆU] {ex.Message}");
            }

            return sb.ToString();
        }

        #region Thu thập từng nhóm dữ liệu

        private async Task CollectEmployeeData(CoffeeShopDBEntities db, StringBuilder sb)
        {
            try
            {
                var employees = await db.EMPLOYEEs
                    .Where(e => e.IS_DELETED != true)
                    .ToListAsync();

                sb.AppendLine($"[NHÂN VIÊN] Tổng: {employees.Count}");
                foreach (var e in employees)
                {
                    sb.AppendLine($"  - ID:{e.EMP_ID} | {e.EMP_NAME} | Vai trò: {e.EMP_ROLE} | Trạng thái: {e.EMP_STATUS} | SĐT: {e.EMP_PHONE} | Lương: {e.EMP_SALARY:N0}đ | Ngày vào: {e.EMP_STARTDATE:dd/MM/yyyy}");
                }
                sb.AppendLine();
            }
            catch { sb.AppendLine("[NHÂN VIÊN] Không thể truy vấn."); sb.AppendLine(); }
        }

        private async Task CollectProductData(CoffeeShopDBEntities db, StringBuilder sb)
        {
            try
            {
                var products = await db.PRODUCTs
                    .Include(p => p.GENRE_PRODUCT)
                    .Where(p => p.IS_DELETED != true)
                    .ToListAsync();

                sb.AppendLine($"[SẢN PHẨM / MENU] Tổng: {products.Count}");
                foreach (var p in products)
                {
                    string genre = p.GENRE_PRODUCT != null ? p.GENRE_PRODUCT.GP_NAME : "N/A";
                    sb.AppendLine($"  - ID:{p.PRO_ID} | {p.PRO_NAME} | Giá: {p.PRO_PRICE:N0}đ | Loại: {genre}");
                }
                sb.AppendLine();
            }
            catch { sb.AppendLine("[SẢN PHẨM] Không thể truy vấn."); sb.AppendLine(); }
        }

        private async Task CollectCustomerData(CoffeeShopDBEntities db, StringBuilder sb)
        {
            try
            {
                var customers = await db.CUSTOMERs
                    .Where(c => c.IS_DELETED != true)
                    .ToListAsync();

                sb.AppendLine($"[KHÁCH HÀNG] Tổng: {customers.Count}");

                // Top 10 khách hàng theo điểm
                var topCustomers = customers
                    .OrderByDescending(c => c.CUS_POINT ?? 0)
                    .Take(10);
                foreach (var c in topCustomers)
                {
                    sb.AppendLine($"  - ID:{c.CUS_ID} | {c.CUS_NAME} | SĐT: {c.CUS_PHONE} | Điểm: {c.CUS_POINT:N0} | Giới tính: {c.CUS_GENDER}");
                }
                if (customers.Count > 10)
                    sb.AppendLine($"  ... và {customers.Count - 10} khách hàng khác.");
                sb.AppendLine();
            }
            catch { sb.AppendLine("[KHÁCH HÀNG] Không thể truy vấn."); sb.AppendLine(); }
        }

        private async Task CollectTableData(CoffeeShopDBEntities db, StringBuilder sb)
        {
            try
            {
                var tables = await db.C_TABLE
                    .Include(t => t.GENRE_TABLE)
                    .Where(t => t.IS_DELETED != true)
                    .ToListAsync();

                int totalEmpty = tables.Count(t => t.TB_STATUS == "Trống");
                int totalBusy = tables.Count(t => t.TB_STATUS == "Bận");
                int totalRepair = tables.Count(t => t.TB_STATUS == "Sửa chữa");

                sb.AppendLine($"[BÀN] Tổng: {tables.Count} | Trống: {totalEmpty} | Bận: {totalBusy} | Sửa chữa: {totalRepair}");
                foreach (var t in tables)
                {
                    string genre = t.GENRE_TABLE != null ? t.GENRE_TABLE.GT_NAME : "N/A";
                    sb.AppendLine($"  - Bàn ID:{t.TB_ID} | Loại: {genre} | Trạng thái: {t.TB_STATUS}");
                }
                sb.AppendLine();
            }
            catch { sb.AppendLine("[BÀN] Không thể truy vấn."); sb.AppendLine(); }
        }

        private async Task CollectBillData(CoffeeShopDBEntities db, StringBuilder sb)
        {
            try
            {
                var today = DateTime.Today;
                var firstDayOfMonth = new DateTime(today.Year, today.Month, 1);

                // Hóa đơn hôm nay
                var billsToday = await db.BILLs
                    .Where(b => b.IS_DELETED != true && b.CREATE_AT.HasValue
                        && DbFunctions.TruncateTime(b.CREATE_AT) == today)
                    .ToListAsync();

                decimal revenueToday = billsToday.Sum(b => b.TOTAL_COST ?? 0);

                sb.AppendLine($"[HÓA ĐƠN HÔM NAY ({today:dd/MM/yyyy})] Số lượng: {billsToday.Count} | Doanh thu: {revenueToday:N0}đ");

                // Chi tiết hóa đơn hôm nay
                foreach (var b in billsToday.OrderByDescending(x => x.CREATE_AT).Take(10))
                {
                    string cusName = b.CUS_ID.HasValue ? $"KH ID:{b.CUS_ID}" : "Khách vãng lai";
                    sb.AppendLine($"  - HĐ#{b.BILL_ID} | {b.CREATE_AT:HH:mm} | {cusName} | Tổng: {b.TOTAL_COST:N0}đ | Giảm: {b.DISCOUNT:N0}đ");
                }
                if (billsToday.Count > 10)
                    sb.AppendLine($"  ... và {billsToday.Count - 10} hóa đơn khác.");

                // Thống kê tháng này
                var billsThisMonth = await db.BILLs
                    .Where(b => b.IS_DELETED != true && b.CREATE_AT.HasValue
                        && b.CREATE_AT >= firstDayOfMonth)
                    .ToListAsync();

                decimal revenueMonth = billsThisMonth.Sum(b => b.TOTAL_COST ?? 0);
                sb.AppendLine($"[HÓA ĐƠN THÁNG NÀY] Số lượng: {billsThisMonth.Count} | Doanh thu: {revenueMonth:N0}đ");

                // Top 5 sản phẩm bán chạy tháng này
                var topProducts = await db.BILL_INFO
                    .Where(bi => bi.IS_DELETED != true && bi.BILL.IS_DELETED != true
                        && bi.BILL.CREATE_AT >= firstDayOfMonth)
                    .GroupBy(bi => bi.PRO_ID)
                    .Select(g => new { ProId = g.Key, Qty = g.Sum(bi => bi.QUANTITY ?? 0), Rev = g.Sum(bi => bi.PRICE_ITEM ?? 0) })
                    .OrderByDescending(x => x.Qty)
                    .Take(5)
                    .Join(db.PRODUCTs, s => s.ProId, p => p.PRO_ID,
                        (s, p) => new { p.PRO_NAME, s.Qty, s.Rev })
                    .ToListAsync();

                if (topProducts.Any())
                {
                    sb.AppendLine("[TOP 5 BÁN CHẠY THÁNG NÀY]");
                    int rank = 1;
                    foreach (var tp in topProducts)
                    {
                        sb.AppendLine($"  {rank}. {tp.PRO_NAME} | SL: {tp.Qty} | Doanh thu: {tp.Rev:N0}đ");
                        rank++;
                    }
                }
                sb.AppendLine();
            }
            catch { sb.AppendLine("[HÓA ĐƠN] Không thể truy vấn."); sb.AppendLine(); }
        }

        private async Task CollectReservationData(CoffeeShopDBEntities db, StringBuilder sb)
        {
            try
            {
                var today = DateTime.Today;
                var reservations = await db.RESERVATIONs
                    .Include(r => r.CUSTOMER)
                    .Include(r => r.C_TABLE)
                    .Where(r => r.IS_DELETED != true
                        && DbFunctions.TruncateTime(r.RES_DATE) == today)
                    .ToListAsync();

                sb.AppendLine($"[ĐẶT BÀN HÔM NAY] Tổng: {reservations.Count}");
                foreach (var r in reservations)
                {
                    string cusName = r.CUSTOMER != null ? r.CUSTOMER.CUS_NAME : "N/A";
                    sb.AppendLine($"  - ID:{r.RES_ID} | KH: {cusName} | Bàn: {r.TABLE_ID} | Giờ: {r.RES_TIME:HH:mm} | SL người: {r.NUM_OF_PEOPLE} | TT: {r.RES_STATUS}");
                }
                sb.AppendLine();
            }
            catch { sb.AppendLine("[ĐẶT BÀN] Không thể truy vấn."); sb.AppendLine(); }
        }

        private async Task CollectIngredientData(CoffeeShopDBEntities db, StringBuilder sb)
        {
            try
            {
                var ingredients = await db.INGREDIENTs
                    .Where(i => i.IS_DELETED != true)
                    .ToListAsync();

                sb.AppendLine($"[NGUYÊN LIỆU] Tổng: {ingredients.Count}");
                foreach (var ing in ingredients)
                {
                    sb.AppendLine($"  - ID:{ing.ING_ID} | {ing.ING_NAME} | Đơn vị: {ing.ING_UNIT}");
                }
                sb.AppendLine();
            }
            catch { sb.AppendLine("[NGUYÊN LIỆU] Không thể truy vấn."); sb.AppendLine(); }
        }

        private async Task CollectSupplierData(CoffeeShopDBEntities db, StringBuilder sb)
        {
            try
            {
                var suppliers = await db.SUPPLIERs
                    .Where(s => s.IS_DELETED != true)
                    .ToListAsync();

                sb.AppendLine($"[NHÀ CUNG CẤP] Tổng: {suppliers.Count}");
                foreach (var s in suppliers)
                {
                    sb.AppendLine($"  - ID:{s.SUP_ID} | {s.SUP_NAME} | SĐT: {s.SUP_PHONE} | Địa chỉ: {s.SUP_ADDR}");
                }
                sb.AppendLine();
            }
            catch { sb.AppendLine("[NHÀ CUNG CẤP] Không thể truy vấn."); sb.AppendLine(); }
        }

        private async Task CollectImportData(CoffeeShopDBEntities db, StringBuilder sb)
        {
            try
            {
                var imports = await db.IMPORTs
                    .Include(i => i.SUPPLIER)
                    .Include(i => i.EMPLOYEE)
                    .Where(i => i.IS_DELETED != true)
                    .OrderByDescending(i => i.IMP_DATE)
                    .Take(10)
                    .ToListAsync();

                sb.AppendLine($"[PHIẾU NHẬP KHO GẦN NHẤT] (10 phiếu)");
                foreach (var imp in imports)
                {
                    string supName = imp.SUPPLIER != null ? imp.SUPPLIER.SUP_NAME : "N/A";
                    string empName = imp.EMPLOYEE != null ? imp.EMPLOYEE.EMP_NAME : "N/A";
                    sb.AppendLine($"  - PN#{imp.IMP_ID} | Ngày: {imp.IMP_DATE:dd/MM/yyyy} | NCC: {supName} | NV: {empName} | Tổng: {imp.TOTAL_COST:N0}đ");
                }
                sb.AppendLine();
            }
            catch { sb.AppendLine("[NHẬP KHO] Không thể truy vấn."); sb.AppendLine(); }
        }

        private async Task CollectExportData(CoffeeShopDBEntities db, StringBuilder sb)
        {
            try
            {
                var exports = await db.EXPORTs
                    .Include(e => e.EMPLOYEE)
                    .Where(e => e.IS_DELETED != true)
                    .OrderByDescending(e => e.EXP_DATE)
                    .Take(10)
                    .ToListAsync();

                sb.AppendLine($"[PHIẾU XUẤT KHO GẦN NHẤT] (10 phiếu)");
                foreach (var exp in exports)
                {
                    string empName = exp.EMPLOYEE != null ? exp.EMPLOYEE.EMP_NAME : "N/A";
                    sb.AppendLine($"  - PX#{exp.EXP_ID} | Ngày: {exp.EXP_DATE:dd/MM/yyyy} | NV: {empName} | Tổng: {exp.TOTAL_COST:N0}đ");
                }
                sb.AppendLine();
            }
            catch { sb.AppendLine("[XUẤT KHO] Không thể truy vấn."); sb.AppendLine(); }
        }

        private async Task CollectErrorData(CoffeeShopDBEntities db, StringBuilder sb)
        {
            try
            {
                var errors = await db.ERRORs
                    .Where(e => e.IS_DELETED != true)
                    .ToListAsync();

                int unsolved = errors.Count(e => e.ER_STATUS != "Đã khắc phục");
                sb.AppendLine($"[SỰ CỐ] Tổng: {errors.Count} | Chưa khắc phục: {unsolved}");
                foreach (var err in errors.Where(e => e.ER_STATUS != "Đã khắc phục"))
                {
                    sb.AppendLine($"  - SC#{err.ER_ID} | {err.ER_NAME} | TT: {err.ER_STATUS} | Mô tả: {err.ER_DESCRIPTION}");
                }
                sb.AppendLine();
            }
            catch { sb.AppendLine("[SỰ CỐ] Không thể truy vấn."); sb.AppendLine(); }
        }

        private async Task CollectWorkShiftData(CoffeeShopDBEntities db, StringBuilder sb)
        {
            try
            {
                var shifts = await db.WORK_SHIFT
                    .Where(ws => ws.IS_DELETED != true)
                    .ToListAsync();

                sb.AppendLine($"[CA LÀM VIỆC] Tổng: {shifts.Count} ca");
                foreach (var ws in shifts)
                {
                    sb.AppendLine($"  - Ca {ws.SHIFT_ID}: {ws.SHIFT_NAME} | {ws.START_TIME:HH:mm} - {ws.END_TIME:HH:mm} | Lương: {ws.WAGE:N0}đ");
                }

                // Nhân viên làm việc hôm nay (WORK_DAY: 2=T2, 3=T3, ..., 8=CN)
                var today = DateTime.Today;
                int todayDayOfWeek = (int)today.DayOfWeek; // 0=CN, 1=T2, ...
                // Chuyển sang định dạng DB: 2=T2, ..., 8=CN
                int dbDay = todayDayOfWeek == 0 ? 8 : todayDayOfWeek + 1;
                var todayShifts = await db.EMPLOYEE_SHIFT
                    .Include(es => es.EMPLOYEE)
                    .Include(es => es.WORK_SHIFT)
                    .Where(es => es.WORK_DAY == dbDay && es.IS_DELETED != true)
                    .ToListAsync();

                if (todayShifts.Any())
                {
                    sb.AppendLine($"[NHÂN VIÊN LÀM VIỆC HÔM NAY] Tổng: {todayShifts.Count}");
                    foreach (var es in todayShifts)
                    {
                        string empName = es.EMPLOYEE != null ? es.EMPLOYEE.EMP_NAME : "N/A";
                        string shiftName = es.WORK_SHIFT != null ? es.WORK_SHIFT.SHIFT_NAME : "N/A";
                        sb.AppendLine($"  - {empName} | Ca: {shiftName}");
                    }
                }
                sb.AppendLine();
            }
            catch { sb.AppendLine("[CA LÀM VIỆC] Không thể truy vấn."); sb.AppendLine(); }
        }

        private async Task CollectRequestData(CoffeeShopDBEntities db, StringBuilder sb)
        {
            try
            {
                var requests = await db.REQUESTs
                    .Include(r => r.EMPLOYEE)
                    .Where(r => r.IS_DELETED != true)
                    .OrderByDescending(r => r.REQ_DATE)
                    .Take(20)
                    .ToListAsync();

                int pending = requests.Count(r => r.REQ_STATUS == "Chờ duyệt");
                sb.AppendLine($"[YÊU CẦU] 20 gần nhất | Đang chờ duyệt: {pending}");
                foreach (var req in requests)
                {
                    string empName = req.EMPLOYEE != null ? req.EMPLOYEE.EMP_NAME : "N/A";
                    sb.AppendLine($"  - YC#{req.REQ_ID} | NV: {empName} | Loại: {req.REQ_TYPE} | Ngày: {req.REQ_DATE:dd/MM/yyyy} | TT: {req.REQ_STATUS}");
                }
                sb.AppendLine();
            }
            catch { sb.AppendLine("[YÊU CẦU] Không thể truy vấn."); sb.AppendLine(); }
        }

        #endregion
    }
}
