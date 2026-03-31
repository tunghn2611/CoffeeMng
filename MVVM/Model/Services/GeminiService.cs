using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace QuanLiCoffeeShop.MVVM.Model.Services
{
    /// <summary>
    /// Dịch vụ gọi Google Gemini AI API để chat trực tiếp trong ứng dụng.
    /// Hỗ trợ nhiều API Key và tự động retry khi bị rate limit.
    /// </summary>
    public class GeminiService
    {
        private static GeminiService _ins;
        public static GeminiService Ins
        {
            get
            {
                if (_ins == null)
                    _ins = new GeminiService();
                return _ins;
            }
        }

        // Danh sách API Keys — dùng xoay vòng khi bị rate limit
        private readonly string[] API_KEYS = new string[]
        {
            "AIzaSyAgSDmUqvZAaK04IOHLzX48WhhaP8fjw_8",
            "AIzaSyC-YtSPVVrZqi28XW7NUdVT6v8D7_hWBu0",
            "AIzaSyBZ5UZLrDx4AXgcVykfMjHMMXMvNa11bIE"
        };

        // Danh sách models ưu tiên (model hoạt động tốt nhất trước)
        private readonly string[] MODELS = new string[]
        {
            "gemini-2.5-flash",
            "gemini-2.0-flash-lite",
            "gemini-2.0-flash"
        };

        private int _currentKeyIndex = 0;
        private readonly JavaScriptSerializer _serializer = new JavaScriptSerializer();

        // Hướng dẫn hệ thống — dạy AI hiểu về phần mềm quán Cafe
        private const string SYSTEM_PROMPT = @"Bạn là Trợ lý AI của phần mềm 'Energy Coffee' — hệ thống quản lý quán cà phê.
LUÔN trả lời bằng Tiếng Việt, ngắn gọn, thân thiện.

THÔNG TIN VỀ PHẦN MỀM:
- Phần mềm WPF (.NET Framework 4.8), kiến trúc MVVM, dùng Entity Framework + SQL Server.
- Có 2 vai trò: ADMIN (quản lý) và STAFF (nhân viên).

CHỨC NĂNG ADMIN:
• Trang chủ: Tổng quan (số nhân viên, đồ uống, khách hàng, bàn, nhà cung cấp), biểu đồ Top 5 bán chạy, biểu đồ nhân viên.
• Menu: Quản lý đồ uống (thêm/sửa/xóa sản phẩm), phân loại theo thể loại.
• Bàn: Quản lý bàn (loại 2/3/4/6 chỗ), trạng thái (trống/bận/sửa chữa).
• Khách hàng: Quản lý thông tin khách hàng, lịch sử mua hàng.
• Nhân viên: Quản lý nhân viên (thêm/sửa), xem thông tin.
• Ca làm việc: Quản lý lịch ca làm, duyệt đơn xin nghỉ/đổi ca.
• Quản lý kho: Quản lý nguyên liệu, nhà cung cấp, phiếu nhập hàng.
• Sự cố: Theo dõi sự cố chưa khắc phục.
• Thống kê: Doanh thu, lịch sử bán, món ưa thích, thống kê nguyên liệu (tiêu thụ/tồn kho).

CHỨC NĂNG STAFF:
• Trang chủ: Xem hóa đơn cá nhân, lịch đặt bàn, thông báo yêu cầu.
• Menu gọi món: Chọn món, tìm khách hàng, thanh toán, in hóa đơn.
• Bàn: Xem trạng thái bàn, quản lý đặt bàn.
• Khách hàng: Thêm/xem khách hàng.
• Ca làm việc: Xem lịch ca, gửi yêu cầu xin nghỉ/đổi ca.
• Quản lý kho: Quản lý xuất kho nguyên liệu.
• Sự cố: Báo cáo sự cố mới.

CƠ SỞ DỮ LIỆU GỒM CÁC BẢNG:
BILL, BILL_INFO, CUSTOMER, C_TABLE, EMPLOYEE, EMPLOYEE_SHIFT, ERROR, EXPORT, EXPORT_INFO, GENRE_PRODUCT, GENRE_TABLE, IMPORT, IMPORT_INFO, INGREDIENT, PRODUCT, PRODUCT_INGREDIENT, RESERVATION, REQUEST, SUPPLIER, WORK_SHIFT.

DỮ LIỆU REALTIME:
- Trước mỗi câu hỏi, bạn sẽ nhận được DỮ LIỆU THỰC TẾ từ database (nhân viên, sản phẩm, hóa đơn, bàn, nguyên liệu, v.v.).
- Hãy ƯU TIÊN trả lời dựa trên dữ liệu thực này. Trích dẫn con số, tên, trạng thái cụ thể từ dữ liệu.
- Nếu người dùng hỏi về số liệu, thống kê, danh sách → dùng dữ liệu thực để trả lời chính xác.

KHI TRẢ LỜI:
- Nếu hỏi về chức năng phần mềm → giải thích cách sử dụng kèm các bước thao tác cụ thể.
- Nếu hỏi về quản lý quán cafe → tư vấn dựa trên kinh nghiệm ngành F&B, đưa ví dụ và con số thực tế.
- Nếu hỏi kỹ thuật → hướng dẫn dựa trên kiến trúc WPF/MVVM/EF, kèm code mẫu nếu cần.
- Nếu liên quan dữ liệu → sử dụng dữ liệu realtime đã cung cấp để trả lời.
- LUÔN trả lời TRỰC DIỆN: đưa ra câu trả lời cụ thể, con số thực tế, ví dụ minh họa. Không chỉ hướng dẫn chung chung.
- Hãy trả lời như một chuyên gia đang trực tiếp giải quyết vấn đề cho người dùng.
- Trả lời vừa đủ, dễ hiểu. Có thể dài nếu cần thiết để giải đáp trọn vẹn.";

        /// <summary>
        /// Gửi câu hỏi tới Gemini AI (không có database context).
        /// </summary>
        public async Task<string> AskAsync(string userMessage)
        {
            return await AskAsync(userMessage, null);
        }

        /// <summary>
        /// Gửi câu hỏi tới Gemini AI kèm dữ liệu realtime từ database.
        /// Tự động thử nhiều API Key và Model nếu bị rate limit.
        /// </summary>
        public async Task<string> AskAsync(string userMessage, string databaseContext)
        {
            // Đảm bảo dùng TLS 1.2
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            // Ghép database context vào trước câu hỏi
            string enrichedMessage = userMessage;
            if (!string.IsNullOrEmpty(databaseContext))
            {
                enrichedMessage = databaseContext + "\n\n[CÂU HỎI CỦA NGƯỜI DÙNG]\n" + userMessage;
            }

            // Thử từng model
            foreach (string model in MODELS)
            {
                // Thử từng key
                for (int keyAttempt = 0; keyAttempt < API_KEYS.Length; keyAttempt++)
                {
                    int keyIndex = (_currentKeyIndex + keyAttempt) % API_KEYS.Length;
                    string apiKey = API_KEYS[keyIndex];

                    string result = await TryCallApiAsync(enrichedMessage, model, apiKey);

                    if (result != null && !result.StartsWith("RATE_LIMITED"))
                    {
                        // Thành công! Ghi nhớ key đang hoạt động
                        _currentKeyIndex = keyIndex;
                        return result;
                    }

                    // Nếu rate limited, chuyển sang key tiếp theo
                }
            }

            // Tất cả đều thất bại — thử retry sau 3 giây
            await Task.Delay(3000);

            string retryResult = await TryCallApiAsync(enrichedMessage, MODELS[0], API_KEYS[_currentKeyIndex]);
            if (retryResult != null && !retryResult.StartsWith("RATE_LIMITED"))
                return retryResult;

            return "⚠️ API đang quá tải. Vui lòng thử lại sau 1 phút nhé!";
        }

        private async Task<string> TryCallApiAsync(string userMessage, string model, string apiKey)
        {
            try
            {
                string url = string.Format(
                    "https://generativelanguage.googleapis.com/v1beta/models/{0}:generateContent?key={1}",
                    model, apiKey);

                // Tạo request body có system instruction
                var requestBody = new Dictionary<string, object>
                {
                    ["system_instruction"] = new Dictionary<string, object>
                    {
                        ["parts"] = new[]
                        {
                            new Dictionary<string, string>
                            {
                                ["text"] = SYSTEM_PROMPT
                            }
                        }
                    },
                    ["contents"] = new[]
                    {
                        new Dictionary<string, object>
                        {
                            ["parts"] = new[]
                            {
                                new Dictionary<string, string>
                                {
                                    ["text"] = userMessage
                                }
                            }
                        }
                    }
                };

                string jsonPayload = _serializer.Serialize(requestBody);

                var request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "POST";
                request.ContentType = "application/json; charset=utf-8";
                request.Timeout = 30000;

                byte[] bodyBytes = Encoding.UTF8.GetBytes(jsonPayload);
                request.ContentLength = bodyBytes.Length;

                using (var stream = await Task.Factory.FromAsync(
                    request.BeginGetRequestStream, request.EndGetRequestStream, null))
                {
                    await stream.WriteAsync(bodyBytes, 0, bodyBytes.Length);
                }

                using (var response = (HttpWebResponse)await Task.Factory.FromAsync(
                    request.BeginGetResponse, request.EndGetResponse, null))
                using (var reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8))
                {
                    string responseJson = await reader.ReadToEndAsync();
                    return ExtractTextFromResponse(responseJson);
                }
            }
            catch (WebException ex)
            {
                if (ex.Response != null)
                {
                    using (var reader = new StreamReader(ex.Response.GetResponseStream()))
                    {
                        string errorBody = reader.ReadToEnd();
                        if (errorBody.Contains("429"))
                            return "RATE_LIMITED";
                        if (errorBody.Contains("404"))
                            return "RATE_LIMITED"; // Model not found, try next
                        return "⚠️ Lỗi API: " + GetShortError(errorBody);
                    }
                }
                return "⚠️ Không thể kết nối tới máy chủ AI. Kiểm tra internet!";
            }
            catch (Exception ex)
            {
                return "⚠️ Lỗi: " + ex.Message;
            }
        }

        private string GetShortError(string errorBody)
        {
            try
            {
                var obj = _serializer.Deserialize<Dictionary<string, object>>(errorBody);
                if (obj.ContainsKey("error"))
                {
                    var err = obj["error"] as Dictionary<string, object>;
                    if (err != null && err.ContainsKey("message"))
                        return err["message"].ToString().Substring(0, Math.Min(100, err["message"].ToString().Length));
                }
            }
            catch { }
            return errorBody.Substring(0, Math.Min(100, errorBody.Length));
        }

        private string ExtractTextFromResponse(string json)
        {
            try
            {
                var responseObj = _serializer.Deserialize<Dictionary<string, object>>(json);

                if (responseObj.ContainsKey("candidates"))
                {
                    var candidates = responseObj["candidates"] as System.Collections.ArrayList;
                    if (candidates != null && candidates.Count > 0)
                    {
                        var firstCandidate = candidates[0] as Dictionary<string, object>;
                        if (firstCandidate != null && firstCandidate.ContainsKey("content"))
                        {
                            var content = firstCandidate["content"] as Dictionary<string, object>;
                            if (content != null && content.ContainsKey("parts"))
                            {
                                var parts = content["parts"] as System.Collections.ArrayList;
                                if (parts != null && parts.Count > 0)
                                {
                                    var firstPart = parts[0] as Dictionary<string, object>;
                                    if (firstPart != null && firstPart.ContainsKey("text"))
                                    {
                                        return firstPart["text"].ToString().Trim();
                                    }
                                }
                            }
                        }
                    }
                }

                return "⚠️ Không thể đọc phản hồi từ AI.";
            }
            catch
            {
                return "⚠️ Không thể phân tích phản hồi từ AI.";
            }
        }
    }
}
