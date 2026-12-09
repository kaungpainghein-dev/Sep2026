using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net;

namespace Sep2026.WebAppHttpClientFactory.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BirdController : ControllerBase
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;

    public BirdController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
    }

    [HttpGet]
    public async Task<IActionResult> GetBirds()
    {
        HttpClient httpClient = _httpClientFactory.CreateClient();
        httpClient.BaseAddress = new Uri(_configuration.GetSection("ThirdPartyApiUrl").Value!);
        var response = await httpClient.GetAsync("/birds");

        if (!response.IsSuccessStatusCode)
            return StatusCode((int)response.StatusCode,new { Message = "Third party api failure. Please try again."});
        
        string json = await response.Content.ReadAsStringAsync();

        List<ThirdPartyBirdAPIResponse> thirdPartyBirdAPIResponses = JsonConvert.DeserializeObject<List<ThirdPartyBirdAPIResponse>>(json)!;

        List<BirdDTO> birdDTOs = thirdPartyBirdAPIResponses
            .Select(r => new BirdDTO { 
                Id = r.Id ,
                BirdMyanmarName = r.BirdMyanmarName ,
                BirdEnglishName = r.BirdEnglishName,
                Description = r.Description
            }).ToList();

        return Ok(birdDTOs);
    }
}
public class BirdDTO
{
    public int? Id { get; set; }
    public string? BirdMyanmarName { get; set; }
    public string? BirdEnglishName { get; set; }
    public string? Description { get; set; }

}

public class ThirdPartyBirdAPIResponse
{
    public int Id { get; set; }
    public string? BirdMyanmarName { get; set; }
    public string? BirdEnglishName { get; set; }
    public string? Description { get; set; }
    public string? ImagePath { get; set; }
}
	//{
	//	"Id": 1,
	//	"BirdMyanmarName": "ငှက်စိမ်းရင်ဝါ",
	//	"BirdEnglishName": "Orange-bellied Leafbird",
	//	"Description": "မြန်မာလိုတော့ ငှက်စိမ်းရင်ဝါလို့ ခေါ်ကြတယ်။ အစိမ်းရောင် အမွှေးအတောင်တွေပိုင်ဆိုင်ထားတဲ့ ငှက်လေး တကောင်ပဲ ဖြစ်ပါတယ်။ ကျနော်တို့တွေ စိတ်ထဲ စွဲနေတာက အစိမ်းရောင် ငှက်ဆိုရင် အနီးစပ်ဆုံး ကြက်တူရွေးကို မြင်မိကြမှာပါ။  \nမြန်မာနိုင်ငံမှာဆိုရင်တော့ ကျနော်က သူ့ကို ကလော ဗျူးပွိုင့်သွားတဲ့လမ်းမှာ မှတ်တမ်းတင်ဖူးပါတယ်။​ အသံဆူဆူညံညံ အော်တတ်ပီး ချစ်စရာ အစိမ်းရောင် ငှက်လေး တမျိုး ဖြစ်ပါတယ်။",
	//	"ImagePath": "https://burma-project-ideas.vercel.app/birds/img/1_Orange-belliedLeafbird.jpg"
	//}