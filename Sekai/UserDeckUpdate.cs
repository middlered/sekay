// Sekai.UserDeckUpdate
namespace Sekai;

class UserDeckUpdate
{
    public UserDeckUpdate()
    {
        TailCall(System.Object..ctor);
    }

    public UserDeckUpdate(UserDeck userDeck, bool isDeleted = false)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

}
