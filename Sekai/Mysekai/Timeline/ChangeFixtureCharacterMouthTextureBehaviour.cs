// Sekai.Mysekai.Timeline.ChangeFixtureCharacterMouthTextureBehaviour
namespace Sekai.Mysekai.Timeline;

class ChangeFixtureCharacterMouthTextureBehaviour
{
    public ChangeFixtureCharacterMouthTextureBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public void Initialize(ChangeFixtureCharacterMouthTextureClip clip, ChangeFixtureCharacterMouthTextureTrack track)
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B24:
        UnityEngine.Playables.PlayableBehaviour.OnBehaviourPlay(/* … */);
        if (x0 == 0) goto B21;
        Mysekai.Timeline.ChangeFixtureCharacterMouthTextureTrack.GetBindingObject(/* … */);
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B14;

    B5:
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B7:
        if (w8 == 0) goto B19;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.LogUtility.LogError(/* … */);
        return;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B5;

    B14:
        if (x8 == 0) goto B21;
        if (x20 == 0) goto B21;
        Mysekai.FixtureIdleAnimation.ChangeMouthOffset(/* … */);
        return;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B21:
        UnresolvedCall();
    }

}
