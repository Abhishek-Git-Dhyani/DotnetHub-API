namespace Dotnethub_BussinessLayer.Interfaces
{
    public interface INotification<T>
    {
        Task Notify(T address);
    }
}
