using System;
using System.Collections.Generic;
using Velaro.Messaging.Data;
using Velaro.Messaging.Services;
using Xunit;

namespace Velaro.Messaging.Tests.Services
{
    public class AutoResponseServiceTests
    {
        [Fact]
        public void GetAutoResponseForDate_GetObject()
        {
            var autoResponses = new List<AutoResponse>
            {
                new()
                {
                    Title = "test",
                    IsAllDay = true,
                    DaysOfWeek = "0,1,2,3,4,5,6"
                }
            };

            var service = new AutoResponseService(autoResponses);
            var result = service.GetAutoResponseForDate(DateTime.UtcNow);
            Assert.Equal("test", result.Title);
        }

        [Fact]
        public void GetAutoResponseForDate_DayOfWeek()
        {
            var autoResponses = new List<AutoResponse>
            {
                new()
                {
                    Title = "test1",
                    IsAllDay = true,
                    DaysOfWeek = "0" // sunday
                },
                new()
                {
                    Title = "test2",
                    IsAllDay = true,
                    DaysOfWeek = "1,2,3,4,5,6" // all days but sunday
                }
            };

            var service = new AutoResponseService(autoResponses);

            // Thursday June 10 2021
            var date = new DateTime(2021, 6, 10, 0, 0, 0, DateTimeKind.Utc);
            var result = service.GetAutoResponseForDate(date);
            Assert.Equal("test2", result.Title);
        }

        [Fact]
        public void GetAutoResponseForDate_TimeRange()
        {
            var autoResponses = new List<AutoResponse>
            {
                new()
                {
                    Timezone = "America/New_York",
                    Title = "test1",
                    StartMinutes = 0,
                    EndMinutes = 1 * 60,
                    DaysOfWeek = "0,1,2,3,4,5,6"
                },
                new()
                {
                    Timezone = "America/New_York",
                    Title = "test2",
                    StartMinutes = 4 * 60,
                    EndMinutes = 6 * 60,
                    DaysOfWeek = "0,1,2,3,4,5,6"
                }
            };

            var service = new AutoResponseService(autoResponses);

            // Thursday June 10 2021 5:00AM in New York (4 hours behind utc)
            var utcDate = new DateTime(2021, 6, 10, 9, 0, 0, DateTimeKind.Utc);
            var result = service.GetAutoResponseForDate(utcDate);
            Assert.Equal("test2", result.Title);
        }

        [Fact]
        public void GetAutoResponseForDate_Timezone()
        {
            var autoResponses = new List<AutoResponse>
            {
                new()
                {
                    Timezone = "America/Los_Angeles",
                    Title = "test1",
                    StartMinutes = 4 * 60,
                    EndMinutes = 6 * 60,
                    DaysOfWeek = "0,1,2,3,4,5,6"
                },
                new()
                {
                    Timezone = "America/New_York",
                    Title = "test2",
                    StartMinutes = 4 * 60,
                    EndMinutes = 6 * 60,
                    DaysOfWeek = "0,1,2,3,4,5,6"
                }
            };

            var service = new AutoResponseService(autoResponses);

            // Thursday June 10 2021 5:00AM in New York (4 hours behind utc)
            var utcDate = new DateTime(2021, 6, 10, 9, 0, 0, DateTimeKind.Utc);
            var result = service.GetAutoResponseForDate(utcDate);
            Assert.Equal("test2", result.Title);
        }

        [Fact]
        public void GetAutoResponseForDate_SpecificDate()
        {
            var autoResponses = new List<AutoResponse>
            {
                new()
                {
                    Title = "test1",
                    StartMinutes = 4 * 60,
                    EndMinutes = 6 * 60,
                    SpecificDay = 2,
                    SpecificMonth = 1,
                    SpecificYear = 2021
                },
                new()
                {
                    Title = "test2",
                    StartMinutes = 4 * 60,
                    EndMinutes = 6 * 60,
                    SpecificDay = 1,
                    SpecificMonth = 2,
                    SpecificYear = 2021
                },
                new()
                {
                    Title = "test3",
                    StartMinutes = 4 * 60,
                    EndMinutes = 6 * 60,
                    SpecificDay = 1,
                    SpecificMonth = 1,
                    SpecificYear = 2022
                },
                new()
                {
                    Title = "test4",
                    StartMinutes = 4 * 60,
                    EndMinutes = 6 * 60,
                    SpecificDay = 1,
                    SpecificMonth = 1,
                    SpecificYear = 2021
                }
            };

            var service = new AutoResponseService(autoResponses);
            var utcDate = new DateTime(2021, 1, 1, 5, 0, 0, DateTimeKind.Utc);
            var result = service.GetAutoResponseForDate(utcDate);
            Assert.Equal("test4", result.Title);
        }
    }
}
