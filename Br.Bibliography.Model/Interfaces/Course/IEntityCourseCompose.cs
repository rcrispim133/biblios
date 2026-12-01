using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Impl;

namespace Br.Bibliography.Model.Interfaces.Course
{
    public interface IEntityCourseCompose : IEntityCompose
    {
        int? KeyCourse { get; set; }

        EntityCourse? EntityCourse { get; set; }
    }
}
