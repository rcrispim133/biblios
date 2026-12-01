using Br.Bibliography.Model.Interfaces.Detail;
using Br.Bibliography.Model.Interfaces.Lecture;
using Br.Bibliography.Model.Interfaces.Line;

namespace Br.Bibliography.Model.Interfaces.Section
{
    public interface IEntitySectionFacade :
        IEntitySectionKey,
        IEntityDetailCompose,
        IEntityLectureCompose,
        IEntityLineEnumerable
    { }
}
