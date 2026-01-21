using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace JJBA_Store
{
    public class Products
    {
        public int ProductID { get; set; }
        public required string Name { get; set; }
        public string Price { get; set; }
        public int Stock { get; set; }
        public string categoryName { get; set; }
    }
}
