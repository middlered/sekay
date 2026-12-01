// Sekai.Mysekai.Timeline.ChangeIKTargetBehaviour
namespace Sekai.Mysekai.Timeline;

class ChangeIKTargetBehaviour
{
    public ChangeIKTargetBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void OnBehaviourPause(Playable playable, FrameData info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        Mysekai.Timeline.ChangeIKTargetTrack.GetBindingCharacter(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        if (x0 == 0) goto B13;
        Mysekai.NPCAvatarView.SetCharacterIsEnableIK(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B13;
        Mysekai.NPCAvatarView.SetCharacterIsEnableIK(/* … */);
        if (x20 == 0) goto B13;
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.SetIKTarget);

    B13:
        UnresolvedCall();
    }

    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        // Generated implementations: 1, 100 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (x0 == 0) goto B27;
        Mysekai.Timeline.ChangeIKTargetTrack.GetBindingCharacter(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B23;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;

    B7:
        if (x0 == 0) goto B27;
        Mysekai.NPCAvatarView.SetCharacterIsEnableIK(/* … */);
        UnityEngine.Playables.PlayableExtensions.GetGraph<__Il2CppFullySharedGenericStructType>(/* … */);
        UnityEngine.Playables.PlayableGraph.GetRootPlayable(/* … */);
        UnityEngine.Playables.PlayableExtensions.GetTime<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x21 == 0) goto B27;
        if (x0 == 0) goto B27;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B13;
        // cmp w12, w11
        if (ArmCondition.HS) goto B16;

    B13:
        if (w8 == 0) goto B17;

    B14:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        goto B23;

    B16:
        // cmp x10, x9
        if (w8 != 0) goto B14;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;

    B18:
        if (x21 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.GT) goto B31;
        if (w8 == 0) goto B21;
        // cmp w8, #1
        if (ArmCondition.NE) goto B23;
        Mysekai.Timeline.ChangeIKTargetBehaviour.SetIKTargetIfCharacter(/* … */);
        goto B23;

    B21:
        if (x0 == 0) goto B27;
        Mysekai.NPCAvatarView.SetCharaIKTarget(/* … */);

    B23:
        return;

    B31:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B25;
        // cmp w8, #3
        if (ArmCondition.NE) goto B23;
        Mysekai.Timeline.ChangeIKTargetBehaviour.SetIKTargetIfGameObject(/* … */);
        goto B23;

    B25:
        Mysekai.Timeline.ChangeIKTargetBehaviour.SetIKTargetIfPlayer(/* … */);
        goto B23;

    B27:
        UnresolvedCall();
    }

    private void SetIKTargetIfCharacter(ChangeIKTargetClip clip)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B8;
        if (x0 == 0) goto B9;
        Mysekai.NPCAvatarView.SetCharacterIsEnableIK(/* … */);
        Mysekai.NPCAvatarPresenter.GetViewTransform(/* … */);
        if (x19 == 0) goto B9;
        TailCall(Sekai.Mysekai.NPCAvatarView.SetCharaIKTarget);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void SetIKTargetIfGameObject(ChangeIKTargetClip clip)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B15;
        UnityEngine.PropertyName.op_Implicit(/* … */);
        UnityEngine.PropertyName.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return;

    B5:
        if (x8 == 0) goto B15;
        UnityEngine.ExposedReference<object>.Resolve(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Object.op_Equality(/* … */);
        if (w8 == 0) goto B11;
        if (x0 == 0) goto B15;
        TailCall(Sekai.Mysekai.NPCAvatarView.SetCharaIKTarget);

    B11:
        if (x0 == 0) goto B15;
        Mysekai.NPCAvatarView.SetCharacterIsEnableIK(/* … */);
        if (x20 == 0) goto B15;
        _ = UnityEngine.GameObject.transform;
        if (x19 == 0) goto B15;
        TailCall(Sekai.Mysekai.NPCAvatarView.SetCharaIKTarget);

    B15:
        UnresolvedCall();
    }

    private void SetIKTargetIfNone(ChangeIKTargetClip clip)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.NPCAvatarView.SetCharaIKTarget);

    B5:
        UnresolvedCall();
    }

    private void SetIKTargetIfPlayer(ChangeIKTargetClip clip)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        if (x20 == 0) goto B7;
        if (x0 == 0) goto B8;
        Mysekai.NPCAvatarView.SetCharacterIsEnableIK(/* … */);
        Mysekai.PlayerAvatarPresenter.GetViewTransform(/* … */);
        if (x19 == 0) goto B8;
        TailCall(Sekai.Mysekai.NPCAvatarView.SetCharaIKTarget);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void SetTrack(ChangeIKTargetTrack track)
    {
        TailCall(Unresolved);
    }

}
