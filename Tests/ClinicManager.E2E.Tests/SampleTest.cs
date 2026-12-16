namespace ClinicManager.E2E.Tests;
using DevExpress.EasyTest.Framework;
[assembly: Xunit.v3.Parallelization(Mode = Xunit.Sdk.ParallelMode.None)]

public  class SampleTest
{
    const string WinAppName = "CMWinApp";
    EasyTestFixtureContext FixtureContext { get; } = new EasyTestFixtureContext();

    public SampleTest() 
    {
        FixtureContext.RegisterApplications(
            new WinApplicationOptions(WinAppName, @$"{Environment.CurrentDirectory}\..\..\..\..\ClinicManager.Win\bin\Debug\ClinicMgr.exe"));
       // FixtureContext.RegisterDatabases(new DatabaseOptions(MainDemoDBName, "MainDemo.NET.XPO_v26.1", server: "(localdb)\\mssqllocaldb"));
    }
    public void Dispose() {
        try {
            FixtureContext.CloseRunningApplications();
            // Temporary fix for VS2022 17.14 because it doesn't execute Application.ApplicationExited event after process.CloseMainWindow()
            // and so we cannot stop the MiddleTier server after the test. The problem is reproduced only with xUnit.v3 and Microsoft.Testing.Platform.
            Process existProc = Process.GetProcessesByName("ClinicMgrSvr").FirstOrDefault();
            if(existProc != null) {
                existProc.Kill();
                existProc.WaitForExit();
            }
            // after the server is gone: it owns connections to this database, and a reset that races it fails
            //FixtureContext.DropDB(MainDemoDBName);
        }
        finally {
            // stops listening to the harness events (one context per test), also when an application could not be closed
            ((IDisposable)FixtureContext).Dispose();
        }
    }
  
  [Fact]
  public void Test1()
  {}
}
