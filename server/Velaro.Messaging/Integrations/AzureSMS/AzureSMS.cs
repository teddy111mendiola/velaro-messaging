using System.Threading.Tasks;
using Azure.Communication.PhoneNumbers;
using Microsoft.AspNetCore.Mvc;
using Velaro.Messaging.Controllers;


namespace Velaro.Messaging.Integrations.AzureSMS;

public class AzureSMS : ClientControllerBase
{
    
    [HttpGet("AzureSMS")]
    public async Task<IActionResult>  getAvailableNumbers()
    {
        // Get a connection string to our Azure Communication Services resource.
        var connectionString = "endpoint=https://velaro-sms.unitedstates.communication.azure.com/;accesskey=b5l8FvbjjUeNn2RC6do9yN74jsFfxmnLofxdE7ItPHUSOdZ99YozThEfZLs6j+XFTA2jsAvYOlbcEXMOxbMmgw==";
        var client = new PhoneNumbersClient(connectionString);
        
        // var endpoint = new Uri("https://velaro-sms.unitedstates.communication.azure.com/");
        // TokenCredential tokenCredential = new DefaultAzureCredential();
        // client = new PhoneNumbersClient(endpoint, tokenCredential);
        
        var capabilities = new PhoneNumberCapabilities(calling:PhoneNumberCapabilityType.None, sms:PhoneNumberCapabilityType.Outbound);
        var searchOptions = new PhoneNumberSearchOptions { AreaCode = "833", Quantity = 1 };

        var searchOperation = await client.StartSearchAvailablePhoneNumbersAsync("US", PhoneNumberType.TollFree, PhoneNumberAssignmentType.Application, capabilities, searchOptions);
        var options = await searchOperation.WaitForCompletionAsync();
        return Ok(options);
    }
}