namespace ApplicationLayer.Interfaces
{
    public interface IMapper<TDTO, TOutput>
    {
        TOutput ToEntity(TDTO dto);
        TDTO ToDTO(TOutput entity);
    }
}
