using Microsoft.Azure.CognitiveServices.Vision.ComputerVision;
using Microsoft.Azure.CognitiveServices.Vision.ComputerVision.Models;

namespace Lesson_Final_Azure.Services
{
    public class VisionModerationService
    {
        private readonly ComputerVisionClient _client;

        public VisionModerationService()
        {
            

            _client = new ComputerVisionClient(new ApiKeyServiceClientCredentials(key))
            {
                Endpoint = endpoint!.TrimEnd('/')
            };
        }

        public async Task<(double adult, double racy, List<string> tags)> CheckAsync(Stream imageStream)
        {
            var features = new List<VisualFeatureTypes?> { VisualFeatureTypes.Adult, VisualFeatureTypes.Tags };

            var analysis = await _client.AnalyzeImageInStreamAsync(imageStream, visualFeatures: features);

            var adult = analysis.Adult?.AdultScore ?? 0.0;
            var racy = analysis.Adult?.RacyScore ?? 0.0;

            var tags = analysis.Tags?.Select(t => t.Name).Where(n => !string.IsNullOrWhiteSpace(n)).ToList()
                       ?? new List<string>();

            return (adult, racy, tags);
        }
    }
}
