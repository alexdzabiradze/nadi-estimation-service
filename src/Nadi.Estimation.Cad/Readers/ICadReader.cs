using Nadi.Estimation.Core.Models;

namespace Nadi.Estimation.Cad.Readers;

public interface ICadReader
{
    CadDocument Read(string filePath);
}

public class DwgReader : ICadReader
{
    public CadDocument Read(string filePath)
    {
        return new CadDocument();
    }
}