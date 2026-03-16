using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesSmartApp.Models;
  public class ProductSummary
        {
            public string ChallanNo { get; set; }
            public string CommonCd { get; set; }

            public int? TotalProdCs { get; set; }
            public int? TotalProdBt { get; set; }
            public int TotalTpNos { get; set; }

            public string FirstTpNo { get; set; }
            public string LastTpNo { get; set; }
        }

    

