using PocketTools.Tools;

namespace PocketTools.Features.Microwave;

public partial class MicrowavePage : ToolPage
{
    public MicrowavePage(MicrowaveViewModel viewModel, ToolPageServices services)
        : base(MicrowaveTool.ToolId, services)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
