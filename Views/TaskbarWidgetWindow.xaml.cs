using System;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Globalization;
using Microsoft.Win32;
using MeetingBar.Windows.Interop;
using MeetingBar.Windows.Models;
using MeetingBar.Windows.Services;
using MeetingBar.Windows.ViewModels;

namespace MeetingBar.Windows.Views
{
    public partial class TaskbarWidgetWindow : Window
    {
        private readonly Action _clicked;
        private Brush _normalBackground;
        private Brush _hoverBackground;
        private Brush _highlightBackground;
        private bool _isHovered;
        private bool _isHighlighted;
        private bool _shineRunning;
        private double _shineDestination;
        private string _layoutKey;
        private string _appearanceKey;
        private double _cachedWidth;
        private bool _desiredVisible = true;
        private bool _repairQueued;
        private IntPtr _foregroundHook, _shellHook, _taskbarHandle;
        private NativeMethods.WinEventCallback _shellEvent;
        public TaskbarWidgetWindow(MainViewModel vm, Action clicked)
        {
            InitializeComponent();
            DataContext = vm; _clicked = clicked;
            SystemEvents.UserPreferenceChanged += ThemeChanged;
            Closed += (s, e) =>
            {
                _desiredVisible = false;
                SystemEvents.UserPreferenceChanged -= ThemeChanged;
                if (_foregroundHook != IntPtr.Zero) NativeMethods.UnhookWinEvent(_foregroundHook);
                if (_shellHook != IntPtr.Zero) NativeMethods.UnhookWinEvent(_shellHook);
            };
            SourceInitialized += (s, e) =>
            {
                var handle = new WindowInteropHelper(this).Handle;
                var source = HwndSource.FromHwnd(handle); source?.AddHook(WndProc);
                _taskbarHandle = NativeMethods.FindWindow("Shell_TrayWnd", null);
                _shellEvent = (hook, eventType, hwnd, objectId, childId, thread, time) =>
                {
                    if (eventType == 3 || hwnd == _taskbarHandle) QueueVisibilityRepair();
                };
                // Restore z-order when Explorer or another foreground window redraws the taskbar.
                // Event-driven repair avoids a faster background polling loop.
                _foregroundHook = NativeMethods.SetWinEventHook(3, 3, IntPtr.Zero, _shellEvent, 0, 0, 2);
                _shellHook = NativeMethods.SetWinEventHook(0x8002, 0x8002, IntPtr.Zero, _shellEvent, 0, 0, 2);
                EnsureAboveTaskbar();
            };
        }
        private void ThemeChanged(object sender, UserPreferenceChangedEventArgs e) => Dispatcher.BeginInvoke(new Action(() => { _appearanceKey = null; _layoutKey = null; }));
        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == 0x001C || msg == 0x0018 && wParam == IntPtr.Zero) QueueVisibilityRepair();
            return IntPtr.Zero;
        }
        private void QueueVisibilityRepair()
        {
            if (!_desiredVisible || _repairQueued || Dispatcher.HasShutdownStarted) return;
            _repairQueued = true;
            Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Render, new Action(() =>
            {
                _repairQueued = false;
                if (_desiredVisible) EnsureAboveTaskbar();
            }));
        }
        public void SetDesiredVisibility(bool visible)
        {
            _desiredVisible = visible;
            if (!visible && IsVisible) Hide();
        }
        private void Widget_Click(object sender, RoutedEventArgs e) => _clicked();
        private void WidgetSurface_SizeChanged(object sender, SizeChangedEventArgs e) =>
            WidgetSurface.Clip = new RectangleGeometry(new Rect(0, 0, Math.Max(0, e.NewSize.Width), Math.Max(0, e.NewSize.Height)), 4, 4);
        private void Widget_MouseEnter(object sender, System.Windows.Input.MouseEventArgs e) { _isHovered = true; UpdateSurfaceBackground(); }
        private void Widget_MouseLeave(object sender, System.Windows.Input.MouseEventArgs e) { _isHovered = false; UpdateSurfaceBackground(); }
        public void ApplyPosition(AppSettings settings)
        {
            ApplyLayout(settings);
            var monitor = MeetingBar.Display.MonitorCatalog.Resolve(MeetingBar.Display.MonitorCatalog.GetAll(), settings.WidgetMonitorDevice);
            if (monitor == null) return;
            var taskbar = NativeMethods.FindWindow("Shell_TrayWnd", null);
            NativeMethods.RECT rect;
            while (taskbar != IntPtr.Zero)
            {
                if (NativeMethods.GetWindowRect(taskbar, out rect) && rect.Left >= monitor.Left && rect.Left < monitor.Right && rect.Top >= monitor.Top && rect.Top < monitor.Bottom) break;
                taskbar = NativeMethods.FindWindowEx(IntPtr.Zero, taskbar == NativeMethods.FindWindow("Shell_TrayWnd", null) ? IntPtr.Zero : taskbar, "Shell_SecondaryTrayWnd", null);
            }
            var taskbarChanged = _taskbarHandle != taskbar;
            _taskbarHandle = taskbar;
            var dpi = VisualTreeHelper.GetDpi(this);
            var sx = dpi.DpiScaleX; var sy = dpi.DpiScaleY;
            var width = Math.Min((int)Math.Ceiling(Width * sx), monitor.Right - monitor.Left);
            var height = (int)Math.Ceiling(Height * sy);
            int x, y;
            if (taskbar != IntPtr.Zero && NativeMethods.GetWindowRect(taskbar, out rect))
            {
                // Vertical bars use the monitor's work area; horizontal bars host the widget.
                bool horizontal = rect.Right - rect.Left > rect.Bottom - rect.Top;
                y = horizontal ? rect.Top + Math.Max(0, (rect.Bottom - rect.Top - height) / 2) : monitor.WorkBottom - height;
                var notify = NativeMethods.FindWindowEx(taskbar, IntPtr.Zero, "TrayNotifyWnd", null);
                NativeMethods.RECT tray;
                x = settings.WidgetMode == WidgetMode.TaskbarLeft ? (horizontal ? rect.Left : monitor.WorkLeft) + 8 :
                    NativeMethods.GetWindowRect(notify, out tray) ? tray.Left - width - 6 : (horizontal ? rect.Right : monitor.WorkRight) - width - 8;
            }
            else { x = settings.WidgetMode == WidgetMode.TaskbarLeft ? monitor.WorkLeft + 8 : monitor.WorkRight - width - 8; y = monitor.WorkBottom - height - 8; }
            x = (int)Clamp(x + settings.WidgetOffsetX * sx, monitor.Left, monitor.Right - width);
            y = (int)Clamp(y + settings.WidgetOffsetY * sy, monitor.Top, Math.Max(monitor.Top, monitor.Bottom - height));
            var handle = new WindowInteropHelper(this).Handle;
            if (!ApplyBounds(handle, x, y, width, height) && taskbarChanged) EnsureAboveTaskbar();
        }
        internal static bool ApplyBounds(IntPtr handle, int x, int y, int width, int height)
        {
            if (handle == IntPtr.Zero) return false;
            // Compare the real window bounds so a move by Windows or a DPI change can be repaired.
            if (NativeMethods.GetWindowRect(handle, out var current) &&
                current.Left == x && current.Top == y &&
                current.Right - current.Left == width && current.Bottom - current.Top == height)
                return false;

            return NativeMethods.SetWindowPos(handle, NativeMethods.HwndTopmost, x, y, width, height, NativeMethods.SwpNoActivate);
        }
        public void EnsureAboveTaskbar()
        {
            if (!_desiredVisible) return;
            var handle = new WindowInteropHelper(this).Handle;
            if (handle != IntPtr.Zero) NativeMethods.SetWindowPos(handle, NativeMethods.HwndTopmost, 0, 0, 0, 0, NativeMethods.SwpNoMove | NativeMethods.SwpNoSize | NativeMethods.SwpNoActivate | NativeMethods.SwpShowWindow);
        }
        internal void ApplyLayout(AppSettings settings)
        {
            ApplyAppearance(settings);
            Width = DesiredWidgetWidth(settings); Height = 40;
        }
        private double DesiredWidgetWidth(AppSettings settings)
        {
            var vm = DataContext as MainViewModel;
            var pixelsPerDip = VisualTreeHelper.GetDpi(this).PixelsPerDip;
            var key = string.Join("|", vm?.WidgetTitle, vm?.WidgetSubtitle, vm?.WidgetTime, settings.WidgetWidth, vm?.WidgetIconVisibility, pixelsPerDip);
            if (_layoutKey == key) return _cachedWidth;
            _layoutKey = key;
            // Measure at the font actually rendered; reserve the time column before sizing two title lines.
            WidgetTitle.FontSize = 10;
            WidgetTitle.LineHeight = 14;
            WidgetTitle.MaxHeight = vm?.HasWidgetSubtitle == true ? 14 : 28;
            var maximum = Math.Max(140, settings.WidgetWidth);
            var chrome = 30 + (vm?.WidgetIconVisibility == Visibility.Visible ? 16 : 0);
            WidgetTime.MaxWidth = Math.Max(30, maximum - chrome - 60);
            var title = Measure(vm?.WidgetTitle, 10, FontWeights.SemiBold, WidgetTitle.FontFamily.Source, pixelsPerDip);
            var time = Math.Min(WidgetTime.MaxWidth, Measure(vm?.WidgetTime, 10, FontWeights.Normal, WidgetTime.FontFamily.Source, pixelsPerDip));
            var available = Math.Max(40, maximum - chrome - time);
            var preferred = title <= 160 ? title : Math.Min(220, Math.Max(100, Math.Ceiling(title / 2 + 12)));
            if (vm?.HasWidgetSubtitle == true)
                preferred = Math.Max(preferred, Math.Min(220, Measure(vm.WidgetSubtitle, 10, FontWeights.Normal, WidgetTitle.FontFamily.Source, pixelsPerDip)));
            return _cachedWidth = Clamp(Math.Ceiling(chrome + Math.Min(preferred, available) + time), 140, maximum);
        }
        private void ApplyAppearance(AppSettings settings)
        {
            var currentVm = DataContext as MainViewModel;
            var highlighted = WidgetHighlightPolicy.ShouldHighlight(currentVm?.WidgetEvent, settings, DateTime.Now);
            var key = string.Join("|", settings.UseAutomaticWidgetColor, settings.WidgetBackgroundColor, currentVm?.WidgetEventColor, settings.WidgetHighlightStyle, highlighted, Width);
            if (_appearanceKey == key) return;
            _appearanceKey = key;
            var background = settings.UseAutomaticWidgetColor ? AutomaticTaskbarColor() : ParseColor(settings.WidgetBackgroundColor, Color.FromRgb(32, 32, 32));
            var lightText = RelativeLuminance(background) < 0.53;
            var foreground = lightText ? Colors.White : Color.FromRgb(24, 24, 24);
            var muted = Mix(background, foreground, 0.68);
            _normalBackground = new SolidColorBrush(Color.FromArgb(1, 0, 0, 0));
            _hoverBackground = settings.UseAutomaticWidgetColor
                ? new SolidColorBrush(Color.FromArgb(14, foreground.R, foreground.G, foreground.B))
                : new SolidColorBrush(Color.FromArgb(220, background.R, background.G, background.B));
            var vm = DataContext as MainViewModel;
            var eventColor = ParseColor(vm?.WidgetEventColor, Color.FromRgb(109, 124, 255));
            _highlightBackground = settings.WidgetHighlightStyle == WidgetHighlightStyle.Hover
                ? _hoverBackground
                : settings.UseAutomaticWidgetColor
                    ? new SolidColorBrush(Color.FromArgb(30, eventColor.R, eventColor.G, eventColor.B))
                    : new SolidColorBrush(Color.FromArgb(225, Mix(background, eventColor, 0.16).R, Mix(background, eventColor, 0.16).G, Mix(background, eventColor, 0.16).B));
            _isHighlighted = highlighted;
            if (_isHighlighted && settings.WidgetHighlightStyle == WidgetHighlightStyle.Shine) StartShine(foreground); else StopShine();
            UpdateSurfaceBackground();
            WidgetSurface.BorderBrush = Brushes.Transparent;
            WidgetTitle.Foreground = new SolidColorBrush(foreground);
            WidgetTime.Foreground = new SolidColorBrush(muted);
        }

        private void UpdateSurfaceBackground() => WidgetSurface.Background = _isHovered ? _hoverBackground : _isHighlighted ? _highlightBackground : _normalBackground;

        private void StartShine(Color foreground)
        {
            var transparent = Color.FromArgb(0, foreground.R, foreground.G, foreground.B);
            var peak = Color.FromArgb(46, foreground.R, foreground.G, foreground.B);
            ShineLayer.Background = new LinearGradientBrush(new GradientStopCollection
            {
                new GradientStop(transparent, 0), new GradientStop(peak, 0.5), new GradientStop(transparent, 1)
            }, new Point(0, 0.5), new Point(1, 0.5));
            ShineLayer.Opacity = 1;
            var destination = Math.Max(230, ActualWidth + 90);
            if (_shineRunning && Math.Abs(_shineDestination - destination) < 1) return;
            _shineRunning = true;
            _shineDestination = destination;
            var sweep = new DoubleAnimation(-90, destination, TimeSpan.FromMilliseconds(1750))
            {
                RepeatBehavior = RepeatBehavior.Forever,
                EasingFunction = new SineEase { EasingMode = EasingMode.EaseInOut }
            };
            ShineTransform.BeginAnimation(TranslateTransform.XProperty, sweep, HandoffBehavior.SnapshotAndReplace);
        }

        private void StopShine()
        {
            if (!_shineRunning) { ShineLayer.Opacity = 0; return; }
            _shineRunning = false;
            ShineTransform.BeginAnimation(TranslateTransform.XProperty, null);
            ShineTransform.X = -90;
            ShineLayer.Opacity = 0;
        }

        private static Color AutomaticTaskbarColor()
        {
            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
                {
                    var accentTaskbar = Convert.ToInt32(key?.GetValue("ColorPrevalence", 0)) == 1;
                    if (accentTaskbar)
                    {
                        uint color; bool opaque;
                        if (NativeMethods.DwmGetColorizationColor(out color, out opaque) == 0) return Color.FromRgb((byte)(color >> 16), (byte)(color >> 8), (byte)color);
                    }
                    var light = Convert.ToInt32(key?.GetValue("SystemUsesLightTheme", 0)) == 1;
                    return light ? Color.FromRgb(243, 243, 243) : Color.FromRgb(32, 32, 32);
                }
            }
            catch { return Color.FromRgb(32, 32, 32); }
        }
        private static Color ParseColor(string value, Color fallback)
        {
            try { return (Color)ColorConverter.ConvertFromString(value); }
            catch { return fallback; }
        }
        private static double RelativeLuminance(Color color) => (0.2126 * color.R + 0.7152 * color.G + 0.0722 * color.B) / 255.0;
        private static Color Mix(Color first, Color second, double amount) => Color.FromRgb((byte)(first.R + (second.R - first.R) * amount), (byte)(first.G + (second.G - first.G) * amount), (byte)(first.B + (second.B - first.B) * amount));
        private static double Measure(string text, double size, FontWeight weight, string family, double pixelsPerDip)
        {
            if (string.IsNullOrWhiteSpace(text)) return 0;
            var formatted = new FormattedText(text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface(new FontFamily(family), FontStyles.Normal, weight, FontStretches.Normal), size, Brushes.White, pixelsPerDip);
            return formatted.WidthIncludingTrailingWhitespace;
        }
        private static double Clamp(double value, double minimum, double maximum) => Math.Max(minimum, Math.Min(maximum, value));
    }
}
