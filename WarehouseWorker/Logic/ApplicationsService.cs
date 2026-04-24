namespace WarehouseWorker.Logic
{
    public class ApplicationsService
    {
        private readonly ExcelDataParser _excelData;

        public ApplicationsService(ExcelDataParser excelData)
        {
            _excelData = excelData;
        }

        public List<Other.ApplicationInfo>? GetClientsByProductName(string productName)
        {
            var products = _excelData.GetProducts();

            if (products == null)
                return null;

            var product = products.FirstOrDefault(x => string.Equals(x.Name?.Trim(), productName, StringComparison.OrdinalIgnoreCase));

            if (product == null)
                return null;

            var applicationsList = _excelData.GetApplications()?.Where(x => x.ProductCode.ToLower() == product.Code.ToLower()).ToList();
            var clients = _excelData.GetClients()?.ToDictionary(x => x.Code);

            if (applicationsList == null)
                return null;

            if (clients == null)
                return null;

            var result = new List<Other.ApplicationInfo>();

            foreach (var app in applicationsList)
            {
                if (clients.ContainsKey(app.ClientCode))
                    result.Add(new Other.ApplicationInfo(clients[app.ClientCode], app.Quantity, app.PlacementDate));
            }

            return result;


        }

        public List<Other.ClientInfo>? GetGoldClients(int year, int month)
        {
            var applicationsList = _excelData.GetApplications()?.Where(x => x.PlacementDate.Year == year && x.PlacementDate.Month == month).ToList();

            if (applicationsList == null || !applicationsList.Any())
                return null;

            var clients = _excelData.GetClients()?.ToDictionary(x => x.Code);
            var applicationsCount = applicationsList.GroupBy(x => x.ClientCode).Select(y => new { ClientCode = y.Key, Count = y.Count() }).ToList();
            var maxCount = applicationsCount.Max(x => x.Count);
            var goldClientCodes = applicationsCount.Where(x => x.Count == maxCount).Select(x => x.ClientCode);
            var result = new List<Other.ClientInfo>();


            foreach (var code in goldClientCodes)
            {
                if (clients.ContainsKey(code))
                    result.Add(new Other.ClientInfo(clients[code], maxCount));
            }

            return result;
        }
    }
}
