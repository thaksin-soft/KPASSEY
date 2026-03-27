using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Net.Http;
using Newtonsoft.Json;
using KPASSET.Model;
using AssetAPI_Client.Models;

namespace KPASSET.Services
{
    public class ApiService
    {
        // ປ່ຽນ IP ນີ້ໃຫ້ກົງກັບເຄື່ອງ NodeJS ຂອງເຈົ້າ (ຖ້າ Run ເຄື່ອງດຽວກັນໃຊ້ localhost)
        private static readonly string BaseUrl = "http://localhost:1500/api";
        private static readonly HttpClient client = new HttpClient();

        // 1. Function ສຳລັບ Login
        public async Task<LoginResponse> LoginAsync(string username, string password)
        {
            try
            {
                var loginData = new { username = username, password = password };
                var json = JsonConvert.SerializeObject(loginData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync($"{BaseUrl}/login", content);
                var responseString = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    // ແປງ JSON ມາເປັນ Class LoginResponse ທີ່ເຮົາສ້າງໄວ້
                    return JsonConvert.DeserializeObject<LoginResponse>(responseString);
                }
                else
                {
                    // ຖ້າ User/Pass ຜິດ ຫຼື Server Error
                    return null;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                return null;
            }
        }

        // 2. Function ສຳລັບ Register
        public async Task<bool> RegisterAsync(RegisterModel user)
        {
            try
            {
                var json = JsonConvert.SerializeObject(user);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync($"{BaseUrl}/register", content);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                return false;
            }
        }

        public async Task<bool> AddAssetAsync(AssetModel asset)
        {
            var json = JsonConvert.SerializeObject(asset);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // ແນບ Token ໄປນຳເພື່ອຄວາມປອດໄພ
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", GlobalData.AccessToken);

            var response = await client.PostAsync($"{BaseUrl}/add-asset", content);
            return response.IsSuccessStatusCode;
        }
    }
}
