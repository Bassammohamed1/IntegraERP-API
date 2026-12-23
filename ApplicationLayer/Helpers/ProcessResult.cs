
namespace ApplicationLayer.Helpers
{
    public class ProcessResult
    {
        public bool Succeeded { get; set; }
        public string? Error { get; set; }
        public object? Model { get; set; }
    }
}
