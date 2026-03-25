using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using demobar.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace demobar;

public partial class TovarWin : Window
{
    public TovarWin()
    {
        InitializeComponent();
        GetInfo();
    }

    public void GetInfo()
    {
        BarashihinaContext context = new BarashihinaContext();

        TovarList.ItemsSource = context.Tovars.Include(x=>x.TovarCategoryNavigation).ToList();
    }

    private void TovarList_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        
    }
}