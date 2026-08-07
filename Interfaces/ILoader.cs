using ETLVentasWorker.Models;

namespace ETLVentasWorker.Interfaces
{
    public interface ILoader
    {
        Task LoadAsync(ETLData datos);
    }
}