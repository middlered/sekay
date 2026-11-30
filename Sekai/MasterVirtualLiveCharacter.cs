// Sekai.MasterVirtualLiveCharacter
namespace Sekai;

class MasterVirtualLiveCharacter
{
    public MasterVirtualLiveCharacter()
    {
        TailCall(System.Object..ctor);
    }

    public void OnAfterDeserialize()
    {
        // cmp w8, #0
        return;
    }

    public void OnBeforeSerialize()
    {
        return;
    }

    public bool get_IsRelateSubGameCharacter()
    {
        return Result();
    }

    public VirtualLivePerformanceType get_VirtualLivePerformanceType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

    private void set_IsRelateSubGameCharacter(bool value)
    {
        return;
    }

}
