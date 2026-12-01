using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Impl;

namespace Br.Bibliography.Model.Interfaces.LecturePre
{
    public interface IEntityLecturePreEnumerable : IEntityEnumerable
    {
        IEnumerable<EntityLecturePre>? EnumerableLecturePre { get; init; }
    }
}
