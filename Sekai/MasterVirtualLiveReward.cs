// Sekai.MasterVirtualLiveReward
namespace Sekai;

class MasterVirtualLiveReward
{
    public MasterVirtualLiveReward()
    {
        TailCall(System.Object..ctor);
    }

    public VirtualLiveType get_VirtualLiveType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
