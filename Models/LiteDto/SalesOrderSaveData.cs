using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesSmartApp.Models.LiteDto
{
    public class SalesOrderSaveData
    {
        // Properties corresponding to Add("Key", "Label") entries
        [Key]
        public string CatG { get; set; } = string.Empty; 
        public int BtlIncs { get; set; }
        public DateOnly? DDate { get; set; } 
        public int? Case { get; set; } 
        public int? Botls { get; set; }
        public int Free { get; set; } 
        public string? Msg { get; set; } 
        public string? Pono { get; set; } 
        public string? SplPack { get; set; }
        public decimal? Cdper { get; set; } 
        public decimal? Amt { get; set; } 
        public decimal? Mrp { get; set; } 
        public decimal? CsRate { get; set; }
        public decimal? BtlRate { get; set; }
        public decimal? VatAmt { get; set; } 
        public decimal? Rebate { get; set; } 
        public string? RbtType { get; set; } 
        public string? RbtRemark { get; set; } 
        public string? SchemeNm { get; set; }
        public string? SchemeTyp1 { get; set; }
        public decimal? AmtTyp1 { get; set; } 
        public decimal? Amt1 { get; set; }
        public string SchemeTyp2 { get; set; } = string.Empty; 
        public decimal? AmtTyp2 { get; set; } 
        public decimal? Amt2 { get; set; } 
        public string SchemeTyp3 { get; set; } = string.Empty; 
        public decimal? AmtTyp3 { get; set; }
        public decimal? Amt3 { get; set; }
        public string SchemeTyp4 { get; set; } = string.Empty; 
        public decimal? AmtTyp4 { get; set; } 
        public decimal? Amt4 { get; set; } 
        public string SchemeTyp5 { get; set; } = string.Empty;
        public decimal? AmtTyp5 { get; set; } 
        public decimal? Amt5 { get; set; } 
        public string SchemeTyp6 { get; set; } = string.Empty;
        public decimal? AmtTyp6 { get; set; } 
        public decimal? Amt6 { get; set; } 
        public decimal? GiftQty { get; set; } 
        public decimal? SrNo { get; set; } 
        public decimal? ShopStk { get; set; }
        public string? SchemeCd { get; set; } 
        public int? Instock { get; set; }
        public string SchemeType { get; set; } = string.Empty; 
        public int? PerCase { get; set; } 
        public int? ProdId { get; set; }
        public int? GiftCd  { get; set; }
        public int? VatPer { get; set; } 
        public string ProdName { get; set; } = string.Empty; 
       
    }
}
