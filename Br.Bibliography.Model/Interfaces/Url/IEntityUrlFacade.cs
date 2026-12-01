using Br.Bibliography.Model.Interfaces.TitleUrl;

namespace Br.Bibliography.Model.Interfaces.Url
{
    public interface IEntityUrlFacade :
        IEntityUrlKey,
        IEntityUrlText,
        IEntityTitleUrlEnumerable
    { }
}
