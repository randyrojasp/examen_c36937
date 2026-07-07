namespace ExamTwo.Service.DTO
{
    public class OrderRequest
    {
        public Dictionary<string, int> Order { get; set; }
        public Payment Payment { get; set; }
    }
    public class Payment
    {
        public int TotalAmount { get; set; }
        public List<int> Coins { get; set; }
        public List<int> Bills { get; set; }
    }
    public class ChangeDTO
    {
        public int Change { get; set; }
        public string Message { get; set; }
    }
}
