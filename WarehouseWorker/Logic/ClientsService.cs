namespace WarehouseWorker.Logic
{
    public class ClientsService
    {
        private readonly ExcelDataParser _excelData;

        public ClientsService(ExcelDataParser excelData)
        {
            _excelData = excelData;
        }

        public bool UpdateContact(string orgName, string newContact)
        {
            var clients = _excelData.GetClients();

            if (clients == null)
                return false;

            if(!clients.Any(x => x.OrgName.ToLower() == orgName.ToLower().Trim()))
                return false;

            return _excelData.UpdateContact(orgName, newContact);
        }
    }
}