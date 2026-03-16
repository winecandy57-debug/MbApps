using SalesSmartApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesSmartApp.ViewModel
{
    public class RtnChallanSupport
    {
        public string PartyName { get; }
        public List<RtnOrder> Items { get; }

        public RtnChallanSupport(string party, List<RtnOrder> items)
        {
            PartyName = party;
            Items = items;
        }
    }
}
