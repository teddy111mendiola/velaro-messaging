using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Services;
using Velaro.Messaging.ViewModels;

namespace Velaro.Messaging.Controllers;

[Route("[controller]")]
public class ChatWindowController(ChatWindowService chatWindowService, MessagingContext context) : ClientControllerBase
{
    [HttpGet("list")]
    public async Task<IActionResult> GetChatWindowsAsync()
    {
        var chatWindows = await chatWindowService.GetChatWindowsAsync(SiteId);
        if (chatWindows == null)
        {
            return NotFound("No chat windows found for this site.");
        }
        return Ok(chatWindows.Select(x => new ChatWindowViewModel(x)));
    }
    
    [HttpGet("get/{chatWindowId}")]
    public async Task<IActionResult> GetChatWindowAsync(int chatWindowId)
    {
        if (chatWindowId <= 0)
        {
            return BadRequest("Invalid chat window ID.");
        }
        
        var chatWindow = await chatWindowService.GetChatWindowAsync(chatWindowId);
        if (chatWindow == null)
        {
            return NotFound("Chat window not found.");
        }
        
        return Ok(new ChatWindowViewModel(chatWindow)); 
    }
    
    [HttpPost("create")]
    public async Task<IActionResult> CreateChatWindowAsync([FromBody] ChatWindowCreateModel model)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        
        var existingChatWindow = await context.ChatWindows.FirstOrDefaultAsync(x => x.Name == model.Name && x.SiteId == SiteId);
        if (existingChatWindow != null)
        {
            return BadRequest("A chat window with this name already exists.");
        }

        var chatWindow = await chatWindowService.CreateChatWindowAsync(SiteId, model, UserId);
        if (chatWindow == null)
        {
            return BadRequest("Failed to create chat window.");
        }
        
        return Ok(new ChatWindowViewModel(chatWindow));
    }
    
    [HttpPost("update/{chatWindowId}")]
    public async Task<IActionResult> UpdateChatWindowAsync(int chatWindowId, [FromForm] ChatWindowUpdateModel model)
    {
        if (chatWindowId <= 0 || !ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        
        var chatWindow = await chatWindowService.GetChatWindowAsync(chatWindowId);
        if (chatWindow == null)
        {
            return NotFound("Chat window not found.");
        }

        var existingChatWindow = await context.ChatWindows
            .FirstOrDefaultAsync(x => x.Name == model.Name && x.SiteId == SiteId && x.Id != chatWindowId);
        
        if (existingChatWindow != null)
        {
            return BadRequest("A chat window with this name already exists.");
        }
        
        var updatedChatWindow = await chatWindowService.UpdateChatWindowAsync(chatWindowId, model, SiteId);
        
        return Ok(new ChatWindowViewModel(updatedChatWindow));
    }
    
    [HttpDelete("delete/{chatWindowId}")]
    public async Task<IActionResult> DeleteChatWindowAsync(int chatWindowId)
    {
        if (chatWindowId <= 0)
        {
            return BadRequest("Invalid chat window ID.");
        }
        
        await chatWindowService.DeleteChatWindowAsync(chatWindowId);
        return NoContent();
    }
}

public class ChatWindowCreateModel
{
    public string Name { get; set; }
}

public class ChatWindowUpdateModel
{
    public string StyleConfig { get; set; }
    public string LanguageConfig { get; set; }
    public string Name { get; set; }
    public IFormFile Logo { get; set; }
    public IFormFile QueueGraphic { get; set; }
}