// Sekai.UserCardList
namespace Sekai;

class UserCardList
{
    public UserCardList()
    {
        TailCall(System.Object..ctor);
    }

    public ulong get_Version()
    {
        return Result();
    }

    public UserCard[] get_userCards()
    {
        return Result();
    }

    private void set_Version(ulong value)
    {
        return;
    }

    public void set_userCards(UserCard[] value)
    {
        UnresolvedCall();
        return;
    }

}
