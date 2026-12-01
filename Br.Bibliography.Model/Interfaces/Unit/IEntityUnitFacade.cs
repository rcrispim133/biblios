using Br.Bibliography.Model.Interfaces.Course;

namespace Br.Bibliography.Model.Interfaces.Unit
{
    public interface IEntityUnitFacade :
        IEntityUnitKey,
        IEntityUnitText,
        IEntityUnitAcronym,
        IEntityCourseEnumerable
    { }
}
