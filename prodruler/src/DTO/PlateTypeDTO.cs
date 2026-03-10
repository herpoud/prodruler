using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prodruler.src.DTO
{
    public class PlateTypeDTO
    {
        public PlateType PlateType { get; set; }
        public string Name { get; set; }
        public string Count { get; set; }
        public decimal MaxPrice { get; set; }
        public decimal MinPrice { get; set; }
    }
}
