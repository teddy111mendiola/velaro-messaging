using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using Velaro.Messaging.Data;

namespace Velaro.Messaging.ViewModels
{
    public class SurveyViewModel
    {
        public SurveyViewModel()
        {
        }

        public SurveyViewModel(Survey survey)
        {
            if (survey == null)
            {
                return;
            }

            if (survey.Questions == null)
            {
                throw new Exception("questions weren't included in the survey");
            }

            Id = survey.Id;
            Name = survey.Name;
            Questions = survey.Questions.Select(question => new SurveyQuestionViewModel
            {
                Id = question.Id,
                Type = question.Type,
                Text = question.Text,
                Options = JsonConvert.DeserializeObject<IEnumerable<string>>(question.Options),
                CrmOptions = DeserializeCrmOptions(question.CrmOptions),
                Required = question.Required,
                Variable = question.Variable,
            });
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public IEnumerable<SurveyQuestionViewModel> Questions { get; set; } = new List<SurveyQuestionViewModel>();

        public static IEnumerable<SurveyViewModel> ToList(List<Survey> surveys) =>
            surveys.Select(survey => new SurveyViewModel(survey));
        
        private static Dictionary<string, string> DeserializeCrmOptions(string crmOptions)
        {
            if (string.IsNullOrEmpty(crmOptions) || crmOptions == "[]")
            {
                return new Dictionary<string, string>();
            }
    
            try
            {
                return JsonConvert.DeserializeObject<Dictionary<string, string>>(crmOptions) ?? new Dictionary<string, string>();
            }
            catch
            {
                return new Dictionary<string, string>();
            }
        }
    }

    public class SurveyQuestionViewModel
    {
        public int Id { get; set; }
        public string Type { get; set; }
        public string Text { get; set; }
        public IEnumerable<string> Options { get; set; }
        public Dictionary<string,string> CrmOptions { get; set; }
        public string Variable { get; set; }
        public bool Required { get; set; }
    }
}