using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Impl;

namespace Br.Bibliography.Model.Interfaces.BiblioLecture
{
    public interface IEntityBiblioLectureEnumerable : IEntityEnumerable
    {
        IEnumerable<EntityBiblioLecture>? EnumerableBiblioLecture { get; init; }
    }
}
