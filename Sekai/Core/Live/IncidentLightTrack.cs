// Sekai.Core.Live.IncidentLightTrack
namespace Sekai.Core.Live;

class IncidentLightTrack
{
    public IncidentLightTrack()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.Core.Live.PostEffectTrackBase<object, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericStructType>..ctor);
    }

}
