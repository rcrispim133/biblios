namespace Br.Bibliography.Model.Entities.Interfaces.Type
{
    public interface IEntityTypeFacade :
        IEntityType,
        IEntityTypeBase,
        IEntityTypeText,
        IEntityTypeCompose,
        IEntityTypeEnumerable,
        IEntityTypeDesc,
        IEntityTypeName,
        IEntityTypeKey,
        IEntityTypeId
    {
    }
}
