// Sekai.MasterStreamingLiveSetlist
namespace Sekai;

class MasterStreamingLiveSetlist
{
    public MasterStreamingLiveSetlist()
    {
        TailCall(System.Object..ctor);
    }

    public VirtualLiveSetlistType get_VirtualLiveSetlistType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
