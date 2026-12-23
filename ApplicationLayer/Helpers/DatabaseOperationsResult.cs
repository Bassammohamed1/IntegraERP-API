
namespace ApplicationLayer.Helpers
{
    public class DatabaseOperationsResult
    {
        public bool Succeeded { get; set; }
        public string? Error { get; set; }
        public object? Model { get; set; }
    }
}
