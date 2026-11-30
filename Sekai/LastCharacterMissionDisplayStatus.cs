// Sekai.LastCharacterMissionDisplayStatus
namespace Sekai;

class LastCharacterMissionDisplayStatus
{
    public LastCharacterMissionDisplayStatus()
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

    public Dictionary<int, LastMissionDisplayStatus> get_LastCharacterMissionDisplayStatusByCharacter()
    {
        return Result();
    }

    public void set_LastCharacterMissionDisplayStatusByCharacter(Dictionary<int, LastMissionDisplayStatus> value)
    {
        TailCall(Unresolved);
    }

}
