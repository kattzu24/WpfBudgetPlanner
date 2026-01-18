using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace WpfBudgetPlanner.Converters
{
    public class BalanceToColorConverter : IValueConverter
    {
        public object Convert(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture)
        {
            if (value is decimal balance)
            {
                if (balance > 0)
                    return Brushes.Green;

                if (balance < 0)
                    return Brushes.Red;
            }

            return Brushes.Black;
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture)
        {
            return Binding.DoNothing;
        }
    }
}
