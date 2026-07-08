using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;

namespace CuaHangDienTu.Infrastructure // Đã chuyển sang namespace Models để Controller tự nhận diện không bị lỗi missing directive
{
    public static class SessionHelper
    {
        // 1. Hàm lưu dữ liệu vào Session (Đổi tên thành SetJson)
        public static void SetJson(this ISession session, string key, object value)
        {
            session.SetString(key, JsonConvert.SerializeObject(value));
        }

        // 2. Hàm lấy dữ liệu từ Session (Đổi tên thành GetJson)
        public static T? GetJson<T>(this ISession session, string key)
        {
            var value = session.GetString(key);
            return value == null ? default(T) : JsonConvert.DeserializeObject<T>(value);
        }
    }
}