// Sekai.UserAccountData
namespace Sekai;

class UserAccountData
{
    public UserAccountData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public string get_Credential()
    {
        return Result();
    }

    public long get_UserId()
    {
        return Result();
    }

    public void set_Credential(string value)
    {
        TailCall(Unresolved);
    }

    public void set_UserId(long value)
    {
        return;
    }

}
