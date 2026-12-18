using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using HealthCare.Application.DTOs;
using HealthCare.Application.Interfaces;
using Microsoft.Extensions.Configuration;

namespace HealthCare.Infrastructure.Services;

/// <summary>
/// AI Registration Agent & extractor for both Patients and Hospital Employees.
/// Uses OpenAI if AiSettings:OpenAiApiKey is configured in appsettings.json,
/// and otherwise uses the built-in smart NLP parser out of the box.
/// </summary>
public class AiRegistrationService : IAiRegistrationService
{
    private readonly IConfiguration _config;
    private readonly IHttpClientFactory _httpClientFactory;

    private static readonly string[] KnownDepartments =
        ["Medical", "Nursing", "Pharmacy", "Laboratory", "Radiology", "Admin", "Support"];

    private static readonly string[] KnownRoles =
    [
        "Senior Consultant", "Consultant", "Resident", "Head Nurse", "Staff Nurse",
        "Pharmacist", "Lab Technician", "Radiographer", "HR Executive", "Accountant",
        "Ward Attendant", "Housekeeping", "Doctor", "Nurse", "Receptionist"
    ];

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
                var openAiResult = await TryExtractPatientWithOpenAiAsync(rawText, openAiKey);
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

        var localResult = ParsePatientLocally(rawText);
        PopulateDetectedFields(localResult);
        return localResult;
    }

    public async Task<PatientAiAgentResponse> RunPatientAgentAsync(string message, AiExtractResponse? currentDraft = null)
    {
        var extracted = await ExtractPatientInfoAsync(message);
        var merged = MergePatientDraft(currentDraft, extracted);
        PopulateDetectedFields(merged);

        var missing = new List<string>();
        if (string.IsNullOrWhiteSpace(merged.FullName)) missing.Add("Full Name");
        if (merged.Age <= 0 && !merged.DateOfBirth.HasValue) missing.Add("Age or Date of Birth");
        if (string.IsNullOrWhiteSpace(merged.Gender)) missing.Add("Gender");
        if (string.IsNullOrWhiteSpace(merged.Phone)) missing.Add("Phone Number");

        bool ready = missing.Count == 0;
        string capturedText = merged.DetectedFields.Count > 0
            ? $"Captured: {string.Join(", ", merged.DetectedFields)}."
            : "I could not detect structured patient fields from that message.";

        string reply = ready
            ? $"{capturedText} All required patient details are complete! Review the form below and click Confirm & Register Patient (or click Quick Register)."
            : $"{capturedText} Please also share: {string.Join(", ", missing)}.";

        return new PatientAiAgentResponse
        {
            AgentReply = reply,
            IsReadyToRegister = ready,
            MissingRequiredFields = missing,
            Draft = merged
        };
    }

    public async Task<EmployeeAiAgentResponse> RunEmployeeAgentAsync(string message, EmployeeAiDraftDto? currentDraft = null)
    {
        EmployeeAiDraftDto? parsed = null;
        var openAiKey = _config["AiSettings:OpenAiApiKey"];
        if (!string.IsNullOrWhiteSpace(openAiKey))
        {
            try
            {
                parsed = await TryExtractEmployeeWithOpenAiAsync(message, openAiKey);
            }
            catch
            {
                // Fall back to local agent parser
            }
        }

        parsed ??= ParseEmployeeLocally(message);

        var merged = new EmployeeAiDraftDto
        {
            FullName = !string.IsNullOrWhiteSpace(parsed.FullName) ? parsed.FullName : (currentDraft?.FullName ?? ""),
            Department = !string.IsNullOrWhiteSpace(parsed.Department) ? parsed.Department : (currentDraft?.Department ?? "Nursing"),
            RoleTitle = !string.IsNullOrWhiteSpace(parsed.RoleTitle) ? parsed.RoleTitle : (currentDraft?.RoleTitle ?? ""),
            Shift = !string.IsNullOrWhiteSpace(parsed.Shift) ? parsed.Shift : (currentDraft?.Shift ?? "Day"),
            MonthlyGross = parsed.MonthlyGross > 0 ? parsed.MonthlyGross : (currentDraft?.MonthlyGross ?? 0),
            ExtractionMode = parsed.ExtractionMode
        };

        var missing = new List<string>();
        if (string.IsNullOrWhiteSpace(merged.FullName)) missing.Add("Full Name");
        if (string.IsNullOrWhiteSpace(merged.RoleTitle)) missing.Add("Designation / Role");
        if (merged.MonthlyGross <= 0) missing.Add("Monthly Gross Salary");

        bool ready = missing.Count == 0;

        var summaryParts = new List<string>();
        if (!string.IsNullOrWhiteSpace(merged.FullName)) summaryParts.Add($"Name: {merged.FullName}");
        if (!string.IsNullOrWhiteSpace(merged.RoleTitle)) summaryParts.Add($"Role: {merged.RoleTitle}");
        if (!string.IsNullOrWhiteSpace(merged.Department)) summaryParts.Add($"Dept: {merged.Department}");
        if (!string.IsNullOrWhiteSpace(merged.Shift)) summaryParts.Add($"Shift: {merged.Shift}");
        if (merged.MonthlyGross > 0) summaryParts.Add($"Gross: ₹{merged.MonthlyGross:N0}");

        string captured = summaryParts.Count > 0
            ? $"Captured ({string.Join(" · ", summaryParts)})."
            : "I could not detect employee details from that message.";

        string reply = ready
            ? $"{captured} Ready to register! Review the details below or click Register Employee."
            : $"{captured} Please provide: {string.Join(", ", missing)}.";

        return new EmployeeAiAgentResponse
        {
            AgentReply = reply,
            IsReadyToRegister = ready,
            MissingRequiredFields = missing,
            Draft = merged
        };
    }

    private async Task<AiExtractResponse?> TryExtractPatientWithOpenAiAsync(string rawText, string apiKey)
    {
        var prompt = """
            Extract patient demographics from the text and return ONLY valid JSON with these exact keys:
            fullName, dateOfBirth (YYYY-MM-DD or null), age (integer), gender (Male/Female/Other or empty),
            phone, email, address, emergencyContact, bloodGroup, insuranceProvider, insurancePolicyNumber.
            """;

        var json = await CallOpenAiJsonAsync(rawText, prompt, apiKey);
        if (string.IsNullOrWhiteSpace(json)) return null;

        var parsed = JsonSerializer.Deserialize<AiExtractResponse>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        if (parsed != null) parsed.ExtractionMode = "OpenAI Registration Agent";
        return parsed;
    }

    private async Task<EmployeeAiDraftDto?> TryExtractEmployeeWithOpenAiAsync(string rawText, string apiKey)
    {
        var prompt = """
            Extract hospital employee details from the text and return ONLY valid JSON with these exact keys:
            fullName, department (one of: Medical, Nursing, Pharmacy, Laboratory, Radiology, Admin, Support),
            roleTitle, shift (Day or Night), monthlyGross (number).
            """;

        var json = await CallOpenAiJsonAsync(rawText, prompt, apiKey);
        if (string.IsNullOrWhiteSpace(json)) return null;

        var parsed = JsonSerializer.Deserialize<EmployeeAiDraftDto>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        if (parsed != null) parsed.ExtractionMode = "OpenAI Registration Agent";
        return parsed;
    }

    private async Task<string?> CallOpenAiJsonAsync(string userText, string systemPrompt, string apiKey)
    {
        var client = _httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

        var payload = new
        {
            model = "gpt-4o-mini",
            response_format = new { type = "json_object" },
            messages = new object[]
            {
                new { role = "system", content = systemPrompt },
                new { role = "user", content = userText }
            }
        };

        var response = await client.PostAsync(
            "https://api.openai.com/v1/chat/completions",
            new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json")
        );

        if (!response.IsSuccessStatusCode) return null;

        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return doc.RootElement
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString();
    }

    private static AiExtractResponse MergePatientDraft(AiExtractResponse? prev, AiExtractResponse next)
    {
        if (prev == null) return next;

        return new AiExtractResponse
        {
            FullName = !string.IsNullOrWhiteSpace(next.FullName) ? next.FullName : prev.FullName,
            DateOfBirth = next.DateOfBirth ?? prev.DateOfBirth,
            Age = next.Age > 0 ? next.Age : prev.Age,
            Gender = !string.IsNullOrWhiteSpace(next.Gender) ? next.Gender : prev.Gender,
            Phone = !string.IsNullOrWhiteSpace(next.Phone) ? next.Phone : prev.Phone,
            Email = !string.IsNullOrWhiteSpace(next.Email) ? next.Email : prev.Email,
            Address = !string.IsNullOrWhiteSpace(next.Address) ? next.Address : prev.Address,
            EmergencyContact = !string.IsNullOrWhiteSpace(next.EmergencyContact) ? next.EmergencyContact : prev.EmergencyContact,
            BloodGroup = !string.IsNullOrWhiteSpace(next.BloodGroup) ? next.BloodGroup : prev.BloodGroup,
            InsuranceProvider = !string.IsNullOrWhiteSpace(next.InsuranceProvider) ? next.InsuranceProvider : prev.InsuranceProvider,
            InsurancePolicyNumber = !string.IsNullOrWhiteSpace(next.InsurancePolicyNumber) ? next.InsurancePolicyNumber : prev.InsurancePolicyNumber,
            ExtractionMode = next.ExtractionMode
        };
    }

    private static AiExtractResponse ParsePatientLocally(string text)
    {
        var result = new AiExtractResponse { ExtractionMode = "Built-in AI Registration Agent" };

        var emailMatch = Regex.Match(text, @"[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}");
        if (emailMatch.Success) result.Email = emailMatch.Value.Trim();

        var emergencyMatch = Regex.Match(text, @"(?:Emergency\s*Contact|ICE|Next\s*of\s*Kin)\s*[:\-]?\s*([^\r\n;.]+)", RegexOptions.IgnoreCase);
        if (emergencyMatch.Success) result.EmergencyContact = emergencyMatch.Groups[1].Value.Trim();

        var labeledPhone = Regex.Match(text, @"(?:Phone|Mobile|Tel|Cell|Contact\s*Number|Reachable\s*at)\s*[:\-]?\s*(\+?\d[\d\s\-().]{7,}\d)", RegexOptions.IgnoreCase);
        if (labeledPhone.Success)
        {
            result.Phone = labeledPhone.Groups[1].Value.Trim();
        }
        else
        {
            var phoneMatches = Regex.Matches(text, @"(?:\+?\d{1,2}[\s.-]?)?(?:\(?\d{3}\)?[\s.-]?\d{3}[\s.-]?\d{4}|\d{5}[\s.-]?\d{5})");
            foreach (Match m in phoneMatches)
            {
                if (string.IsNullOrEmpty(result.EmergencyContact) || !result.EmergencyContact.Contains(m.Value))
                {
                    result.Phone = m.Value.Trim();
                    break;
                }
            }
        }

        var dobMatch = Regex.Match(text, @"(?:DOB|Date\s*of\s*Birth|Born)\s*[:\-]?\s*(\d{4}[-/]\d{1,2}[-/]\d{1,2}|\d{1,2}[-/]\d{1,2}[-/]\d{2,4})", RegexOptions.IgnoreCase);
        if (dobMatch.Success && DateTime.TryParse(dobMatch.Groups[1].Value, out var dob))
            result.DateOfBirth = dob.Date;

        var ageMatch = Regex.Match(text, @"(?:Age\s*(?:is|:|\-)\s*(\d{1,3})|(\d{1,3})\s*(?:years?\s*old|yo\b|y/o|yrs?\b))", RegexOptions.IgnoreCase);
        if (ageMatch.Success)
        {
            var rawAge = !string.IsNullOrEmpty(ageMatch.Groups[1].Value) ? ageMatch.Groups[1].Value : ageMatch.Groups[2].Value;
            if (int.TryParse(rawAge, out var age) && age is >= 0 and <= 130) result.Age = age;
        }
        else if (result.DateOfBirth.HasValue)
        {
            var today = DateTime.Today;
            var computedAge = today.Year - result.DateOfBirth.Value.Year;
            if (result.DateOfBirth.Value.Date > today.AddYears(-computedAge)) computedAge--;
            result.Age = Math.Max(0, computedAge);
        }

        var genderMatch = Regex.Match(text, @"(?:Gender|Sex)\s*(?:is|:|\-)\s*(Male|Female|Other|Non-binary)|\b(Male|Female)\b", RegexOptions.IgnoreCase);
        if (genderMatch.Success)
        {
            var rawGender = !string.IsNullOrEmpty(genderMatch.Groups[1].Value) ? genderMatch.Groups[1].Value : genderMatch.Groups[2].Value;
            result.Gender = char.ToUpper(rawGender[0]) + rawGender[1..].ToLower();
        }

        var nameMatch = Regex.Match(text, @"(?:Patient\s*Name|Full\s*Name|Name)\s*(?:is|:|\-)\s*([A-Z][a-zA-Z'-]+(?:\s+[A-Z][a-zA-Z'-]+){1,3})", RegexOptions.IgnoreCase);
        if (!nameMatch.Success)
        {
            nameMatch = Regex.Match(text, @"(?:Register|Add|Patient|Referral\s*for|Intake\s*for)\s+(?:patient\s+)?([A-Z][a-zA-Z'-]+(?:\s+[A-Z][a-zA-Z'-]+){1,2})", RegexOptions.IgnoreCase);
        }
        if (nameMatch.Success) result.FullName = nameMatch.Groups[1].Value.Trim();

        var addressMatch = Regex.Match(text, @"(?:Address|Residence|Living\s*at|Lives\s*at)\s*[:\-]?\s*([^\r\n;]+?)(?=\s*(?:\r|\n|$|Blood|Emergency|Insurance|Phone|Email|Policy))", RegexOptions.IgnoreCase);
        if (addressMatch.Success) result.Address = addressMatch.Groups[1].Value.Trim().TrimEnd('.', ',');

        var bloodMatch = Regex.Match(text, @"(?:Blood\s*(?:Group|Type)\s*[:\-]?\s*)?(AB|A|B|O)[+-]", RegexOptions.IgnoreCase);
        if (bloodMatch.Success)
        {
            var typeMatch = Regex.Match(bloodMatch.Value.ToUpper(), @"(AB|A|B|O)[+-]");
            if (typeMatch.Success) result.BloodGroup = typeMatch.Value;
        }

        var insMatch = Regex.Match(text, @"(?:Insurance(?:\s*Provider)?|Insured\s*with|Insurer)\s*[:\-]?\s*([A-Za-z0-9 &]+?)(?=\s*(?:,|;|\r|\n|Policy|#|$))", RegexOptions.IgnoreCase);
        if (insMatch.Success) result.InsuranceProvider = insMatch.Groups[1].Value.Trim();

        var policyMatch = Regex.Match(text, @"(?:Policy\s*(?:Number|No\.?|#)?|Member\s*ID)\s*[:\-#]?\s*([A-Z0-9\-]{4,})", RegexOptions.IgnoreCase);
        if (policyMatch.Success) result.InsurancePolicyNumber = policyMatch.Groups[1].Value.Trim();

        return result;
    }

    private static EmployeeAiDraftDto ParseEmployeeLocally(string text)
    {
        var draft = new EmployeeAiDraftDto
        {
            Department = "",
            Shift = "",
            ExtractionMode = "Built-in AI Registration Agent"
        };

        // 1. Shift
        if (Regex.IsMatch(text, @"\bnight\b", RegexOptions.IgnoreCase)) draft.Shift = "Night";
        else if (Regex.IsMatch(text, @"\bday\b", RegexOptions.IgnoreCase)) draft.Shift = "Day";

        // 2. Department
        foreach (var dept in KnownDepartments)
        {
            if (Regex.IsMatch(text, $@"\b{dept}\b", RegexOptions.IgnoreCase))
            {
                draft.Department = dept;
                break;
            }
        }
        if (string.IsNullOrEmpty(draft.Department))
        {
            if (Regex.IsMatch(text, @"\b(doctor|cardiology|neurology|surgery|pediatric|orthopedic)\b", RegexOptions.IgnoreCase))
                draft.Department = "Medical";
            else if (Regex.IsMatch(text, @"\bnurse\b", RegexOptions.IgnoreCase))
                draft.Department = "Nursing";
            else if (Regex.IsMatch(text, @"\blab\b", RegexOptions.IgnoreCase))
                draft.Department = "Laboratory";
        }

        // 3. Role / Designation
        var labeledRole = Regex.Match(text, @"(?:Role|Designation|Title|as\s+a|as)\s*[:\-]?\s*([A-Za-z ]{3,35})(?=\s*(?:,|in\b|with\b|shift\b|salary\b|gross\b|$))", RegexOptions.IgnoreCase);
        if (labeledRole.Success)
        {
            draft.RoleTitle = labeledRole.Groups[1].Value.Trim();
        }
        else
        {
            foreach (var role in KnownRoles)
            {
                if (Regex.IsMatch(text, $@"\b{Regex.Escape(role)}\b", RegexOptions.IgnoreCase))
                {
                    draft.RoleTitle = role;
                    break;
                }
            }
        }

        // 4. Monthly Gross Salary (supports 38000, ₹45,000, 35k, 1.2L / lakh)
        var lakhMatch = Regex.Match(text, @"(?:₹|rs\.?|salary|gross|pay)?\s*(\d+(?:\.\d+)?)\s*(?:lakh|lac|l)\b", RegexOptions.IgnoreCase);
        var kMatch = Regex.Match(text, @"(?:₹|rs\.?|salary|gross|pay)?\s*(\d+(?:\.\d+)?)\s*k\b", RegexOptions.IgnoreCase);
        var numMatch = Regex.Match(text, @"(?:salary|gross|pay|₹|rs\.?)\s*[:\-]?\s*([\d,]{4,9})", RegexOptions.IgnoreCase);

        if (lakhMatch.Success && decimal.TryParse(lakhMatch.Groups[1].Value, out var lakhs))
            draft.MonthlyGross = Math.Round(lakhs * 100000m, 0);
        else if (kMatch.Success && decimal.TryParse(kMatch.Groups[1].Value, out var ks))
            draft.MonthlyGross = Math.Round(ks * 1000m, 0);
        else if (numMatch.Success && decimal.TryParse(numMatch.Groups[1].Value.Replace(",", ""), out var plain))
            draft.MonthlyGross = plain;

        // 5. Full Name
        var nameMatch = Regex.Match(text, @"(?:Name|Employee)\s*(?:is|:|\-)\s*((?:Dr\.\s*)?[A-Z][a-zA-Z'-]+(?:\s+[A-Z][a-zA-Z'-]+){1,2})", RegexOptions.IgnoreCase);
        if (!nameMatch.Success)
        {
            nameMatch = Regex.Match(text, @"(?:Add|Register|Hire|Onboard)\s+((?:Dr\.\s*)?[A-Z][a-zA-Z'-]+(?:\s+[A-Z][a-zA-Z'-]+){1,2})", RegexOptions.IgnoreCase);
        }
        if (nameMatch.Success)
            draft.FullName = nameMatch.Groups[1].Value.Trim();

        return draft;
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
