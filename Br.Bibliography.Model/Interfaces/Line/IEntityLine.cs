using Br.Bibliography.Model.Base;

namespace Br.Bibliography.Model.Interfaces.Line
{
    public interface IEntityLine : IEntity
    {
        string? LineMark { get; set; }

        int? LineOrder { get; set; }
    }
}
