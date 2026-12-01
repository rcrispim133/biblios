namespace Br.Bibliography.Model.Base
{
    public interface IEntityRaw : IEntityBase
    {
        byte[]? Raw { get; set; }
    }
}
