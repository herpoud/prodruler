using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prodruler.src
{
    internal class ProdRulerDTO
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string RequestID { get; set; }
        public string ValueComplete { get; set; }
        public ProdRulerDTO(Ruler ruler, int countComplete, int countRequired)
        {
            ID = ruler.ID;
            Name = ruler.RulerType.Name;
            RequestID = ruler.RequestID.HasValue ? $"Заказ: №{ruler.RequestID}" : "Без заказа";
            int percentProd;
            if (countComplete != 0)
            {
                percentProd = (int)Math.Round(countComplete / (double)countRequired * 100);
            }
            else
            {
                percentProd = 0;
            }
            ValueComplete = $"{countComplete} / {countRequired} ({percentProd}%)";
        }
        public static List<ProdRulerDTO> GetListDTO(prodruler_bdEntities db, bool isCreated)
        {
            List<ProdRulerDTO> prodRulerDTOs = new List<ProdRulerDTO>();
            List<Ruler> rulers = db.Ruler.Where(r => r.Created == isCreated).ToList();
            foreach (Ruler ruler in rulers)
            {
                int countComplete = 0;
                int countRequired = 0;
                if (isCreated == false)
                {
                    countComplete = FuncRuler.GetCountCompleteStages(ruler);
                    countRequired = FuncRuler.GetCountRequiredStages(ruler.RulerType);
                }
                prodRulerDTOs.Add(new ProdRulerDTO(ruler, countComplete, countRequired));
            }
            return prodRulerDTOs;
        }
    }
}
