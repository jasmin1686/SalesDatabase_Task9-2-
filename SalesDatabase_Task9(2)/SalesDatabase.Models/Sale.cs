using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesDatabase_Task9_2_.SalesDatabase.Models
{
    internal class Sale
    {
        public int SaleId { get; set; }
        //[DefaultValue("GETDATE()")]
        public DateTime Date { get; set; }
        public int Productid { get; set; }
        public Product product { get; set; }
        public int Customerid { get; set; }
        public Customer Customer { get; set; }
        public int Storeid { get; set; }
        public Store Store { get; set; }

    }
}
