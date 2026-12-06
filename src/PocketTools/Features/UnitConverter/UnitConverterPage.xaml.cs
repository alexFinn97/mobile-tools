using PocketTools.Tools;

namespace PocketTools.Features.UnitConverter;

public partial class UnitConverterPage : ToolPage
{
    public UnitConverterPage(UnitConverterViewModel viewModel, ToolPageServices services)
        : base(UnitConverterTool.ToolId, services)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
