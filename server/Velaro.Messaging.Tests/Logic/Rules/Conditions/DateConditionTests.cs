using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Velaro.Messaging.Data;
using Velaro.Messaging.Extensions;
using Velaro.Messaging.Logic.Rules;
using Velaro.Messaging.Logic.Rules.Conditions;
using Velaro.Messaging.Services;
using Velaro.Messaging.Utilities.Models;
using Xunit;

namespace Velaro.Messaging.Tests.Logic.Rules.Conditions
{
    public class DateConditionTests
    {
        private readonly Mock<ISiteSettingsService> _mockSiteSettingsService;
        private readonly IServiceProvider _serviceProvider;
        private readonly int _testSiteId = 1;

        public DateConditionTests()
        {
            _mockSiteSettingsService = new Mock<ISiteSettingsService>();

            var services = new ServiceCollection();
            services.AddSingleton(_mockSiteSettingsService.Object);
            _serviceProvider = services.BuildServiceProvider();
        }

        private EvaluatorTools CreateTools(DateTime siteLocalTime)
        {
            _mockSiteSettingsService
                .Setup(x => x.ConvertToSiteTime(_testSiteId, It.IsAny<DateTime>()))
                .ReturnsAsync(siteLocalTime);

            var httpRequestData = new HttpRequestData(new HttpContextAccessor())
            {
                SiteId = _testSiteId
            };

            return new EvaluatorTools
            {
                ServiceProvider = _serviceProvider,
                HttpRequestData = httpRequestData,
                EvaluatorModel = new EvaluatorModel()
            };
        }

        #region Non-Recurring Date Tests

        [Fact]
        public async Task NonRecurring_Equals_ShouldPass()
        {
            // Arrange
            var condition = new DateCondition
            {
                Date = "2025-12-25",
                Comparator = "equals",
                Recurring = false
            };
            var tools = CreateTools(new DateTime(2025, 12, 25));

            // Act
            var result = await condition.EvaluateAsync(tools);

            // Assert
            Assert.Equal(ConditionResult.Pass, result);
        }

        [Fact]
        public async Task NonRecurring_Equals_ShouldFail()
        {
            // Arrange
            var condition = new DateCondition
            {
                Date = "2025-12-25",
                Comparator = "equals",
                Recurring = false
            };
            var tools = CreateTools(new DateTime(2025, 12, 24));

            // Act
            var result = await condition.EvaluateAsync(tools);

            // Assert
            Assert.Equal(ConditionResult.Fail, result);
        }

        [Fact]
        public async Task NonRecurring_GreaterThan_ShouldPass()
        {
            // Arrange
            var condition = new DateCondition
            {
                Date = "2025-12-25",
                Comparator = "greaterThan",
                Recurring = false
            };
            var tools = CreateTools(new DateTime(2025, 12, 26));

            // Act
            var result = await condition.EvaluateAsync(tools);

            // Assert
            Assert.Equal(ConditionResult.Pass, result);
        }

        [Fact]
        public async Task NonRecurring_LessThan_ShouldPass()
        {
            // Arrange
            var condition = new DateCondition
            {
                Date = "2025-12-25",
                Comparator = "lessThan",
                Recurring = false
            };
            var tools = CreateTools(new DateTime(2025, 12, 24));

            // Act
            var result = await condition.EvaluateAsync(tools);

            // Assert
            Assert.Equal(ConditionResult.Pass, result);
        }

        #endregion

        #region Recurring Date Tests

        [Fact]
        public async Task Recurring_Christmas_2025_ShouldPass()
        {
            // Arrange - Christmas 2025
            var condition = new DateCondition
            {
                Date = "12/25",
                Comparator = "equals",
                Recurring = true
            };
            var tools = CreateTools(new DateTime(2025, 12, 25));

            // Act
            var result = await condition.EvaluateAsync(tools);

            // Assert
            Assert.Equal(ConditionResult.Pass, result);
        }

        [Fact]
        public async Task Recurring_Christmas_2026_ShouldPass()
        {
            // Arrange - Christmas 2026 (different year, should still match)
            var condition = new DateCondition
            {
                Date = "12/25",
                Comparator = "equals",
                Recurring = true
            };
            var tools = CreateTools(new DateTime(2026, 12, 25));

            // Act
            var result = await condition.EvaluateAsync(tools);

            // Assert
            Assert.Equal(ConditionResult.Pass, result);
        }

        [Fact]
        public async Task Recurring_Christmas_2030_ShouldPass()
        {
            // Arrange - Christmas 2030 (5 years later, should still match)
            var condition = new DateCondition
            {
                Date = "12/25",
                Comparator = "equals",
                Recurring = true
            };
            var tools = CreateTools(new DateTime(2030, 12, 25));

            // Act
            var result = await condition.EvaluateAsync(tools);

            // Assert
            Assert.Equal(ConditionResult.Pass, result);
        }

        [Fact]
        public async Task Recurring_Christmas_DifferentDay_ShouldFail()
        {
            // Arrange - December 24, not 25
            var condition = new DateCondition
            {
                Date = "12/25",
                Comparator = "equals",
                Recurring = true
            };
            var tools = CreateTools(new DateTime(2025, 12, 24));

            // Act
            var result = await condition.EvaluateAsync(tools);

            // Assert
            Assert.Equal(ConditionResult.Fail, result);
        }

        [Fact]
        public async Task Recurring_NotEquals_ShouldPass()
        {
            // Arrange
            var condition = new DateCondition
            {
                Date = "12/25",
                Comparator = "notEquals",
                Recurring = true
            };
            var tools = CreateTools(new DateTime(2025, 12, 24));

            // Act
            var result = await condition.EvaluateAsync(tools);

            // Assert
            Assert.Equal(ConditionResult.Pass, result);
        }

        [Fact]
        public async Task Recurring_NotEquals_ShouldFail()
        {
            // Arrange
            var condition = new DateCondition
            {
                Date = "12/25",
                Comparator = "notEquals",
                Recurring = true
            };
            var tools = CreateTools(new DateTime(2025, 12, 25));

            // Act
            var result = await condition.EvaluateAsync(tools);

            // Assert
            Assert.Equal(ConditionResult.Fail, result);
        }

        [Fact]
        public async Task Recurring_NewYearsDay_ShouldPass()
        {
            // Arrange - New Year's Day (1/1)
            var condition = new DateCondition
            {
                Date = "1/1",
                Comparator = "equals",
                Recurring = true
            };
            var tools = CreateTools(new DateTime(2025, 1, 1));

            // Act
            var result = await condition.EvaluateAsync(tools);

            // Assert
            Assert.Equal(ConditionResult.Pass, result);
        }

        [Fact]
        public async Task Recurring_LeapDay_2024_ShouldPass()
        {
            // Arrange - Leap day (2/29) in leap year
            var condition = new DateCondition
            {
                Date = "2/29",
                Comparator = "equals",
                Recurring = true
            };
            var tools = CreateTools(new DateTime(2024, 2, 29));

            // Act
            var result = await condition.EvaluateAsync(tools);

            // Assert
            Assert.Equal(ConditionResult.Pass, result);
        }

        #endregion

        #region Validation Tests

        [Fact]
        public async Task Recurring_InvalidFormat_ThrowsException()
        {
            // Arrange - Missing day
            var condition = new DateCondition
            {
                Date = "12",
                Comparator = "equals",
                Recurring = true
            };
            var tools = CreateTools(new DateTime(2025, 12, 25));

            // Act & Assert
            await Assert.ThrowsAsync<ConditionException>(async () =>
                await condition.EvaluateAsync(tools));
        }

        [Fact]
        public async Task Recurring_InvalidFormat_TooManyParts_ThrowsException()
        {
            // Arrange - Too many parts
            var condition = new DateCondition
            {
                Date = "12/25/2025",
                Comparator = "equals",
                Recurring = true
            };
            var tools = CreateTools(new DateTime(2025, 12, 25));

            // Act & Assert
            await Assert.ThrowsAsync<ConditionException>(async () =>
                await condition.EvaluateAsync(tools));
        }

        [Fact]
        public async Task Recurring_NonNumericMonth_ThrowsException()
        {
            // Arrange
            var condition = new DateCondition
            {
                Date = "Dec/25",
                Comparator = "equals",
                Recurring = true
            };
            var tools = CreateTools(new DateTime(2025, 12, 25));

            // Act & Assert
            await Assert.ThrowsAsync<ConditionException>(async () =>
                await condition.EvaluateAsync(tools));
        }

        [Fact]
        public async Task Recurring_InvalidMonth_ThrowsException()
        {
            // Arrange - Month 13
            var condition = new DateCondition
            {
                Date = "13/25",
                Comparator = "equals",
                Recurring = true
            };
            var tools = CreateTools(new DateTime(2025, 12, 25));

            // Act & Assert
            await Assert.ThrowsAsync<ConditionException>(async () =>
                await condition.EvaluateAsync(tools));
        }

        [Fact]
        public async Task Recurring_InvalidDay_ThrowsException()
        {
            // Arrange - Day 32
            var condition = new DateCondition
            {
                Date = "12/32",
                Comparator = "equals",
                Recurring = true
            };
            var tools = CreateTools(new DateTime(2025, 12, 25));

            // Act & Assert
            await Assert.ThrowsAsync<ConditionException>(async () =>
                await condition.EvaluateAsync(tools));
        }

        [Fact]
        public async Task Recurring_InvalidComparator_ThrowsException()
        {
            // Arrange - greaterThan not supported for recurring
            var condition = new DateCondition
            {
                Date = "12/25",
                Comparator = "greaterThan",
                Recurring = true
            };
            var tools = CreateTools(new DateTime(2025, 12, 25));

            // Act & Assert
            await Assert.ThrowsAsync<ConditionException>(async () =>
                await condition.EvaluateAsync(tools));
        }

        [Fact]
        public async Task EmptyDate_ThrowsException()
        {
            // Arrange
            var condition = new DateCondition
            {
                Date = "",
                Comparator = "equals",
                Recurring = false
            };
            var tools = CreateTools(new DateTime(2025, 12, 25));

            // Act & Assert
            await Assert.ThrowsAsync<ConditionException>(async () =>
                await condition.EvaluateAsync(tools));
        }

        #endregion
    }
}
