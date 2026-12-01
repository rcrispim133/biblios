using Br.Bibliography.Model.Interfaces.Disclaimer;
using Br.Bibliography.Model.Interfaces.Edition;
using Br.Bibliography.Model.Interfaces.Language;
using Br.Bibliography.Model.Interfaces.Publisher;
using Br.Bibliography.Model.Interfaces.TitleBiblio;
using Br.Bibliography.Model.Interfaces.TitleUrl;
using Br.Bibliography.Model.Interfaces.Year;

namespace Br.Bibliography.Model.Interfaces.Title
{
    public interface IEntityTitleFacade :
        IEntityTitleKey,
        IEntityTitleText,
        IEntityEditionCompose,
        IEntityPublisherCompose,
        IEntityLanguageCompose,
        IEntityYearCompose,
        IEntityDisclaimerCompose,
        IEntityTitleUrlEnumerable,
        IEntityTitleBiblioEnumerable
    { }
}
