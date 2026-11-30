// Sekai.Mysekai.Timeline.MysekaiCharacterBehaviour<__Il2CppFullySharedGenericType>
namespace Sekai.Mysekai.Timeline;

class MysekaiCharacterBehaviour<__Il2CppFullySharedGenericType>
{
    public MysekaiCharacterBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public void Initialize(TClip clip, MysekaiCharacterTrackAsset<TClip>.State state)
    {
        // cmp w8, #0
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

    public override void PrepareFrame(Playable playable, FrameData info)
    {
        if (x0 == 0) goto B6;
        UnityEngine.Playables.PlayableBehaviour.PrepareFrame(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B6;
        if ((w9 & (1UL << 31)) != 0) goto B4;

    B4:
        Mysekai.Timeline.MysekaiCharacterTrackAsset.State<__Il2CppFullySharedGenericType>.OnProcessClip(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B7;
        return;

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

}
