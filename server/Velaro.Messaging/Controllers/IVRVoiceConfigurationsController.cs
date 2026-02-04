using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Services;
using Velaro.Messaging.ViewModels;

namespace Velaro.Messaging.Controllers
{
    [Route("[controller]")]
    public class IVRVoiceConfigurationsController : ClientControllerBase
    {
        private readonly MessagingContext _context;
        private readonly IIVRVoiceConfigurationsService _ivrVoiceConfigurationsService;

        public IVRVoiceConfigurationsController(MessagingContext context, IIVRVoiceConfigurationsService ivrVoiceConfigurationsService)
        {
            _context = context;
            _ivrVoiceConfigurationsService = ivrVoiceConfigurationsService;
        }

        [HttpGet]
        public async Task<IActionResult> GetListAsync()
        {
            var configurations = await _context.IVRVoiceConfigurations
                .Where(x => x.SiteId == SiteId)
                .OrderBy(x => x.Name)
                .Select(x => new IVRVoiceConfigurationViewModel
                {
                    Id = x.Id,
                    SiteId = x.SiteId,
                    TeamId = x.TeamId,
                    Name = x.Name,
                    VoiceProvider = x.VoiceProvider,
                    VoiceId = x.VoiceId,
                    Model = x.Model,
                    Speed = x.Speed,
                    Stability = x.Stability,
                    Similarity = x.Similarity,
                    TranscriptionProvider = x.TranscriptionProvider,
                    TranscriptionLanguage = x.TranscriptionLanguage,
                    SpeechModel = x.SpeechModel,
                    VocabularyHints = x.VocabularyHints,
                    InterruptSensitivity = x.InterruptSensitivity,
                    Interruptible = x.Interruptible,
                    ReportInputDuringAgentSpeech = x.ReportInputDuringAgentSpeech,
                    DtmfDetection = x.DtmfDetection,
                    SpeechTimeout = x.SpeechTimeout,
                    SilenceDuration = x.SilenceDuration,
                    MaxSpeechTime = x.MaxSpeechTime,
                    EndOfSpeechTimeout = x.EndOfSpeechTimeout,
                    CreatedAt = x.CreatedAt,
                    UpdatedAt = x.UpdatedAt,
                    CreatedBy = x.CreatedBy,
                    UpdatedBy = x.UpdatedBy
                })
                .ToListAsync();

            return Ok(configurations);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAsync(int id)
        {
            var configuration = await _context.IVRVoiceConfigurations
                .Where(x => x.SiteId == SiteId && x.Id == id)
                .FirstOrDefaultAsync();

            if (configuration == null)
            {
                return NotFound();
            }

            var viewModel = new IVRVoiceConfigurationViewModel
            {
                Id = configuration.Id,
                SiteId = configuration.SiteId,
                TeamId = configuration.TeamId,
                Name = configuration.Name,
                VoiceProvider = configuration.VoiceProvider,
                VoiceId = configuration.VoiceId,
                Model = configuration.Model,
                Speed = configuration.Speed,
                Stability = configuration.Stability,
                Similarity = configuration.Similarity,
                TranscriptionProvider = configuration.TranscriptionProvider,
                TranscriptionLanguage = configuration.TranscriptionLanguage,
                SpeechModel = configuration.SpeechModel,
                VocabularyHints = configuration.VocabularyHints,
                InterruptSensitivity = configuration.InterruptSensitivity,
                Interruptible = configuration.Interruptible,
                ReportInputDuringAgentSpeech = configuration.ReportInputDuringAgentSpeech,
                DtmfDetection = configuration.DtmfDetection,
                SpeechTimeout = configuration.SpeechTimeout,
                SilenceDuration = configuration.SilenceDuration,
                MaxSpeechTime = configuration.MaxSpeechTime,
                EndOfSpeechTimeout = configuration.EndOfSpeechTimeout,
                CreatedAt = configuration.CreatedAt,
                UpdatedAt = configuration.UpdatedAt,
                CreatedBy = configuration.CreatedBy,
                UpdatedBy = configuration.UpdatedBy
            };

            return Ok(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> PostAsync(IVRVoiceConfigurationForm form)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var configuration = new IVRVoiceConfiguration
            {
                SiteId = SiteId,
                TeamId = form.TeamId,
                Name = form.Name,
                VoiceProvider = form.VoiceProvider,
                VoiceId = form.VoiceId,
                Model = form.Model,
                Speed = form.Speed,
                Stability = form.Stability,
                Similarity = form.Similarity,
                TranscriptionProvider = form.TranscriptionProvider,
                TranscriptionLanguage = form.TranscriptionLanguage,
                SpeechModel = form.SpeechModel,
                VocabularyHints = form.VocabularyHints,
                InterruptSensitivity = form.InterruptSensitivity,
                Interruptible = form.Interruptible,
                ReportInputDuringAgentSpeech = form.ReportInputDuringAgentSpeech,
                DtmfDetection = form.DtmfDetection,
                SpeechTimeout = form.SpeechTimeout,
                SilenceDuration = form.SilenceDuration,
                MaxSpeechTime = form.MaxSpeechTime,
                EndOfSpeechTimeout = form.EndOfSpeechTimeout,
                CreatedAt = DateTimeOffset.UtcNow,
                CreatedBy = User.Identity.Name ?? "Unknown"
            };

            _context.IVRVoiceConfigurations.Add(configuration);
            await _context.SaveChangesAsync();

            _ivrVoiceConfigurationsService.ClearCache(SiteId);

            var viewModel = new IVRVoiceConfigurationViewModel
            {
                Id = configuration.Id,
                SiteId = configuration.SiteId,
                TeamId = configuration.TeamId,
                Name = configuration.Name,
                VoiceProvider = configuration.VoiceProvider,
                VoiceId = configuration.VoiceId,
                Model = configuration.Model,
                Speed = configuration.Speed,
                Stability = configuration.Stability,
                Similarity = configuration.Similarity,
                TranscriptionProvider = configuration.TranscriptionProvider,
                TranscriptionLanguage = configuration.TranscriptionLanguage,
                SpeechModel = configuration.SpeechModel,
                VocabularyHints = configuration.VocabularyHints,
                InterruptSensitivity = configuration.InterruptSensitivity,
                Interruptible = configuration.Interruptible,
                ReportInputDuringAgentSpeech = configuration.ReportInputDuringAgentSpeech,
                DtmfDetection = configuration.DtmfDetection,
                SpeechTimeout = configuration.SpeechTimeout,
                SilenceDuration = configuration.SilenceDuration,
                MaxSpeechTime = configuration.MaxSpeechTime,
                EndOfSpeechTimeout = configuration.EndOfSpeechTimeout,
                CreatedAt = configuration.CreatedAt,
                UpdatedAt = configuration.UpdatedAt,
                CreatedBy = configuration.CreatedBy,
                UpdatedBy = configuration.UpdatedBy
            };

            return Ok(viewModel);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutAsync(int id, IVRVoiceConfigurationForm form)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var configuration = await _context.IVRVoiceConfigurations
                .Where(x => x.SiteId == SiteId && x.Id == id)
                .FirstOrDefaultAsync();

            if (configuration == null)
            {
                return NotFound();
            }

            configuration.TeamId = form.TeamId;
            configuration.Name = form.Name;
            configuration.VoiceProvider = form.VoiceProvider;
            configuration.VoiceId = form.VoiceId;
            configuration.Model = form.Model;
            configuration.Speed = form.Speed;
            configuration.Stability = form.Stability;
            configuration.Similarity = form.Similarity;
            configuration.TranscriptionProvider = form.TranscriptionProvider;
            configuration.TranscriptionLanguage = form.TranscriptionLanguage;
            configuration.SpeechModel = form.SpeechModel;
            configuration.VocabularyHints = form.VocabularyHints;
            configuration.InterruptSensitivity = form.InterruptSensitivity;
            configuration.Interruptible = form.Interruptible;
            configuration.ReportInputDuringAgentSpeech = form.ReportInputDuringAgentSpeech;
            configuration.DtmfDetection = form.DtmfDetection;
            configuration.SpeechTimeout = form.SpeechTimeout;
            configuration.SilenceDuration = form.SilenceDuration;
            configuration.MaxSpeechTime = form.MaxSpeechTime;
            configuration.EndOfSpeechTimeout = form.EndOfSpeechTimeout;
            configuration.UpdatedAt = DateTimeOffset.UtcNow;
            configuration.UpdatedBy = User.Identity.Name ?? "Unknown";

            await _context.SaveChangesAsync();

            _ivrVoiceConfigurationsService.ClearCache(SiteId);

            var viewModel = new IVRVoiceConfigurationViewModel
            {
                Id = configuration.Id,
                SiteId = configuration.SiteId,
                TeamId = configuration.TeamId,
                Name = configuration.Name,
                VoiceProvider = configuration.VoiceProvider,
                VoiceId = configuration.VoiceId,
                Model = configuration.Model,
                Speed = configuration.Speed,
                Stability = configuration.Stability,
                Similarity = configuration.Similarity,
                TranscriptionProvider = configuration.TranscriptionProvider,
                TranscriptionLanguage = configuration.TranscriptionLanguage,
                SpeechModel = configuration.SpeechModel,
                VocabularyHints = configuration.VocabularyHints,
                InterruptSensitivity = configuration.InterruptSensitivity,
                Interruptible = configuration.Interruptible,
                ReportInputDuringAgentSpeech = configuration.ReportInputDuringAgentSpeech,
                DtmfDetection = configuration.DtmfDetection,
                SpeechTimeout = configuration.SpeechTimeout,
                SilenceDuration = configuration.SilenceDuration,
                MaxSpeechTime = configuration.MaxSpeechTime,
                EndOfSpeechTimeout = configuration.EndOfSpeechTimeout,
                CreatedAt = configuration.CreatedAt,
                UpdatedAt = configuration.UpdatedAt,
                CreatedBy = configuration.CreatedBy,
                UpdatedBy = configuration.UpdatedBy
            };

            return Ok(viewModel);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var configuration = await _context.IVRVoiceConfigurations
                .Where(x => x.SiteId == SiteId && x.Id == id)
                .FirstOrDefaultAsync();

            if (configuration == null)
            {
                return NotFound();
            }

            _context.IVRVoiceConfigurations.Remove(configuration);
            await _context.SaveChangesAsync();

            _ivrVoiceConfigurationsService.ClearCache(SiteId);

            return Ok();
        }

        [HttpPost("clear-cache")]
        public IActionResult ClearCache()
        {
            _ivrVoiceConfigurationsService.ClearCache(SiteId);
            return Ok(new { message = $"Cache cleared for siteId={SiteId}" });
        }
    }
}
