using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Data.Conversations;
using Velaro.Messaging.Services.CRM.NetSuite;
using Velaro.Messaging.Services.Workflows;
using System.Net.Http;

namespace Velaro.Messaging.Customers.Miniwarehousing
{
    public class MiniwarehousingController(IMiniwarehousingService miniwarehousingService, MessagingContext context, INetSuiteWorkflowService netSuiteWorkflowService)
        : Controller
    {
        private readonly string _integrationType = "WorkflowEndpoint";

        [HttpPost("Workflow/RentalQuoteCalculator")]
        public async Task<CustomActionWorkflowResponse> RentalQuoteCalculator([FromBody] RentalQuoteModel quotePayload)
        {
            var response = new CustomActionWorkflowResponse();
            
            var rentalQuote = new NewWorkflowProp
            {
                SaveAsWorkflowProp = true,
                Name = "RentalQuote",
                Value = quotePayload.MonthlyTotal().ToString()
            };
            response.Data.Add(rentalQuote);

            var grossTotal = quotePayload.GrossTotal();
            
            var rentalQuoteTotal = new NewWorkflowProp
            {
                SaveAsWorkflowProp = true,
                Name = "RentalQuoteTotal",
                Value = grossTotal.grossTotal.ToString()
            };
            response.Data.Add(rentalQuoteTotal);
            
            var deliveryFee = new NewWorkflowProp
            {
                SaveAsWorkflowProp = true,
                Name = "Delivery",
                Value = grossTotal.deliveryFee.ToString()
            };
            response.Data.Add(deliveryFee);
            
            return response;
        }
        
        [HttpPost("Workflow/RentalQuoteZipCode")]
        public async Task<CustomActionWorkflowResponse> RentalQuoteZipCode([FromBody] RentalQuoteZipCodeModel zipPayload)
        {
            var zone = await miniwarehousingService.ZipCodeLookUp(zipPayload.ZipCode);
            var response = new CustomActionWorkflowResponse();
            var data = new NewWorkflowProp
            {
                SaveAsWorkflowProp = true,
                Name = "DeliveryZone",
                Value = zone
            };
            response.Data.Add(data);
            
            return response;
        }
        
        [HttpPost("Workflow/MiniwarehousingCreateLead")]
        public async Task<IActionResult> MiniwarehousingCreateLeadFromWorkflowAsync([FromBody] dynamic data)
        {
            string jobId = Convert.ToString(data.jobId);
            var conversation = await GetConversation(jobId);
            var config = await GetNetSuiteConfig(conversation);
            
            
            DateTime now = DateTime.UtcNow;
            var formattedDate = now.ToString("yyyy-MM-ddTHH:mm:ssZ");

            data["custentity_last_visit_date"] = formattedDate;
            data["custentity_num_of_visits"] = 1;
            

            await netSuiteWorkflowService.CreateNetSuiteCustomer(config, conversation, data, "Lead");

            return Ok();
        }
        
        [HttpPost("Workflow/MiniwarehousingUpdateLead")]
        public async Task<IActionResult> MiniwarehousingUpdateLeadFromWorkflowAsync([FromBody] dynamic data)
        {
            string jobId = Convert.ToString(data.jobId);
            var conversation = await GetConversation(jobId);
            var config = await GetNetSuiteConfig(conversation);

            DateTime now = DateTime.UtcNow;
            var formattedDate = now.ToString("yyyy-MM-ddTHH:mm:ssZ");
            
            int custentity_num_of_visits = 1;

            if (data.custentity_num_of_visits != null)
            {
                string visitCountStr = Convert.ToString(data.custentity_num_of_visits);
                if (int.TryParse(visitCountStr, out int visitCount))
                {
                    custentity_num_of_visits = visitCount + 1;
                }
                else
                {
                    custentity_num_of_visits = 1;
                }
            }
            else
            {
                custentity_num_of_visits = 1;
            }
            
            data["custentity_last_visit_date"] = formattedDate;
            data["custentity_num_of_visits"] = custentity_num_of_visits;

            await netSuiteWorkflowService.CreateNetSuiteCustomer(config, conversation, data, "Lead", HttpMethod.Patch);

            return Ok();
        }

        
        private async Task<NetSuiteConfig> GetNetSuiteConfig(Conversation conversation)
        {
            var config = await context.NetSuiteConfigs
                .Where(x => x.SiteId == conversation.SiteId)
                //.Where(x => x.Team == conversation.Team)
                .FirstOrDefaultAsync();

            if (config == null)
            {
                throw new Exception("NetSuite config missing");
            }

            return config;
        }
        
        
        private async Task<Conversation> GetConversation(string jobid)
        {
            return await (from c in context.Conversations
                    join wj in context.WorkflowJobs on c.Id equals wj.ConversationBaseId
                    where wj.Id == jobid
                    select c)
                .Include(x => x.Contact)
                .Include(x => x.Team)
                .Include(x => x.Attributes)
                .FirstOrDefaultAsync();
        }

        public class RentalQuoteModel
        {
            public double Delivery { get; set; }
            public double ContainerLength { get; set; }
            public double ContainerStyle { get; set; }
            public double AccessoriesShelving { get; set; }
            public double AccessoriesLocks { get; set; }
            public double AccessoriesLighting { get; set; }
            public double AccessoriesSolar { get; set; }
            public double AccessoriesRamps { get; set; }
            public double Insurance { get; set; }
            public double DamageWaiver { get; set; }
            public int NumberOfMonths { get; set; }
            
            public double MonthlyTotal()
            {
                var (deliveryWithDiscounts, monthlyTotalWithDiscounts) = GetDiscounts(Delivery, NumberOfMonths);
                return monthlyTotalWithDiscounts;
            }
            
            public (double deliveryFee, double grossTotal)  GrossTotal()
            {
                var (deliveryWithDiscounts, monthlyTotalWithDiscounts) = GetDiscounts(Delivery, NumberOfMonths);
                return (deliveryWithDiscounts, ((deliveryWithDiscounts * 2) + //delivery is cost per one direction, so we multiply it by 2 for round trip 
                        (monthlyTotalWithDiscounts * NumberOfMonths)));
            }
            
            private double MonthlyTotalWithoutDelivery()
            {
                return ContainerLength 
                       + ContainerStyle 
                       + AccessoriesShelving 
                       + AccessoriesLocks 
                       + AccessoriesLighting 
                       + AccessoriesSolar 
                       + AccessoriesRamps 
                       + Insurance
                       + DamageWaiver;
            }

            private (double, double) GetDiscounts( double delivery, double numberOfMonths)
            {
                var monthlyTotalWithDiscounts = MonthlyTotalWithoutDelivery();
                switch (numberOfMonths)
                {
                    case 1:
                    {
                        monthlyTotalWithDiscounts *= 2;
                        break;
                    }
                    case >= 6 and < 12:
                    {
                        monthlyTotalWithDiscounts -= 5;
                        break;
                    }
                    case >= 12:
                    {
                        monthlyTotalWithDiscounts -= 10;
                        delivery -= 25;
                        break;
                    }
                }
                return (delivery, monthlyTotalWithDiscounts);
            }
            
        }
        
        public class RentalQuoteZipCodeModel
        {
            public string ZipCode { get; set; }
        }
    }
}
