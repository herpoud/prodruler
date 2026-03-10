using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prodruler.src
{
    internal class FuncRuler
    {
        private static prodruler_bdEntities db;
        static FuncRuler()
        {
            db = MainWindow.db;
        }
        public static List<ProductionStage> GetRequiredStages(RulerType rulerType)
        {
            return db.RulerTypeProdStage.Where(rts => rts.VariantID == rulerType.VariantID).Select(rts => rts.ProductionStage).ToList();
        }
        public static int GetCountRequiredStages(RulerType rulerType)
        {
            return GetRequiredStages(rulerType).Count;
        }
        public static List<ProductionStage> GetCompleteStages(Ruler ruler)
        {
            return db.RulerProduction.Where(rp => rp.RulerID == ruler.ID).Select(rp => rp.ProductionStage).ToList();
        }
        public static int GetCountCompleteStages(Ruler ruler)
        {
            return GetCompleteStages(ruler).Count;
        }
        public static List<RulerType> RefreshRulerType(RulerVariant rulerVariant)
        {
            if (rulerVariant == null)
            {
                return null;
            }
            List<RulerType> rulerTypes = MainWindow.db.RulerType.Where(rt => rt.RulerVariant.ID == rulerVariant.ID).ToList();

            // тут обработка фильтров

            return rulerTypes;
        }
    }
}
