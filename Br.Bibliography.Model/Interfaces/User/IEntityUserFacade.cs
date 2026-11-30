namespace Br.Bibliography.Model.Interfaces.User
{
    public interface IEntityUserFacade :
        IEntityUser,
        IEntityUserBase,
        IEntityUserCompose,
        IEntityUserEnumerable,
        IEntityUserDesc,
        IEntityUserName,
        IEntityUserKey,
        IEntityUserId
    {
    }
}
