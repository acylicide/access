namespace Access.Core.Localization;

/// <summary>
/// English text → Simplified Chinese and Persian. {0}, {1}… are filled in by <see cref="Loc.F"/>.
/// LocalizationTests checks that every text the app uses is here with the same placeholders.
/// </summary>
public static class Translations
{
    public static IReadOnlyDictionary<string, (string Chinese, string Persian)> Table { get; } = new Dictionary<string, (string, string)>
    {
        // ---------- status ----------
        ["Protected"] = ("已受保护", "محافظت‌شده"),
        ["Connecting…"] = ("正在连接…", "در حال اتصال…"),
        ["Reconnecting…"] = ("正在重新连接…", "در حال اتصال دوباره…"),
        ["Not Protected"] = ("未受保护", "بدون محافظت"),
        ["Disconnecting…"] = ("正在断开…", "در حال قطع اتصال…"),
        ["Switching…"] = ("正在切换…", "در حال تغییر سرور…"),
        ["Couldn't Connect"] = ("无法连接", "اتصال برقرار نشد"),
        ["Not Connected"] = ("未连接", "متصل نیست"),
        ["Connect"] = ("连接", "اتصال"),
        ["Disconnect"] = ("断开连接", "قطع اتصال"),
        ["Switch"] = ("切换", "تغییر"),
        ["Pick a server and connect to send every app on this PC through Windscribe."] =
            ("选择服务器并连接，让这台电脑上的所有应用都通过 Windscribe 上网。", "یک سرور انتخاب کنید و وصل شوید تا همهٔ برنامه‌های این رایانه از Windscribe عبور کنند."),
        ["The reason is shown below. Troubleshoot has the full log."] =
            ("原因见提示。完整日志在“故障排查”中。", "علت در پیام آمده است. گزارش کامل در «عیب‌یابی» است."),
        ["Checking your public IP…"] = ("正在检查公网 IP…", "در حال بررسی IP عمومی…"),
        ["Public IP: couldn't check"] = ("公网 IP：无法检查", "IP عمومی: بررسی نشد"),
        ["Public IP {0}  ·  {1}"] = ("公网 IP {0}  ·  {1}", "IP عمومی {0}  ·  {1}"),
        ["Move the tunnel to {0}. It stays up while it switches, so nothing goes out unprotected."] =
            ("将隧道切换到 {0}。切换期间隧道保持连接，不会有流量在无保护的情况下发出。", "انتقال تونل به {0}. تونل هنگام تغییر برقرار می‌ماند و چیزی بدون محافظت ارسال نمی‌شود."),

        // ---------- tunnel ----------
        ["Connecting to {0}…"] = ("正在连接 {0}…", "در حال اتصال به {0}…"),
        ["Connected: {0}"] = ("已连接：{0}", "متصل به {0}"),
        ["Switching to {0}… Your traffic stays on {1} until it answers."] =
            ("正在切换到 {0}… 在它响应之前，流量仍走 {1}。", "در حال تغییر به {0}… تا وقتی پاسخ دهد، ترافیک شما روی {1} می‌ماند."),
        ["Switched to {0}. The tunnel stayed up throughout."] =
            ("已切换到 {0}。隧道全程保持连接。", "سرور به {0} تغییر کرد. تونل در تمام مدت برقرار بود."),
        ["Disconnected. Normal internet restored."] = ("已断开。已恢复正常网络。", "اتصال قطع شد. اینترنت عادی برگشت."),
        ["Reattached to the running tunnel."] = ("已重新接管正在运行的隧道。", "دوباره به تونلِ در حال اجرا وصل شد."),
        ["Reattached to a tunnel started by an older Access. Disconnect and connect once before changing servers."] =
            ("已接管由旧版 Access 启动的隧道。更换服务器前，请先断开并重新连接一次。", "به تونلی وصل شد که نسخهٔ قدیمی Access ساخته بود. پیش از تغییر سرور، یک بار قطع و دوباره وصل شوید."),
        ["Connection restored."] = ("连接已恢复。", "اتصال دوباره برقرار شد."),
        ["Windscribe server not responding — internet blocked until it recovers (kill switch)."] =
            ("Windscribe 服务器无响应 — 恢复之前网络已被阻断（断网保护）。", "سرور Windscribe پاسخ نمی‌دهد — تا برگشتن آن، اینترنت مسدود است (کلید قطع اضطراری)."),
        ["NOT PROTECTED: the tunnel engine stopped and traffic is using your real connection. Restarting…"] =
            ("未受保护：隧道引擎已停止，流量正在使用您的真实连接。正在重启…", "بدون محافظت: موتور تونل متوقف شد و ترافیک از اتصال واقعی شما می‌رود. در حال راه‌اندازی دوباره…"),
        ["Tunnel engine restarted. Internet is blocked until the Windscribe server answers."] =
            ("隧道引擎已重启。在 Windscribe 服务器响应之前，网络已被阻断。", "موتور تونل دوباره راه‌اندازی شد. تا پاسخ سرور Windscribe، اینترنت مسدود است."),
        ["The server engine stopped. Internet is blocked until it restarts (kill switch)."] =
            ("服务器引擎已停止。重启之前网络已被阻断（断网保护）。", "موتور سرور متوقف شد. تا راه‌اندازی دوبارهٔ آن، اینترنت مسدود است (کلید قطع اضطراری)."),
        ["Engine restarted, but the Windscribe server isn't answering yet — internet blocked until it does."] =
            ("引擎已重启，但 Windscribe 服务器尚未响应 — 响应之前网络已被阻断。", "موتور دوباره راه‌اندازی شد، ولی سرور Windscribe هنوز پاسخ نمی‌دهد — تا آن زمان اینترنت مسدود است."),

        // ---------- errors ----------
        ["Connect failed: {0}"] = ("连接失败：{0}", "اتصال ناموفق بود: {0}"),
        ["Couldn't switch servers: {0}"] = ("无法切换服务器：{0}", "تغییر سرور ممکن نشد: {0}"),
        ["Couldn't reach Windscribe: {0}"] = ("无法访问 Windscribe：{0}", "دسترسی به Windscribe ممکن نشد: {0}"),
        ["Couldn't copy to the clipboard: {0}"] = ("无法复制到剪贴板：{0}", "کپی در کلیپ‌بورد ممکن نشد: {0}"),
        ["Can't reach the Windscribe API (all domains failed): {0}"] =
            ("无法访问 Windscribe API（所有域名均失败）：{0}", "دسترسی به API ویندسکرایب ممکن نیست (هیچ دامنه‌ای پاسخ نداد): {0}"),
        ["The Windscribe desktop app is running. Quit it first (its firewall would block this tunnel)."] =
            ("Windscribe 桌面应用正在运行。请先退出它（它的防火墙会阻止此隧道）。", "برنامهٔ دسکتاپ Windscribe در حال اجراست. اول آن را ببندید (فایروال آن جلوی این تونل را می‌گیرد)."),
        ["The Windscribe server didn't let traffic through (wrong proxy credentials, or server down). {0}"] =
            ("Windscribe 服务器未放行流量（代理凭据错误或服务器故障）。{0}", "سرور Windscribe ترافیک را عبور نداد (مشخصات پروکسی اشتباه است یا سرور از کار افتاده). {0}"),
        ["The tunnel started, but traffic didn't get through it to the Windscribe server. {0}"] =
            ("隧道已启动，但流量未能通过它到达 Windscribe 服务器。{0}", "تونل شروع شد، ولی ترافیک از آن به سرور Windscribe نرسید. {0}"),
        ["This tunnel was started by an older version of Access, which can't change servers while connected. Disconnect and connect once; after that, switching keeps the tunnel up."] =
            ("此隧道由旧版 Access 启动，连接时无法更换服务器。请断开并重新连接一次；之后切换时隧道会保持连接。", "این تونل را نسخهٔ قدیمی Access ساخته که هنگام اتصال نمی‌تواند سرور را عوض کند. یک بار قطع و دوباره وصل شوید؛ بعد از آن، تغییر سرور تونل را قطع نمی‌کند."),
        ["The tunnel engine is restarting. Try again in a moment."] = ("隧道引擎正在重启。请稍后再试。", "موتور تونل در حال راه‌اندازی دوباره است. کمی بعد دوباره امتحان کنید."),
        ["{0} didn't let traffic through, so Access stayed on {1}. {2}"] =
            ("{0} 未放行流量，因此 Access 仍使用 {1}。{2}", "{0} ترافیک را عبور نداد، پس Access روی {1} ماند. {2}"),
        ["The tunnel engine didn't take the new server, so Access stayed on {0}."] =
            ("隧道引擎未接受新服务器，因此 Access 仍使用 {0}。", "موتور تونل سرور جدید را نپذیرفت، پس Access روی {0} ماند."),
        ["Could not look up any server for {0}."] = ("无法解析 {0} 的任何服务器。", "نشانی هیچ سروری برای {0} پیدا نشد."),
        ["Something went wrong:\n\n{0}\n\nDetails were saved to {1}. Open Troubleshoot → Copy diagnostics to share them."] =
            ("出现问题：\n\n{0}\n\n详细信息已保存到 {1}。可打开“故障排查”→“复制诊断信息”进行分享。", "مشکلی پیش آمد:\n\n{0}\n\nجزئیات در {1} ذخیره شد. برای فرستادن آن‌ها، «عیب‌یابی» و سپس «کپی اطلاعات عیب‌یابی» را بزنید."),

        // ---------- sign in ----------
        ["Sign in"] = ("登录", "ورود"),
        ["Signing in…"] = ("正在登录…", "در حال ورود…"),
        ["Use your Windscribe account."] = ("使用您的 Windscribe 账户。", "با حساب Windscribe خود وارد شوید."),
        ["Username"] = ("用户名", "نام کاربری"),
        ["Password"] = ("密码", "گذرواژه"),
        ["Cancel"] = ("取消", "لغو"),
        ["Your password goes only to Windscribe."] = ("您的密码只会发送给 Windscribe。", "گذرواژهٔ شما فقط به Windscribe فرستاده می‌شود."),
        ["Open the log folder (%APPDATA%\\Access)"] = ("打开日志文件夹 (%APPDATA%\\Access)", "باز کردن پوشهٔ گزارش‌ها (%APPDATA%\\Access)"),
        ["Slide the puzzle piece into place"] = ("拖动拼图块到正确位置", "تکهٔ پازل را سر جایش بکشید"),
        ["drag →"] = ("拖动 →", "بکشید →"),
        ["Enter your Windscribe username and password."] = ("请输入 Windscribe 用户名和密码。", "نام کاربری و گذرواژهٔ Windscribe را وارد کنید."),
        ["Your session expired. Please sign in again."] = ("登录已过期，请重新登录。", "نشست شما منقضی شده است. دوباره وارد شوید."),
        ["{0} — try again."] = ("{0} — 请重试。", "{0} — دوباره امتحان کنید."),

        // ---------- main screen ----------
        ["Troubleshoot"] = ("故障排查", "عیب‌یابی"),
        ["Reset network: stops the tunnel and flushes the DNS cache"] = ("重置网络：停止隧道并清除 DNS 缓存", "بازنشانی شبکه: تونل را متوقف و حافظهٔ DNS را پاک می‌کند"),
        ["Reset network"] = ("重置网络", "بازنشانی شبکه"),
        ["Resetting…"] = ("正在重置…", "در حال بازنشانی…"),
        ["Light theme"] = ("浅色主题", "پوستهٔ روشن"),
        ["Dark theme"] = ("深色主题", "پوستهٔ تیره"),
        ["Sign out"] = ("退出登录", "خروج از حساب"),
        ["Account"] = ("账户", "حساب"),
        ["Minimize"] = ("最小化", "کوچک کردن"),
        ["Close"] = ("关闭", "بستن"),
        ["Close to the tray"] = ("关闭到通知区域", "بستن و ماندن در ناحیهٔ اعلان"),
        ["Dismiss"] = ("关闭提示", "بستن پیام"),
        ["Show details"] = ("查看详情", "نمایش جزئیات"),
        ["Back"] = ("返回", "بازگشت"),

        // ---------- servers ----------
        ["Servers"] = ("服务器", "سرورها"),
        ["Choose a server"] = ("选择服务器", "یک سرور انتخاب کنید"),
        ["Loading servers…"] = ("正在加载服务器…", "در حال بارگیری سرورها…"),
        ["No servers yet"] = ("暂无服务器", "هنوز سروری نیست"),
        ["Measure ping again"] = ("重新测量延迟", "اندازه‌گیری دوبارهٔ پینگ"),
        ["A–Z"] = ("名称", "الفبا"),
        ["Ping"] = ("延迟", "پینگ"),
        ["Windscribe"] = ("Windscribe", "Windscribe"),
        ["Order of the list: A–Z, lowest ping first, or Windscribe’s own order (by region). Click for the next one."] =
            ("列表顺序：按名称、延迟最低优先，或 Windscribe 自己的顺序（按地区）。点击切换到下一种。", "ترتیب فهرست: الفبایی، کمترین پینگ، یا ترتیب خود Windscribe (بر اساس منطقه). برای ترتیب بعدی کلیک کنید."),

        // ---------- account ----------
        ["Signed in"] = ("已登录", "وارد شده‌اید"),
        ["Free"] = ("免费版", "رایگان"),
        ["Pro"] = ("Pro", "Pro"),
        ["Pro · unlimited"] = ("Pro · 不限流量", "Pro · نامحدود"),
        ["Data used this month"] = ("本月已用流量", "مصرف این ماه"),
        ["{0} used"] = ("已用 {0}", "{0} مصرف شده"),
        ["{0} of {1}"] = ("{0} / {1}", "{0} از {1}"),
        ["{0} left this month"] = ("本月剩余 {0}", "{0} تا پایان ماه"),
        ["No monthly limit"] = ("无每月限额", "بدون سقف ماهانه"),
        ["This session"] = ("本次会话", "این نشست"),
        ["Appearance"] = ("外观", "ظاهر"),
        ["System"] = ("系统", "سیستم"),
        ["Light"] = ("浅色", "روشن"),
        ["Dark"] = ("深色", "تیره"),
        ["Language"] = ("语言", "زبان"),

        // ---------- troubleshoot ----------
        ["Refresh"] = ("刷新", "تازه‌سازی"),
        ["Activity"] = ("活动", "فعالیت"),
        ["Engine log"] = ("引擎日志", "گزارش موتور"),
        ["Diagnostics"] = ("诊断", "اطلاعات عیب‌یابی"),
        ["Open log folder"] = ("打开日志文件夹", "پوشهٔ گزارش‌ها"),
        ["Copy diagnostics"] = ("复制诊断信息", "کپی اطلاعات عیب‌یابی"),
        ["Opens %APPDATA%\\Access (access.log, and run\\sing-box.log for the engine)."] =
            ("打开 %APPDATA%\\Access（access.log，引擎日志为 run\\sing-box.log）。", "پوشهٔ %APPDATA%\\Access را باز می‌کند (access.log و برای موتور run\\sing-box.log)."),
        ["Copies a report for bug reports. Passwords, session tokens and proxy credentials are removed."] =
            ("复制一份用于反馈问题的报告。密码、会话令牌和代理凭据会被移除。", "گزارشی برای اعلام مشکل کپی می‌کند. گذرواژه‌ها، توکن‌های نشست و مشخصات پروکسی حذف می‌شوند."),
        ["The engine hasn't written a log yet. It starts when you connect."] = ("引擎尚未写入日志。连接后才会启动。", "موتور هنوز گزارشی ننوشته است. با اتصال شروع به کار می‌کند."),

        // ---------- notices ----------
        ["The tunnel was still running from last time, so you stayed protected. Disconnect to restore normal internet."] =
            ("上次的隧道仍在运行，因此您一直受到保护。断开连接即可恢复正常网络。", "تونل از دفعهٔ قبل هنوز فعال بود و شما محافظت‌شده ماندید. برای برگشت اینترنت عادی، اتصال را قطع کنید."),
        ["Tunnel stopped and DNS cache flushed. Your normal connection is back."] = ("隧道已停止，DNS 缓存已清除。已恢复正常连接。", "تونل متوقف و حافظهٔ DNS پاک شد. اتصال عادی شما برگشت."),
        ["Diagnostics copied to the clipboard, with passwords and session tokens removed. Paste them into your bug report."] =
            ("诊断信息已复制到剪贴板，密码和会话令牌已移除。请粘贴到您的问题报告中。", "اطلاعات عیب‌یابی بدون گذرواژه‌ها و توکن‌های نشست کپی شد. آن را در گزارش مشکل بچسبانید."),
        ["Edge is double-proxying. Turn off the Windscribe extension in Edge while Access is connected."] =
            ("Edge 正在使用双重代理。Access 连接期间，请关闭 Edge 中的 Windscribe 扩展。", "Edge از دو پروکسی عبور می‌کند. تا وقتی Access وصل است، افزونهٔ Windscribe را در Edge خاموش کنید."),
        // The buttons come from Windows, in its own language, so their English names are kept too.
        ["A tunnel from an earlier session is still running, so traffic is still going through Windscribe (or blocked).\n\nStop it now and restore your normal connection?"] =
            ("之前会话的隧道仍在运行，因此流量仍通过 Windscribe（或已被阻断）。\n\n现在停止它并恢复正常连接吗？", "تونلی از نشست قبلی هنوز فعال است، پس ترافیک همچنان از Windscribe می‌رود (یا مسدود است).\n\nمتوقف شود و اتصال عادی برگردد؟"),
        ["Quit Access"] = ("退出 Access", "خروج از Access"),
        ["Access is connected.\n\nYes — Disconnect and quit (normal internet restored).\nNo — Quit but keep the tunnel running (reopen Access to disconnect)."] =
            ("Access 已连接。\n\n是 (Yes) — 断开连接并退出（恢复正常网络）。\n否 (No) — 退出但保持隧道运行（重新打开 Access 可断开）。", "Access متصل است.\n\nبله (Yes) — قطع اتصال و خروج (اینترنت عادی برمی‌گردد).\nخیر (No) — خروج با حفظ تونل (برای قطع اتصال، Access را دوباره باز کنید)."),
        ["&Open Access"] = ("打开 Access(&O)", "باز کردن Access"),
        ["&Quit"] = ("退出(&Q)", "خروج"),

        // ---------- places, as Windscribe's server list names them (a new one shows in English until it is added) ----------
        ["US Central"] = ("美国中部", "آمریکا، مرکز"),
        ["US East"] = ("美国东部", "آمریکا، شرق"),
        ["US West"] = ("美国西部", "آمریکا، غرب"),
        ["United States"] = ("美国", "ایالات متحده"),
        ["Canada East"] = ("加拿大东部", "کانادا، شرق"),
        ["Canada West"] = ("加拿大西部", "کانادا، غرب"),
        ["Austria"] = ("奥地利", "اتریش"),
        ["Belgium"] = ("比利时", "بلژیک"),
        ["Bulgaria"] = ("保加利亚", "بلغارستان"),
        ["Croatia"] = ("克罗地亚", "کرواسی"),
        ["Cyprus"] = ("塞浦路斯", "قبرس"),
        ["Czech Republic"] = ("捷克", "جمهوری چک"),
        ["Denmark"] = ("丹麦", "دانمارک"),
        ["Estonia"] = ("爱沙尼亚", "استونی"),
        ["Finland"] = ("芬兰", "فنلاند"),
        ["France"] = ("法国", "فرانسه"),
        ["Germany"] = ("德国", "آلمان"),
        ["Greece"] = ("希腊", "یونان"),
        ["Hungary"] = ("匈牙利", "مجارستان"),
        ["Iceland"] = ("冰岛", "ایسلند"),
        ["Ireland"] = ("爱尔兰", "ایرلند"),
        ["Israel"] = ("以色列", "اسرائیل"),
        ["Italy"] = ("意大利", "ایتالیا"),
        ["Latvia"] = ("拉脱维亚", "لتونی"),
        ["Lithuania"] = ("立陶宛", "لیتوانی"),
        ["Luxembourg"] = ("卢森堡", "لوکزامبورگ"),
        ["Moldova"] = ("摩尔多瓦", "مولداوی"),
        ["Netherlands"] = ("荷兰", "هلند"),
        ["North Macedonia"] = ("北马其顿", "مقدونیهٔ شمالی"),
        ["Norway"] = ("挪威", "نروژ"),
        ["Poland"] = ("波兰", "لهستان"),
        ["Portugal"] = ("葡萄牙", "پرتغال"),
        ["Romania"] = ("罗马尼亚", "رومانی"),
        ["Slovakia"] = ("斯洛伐克", "اسلواکی"),
        ["Spain"] = ("西班牙", "اسپانیا"),
        ["Sweden"] = ("瑞典", "سوئد"),
        ["Switzerland"] = ("瑞士", "سوئیس"),
        ["United Kingdom"] = ("英国", "بریتانیا"),
        ["Albania"] = ("阿尔巴尼亚", "آلبانی"),
        ["Bosnia"] = ("波黑", "بوسنی"),
        ["Bosnia and Herzegovina"] = ("波斯尼亚和黑塞哥维那", "بوسنی و هرزگوین"),
        ["Georgia"] = ("格鲁吉亚", "گرجستان"),
        ["India"] = ("印度", "هند"),
        ["Kenya"] = ("肯尼亚", "کنیا"),
        ["Nigeria"] = ("尼日利亚", "نیجریه"),
        ["Russia"] = ("俄罗斯", "روسیه"),
        ["Serbia"] = ("塞尔维亚", "صربستان"),
        ["Slovenia"] = ("斯洛文尼亚", "اسلوونی"),
        ["South Africa"] = ("南非", "آفریقای جنوبی"),
        ["Turkey"] = ("土耳其", "ترکیه"),
        ["Ukraine"] = ("乌克兰", "اوکراین"),
        ["Australia"] = ("澳大利亚", "استرالیا"),
        ["New Zealand"] = ("新西兰", "نیوزیلند"),
        ["Hong Kong"] = ("香港", "هنگ‌کنگ"),
        ["Indonesia"] = ("印度尼西亚", "اندونزی"),
        ["Japan"] = ("日本", "ژاپن"),
        ["Malaysia"] = ("马来西亚", "مالزی"),
        ["Philippines"] = ("菲律宾", "فیلیپین"),
        ["Singapore"] = ("新加坡", "سنگاپور"),
        ["South Korea"] = ("韩国", "کرهٔ جنوبی"),
        ["Taiwan"] = ("台湾", "تایوان"),
        ["Thailand"] = ("泰国", "تایلند"),
        ["United Arab Emirates"] = ("阿联酋", "امارات متحدهٔ عربی"),
        ["Vietnam"] = ("越南", "ویتنام"),
        ["Argentina"] = ("阿根廷", "آرژانتین"),
        ["Brazil"] = ("巴西", "برزیل"),
        ["Chile"] = ("智利", "شیلی"),
        ["Colombia"] = ("哥伦比亚", "کلمبیا"),
        ["Ecuador"] = ("厄瓜多尔", "اکوادور"),
        ["El Salvador"] = ("萨尔瓦多", "السالوادور"),
        ["Guatemala"] = ("危地马拉", "گواتمالا"),
        ["Mexico"] = ("墨西哥", "مکزیک"),
        ["Panama"] = ("巴拿马", "پاناما"),
        ["Paraguay"] = ("巴拉圭", "پاراگوئه"),
        ["Peru"] = ("秘鲁", "پرو"),
        ["Uruguay"] = ("乌拉圭", "اروگوئه"),
        ["Fake Antarctica"] = ("“假”南极洲", "جنوبگانِ «جعلی»"),
    };
}
