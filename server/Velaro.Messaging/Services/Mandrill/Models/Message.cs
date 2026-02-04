#nullable disable

using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

namespace Velaro.Messaging.Services.Mandrill.Models
{
    public class Message
    {
        [JsonProperty("html")]
        public string Html { get; set; }

        [JsonProperty("text")]
        public string Text { get; set; }

        [JsonProperty("subject")]
        public string Subject { get; set; }

        [JsonProperty("from_email")]
        public string FromEmail { get; set; }

        [JsonProperty("from_name")]
        public string FromName { get; set; }

        [JsonProperty("to")]
        public IEnumerable<EmailAddress> To { get; set; }

        [JsonProperty("headers")]
        public Headers Headers { get; set; }

        [JsonProperty("important")]
        public bool Important { get; set; }

        [JsonProperty("track_opens")]
        public object TrackOpens { get; set; }

        [JsonProperty("track_clicks")]
        public object TrackClicks { get; set; }

        [JsonProperty("auto_text")]
        public object AutoText { get; set; }

        [JsonProperty("auto_html")]
        public object AutoHtml { get; set; }

        [JsonProperty("inline_css")]
        public object InlineCss { get; set; }

        [JsonProperty("url_strip_qs")]
        public object UrlStripQs { get; set; }

        [JsonProperty("preserve_recipients")]
        public object PreserveRecipients { get; set; }

        [JsonProperty("view_content_link")]
        public object ViewContentLink { get; set; }

        [JsonProperty("bcc_address")]
        public string BccAddress { get; set; }

        [JsonProperty("tracking_domain")]
        public object TrackingDomain { get; set; }

        [JsonProperty("signing_domain")]
        public object SigningDomain { get; set; }

        [JsonProperty("return_path_domain")]
        public object ReturnPathDomain { get; set; }

        [JsonProperty("merge")]
        public bool Merge { get; set; }

        [JsonProperty("merge_language")]
        public string MergeLanguage { get; set; }

        [JsonProperty("global_merge_vars")]
        public List<GlobalMergeVar> GlobalMergeVars { get; set; }

        [JsonProperty("merge_vars")]
        public List<MergeVar> MergeVars { get; set; }

        [JsonProperty("tags")]
        public IEnumerable<string> Tags { get; set; }

        [JsonProperty("subaccount")]
        public string Subaccount { get; set; }

        [JsonProperty("google_analytics_domains")]
        public IEnumerable<string> GoogleAnalyticsDomains { get; set; }

        [JsonProperty("google_analytics_campaign")]
        public string GoogleAnalyticsCampaign { get; set; }

        [JsonProperty("metadata")]
        public Dictionary<string, string> Metadata { get; set; } = new Dictionary<string, string>();

        [JsonProperty("recipient_metadata")]
        public IEnumerable<RecipientMetadata> RecipientMetadata { get; set; }

        [JsonProperty("attachments")]
        public IEnumerable<Attachment> Attachments { get; set; }

        [JsonProperty("images")]
        public IEnumerable<Image> Images { get; set; }

        public void AddGlobalVariable(string name, dynamic content)
        {
            if (GlobalMergeVars == null)
            {
                GlobalMergeVars = new List<GlobalMergeVar>();
            }

            GlobalMergeVars.Add(new GlobalMergeVar {Name = name, Content = content});
        }

        public void AddRecipientVariable(string recipient, string name, dynamic content)
        {
            if (MergeVars == null)
            {
                MergeVars = new List<MergeVar>();
            }

            var mergeVar = MergeVars.FirstOrDefault(x => x.Rcpt == recipient);

            if (mergeVar == null)
            {
                mergeVar = new MergeVar
                {
                    Rcpt = recipient,
                    Vars = new List<GlobalMergeVar>()
                };

                MergeVars.Add(mergeVar);
            }

            mergeVar.Vars.Add(new GlobalMergeVar { Name = name, Content = content });
        }
    }
}