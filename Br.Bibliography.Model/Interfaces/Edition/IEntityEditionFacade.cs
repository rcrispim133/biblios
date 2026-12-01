using Br.Bibliography.Model.Interfaces.Title;

namespace Br.Bibliography.Model.Interfaces.Edition
{
    public interface IEntityEditionFacade :
        IEntityEditionKey,
        IEntityEditionText,
        IEntityTitleEnumerable
    { }
}
