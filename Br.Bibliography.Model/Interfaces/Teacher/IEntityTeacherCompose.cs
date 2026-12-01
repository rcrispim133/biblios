using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Impl;

namespace Br.Bibliography.Model.Interfaces.Teacher
{
    public interface IEntityTeacherCompose : IEntityCompose
    {
        int? KeyTeacher { get; set; }

        EntityTeacher? EntityTeacher { get; set; }
    }
}
