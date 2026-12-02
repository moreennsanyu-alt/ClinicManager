using System;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.ExpressApp;
using DevExpress.XtraBars.Ribbon;

public class CenterRibbonMainFormController : WindowController {
    public CenterRibbonMainFormController() {
        TargetWindowType = WindowType.Main;
    }

    protected override void OnActivated() {
        base.OnActivated();
        Frame.TemplateChanged += Frame_TemplateChanged;
        ConfigureForm();
    }

    private void Frame_TemplateChanged(object sender, EventArgs e) {
        ConfigureForm();
    }

    private void ConfigureForm() {
        if (Frame.Template is RibbonForm ribbonForm) {
            ribbonForm.StartPosition = FormStartPosition.CenterScreen;
            ribbonForm.Shown -= RibbonForm_Shown;
            ribbonForm.Shown += RibbonForm_Shown;
        }
    }

    private void RibbonForm_Shown(object sender, EventArgs e) {
        if (sender is RibbonForm form && form.WindowState == FormWindowState.Normal) {
            Rectangle workingArea = Screen.FromControl(form).WorkingArea;
            form.Location = new Point(
                workingArea.Left + (workingArea.Width - form.Width) / 2,
                workingArea.Top + (workingArea.Height - form.Height) / 2
            );
        }
    }

    protected override void OnDeactivated() {
        if (Frame.Template is RibbonForm ribbonForm) {
            ribbonForm.Shown -= RibbonForm_Shown;
        }
        Frame.TemplateChanged -= Frame_TemplateChanged;
        base.OnDeactivated();
    }
}
