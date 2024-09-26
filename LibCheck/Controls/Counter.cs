using System.Windows;
using System.Windows.Controls;

namespace LibCheck.Controls
{
    public class Counter : Control
    {
        public static readonly DependencyProperty DigitsProperty = DependencyProperty.Register(
            "Digits",
            typeof(int),
            typeof(Counter),
            new PropertyMetadata(6));
        public int Digits
        {
            get => (int)GetValue(DigitsProperty);
            set => SetValue(DigitsProperty, Digits);
        }

        public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
            "Value",
            typeof(int),
            typeof(Counter),
            new PropertyMetadata(0));
        public int Value
        {
            get => (int)GetValue(ValueProperty);
            set => SetValue(ValueProperty, value);
        }

        static Counter()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(Counter), new FrameworkPropertyMetadata(typeof(Counter)));
        }
    }
}