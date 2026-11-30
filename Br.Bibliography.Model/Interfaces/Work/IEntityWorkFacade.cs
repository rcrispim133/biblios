namespace Br.Bibliography.Model.Interfaces.Work
{
    public interface IEntityWorkFacade :
        IEntityWork,
        IEntityWorkBase,
        IEntityWorkText,
        IEntityWorkCompose,
        IEntityWorkEnumerable,
        IEntityWorkKey,
        IEntityWorkId
    {
    }
}
