namespace WarehouseWorker.Models
{
    public class Applications
    {
        public string RequestCode { get; set; }
        public string ProductCode { get; set; }
        public string ClientCode { get; set; }
        public string ApplicationNumber {  get; set; }
        public double Quantity { get; set; }
        public DateTime PlacementDate {  get; set; }
    }
}
