using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prodruler.src.rules
{
    internal class FuncRequest
    {
        public static decimal CalculateSumForRequest(Request request)
        {
            if (request == null) return 0;
            decimal sum = 0;
            foreach (RequestRuler ruler in request.RequestRuler)
            {
                RulerType type = ruler.RulerType;
                RulerTolerance toler = MainWindow.db.RulerTolerance
                    .FirstOrDefault(rt => 
                    rt.ClassID == ruler.ClassID &&
                    rt.TypeID == ruler.RulerTypeID);
                if (toler == null) continue;
                sum += toler.Cost * ruler.Count;
            }
            request.Sum = sum;
            return sum;
        }
        public static void CalculateRequests()
        {
            List<Request> requests = MainWindow.db.Request.ToList();
            string s = "";
            foreach (Request request in requests)
            {
                decimal sum = CalculateSumForRequest(request);
                s += $"{request.ID} - {sum}\n";
            }
            MainWindow.db.SaveChanges();
            //Msg.Info(s);
        }
    }
}
