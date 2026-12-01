using Br.Bibliography.Model.Interfaces.Author;
using Br.Bibliography.Model.Interfaces.Biblio;

namespace Br.Bibliography.Model.Interfaces.BiblioAuthor
{
    public interface IEntityBiblioAuthorFacade :
        IEntityBiblioAuthorKey,
        IEntityBiblioCompose,
        IEntityAuthorCompose
    { }
}
