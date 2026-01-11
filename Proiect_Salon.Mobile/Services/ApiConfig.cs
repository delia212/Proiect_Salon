using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proiect_Salon.Mobile.Services
{
    public static class ApiConfig
    {
#if ANDROID
        public const string BaseUrl = "http://10.0.2.2:5197"; 
#else
        public const string BaseUrl = "https://localhost:7190";
#endif
    }
}


