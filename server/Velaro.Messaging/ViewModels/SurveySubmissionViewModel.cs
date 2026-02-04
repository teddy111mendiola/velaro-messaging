using System;
using System.Collections.Generic;
using System.Linq;
using Velaro.Messaging.Data;

namespace Velaro.Messaging.ViewModels
{
    public class SurveySubmissionViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public IEnumerable<SurveyAnswerViewModel> Answers { get; set; } = new List<SurveyAnswerViewModel>();
        
        public SurveySubmissionViewModel(SurveySubmission surveySubmission)
        {
            if (surveySubmission == null)
            {
                return;
            }
            
            if (surveySubmission.Answers == null)
            {
                throw new Exception("answers weren't included in the survey submission");
            }
            
            Id = surveySubmission.Id;
            Name = surveySubmission.Name;
            Type = surveySubmission.Type;
            Answers = surveySubmission.Answers.Select(a => new SurveyAnswerViewModel
            {
                Id = a.Id,
                Question = a.Question,
                Answer = a.Answer,
            }).ToList();
        }
        
        public static IEnumerable<SurveySubmissionViewModel> ToList(List<SurveySubmission> surveys) =>
            surveys.Select(survey => new SurveySubmissionViewModel(survey));
    }
    
    public class SurveyAnswerViewModel
    {
        public int Id { get; set; }
        public string Question { get; set; }
        public string Answer { get; set; }
    }
}
