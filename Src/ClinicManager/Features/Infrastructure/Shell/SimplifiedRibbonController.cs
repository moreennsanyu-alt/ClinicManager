using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Win.Templates;
using DevExpress.XtraBars.Ribbon;

namespace ClinicManager.Features.Infrastructure.Shell;

public class SimplifiedRibbonController : WindowController {
    protected override void OnActivated() {
        base.OnActivated();
        Frame.TemplateChanged += Frame_TemplateChanged;
        ApplySimplifiedRibbon();
    }

    private void Frame_TemplateChanged(object sender, System.EventArgs e) {
        ApplySimplifiedRibbon();
    }

    private void ApplySimplifiedRibbon() {
        if (Frame.Template is RibbonForm ribbonForm && ribbonForm.Ribbon != null) {
            ribbonForm.Ribbon.RibbonStyle = RibbonControlStyle.Office2019;
            ribbonForm.Ribbon.CommandLayout = CommandLayout.Simplified;
        }
    }

    protected override void OnDeactivated() {
        Frame.TemplateChanged -= Frame_TemplateChanged;
        base.OnDeactivated();
    }
}
