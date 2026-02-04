using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Velaro.Messaging.Extensions;
using Velaro.Messaging.Services;
using Velaro.Messaging.Services.Mandrill;
using Velaro.Messaging.Services.Workflows;

namespace Velaro.Messaging.Controllers.Public;

//public controller for postman testing
[Route("[controller]")]
public class TestController() : Controller
{
    protected int SiteId => HttpContext.Request.GetClientSiteId().GetValueOrThrow();

    [HttpPost("add")]
    public IActionResult Add([FromBody] AddModel model)
    {
        var sum = model.A + model.B;
        return Ok(new CustomActionWorkflowResponse
        {
            Data =
            [
                new NewWorkflowProp
                {
                    Name = "Sum",
                    Value = sum.ToString(),
                    SaveAsWorkflowProp = true
                }
            ]
        });
    }

    [HttpPost("email")]
    public async Task<IActionResult> Email([FromBody] EmailModel model)
    {
        await EmailBuilder.Create()
            .WithFromName("test")
            .WithFromEmail(model.From)
            .WithRecipient(model.To)
            .WithSubject("test email from velaro")
            .WithHtml(model.Text)
            .SendMessageAsync();
        return Ok();
    }

    [HttpPost("Application/SendRequest")]
    public async Task<IActionResult> SendApplicationRequest([FromBody] ApplicationRequestEmailModel model)
    {
        await EmailBuilder.Create()
            .WithFromName(model.UserName)
            .WithFromEmail(model.From)
            .WithRecipient(model.To)
            .WithSubject("New Integration Application Request")
            .WithHtml(BuildEmailBody(model))
            .SendMessageAsync();
        return Ok();
    }

    public string BuildEmailBody(ApplicationRequestEmailModel model)
    {
        return $@"
            <html>
                <body>
                    <h3>New Application Request</h3>
                    <p><strong>Application Name:</strong> {model.ApplicationName}</p>
                    <p><strong>Application Notes:</strong> {model.ApplicationNotes}</p>
                    <br />
                    <p>Sent by: {model.UserName}</p>
                    <p>SiteID: {SiteId}</p>
                </body>
            </html>";
    }
}

public class AddModel
{
    public int A { get; set; }
    public int B { get; set; }
}

public class EmbeddingModel
{
    public string Query { get; set; }
    public string DatasetId { get; set; }
    public string AIConfigName { get; set; }

    public int SiteId { get; set; }
}

public class EmailModel
{
    public string From { get; set; }
    public string To { get; set; }
    public string Text { get; set; }
}

public class ApplicationRequestEmailModel
{
    public string UserName { get; set; }
    public string From { get; set; }
    public string To { get; set; }
    public string ApplicationName { get; set; }
    public string ApplicationNotes { get; set; }
}