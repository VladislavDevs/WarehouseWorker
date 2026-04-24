using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseWorker.Other
{
    public class ClientInfo
    {
        public ClientInfo(Models.Clients client, int count)
        {
            this.Client = client;
            this.Count = count;
        }

        public Models.Clients Client { get; set; }
        public int Count { get; set; }
    }
}
