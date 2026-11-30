namespace Br.Bibliography.Model.Interfaces.State
{
    public interface IEntityStateFacade :
        IEntityState,
        IEntityStateBase,
        IEntityStateText,
        IEntityStateCompose,
        IEntityStateEnumerable,
        IEntityStateDesc,
        IEntityStateName,
        IEntityStateKey,
        IEntityStateId
    {
    }
}
