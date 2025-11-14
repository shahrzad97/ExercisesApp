using ExercisesApp.ViewModels;

namespace ExercisesApp.Pages;

public partial class Exercise3Page : ContentPage
{
    private readonly Exercise3ViewModel _vm;

    public Exercise3Page(Exercise3ViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = _vm;

        // Fallback bridge: invoke://<json> (Android / others)
        AnnotatorWebView.Navigating += OnWebViewNavigating;

#if WINDOWS
// Windows bridge: WebView2 postMessage
AnnotatorWebView.HandlerChanged += (_, __) =>
{
    try
    {
        var native = AnnotatorWebView?.Handler?.PlatformView as Microsoft.UI.Xaml.Controls.WebView2;
        if (native is null) return;

        void Hook()
        {
            native.CoreWebView2.WebMessageReceived += (s, e) =>
            {
                try
                {
                    var json = e.TryGetWebMessageAsString();
                    if (string.IsNullOrWhiteSpace(json)) return;

                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        _vm.SyncFromJson(json);
                    });
                }
                catch { }
            };
        }

        if (native.CoreWebView2 != null)
        {
            // Already initialized
            Hook();
        }
        else
        {
           
            native.CoreWebView2Initialized += (s, e) =>
            {
                Hook();
            };
        }
    }
    catch { }
};
#endif

    }

    private void OnWebViewNavigating(object? sender, WebNavigatingEventArgs e)
    {
        if (!e.Url.StartsWith("invoke://", StringComparison.OrdinalIgnoreCase))
            return;

        e.Cancel = true;

        try
        {
            var encoded = e.Url["invoke://".Length..];
            var json = Uri.UnescapeDataString(encoded);
            _vm.SyncFromJson(json);
        }
        catch { }
    }
}
