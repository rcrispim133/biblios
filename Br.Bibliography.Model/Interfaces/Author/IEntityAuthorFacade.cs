using Br.Bibliography.Model.Interfaces.BiblioAuthor;

namespace Br.Bibliography.Model.Interfaces.Author
{
    public interface IEntityAuthorFacade :
        IEntityAuthorKey,
        IEntityAuthorAcronym,
        IEntityAuthorText,
        IEntityBiblioAuthorEnumerable
    { }
}
