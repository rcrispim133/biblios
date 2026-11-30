namespace Br.Bibliography.Model.Entities.Interfaces.Detail
{
    public interface IEntityDetailFacade :
        IEntityDetail,
        IEntityDetailBase,
        IEntityDetailText,
        IEntityDetailAcronym,
        IEntityDetailCompose,
        IEntityDetailEnumerable,
        IEntityDetailDesc,
        IEntityDetailName,
        IEntityDetailKey,
        IEntityDetailId
    {
    }
}
