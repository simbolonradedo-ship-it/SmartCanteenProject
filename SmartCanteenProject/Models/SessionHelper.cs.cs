
using Microsoft.AspNetCore.Http;
using System.Text.Json;

namespace SmartCanteenProject.Models
{
    public static class SessionHelper
    {
        public static void SetObject(
            this ISession session,
            string key,
            object value)
        {
            session.SetString(
                key,
                JsonSerializer.Serialize(value));
        }

        public static T? GetObject<T>(
            this ISession session,
            string key)
        {
            string? value = session.GetString(key);

            if (value == null)
                return default;

            return JsonSerializer.Deserialize<T>(value);
        }
    }
}
