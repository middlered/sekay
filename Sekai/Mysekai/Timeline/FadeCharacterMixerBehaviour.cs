// Sekai.Mysekai.Timeline.FadeCharacterMixerBehaviour
namespace Sekai.Mysekai.Timeline;

class FadeCharacterMixerBehaviour
{
    public FadeCharacterMixerBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public void Initialize(FadeCharacterTrack track)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        if (x0 == 0) goto B10;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x21 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        // Generated implementations: 2, 152 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnityEngine.Playables.PlayableBehaviour.ProcessFrame(/* … */);
        UnityEngine.Playables.PlayableExtensions.GetGraph<__Il2CppFullySharedGenericStructType>(/* … */);
        UnityEngine.Playables.PlayableGraph.GetRootPlayable(/* … */);
        UnityEngine.Playables.PlayableExtensions.GetTime<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x20 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B16;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.LastOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B17;
        // cmp w10, w9
        if (ArmCondition.LO) goto B18;
        // cmp x8, x1
        if (ArmCondition.NE) goto B18;
        if (x0 == 0) goto B17;
        _ = UnityEngine.AnimationCurve.keys;
        ImprovedLinq.LastOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        _ = UnityEngine.Keyframe.value;
        if (x0 == 0) goto B17;
        Mysekai.Timeline.FadeCharacterTrack.GetCurrentCharacter(/* … */);
        if (x0 == 0) goto B17;
        goto B15;

    B12:
        if (x0 == 0) goto B17;
        Mysekai.Timeline.FadeCharacterTrack.GetCurrentCharacter(/* … */);
        if (x0 == 0) goto B17;

    B15:
        Mysekai.NPCAvatarView.SetDitherAlpha(/* … */);

    B16:
        return;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
    }

    private void SetValue(float value)
    {
        if (x0 == 0) goto B3;
        Mysekai.Timeline.FadeCharacterTrack.GetCurrentCharacter(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.NPCAvatarView.SetDitherAlpha);

    B3:
        UnresolvedCall();
    }

}
