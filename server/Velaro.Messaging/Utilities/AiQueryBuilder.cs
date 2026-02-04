using System;
using System.Collections.Generic;
using System.Linq;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Conversations;
using Velaro.Messaging.Extensions;

namespace Velaro.Messaging.Utilities;

public static class AiQueryExtensions
{
    private static readonly Dictionary<string, string> _map =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["Short"]  = "25 Words",
            ["Medium"] = "50 Words",
            ["Long"]   = "100 Words"
        };
    private static string MapReplyLength(string key)
    {
        if (_map.TryGetValue(key, out var value))
            return value;

        throw new ArgumentException($"Unknown length: {key}", nameof(key));
    }
    public static Query GenerateSummaryQuery(Conversation conversation)
    {
        const string systemMessage = "You are a bot that only summarizes what is given to you.  This will always be in the form of a " +
                                     "conversation between a contact and user.  It is best to keep the summaries brief, but with all the " +
                                     "important information intact.";
        var query = ConversationQueryBuilder(conversation);
        var messages = new Query()
        {
            SystemMessage = systemMessage,
            QueryMessage = query
        };
        return messages;
    }
    
    public static Query GenerateAiResponseQuery(Conversation conversation)
    {
        const string systemMessage =
            "You are a bot that provides a response based on the conversation provided to you.  " +
            "You are to provide a response as if you are the assigned user of the conversations. " +
            "Your response is to be polite and kind. If the last message of the conversation is by the user, " +
            "simply give a response that says must wait for contact to respond";
        var query = ConversationQueryBuilder(conversation);
        var messages = new Query()
        {
            SystemMessage = systemMessage,
            QueryMessage = query
        };
        return messages;
    }

    public static Query GenerateExpandTextQuery(string message)
    {
        const string systemMessage = "You are a bot that only expands upon the text you are given.  " +
                                     "You must keep the original message, and only expand upon it, by adding to it, and " +
                                     "not changing any part of the original message. Therefore the response should have " +
                                     "the original messages provided, along with the finished message. All responses " +
                                     "should be done as if you are an agent answering a customer about something.  Be sure " +
                                     "That all responses are short and concise";
        var messages = new Query()
        {
            SystemMessage = systemMessage,
            QueryMessage = message
        };
        return messages;
    }

    public static Query GenerateShortenTextQuery(string message)
    {
        const string systemMessage = "You are a bot that only shortens the text you are given.  " +
                                     "You must take the original message and summarize it into a more concise message. You " +
                                     "are always responding as if you are an agent responding to a customer inquiry";
        var messages = new Query()
        {
            SystemMessage = systemMessage,
            QueryMessage = message
        };
        return messages;
    }
    
    public static Query GenerateToneAdjustedMessageQuery(string message, string tone)
    {
        string systemMessage = "You are a bot that only adjusts the tone of the message given to you.  " +
                               "You must take the original message and summarize it into a more concise message, with " +
                               "the new message being more " + tone;
        var messages = new Query()
        {
            SystemMessage = systemMessage,
            QueryMessage = message
        };
        return messages;
    }

    public static Query GenerateSpellingGrammarFixQuery(string message)
    {
        string systemMessage =
            "You are a bot that only fixes spelling and grammar mistakes in the message provided to you. " +
            "You are only to modify the message, and not to add any new details that weren't in the original " +
            "If there are no spelling or grammar mistakes to fix, then keep message as it was.";
        var messages = new Query()
        {
            SystemMessage = systemMessage,
            QueryMessage = message
        };
        return messages;
    }
    
    public static Query ChatQueryCreator(Conversation conversation, AIConfiguration config, string vectorResults = null)
    {
        var namePrompt = "";
        if (!string.IsNullOrEmpty(conversation.Contact.Name))
        {
            namePrompt = $"They said their name is {conversation.Contact.DisplayName}.";
        }
        var query = ConversationQueryBuilder(conversation);
        var systemPrompt =
            $"You are a support agent meant to help customers with their questions and direct them to answers or links. ";

        var tone = !config.Tone.IsNullOrEmpty() ? config.Tone : "polite";
        
        if (!config.Prompt.IsNullOrEmpty() && vectorResults.IsNullOrEmpty())
        {
            systemPrompt +=
                $"{config.Prompt}. You are to behave with a {tone} tone. {namePrompt} ";
        }

        if (config.Language == "Auto Detect")
        {
            systemPrompt +=
                "You are to detect the language used by the contact and speak in that language back to them. If unsure, use English.";
        }

        if (!config.Language.IsNullOrEmpty() && config.Language != "Auto Detect")
        {
            systemPrompt += $"You are to speak in {config.Language}. ";
        }
        
        if (!vectorResults.IsNullOrEmpty())
        {
            systemPrompt += "Use the following vector information to aid in your answer: " + vectorResults;
            //query = LastMessageQueryBuilder(conversation);
        }

        if (!config.ReplyLength.IsNullOrEmpty())
        {
            systemPrompt += $"You must be polite when responding, and keep the replies {MapReplyLength(config.ReplyLength)} in length.";
        }

        var messages = new Query()
        {
            SystemMessage = systemPrompt,
            QueryMessage = query
        };
        return messages;
    }
    
    private static string ConversationQueryBuilder(Conversation conversation)
    {
        return conversation.Messages.Where(x => x.AiViolationFlag == false).Aggregate("", (current, message) => current  + GetMessageDisplayName(message) + ": "  +message.Text + "\n");
    }

    private static string LastMessageQueryBuilder(Conversation conversation)
    {
        var lastMessage = conversation.Messages
            .Where(x => x.AiViolationFlag == false && x.Type == MessageType.Contact)
            .OrderByDescending(x => x.Timestamp)
            .FirstOrDefault()?
            .Text ?? "Hello";
        return lastMessage;
    }

    private static string GetMessageDisplayName(Message message)
    {
        string name = "";
        switch (message.Type)
        { 
            case "user":
                name = message.User != null ? message.User.DisplayName : message.Type;
                break;
            case "contact":
                name = message.Contact != null ? message.Contact.DisplayName : message.Type;
                break;
            case "bot":
                name = message.Bot != null ? message.Bot.Name : message.Type;
                break;
        }
        return name;
    }
    
    public class Query
    {
        public string SystemMessage;
        public string QueryMessage;
    }
    
}