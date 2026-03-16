using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesSmartApp.Models
{
    public class CamRequCon : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            var invoice = values[0]?.ToString()?.TrimStart(';');
            var party = values[1] as PrtyChln;

            if (party == null || string.IsNullOrWhiteSpace(invoice))
                return null;

            return new CamDto
            {
                InvNo = invoice,
                CommonCd  = party.CommanCd ?? string.Empty,
                ChallanNo = party.ChallanNo ?? string.Empty,
                ChallanDt = party.ChallanDt ?? null,
                PartyName = party.Accountname ?? string.Empty,
                
            };
           
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }

}
