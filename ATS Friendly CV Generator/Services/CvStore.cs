using System.Text.Json;
using ATS_Friendly_CV_Generator.Models;
using Microsoft.JSInterop;

namespace ATS_Friendly_CV_Generator.Services;

/// <summary>Keeps the CV in the browser's localStorage. Nothing is sent to a server.</summary>
public class CvStore(IJSRuntime js)
{
    private const string Key = "cv-studio";
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web) { WriteIndented = true };

    public async Task<CvDocument> LoadAsync()
    {
        var json = await js.InvokeAsync<string?>("localStorage.getItem", Key);
        if (string.IsNullOrWhiteSpace(json)) return new CvDocument();

        try
        {
            return FromJson(json);
        }
        catch (JsonException)
        {
            // Keep the unreadable copy so that the next save doesn't destroy it.
            await js.InvokeVoidAsync("localStorage.setItem", Key + "-unreadable", json);
            return new CvDocument();
        }
    }

    public ValueTask SaveAsync(CvDocument cv) => js.InvokeVoidAsync("localStorage.setItem", Key, ToJson(cv));

    public static string ToJson(CvDocument cv) => JsonSerializer.Serialize(cv, Options);

    /// <exception cref="JsonException">The text is not a CV exported by this app.</exception>
    public static CvDocument FromJson(string json)
    {
        var cv = JsonSerializer.Deserialize<CvDocument>(json, Options);
        if (cv is null || cv.Info is null || HasGap(cv.Skills) || HasGap(cv.Experience) || HasGap(cv.Projects) || HasGap(cv.Education))
            throw new JsonException("Not a CV file.");
        return cv;
    }

    private static bool HasGap<T>(List<T>? items) => items is null || items.Any(i => i is null);
}
