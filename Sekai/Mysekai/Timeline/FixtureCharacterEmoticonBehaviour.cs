// Sekai.Mysekai.Timeline.FixtureCharacterEmoticonBehaviour
namespace Sekai.Mysekai.Timeline;

class FixtureCharacterEmoticonBehaviour
{
    public FixtureCharacterEmoticonBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    private FixtureIdleAnimation GetBindingFixtureCharacter()
    {
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if (w8 == 0) goto B16;

    B14:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;

    B8:

    B9:
        return Result();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B5:
        if (x0 == 0) goto B11;
        UnityEngine.Playables.PlayableDirector.GetGenericBinding(/* … */);
        if (x0 == 0) goto B9;
        // cmp w11, w10
        if (ArmCondition.HS) goto B10;
        return Result();

    B10:
        // cmp x9, x8
        return Result();

    B11:
        UnresolvedCall();
    }

    private FixtureView GetFixture()
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();

    B13:
        Mysekai.Timeline.FixtureCharacterEmoticonBehaviour.GetBindingFixtureCharacter(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        if (x19 == 0) goto B10;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Object.op_Equality(/* … */);
        // cmp w0, #0

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public void Initialize(FixtureCharacterEmoticonTrack track, PlayableDirector playableDirector)
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private bool IsCurrentTargetClip(TimelineClip clip, float time)
    {
        // Generated implementations: 1, 108 bytes total.
        if (x1 == 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        // fcmp s0, s1
        if (ArmCondition.PL) goto B8;
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d0, d10
        if (ArmCondition.GT) goto B12;
        // fcmp d0, d10
        if (ArmCondition.MI) goto B9;

    B6:
        // fcmp d0, d10
        if (ArmCondition.PL) goto B14;

    B7:
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d0, d10
        return Result();

    B8:
        // fcmp d0, d10
        if (ArmCondition.PL) goto B6;

    B9:
        _ = UnityEngine.Timeline.TimelineClip.end;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        // fcmp s0, s1
        if (ArmCondition.PL) goto B13;

    B12:
        return Result();

    B13:
        // fcmp d0, d10
        if (ArmCondition.MI) goto B7;

    B14:
        return Result();

    B15:
        UnresolvedCall();
    }

    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        UnityEngine.Playables.PlayableBehaviour.OnBehaviourPlay(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    public override void OnPlayableDestroy(Playable playable)
    {
        UnityEngine.Playables.PlayableBehaviour.OnPlayableDestroy(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (x0 == 0) goto B6;
        Mysekai.FixtureView.DeleteEmoticon(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    private UniTask ShowEmoticon(Playable playable, bool isPlaySE = true)
    {
        // Async MoveNext: 1668 bytes, 100 blocks, 39 conditional branches.
        // Async call: CP.GameObjectUtility.IsNull<object> x1
        // Async call: Sekai.Mysekai.FixtureView.ShowEmoticonAsync x1
        // Async call: Sekai.Mysekai.Timeline.FixtureCharacterEmoticonBehaviour.GetFixture x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Async call: UnityEngine.Playables.PlayableExtensions.GetGraph<__Il2CppFullySharedGenericStructType> x1
        // Async call: UnityEngine.Playables.PlayableExtensions.GetTime<__Il2CppFullySharedGenericStructType> x1
        // Async call: UnityEngine.Playables.PlayableGraph.GetRootPlayable x1
        // Async call: UnityEngine.Timeline.TrackAsset.GetClips x1
        // Generated implementations: 3, 1708 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void TryClearEmoticon()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (x0 == 0) goto B6;
        Mysekai.FixtureView.DeleteEmoticon(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

}
