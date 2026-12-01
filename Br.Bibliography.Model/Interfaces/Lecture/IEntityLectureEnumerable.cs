using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Impl;

namespace Br.Bibliography.Model.Interfaces.Lecture
{
    public interface IEntityLectureEnumerable : IEntityEnumerable
    {
        IEnumerable<EntityLecture>? EnumerableLecture { get; init; }
    }
}
