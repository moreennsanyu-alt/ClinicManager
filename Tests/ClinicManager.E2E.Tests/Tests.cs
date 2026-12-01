using System.Diagnostics;
using DevExpress.EasyTest.Framework;
using Xunit;
using Xunit.Sdk;
using Xunit.v3;

[assembly: Parallelization(
    Mode = ParallelMode.None)]

// Refer to the following article for more information: https://docs.devexpress.com/eXpressAppFramework/403852/

namespace ClinicManager.E2E.Tests;

public class SampleTests: IDisposable
{
    const string AppName = "CMWinApp";
    const string DBName = "CMDb";
    
    EasyTestFixtureContext FixtureContext { get; } = new EasyTestFixtureContext();

    public SampleTests() {
        FixtureContext.RegisterApplications(
            new WinApplicationOptions(AppName, @$"{Environment.CurrentDirectory}\..\..\..\..\Src\ClinicManager.Win\bin\Debug\ClinicMgr.exe"));
        
        //FixtureContext.RegisterDatabases(new DatabaseOptions(MainDemoDBName, "MainDemo.NET.XPO_v26.1", server: "(localdb)\\mssqllocaldb"));
    }
    public void Dispose() {
        try {
            FixtureContext.CloseRunningApplications();
            // Temporary fix for VS2022 17.14 because it doesn't execute Application.ApplicationExited event after process.CloseMainWindow()
            // and so we cannot stop the MiddleTier server after the test. The problem is reproduced only with xUnit.v3 and Microsoft.Testing.Platform.
            Process existProc = Process.GetProcessesByName("ClininMgrSvr").FirstOrDefault();
            if(existProc != null) {
                existProc.Kill();
                existProc.WaitForExit();
            }
            // after the server is gone: it owns connections to this database, and a reset that races it fails
           // FixtureContext.DropDB(MainDemoDBName);
        }
        finally {
            // stops listening to the harness events (one context per test), also when an application could not be closed
            ((IDisposable)FixtureContext).Dispose();
        }
    }

    [Fact]
    public void CreateNewRole() {
        //FixtureContext.DropDB(MainDemoDBName);
        var appContext = FixtureContext.CreateApplicationContext(AppName);
        appContext.RunApplication();
        appContext.GetForm().FillForm(("User Name", "Admin"));
        appContext.GetAction("Log In").Execute();
        appContext.Navigate("Roles");

        appContext.GetAction("New").Execute();
        appContext.GetAction("Save").Execute();

        Assert.Equal("\"Name\" must not be empty.", appContext.GetValidation().GetValidationMessages().First());

        if(appContext.IsWin()) {
            appContext.GetAction("Close").Execute();
        }
        appContext.GetForm().FillForm(("Name", "TechWriter"));
        appContext.GetAction("Save and Close").Execute();

        Assert.True(appContext.GetGrid().RowExists(("Name", "TechWriter")));
    }
}
