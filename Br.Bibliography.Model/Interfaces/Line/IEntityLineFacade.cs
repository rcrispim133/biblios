using Br.Bibliography.Model.Interfaces.Section;

namespace Br.Bibliography.Model.Interfaces.Line
{
    public interface IEntityLineFacade :
        IEntityLineKey,
        IEntitySectionCompose,
        IEntityLineText,
        IEntityLine
    { }
}
