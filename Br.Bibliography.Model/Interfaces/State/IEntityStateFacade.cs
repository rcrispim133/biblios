namespace Br.Bibliography.Model.Interfaces.State
{
    public interface IEntityStateFacade :
        IEntityState,
        IEntityStateBase,
        IEntityStateText,
        IEntityStateCompose,
        IEntityStateEnumerable,
        IEntityStateKey,
        IEntityStateId
    {
    }
}
