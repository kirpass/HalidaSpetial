using System;
using System.Globalization;
using System.Windows.Data;

namespace SmakLivery
{
    public class ActivityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Activity activity)
            {
                return $"{activity.Type} - {activity.Calories} ккал ({activity.Date:dd.MM.yyyy})";
            }
            return value?.ToString() ?? "";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }
}