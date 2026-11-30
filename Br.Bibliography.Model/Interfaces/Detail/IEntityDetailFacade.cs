namespace Br.Bibliography.Model.Interfaces.Detail
{
    public interface IEntityDetailFacade :
        IEntityDetail,
        IEntityDetailBase,
        IEntityDetailText,
        IEntityDetailCompose,
        IEntityDetailEnumerable,
        IEntityDetailDesc,
        IEntityDetailName,
        IEntityDetailKey,
        IEntityDetailId
    {
    }
}
