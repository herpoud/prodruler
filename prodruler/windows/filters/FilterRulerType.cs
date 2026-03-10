using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prodruler.windows.filters
{
    public class FilterRulerType
    {
        public Material Material { get; set; }
        public int? MinLength { get; set; }
        public int? MaxLength { get; set; }
        public double WeightMax { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
    }
}
