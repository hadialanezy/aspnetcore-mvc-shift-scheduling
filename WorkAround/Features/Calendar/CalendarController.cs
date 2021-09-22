using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Calendar.v3;
using Google.Apis.Calendar.v3.Data;
using Google.Apis.Services;
using Google.Apis.Util.Store;
using System.Web;
using Google.Apis.Auth.AspNetCore3;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WorkAround.Data;
using WorkAround.Models;
using WorkAround.Controllers;
using Syncfusion.EJ2.Schedule;



namespace WorkAround.Features.Calendar
{
    public class CalendarController : Controller
    {
        static readonly string[] Scopes = {CalendarService.Scope.CalendarReadonly};
        static string ApplicationName = "Google Calendar API .NET Quickstart";
        private readonly UserManager<Employee> _userManager;
        private readonly SignInManager<Employee> _signInManager;
        private readonly ApplicationDbContext _context;

        public CalendarController(UserManager<Employee> userManager, ApplicationDbContext context,
            SignInManager<Employee> signInManager)
        {
            _userManager = userManager;
            _context = context;
            _signInManager = signInManager;
        }

        //[Authorize]
        public async Task<IActionResult> Index()
        {
            ViewBag.appointments = await GetGoogleAndUserEvents();
            ViewBag.workDays = new int[] {1, 2, 3, 4, 5, 6};
            return View();
        }

        //[GoogleScopedAuthorize(CalendarService.ScopeConstants.Calendar)]
        //[Authorize]
        public async Task<List<AppointmentData>> GetGoogleAndUserEvents()
        {
            List<AppointmentData> appData = new List<AppointmentData>();

            var user = await _userManager.GetUserAsync(HttpContext.User);
            var userShifts = await _context.Shift.Where(s => s.Employee.Id == user.Id && s.StartDate.Date >= DateTime.Today)
                .Include(s => s.Workspace)
                .OrderBy(s => s.StartDate)
                .ToListAsync();

            foreach (var shift in userShifts)
            {
                appData.Add(new AppointmentData
                {
                    Id = shift.Id,
                    Subject = shift.Type.ToString(),
                    StartTime = shift.StartDate,
                    EndTime = shift.EndDate
                });
            }

            //GoogleCredential credential = await auth.GetCredentialAsync();
            //var stuff = await HttpContext.AuthenticateAsync();
            var token = await HttpContext.GetTokenAsync("access_token");
            var credentials = GoogleCredential.FromAccessToken(token);
            // Create Google Calendar API service.
            var service = new CalendarService(new BaseClientService.Initializer()
            {
                HttpClientInitializer = credentials,
                ApplicationName = ApplicationName,
            });

            // Define parameters of request.
            EventsResource.ListRequest request = service.Events.List("primary");
            request.TimeMin = DateTime.Now;
            request.ShowDeleted = false;
            request.SingleEvents = true;
            request.MaxResults = 10;
            request.OrderBy = EventsResource.ListRequest.OrderByEnum.StartTime;

            // List events.
            Events events = await request.ExecuteAsync();
            //Console.WriteLine("Upcoming events:");
            if (events.Items != null && events.Items.Count > 0)
            {
                foreach (var eventItem in events.Items)
                {
                    var googleEvent = new AppointmentData
                    {
                        Subject = eventItem.Summary,
                        Description = eventItem.Description,
                        StartTime = DateTime.Parse(eventItem.Start.DateTime.ToString()),
                        EndTime = DateTime.Parse(eventItem.End.DateTime.ToString())
                    };
                    appData.Add(googleEvent);
                }
            }
            
            return appData;
        }
    }
}

//[Obsolete]
        //public void CalendarEvents(Employee employee)
        //{
        //    UserCredential credential;

        //    using (var stream =
        //        new FileStream("credential.json", FileMode.Open, FileAccess.Read))
        //    {
        //        string credPath = "Token.json";
        //        credential = GoogleWebAuthorizationBroker.AuthorizeAsync(
        //            GoogleClientSecrets.Load(stream).Secrets,
        //            Scopes,
        //            "user",
        //            CancellationToken.None,
        //            new FileDataStore(credPath, true)).Result;
        //    }

        //    // Create Google Calendar API service.
        //    var service = new CalendarService(new BaseClientService.Initializer()
        //    {
        //        HttpClientInitializer = credential,
        //        ApplicationName = ApplicationName,
        //    });

        //    // Define parameters of request.
        //    EventsResource.ListRequest request = service.Events.List("primary");
        //    request.TimeMin = DateTime.Now;
        //    request.ShowDeleted = false;
        //    request.SingleEvents = true;
        //    request.MaxResults = 10;
        //    request.OrderBy = EventsResource.ListRequest.OrderByEnum.StartTime;

        //    // List events.
        //    Events events = request.Execute();
        //    Console.WriteLine("Upcoming events:");
        //    if (events.Items != null && events.Items.Count > 0)
        //    {
        //        foreach (var eventItem in events.Items)
        //        {
        //            var calendarEvent = new CalendarEvent();
        //            calendarEvent.Summary = eventItem.Summary;
        //            calendarEvent.Organizer = eventItem.Organizer.Email;
        //            calendarEvent.Description = eventItem.Description;
        //            calendarEvent.StartTime = eventItem.Start.DateTime.ToString();
        //            calendarEvent.EndTime = eventItem.End.DateTime.ToString();
        //            employee.CalendarEvents.Add(calendarEvent);
        //        }
        //    }
        //}
   