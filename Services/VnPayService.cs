using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using DoAn.Models;

namespace DoAn.Services
{
    public class VnPayService
    {
        private readonly IConfiguration _config;

        public VnPayService(IConfiguration config)
        {
            _config = config;
        }

        public string CreatePaymentUrl(HttpContext context, Order order, string returnUrl)
        {
            var tmnCode = _config["VnPay:TmnCode"] ?? "R5MOV9K9";
            var hashSecret = _config["VnPay:HashSecret"] ?? "WFKAPCYTRZJQUNJVVIOEFYPMBVCNSHCX";
            var baseUrl = _config["VnPay:BaseUrl"] ?? "https://sandbox.vnpayment.vn/paymentv2/vpcpay.html";
            var version = _config["VnPay:Version"] ?? "2.1.0";
            var command = _config["VnPay:Command"] ?? "pay";
            var currCode = _config["VnPay:CurrCode"] ?? "VND";
            var locale = _config["VnPay:Locale"] ?? "vn";

            var vnpParams = new SortedDictionary<string, string>(StringComparer.Ordinal)
            {
                { "vnp_Version", version },
                { "vnp_Command", command },
                { "vnp_TmnCode", tmnCode },
                { "vnp_Amount", ((long)(order.TotalAmount * 100)).ToString() },
                { "vnp_CreateDate", DateTime.Now.ToString("yyyyMMddHHmmss") },
                { "vnp_CurrCode", currCode },
                { "vnp_IpAddr", GetIpAddress(context) },
                { "vnp_Locale", locale },
                { "vnp_OrderInfo", $"Thanh toan don hang #{order.OrderCode}" },
                { "vnp_OrderType", "other" },
                { "vnp_ReturnUrl", returnUrl },
                { "vnp_TxnRef", order.OrderCode }
            };

            var queryBuilder = new StringBuilder();
            foreach (var kv in vnpParams)
            {
                if (!string.IsNullOrEmpty(kv.Value))
                {
                    queryBuilder.Append(WebUtility.UrlEncode(kv.Key));
                    queryBuilder.Append('=');
                    queryBuilder.Append(WebUtility.UrlEncode(kv.Value));
                    queryBuilder.Append('&');
                }
            }

            var rawQuery = queryBuilder.ToString().TrimEnd('&');
            var secureHash = HmacSha512(hashSecret, rawQuery);
            return $"{baseUrl}?{rawQuery}&vnp_SecureHash={secureHash}";
        }

        public bool ValidateSignature(IQueryCollection query)
        {
            var hashSecret = _config["VnPay:HashSecret"] ?? "WFKAPCYTRZJQUNJVVIOEFYPMBVCNSHCX";
            var receivedHash = query["vnp_SecureHash"].ToString();
            if (string.IsNullOrEmpty(receivedHash)) return false;

            var vnpParams = new SortedDictionary<string, string>(StringComparer.Ordinal);
            foreach (var kv in query)
            {
                if (!string.IsNullOrEmpty(kv.Key)
                    && kv.Key.StartsWith("vnp_", StringComparison.Ordinal)
                    && kv.Key != "vnp_SecureHash"
                    && kv.Key != "vnp_SecureHashType"
                    && !string.IsNullOrEmpty(kv.Value))
                {
                    vnpParams[kv.Key] = kv.Value.ToString();
                }
            }

            var data = new StringBuilder();
            foreach (var kv in vnpParams)
            {
                data.Append(WebUtility.UrlEncode(kv.Key));
                data.Append('=');
                data.Append(WebUtility.UrlEncode(kv.Value));
                data.Append('&');
            }

            var checkHash = HmacSha512(hashSecret, data.ToString().TrimEnd('&'));
            return string.Equals(checkHash, receivedHash, StringComparison.OrdinalIgnoreCase);
        }

        private static string GetIpAddress(HttpContext context)
        {
            try
            {
                var remoteIp = context.Connection.RemoteIpAddress;
                if (remoteIp == null) return "127.0.0.1";
                if (remoteIp.AddressFamily == AddressFamily.InterNetworkV6)
                {
                    remoteIp = Dns.GetHostEntry(remoteIp).AddressList
                        .FirstOrDefault(x => x.AddressFamily == AddressFamily.InterNetwork);
                }
                return remoteIp?.ToString() ?? "127.0.0.1";
            }
            catch
            {
                return "127.0.0.1";
            }
        }

        private static string HmacSha512(string key, string inputData)
        {
            var keyBytes = Encoding.UTF8.GetBytes(key);
            var inputBytes = Encoding.UTF8.GetBytes(inputData);
            using var hmac = new HMACSHA512(keyBytes);
            var hashBytes = hmac.ComputeHash(inputBytes);
            return Convert.ToHexString(hashBytes).ToLowerInvariant();
        }
    }
}
