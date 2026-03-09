using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Controls;

namespace Saper
{
    internal class Field : Button
    {
        public int Value { get; set; }

        public void UncoverValue()
        {
            IsEnabled = false;
            if (Value == 0) { }
            else if (Value == 9)
                Content = "💣";
            else
                Content = Value;
        }
    }
}
