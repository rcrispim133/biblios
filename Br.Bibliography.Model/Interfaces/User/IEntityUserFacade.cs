namespace Br.Bibliography.Model.Interfaces.User
{
    public interface IEntityUserFacade :
        IEntityUser,
        IEntityUserBase,
        IEntityUserCompose,
        IEntityUserEnumerable,
        IEntityUserKey,
        IEntityUserId
    {
    }
}
