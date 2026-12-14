using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using HealthCare.Application.DTOs;
using HealthCare.Application.Interfaces;
using Microsoft.Extensions.Configuration;

namespace HealthCare.Infrastructure.Services;

/// <summary>
/// Extracts structured patient demographics from unstructured intake notes.
/// Uses OpenAI if an API key is configured in appsettings.json, and otherwise
/// falls back to the built-in smart pattern parser so it works out of the box.
/// </summary>
public class AiRegistrationService : IAiRegistrationService
{
    private readonly IConfiguration _config;
    private readonly IHttpClientFactory _httpClientFactory;

    public AiRegistrationService(IConfiguration config, IHttpClientFactory httpClientFactory)
    {
        _config = config;
        _httpClientFactory = httpClientFactory;
    }

    public async Task<AiExtractResponse> ExtractPatientInfoAsync(string rawText)
    {
        var openAiKey = _config["AiSettings:OpenAiApiKey"];
        if (!string.IsNullOrWhiteSpace(openAiKey))
        {
            try
            {
                var openAiResult = await TryExtractWithOpenAiAsync(rawText, openAiKey);
                if (openAiResult != null)
                {
                    PopulateDetectedFields(openAiResult);
                    return openAiResult;
                }
            }
            catch
            {
                // Fall back smoothly to built-in parser if external API call fails
            }
        }

        var localResult = ParseLocally(rawText);
        PopulateDetectedFields(localResult);
        return localResult;
    }

    private async Task<AiExtractResponse?> TryExtractWithOpenAiAsync(string rawText, string apiKey)
    {
        var client = _httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

        var prompt = """
            Extract patient demographics from the text and return ONLY valid JSON with these exact keys:
            fullName, dateOfBirth (YYYY-MM-DD or null), age (integer), gender (Male/Female/Other or empty),
            phone, email, address, emergencyContact, bloodGroup, insuranceProvider, insurancePolicyNumber.
            """;

        var payload = new
        {
            model = "gpt-4o-mini",
            response_format = new { type = "json_object" },
            messages = new object[]
            {
                new { role = "system", content = prompt },
                new { role = "user", content = rawText }
            }
        };

        var jsonPayload = JsonSerializer.Serialize(payload);
        var response = await client.PostAsync(
            "https://api.openai.com/v1/chat/completions",
            new StringContent(jsonPayload, Encoding.UTF8, "application/json")
        );

        if (!response.IsSuccessStatusCode) return null;

        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var content = doc.RootElement
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString();

        if (string.IsNullOrWhiteSpace(content)) return null;

        var parsed = JsonSerializer.Deserialize<AiExtractResponse>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        if (parsed != null)
        {
            parsed.ExtractionMode = "OpenAI Smart Extraction";
        }
        return parsed;
    }

    private static AiExtractResponse ParseLocally(string text)
    {
        var result = new AiExtractResponse
        {
            ExtractionMode = "Built-in Smart AI Parser"
        };

        var emailMatch = Regex.Match(text, @"[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}");
        if (emailMatch.Success)
            result.Email = emailMatch.Value.Trim();

        var emergencyMatch = Regex.Match(
            text,
            @"(?:Emergency\s*Contact|ICE|Next\s*of\s*Kin)\s*[:\-]?\s*([^\r\n;.]+)",
            RegexOptions.IgnoreCase
        );
        if (emergencyMatch.Success)
            result.EmergencyContact = emergencyMatch.Groups[1].Value.Trim();

        var labeledPhone = Regex.Match(
            text,
            @"(?:Phone|Mobile|Tel|Cell|Contact\s*Number|Reachable\s*at)\s*[:\-]?\s*(\+?\d[\d\s\-().]{7,}\d)",
            RegexOptions.IgnoreCase
        );
        if (labeledPhone.Success)
        {
            result.Phone = labeledPhone.Groups[1].Value.Trim();
        }
        else
        {
            var phoneMatches = Regex.Matches(text, @"(\+?\d{1,2}[\s.-]?)?\(?\d{3}\)?[\s.-]?\d{3}[\s.-]?\d{4}");
            foreach (Match m in phoneMatches)
            {
                if (string.IsNullOrEmpty(result.EmergencyContact) || !result.EmergencyContact.Contains(m.Value))
                {
                    result.Phone = m.Value.Trim();
                    break;
                }
            }
        }

        var dobMatch = Regex.Match(
            text,
            @"(?:DOB|Date\s*of\s*Birth|Born)\s*[:\-]?\s*(\d{4}[-/]\d{1,2}[-/]\d{1,2}|\d{1,2}[-/]\d{1,2}[-/]\d{2,4})",
            RegexOptions.IgnoreCase
        );
        if (dobMatch.Success && DateTime.TryParse(dobMatch.Groups[1].Value, out var dob))
        {
            result.DateOfBirth = dob.Date;
        }

        var ageMatch = Regex.Match(
            text,
            @"(?:Age\s*[:\-]?\s*(\d{1,3})|(\d{1,3})\s*(?:years?\s*old|yo\b|y/o))",
            RegexOptions.IgnoreCase
        );
        if (ageMatch.Success)
        {
            var rawAge = !string.IsNullOrEmpty(ageMatch.Groups[1].Value)
                ? ageMatch.Groups[1].Value
                : ageMatch.Groups[2].Value;
            if (int.TryParse(rawAge, out var age) && age is >= 0 and <= 130)
                result.Age = age;
        }
        else if (result.DateOfBirth.HasValue)
        {
            var today = DateTime.Today;
            var computedAge = today.Year - result.DateOfBirth.Value.Year;
            if (result.DateOfBirth.Value.Date > today.AddYears(-computedAge)) computedAge--;
            result.Age = Math.Max(0, computedAge);
        }

        var genderMatch = Regex.Match(
            text,
            @"(?:Gender|Sex)\s*[:\-]?\s*(Male|Female|Other|Non-binary)|\b(Male|Female)\b",
            RegexOptions.IgnoreCase
        );
        if (genderMatch.Success)
        {
            var rawGender = !string.IsNullOrEmpty(genderMatch.Groups[1].Value)
                ? genderMatch.Groups[1].Value
                : genderMatch.Groups[2].Value;
            result.Gender = char.ToUpper(rawGender[0]) + rawGender[1..].ToLower();
        }

        var nameMatch = Regex.Match(
            text,
            @"(?:Patient\s*Name|Full\s*Name|Name|Patient)\s*[:\-]\s*([A-Z][a-zA-Z'-]+(?:\s+[A-Z][a-zA-Z'-]+){1,3})",
            RegexOptions.IgnoreCase
        );
        if (!nameMatch.Success)
        {
            nameMatch = Regex.Match(
                text,
                @"(?:Patient|Referral\s*for|Intake\s*for)\s+([A-Z][a-zA-Z'-]+(?:\s+[A-Z][a-zA-Z'-]+){1,2})"
            );
        }
        if (nameMatch.Success)
        {
            result.FullName = nameMatch.Groups[1].Value.Trim();
        }

        var addressMatch = Regex.Match(
            text,
            @"(?:Address|Residence|Living\s*at|Lives\s*at)\s*[:\-]?\s*([^\r\n;]+?)(?=\s*(?:\r|\n|$|Blood|Emergency|Insurance|Phone|Email|Policy))",
            RegexOptions.IgnoreCase
        );
        if (addressMatch.Success)
            result.Address = addressMatch.Groups[1].Value.Trim().TrimEnd('.', ',');

        var bloodMatch = Regex.Match(
            text,
            @"(?:Blood\s*(?:Group|Type)\s*[:\-]?\s*)?(A|B|AB|O)[+-]",
            RegexOptions.IgnoreCase
        );
        if (bloodMatch.Success)
        {
            var bg = bloodMatch.Value.ToUpper();
            var typeMatch = Regex.Match(bg, @"(AB|A|B|O)[+-]");
            if (typeMatch.Success)
                result.BloodGroup = typeMatch.Value;
        }

        var insMatch = Regex.Match(
            text,
            @"(?:Insurance(?:\s*Provider)?|Insured\s*with|Insurer)\s*[:\-]?\s*([A-Za-z0-9 &]+?)(?=\s*(?:,|;|\r|\n|Policy|#|$))",
            RegexOptions.IgnoreCase
        );
        if (insMatch.Success)
            result.InsuranceProvider = insMatch.Groups[1].Value.Trim();

        var policyMatch = Regex.Match(
            text,
            @"(?:Policy\s*(?:Number|No\.?|#)?|Member\s*ID)\s*[:\-#]?\s*([A-Z0-9\-]{4,})",
            RegexOptions.IgnoreCase
        );
        if (policyMatch.Success)
            result.InsurancePolicyNumber = policyMatch.Groups[1].Value.Trim();

        return result;
    }

    private static void PopulateDetectedFields(AiExtractResponse res)
    {
        var detected = new List<string>();
        if (!string.IsNullOrWhiteSpace(res.FullName)) detected.Add("Full Name");
        if (res.DateOfBirth.HasValue) detected.Add("Date of Birth");
        if (res.Age > 0) detected.Add("Age");
        if (!string.IsNullOrWhiteSpace(res.Gender)) detected.Add("Gender");
        if (!string.IsNullOrWhiteSpace(res.Phone)) detected.Add("Phone");
        if (!string.IsNullOrWhiteSpace(res.Email)) detected.Add("Email");
        if (!string.IsNullOrWhiteSpace(res.Address)) detected.Add("Address");
        if (!string.IsNullOrWhiteSpace(res.EmergencyContact)) detected.Add("Emergency Contact");
        if (!string.IsNullOrWhiteSpace(res.BloodGroup)) detected.Add("Blood Group");
        if (!string.IsNullOrWhiteSpace(res.InsuranceProvider)) detected.Add("Insurance Provider");
        if (!string.IsNullOrWhiteSpace(res.InsurancePolicyNumber)) detected.Add("Policy Number");

        res.DetectedFields = detected;
        res.DetectedFieldsCount = detected.Count;
    }
}
