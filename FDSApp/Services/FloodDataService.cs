using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FDSApp.Services
{
    public class FloodDataService
    {
        private readonly IHttpClientFactory httpClientFactory;

        public FloodDataService(IHttpClientFactory httpClientFactory)
        {
            this.httpClientFactory = httpClientFactory;
        }
    }
}
