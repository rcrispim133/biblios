namespace Br.Bibliography.Model.Entities.Interfaces.State
{
    public interface IEntityStateFacade :
        IEntityState,
        IEntityStateBase,
        IEntityStateText,
        IEntityStateAcronym,
        IEntityStateCompose,
        IEntityStateEnumerable,
        IEntityStateDesc,
        IEntityStateName,
        IEntityStateKey,
        IEntityStateId
    {
    }
}
