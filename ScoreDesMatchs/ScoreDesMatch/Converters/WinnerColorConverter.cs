using System;
using System.Globalization;
using Microsoft.Maui;
using Microsoft.Maui.Graphics;

namespace ScoreDesMatchs.Converters
{
    public class WinnerColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // Les deux scores doivent être disponibles et convertibles en int
            if (value is int teamScore && parameter is string paramString && int.TryParse(paramString, out int opponentScore))
            {
                if (teamScore > opponentScore)
                {
                    return Colors.Green; // Gagnant
                }
                else if (teamScore < opponentScore)
                {
                    return Colors.Red; // Perdant
                }
                else
                {
                    return Colors.Gray; // Nul
                }
            }

            return Colors.Black; // Par défaut
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}