namespace Products.Application.Common
{
    public interface IFailable<TSelf> where TSelf : IFailable<TSelf>
    {
        static abstract TSelf Failure(Error error);
    }
}
