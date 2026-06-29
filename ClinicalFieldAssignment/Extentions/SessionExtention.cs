using System.Text.Json;

namespace ClinicalFieldAssignment
{
    public static class SessionExtention
    {
        public static T? GetObject<T>(this ISession session, string key)
        {
            var objStr = session.GetString(key);
            T? obj = default(T?);

            if (objStr != null)
            {
                obj = JsonSerializer.Deserialize<T?>(objStr);
            }

            return obj;
        }


        public static void SetObject(this ISession session, string key, object obj)
        {
            session.SetString(key, JsonSerializer.Serialize(obj));
        }
    }
}
