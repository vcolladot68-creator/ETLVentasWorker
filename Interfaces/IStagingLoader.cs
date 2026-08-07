using ETLVentasWorker.Models;

namespace ETLVentasWorker.Interfaces
{
    public interface IStagingLoader
    {
        Task CargarStagingAsync(ETLData datos);
    }
}