using ETLVentasWorker.Models;

namespace ETLVentasWorker.Interfaces
{
    public interface IExtractor
    {
        Task<ETLData> ExtractAsync();
    }
}