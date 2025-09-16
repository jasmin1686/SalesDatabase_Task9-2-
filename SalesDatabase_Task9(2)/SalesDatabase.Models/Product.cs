using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesDatabase_Task9_2_.SalesDatabase.Models
{
    internal class Product
    {
        public int ProductId { get; set; }
        [MaxLength(50)]
        public string Name { get; set; }
        public double Quantity { get; set; }
        public decimal Price { get; set; }
        [MaxLength(250)]
        [DefaultValue("No Description")]
        public string Description { get; set; }
        public List<Sale> Sales { get; set; }

    }
}
