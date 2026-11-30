namespace LizardWizard.Shared.Tests;

public class UnitTest1
{
    [Theory]
    [InlineData(2,2)]
    public void TestIs4(int first, int second)
    {

        int total = first + second;


        Assert.Equal(4, total);
    }
}
