using System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
// Aşağıdaki kütüphaneyi eklemeyi unutma, SQL komutları bununla çalışır:
using System.Data.SqlClient;

namespace RandevuTakipOtomasyonu
{
    class SqlBaglantisi
    {
        
        public SqlConnection baglanti()
        {


            SqlConnection baglan = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=RandevuTakipDB;Integrated Security=True");

            baglan.Open();
            return baglan;
        }
    }
}