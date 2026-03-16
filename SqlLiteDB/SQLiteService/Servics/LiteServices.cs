
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using SalesSmartApp.Models;
using SalesSmartApp.Models.LiteDto;
using SalesSmartApp.Pages;
using SalesSmartApp.Pages.Sales;
using SQLitePCL;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace SalesSmartApp.SqlLiteDB.SQLiteService.Servics
{
    public class LiteServices : ILiteServices
    {
        private readonly SqliteDbContext _context;
        private readonly string _localImageBasePath = Path.Combine(FileSystem.AppDataDirectory, "Images");
        public static class DbLock
        {
            public static readonly SemaphoreSlim Locker = new(1, 1);
        }

        public LiteServices(SqliteDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            Directory.CreateDirectory(_localImageBasePath);
        }

        public async Task<OnlChlnMnX?> TodayChallan(DateTime? challanDt, string userId)
        {
            if (challanDt == null || string.IsNullOrEmpty(userId))
                return null;

            return await _context.OnlChlnMnX
                .Where(x =>
                    x.DlvMan == userId &&
                    x.ChallanDt == challanDt &&
                    x.ChlnEnd == null)
                .Select(x => new OnlChlnMnX
                {
                    ChallanDt = x.ChallanDt,
                    ChallanNo = x.ChallanNo,
                    Distr = x.Distr,
                    TotPtys = x.TotPtys,
                    TotTps = x.TotTps,
                    TotInvs = x.TotInvs,
                    ChlnStart = x.ChlnStart,
                    ChlnEnd = x.ChlnEnd,
                    sTotTps = x.sTotTps,
                    eTotTps = x.eTotTps,
                    totbotls = x.totbotls,
                    totCases = x.totCases
                })
                .FirstOrDefaultAsync();
        }

        public async Task<List<OnlChlnPtyX>> PartyLocation(DateTime? ChallanDt, string ChallanNo)
        {
            if (ChallanDt == null)
            {
                return new List<OnlChlnPtyX>();
            }
            var AccountData = await _context.OnlChlnPtyX
                .Where(c => c.ChallanNo == ChallanNo)
                .OrderBy(c => c.ChlnSrNo)
                .Select(c => new OnlChlnPtyX
                {
                    ChlnSrNo = c.ChlnSrNo,
                    PartyName = c.PartyName,
                    CommonCd = c.CommonCd,
                    Location = c.Location,
                }).ToListAsync();

            return AccountData;
        }

        public async Task<List<OnlChlnPrdX>> LoadProduct(string challanNo)
        {
            if (string.IsNullOrWhiteSpace(challanNo))
                return new List<OnlChlnPrdX>();

            var loadData = await _context.OnlChlnPrdX
                .Where(c => c.ChallanNo == challanNo)
                .GroupBy(c => new { c.ProdCode, c.ProductName })
                .Select(g => new OnlChlnPrdX
                {
                    ProdCode = g.Key.ProdCode,
                    ProductName = g.Key.ProductName,

                    // ✅ SUM duplicates
                    ProdCs = g.Sum(x => x.ProdCs),
                    ProdBt = g.Sum(x => x.ProdBt)
                })
                .ToListAsync();

            return loadData;
        }
        public async Task<ProductSummary> GetChallanProductSummary(string challanNo)
        {
            if (string.IsNullOrWhiteSpace(challanNo))
                return null;

            var result = await (
                from prd in _context.OnlChlnPrdX
                join pty in _context.OnlChlnPtyX
                    on prd.ChallanNo equals pty.ChallanNo   // ✅ JOIN ONLY ON ChallanNo
                where prd.ChallanNo == challanNo            // ✅ ONLY ChallanNo filter
                group new { prd, pty } by prd.ChallanNo
                into g
                select new ProductSummary
                {
                    ChallanNo = g.Key,

                    // 🔥 PRODUCT TOTALS
                    TotalProdCs = g.Select(x => new { x.prd.ProdCode, x.prd.ProdCs }).Distinct().Sum(x => x.ProdCs),
                    TotalProdBt = g.Select(x => new { x.prd.ProdCode, x.prd.ProdBt }).Distinct().Sum(x => x.ProdBt),
                    // 🔥 TOTAL TP COUNT (distinct)
                    TotalTpNos = g.Select(x => x.pty.TpNos).Distinct().Count(),
                    // 🔥 FIRST TP NO (by sequence)
                    FirstTpNo = g.OrderBy(x => x.pty.ChlnSrNo).Select(x => x.pty.TpNos).FirstOrDefault(),
                    // 🔥 LAST TP NO (by sequence)
                    LastTpNo = g.OrderByDescending(x => x.pty.ChlnSrNo).Select(x => x.pty.TpNos).FirstOrDefault()
                }
            ).FirstOrDefaultAsync();

            return result;
        }

        public async Task<bool> SetSerialWiseParty(string challanNo, string commonCd, string serialNo)
        {
            if (string.IsNullOrWhiteSpace(challanNo) ||
                string.IsNullOrWhiteSpace(commonCd) ||
                string.IsNullOrWhiteSpace(serialNo))
                return false;

            if (!int.TryParse(serialNo, out int srNo))
                return false;

            await DbLock.Locker.WaitAsync();   // 🔒 ONLY ADDITION
            try
            {
                int rows = await _context.Database.ExecuteSqlRawAsync(
                    @"UPDATE OnlChlnPtyX
                      SET ChlnSrNo = @sr
                      WHERE ChallanNo = @challan
                      AND CommonCd = @common;",
                    new SqliteParameter("@sr", srNo),
                    new SqliteParameter("@challan", challanNo),
                    new SqliteParameter("@common", commonCd)
                );

                return rows > 0;
            }
            finally
            {
                DbLock.Locker.Release();       // 🔓 ONLY ADDITION
            }
        }



        public async Task UpdateChallanStartEnd(string challanNo, string message)
        {
            if (string.IsNullOrWhiteSpace(challanNo) || string.IsNullOrWhiteSpace(message))
                return;

            var challan = await _context.OnlChlnMnX
                .FirstOrDefaultAsync(x => x.ChallanNo == challanNo);

            if (challan == null)
                return;

            var now = DateTime.Now;

            if (message.Equals("ChlnStart", StringComparison.OrdinalIgnoreCase))
            {
                // Update Start only if not already set
                if (challan.ChlnStart == null)
                    challan.ChlnStart = now;
            }
            else if (message.Equals("ChlnEnd", StringComparison.OrdinalIgnoreCase))
            {
                // Update End only if Start exists and End not already set
                if (challan.ChlnStart != null && challan.ChlnEnd == null)
                    challan.ChlnEnd = now;
            }

            _context.OnlChlnMnX.Update(challan);
            await _context.SaveChangesAsync();
        }


        /////////////////////////////party Challan///////////////////////////////

        public async Task<List<OnlChlnPtyX>> ShowPartyWiseData(string ChallanNo)
        {
            if (string.IsNullOrEmpty(ChallanNo))
                return new List<OnlChlnPtyX>();

            var loadData = await _context.OnlChlnPtyX
                .Where(c => c.ChallanNo == ChallanNo)
                .OrderBy(c => c.ChlnSrNo)   // ✅ ORDER BY ChallanSrNo
                .Select(c => new OnlChlnPtyX
                {
                    CommonCd = c.CommonCd,
                    ChallanNo = c.ChallanNo,
                    PartyName = c.PartyName,
                    InvNos = c.InvNos,
                    TotTps = c.TotTps,
                    TpNos = c.TpNos,
                    TotInvs = c.TotInvs,
                    ChlnSrNo = c.ChlnSrNo,
                    Location = c.Location,
                    PtyBgn = c.PtyBgn,
                    PtyEnd = c.PtyEnd,
                })
                .ToListAsync();

            return loadData;
        }
        public async Task<List<OnlChlnPtyX>> ShowAfterPtybgn(string ChallanNo, string Commoncd)
        {
            if (string.IsNullOrEmpty(ChallanNo))
                return new List<OnlChlnPtyX>();

            var loadData = await _context.OnlChlnPtyX
                .Where(c => c.ChallanNo == ChallanNo && c.CommonCd == Commoncd && c.PtyEnd == null)
                .OrderBy(c => c.ChlnSrNo)   // ✅ ORDER BY ChallanSrNo
                .Select(c => new OnlChlnPtyX
                {
                    CommonCd = c.CommonCd,
                    ChallanNo = c.ChallanNo,
                    PartyName = c.PartyName,
                    InvNos = c.InvNos,
                    TotTps = c.TotTps,
                    TpNos = c.TpNos,
                    TotInvs = c.TotInvs,
                    ChlnSrNo = c.ChlnSrNo,
                    Location = c.Location,
                    //Batch = c.Batch
                })
                .ToListAsync();

            return loadData;
        }

        public async Task<bool> UpdatePartyBgnEnd(string ChallanNo, string Message, string CommonCd)
        {
            // ✅ Validate inputs
            if (string.IsNullOrEmpty(ChallanNo) || string.IsNullOrEmpty(CommonCd) || string.IsNullOrEmpty(Message))
                return false;

            // 🔹 Find the matching record
            var party = await _context.OnlChlnPtyX
                .FirstOrDefaultAsync(x => x.ChallanNo == ChallanNo && x.CommonCd == CommonCd);

            if (party == null)
                return false; // record not found

            // 🔹 Update column based on message
            if (Message.Equals("PtyBgn", StringComparison.OrdinalIgnoreCase))
            {
                party.PtyBgn = DateTime.Now;
            }
            else if (Message.Equals("PtyEnd", StringComparison.OrdinalIgnoreCase))
            {
                party.PtyEnd = DateTime.Now;
            }
            else
            {
                return false; // invalid message
            }

            // 🔹 Save changes
            await _context.SaveChangesAsync();

            return true;
        }
        //////////////////////Return Challan///////////////////////////////////

        //public async Task<bool> SaveReturnOrder(string challanNo,string commonCd,string tpNo,string message)
        //{
        //    if (string.IsNullOrWhiteSpace(challanNo) ||
        //        string.IsNullOrWhiteSpace(commonCd) ||
        //        string.IsNullOrWhiteSpace(tpNo))
        //        return false;

        //    var record = await _context.OnlChlnPtyX
        //        .FirstOrDefaultAsync(x =>
        //            x.ChallanNo == challanNo &&
        //            x.CommonCd == commonCd &&
        //            x.TpNos == tpNo);

        //    if (record == null)
        //        return false;

        //    // Prevent double return
        //    if (record.Rtn == "Y")
        //        return false;

        //    record.Rtn = "Y";
        //    record.RtnReason = message;
        //    //record.RtnDate = DateTime.Now; // strongly recommended

        //    _context.OnlChlnPtyX.Update(record);
        //    await _context.SaveChangesAsync();
        //    //here i want one Other Table Update one more tabel OnlChlnPrdX In This cheack challanNo and CommonCd if Is match The update Rtn and RtnReason 
        //    return true;
        //}

        public async Task<bool> SaveReturnOrder(string challanNo, string commonCd, string tpNo, string message)
        {
            if (string.IsNullOrWhiteSpace(challanNo) || string.IsNullOrWhiteSpace(commonCd) || string.IsNullOrWhiteSpace(tpNo))
                return false;

            // 🔒 TRANSACTION (RECOMMENDED)
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // ================= PARTY TABLE =================
                var record = await _context.OnlChlnPtyX
                    .FirstOrDefaultAsync(x =>
                        x.ChallanNo == challanNo &&
                        x.CommonCd == commonCd &&
                        x.TpNos == tpNo);

                if (record == null)
                    return false;

                // Prevent double return
                if (record.Rtn == "Y")
                    return false;

                record.Rtn = "Y";
                record.RtnReason = message;
                //record.RtnDate = DateTime.Now; // ✅ strongly recommended

                _context.OnlChlnPtyX.Update(record);

                // ================= PRODUCT TABLE =================
                var productRecords = await _context.OnlChlnPrdX
                    .Where(x =>
                        x.ChallanNo == challanNo &&
                        x.CommonCd == commonCd)
                    .ToListAsync();

                if (productRecords.Count > 0)
                {
                    foreach (var prd in productRecords)
                    {
                        prd.Rtn = "Y";
                        prd.RtnReason = message;
                        //prd.RtnDate = DateTime.Now;
                    }

                    _context.OnlChlnPrdX.UpdateRange(productRecords);
                }

                // ================= SAVE =================
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw; // let caller handle error
            }
        }

        public async Task<List<ReturnOrderDto>> SelectReturnOrder(string challanNo, string commonCd, string tpNo)
        {
            if (string.IsNullOrWhiteSpace(challanNo) ||
                string.IsNullOrWhiteSpace(commonCd) ||
                string.IsNullOrWhiteSpace(tpNo))
                return new List<ReturnOrderDto>();

            var result = await (
                from pty in _context.OnlChlnPtyX
                join prd in _context.OnlChlnPrdX
                    on new { pty.ChallanNo, pty.CommonCd }
                    equals new { prd.ChallanNo, prd.CommonCd }
                where pty.ChallanNo == challanNo
                   && pty.CommonCd == commonCd
                   && pty.TpNos == tpNo
                select new ReturnOrderDto
                {
                    PartyName = pty.PartyName,
                    TpNo = pty.TpNos,

                    // From Product table
                    InvoiceNo = prd.InvNos,
                    ProductName = prd.ProductName,
                    Bottle = prd.ProdBt ?? 0,
                    Case = prd.ProdCs ?? 0,

                    // Since NettAmt does NOT exist, calculate or set 0
                    InvoiceAmt = 0
                }
            ).ToListAsync();

            return result;
        }

        public async Task SaveMainChallan(List<OnlChlnMnX> challans)
        {
            if (challans == null || challans.Count == 0)
                return;

            foreach (var data in challans)
            {
                if (data.ChallanDt == null || string.IsNullOrWhiteSpace(data.ChallanNo))
                    continue;

                bool exists = await _context.OnlChlnMnX.AnyAsync(x =>
                    x.ChallanDt == data.ChallanDt &&
                    x.ChallanNo == data.ChallanNo
                );

                if (!exists)
                {
                    await _context.OnlChlnMnX.AddAsync(data);
                }
            }

            await _context.SaveChangesAsync();

            await UpdateMainChallanReceiveFlag(
                challans.First().ChallanDt.ToString(), "Y", "OnlChlnMnX");
        }

        public async Task UpdateMainChallanReceiveFlag(string challanNo, string receiveFlag, string tableName)
        {
            if (tableName != "OnlChlnMnX")
            {
                var sql = $@" UPDATE {tableName} SET Receive = @receiveFlag WHERE ChallanNo = @challanNo";

                await _context.Database.ExecuteSqlRawAsync(
                    sql,
                    new SqliteParameter("@receiveFlag", receiveFlag),
                    new SqliteParameter("@challanNo", challanNo)
                );
            }
            else if (tableName == "OnlChlnMnX")
            {
                var sql = $@" UPDATE {tableName} SET Receive = @receiveFlag WHERE ChallanDt = @ChallanDt";

                await _context.Database.ExecuteSqlRawAsync(
                    sql,
                    new SqliteParameter("@receiveFlag", receiveFlag),
                    new SqliteParameter("@ChallanDt", challanNo)
                );
            }

        }

        public async Task SavePartyChallan(List<OnlChlnPtyX> list)
        {
            if (list == null || list.Count == 0)
                return;

            foreach (var data in list)
            {
                if (string.IsNullOrWhiteSpace(data.ChallanNo))
                    continue;

                // 🔥 Clear tracking to avoid EF conflict
                _context.ChangeTracker.Clear();

                // 🔍 Check ALL required columns
                var exists = await _context.OnlChlnPtyX
                    .AsNoTracking()
                    .AnyAsync(x =>
                        x.ChallanNo == data.ChallanNo &&
                        x.InvNos == data.InvNos &&
                        x.CommonCd == data.CommonCd &&
                        x.TpNos == data.TpNos &&
                        x.TotCases == data.TotCases &&
                        x.TotBotls == data.TotBotls
                    );

                // ✅ Insert ONLY if full row does not match
                if (!exists)
                {
                    try
                    {
                        _context.OnlChlnPtyX.Add(data);
                        await _context.SaveChangesAsync(); // will work ONLY ONCE per ChallanNo
                    }
                    catch (DbUpdateException)
                    {
                        // 🔕 Ignore duplicate PK crash safely
                        // Because ChallanNo is primary key
                    }
                }
            }

            await UpdateMainChallanReceiveFlag(
                list.First().ChallanNo, "Y", "OnlChlnPtyX");
        }

        public async Task SaveProductChallan(List<OnlChlnPrdX> list)
        {
            if (list == null || list.Count == 0)
                return;

            foreach (var data in list)
            {
                if (string.IsNullOrWhiteSpace(data.ChallanNo))
                    continue;

                // 🔥 VERY IMPORTANT
                _context.ChangeTracker.Clear();

                var exists = await _context.OnlChlnPrdX
                    .AsNoTracking()
                    .AnyAsync(x =>
                        x.ChallanNo == data.ChallanNo &&
                        x.CommonCd == data.CommonCd &&
                        x.InvNos == data.InvNos &&
                        x.ProdCode == data.ProdCode);

                if (!exists)
                {
                    _context.OnlChlnPrdX.Add(data);
                    await _context.SaveChangesAsync();
                }
            }
        }
        //public async Task<List<OnlChlnPrdX>> GetInvoiceProductDetails(string challanNo, string commonCd)
        //{
        //    return await _context.OnlChlnPrdX
        //        .Where(x => x.ChallanNo == challanNo
        //                 && x.CommonCd == commonCd)
        //        .OrderBy(x => x.InvNos)
        //        .ToListAsync();
        //}

        //public async Task<List<OnlChlnPrdX>> GetInvoiceProductDetails(string challanNo, string commonCd)
        //{
        //    if (string.IsNullOrWhiteSpace(challanNo) || string.IsNullOrWhiteSpace(commonCd))
        //        return new List<OnlChlnPrdX>();

        //    var result = await _context.OnlChlnPrdX
        //        .Where(x => x.ChallanNo == challanNo &&
        //                    x.CommonCd == commonCd)

        //        // 🔥 Group by Invoice + Product
        //        .GroupBy(x => new
        //        {
        //            x.InvNos,
        //            x.ProdCode,
        //            x.ProductName
        //        })

        //        .Select(g => new OnlChlnPrdX
        //        {
        //            ChallanNo = challanNo,
        //            CommonCd = commonCd,

        //            InvNos = g.Key.InvNos,
        //            ProdCode = g.Key.ProdCode,
        //            ProductName = g.Key.ProductName,

        //            // ✅ SUM duplicates inside same invoice
        //            ProdCs = g.Sum(x => x.ProdCs),
        //            ProdBt = g.Sum(x => x.ProdBt)
        //        })

        //        .OrderBy(x => x.InvNos)
        //        .ThenBy(x => x.ProductName)

        //        .ToListAsync();

        //    return result;
        //}
        public async Task<List<OnlChlnPrdX>> GetInvoiceProductDetails(string challanNo, string commonCd)
        {
            if (string.IsNullOrWhiteSpace(challanNo) || string.IsNullOrWhiteSpace(commonCd))
                return new List<OnlChlnPrdX>();

            var result = await _context.OnlChlnPrdX
                .Where(x => x.ChallanNo == challanNo &&
                            x.CommonCd == commonCd)

                .GroupBy(x => new
                {
                    x.InvNos,
                    x.ProdCode,
                    x.ProductName,
                    x.Batch,      // ADD
                    x.Mrp       // ADD
                })

                .Select(g => new OnlChlnPrdX
                {
                    ChallanNo = challanNo,
                    CommonCd = commonCd,

                    InvNos = g.Key.InvNos,
                    ProdCode = g.Key.ProdCode,
                    ProductName = g.Key.ProductName,

                    Batch = g.Key.Batch,        // ADD
                    Mrp = g.Key.Mrp,        // ADD

                    ProdCs = g.Sum(x => x.ProdCs),
                    ProdBt = g.Sum(x => x.ProdBt)
                })

                .OrderBy(x => x.InvNos)
                .ThenBy(x => x.ProductName)

                .ToListAsync();

            return result;
        }
        public async Task<List<int?>> GetSerialNumbersAsync(string challanNo)
        {
            return await _context.OnlChlnPtyX
                .Where(x => x.ChallanNo == challanNo)
                .Select(x => x.ChlnSrNo)
                .ToListAsync();
        }

        public async Task<bool> PendingChallan(DateTime? challanDt, string userId)
        {
            if (challanDt == null)
                return false;

            bool hasPendingChallan = await _context.OnlChlnMnX
                .AnyAsync(x =>
                    x.ChallanDt == challanDt &&
                    x.DlvMan == userId &&
                    x.ChlnStart == null &&
                    x.ChlnEnd == null
                );

            // If pending challan exists → return false
            return hasPendingChallan;
        }
        public async Task SaveBrakagebtl(BreakageReturn Brk)
        {
            if (Brk == null || string.IsNullOrWhiteSpace(Brk.BreakBottle))
                return;

            var record = await _context.OnlChlnPrdX
                .FirstOrDefaultAsync(x =>
                    x.ChallanNo == Brk.ChallanNo &&
                    x.CommonCd == Brk.CommonCd &&
                    x.InvNos.Contains(Brk.Invno) &&
                    x.ProdCode == Brk.ProdCode);

            if (record == null)
                return;

            // 🔥 SAVE INTO BrkgQty COLUMN
            record.BrkgQty = Brk.BreakBottle;

            await _context.SaveChangesAsync();

            return;
        }

        public async Task SaveDocx(CamDto cam, PrtyChln item)
        {
            try
            {

                // 👇 Create folder per CommonCd
                var folderPath = Path.Combine(
                    FileSystem.AppDataDirectory,
                    "Docs",
                    cam.CommonCd);

                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                // 👇 Unique filename
                string fileName = $"{cam.CommonCd}_{Setting.UserBasicDetails.UserID}_{DateOnly.FromDateTime(DateTime.Now):yyyyMMdd}_{cam.InvNo}.jpg";
                string fullPath = Path.Combine(folderPath, fileName);
                item.CapturedImagePath = fullPath;
                item.CameraIcon = "camara_icon2.png";

                // 👇 Save only record
                var doc = new PartyDocsX
                {

                    CommonCd = cam.CommonCd,
                    SMCode = Setting.UserBasicDetails.UserID,
                    DocNm = fileName,
                    DocFile = fullPath,
                    DocNo = cam.InvNo,
                    EntOn = DateTime.UtcNow,
                    EntBy = Setting.UserBasicDetails.UserID,
                    IsSynced = false
                };

                _context.PartyDocsX.Add(doc);
                await _context.SaveChangesAsync();
                SelectTableForTest();
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
            }
        }
        public async Task<List<PartyDocsX>> GetSavedDocsByCommonCdAsync(string commonCd)
        {
            if (string.IsNullOrWhiteSpace(commonCd))
                return new List<PartyDocsX>();

            return await _context.PartyDocsX
                 .AsNoTracking()                 // 🔥 Faster, read-only
                 .Where(x => x.CommonCd == commonCd)
                 .ToListAsync();

        }

        public async Task<List<PartyDocsX>> SelectTableForTest()
        {
            // This will get all rows and all columns (like SELECT * FROM PartyDocsX)
            var tablee = await _context.PartyDocsX.ToListAsync();
            return tablee;
        }

        /////////////////SalesMan
        public async Task SaveBeatDays(List<SMBeatX> list)
        {
            if (list == null || list.Count == 0)
                return;

            // Remove duplicate CommonCd + BeatDate coming from API
            var uniqueList = list
                .Where(x => !string.IsNullOrWhiteSpace(x.CommonCd) && x.BeatDate != null)
                .GroupBy(x => new { x.CommonCd, x.BeatDate })
                .Select(g => g.First())
                .ToList();

            var existingKeys = await _context.SMBeatX
                .AsNoTracking()
                .Select(x => new { x.CommonCd, x.BeatDate })
                .ToListAsync();

            foreach (var data in uniqueList)
            {
                var exists = existingKeys.Any(x =>
                    x.CommonCd == data.CommonCd &&
                    x.BeatDate == data.BeatDate);

                if (!exists)
                {
                    await _context.SMBeatX.AddAsync(data);
                }
            }

            await _context.SaveChangesAsync();
        }
        public async Task SaveOutstanding(List<OutStanding> list)
        {
            if (list == null || list.Count == 0)
                return;

            // Get latest record per CommonCd
            var latestRecords = list
                .GroupBy(x => x.CommonCd)
                .Select(g => g.OrderByDescending(x => x.Vdt).First())
                .ToList();

            var commonCodes = latestRecords.Select(x => x.CommonCd).ToList();

            var existingRecords = await _context.OutstandingsX
                .Where(x => commonCodes.Contains(x.CommonCd))
                .ToListAsync();

            foreach (var item in latestRecords)
            {
                var existing = existingRecords
                    .FirstOrDefault(x => x.CommonCd == item.CommonCd);

                if (existing == null)
                {
                    var newItem = new OutstandingsX
                    {
                        AccountCode = item.AccountCode,
                        SmCode = item.SmCode,
                        SuperCd = item.SuperCd,
                        Principle = item.Principle,
                        CommonCd = item.CommonCd,
                        BalanceAmt = item.BillAmt,
                        Vdt = item.Vdt
                    };

                    await _context.OutstandingsX.AddAsync(newItem);
                }
                else
                {
                    existing.BalanceAmt = item.BillAmt;
                    existing.Vdt = item.Vdt;
                }
            }

            await _context.SaveChangesAsync();
        }
        public async Task SaveProductMaster(List<ProductMasterX> list)
        {
            if (list == null || !list.Any())
                return;

            // Load existing product names
            var existingNames = await _context.ProductMasterX
                .Select(x => x.ProductName)
                .ToListAsync();

            // HashSet for fast lookup
            var nameSet = new HashSet<string>(
                existingNames.Select(x => x.ToLower())
            );

            var newItems = new List<ProductMasterX>();

            foreach (var item in list)
            {
                if (string.IsNullOrWhiteSpace(item.ProductName))
                    continue;

                // Trim after "-"
                var trimmedName = item.ProductName.Split('-')[0].Trim();

                var key = trimmedName.ToLower();

                // If not already present
                if (!nameSet.Contains(key))
                {
                    item.ProductName = trimmedName;
                    newItems.Add(item);

                    // Add to set so duplicates in same batch are skipped
                    nameSet.Add(key);
                }
            }

            if (newItems.Count > 0)
            {
                await _context.ProductMasterX.AddRangeAsync(newItems);
                await _context.SaveChangesAsync();
            }
        }
        public async Task SavePartyLicDt(List<PartyLicencesX> list)
        {
            if (list == null || list.Count == 0)
                return;

            var commonCodes = list.Select(x => x.CommonCd).ToList();

            var existing = await _context.PartyLicencesX
                .Where(x => commonCodes.Contains(x.CommonCd))
                .ToListAsync();

            foreach (var item in list)
            {
                var old = existing.FirstOrDefault(x => x.CommonCd == item.CommonCd);

                if (old == null)
                {
                    await _context.PartyLicencesX.AddAsync(item);
                }
                else
                {
                    old.AccountName = item.AccountName;
                    old.LicenceNo = item.LicenceNo;
                    old.SlsManCd = item.SlsManCd;
                    old.SuperCd = item.SuperCd;
                    old.AccountCode = item.AccountCode;
                }
            }

            await _context.SaveChangesAsync();
        }
        public async Task SavePrinci(List<string> list, string smCode)
        {
            if (list == null || list.Count == 0)
                return;

            var existing = await _context.PartySalesmenX
                .Where(x => list.Contains(x.Principle) && x.SmCode == smCode)
                .Select(x => x.Principle)
                .ToListAsync();

            var newItems = list
                .Where(x => !existing.Contains(x))
                .Select(x => new PartySalesmenX
                {
                    Principle = x,
                    SmCode = smCode
                });

            await _context.PartySalesmenX.AddRangeAsync(newItems);
            await _context.SaveChangesAsync();
        }
        public async Task SavePrinciType(List<CostCenterMasterX> list)
        {
            if (list == null || !list.Any())
                return;

            var groupedData = list
                .GroupBy(x => x.Principle)
                .Select(g => new CostCenterMasterX
                {
                    Principle = g.Key,
                    PTypes = string.Join(",", g.Select(x => x.PTypes).Distinct())
                })
                .ToList();

            var principles = groupedData.Select(x => x.Principle).ToList();

            var existingData = await _context.CostCenterMasterX
                .Where(x => principles.Contains(x.Principle))
                .ToListAsync();

            foreach (var item in groupedData)
            {
                var existing = existingData.FirstOrDefault(x => x.Principle == item.Principle);

                if (existing == null)
                {
                    _context.CostCenterMasterX.Add(item);
                }
                else
                {
                    var existingTypes = existing.PTypes?.Split(',').ToList() ?? new List<string>();

                    existingTypes.AddRange(item.PTypes.Split(','));

                    existing.PTypes = string.Join(",", existingTypes.Distinct());
                }
            }

            await _context.SaveChangesAsync();
        }
        public async Task SaveOutStandingSummary(List<OutStandingSummary> list)
        {
            if (list == null || !list.Any())
                return;

            var existing = await _context.OutStandingSummary
                .Select(x => x.CommonCd)
                .ToListAsync();

            var newData = list
                .Where(x => !string.IsNullOrEmpty(x.CommonCd)) // 👈 skip NULL
                .Where(x => !existing.Contains(x.CommonCd))
                .Select(x => new OutStandingSummary
                {
                    LastPur = x.LastPur,
                    Principle = x.Principle,
                    ProductType = x.ProductType,
                    CommonCd = x.CommonCd,
                    ProductSell = x.ProductSell,
                    BalanceAmt = x.BalanceAmt,
                    SoldCaseasTyp = x.SoldCaseasTyp
                })
                .ToList();

            if (newData.Any())
            {
                await _context.OutStandingSummary.AddRangeAsync(newData);
                await _context.SaveChangesAsync();
            }
        }
        public async Task SavePartyDeTails(List<PartyDetailsX> partyDetails)
        {
            if (partyDetails == null || partyDetails.Count == 0)
                return;

            var existingCodes = await _context.PartyDetailsX
                .Select(x => x.CommonCd)
                .ToListAsync();

            var newRecords = partyDetails
                .Where(x => !string.IsNullOrWhiteSpace(x.CommonCd)
                        && !existingCodes.Contains(x.CommonCd))
                .ToList();

            if (newRecords.Any())
            {
                await _context.PartyDetailsX.AddRangeAsync(newRecords);
                await _context.SaveChangesAsync();
            }
        }
        public async Task<List<TodayBeatParty>> LoadTodayBeats(string UserId, DateOnly BeatDate)
        {
            if (string.IsNullOrEmpty(UserId))
            {
                return new List<TodayBeatParty>();
            }

            var todayBeat = await (
                from sm in _context.SMBeatX
                join o in _context.OutstandingsX
                    on sm.CommonCd equals o.CommonCd
                where sm.BeatDate == BeatDate
                      && sm.SmCode == UserId
                orderby sm.PartyName
                select new TodayBeatParty
                {
                    PartyCd = sm.CommonCd,
                    PartyName = sm.PartyName,
                    Location = sm.Location,        // blank as requested
                    Latitude = sm.PtyLati,
                    Longitude = sm.PtyLongi,
                    Outstanding = o.BalanceAmt
                }
            ).ToListAsync();

            return todayBeat;
        }
        public async Task<List<string>> GetLicenses(string commonCd)
        {
            if (string.IsNullOrWhiteSpace(commonCd))
                return new List<string>();

            // 1️⃣ First check PartyLicencesX
            var licenses = await _context.PartyLicencesX
                .Where(x => x.CommonCd == commonCd && !string.IsNullOrEmpty(x.LicenceNo))
                .Select(x => x.LicenceNo)
                .Distinct()
                .ToListAsync();

            // 2️⃣ If empty then check SMBeatX
            if (licenses == null || licenses.Count == 0)
            {
                licenses = await _context.SMBeatX
                    .Where(x => x.CommonCd == commonCd && !string.IsNullOrEmpty(x.LicenceNo))
                    .Select(x => x.LicenceNo)
                    .Distinct()
                    .ToListAsync();
            }

            return licenses;
        }
        public async Task<List<string>> Princi(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return new List<string>();
            return await _context.PartySalesmenX
                .Where(x => x.SmCode == userId)
                .Select(x => x.Principle)
                .ToListAsync();
        }
        public async Task<List<string>> GetTypes(string prini)
        {
            return await _context.CostCenterMasterX
                .Where(x => x.Principle == prini)
                .Select(x => x.PTypes)
                .Distinct()
                .ToListAsync();
        }
        public async Task<List<ProductMaster>> GetProducts(string type, string Princi)
        {
            if (string.IsNullOrWhiteSpace(type))
                return new List<ProductMaster>();
            return await _context.ProductMasterX
                .Where(x => x.ProductType == type && x.Principle == Princi)
                .Where(x => x.ProductType == type && x.Principle == Princi)
                .Select(x => new ProductMaster
                {
                    ProductCode = x.ProductCode,
                    ProductName = x.ProductName,
                    //Mrp = x.Mrp,
                    //Batch = x.Batch
                })
                .ToListAsync();
        }
        public async Task<List<string>> GetCategory(string productCode, string Princi, string Type)
        { 
            if (string.IsNullOrWhiteSpace(productCode) && string.IsNullOrWhiteSpace(Princi) && string.IsNullOrWhiteSpace(Type))
                return new List<string>();
            return await _context.ProductMasterX
                .Where(x => x.ProductCode == productCode && x.Principle == Princi && x.ProductType == Type)
                .Select(x => x.Category)
                .Distinct()
                .ToListAsync();
        }
        public async Task<PartyDetailsX> GetPartyDetailsByCode(string partyCd)
        {
            return await _context.PartyDetailsX
                .AsNoTracking()
                .Where(x => x.CommonCd == partyCd)
                .FirstOrDefaultAsync();
        }
        public async Task<string> GetSuperCd(string smCode)
        {
            return await _context.SMBeatX
                .AsNoTracking()
                .Where(x => x.SmCode == smCode)
                .Select(x => x.SuperCode)
                .FirstOrDefaultAsync();
        }

        public async Task<List<OutStandingSummary>> GetOutstandingSummary()
        {
            return await _context.OutStandingSummary
                .AsNoTracking()
                .ToListAsync();
        }


    }
}