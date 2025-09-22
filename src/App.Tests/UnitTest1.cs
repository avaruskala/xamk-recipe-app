//[assembly: CaptureConsole]

namespace App.Tests;


public class UnitTest1
{

    private readonly ITestOutputHelper _testOutputHelper;

    public UnitTest1(ITestOutputHelper testOutputHelper)
    {
        _testOutputHelper = testOutputHelper;
    }

    [Fact]
    public void TestInitialRun()
    {
        //var output = new StringWriter();
        //Console.SetOut(output);

        //var input = new StringReader("jj");
        //Console.SetIn(input);

        taskA.Start();

        MyApp.App.Run();

        Assert.Equal("ASD", "ASD");
    }
}
