using Nadi.Estimation.Cad.Readers;

namespace Nadi.Estimation.Core.Tests;

public class DwgReaderTests
{
    [Fact]
    public void Test_Should_Load_Dwg_File()
    {
        var reader = new DwgReader();
        var document = reader.Read("C:\\Users\\Alex\\Downloads\\250924_107V25_PDF_ქ.თბილისი, სოფელი თხინვალა_DWG/FOUNDATION PLAN.dwg");
        Assert.NotNull(document);
    }
}