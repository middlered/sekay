// Sekai.UserActionSet
namespace Sekai;

class UserActionSet
{
    public UserActionSet()
    {
        TailCall(System.Object..ctor);
    }

    public UserActionSet(int id, string status)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

}
