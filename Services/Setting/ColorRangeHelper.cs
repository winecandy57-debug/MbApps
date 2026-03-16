using Microsoft.Maui.Graphics;

namespace SalesSmartApp.Helpers;

public static class ColorRangeHelper
{
    public static ColorRangeResult GetColors(DateTime? lastPurchaseDate)
    {
        var result = new ColorRangeResult
        {
            TextColor = Colors.Black
        };

        if (lastPurchaseDate == null)
        {
            result.BackgroundColor = Colors.DarkGray;
            return result;
        }

        TimeSpan days = DateTime.Today - lastPurchaseDate.Value;

        if (days.Days <= 31)
            result.BackgroundColor = Colors.LightGreen;

        else if (days.Days <= 60)
            result.BackgroundColor = Colors.LightBlue;

        else if (days.Days <= 91)
            result.BackgroundColor = Colors.Orange;

        else if (days.Days <= 121)
            result.BackgroundColor = Colors.Purple;

        else if (days.Days <= 152)
            result.BackgroundColor = Colors.Brown;

        else
            result.BackgroundColor = Colors.Tomato;

        return result;
    }
}