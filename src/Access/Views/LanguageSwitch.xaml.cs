using System.Windows;
using System.Windows.Controls;
using Access.Core.Localization;
using Access.ViewModels;

namespace Access.Views;

public partial class LanguageSwitch : UserControl
{
    bool _syncing, _showSystem = true;

    /// <summary>Offer "System" too. Without it, the language Windows' setting led to is shown as picked.</summary>
    public bool ShowSystem
    {
        get => _showSystem;
        set { _showSystem = value; SystemItem.Visibility = value ? Visibility.Visible : Visibility.Collapsed; Sync(); }
    }

    public LanguageSwitch()
    {
        InitializeComponent();
        IsVisibleChanged += (_, _) => Sync();   // the other switch may have changed it
        Loc.Changed += Sync;
        Sync();
    }

    void Sync()
    {
        _syncing = true;
        ((ShowSystem ? Loc.Setting : Loc.Current) switch
        {
            AppLanguage.English => EnglishItem,
            AppLanguage.Chinese => ChineseItem,
            AppLanguage.Persian => PersianItem,
            _ => SystemItem,
        }).IsChecked = true;
        _syncing = false;
    }

    void Language_Checked(object sender, RoutedEventArgs e)
    {
        if (_syncing) return;
        var language = sender == EnglishItem ? AppLanguage.English : sender == ChineseItem ? AppLanguage.Chinese
            : sender == PersianItem ? AppLanguage.Persian : AppLanguage.System;
        MainViewModel.SaveSetting("language", (int)language);
        Loc.SetLanguage(language);
    }
}
