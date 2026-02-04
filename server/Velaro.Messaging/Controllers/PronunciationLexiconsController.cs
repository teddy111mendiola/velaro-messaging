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
    public class PronunciationLexiconsController : ClientControllerBase
    {
        private readonly MessagingContext _context;
        private readonly IPronunciationNormalizationService _pronunciationService;
        public PronunciationLexiconsController(MessagingContext context, IPronunciationNormalizationService pronunciationService)
        {
            _context = context;
            _pronunciationService = pronunciationService;
        }

        [HttpGet]
        public async Task<IActionResult> GetListAsync()
        {
            var lexicons = await _context.PronunciationLexicons
                .Where(x => x.SiteId == SiteId)
                .OrderBy(x => x.Order)
                .ThenBy(x => x.CorrectedText)
                .Select(x => new PronunciationLexiconViewModel
                {
                    Id = x.Id,
                    SiteId = x.SiteId,
                    TeamId = x.TeamId,
                    CorrectedText = x.CorrectedText,
                    Misrecognitions = x.Misrecognitions,
                    Type = x.Type.ToString(),
                    IsActive = x.IsActive,
                    Order = x.Order,
                    Notes = x.Notes,
                    CreatedAt = x.CreatedAt,
                    UpdatedAt = x.UpdatedAt,
                    CreatedBy = x.CreatedBy,
                    UpdatedBy = x.UpdatedBy
                })
                .ToListAsync();

            return Ok(lexicons);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAsync(int id)
        {
            var lexicon = await _context.PronunciationLexicons
                .Where(x => x.SiteId == SiteId && x.Id == id)
                .FirstOrDefaultAsync();

            if (lexicon == null)
            {
                return NotFound();
            }

            var viewModel = new PronunciationLexiconViewModel
            {
                Id = lexicon.Id,
                SiteId = lexicon.SiteId,
                TeamId = lexicon.TeamId,
                CorrectedText = lexicon.CorrectedText,
                Misrecognitions = lexicon.Misrecognitions,
                Type = lexicon.Type.ToString(),
                IsActive = lexicon.IsActive,
                Order = lexicon.Order,
                Notes = lexicon.Notes,
                CreatedAt = lexicon.CreatedAt,
                UpdatedAt = lexicon.UpdatedAt,
                CreatedBy = lexicon.CreatedBy,
                UpdatedBy = lexicon.UpdatedBy
            };

            return Ok(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> PostAsync(PronunciationLexiconForm form)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Parse the type enum
            if (!Enum.TryParse<LexiconType>(form.Type, out var lexiconType))
            {
                return BadRequest("Invalid Type value. Must be 'Speech', 'TTS', or 'Both'.");
            }

            var lexicon = new PronunciationLexicon
            {
                SiteId = SiteId,
                TeamId = form.TeamId,
                CorrectedText = form.CorrectedText,
                Misrecognitions = form.Misrecognitions,
                Type = lexiconType,
                IsActive = form.IsActive,
                Order = form.Order,
                Notes = form.Notes,
                CreatedAt = DateTimeOffset.UtcNow,
                CreatedBy = User.Identity.Name ?? "Unknown"
            };

            _context.PronunciationLexicons.Add(lexicon);
            await _context.SaveChangesAsync();

            _pronunciationService.ClearCache(SiteId);

            var viewModel = new PronunciationLexiconViewModel
            {
                Id = lexicon.Id,
                SiteId = lexicon.SiteId,
                TeamId = lexicon.TeamId,
                CorrectedText = lexicon.CorrectedText,
                Misrecognitions = lexicon.Misrecognitions,
                Type = lexicon.Type.ToString(),
                IsActive = lexicon.IsActive,
                Order = lexicon.Order,
                Notes = lexicon.Notes,
                CreatedAt = lexicon.CreatedAt,
                UpdatedAt = lexicon.UpdatedAt,
                CreatedBy = lexicon.CreatedBy,
                UpdatedBy = lexicon.UpdatedBy
            };

            return Ok(viewModel);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutAsync(int id, PronunciationLexiconForm form)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var lexicon = await _context.PronunciationLexicons
                .Where(x => x.SiteId == SiteId && x.Id == id)
                .FirstOrDefaultAsync();

            if (lexicon == null)
            {
                return NotFound();
            }

            // Parse the type enum
            if (!Enum.TryParse<LexiconType>(form.Type, out var lexiconType))
            {
                return BadRequest("Invalid Type value. Must be 'Speech', 'TTS', or 'Both'.");
            }

            lexicon.TeamId = form.TeamId;
            lexicon.CorrectedText = form.CorrectedText;
            lexicon.Misrecognitions = form.Misrecognitions;
            lexicon.Type = lexiconType;
            lexicon.IsActive = form.IsActive;
            lexicon.Order = form.Order;
            lexicon.Notes = form.Notes;
            lexicon.UpdatedAt = DateTimeOffset.UtcNow;
            lexicon.UpdatedBy = User.Identity.Name ?? "Unknown";

            await _context.SaveChangesAsync();

            _pronunciationService.ClearCache(SiteId);

            var viewModel = new PronunciationLexiconViewModel
            {
                Id = lexicon.Id,
                SiteId = lexicon.SiteId,
                TeamId = lexicon.TeamId,
                CorrectedText = lexicon.CorrectedText,
                Misrecognitions = lexicon.Misrecognitions,
                Type = lexicon.Type.ToString(),
                IsActive = lexicon.IsActive,
                Order = lexicon.Order,
                Notes = lexicon.Notes,
                CreatedAt = lexicon.CreatedAt,
                UpdatedAt = lexicon.UpdatedAt,
                CreatedBy = lexicon.CreatedBy,
                UpdatedBy = lexicon.UpdatedBy
            };

            return Ok(viewModel);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var lexicon = await _context.PronunciationLexicons
                .Where(x => x.SiteId == SiteId && x.Id == id)
                .FirstOrDefaultAsync();

            if (lexicon == null)
            {
                return NotFound();
            }

            _context.PronunciationLexicons.Remove(lexicon);
            await _context.SaveChangesAsync();

            _pronunciationService.ClearCache(SiteId);

            return Ok();
        }

        [HttpPost("clear-cache")]
        public IActionResult ClearCache()
        {
            _pronunciationService.ClearCache(SiteId);
            return Ok(new { message = $"Cache cleared for siteId={SiteId}" });
        }
    }
}
