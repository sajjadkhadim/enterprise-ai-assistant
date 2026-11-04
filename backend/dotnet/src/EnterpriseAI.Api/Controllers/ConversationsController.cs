using EnterpriseAI.Application.Conversations.CreateConversation;
using EnterpriseAI.Application.Conversations.GetConversations;
using EnterpriseAI.Application.Conversations.SendMessage;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EnterpriseAI.Api.Controllers;

[ApiController]
[Route("api/v1/conversations")]
[Authorize]
public sealed class ConversationsController : ControllerBase
{
    private readonly CreateConversationHandler _createConversationHandler;
    private readonly SendMessageHandler _sendMessageHandler;
    private readonly GetConversationsHandler _getConversationsHandler;

    public ConversationsController(
        CreateConversationHandler createConversationHandler,
        SendMessageHandler sendMessageHandler,
         GetConversationsHandler getConversationsHandler)
    {
        _createConversationHandler = createConversationHandler;
        _sendMessageHandler = sendMessageHandler;
        _getConversationsHandler = getConversationsHandler;
    }

    [HttpGet]
public async Task<ActionResult<IReadOnlyList<ConversationListItem>>> GetAll(
    CancellationToken cancellationToken)
{
    var result =
        await _getConversationsHandler.HandleAsync(
            cancellationToken);

    return Ok(result);
}

    [HttpPost]
    public async Task<ActionResult<CreateConversationResult>> Create(
        [FromBody] CreateConversationRequest request,
        CancellationToken cancellationToken)
    {
        var result =
            await _createConversationHandler.HandleAsync(
                request,
                cancellationToken);

        return Created(
            $"/api/v1/conversations/{result.Id}",
            result);
    }

    

    [HttpPost("{conversationId:guid}/messages")]
    public async Task<ActionResult<SendMessageResult>> SendMessage(
        Guid conversationId,
        [FromBody] SendMessageRequest request,
        CancellationToken cancellationToken)
    {
        // if (conversationId != request.ConversationId)
        // {
        //     return BadRequest(
        //         "Conversation ID in route does not match request.");
        // }

        var result =
            await _sendMessageHandler.HandleAsync(
                conversationId,
                request,
                cancellationToken);

        return Ok(result);
    }
}

