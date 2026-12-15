using System;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace UsefulTools.Helpers
{
    /// <summary>
    /// 在本地解析三段式 JWT，不验证签名。
    /// </summary>
    internal static class JwtHelper
    {
        private static readonly UTF8Encoding StrictUtf8 = new(false, true);
        private static readonly JsonSerializerOptions Options = new()
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        /// <summary>
        /// 解码令牌的头部和载荷，保留签名原文。
        /// </summary>
        public static (string Header, string Payload, string Signature) Decode(string input)
        {
            string token = input.Trim();
            if (token.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                token = token[7..].TrimStart();
            }

            string[] parts = token.Split('.', 4);
            if (parts.Length != 3 || parts[0].Length == 0 || parts[1].Length == 0)
            {
                throw new FormatException("请输入以英文句点分隔的三段式 JWT。");
            }

            return (DecodeJson(parts[0], "头部"), DecodeJson(parts[1], "载荷"), parts[2]);
        }

        /// <summary>
        /// 将 Base64Url 编码的内容解析为格式化的 JSON 对象。
        /// </summary>
        private static string DecodeJson(string part, string name)
        {
            try
            {
                string base64 = part.Replace('-', '+').Replace('_', '/');
                int padding = (4 - base64.Length % 4) % 4;
                byte[] buffer = new byte[base64.Length];
                if (!Convert.TryFromBase64String(base64 + new string('=', padding), buffer, out int length))
                {
                    throw new FormatException($"JWT {name}的 Base64Url 编码无效。");
                }
                using var document = JsonDocument.Parse(StrictUtf8.GetString(buffer, 0, length));
                if (document.RootElement.ValueKind != JsonValueKind.Object)
                {
                    throw new FormatException($"JWT {name}必须是 JSON 对象。");
                }

                return JsonSerializer.Serialize(document.RootElement, Options);
            }
            catch (Exception ex) when (ex is JsonException or DecoderFallbackException)
            {
                throw new FormatException($"JWT {name}不是有效的 UTF-8 JSON。", ex);
            }
        }
    }
}
