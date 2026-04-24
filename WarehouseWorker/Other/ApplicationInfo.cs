namespace WarehouseWorker.Other
{
    public class ApplicationInfo
    {
        public ApplicationInfo(Models.Clients client, double quantity, DateTime date)
        {
            this.Client = client;
            this.Quantity = quantity;
            this.Date = date;
        }

        public Models.Clients Client {  get; set; }
        public double Quantity { get; set; }
        public DateTime Date { get; set; }
    }
}
