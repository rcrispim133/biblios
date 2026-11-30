namespace Br.Bibliography.Model.Entities.Interfaces.Author
{
    public interface IEntityAuthorFacade :
        IEntityAuthor,
        IEntityAuthorBase,
        IEntityAuthorText,
        IEntityAuthorAcronym,
        IEntityAuthorCompose,
        IEntityAuthorEnumerable,
        IEntityAuthorDesc,
        IEntityAuthorName,
        IEntityAuthorKey,
        IEntityAuthorId
    {
    }
}
