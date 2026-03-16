using SalesSmartApp.Models;
using SalesSmartApp.Services;
using SalesSmartApp.SqlLiteDB.SQLiteService.Servics;
using SalesSmartApp.ViewModels;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Input;

namespace SalesSmartApp.Pages.Sales;

public class SalesMainViewModel : BaseViewModel
{
    
    private readonly ILiteServices _auth;
    private readonly IAuthService _Online;
    private readonly DataTransferPageToPage _data;
    public ObservableCollection<TodayBeatParty> TodayBeatList { get; } = new();

    // ================= Commands =================
    public ICommand SalesOrderCommand { get; }
    public ICommand ChequeEntryCommand { get; }

    public ICommand AllChequeEntryCommand { get; }
    public ICommand AllOrderEntryCommand { get; }

    public SalesMainViewModel(ILiteServices auth, IAuthService Online, DataTransferPageToPage data)
    {
        _auth = auth;
        _Online = Online;
        _data = data;

        // 🔹 Swipe → Sales Order → Direct Navigation
        SalesOrderCommand = new Command<TodayBeatParty>(async party =>
        {
            if (party == null)
                return;

            // 🔥 Directly navigate and pass CommonCd
            await Shell.Current.GoToAsync(
                  nameof(SalesOrder),
                  new Dictionary<string, object>
                  {
                      { "PartyCd", party.PartyCd },
                      { "PartyName", party.PartyName },
                      { "Location", party.Location },
                      { "Outstanding", party.Outstanding }
                  });
        });

        // 🔹 Swipe → Cheque Entry
        ChequeEntryCommand = new Command<TodayBeatParty>(async party =>
        {
            await Shell.Current.DisplayAlert(
                "Cheque Entry",
                $"Cheque Entry for {party.PartyName}",
                "OK");
        });
        DownloadData();

        LoadTodayBeat();
        
    }
    private async Task LoadTodayBeat()
    {
        var userId = Setting.UserBasicDetails.UserID;
        //var beatDate = DateOnly.FromDateTime(DateTime.Today);
        DateTime today = new DateTime(2025, 9, 26);
        DateOnly beatDate = DateOnly.FromDateTime(today);

        if (string.IsNullOrWhiteSpace(userId))
            return;

        var beats = await _auth.LoadTodayBeats(userId, beatDate);

        TodayBeatList.Clear();

        foreach (var item in beats)
        {
            TodayBeatList.Add(item);
        }
    }

    private async Task DownloadData()
    {
        //DateTime today = DateTime.Today; 
                                         //2025-09-26
        DateTime today = new DateTime(2025, 9, 26);
        //2025-09-26

        string userId = Setting.UserBasicDetails.UserID;

        DateOnly beatDate = DateOnly.FromDateTime(today);

        var challanJson = await _Online.DownloadSMBeatDay(userId, beatDate);

        ///Outstaning Call
      // var OutStanding  = await _Online.DownloadSMBeatDay(userId, beatDate);
    }

}

// ================= Model =================
//public class TodayBeatParty
//{
//    public string PartyCd { get; set; }
//    public string PartyName { get; set; }
//    public string Location { get; set; }
//    public string Latitude { get; set; }
//    public string Longitude { get; set; }
//    public decimal? Outstanding { get; set; }
//}
