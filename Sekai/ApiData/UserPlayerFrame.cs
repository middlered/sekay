// Sekai.ApiData.UserPlayerFrame
namespace Sekai.ApiData;

class UserPlayerFrame
{
    public UserPlayerFrame()
    {
        TailCall(System.Object..ctor);
    }

    public void InitPlayerFrameAttachStatus()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return;
    }

    public void OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return;
    }

    public void OnBeforeSerialize()
    {
        return;
    }

    public PlayerFrameAttachStatus get_PlayerFrameAttachStatus()
    {
        return Result();
    }

    private void set_PlayerFrameAttachStatus(PlayerFrameAttachStatus value)
    {
        return;
    }

}
