
namespace ApplicationLayer.Helpers
{
    public class APIResponse
    {
        public int StatusCode { get; set; }
        public bool Succeeded { get; set; }
        public string? Message { get; set; }
        public object? Model { get; set; }
    }
}
