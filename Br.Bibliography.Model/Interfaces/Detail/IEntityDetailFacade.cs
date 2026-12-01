using Br.Bibliography.Model.Interfaces.Section;

namespace Br.Bibliography.Model.Interfaces.Detail
{
    public interface IEntityDetailFacade :
        IEntityDetailKey,
        IEntityDetailText,
        IEntitySectionEnumerable
    { }
}
