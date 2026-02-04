using System.Collections.Generic;

namespace Velaro.Messaging.ViewModels;

public class WhatsAppWebhookResponse
{
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class Change
    {
        public Value value { get; set; }
        public string field { get; set; }
    }

    public class Contact
    {
        public Profile profile { get; set; }
        public string wa_id { get; set; }
    }

    public class Entry
    {
        public string id { get; set; }
        public List<Change> changes { get; set; }
    }
    
    public class ListReply
    {
        public string id { get; set; }
        public string title { get; set; }
        public string description { get; set; }
    }
    public class ButtonReply
    {
        public string id { get; set; }
        public string title { get; set; }
    }
    
    public class Interactive
    {
        public string type { get; set; }
        public ListReply list_reply { get; set; }
        public ButtonReply button_reply { get; set; }
    }
    
    public class Referral
    {
        public string source_url { get; set; }
        public string source_type { get; set; }
        public string source_id { get; set; }
        public string headline { get; set; }
        public string body { get; set; }
    }

    public class Message
    {
        public string from { get; set; }
        public string id { get; set; }
        public string timestamp { get; set; }
        public Text text { get; set; }
        public string type { get; set; }
        public Interactive interactive { get; set; }
        public Referral referral { get; set; }
    }

    public class Metadata
    {
        public string display_phone_number { get; set; }
        public string phone_number_id { get; set; }
    }

    public class Profile
    {
        public string name { get; set; }
    }

    public class Root
    {
        //public string @object { get; set; }
        public List<Entry> entry { get; set; }
    }

    public class Text
    {
        public string body { get; set; }
    }

    public class Value
    {
        public string messaging_product { get; set; }
        public Metadata metadata { get; set; }
        public List<Contact> contacts { get; set; }
        public List<Message> messages { get; set; }
    }

    

}