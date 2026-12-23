
namespace DomainLayer.Statics
{
    public static class AccountsTypes
    {
        public static IEnumerable<string> SetOne { get; set; } = ["Asset", "Expense"];
        public static IEnumerable<string> SetTwo { get; set; } = ["Liability", "Equity", "Revenue"];
    }
}
