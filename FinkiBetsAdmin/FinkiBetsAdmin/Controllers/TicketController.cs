using ClosedXML.Excel;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Math;
using FinkiBetsAdmin.Models;
using GemBox.Document;
using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace FinkiBetsAdmin.Controllers
{
    public class TicketController : Controller
    {
        public TicketController()
        {
            ComponentInfo.SetLicense("FREE-LIMITED-KEY");
        }
        public async Task<IActionResult> Index()
        {
            HttpClient client = new HttpClient();
            string url = "https://localhost:44321/api/admin/GetAllTickets";
            HttpResponseMessage response = await client.GetAsync(url);
            string jsonString = await response.Content.ReadAsStringAsync();

            // Use System.Text.Json to deserialize the string directly
            var data = System.Text.Json.JsonSerializer.Deserialize<List<Ticket>>(jsonString, new System.Text.Json.JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return View(data);
        }
        public async Task<IActionResult> CreateInvoice(Guid id)
        {
            HttpClient client = new HttpClient();

            var templatePath = System.IO.Path.Combine(Directory.GetCurrentDirectory(), "Invoice.docx");
            var document = DocumentModel.Load(templatePath);

            string URL = $"https://localhost:44321/api/admin/GetTicketDetails?id={id}";
            HttpResponseMessage message = await client.PostAsync(URL, null);
            var data = await message.Content.ReadFromJsonAsync<Ticket>();
            
            document.Content.Replace("{{ticketNumber}}", data.Id.ToString());
            document.Content.Replace("{{userNumber}}", data.UserId);

            var sb = new StringBuilder();

            var betList = data.bets.ToList();

            for (int i = 0; i < betList.Count; i++)
            {
                var bet = betList[i];
                var match = bet.OddSelection?.Match;
                var selection = bet.OddSelection;

                if (match != null && selection != null)
                {
                    sb.Append($"{match.startTime:HH:mm ddd} {match.Name} - {selection.Label} ({selection.Odds:N2})");

                    if (i < betList.Count - 1)
                    {
                        sb.AppendLine();
                    }
                }
            }

            var totalPay = data.totalOdds * data.stake;

            document.Content.Replace("{{matches}}", sb.ToString());
            document.Content.Replace("{{totalOdds}}", data.totalOdds.ToString("N2"));
            document.Content.Replace("{{totalPay}}", totalPay.ToString("N2"));


            var stream = new MemoryStream();

            document.Save(stream, new PdfSaveOptions());

            StringBuilder sb2 = new StringBuilder();
            sb2.Append("FK_" + data.Id + ".pdf");

            return File(stream.ToArray(), new PdfSaveOptions().ContentType, sb2.ToString());
        }
        [HttpGet]
        public IActionResult ImportFootballMatches()
        {
            return View();
        }

        [HttpGet]
        public IActionResult ImportBasketballPlayers()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> ImportFootballMatches(IFormFile file)
        {
            if (file == null || file.Length == 0) return BadRequest("File is empty.");

            var matchesToImport = new List<MatchImportDto>();

            using (var stream = new MemoryStream())
            {
                await file.CopyToAsync(stream);
                using (var workbook = new XLWorkbook(stream))
                {
                    var rows = workbook.Worksheet(1).RangeUsed().RowsUsed().Skip(1);

                    foreach (var row in rows)
                    {
                        matchesToImport.Add(new MatchImportDto
                        {
                            StartTime = row.Cell(1).GetDateTime(),
                            Name = row.Cell(2).GetString(),
                            MatchType = SportType.Football,
                            Odds = new List<OddDto>
                    {
                        new OddDto { Label = "1", Value = row.Cell(3).GetDouble() },
                        new OddDto { Label = "X", Value = row.Cell(4).GetDouble() },
                        new OddDto { Label = "2", Value = row.Cell(5).GetDouble() }
                    }
                        });
                    }
                }
            }

            using var client = new HttpClient();
            var mainAppUrl = "https://localhost:44321/api/Admin/ImportFM";
            var response = await client.PostAsJsonAsync(mainAppUrl, matchesToImport);

            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index", "Home");

            return StatusCode((int)response.StatusCode, "Failed to sync with Main App.");
        }

        [HttpPost]
        public async Task<IActionResult> ImportBasketballPlayers(IFormFile file)
        {
            if (file == null || file.Length == 0) return BadRequest("File is empty.");

            var matchesToImport = new List<MatchImportDto>();

            using (var stream = new MemoryStream())
            {
                await file.CopyToAsync(stream);
                using (var workbook = new XLWorkbook(stream))
                {
                    var rows = workbook.Worksheet(1).RangeUsed().RowsUsed().Skip(1);

                    foreach (var row in rows)
                    {
                        matchesToImport.Add(new MatchImportDto
                        {
                            StartTime = row.Cell(1).GetDateTime(),
                            Name = row.Cell(2).GetString(),
                            MatchType = SportType.Basketball,
                            Odds = new List<OddDto>
                            { 
                        new OddDto { Label = $"Over {row.Cell(3).GetDouble()}", Value = row.Cell(4).GetDouble() },
                        new OddDto { Label = $"Under {row.Cell(3).GetDouble()}", Value = row.Cell(5).GetDouble() }
                            }       
                        });
                    }
                }
            }

            using var client = new HttpClient();
            var mainAppUrl = "https://localhost:44321/api/Admin/ImportBP";
            var response = await client.PostAsJsonAsync(mainAppUrl, matchesToImport);

            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index", "Home");

            return StatusCode((int)response.StatusCode, "Failed to sync with Main App.");
        }


    }
}
