using Br.Bibliography.Model.Interfaces.Title;

namespace Br.Bibliography.Model.Interfaces.Language
{
    public interface IEntityLanguageFacade :
        IEntityLanguageKey,
        IEntityLanguageText,
        IEntityTitleEnumerable
    { }
}
