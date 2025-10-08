namespace investify.Services.Interfaces;

public interface IIterable
{
    IIterator<T> CreateIterator<T>();

}