using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Newtonsoft.Json;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Data.Conversations;
using Velaro.Messaging.Data.Invitations;
using Velaro.Messaging.Data.Routing;
using Velaro.Messaging.Data.Scrapers;
using Velaro.Messaging.Data.Workflows;
using Velaro.Messaging.Services;

namespace Velaro.Messaging.Data.Context
{
    public class MessagingContext(DbContextOptions<MessagingContext> options) : DbContext(options)
    {
        public DbSet<AutoResponse> AutoResponses { get; set; }
        public DbSet<CannedResponse> CannedResponses { get; set; }
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<ContactNote> ContactNotes { get; set; }
        public DbSet<ContactTag> ContactTags { get; set; }
        public DbSet<ContactTagAssociation> ContactTagAssociations { get; set; }
        public DbSet<ContactFacebookDetail> ContactFacebookDetails { get; set; }
        public DbSet<ContactTwitterDetail> ContactTwitterDetails { get; set; }
        public DbSet<ConversationBase> ConversationBases { get; set; }
        public DbSet<Call> Calls { get; set; }
        public DbSet<Conversation> Conversations { get; set; }
        public DbSet<WebConversation> WebConversation { get; set; }
        public DbSet<ConversationNote> ConversationNotes { get; set; }
        public DbSet<ConversationTag> ConversationTags { get; set; }
        public DbSet<ConversationTagAssociation> ConversationTagAssociations { get; set; }
        public DbSet<ConversationView> ConversationViews { get; set; }
        public DbSet<ConversationFacebookIntegration> ConversationFacebookIntegrations { get; set; }
        public DbSet<ConversationTwitterIntegration> ConversationTwitterIntegrations { get; set; }
        public DbSet<FacebookIntegration> FacebookIntegrations { get; set; }
        public DbSet<WhatsAppIntegration> WhatsAppIntegrations { get; set; }

        public DbSet<ConversationWhatsAppIntegration> ConversationWhatsAppIntegrations { get; set; }
        public DbSet<Team> Teams { get; set; }
        public DbSet<TeamUser> TeamUsers { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<MessageTranslation> MessageTranslations { get; set; }
        public DbSet<MessageAttachment> MessageAttachments { get; set; }
        public DbSet<MessengerLanguageConfig> MessengerLanguageConfigs { get; set; }
        public DbSet<MessengerStyleConfig> MessengerStyleConfigs { get; set; }
        public DbSet<NetSuiteConfig> NetSuiteConfigs { get; set; }
        public DbSet<NetSuiteMapping> NetSuiteMappings { get; set; }
        public DbSet<NetSuiteRequestToken> NetSuiteRequestTokens { get; set; }
        public DbSet<NotificationSettings> NotificationSettings { get; set; }
        public DbSet<SmsStopMessage> SmsStopMessages { get; set; }
        public DbSet<Tenant> Tenants { get; set; }
        public DbSet<WorkspaceUser> WorkspaceUsers { get; set; }
        public DbSet<TwitterIntegration> TwitterIntegrations { get; set; }
        public DbSet<TwitterRequestToken> TwitterRequestTokens { get; set; }
        public DbSet<TwilioIntegration> TwilioIntegrations { get; set; }
        public DbSet<UploadedFile> UploadedFiles { get; set; }
        public DbSet<WorkSchedule> WorkSchedules { get; set; }
        public DbSet<WorkScheduleShift> WorkScheduleShifts { get; set; }
        public DbSet<WorkScheduleUser> WorkScheduleUsers { get; set; }
        public DbSet<EmailConversation> EmailConversations { get; set; }
        public DbSet<WhatsAppConversation> WhatsAppConversations { get; set; }
        public DbSet<AutomationJob> AutomationJobs { get; set; }
        public DbSet<AIConfiguration> AIConfigurations { get; set; }
        public DbSet<BotProfile> BotProfiles { get; set; }
        public DbSet<Rule> WorkflowRules { get; set; }
        public DbSet<IntegrationLog> IntegrationLogs { get; set; }
        public DbSet<Survey> Surveys { get; set; }
        public DbSet<SurveyQuestion> SurveyQuestions { get; set; }
        public DbSet<ConversationAttribute> ConversationAttributes { get; set; }
        public DbSet<SurveySubmission> SurveySubmissions { get; set; }
        public DbSet<SurveyAnswer> SurveyAnswers { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Deployment> Deployments { get; set; }
        public DbSet<Subscription> Subscriptions { get; set; }
        public DbSet<AIConfigurationScrapedUrl> AIConfigurationScrapedUrls { get; set; }
        public DbSet<Skill> Skills { get; set; }
        public DbSet<SkillUser> SkillUsers { get; set; }
        public DbSet<AgentActivity> AgentActivities { get; set; }
        public DbSet<FormstackConfig> FormstackConfigs { get; set; }
        public DbSet<Workflow> Workflows { get; set; }
        public DbSet<WorkflowJob> WorkflowJobs { get; set; }
        public DbSet<EventTimeline> EventTimelines { get; set; }

        public DbSet<SiteSettings> SiteSettings { get; set; }
        public DbSet<ContactAttribute> ContactAttributes { get; set; }
        public DbSet<Invitation> Invitations { get; set; }
        public DbSet<AzureIndexes> AzureIndexes { get; set; }
        public DbSet<WebTrainingDetail> WebTrainingDetails { get; set; }
        public DbSet<DataDisclosureOptOut> DataDisclosureOptOuts { get; set; }

        public DbSet<InvitationInteraction> InvitationInteractions { get; set; }
        public DbSet<ConversationAssignment> ConversationAssignments { get; set; }
        public DbSet<RoutingConfig> RoutingConfigs { get; set; }
        public DbSet<AccelaCivicConfig> AccelaCivicConfigs { get; set; }
        public DbSet<ChatWindow> ChatWindows { get; set; }
        public DbSet<MSDynamicsConfig> MSDynamicsConfigs { get; set; }
        public DbSet<AccelaMapping> AccelaMappings { get; set; }
        public DbSet<MailgunIntegration> MailgunIntegrations { get; set; }
        public DbSet<ShopifyConfig> ShopifyConfigs { get; set; }
        public DbSet<IVRVoiceConfiguration> IVRVoiceConfigurations { get; set; }
        public DbSet<IVRErrorMessageConfiguration> IVRErrorMessageConfigurations { get; set; }
        public DbSet<PronunciationLexicon> PronunciationLexicons { get; set; }

        public DbSet<ScraperJob> ScraperJobs { get; set; }
        public DbSet<ScrapedPage> ScrapedPages { get; set; }
        public DbSet<ScraperError> ScraperErrors { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            var encryptedStringConverter = new ValueConverter<string, string>(
                v => EncryptionService.Encrypt(v),
                v => EncryptionService.Decrypt(v)
            );

            // Customize the ASP.NET Identity model and override the defaults if needed.
            // For example, you can rename the ASP.NET Identity table names and more.
            // Add your customizations after calling base.OnModelCreating(builder);

            builder.Entity<AutoResponse>(entity =>
            {
                entity.HasOne(x => x.Team)
                    .WithMany(x => x.AutoResponses)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            builder.Entity<CannedResponse>(entity =>
            {
                entity.HasMany(x => x.Teams)
                    .WithMany(x => x.CannedResponses);
            });

            builder.Entity<Contact>(entity =>
            {
                entity.Property(x => x.SiteId).IsRequired();
                entity.Property(x => x.Phone).HasMaxLength(36);
                entity.Property(x => x.Language).HasMaxLength(8).IsRequired();
            });

            builder.Entity<ContactNote>(entity => { entity.Property(x => x.Text).IsRequired(); });

            builder.Entity<ContactTag>(entity => { entity.Property(x => x.Name).HasMaxLength(128).IsRequired(); });

            builder.Entity<ContactTagAssociation>(entity =>
            {
                entity.HasKey(x => new { x.ContactId, x.ContactTagId });
            });

            builder.Entity<ContactFacebookDetail>(entity =>
            {
                entity.Property(x => x.ContactId).IsRequired();
                entity.Property(x => x.FacebookId).HasMaxLength(128).IsRequired();
                entity.HasIndex(x => new { x.ContactId, x.FacebookId }).IsUnique();
            });

            builder.Entity<ContactTwitterDetail>(entity =>
            {
                entity.Property(x => x.ContactId).IsRequired();
                entity.Property(x => x.TwitterId).HasMaxLength(128).IsRequired();
                entity.HasIndex(x => new { x.ContactId, x.TwitterId }).IsUnique();
            });

            builder.Entity<ConversationBase>(entity =>
            {
                entity.Property(x => x.SiteId).IsRequired();
                entity.Property(x => x.ContactId).IsRequired();
                entity.Property(x => x.Status).HasMaxLength(36).IsRequired().IsConcurrencyToken();
                entity.Property(x => x.AssignedUserId).IsConcurrencyToken();
                entity.Property(x => x.TeamId).IsConcurrencyToken();
                entity.Property(x => x.StartTimestamp).IsConcurrencyToken();
                entity.Property(x => x.EndTimestamp).IsConcurrencyToken();
                entity.Property(x => x.Source).IsRequired().HasMaxLength(32);

                entity.HasDiscriminator(x => x.Type)
                    .HasValue<Conversation>(ConversationBaseType.Conversation)
                    .HasValue<Call>(ConversationBaseType.Call);

                entity.HasMany(x => x.WorkflowJobs).WithOne(x => x.ConversationBase)
                    .HasForeignKey(x => x.ConversationBaseId)
                    .IsRequired(false);
            });

            builder.Entity<Conversation>(entity =>
            {
                entity.Property(x => x.Sentiment).HasMaxLength(16);

                entity
                    .HasIndex(x => new { TenantId = x.SiteId, x.Status })
                    .IncludeProperties(x => new
                    {
                        x.ContactId,
                        x.AssignedUserId,
                        x.LastMessageTimestamp,
                        x.LastMessageText,
                        GroupId = x.TeamId,
                        x.Source
                    });

                entity.HasIndex(x => new { TenantId = x.SiteId, GroupId = x.TeamId, x.AssignedUserId, x.Status })
                    .IncludeProperties(x => new
                    {
                        x.ContactId,
                        x.LastMessageTimestamp,
                        x.LastMessageText,
                        x.Source
                    });

                entity.HasIndex(x => new { TenantId = x.SiteId, GroupId = x.TeamId, x.Status })
                    .IncludeProperties(x => new
                    {
                        x.ContactId,
                        x.AssignedUserId,
                        x.LastMessageTimestamp,
                        x.LastMessageText,
                        x.Source
                    });

                entity.HasDiscriminator(x => x.Source)
                    .HasValue<FacebookConversation>(ConversationSource.Facebook)
                    .HasValue<TwitterConversation>(ConversationSource.Twitter)
                    .HasValue<WebConversation>(ConversationSource.Web)
                    .HasValue<TwilioSmsConversation>(ConversationSource.TwilioSms)
                    .HasValue<TwilioIvrConversation>(ConversationSource.TwilioIvr)
                    .HasValue<EmailConversation>(ConversationSource.Email)
                    .HasValue<WhatsAppConversation>(ConversationSource.WhatsApp);
            });


            builder.Entity<WorkflowJob>().HasKey(x => x.Id);

            builder.Entity<Invitation>().HasDiscriminator(x => x.Type)
                .HasValue<BubbleInvitation>("bubble");

            builder.Entity<ConversationNote>(entity => { entity.Property(x => x.Text).IsRequired(); });

            builder.Entity<ConversationTag>(entity => { entity.Property(x => x.Name).HasMaxLength(128).IsRequired(); });

            builder.Entity<ConversationTagAssociation>(entity =>
            {
                entity.HasKey(x => new { ConversationBaseId = x.ConversationBaseId, x.ConversationTagId });
            });

            builder.Entity<ConversationAttribute>(entity =>
            {
                entity.HasKey(x => new { ConversationBaseId = x.ConversationBaseId, x.Name });
            });
            builder.Entity<ContactAttribute>(entity => { entity.HasKey(x => new { x.ContactId, x.Name }); });

            builder.Entity<ConversationFacebookIntegration>(entity =>
            {
                entity.Property(x => x.FacebookIntegrationId).IsRequired();

                entity
                    .HasIndex(x => new { x.ConversationBaseId, x.FacebookIntegrationId })
                    .IsUnique();

                entity.HasOne(x => x.FacebookIntegration)
                    .WithMany(x => x.ConversationFacebookIntegrations)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            builder.Entity<ConversationWhatsAppIntegration>(entity =>
            {
                entity.Property(x => x.WhatsAppIntegrationId).IsRequired();

                entity
                    .HasIndex(x => new { x.ConversationBaseId, x.WhatsAppIntegrationId })
                    .IsUnique();

                entity.HasOne(x => x.WhatsAppIntegration)
                    .WithMany(x => x.ConversationWhatsAppIntegrations)
                    .OnDelete(DeleteBehavior.NoAction);
            });
            builder.Entity<ConversationTwitterIntegration>(entity =>
            {
                entity.Property(x => x.TwitterIntegrationId).IsRequired();

                entity
                    .HasIndex(x => new { x.ConversationBaseId, x.TwitterIntegrationId })
                    .IsUnique();

                entity.HasOne(x => x.TwitterIntegration)
                    .WithMany(x => x.ConversationTwitterIntegrations)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            builder.Entity<ConversationView>(entity =>
            {
                entity.HasKey(x => new { ConversationBaseId = x.ConversationBaseId, x.WorkspaceUserId });

                entity.HasOne(x => x.WorkspaceUser)
                    .WithMany(x => x.ConversationViews)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            builder.Entity<FacebookIntegration>(entity =>
            {
                entity.Property(x => x.AccessToken).HasConversion(encryptedStringConverter);
                entity.HasIndex(x => new { TenantId = x.SiteId, x.PageId }).IsUnique();

                entity.HasOne(x => x.Team)
                    .WithMany(x => x.FacebookIntegrations)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            builder.Entity<Team>(entity => { entity.Property(x => x.Name).IsRequired().HasMaxLength(255); });

            builder.Entity<TeamUser>(entity =>
            {
                entity.HasKey(x => new { x.TeamId, x.UserId });

                entity.HasOne(x => x.User)
                    .WithMany(x => x.TeamUsers)
                    .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(x => x.Team)
                    .WithMany(x => x.TeamUsers)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            builder.Entity<Message>(entity =>
            {
                entity.Property(x => x.Sentiment).HasMaxLength(16);
                entity.Property(x => x.Language).HasMaxLength(8).IsRequired();

                entity.HasOne(x => x.Conversation)
                    .WithMany(x => x.Messages)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            builder.Entity<MessageTranslation>(entity =>
            {
                entity.Property(x => x.Language).HasMaxLength(8).IsRequired();
                entity.Property(x => x.Text).IsRequired();
                entity.HasIndex(x => new { x.MessageId, x.Language }).IsUnique();

                entity.HasOne(x => x.Team)
                    .WithMany(x => x.MessageTranslations)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            builder.Entity<MessageAttachment>(entity =>
            {
                entity.Property(x => x.Type).HasMaxLength(16).IsRequired();
                entity.Property(x => x.Url).HasMaxLength(512);
                entity.Property(x => x.ContentType).HasMaxLength(128);
                entity.Property(x => x.FileName).HasMaxLength(256);
                entity.Property(x => x.BlobName).HasMaxLength(128);
            });

            builder.Entity<MessengerLanguageConfig>(entity =>
            {
                entity.Property(x => x.Greeting).HasMaxLength(256);
                entity.Property(x => x.TeamIntro).HasMaxLength(512);
                entity.Property(x => x.Language).HasMaxLength(32);
            });

            builder.Entity<MessengerStyleConfig>(entity =>
            {
                entity.Property(x => x.BackgroundColor).HasMaxLength(8);
                entity.Property(x => x.ActionColor).HasMaxLength(8);
                entity.Property(x => x.LauncherPosition).HasMaxLength(8);
                entity.Property(x => x.LogoUrl).HasMaxLength(256);
            });

            builder.Entity<NetSuiteConfig>(entity =>
            {
                entity.Property(x => x.DisplayName).IsRequired().HasMaxLength(128);
                entity.Property(x => x.Company).IsRequired().HasMaxLength(128);
                entity.Property(x => x.CreatedBy).IsRequired().HasMaxLength(128);
                entity.Property(x => x.UpdatedBy).HasMaxLength(128);
                entity.Property(x => x.Token).IsRequired().HasConversion(encryptedStringConverter);
                entity.Property(x => x.TokenSecret).IsRequired().HasConversion(encryptedStringConverter);
                entity.Property(x => x.RestletUrl).IsRequired().HasMaxLength(128);
            });

            builder.Entity<SmsStopMessage>(entity =>
            {
                entity.Property(x => x.PhoneNumber).IsRequired().HasMaxLength(36);
                entity.HasIndex(x => new { TenantId = x.SiteId, x.PhoneNumber }).IsUnique();
            });

            builder.Entity<Tenant>(entity =>
            {
                entity.Property(x => x.CompanyName).HasMaxLength(255).IsRequired();
                entity.HasIndex(x => x.SiteId).IsUnique();

                // entity.HasMany(x => x.Contacts)
                //     .WithOne(x => x.Tenant)
                //     .OnDelete(DeleteBehavior.NoAction);

                // entity.HasMany(x => x.Conversations)
                //     .WithOne(x => x.Tenant)
                //     .OnDelete(DeleteBehavior.NoAction);
            });

            builder.Entity<WorkspaceUser>(entity =>
            {
                entity.Property(x => x.Email).HasMaxLength(255).IsRequired();
                entity.Property(x => x.DisplayName).HasMaxLength(255);
                entity.Property(x => x.FirstName).HasMaxLength(255);
                entity.Property(x => x.LastName).HasMaxLength(255);
                entity.Property(x => x.Phone).HasMaxLength(32);
                entity.Property(x => x.Status).HasMaxLength(32);
                entity.Property(x => x.Language).HasMaxLength(8).IsRequired();
                entity.HasIndex(x => new { x.SiteId, x.Email }).IsUnique();

                entity.HasOne(x => x.NotificationSettings)
                    .WithOne(x => x.WorkspaceUser)
                    .HasForeignKey<NotificationSettings>(x => x.WorkspaceUserId);

                entity.HasMany(x => x.TeamUsers)
                    .WithOne(x => x.User)
                    .OnDelete(DeleteBehavior.NoAction);

                entity.Property(e => e.Roles).HasConversion(v => JsonConvert.SerializeObject(v),
                    v => JsonConvert.DeserializeObject<List<string>>(v));
            });

            builder.Entity<TwilioIntegration>(entity =>
            {
                entity.Property(x => x.PhoneNumber).HasMaxLength(36);
                entity.Property(x => x.PhoneNumberSid).HasMaxLength(64);
                entity.Property(x => x.DeletedBy).HasMaxLength(128);

                entity.HasOne(x => x.Team)
                    .WithMany(x => x.TwilioIntegrations)
                    .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(x => x.IVRVoiceConfiguration)
                    .WithMany()
                    .HasForeignKey(x => x.IVRVoiceConfigurationId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            builder.Entity<WhatsAppIntegration>(entity =>
            {
                entity.HasOne(x => x.Team)
                    .WithMany(x => x.WhatsAppIntegrations)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            builder.Entity<TwitterIntegration>(entity =>
            {
                entity.Property(x => x.Token).HasConversion(encryptedStringConverter);
                entity.Property(x => x.TokenSecret).HasConversion(encryptedStringConverter);
                entity.HasIndex(x => new { TenantId = x.SiteId, x.ScreenName }).IsUnique();

                entity.HasOne(x => x.Team)
                    .WithMany(x => x.TwitterIntegrations)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            builder.Entity<EmailConversation>(entity =>
            {
                entity.Property(x => x.Subject).IsRequired();
                entity.Property(x => x.LatestMessageId).IsRequired();
                entity.Property(x => x.LatestReferences).IsRequired();
            });

            builder.Entity<WhatsAppConversation>(entity => { entity.Property(x => x.Phone).IsRequired(); });

            builder.Entity<WorkSchedule>(entity => { entity.Property(x => x.Name).HasMaxLength(128); });

            builder.Entity<AutomationJob>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.HasOne(x => x.Bot)
                    .WithMany(x => x.AutomationJobs)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            builder.Entity<BotProfile>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.HasOne(x => x.Team)
                    .WithMany(x => x.BotProfiles)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            builder.Entity<Rule>(entity => { entity.HasKey(x => x.Id); });

            builder.Entity<Survey>(entity =>
            {
                entity.HasMany(x => x.Questions)
                    .WithOne(x => x.Survey)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<Deployment>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.DeploymentId).IsRequired();
            });

            builder.Entity<Subscription>(entity => { entity.HasKey(x => x.Id); });

            builder.Entity<Role>().Property(e => e.Permissions).HasConversion(v => JsonConvert.SerializeObject(v),
                v => JsonConvert.DeserializeObject<List<string>>(v));

            builder.Entity<AIConfigurationScrapedUrl>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.HasOne(x => x.AIConfiguration);
            });

            builder.Entity<SkillUser>(entity => { entity.HasKey(x => new { x.UserId, x.SkillId }); });

            builder.Entity<EventTimeline>(entity => { entity.HasKey(x => x.Id); });

            builder.Entity<SiteSettings>(entity => { entity.HasKey(x => x.SiteId); });

            builder.Entity<WorkflowJob>(entity =>
            {
                entity.HasOne(x => x.ConversationBase).WithMany(x => x.WorkflowJobs).IsRequired(false);
            });

            builder.Entity<InvitationInteraction>(
                entity => { entity.HasKey(x => new { x.ContactId, x.InvitationId }); });

            builder.Entity<ConversationAssignment>(
                entity =>
                {
                    entity.HasKey(x => new { x.Order, x.ConversationBaseId });
                    entity.HasDiscriminator(x => x.Type)
                        .HasValue<AgentAssignment>(AssignmentType.Agent)
                        .HasValue<AutomationAssignment>(AssignmentType.Automation)
                        .HasValue<WorkflowAssignment>(AssignmentType.Workflow)
                        .HasValue<AiAssignment>(AssignmentType.AI);
                });

            builder.Entity<RoutingConfig>(
                entity =>
                {
                    entity.HasOne(x => x.Team)
                        .WithOne(x => x.RoutingConfig)
                        .HasForeignKey<Team>(x => x.RoutingConfigId)
                        .OnDelete(DeleteBehavior.NoAction);
                });

            builder.Entity<WebTrainingDetail>(
                entity =>
                {
                    entity.HasKey(x => x.Id);
                    entity.Property(x => x.Id).ValueGeneratedOnAdd();
                });

            builder.Entity<MailgunIntegration>(
                entity => { entity.HasKey(x => x.SiteId); });

            builder.Entity<IVRVoiceConfiguration>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Name).HasMaxLength(128);
                entity.Property(x => x.VoiceProvider).HasMaxLength(64);
                entity.Property(x => x.VoiceId).HasMaxLength(128);
                entity.Property(x => x.Model).HasMaxLength(64);
                entity.Property(x => x.TranscriptionProvider).HasMaxLength(64);
                entity.Property(x => x.TranscriptionLanguage).HasMaxLength(16);
                entity.Property(x => x.SpeechModel).HasMaxLength(64);
                entity.Property(x => x.VocabularyHints).HasMaxLength(512);
                entity.Property(x => x.InterruptSensitivity).HasMaxLength(16);
                entity.Property(x => x.Interruptible).HasMaxLength(16);
                entity.Property(x => x.CreatedBy).HasMaxLength(128);
                entity.Property(x => x.UpdatedBy).HasMaxLength(128);

                entity.HasOne(x => x.Team)
                    .WithMany()
                    .HasForeignKey(x => x.TeamId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            builder.Entity<PronunciationLexicon>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.CorrectedText).HasMaxLength(256).IsRequired();
                entity.Property(x => x.Misrecognitions).HasMaxLength(2048).IsRequired();
                entity.Property(x => x.Type).IsRequired();
                entity.Property(x => x.Notes).HasMaxLength(512);
                entity.Property(x => x.CreatedBy).HasMaxLength(128);
                entity.Property(x => x.UpdatedBy).HasMaxLength(128);

                // Index for efficient lookups by SiteId and Type
                entity.HasIndex(x => new { x.SiteId, x.Type, x.IsActive });

                entity.HasOne(x => x.Team)
                    .WithMany()
                    .HasForeignKey(x => x.TeamId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            builder.Entity<ScraperJob>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.SiteId).IsRequired();
                entity.Property(x => x.JobId).HasMaxLength(128).IsRequired();
                entity.HasIndex(x => x.JobId).IsUnique();
                entity.Property(x => x.Name).HasMaxLength(256).IsRequired();
                entity.Property(x => x.Status).HasMaxLength(32).IsRequired();
                entity.Property(x => x.OutputFile).HasMaxLength(512);
                entity.Property(x => x.Progress).HasDefaultValue(0);
                entity.Property(x => x.PagesScraped).HasDefaultValue(0);
                entity.Property(x => x.TotalUrls).HasDefaultValue(0);
                entity.Property(x => x.CanResume).HasDefaultValue(false);
                entity.HasIndex(x => x.SiteId);
                entity.HasIndex(x => new { x.SiteId, x.Status });
                entity.HasMany(x => x.ScrapedPages)
                    .WithOne(x => x.ScraperJob)
                    .HasForeignKey(x => x.ScraperJobId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasMany(x => x.ScraperErrors)
                    .WithOne(x => x.ScraperJob)
                    .HasForeignKey(x => x.ScraperJobId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<ScrapedPage>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.SiteId).IsRequired();
                entity.Property(x => x.Url).HasMaxLength(2048).IsRequired();
                entity.Property(x => x.Title).HasMaxLength(512);
                entity.Property(x => x.ContentHash).HasMaxLength(128);
                entity.Property(x => x.ContentType).HasMaxLength(64);
                entity.Property(x => x.LanguageCode).HasMaxLength(8);
                entity.Property(x => x.Region).HasMaxLength(16);
                entity.Property(x => x.Success).HasDefaultValue(false);
                entity.Property(x => x.IsFaq).HasDefaultValue(false);
                entity.Property(x => x.IsProduct).HasDefaultValue(false);
                entity.Property(x => x.CharCount).HasDefaultValue(0);
                entity.Property(x => x.WordCount).HasDefaultValue(0);
                entity.HasIndex(x => x.SiteId);
                entity.HasIndex(x => new { x.ScraperJobId, x.Success });
                entity.HasIndex(x => x.ContentHash);
                entity.HasIndex(x => new { x.SiteId, x.ScraperJobId });
            });

            builder.Entity<ScraperError>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.SiteId).IsRequired();
                entity.Property(x => x.ErrorCategory).HasMaxLength(64).IsRequired();
                entity.Property(x => x.ErrorMessage).HasMaxLength(1024).IsRequired();
                entity.Property(x => x.Url).HasMaxLength(2048);
                entity.HasIndex(x => x.SiteId);
                entity.HasIndex(x => new { x.ScraperJobId, x.ErrorCategory });
                entity.HasIndex(x => new { x.SiteId, x.ScraperJobId });
            });
        }
    }

    public class ReadOnlyMessagingContext(DbContextOptions<MessagingContext> options) : MessagingContext(options)
    {
        public override int SaveChanges()
        {
            throw new InvalidOperationException("This context is read-only.");
        }

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            throw new InvalidOperationException("This context is read-only.");
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = new())
        {
            throw new InvalidOperationException("This context is read-only.");
        }

        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess,
            CancellationToken cancellationToken = new())
        {
            throw new InvalidOperationException("This context is read-only.");
        }
    }
}