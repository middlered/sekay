// Sekai.Mysekai.Timeline.MysekaiCharacterTrackAsset<__Il2CppFullySharedGenericType>
namespace Sekai.Mysekai.Timeline;

class MysekaiCharacterTrackAsset<__Il2CppFullySharedGenericType>
{
    public MysekaiCharacterTrackAsset()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<Mysekai.Timeline.MysekaiCharacterTrackAsset.State<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B6;
        TailCall(UnityEngine.Timeline.TrackAsset..ctor);

    B6:
        UnresolvedCall();
        TailCall(UnityEngine.Timeline.TrackAsset..ctor);
    }

}
