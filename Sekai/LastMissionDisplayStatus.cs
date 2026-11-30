// Sekai.LastMissionDisplayStatus
namespace Sekai;

class LastMissionDisplayStatus
{
    public LastMissionDisplayStatus()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public Dictionary<int, int> get_DisplayStatus()
    {
        return Result();
    }

    public void set_DisplayStatus(Dictionary<int, int> value)
    {
        TailCall(Unresolved);
    }

}
