using System.Windows;
using System.Windows.Controls;

namespace DynamicBay.Tests;

public class MenuStyleTests
{
    [Theory]
    [InlineData(false, Visibility.Collapsed)] // no symbol: the text starts at the left edge
    [InlineData(true, Visibility.Visible)]
    public void Island_menu_items_keep_a_symbol_column_only_with_a_symbol(bool withIcon, Visibility slot)
    {
        Exception? error = null;
        var t = new Thread(() =>
        {
            try
            {
                var theme = (ResourceDictionary)Application.LoadComponent(new Uri("/DynamicBay;component/Themes/Theme.xaml", UriKind.Relative));
                var item = new MenuItem { Header = "Im Ordner zeigen", Style = (Style)theme["Island.MenuItem"] };
                if (withIcon) item.Icon = new FrameworkElement();
                item.ApplyTemplate();
                var icon = (FrameworkElement)item.Template.FindName("IconSlot", item);
                Assert.Equal(slot, icon.Visibility);
            }
            catch (Exception ex) { error = ex; }
        });
        t.SetApartmentState(ApartmentState.STA);
        t.Start();
        t.Join();
        if (error is not null) throw error;
    }
}
