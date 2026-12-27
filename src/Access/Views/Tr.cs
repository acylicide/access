using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Markup;
using Access.Core.Localization;

namespace Access.Views;

/// <summary>
/// <c>{v:Tr 'Sign in'}</c>: the text in the current language, kept up to date when the language changes. The English
/// text is the key; its translations are in Access.Core/Localization/Translations.cs.
/// </summary>
[MarkupExtensionReturnType(typeof(object))]
public sealed class Tr : MarkupExtension, IValueConverter
{
    sealed class Source : INotifyPropertyChanged
    {
        public static readonly Source Instance = new();
        public AppLanguage Language => Loc.Current;
        public event PropertyChangedEventHandler? PropertyChanged;
        Source() => Loc.Changed += () => PropertyChanged?.Invoke(this, new(nameof(Language)));
    }

    static readonly Tr Converter = new();

    [ConstructorArgument("text")]
    public string Text { get; set; } = "";

    public Tr() { }
    public Tr(string text) => Text = text;

    static Binding For(string text) => new(nameof(Source.Language))
    {
        Source = Source.Instance, Converter = Converter, ConverterParameter = text, Mode = BindingMode.OneWay,
    };

    public override object ProvideValue(IServiceProvider services) => For(Text).ProvideValue(services);

    /// <summary>The same from code.</summary>
    public static void Bind(FrameworkElement element, DependencyProperty property, string text) => element.SetBinding(property, For(text));

    public object Convert(object? v, Type t, object? p, CultureInfo c) => Loc.T((string)p!);
    public object ConvertBack(object? v, Type t, object? p, CultureInfo c) => Binding.DoNothing;
}

/// <summary>Message boxes that read right to left when the language does.</summary>
static class Dialog
{
    public static MessageBoxResult Show(Window? owner, string text, string caption, MessageBoxButton buttons, MessageBoxImage icon,
        MessageBoxResult defaultResult = MessageBoxResult.None)
    {
        var options = Loc.IsRightToLeft ? MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign : MessageBoxOptions.None;
        return owner != null
            ? MessageBox.Show(owner, text, caption, buttons, icon, defaultResult, options)
            : MessageBox.Show(text, caption, buttons, icon, defaultResult, options);
    }
}
