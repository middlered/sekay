// Sekai.Core.Live.LegacyDofTrack
namespace Sekai.Core.Live;

class LegacyDofTrack
{
    public LegacyDofTrack()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.Core.Live.PostEffectTrackBase<object, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericStructType>..ctor);
    }

}
