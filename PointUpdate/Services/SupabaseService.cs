using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using PointUpdate.Models;

namespace PointUpdate.Services
{
    public class SupabaseService
    {
        private static readonly string supabaseUrl = "https://mwmziysgcanlootubsqx.supabase.co";
        private static readonly string apiKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6Im13bXppeXNnY2FubG9vdHVic3F4Iiwicm9sZSI6ImFub24iLCJpYXQiOjE3NDY4NjQ4NDUsImV4cCI6MjA2MjQ0MDg0NX0.CtbETesmvxeWDUrPUX-fl2iYrOQtomkR6-_Z-A5Xik8";

        private static HttpClient CreateClient()
        {
            var client = new HttpClient();
            client.BaseAddress = new Uri(supabaseUrl);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
            client.DefaultRequestHeaders.Add("apikey", apiKey);
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            return client;
        }

        //public static async Task<List<PointTable>> GetContactsAsync()
        //{
        //    var client = CreateClient();
        //    var response = await client.GetAsync("/rest/v1/PointTable");
        //    response.EnsureSuccessStatusCode();
        //    return await response.Content.ReadFromJsonAsync<List<PointTable>>();
        //}

        //public static async Task<bool> InsertContactAsync(PointTable contact)
        //{
        //    var client = CreateClient();
        //    var json = JsonSerializer.Serialize(contact);
        //    var content = new StringContent(json, Encoding.UTF8, "application/json");
        //    var response = await client.PostAsync("/rest/v1/PointTable", content);
        //    return response.IsSuccessStatusCode;
        //}

        //public static async Task<bool> InsertHistoryEntryAsync(PointsHistoryEntry entry)
        //{
        //    var client = CreateClient();
        //    var json = JsonSerializer.Serialize(entry);
        //    var content = new StringContent(json, Encoding.UTF8, "application/json");
        //    var response = await client.PostAsync("/rest/v1/PointsHistoryEntry", content);
        //    return response.IsSuccessStatusCode;
        //}

        public static async Task<bool> InsertHistoryAsync(PointsHistory history)
        {
            var client = CreateClient();
            // Serialize to JsonNode so we can remove fields
            var jsonNode = JsonSerializer.SerializeToNode(history)?.AsObject();

            // Remove the "IsSynced" property
            if (jsonNode != null && jsonNode.ContainsKey("IsSynced"))
                jsonNode.Remove("IsSynced");

            var cleanedJson = jsonNode?.ToJsonString();

            var content = new StringContent(cleanedJson, Encoding.UTF8, "application/json");
            var response = await client.PostAsync("/rest/v1/PointTable", content);
            return response.IsSuccessStatusCode;
        }
    }
}