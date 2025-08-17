using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KutuphaneSistemYonetimi
{
    public class ConnectionString
    {
        public static string ConStrLocal = @"Data Source = .\SQLEXPRESS; Initial Catalog = Kutuphane_DB; Integrated Security = True";
        public static string ConStrLive = @"Data Source = .\SQLEXPRESS; Initial Catalog = Kutuphane_DB; Integrated Security = True";
    }
}
