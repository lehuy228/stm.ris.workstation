using STM.MedicalWorkstation.Application.DTOs;
using STM.MedicalWorkstation.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace STM.MedicalWorkstation.Infrastructure.Services.Auth
{
    public class KeycloakService
    {
        private static async Task<string> GetAdminAccessTokenAsync(HttpClient httpClient, string baseurl)
        {
            string adminUser = "admin";
            string adminPassword = "Anphat123!";
            string clientId = "admin-cli";

            var tokenRequest = new HttpRequestMessage(HttpMethod.Post, $"{baseurl}/realms/master/protocol/openid-connect/token");
            tokenRequest.Content = new FormUrlEncodedContent(new[]
            {
            new KeyValuePair<string, string>("username", adminUser),
            new KeyValuePair<string, string>("password", adminPassword),
            new KeyValuePair<string, string>("grant_type", "password"),
            new KeyValuePair<string, string>("client_id", clientId),
            });

            var tokenResponse = await httpClient.SendAsync(tokenRequest);
            tokenResponse.EnsureSuccessStatusCode();
            var tokenJson = await tokenResponse.Content.ReadAsStringAsync();

            var tokenDoc = JsonDocument.Parse(tokenJson);
            return tokenDoc.RootElement.GetProperty("access_token").GetString();
        }

        /// <summary>
        /// Đổi mật khẩu cho người dùng hiện tại. Trả về null nếu thành công, ngược lại là thông báo lỗi.
        /// </summary>
        public static async Task<string> ChangePasswordAsync(string accessToken, string oldPassword, string newPassword)
        {
            var baseurl = ConfigurationManager.AppSettings["Auth:URL"];
            var realm = ConfigurationManager.AppSettings["Auth:REALM"];
            var clientId = ConfigurationManager.AppSettings["Auth:CLIENTID"];

            var handler = new JwtSecurityTokenHandler();
            var token = handler.ReadJwtToken(accessToken);
            var userID = token.Claims.FirstOrDefault(c => c.Type == "sub")?.Value;
            var username = token.Claims.FirstOrDefault(c => c.Type == "preferred_username")?.Value;

            if (string.IsNullOrEmpty(userID) || string.IsNullOrEmpty(username))
                return "Không xác định được người dùng hiện tại.";

            using (var httpClient = new HttpClient())
            {
                // Xác thực mật khẩu cũ bằng cách xin token với grant_type=password
                // (client phải bật Direct Access Grants trên Keycloak).
                var verifyRequest = new HttpRequestMessage(HttpMethod.Post, $"{baseurl}/realms/{realm}/protocol/openid-connect/token");
                verifyRequest.Content = new FormUrlEncodedContent(new[]
                {
                new KeyValuePair<string, string>("grant_type", "password"),
                new KeyValuePair<string, string>("client_id", clientId),
                new KeyValuePair<string, string>("username", username),
                new KeyValuePair<string, string>("password", oldPassword),
                });

                var verifyResponse = await httpClient.SendAsync(verifyRequest);
                if (!verifyResponse.IsSuccessStatusCode)
                    return "Mật khẩu cũ không đúng.";

                var adminToken = await GetAdminAccessTokenAsync(httpClient, baseurl);

                var resetRequest = new HttpRequestMessage(HttpMethod.Put, $"{baseurl}/admin/realms/{realm}/users/{userID}/reset-password");
                resetRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);
                resetRequest.Content = new StringContent(
                    JsonSerializer.Serialize(new { type = "password", value = newPassword, temporary = false }),
                    Encoding.UTF8, "application/json");

                var resetResponse = await httpClient.SendAsync(resetRequest);
                if (!resetResponse.IsSuccessStatusCode)
                    return $"Đổi mật khẩu thất bại (mã lỗi {(int)resetResponse.StatusCode}).";

                return null;
            }
        }

        public static async Task<KeycloakUserInfo> GetUserInfoFromToken(string accessToken)
        {
            var baseurl = ConfigurationManager.AppSettings["Auth:URL"];
            var realm = ConfigurationManager.AppSettings["Auth:REALM"];
            var handler = new JwtSecurityTokenHandler();
            var token = handler.ReadJwtToken(accessToken);
            var userID = token.Claims.FirstOrDefault(c => c.Type == "sub")?.Value;

            var httpClient = new HttpClient();
            string accessTokenAdmin = await GetAdminAccessTokenAsync(httpClient, baseurl);

            var userRequest = new HttpRequestMessage(HttpMethod.Get, $"{baseurl}/admin/realms/{realm}/users/{userID}");
            userRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessTokenAdmin);

            var userResponse = await httpClient.SendAsync(userRequest);
            userResponse.EnsureSuccessStatusCode();
            var userJson = await userResponse.Content.ReadAsStringAsync();

            var doc = JsonDocument.Parse(userJson);
            var root = doc.RootElement;

            var user = new KeycloakUserInfo
            {
                UserId = root.GetProperty("id").GetString(),
                Username = root.GetProperty("username").GetString(),
                Email = root.TryGetProperty("email", out var email) ? email.GetString() : null,
                FirstName = root.TryGetProperty("firstName", out var firstName) ? firstName.GetString() : null,
                LastName = root.TryGetProperty("lastName", out var lastName) ? lastName.GetString() : null
            };

            if (root.TryGetProperty("attributes", out var attributes))
            {
                if (attributes.TryGetProperty("employeeCode", out var empCode))
                    user.EmployeeCode = empCode[0].GetString();

                if (attributes.TryGetProperty("cccd", out var cccd))
                    user.CCCD = cccd[0].GetString();

                if (attributes.TryGetProperty("hisId", out var hisCode))
                    user.HISCode = hisCode[0].GetString();
            }

            return user;
        }
    }
}
