#if DEBUG
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Access.Core.Localization;
using Access.Core.Tunnel;
using Access.Core.Windscribe;
using Access.ViewModels;

namespace Access.Views;

/// <summary>
/// Debug builds only: `Access.exe --ui-preview <folder> [English|Chinese|Persian [Light|Dark]]` opens the window off-screen with sample data
/// (no tray icon, no stored session, no tunnel) and saves screenshots of every screen, in the light and the
/// dark theme, at 100% and 150% scale. Springs are snapped to rest first, so nothing is caught mid-motion.
/// Also writes fonts.png: Geist at each weight the UI uses, to check they are the real cuts.
/// </summary>
static class UiPreview
{
    public static void Run(string folder, ThemeMode[] themes)
    {
        Directory.CreateDirectory(folder);
        WriteFontCheck(Path.Combine(folder, "fonts.png"));
        foreach (var mode in themes)
        {
            ThemeManager.SetMode(mode);
            Shoot(folder, mode == ThemeMode.Light ? "light" : "dark");
        }
    }

    static void Shoot(string folder, string theme)
    {
        var window = new MainWindow(preview: true)
        {
            WindowStartupLocation = WindowStartupLocation.Manual, Left = -20000, Top = -20000,
            ShowActivated = false, ShowInTaskbar = false,
        };
        window.Show();
        var vm = window.ViewModel;
        var picker = window.PickerControl;
        // Commands re-check CanExecute on input, which an off-screen window never gets: ask for it, or
        // Connect and Switch are caught in the disabled state they had before the sample data arrived.
        void Snap(string name) { CommandManager.InvalidateRequerySuggested(); window.SettleAll(); Save(window, folder, $"{theme}-{name}"); }

        Snap("1-sign-in");

        vm.Username = "demo-user";
        vm.SignedIn = true;
        FillSamples(vm);
        vm.Selected = City(vm, "pl", "Warsaw");
        Snap("2-main");

        // The picker, open on countries, then on Poland's cities.
        picker.OpenRequestedForPreview();
        foreach (var m in new[] { 0.25, 0.6 })
        {
            picker.SnapTo(m, 0);
            Snap($"3-countries-morph{(int)(m * 100)}");
        }
        picker.SnapTo(1, 0);
        Snap("3-countries");
        picker.HoverForPreview(1);
        Snap("3-countries-hover");
        picker.HoverForPreview(0);
        // The other two orders: by ping (turns to the fastest) and Windscribe's own (stays on that row).
        vm.SortMode = ServerSortMode.Ping;
        Snap("3-countries-by-ping");
        vm.SortMode = ServerSortMode.Default;
        Snap("3-countries-windscribe");
        vm.SortMode = ServerSortMode.NameAscending;
        window.Back();
        picker.OpenRequestedForPreview();
        picker.SnapTo(1, 0);
        picker.ConfirmForPreview();
        picker.SnapTo(1, 0.5);
        Snap("4-cities-halfway");
        picker.SnapTo(1, 1);
        Snap("4-cities");
        picker.SnapTo(0, 0);

        // Long names next to the ping column: Windscribe's longest countries and nicknamed cities.
        vm.Selected = City(vm, "us", "Los Angeles – Lake Balboa");
        picker.OpenRequestedForPreview();
        picker.SnapTo(1, 0);
        Snap("9-long-countries");
        picker.ConfirmForPreview();
        picker.SnapTo(1, 1);
        Snap("9-long-cities");
        picker.SnapTo(0, 0);
        Snap("9-long-pill");
        vm.Selected = City(vm, "pl", "Warsaw");

        vm.Status = TunnelStatus.Connected;
        vm.ExitNote = $"Public IP {"203.0.113.42"}  ·  {"Warsaw, PL"}";
        vm.UseSelectedAsActiveForPreview();   // Warsaw: no Switch until another server is picked
        vm.DownRate = "1.2 MB/s"; vm.UpRate = "96 KB/s";
        vm.SessionDown = "84 MB"; vm.SessionUp = "6 MB";
        Snap("5-connected");

        vm.Selected = City(vm, "nl", "Amsterdam");   // offers Switch
        vm.Banner = Loc.F($"Couldn't switch servers: {new LocalizedException($"The tunnel engine didn't take the new server, so Access stayed on {new PlaceName("Poland", "Warsaw")}.")}");
        vm.BannerIsError = true;
        Snap("6-switch-and-notice");
        vm.Banner = "";

        vm.PlanText = Loc.T("Free");
        vm.UsageText = Loc.F($"{"4.21 GB"} of {"10 GB"}");
        vm.UsageDetail = Loc.F($"{"5.79 GB"} left this month");
        vm.UsageFraction = 0.421;
        window.OpenInfoForPreview();
        Snap("7-account");
        window.Back();

        vm.ShowLog = true;
        Snap("8-troubleshoot");

        vm.ShowLog = false;

        // The language changed while the window is open, there and back.
        var language = Loc.Current;
        Loc.SetLanguage(language == AppLanguage.Persian ? AppLanguage.Chinese : AppLanguage.Persian);
        Snap("10-other-language");
        Loc.SetLanguage(language);
        Snap("10-language-back");

        // Just after a theme change: the old look, in a picture that must sit exactly over the card.
        ThemeManager.Toggle();
        window.UpdateLayout();
        CaptureNow(window, Path.Combine(folder, $"{theme}-11-theme-crossfade.png"));
        ThemeManager.Toggle();

        window.Hide();   // closing the first window would end the app
    }

    static DataCenterItem City(MainViewModel vm, string country, string city) =>
        vm.Locations.First(l => l.CountryCode == country).DataCenters.First(d => d.Name == city);

    static void FillSamples(MainViewModel vm)
    {
        var samples = new (string Code, string Name, (string City, int? Ping)[] Cities)[]
        {
            ("ba", "Bosnia and Herzegovina", [("Sarajevo", 61)]),
            ("dk", "Denmark", [("Copenhagen", 38)]),
            ("fi", "Finland", [("Helsinki", 52)]),
            ("fr", "France", [("Paris", 31), ("Marseille", 44)]),
            ("de", "Germany", [("Frankfurt", 24), ("Berlin", 31)]),
            ("it", "Italy", [("Milan", 41), ("Rome", 47)]),
            ("jp", "Japan", [("Tokyo", 212), ("Osaka", 220)]),
            ("nl", "Netherlands", [("Amsterdam", 19), ("Rotterdam", 23)]),
            ("no", "Norway", [("Oslo", 46)]),
            ("pl", "Poland", [("Warsaw", 39), ("Gdansk", 51)]),
            ("se", "Sweden", [("Stockholm", 44)]),
            ("ae", "United Arab Emirates", [("Dubai", 148)]),
            ("ch", "Switzerland", [("Zurich", 29)]),
            ("gb", "United Kingdom", [("London", 18), ("Manchester", null)]),
            ("us", "United States", [("New York", 92), ("Los Angeles – Dogg", 161), ("Los Angeles – Lake Balboa", 166), ("Miami", 401)]),
        };
        var id = 1;
        foreach (var (code, name, cities) in samples)
        {
            var location = new Location(id++, name, code, false,
                cities.Select(c => new DataCenter(id++, c.City, "", false, null, Array.Empty<ProxyHost>())).ToList());
            var item = new LocationItem(location, vm.Locations.Count);
            for (var i = 0; i < cities.Length; i++) item.DataCenters[i].PingMs = cities[i].Ping;
            vm.Locations.Add(item);
        }
        vm.SortMode = ServerSortMode.Ping;
        vm.SortMode = ServerSortMode.NameAscending;
    }

    static MainWindow OnScreen()
    {
        var window = new MainWindow(preview: true);
        if (Environment.GetEnvironmentVariable("ACCESS_OPAQUE") == "1") window.AllowsTransparency = false;   // bench comparison
        window.Show();
        var vm = window.ViewModel;
        vm.Username = "demo-user";
        vm.SignedIn = true;
        FillSamples(vm);
        vm.Selected = City(vm, "pl", "Warsaw");
        vm.PlanText = Loc.T("Free");
        vm.UsageText = Loc.F($"{"4.21 GB"} of {"10 GB"}");
        vm.UsageDetail = Loc.F($"{"5.79 GB"} left this month");
        vm.UsageFraction = 0.421;
        window.SettleAll();
        return window;
    }

    /// <summary>`--ui-demo`: the real window with sample data, to try the motion by hand. Close it to exit.</summary>
    public static void Demo()
    {
        var window = OnScreen();
        window.Closed += (_, _) => Application.Current.Shutdown();
    }

    /// <summary>
    /// `--ui-bench file`: plays every transition on screen and writes, per step, the frame intervals WPF
    /// delivered and the time spent per frame on springs and the layout they drive.
    /// </summary>
    public static async void Bench(string path)
    {
        var window = OnScreen();
        var picker = window.PickerControl;
        var vm = window.ViewModel;
        var frames = new List<double>();
        TimeSpan last = TimeSpan.Zero;
        void OnFrame(object? s, EventArgs e)
        {
            var now = ((RenderingEventArgs)e).RenderingTime;
            if (now == last) return;
            if (last != TimeSpan.Zero) frames.Add((now - last).TotalMilliseconds);
            last = now;
        }
        var report = new System.Text.StringBuilder();
        report.AppendLine($"DesiredFrameRate default: {System.Windows.Media.Animation.Timeline.DesiredFrameRateProperty.GetMetadata(typeof(System.Windows.Media.Animation.Timeline)).DefaultValue}");
        async Task Step(string name, Action act, int ms = 900)
        {
            frames.Clear();
            SpringClock.WorkMs.Clear();
            last = TimeSpan.Zero;
            CompositionTarget.Rendering += OnFrame;
            act();
            await Task.Delay(ms);
            CompositionTarget.Rendering -= OnFrame;
            var f = frames.Count > 0 ? frames : [0];
            var sorted = f.OrderBy(x => x).ToList();
            var work = SpringClock.WorkMs.Count > 0 ? SpringClock.WorkMs : [0];
            var median = sorted[sorted.Count / 2];
            report.AppendLine($"{name,-22} frames {f.Count,4}  median {median,5:0.0} ms  p95 {sorted[(int)(sorted.Count * 0.95)],5:0.0}  max {sorted[^1],5:0.0}  " +
                              $"long(>1.5x) {f.Count(x => x > median * 1.5),3}  work avg {work.Average(),5:0.00} max {work.Max(),5:0.00} ms");
        }
        await Task.Delay(800);
        // Mid-open capture: neighbours blurring in as the card grows.
        picker.OpenRequestedForPreview();
        await Task.Delay(70);
        CaptureNow(window, Path.ChangeExtension(path, ".open-mid.png"));
        await Task.Delay(900);
        window.Back();
        await Task.Delay(900);
        await Step("open picker", picker.OpenRequestedForPreview);
        await Step("spin +4", () => picker.SpinForPreview(4), 600);
        await Step("spin -7", () => picker.SpinForPreview(-7), 700);
        await Step("spin +3", () => picker.SpinForPreview(3), 600);
        // Mid-spin captures, with the pointer resting over a row as it does during a wheel scroll: the rows
        // sliding along the arc past the still ticks, and the bold row arriving, which screenshots at rest never show.
        picker.PointAtForPreview(1);
        await Task.Delay(300);
        picker.SpinForPreview(-6);
        for (var frame = 0; frame < 8; frame++)
        {
            await Task.Delay(30);
            CaptureNow(window, Path.ChangeExtension(path, $".spin-mid{frame}.png"));
        }
        await Task.Delay(800);
        CaptureNow(window, Path.ChangeExtension(path, ".spin-rest.png"));
        picker.PointAtForPreview(null);
        await Step("to cities", picker.ConfirmForPreview);
        await Step("back to countries", window.Back);
        await Step("close picker", window.Back);
        await Step("open account", window.OpenInfoForPreview);
        await Step("close account", window.Back);
        await Step("open troubleshoot", () => vm.ShowLog = true);
        await Step("close troubleshoot", () => vm.ShowLog = false);
        await Step("connect (status)", () => { vm.Status = TunnelStatus.Connected; vm.ExitNote = $"Public IP {"203.0.113.42"}  ·  {"Warsaw, PL"}"; });
        await Step("notice", () => vm.Banner = "Diagnostics copied to the clipboard.");
        // Mid-crossfade capture: the old theme's snapshot must sit exactly over the card.
        ThemeManager.Toggle();
        await Task.Delay(90);
        CaptureNow(window, Path.ChangeExtension(path, ".theme-mid.png"));
        await Task.Delay(900);
        ThemeManager.Toggle();
        await Task.Delay(900);
        await Step("theme toggle", ThemeManager.Toggle);
        await Step("theme toggle back", ThemeManager.Toggle);
        File.WriteAllText(path, report.ToString());
        Application.Current.Shutdown();
    }

    static void CaptureNow(Window window, string file)
    {
        var root = (FrameworkElement)window.Content;
        var bounds = new Rect(0, 0, root.ActualWidth, root.ActualHeight);
        var visual = new DrawingVisual();
        using (var dc = visual.RenderOpen())
        {
            dc.DrawRectangle(Brushes.Magenta, null, bounds);
            dc.DrawRectangle(new VisualBrush(root) { Stretch = Stretch.None, AlignmentX = AlignmentX.Left, AlignmentY = AlignmentY.Top,
                ViewboxUnits = BrushMappingMode.Absolute, Viewbox = bounds, ViewportUnits = BrushMappingMode.Absolute, Viewport = bounds }, null, bounds);
        }
        Write(visual, (int)bounds.Width, (int)bounds.Height, 1, file);
    }

    static void Save(Window window, string folder, string name)
    {
        // Let bindings, layout and storyboard fades settle first.
        var until = DateTime.UtcNow.AddMilliseconds(900);
        while (DateTime.UtcNow < until)
            window.Dispatcher.Invoke(() => { }, DispatcherPriority.ContextIdle);

        var root = (FrameworkElement)window.Content;
        var bounds = new Rect(0, 0, root.ActualWidth, root.ActualHeight);
        var content = new VisualBrush(root)
        {
            Stretch = Stretch.None, AlignmentX = AlignmentX.Left, AlignmentY = AlignmentY.Top,
            ViewboxUnits = BrushMappingMode.Absolute, Viewbox = bounds,
            ViewportUnits = BrushMappingMode.Absolute, Viewport = bounds,
        };
        // A desktop-ish backdrop, so the shadow and the hairline show.
        var backdrop = new SolidColorBrush(ThemeManager.IsDark ? Color.FromRgb(0x2A, 0x2D, 0x33) : Color.FromRgb(0xEC, 0xEC, 0xEC));
        foreach (var scale in new[] { 1.0, 1.5 })
        {
            var visual = new DrawingVisual();
            using (var dc = visual.RenderOpen())
            {
                dc.DrawRectangle(backdrop, null, bounds);
                dc.DrawRectangle(content, null, bounds);
            }
            Write(visual, (int)(bounds.Width * scale), (int)(bounds.Height * scale), scale, Path.Combine(folder, $"{name}{(scale == 1 ? "" : "@1.5x")}.png"));
        }
    }

    /// <summary>Geist Regular, Medium and SemiBold side by side, and what WPF would synthesise, to spot fake weights.</summary>
    static void WriteFontCheck(string path)
    {
        var family = (FontFamily)Application.Current.FindResource("Sans");
        var visual = new DrawingVisual();
        using (var dc = visual.RenderOpen())
        {
            dc.DrawRectangle(Brushes.White, null, new Rect(0, 0, 520, 230));
            var y = 14.0;
            foreach (var w in new[] { FontWeights.Normal, FontWeights.Medium, FontWeights.SemiBold, FontWeights.Bold })
            {
                var face = new Typeface(family, FontStyles.Normal, w, FontStretches.Normal);
                var real = face.TryGetGlyphTypeface(out var glyphs) ? $"{glyphs.FamilyNames.Values.FirstOrDefault()} {glyphs.FaceNames.Values.FirstOrDefault()} ({glyphs.Weight})" : "no glyph typeface";
                var ft = new FormattedText($"{w}: Netherlands 42 ms  —  {real}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, face, 15, Brushes.Black, 1);
                dc.DrawText(ft, new Point(14, y));
                y += 50;
            }
        }
        Write(visual, 520, 230, 1, path);
    }

    static void Write(Visual visual, int width, int height, double scale, string path)
    {
        var bitmap = new RenderTargetBitmap(width, height, 96 * scale, 96 * scale, PixelFormats.Pbgra32);
        bitmap.Render(visual);
        var png = new PngBitmapEncoder();
        png.Frames.Add(BitmapFrame.Create(bitmap));
        using var file = File.Create(path);
        png.Save(file);
    }
}
#endif
