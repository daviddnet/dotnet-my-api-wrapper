namespace MyWrapper.Shared;
public interface IMapper<TFrom, TTo>
{
    TTo Map(TFrom from);
    TFrom? MapBack(TTo to);
}
