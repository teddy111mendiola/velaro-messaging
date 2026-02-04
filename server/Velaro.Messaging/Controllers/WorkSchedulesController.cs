using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Services;

namespace Velaro.Messaging.Controllers
{
    [Route("WorkSchedules")]
    public class WorkSchedulesController(MessagingContext context) : ClientControllerBase
    {
        [HttpGet("List")]
        public async Task<IActionResult> GetListAsync()
        {
            var schedules = await context.WorkSchedules
                .Where(x => x.SiteId == SiteId)
                .Include(x => x.WorkScheduleShifts)
                .Include(x => x.WorkScheduleUsers)
                .ToListAsync();

            return Ok(new
            {
                enableScheduling = true, // todo?
                unscheduledGroupsAlwaysUnavailable = true, // todo?
                enabled = true,
                schedules = schedules.Select(WorkScheduleViewModel.FromEntity)
            });
        }

        [HttpPost]
        public async Task<IActionResult> PostAsync(WorkScheduleForm form)
        {
            var existingSchedules = await context.WorkSchedules.Where(x => x.SiteId == SiteId).ToListAsync();
            context.WorkSchedules.RemoveRange(existingSchedules);

            var newSchedules = form.Schedules.Select(model => model.ToEntity(SiteId));
            context.WorkSchedules.AddRange(newSchedules);

            await context.SaveChangesAsync();
            return NoContent();
        }
    }

    public class WorkScheduleViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool Enabled { get; set; }
        public IEnumerable<WorkScheduleShiftViewModel> Shifts { get; set; } = new List<WorkScheduleShiftViewModel>();

        public static WorkScheduleViewModel FromEntity(WorkSchedule entity)
        {
            return new WorkScheduleViewModel
            {
                Id = entity.Id,
                Name = entity.Name,
                Enabled = true, // todo
                Shifts = entity.WorkScheduleShifts.Select(WorkScheduleShiftViewModel.FromEntity)
            };
        }

        public WorkSchedule ToEntity(int siteId)
        {
            return new WorkSchedule
            {
                SiteId = siteId,
                Name = Name,
                WorkScheduleShifts = Shifts.Select(model => model.ToEntity()).ToList()
            };
        }
    }

    public class WorkScheduleForm
    {
        public IEnumerable<WorkScheduleViewModel> Schedules { get; set; } = new List<WorkScheduleViewModel>();
    }

    public class WorkScheduleShiftViewModel
    {
        public int EndMinute { get; set; }
        public int EndHour { get; set; }
        public DayOfWeek EndDayOfWeek { get; set; }
        public int StartMinute { get; set; }
        public int StartHour { get; set; }
        public int StartDayOfWeek { get; set; }

        public static WorkScheduleShiftViewModel FromEntity(WorkScheduleShift entity)
        {
            var startDate = ScheduleService.GetLatestDayOfWeek(
                (DayOfWeek)entity.DayOfWeek,
                entity.StartHour,
                entity.StartMinute,
                DateTime.UtcNow);

            var endDate = startDate.Add(TimeSpan.FromMinutes(entity.LengthInMinutes));

            return new WorkScheduleShiftViewModel
            {
                StartDayOfWeek = entity.DayOfWeek,
                StartHour = entity.StartHour,
                StartMinute = entity.StartMinute,
                EndDayOfWeek = endDate.DayOfWeek,
                EndHour = endDate.Hour,
                EndMinute = endDate.Minute
            };
        }

        public WorkScheduleShift ToEntity()
        {
            var endDate = ScheduleService.GetLatestDayOfWeek(EndDayOfWeek, EndHour, EndMinute, DateTime.UtcNow);
            var startDate = ScheduleService.GetLatestDayOfWeek((DayOfWeek)StartDayOfWeek, StartHour, StartMinute, endDate);
            var length = endDate - startDate;

            return new WorkScheduleShift
            {
                DayOfWeek = StartDayOfWeek,
                StartHour = StartHour,
                StartMinute = StartMinute,
                LengthInMinutes = (int)length.TotalMinutes
            };
        }
    }
}
