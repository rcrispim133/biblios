using Br.Bibliography.Model.Interfaces.Title;
using Br.Bibliography.Model.Interfaces.Url;

namespace Br.Bibliography.Model.Interfaces.TitleUrl
{
    public interface IEntityTitleUrlFacade :
        IEntityTitleUrlKey,
        IEntityTitleCompose,
        IEntityUrlCompose
    { }
}
