using Twilio.Exceptions;
using Twilio.Rest.Api.V2010.Account;
using Twilio.TwiML;
using Twilio.TwiML.Voice;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Conversations;
using Task = System.Threading.Tasks.Task;

namespace Velaro.Messaging.Services.Calls;

public abstract class CallWorker
{
    public abstract void OnCallInitiated(Call call);
    public abstract void OnCallNoAnswer(Call call);
    public abstract void  OnCallAnswered(Call call);
    public abstract void OnCallCompleted(Call call);
    public abstract Task AddToConferenceAsync(Call call);
    public abstract Task EndCallAsync(Call call);
}

public class AgentCallWorker() : CallWorker
{
    public override void OnCallInitiated(Call call)
    {
        call.CallState = CallState.ConnectingAgent;
    }
    
    public override void OnCallNoAnswer(Call call)
    {
        call.CallState = CallState.AgentMissed;
    }

    public override void OnCallAnswered(Call call)
    {
        call.CallState = CallState.AgentConnected;
        
    }
    public override void OnCallCompleted(Call call)
    {
        //If call state is "ConnectingAgent" and we are here then the agent didn't answer the call
        call.CallState = call.CallState == CallState.ConnectingAgent ? CallState.AgentMissed : CallState.Completed;
        if (call.CallState == CallState.AgentMissed)
        {
            //End contact call
            _ = EndCallAsync(call);

        }
    }

    public override async Task AddToConferenceAsync(Call call)
    {
        var response = new VoiceResponse();
        response.Append(new Say("Connecting now"));
        var dial = new Dial().Conference(
            call.Id.ToString(),
            endConferenceOnExit: true);
        response.Append(dial);

        var update = new UpdateCallOptions(call.AgentExternalId)
        {
            Twiml = response.ToString()
        };
        await CallResource.UpdateAsync(update);
    }

    public override async Task EndCallAsync(Call call)
    {
        try
        {
            await CallResource.UpdateAsync(
                status: CallResource.UpdateStatusEnum.Completed,
                pathSid: call.ContactExternalId);
        }
        catch (TwilioException ex)
        {
            
        } 
    }
}

public class ContactCallWorker() : CallWorker
{
    public override void OnCallInitiated(Call call)
    {
        call.CallState = CallState.ConnectingContact;
    }
    
    public override void OnCallNoAnswer(Call call)
    {
        call.CallState = CallState.ContactMissed;
    }
    public override void OnCallAnswered(Call call)
    {
        call.CallState = CallState.ContactConnected;
    }
    
    public override void OnCallCompleted(Call call)
    {
        //Visitor didn't answer call
        if (call.CallState == CallState.ConnectingContact)
        {
            call.CallState = CallState.ContactMissed;
        }

        //Agent didn't answer call, we hit the contact OnCallCompleted from the contact's call being automatically ended.
        //Because of this, we do not want to update the call state to completed
        if (call.CallState == CallState.AgentMissed)
        {
            return;
        }
        
        call.CallState = CallState.Completed;
    }

    public override async Task AddToConferenceAsync(Call call)
    {
        var response = new VoiceResponse();
        response.Append(new Say("Connecting now"));
        var dial = new Dial().Conference(
            call.Id.ToString(),
            endConferenceOnExit: true);
        response.Append(dial);

        var update = new UpdateCallOptions(call.ContactExternalId)
        {
            Twiml = response.ToString()
        };
        await CallResource.UpdateAsync(update);
    }
    
    public override async Task EndCallAsync(Call call)
    {
        try
        {
            await CallResource.UpdateAsync(
                status: CallResource.UpdateStatusEnum.Completed,
                pathSid: call.AgentExternalId);
        }
        catch (TwilioException ex)
        {
            
        } 
    }
}