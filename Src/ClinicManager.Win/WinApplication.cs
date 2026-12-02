using System;
using System.Collections.Generic;
using System.ComponentModel;
using DevExpress.ExpressApp.Win;
using DevExpress.ExpressApp.Updating;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Xpo;
using DevExpress.ExpressApp.Security.ClientServer;
using DevExpress.ExpressApp.Security;
using DevExpress.ExpressApp.SystemModule;
using DevExpress.ExpressApp.Templates.ActionContainers;
using DevExpress.ExpressApp.Win.SystemModule;
using DevExpress.XtraBars.Ribbon;
using DevExpress.ExpressApp.Win.Templates.Navigation;

namespace ClinicManager.Win {
    public partial class ClinicManagerWinApp : WinApplication {
        public ClinicManagerWinApp() {
            InitializeComponent();
            DelayedViewItemsInitialization = true;
            SetupComplete += (sender, e) => 
            {
                if (this.Model.Options is IModelOptionsWin optionsWin) 
                {
                    // Switches the menu style from Standard bars to Ribbon
                    optionsWin.FormStyle = RibbonFormStyle.Ribbon;
                }
                // 2. Cast Model to IModelApplicationNavigationItems first
                if (this.Model is IModelApplicationNavigationItems appNav &&
                    appNav.NavigationItems is IModelRootNavigationItems navItems)
                {
                    navItems.NavigationStyle = NavigationStyle.NavBar;
                    navItems.RootGroupsStyle = RootGroupsStyle.OutlookAnimated;
                    navItems.DefaultChildItemsDisplayStyle = ItemsDisplayStyle.List;
                }
             };
        }
        protected override void CreateDefaultObjectSpaceProvider(CreateCustomObjectSpaceProviderEventArgs args) {
            args.ObjectSpaceProvider = new SecuredObjectSpaceProvider(
                (SecurityStrategy)Security, args.ConnectionString, args.Connection);
        }
        private void PermissionPolicyExampleWindowsFormsApplication_DatabaseVersionMismatch(object sender, DevExpress.ExpressApp.DatabaseVersionMismatchEventArgs e) {
            throw new InvalidOperationException(
                "The application cannot connect to the specified database, because the latter doesn't exist or its version is older than that of the application.");
        }
        private void PermissionPolicyExampleWindowsFormsApplication_CustomizeLanguagesList(object sender, CustomizeLanguagesListEventArgs e) {
            string userLanguageName = System.Threading.Thread.CurrentThread.CurrentUICulture.Name;
            if (userLanguageName != "en-US" && e.Languages.IndexOf(userLanguageName) == -1) {
                e.Languages.Add(userLanguageName);
            }
        }

        protected override ShowViewStrategyBase CreateShowViewStrategy() {
        // Pass true for TabbedMDI, or false for StandardMDI
        //return new MdiShowViewStrategy(this, true); 
        
        // Alternatively:
        return new ShowInSingleWindowStrategy(this);
        // return new ShowInMultipleWindowsStrategy(this);
        }
    }
}
