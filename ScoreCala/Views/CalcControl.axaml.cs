using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using ScoreCala.ViewModels;

namespace ScoreCala.Views;

public partial class CalcControl : UserControl
{
    public CalcControl()
    {
        InitializeComponent();

        DataContext = new CalcViewModel();
    }
}