using System.Net.Http.Headers;
using Microsoft.Extensions.Options;
using TicketFlowApi.Model;
using TicketFlowApi.Services.Interface;

namespace TicketFlowApi.Services.Implementation;

public class TelecomeAbodeSmsService : ISmsService
{
    private readonly HttpClient _httpClient;
    private readonly TelecomeAbode _telecomeSmsSettings;
    private readonly ILogger<TelecomeAbodeSmsService> _logger;
   
    public TelecomeAbodeSmsService(HttpClient httpClient,IOptions<TelecomeAbode> telecomeSmsSettings, ILogger<TelecomeAbodeSmsService> logger)
    {
        _httpClient = httpClient;
        _telecomeSmsSettings = telecomeSmsSettings.Value;
        _logger = logger;  
    }

    public async Task SendSmsAsync(string recipientNumber, string message)
    {
         if (string.IsNullOrWhiteSpace(recipientNumber))
        {
            _logger.LogInformation("SMS sending cancelled: Recipient phone number is empty");
            return;
        }
        if (string.IsNullOrWhiteSpace(_telecomeSmsSettings.BaseUrl) || string.IsNullOrWhiteSpace(_telecomeSmsSettings.ApiKey))
        {
            _logger.LogInformation("TelecomeAbode SMS sending cancelled : BaseUrl or APIKey is empty");
            return;
        }
        
        // recipient phone number 
        // 07052739156,09134928853
        var rawNumbers = recipientNumber.Split(new[]{ ',' } ,StringSplitOptions.RemoveEmptyEntries);
        
        var normalizeList = new List<string>(); 
  
      
        
        // "07052739156,09134928853"
        
        foreach (var num in rawNumbers)
        {
            var cleanPhone = num.Trim();
            
            //If its with "+234",convet it to "0"
            if (cleanPhone.StartsWith("+234"))
            {
                cleanPhone = "0" + cleanPhone.Substring(4);
                
                //+2347037147031 => 07037147031
            }
            else if (cleanPhone.StartsWith("234"))
            {
                cleanPhone = "0" + cleanPhone.Substring(3);
            }
            else if (cleanPhone.StartsWith("+"))
            {
                cleanPhone = cleanPhone.Substring(1);
               // +07037147031;
            }
            normalizeList.Add(cleanPhone);
        }
        
        if (normalizeList.Count == 0)
        {
            _logger.LogInformation("TelecomeAbode SMS sending cancelled : Recipient phone number is empty");
            return;
        }
        
        var bulkTo = string.Join(",", normalizeList);
       

        var reqPayload = new Dictionary<string, string>()
        {
            { "subject", _telecomeSmsSettings.Subject },
            { "bulkPhones", bulkTo },
            { "message", message }
        };
        
        
        try
        {
            
            var content = new FormUrlEncodedContent(reqPayload);
            
            var request = new HttpRequestMessage(HttpMethod.Post, _telecomeSmsSettings.BaseUrl)
            {
                Content = content
            };
            
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _telecomeSmsSettings.ApiKey);
            request.Headers.Add("Accept", "application/json");
            
            _logger.LogInformation($"Sending SMS alert to {bulkTo}  via TelecomAbode..");
            var response = await _httpClient.SendAsync(request);
            var responseContent = await response.Content.ReadAsStringAsync();
            
            _logger.LogInformation($"<====Raw Response From TelecomeAbode====>\n {responseContent}");

            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation($"SMS sent successfully to {bulkTo} via TelecomAbode..");
            }
            else _logger.LogInformation($"Failed to send sms to {bulkTo} via TelecomAbode. Status {response.StatusCode}..");


        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"An error occurred while sending SMS via TelecomAbode to {bulkTo}");
        }
    }
}