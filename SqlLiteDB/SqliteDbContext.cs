using Microsoft.EntityFrameworkCore;
using SalesSmartApp.Models;
using SalesSmartApp.Models.LiteDto;


namespace SalesSmartApp.SqlLiteDB
{
    public class SqliteDbContext : DbContext
    {
        public SqliteDbContext(DbContextOptions<SqliteDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<OnlChlnMnX>()
                .HasKey(x => new { x.ChallanDt, x.ChallanNo });

            modelBuilder.Entity<OnlChlnPtyX>()
                .HasKey(x => new { x.ChallanNo, x.CommonCd,x.TpNos });

            modelBuilder.Entity<OnlChlnPrdX>()
                .HasKey(x => new { x.ChallanNo, x.CommonCd,x.InvNos,x.ProdCode});

            modelBuilder.Entity<PartyDocsX>()
                .HasKey(x => x.Id);

            modelBuilder.Entity<PartyDocsX>()
                .Property(x => x.Id)
                .ValueGeneratedOnAdd();  // EF knows this is identity

            modelBuilder.Entity<SMBeatX>()
         .HasKey(x => new { x.CommonCd, x.BeatDate });
            
            modelBuilder.Entity<CostCenterMasterX>()
                 .HasKey(x => x.Principle);
        }

     
        public async Task<int> SaveDocAsync(PartyDocsX doc)
        {
            await PartyDocsX.AddAsync(doc);
            return await SaveChangesAsync();
        }

        public async Task<List<PartyDocsX>> GetByCommonCdAsync(string commonCd)
        {
            return await PartyDocsX
                .Where(x => x.CommonCd == commonCd)
                .AsNoTracking()   // 🔥 faster read (no tracking)
                .ToListAsync();
        }


        public DbSet<TblUserMaster> TblUserMaster { get; set; }
        public DbSet<UserTokenJwt> userTokenJwts { get; set; }
        public DbSet<UserRefershToken> UserRefershToken { get; set; }
        public DbSet<RoleMaster> RoleMaster { get; set; }
        public DbSet<OnlChlnMnX> OnlChlnMnX { get; set; }
        public DbSet<OnlChlnPtyX> OnlChlnPtyX { get; set; }
        public DbSet<PartyDetailsX> PartyDetailsX { get; set; }
        public DbSet<OnlChlnPrdX> OnlChlnPrdX { get; set; }
        public DbSet<ProductMasterX> ProductMasterX { get; set; }
        public DbSet<PartyDocsX> PartyDocsX { get; set; }
        public DbSet<MenuMaster> MenuMaster { get; set; }
        public DbSet<AccessMaster> AccessMaster { get; set; }
        public DbSet<PartySalesmenX> PartySalesmenX { get; set; }
        public DbSet<PartyUserLogs> PartyUserLogs { get; set; }
        public DbSet<SalesOrderMainX> SalesOrderMainX { get; set; }
        public DbSet<PartyLicencesX> PartyLicencesX { get; set; }
        public DbSet<InvoiceMainX> InvoiceMainX { get; set; }
        public DbSet<PartyPrinciX> PartyPrinciX { get; set; }
        public DbSet<OutstandingsX> OutstandingsX { get; set; }
        public DbSet<MessageMasterX> MessageMasterX { get; set; }
        public DbSet<SMBeatX> SMBeatX { get; set; }
        public DbSet<OfflineRequest> OfflineRequests { get; set; }
        public DbSet<CostCenterMasterX> CostCenterMasterX { get; set; }
        public DbSet<OutStandingSummary> OutStandingSummary { get; set; }
        public DbSet<SalesOrderSaveData> SalesOrderSaveData { get; set; }
    }
}
