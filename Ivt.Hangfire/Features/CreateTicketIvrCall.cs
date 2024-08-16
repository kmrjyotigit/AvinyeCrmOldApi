using System.Net.Http.Headers;
using Ivt.Hangfire.Interface;
using Ivt.Hangfire.Models;

using JsonConvert = Newtonsoft.Json.JsonConvert;


namespace Ivt.Hangfire.Features;

public class CreateSupportTicketIvrCall
{

    public async Task<string> CreateIvrTicket(
       ICrMDbContext applicationDbContext)
    {
        try
        {
            HttpClient httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.Add("channel", "Basic");
            httpClient.DefaultRequestHeaders.Add("channel", "Basic");
            httpClient.DefaultRequestHeaders.Add("x-api-key", "FCuHkpmxisQGVM0nMjLc85CwXc8pckE1camKBSS0");
            httpClient.DefaultRequestHeaders.Add("Authorization", "20062e6b-b025-4bee-889a-fb85c160d742");
            httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            httpClient.DefaultRequestHeaders.Add("cache-control", "no-cache");
           // HttpResponseMessage response = httpClient.GetAsync("https://kpi.knowlarity.com/Basic/v1/account/calllog?start_time=" + dt1.Rows[0][0].ToString() + "&end_time=" + dt1.Rows[0][1].ToString() + "&limit=200", cancellationToken).Result;
            HttpResponseMessage response = httpClient.GetAsync("https://kpi.knowlarity.com/Basic/v1/account/calllog?start_time=2024-06-06 01:23:05&end_time=2024-06-07 12:10:00&limit=200").Result;
            if (response.IsSuccessStatusCode)
            {
                var responses = response.Content.ReadAsStringAsync().Result;
                Response? objExam = JsonConvert.DeserializeObject<Response>(responses);
                if (objExam != null)
                {
                    //List<TicketRecQuestMobileNo>
                    CreateTicketTicketRequest createTicketTicketRequest = new CreateTicketTicketRequest();
                    createTicketTicketRequest.ticketRecQuestMobileNo =
                        objExam.objects.AsQueryable().Select(x =>  new TicketRecQuestMobileNo
                        {
                            MobileNo = x.customer_number
                        }).ToList();

                    var distinctData = objExam.objects.AsQueryable().Select(x => x.customer_number).Distinct().ToList();

                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            throw;
        }

        return null;

          
    }
}
