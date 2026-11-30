namespace Br.Bibliography.Model.Base
{
    public interface IEntityKey : IEntityBase
    {
        int? Key { get; set; }
    }
}
