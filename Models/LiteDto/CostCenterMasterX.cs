using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesSmartApp.Models.LiteDto
{
    public class CostCenterMasterX
    {
        [Key]
       public string Principle { get; set; }

        public string PTypes { get; set; }
    }
}
