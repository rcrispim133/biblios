namespace Br.Bibliography.Model.Interfaces.Type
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
