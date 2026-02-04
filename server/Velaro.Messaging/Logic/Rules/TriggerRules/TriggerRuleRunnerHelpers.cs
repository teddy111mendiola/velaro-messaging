using System.Threading.Tasks;

namespace Velaro.Messaging.Logic.Rules.TriggerRules;

public partial class TriggerRuleRunner
{
    public async Task<UseAutomationRuleValue> RunUseAutomationRuleAsync(int siteId, IConvertForEval evalModel)
    {
        return await RunTriggerRuleAsync<UseAutomationRule, UseAutomationRuleValue>(siteId, evalModel);
    }

    public async Task<UseAIRuleValue> RunUseAIRuleAsync(int siteId, IConvertForEval evalModel)
    {
        return await RunTriggerRuleAsync<UseAIRule, UseAIRuleValue>(siteId, evalModel);
    }
    
    public async Task<DetermineChatWindowRuleValue> RunDetermineChatWindowRuleAsync(int siteId,
        IConvertForEval evalModel)
    {
        return await RunTriggerRuleAsync<DetermineChatWindowRule, DetermineChatWindowRuleValue>(siteId,
            evalModel);
    }

    public async Task<DetermineLanguageConfigRuleValue> RunDetermineLanguageConfigRuleAsync(int siteId,
        IConvertForEval evalModel)
    {
        return await RunTriggerRuleAsync<DetermineLanguageConfigRule, DetermineLanguageConfigRuleValue>(siteId,
            evalModel);
    }

    public async Task<DetermineStyleConfigRuleValue> RunDetermineStyleConfigRuleAsync(int siteId,
        IConvertForEval evalModel)
    {
        return await RunTriggerRuleAsync<DetermineStyleConfigRule, DetermineStyleConfigRuleValue>(siteId, evalModel);
    }

    public async Task<ResolveChatRuleValue> RunResolveChatRuleAsync(int siteId, IConvertForEval evalModel)
    {
        return await RunTriggerRuleAsync<ResolveChatRule, ResolveChatRuleValue>(siteId, evalModel);
    }

    public async Task<UseWorkflowOnResolveValue> RunUseWorkflowOnResolveRuleAsync(int siteId, IConvertForEval evalModel)
    {
        return await RunTriggerRuleAsync<UseWorkflowOnResolveRule, UseWorkflowOnResolveValue>(siteId, evalModel);
    }

    public async Task<UseWorkflowOnUnavailableValue> RunUseWorkflowOnUnavailableRuleAsync(int siteId, IConvertForEval evalModel)
    {
        return await RunTriggerRuleAsync<UseWorkflowOnUnavailable, UseWorkflowOnUnavailableValue>(siteId, evalModel);
    }
    
    public async Task<UsePrechatSurveyValue> RunUsePrechatSurveyAsync(int siteId, IConvertForEval evalModel)
    {
        return await RunTriggerRuleAsync<UsePrechatSurveyRule, UsePrechatSurveyValue>(siteId, evalModel);
    }

    public async Task<UsePostchatSurveyValue> RunUsePostchatSurveyAsync(int siteId, IConvertForEval evalModel)
    {
        return await RunTriggerRuleAsync<UsePostchatSurveyRule, UsePostchatSurveyValue>(siteId, evalModel);
    }

    public async Task<UseUnavailableSurveyValue> RunUseUnavailableSurveyAsync(int siteId, IConvertForEval evalModel)
    {
        return await RunTriggerRuleAsync<UseUnavailableSurveyRule, UseUnavailableSurveyValue>(siteId, evalModel);
    }
}