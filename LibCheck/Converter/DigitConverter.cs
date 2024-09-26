using System;
using System.Globalization;
using System.Windows.Data;

namespace LibCheck.Converter
{
    [ValueConversion(typeof(int), typeof(char))]
    public class DigitConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int i && parameter is string p && int.TryParse(p, out int n))
            {
                string s = i.ToString();
                int k = s.Length - n - 1;
                if (k >= 0)
                {
                    return s[k];
                }
            }

            return '0';
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
