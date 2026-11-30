namespace Br.Bibliography.Model.Entities.Interfaces.User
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
