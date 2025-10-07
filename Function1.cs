using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace funcuserblock
{
    public class Function1
    {
        private readonly ILogger _logger;
        private readonly HttpClient _httpClient;
        private readonly string baseUrl = "https://aca-usersapi.ambitiouswave-9b430fa3.brazilsouth.azurecontainerapps.io";
          

        public Function1(ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<Function1>();
            _httpClient = new HttpClient();
        }

        [Function("Function1")]
        public async Task Run([TimerTrigger("0 */10 * * * *")] TimerInfo myTimer)
        {
            _logger.LogInformation("C# HTTP trigger function iniciou o processamento.");

            try
            {
                var listUsers = await ListUsers();
                var apiUrlBlock = $"{baseUrl}/api/v1/admin/user/block";

                foreach (var user in listUsers)
                {
                    var body = new
                    {
                        id = user.Id,
                        enableBlocking = true
                    };

                    var json = JsonConvert.SerializeObject(body);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");

                    var apiResponse = await _httpClient.PatchAsync(apiUrlBlock, content);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao tentar chamar a API externa.");
            }
        }

        private async Task<List<UserResponse>> ListUsers()
        {
            var apiUrlList = $"{baseUrl}/api/v1/user/listusersnotwofactor";
            var responseUsers = await _httpClient.GetAsync(apiUrlList);
            var content = await responseUsers.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<List<UserResponse>>(content);
            return result;
        }
    }

    public class UserResponse
    {
        public Guid Id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public DateTimeOffset? LockoutEnd { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime Birthdate { get; set; }
        public string NickName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdateAt { get; set; }
        public bool TwoFactorEnabled { get; set; }
    }
}
