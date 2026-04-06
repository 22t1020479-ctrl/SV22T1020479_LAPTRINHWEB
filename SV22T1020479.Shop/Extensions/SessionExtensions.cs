using System.Text.Json;
using Microsoft.AspNetCore.Http;

namespace SV22T1020479.Shop.Extensions
{
    public static class SessionExtensions
    {
        // Nhóm tên JSON
        public static void SetJson(this ISession session, string key, object value) =>
            session.SetString(key, JsonSerializer.Serialize(value));

        public static T? GetJson<T>(this ISession session, string key)
        {
            var value = session.GetString(key);
            return value == null ? default : JsonSerializer.Deserialize<T>(value);
        }

        // Nhóm tên OBJECT (Trỏ về hàm JSON ở trên để hết lỗi GetObject)
        public static void SetObject(this ISession session, string key, object value) => session.SetJson(key, value);
        public static T? GetObject<T>(this ISession session, string key) => session.GetJson<T>(key);
    }
}