using Br.Bibliography.Model.Base;

namespace Br.Bibliography.Model.Interfaces.Lecture
{
    public interface IEntityLecture : IEntity
    {
        string? Translate { get; set; }

        DateTime? Activation { get; set; }

        DateTime? Deactivation { get; set; }
    }
}
