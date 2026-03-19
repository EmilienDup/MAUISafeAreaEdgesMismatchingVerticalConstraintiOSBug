namespace MAUISafeAreaEdgesNavigationPageiOSBug;

public partial class SafeAreaEdgesContentPage
{
    public SafeAreaEdgesContentPage()
    {
        InitializeComponent();
        this.UpdateSafeAreaEdges();
    }

    private static readonly SafeAreaEdges[] _safeAreaEdgesArray =
    [
        new (SafeAreaRegions.None),
        new (SafeAreaRegions.Container),
        new (SafeAreaRegions.None, SafeAreaRegions.None,SafeAreaRegions.None,SafeAreaRegions.Container),
        new (SafeAreaRegions.Container, SafeAreaRegions.None),
        new (SafeAreaRegions.None, SafeAreaRegions.Container,SafeAreaRegions.None,SafeAreaRegions.None),
    ];
    private void ChangeSafeAreaEdgesButton_OnClicked(
        object? sender, 
        EventArgs e)
    {
        this.UpdateSafeAreaEdges();
    }

    private void UpdateSafeAreaEdges()
    {
        var index = _safeAreaEdgesArray.IndexOf(this.SafeAreaEdges);

        this.SafeAreaEdges = index switch
        {
            -1 => _safeAreaEdgesArray[0],
            _ => _safeAreaEdgesArray[(index + 1) % _safeAreaEdgesArray.Length]
        };
    }
}