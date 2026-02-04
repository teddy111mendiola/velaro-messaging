using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Data.Conversations;
using Velaro.Messaging.Hubs;
using Velaro.Messaging.Logic.Rules;
using Velaro.Messaging.Logic.Rules.TriggerRules;
using Velaro.Messaging.Services;
using Velaro.Messaging.Services.Workflows;
using Velaro.Messaging.Utilities.Models;
using Velaro.Messaging.Cache;
using StackExchange.Redis;
using Velaro.Messaging.AI;
using Velaro.Messaging.Data.Routing;
using Velaro.Messaging.Integrations.WhatsApp;
using Xunit;

namespace Velaro.Messaging.Tests.Services;

public class RoutingServiceTests
{
    private MessagingContext CreateContext()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();
        var options = new DbContextOptionsBuilder<MessagingContext>().UseSqlite(connection).Options;
        var context = new MessagingContext(options);
        context.Database.EnsureDeleted();
        context.Database.EnsureCreated();
        return context;
    }

    private ReadOnlyMessagingContext CreateReadonlyContext()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();
        var options = new DbContextOptionsBuilder<MessagingContext>().UseSqlite(connection).Options;
        var context = new ReadOnlyMessagingContext(options);
        context.Database.EnsureDeleted();
        context.Database.EnsureCreated();
        return context;
    }

    private RoutingService CreateService(MessagingContext context, ReadOnlyMessagingContext readonlyContext)
    {
        var serviceProvider = new ServiceCollection().BuildServiceProvider();
        var httpData = new HttpRequestData(new HttpContextAccessor());
        var evaluator = new ExpressionEvaluator(serviceProvider, httpData);
        var workflowService = new WorkflowService(context, evaluator);

        // setup hub senders
        var messengerProxy = new Mock<IClientProxy>();
        messengerProxy
            .Setup(p => p.SendCoreAsync(It.IsAny<string>(), It.IsAny<object[]>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        var messengerClients = new Mock<IHubClients>();
        messengerClients.Setup(c => c.Group(It.IsAny<string>())).Returns(messengerProxy.Object);
        var messengerHubContext = new Mock<IHubContext<MessengerHub>>();
        messengerHubContext.Setup(c => c.Clients).Returns(messengerClients.Object);
        var messengerHub = new MessengerHubSender(messengerHubContext.Object, readonlyContext);

        var clientProxy = new Mock<IClientProxy>();
        clientProxy
            .Setup(p => p.SendCoreAsync(It.IsAny<string>(), It.IsAny<object[]>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        var clientClients = new Mock<IHubClients>();
        clientClients.Setup(c => c.Group(It.IsAny<string>())).Returns(clientProxy.Object);
        var clientHubContext = new Mock<IHubContext<ClientHub>>();
        clientHubContext.Setup(c => c.Clients).Returns(clientClients.Object);
        var clientHub = new ClientHubSender(clientHubContext.Object, readonlyContext);

        // Mocks for the Redis connection
        var memoryCache = new MemoryCache();
        var subscriber = new Mock<ISubscriber>();
        subscriber.Setup(s => s.Subscribe(
            It.IsAny<RedisChannel>(),
            It.IsAny<Action<RedisChannel, RedisValue>>(),
            CommandFlags.FireAndForget));

        var redis = new Mock<IConnectionMultiplexer>();
        redis.Setup(c => c.GetSubscriber(It.IsAny<object>()))
            .Returns(subscriber.Object);

        var cache = new AppCache(memoryCache, new RedisCache(redis.Object, memoryCache));
        var triggerRunner = new TriggerRuleRunner(evaluator, new RuleService(context, cache));

        // mocked dependencies for AIService
        var openAiService = new Mock<IOpenAIService>().Object;
        var whatsAppSender = new Mock<IWhatsAppMessageSender>().Object;
        var aiFunctions = new Lazy<IAiFunctions>(() => Mock.Of<IAiFunctions>());
        var aiService =
            new Mock<AIService>(context, openAiService, messengerHub, clientHub, whatsAppSender, aiFunctions).Object;

        return new RoutingService(
            new Lazy<AutoAssignService>(() => throw new InvalidOperationException()),
            new Lazy<IAutomationService>(() => throw new InvalidOperationException()),
            new BotProfileService(context, new Lazy<ISiteService>(() => Mock.Of<ISiteService>())),
            context,
            workflowService,
            new Lazy<WorkflowJobProcessor>(() => throw new InvalidOperationException()),
            messengerHub,
            clientHub,
            triggerRunner,
            aiService,
            httpData);
    }

    [Fact]
    public async Task RouteConversationAsync_ConversationNotFound_Throws()
    {
        await using var context = CreateContext();
        await using var readonlyContext = CreateReadonlyContext();
        var service = CreateService(context, readonlyContext);

        var request = new RoutingRequest
        {
            SiteId = 1,
            ConversationBaseId = 1,
            InitiatingUserId = 1,
            OnlyToAgents = true
        };

        var ex = await Assert.ThrowsAsync<Exception>(() => service.RouteConversationAsync(request));
        Assert.Equal("Conversation not found during route.", ex.Message);
    }

    [Fact]
    public async Task RouteConversationAsync_ConversationResolved_Throws()
    {
        await using var context = CreateContext();
        await using var readonlyContext = CreateReadonlyContext();
        var teamUsers = new TeamUser[] { new() { TeamId = 1, UserId = 1 } };
        var contact = new Contact
            { Id = 1, Email = "test_contact@velaro.com", SiteId = 1, FallbackName = "Test Contact" };
        var team = new Team { Id = 1, Name = "Test", SiteId = 1, TeamUsers = teamUsers };
        var user = new WorkspaceUser
            { Id = 1, SiteId = 1, VelaroUserId = 1, Email = "test@velaro.com", DisplayName = "Test User" };
        var routingConfig = new RoutingConfig
        {
            Team = team,
            Id = 1,
            Name = "Test",
            SiteId = 1,
            RoutingAction = RoutingActions.AutoRoute,
            RoutingType = RoutingTypes.RoundRobin,
            UnassignAction = UnassignActions.Nothing,
            UnassignWarningTime = 0,
            UnassignTime = 0,
            AutoResolve = false,
            AutoResolveTime = 0,
            InactiveAgentAction = InactiveAgentActions.UnassignAgent,
            BotAutoReassignment = false,
            BotAutoReassignmentTime = 0
        };
        context.Teams.Add(team);
        context.RoutingConfigs.Add(routingConfig);
        context.WorkspaceUsers.Add(user);
        context.Conversations.Add(new Conversation
        {
            Id = 1,
            SiteId = 1,
            TeamId = 1,
            Team = team,
            ContactId = 1,
            Source = ConversationSource.Web,
            Status = ConversationStatus.Resolved,
            AssignedUser = user,
            Contact = contact
        });
        await context.SaveChangesAsync();

        var service = CreateService(context, readonlyContext);
        var request = new RoutingRequest
        {
            SiteId = 1,
            ConversationBaseId = 1,
            InitiatingUserId = user.VelaroUserId,
            OnlyToAgents = true
        };

        var ex = await Assert.ThrowsAsync<Exception>(() => service.RouteConversationAsync(request));
        Assert.Equal("Cannot route. Conversation has already been resolved.", ex.Message);
    }

    [Fact]
    public async Task RouteConversationAsync_ConversationAlreadyAssigned_Throws()
    {
        await using var context = CreateContext();
        await using var readonlyContext = CreateReadonlyContext();
        var teamUsers = new TeamUser[] { new() { TeamId = 1, UserId = 1 } };
        var contact = new Contact
            { Id = 1, Email = "test_contact@velaro.com", SiteId = 1, FallbackName = "Test Contact" };
        var team = new Team { Id = 1, Name = "Test", SiteId = 1, TeamUsers = teamUsers };
        var user = new WorkspaceUser
            { Id = 1, SiteId = 1, VelaroUserId = 1, Email = "test@velaro.com", DisplayName = "Test User" };
        var routingConfig = new RoutingConfig
        {
            Team = team,
            Id = 1,
            Name = "Test",
            SiteId = 1,
            RoutingAction = RoutingActions.AutoRoute,
            RoutingType = RoutingTypes.RoundRobin,
            UnassignAction = UnassignActions.Nothing,
            UnassignWarningTime = 0,
            UnassignTime = 0,
            AutoResolve = false,
            AutoResolveTime = 0,
            InactiveAgentAction = InactiveAgentActions.UnassignAgent,
            BotAutoReassignment = false,
            BotAutoReassignmentTime = 0
        };
        context.Teams.Add(team);
        context.RoutingConfigs.Add(routingConfig);
        context.WorkspaceUsers.Add(user);
        context.Conversations.Add(new Conversation
        {
            Id = 1,
            SiteId = 1,
            TeamId = 1,
            Team = team,
            ContactId = 1,
            Source = ConversationSource.Web,
            Status = ConversationStatus.Open,
            AssignedUser = user,
            Contact = contact
        });
        await context.SaveChangesAsync();

        var service = CreateService(context, readonlyContext);
        var request = new RoutingRequest
        {
            SiteId = 1,
            ConversationBaseId = 1,
            InitiatingUserId = 1,
            OnlyToAgents = true
        };

        var ex = await Assert.ThrowsAsync<Exception>(() => service.RouteConversationAsync(request));
        Assert.Equal("Cannot route. Conversation already has an assigned user.", ex.Message);
    }

    [Fact]
    public async Task RouteConversationAsync_NoAutoRoute_CompletesWithoutAssignment()
    {
        await using var context = CreateContext();
        await using var readonlyContext = CreateReadonlyContext();
        var teamUsers = new TeamUser[] { new() { TeamId = 1, UserId = 1 } };
        var contact = new Contact
            { Id = 1, Email = "test_contact@velaro.com", SiteId = 1, FallbackName = "Test Contact" };
        var team = new Team { Id = 1, Name = "Test", SiteId = 1, TeamUsers = teamUsers };
        var user = new WorkspaceUser
            { Id = 1, SiteId = 1, VelaroUserId = 1, Email = "test@velaro.com", DisplayName = "Test User" };
        var routingConfig = new RoutingConfig
        {
            Team = team,
            Id = 1,
            Name = "Test",
            SiteId = 1,
            RoutingAction = RoutingActions.Queue,
            RoutingType = RoutingTypes.RoundRobin,
            UnassignAction = UnassignActions.Nothing,
            UnassignWarningTime = 0,
            UnassignTime = 0,
            AutoResolve = false,
            AutoResolveTime = 0,
            InactiveAgentAction = InactiveAgentActions.UnassignAgent,
            BotAutoReassignment = false,
            BotAutoReassignmentTime = 0
        };
        context.Teams.Add(team);
        context.RoutingConfigs.Add(routingConfig);
        context.WorkspaceUsers.Add(user);
        context.Conversations.Add(new Conversation
        {
            Id = 1,
            SiteId = 1,
            TeamId = 1,
            Team = team,
            ContactId = 1,
            Source = ConversationSource.Web,
            Status = ConversationStatus.Open,
            AssignedUserId = null,
            AssignedUser = null,
            Contact = contact
        });
        await context.SaveChangesAsync();

        var service = CreateService(context, readonlyContext);
        var request = new RoutingRequest
        {
            SiteId = 1,
            ConversationBaseId = 1,
            TeamId = 1,
            InitiatingUserId = 1,
            OnlyToAgents = true
        };
        await service.RouteConversationAsync(request);
        var refreshed = await context.ConversationBases.FirstAsync();
        Assert.Null(refreshed.AssignedUserId);
    }
}