using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Calendar.v3;
using Google.Apis.Calendar.v3.Data;
using Google.Apis.Services;
using Google.Apis.Util.Store;
using System.Web;
using Microsoft.AspNetCore.Authorization;


namespace WorkAround.Features.Calendar
{
    public class CalendarController : Controller
    {
        public List<CalendarEvent> GoogleEvents = new List<CalendarEvent>();
        static readonly string[] Scopes = { CalendarService.Scope.CalendarReadonly };
        static string ApplicationName = "Google Calendar API .NET Quickstart";

        [Authorize]
        public IActionResult Index()
        {
            CalendarEvents();
            ViewBag.EventList = GoogleEvents;
            return View();
        }

        [Obsolete]
        public void CalendarEvents()
        {
            UserCredential credential;

            using (var stream =
                new FileStream("credential.json", FileMode.Open, FileAccess.Read))
            {
                string credPath = "Token.json";
                credential = GoogleWebAuthorizationBroker.AuthorizeAsync(
                    GoogleClientSecrets.Load(stream).Secrets,
                    Scopes,
                    "user",
                    CancellationToken.None,
                    new FileDataStore(credPath, true)).Result;
            }

            // Create Google Calendar API service.
            var service = new CalendarService(new BaseClientService.Initializer()
            {
                HttpClientInitializer = credential,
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
            Events events = request.Execute();
            Console.WriteLine("Upcoming events:");
            if (events.Items != null && events.Items.Count > 0)
            {
                foreach (var eventItem in events.Items)
                {
                    var calendarEvent = new CalendarEvent();
                    calendarEvent.Summary = eventItem.Summary;
                    calendarEvent.Organizer = eventItem.Organizer.Email;
                    calendarEvent.Description = eventItem.Description;
                    calendarEvent.StartTime = eventItem.Start.DateTime.ToString();
                    calendarEvent.EndTime = eventItem.End.DateTime.ToString();
                    GoogleEvents.Add(calendarEvent);
                }
            }

        }
    }
}
