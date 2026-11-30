namespace Br.Bibliography.Model.Interfaces.Detail
{
    public interface IEntityDetailFacade :
        IEntityDetail,
        IEntityDetailBase,
        IEntityDetailText,
        IEntityDetailCompose,
        IEntityDetailEnumerable,
        IEntityDetailKey,
        IEntityDetailId
    {
    }
}
