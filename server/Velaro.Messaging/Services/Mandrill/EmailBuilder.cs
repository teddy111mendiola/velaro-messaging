using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SendGrid.Helpers.Errors.Model;
using Velaro.Messaging.Services.Mandrill.Models;
using Velaro.Messaging.Services.Mandrill.Requests;

namespace Velaro.Messaging.Services.Mandrill
{
    public class EmailBuilder(string template)
    {
        private const string API_KEY = "md-sdKCQUFjdFBaaCPac1ixqg";
        private string _templateSlug = template;
        private List<EmailAddress> _recipients = new();
        private readonly List<Image> _images = new();
        private readonly List<Tuple<string, dynamic>> _globalVariables = new();
        private readonly List<Tuple<string, string, string>> _recipientVariables = new();
        private string _unsubscriptionId = "";
        private string _html = null;
        private readonly List<Attachment> _attachments = new();
        private string _subject;
        private bool _isHandlebars = false;
        private string _fromEmail = "noreply@velaro.com";
        private string _fromName = "Velaro Chat";

        public EmailBuilder() : this(null) {}

        public static EmailBuilder Create()
        {
            return new EmailBuilder();
        }

        public EmailBuilder WithTemplate(string templateSlug)
        {
            _templateSlug = templateSlug;
            return this;
        }

        public EmailBuilder WithHandlebarsTemplate(string templateSlug)
        {
            _isHandlebars = true;
            return WithTemplate(templateSlug);
        }

        public EmailBuilder WithRecipient(string email)
        {
            if (email == null)
            {
                throw new ArgumentNullException(nameof(email));
            }

            _recipients = [new EmailAddress { Email = email.Trim() }];
            return this;
        }

        public EmailBuilder WithRecipients(string[] emails)
        {
            _recipients = emails.Select(emailAddress => new EmailAddress
            {
                Email = emailAddress.Trim()
            }).ToList();

            return this;
        }

        public EmailBuilder WithSubject(string subject)
        {
            _subject = subject;
            return this;
        }

        public EmailBuilder WithFromEmail(string email)
        {
            _fromEmail = email;
            return this;
        }

        public EmailBuilder WithFromName(string name)
        {
            _fromName = name;
            return this;
        }

        public EmailBuilder WithHtml(string html)
        {
            _html = html;
            return this;
        }

        public EmailBuilder WithUnsubscriptionId(string unsubscriptionId)
        {
            _unsubscriptionId = unsubscriptionId;
            return this;
        }

        public EmailBuilder AddRecipient(string email)
        {
            _recipients.Add(new EmailAddress {Email = email});
            return this;
        }

        public EmailBuilder AddAttachment(string content, string name, string type)
        {
            _attachments.Add(new Attachment
            {
                Content = content,
                Name = name,
                Type = type
            });

            return this;
        }

        public EmailBuilder AddImage(string content, string name, string type)
        {
            _images.Add(new Image
            {
                Content = content,
                Name = name,
                Type = type
            });

            return this;
        }

        public EmailBuilder AddRecipients(string[] addresses)
        {
            if (addresses == null)
            {
                throw new ArgumentNullException(nameof(addresses));
            }

            foreach (var address in addresses)
            {
                AddRecipient(address);
            }

            return this;
        }

        public EmailBuilder AddGlobalVariable(string name, dynamic content)
        {
            _globalVariables.Add(new Tuple<string, dynamic>(name, content));
            return this;
        }

        public EmailBuilder AddGlobalVariables(object obj)
        {
            if (obj == null)
            {
                throw new ArgumentNullException(nameof(obj));
            }

            var properties = obj.GetType().GetProperties();

            foreach (var prop in properties)
            {
                _globalVariables.Add(new Tuple<string, dynamic>(prop.Name, prop.GetValue(obj, null)));
            }
            return this;
        }

        public EmailBuilder AddRecipientVariable(string recipient, string name, string content)
        {
            _recipientVariables.Add(new Tuple<string, string, string>(recipient, name, content));
            return this;
        }

        public async Task SendMessageAsync()
        {
            var api = new MandrillClient(API_KEY);

            var message = new Message
            {
                To = _recipients,
                Subject = _subject,
                Attachments = _attachments,
                FromEmail = _fromEmail,
                FromName = _fromName
            };

            if (_attachments.Any())
            {
                message.Attachments = _attachments;
            }

            if (_images.Any())
            {
                message.Images = _images;
            }

            if (_html != null)
            {
                message.Html = _html;
            }

            var request = new SendMessageRequest(message);
            var response = await api.SendMessageAsync(request);

            foreach (var item in response.Where(x => x.IsUnsubscribed()))
            {
                await HandleUnsubscribedEmailAsync(item.Email);
            }
        }

        public async Task SendTemplateAsync()
        {
            var api = new MandrillClient(API_KEY);
        
            var message = new Message
            {
                To = _recipients,
                Subject = _subject,
                Attachments = _attachments,
                FromEmail = _fromEmail,
                FromName = _fromName
            };

            if (_attachments.Any())
            {
                message.Attachments = _attachments;
            }

            if (_images.Any())
            {
                message.Images = _images;
            }

            if (_isHandlebars)
            {
                message.MergeLanguage = "handlebars";
            }

            if (!string.IsNullOrWhiteSpace(_unsubscriptionId))
            {
                message.Metadata.Add("UnsubscriptionId", _unsubscriptionId);
            }

            if (_html != null)
            {
                message.Html = _html;
            }

            _globalVariables.ForEach(x => message.AddGlobalVariable(x.Item1, x.Item2));
            _recipientVariables.ForEach(x => message.AddRecipientVariable(x.Item1, x.Item2, x.Item3));

            var request = new SendMessageTemplateRequest(message, _templateSlug);
            var response = await api.SendMessageTemplateAsync(request);

            foreach (var item in response.Where(x => x.IsUnsubscribed()))
            {
                await HandleUnsubscribedEmailAsync(item.Email);
            }
        }

        public async Task<string> RenderTemplate()
        {
            var api = new MandrillClient(API_KEY);

            var templateRequest = new TemplateRenderRequest(_templateSlug)
            {
                MergeVars = _globalVariables.Select(o => new GlobalMergeVar { Name = o.Item1, Content = o.Item2 })
            };

            var result = await api.SendTemplateRenderAsync(templateRequest);

            var html = result.Html;

            if (string.IsNullOrEmpty(html))
                throw new NotFoundException($"The email template ({_templateSlug}) was not found.");

            return html;
        }

        private static async Task HandleUnsubscribedEmailAsync(string email)
        {
            // Trace.TraceInformation($"unsubscribing {email} from all scheduled reports");
            // var repository = new UserReportScheduleRepository();
            // await repository.DeleteByEmailAsync(email);
        }
    }
}
