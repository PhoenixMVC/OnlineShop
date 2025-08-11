namespace Phoenix.Services.ZarinPalService
{
    using Microsoft.Extensions.Options;
    using System.Net.Http;
    using System.Text;
    using System.Text.Json;

    public class ZarinpalClient
    {
        private readonly HttpClient _httpClient;
        private readonly ZarinpalOptions _options;

        public ZarinpalClient(HttpClient httpClient, IOptions<ZarinpalOptions> options)
        {
            _httpClient = httpClient;
            _options = options.Value;
        }

        public async Task<(int Status, string Authority, string ErrorMessage)> RequestPaymentAsync(
                           int amount, string description, string callbackUrl, string mobile, string email)
        {
            var url = _options.PaymentRequestUrl;

            var data = new
            {
                merchant_id = _options.MerchantId,
                amount = amount,
                callback_url = callbackUrl,
                description = description,
                metadata = new
                {
                    mobile = mobile,
                    email = email
                }
            };

            var json = JsonSerializer.Serialize(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(url, content);
            var responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                return (-1, null, "❌ خطا در برقراری ارتباط با زرین‌پال");

            try
            {
                using var resultJson = JsonDocument.Parse(responseBody);
                var root = resultJson.RootElement;

                if (root.TryGetProperty("data", out var dataNode))
                {
                    var status = dataNode.GetProperty("code").GetInt32();

                    if (status == 100)
                    {
                        var authority = dataNode.GetProperty("authority").GetString();
                        return (status, authority, null);
                    }

                    var message = dataNode.GetProperty("message").GetString();
                    return (status, null, $"❌ {message}");
                }

                if (root.TryGetProperty("errors", out var errors))
                {
                    var message = errors.GetProperty("message").GetString();
                    return (-1, null, $"❌ خطا از زرین‌پال: {message}");
                }

                return (-1, null, "❌ پاسخ غیرمنتظره از زرین‌پال دریافت شد");
            }
            catch (JsonException ex)
            {
                return (-1, null, $"❌ خطا در پردازش JSON: {ex.Message}");
            }
        }

        public async Task<(int Status, string RefID, string ErrorMessage)> VerifyPaymentAsync(string authority, int amount)
        {
            var url = _options.PaymentVerifyUrl;

            var data = new
            {
                merchant_id = _options.MerchantId,
                amount = amount,
                authority = authority
            };

            var content = new StringContent(JsonSerializer.Serialize(data), Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(url, content);
            var responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                return (-1, null, "❌ خطا در ارتباط با زرین‌پال (تأیید پرداخت)");

            try
            {
                using var resultJson = JsonDocument.Parse(responseBody);
                var root = resultJson.RootElement;

                if (root.TryGetProperty("data", out var dataNode))
                {
                    var status = dataNode.GetProperty("code").GetInt32();

                    if (status == 100)
                    {
                        var refId = dataNode.GetProperty("ref_id").GetRawText();
                        return (status, refId, null);
                    }

                    var message = dataNode.GetProperty("message").GetString();
                    return (status, null, $"❌ {message}");
                }

                if (root.TryGetProperty("errors", out var errors))
                {
                    var message = errors.GetProperty("message").GetString();
                    return (-1, null, $"❌ خطا از زرین‌پال: {message}");
                }

                return (-1, null, "❌ پاسخ نامعتبر از زرین‌پال");
            }
            catch (JsonException ex)
            {
                return (-1, null, $"❌ خطا در پردازش پاسخ: {ex.Message}");
            }
        }


    }

}
