using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Impl;

namespace Br.Bibliography.Model.Interfaces.Lecture
{
    public interface IEntityLectureCompose : IEntityCompose
    {
        int? KeyLecture { get; set; }

        EntityLecture? EntityLecture { get; set; }
    }
}
