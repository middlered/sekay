// Sekai.Mysekai.Timeline.PlayerEmoticonBehaviour
namespace Sekai.Mysekai.Timeline;

class PlayerEmoticonBehaviour
{
    public PlayerEmoticonBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    private AvatarEmoticonSpriteView CreateAvatarEmoticonSpriteView(Playable playable, bool isPlaySE = true)
    {
        // Generated implementations: 2, 276 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnityEngine.Playables.PlayableExtensions.GetGraph<__Il2CppFullySharedGenericStructType>(/* … */);
        UnityEngine.Playables.PlayableGraph.GetRootPlayable(/* … */);
        UnityEngine.Playables.PlayableExtensions.GetTime<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x21 == 0) goto B10;
        if (x0 == 0) goto B10;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B7;
        // cmp w11, w10
        if (ArmCondition.HS) goto B8;

    B7:
        goto B9;

    B8:
        // cmp x9, x8

    B9:
        Mysekai.Timeline.PlayerEmoticonBehaviour.CreateEffectObject(/* … */);
        return Result();

    B10:
        UnresolvedCall();
    }

    private void CreateEffectObject(PlayerEmoticonClip clip, Action<AvatarEmoticonSpriteView> callback, bool isPlaySE = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.Timeline.PlayerEmoticonBehaviour.GetBindingCharacter(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        // cmp w0, #0
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        return;

    B8:
        TailCall(Sekai.Mysekai.Timeline.PlayerEmoticonBehaviour.ShowPlayerEmoticon);
    }

    private PlayerAvatarView GetBindingCharacter()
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

    private PlayerAvatarView GetPlayerAvatarView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        Mysekai.Timeline.PlayerEmoticonBehaviour.GetBindingCharacter(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        // cmp w0, #0
        return Result();
    }

    public void Initialize(PlayerEmoticonTrack playerEmoticonTrack, PlayableDirector playableDirector)
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public override void OnBehaviourPause(Playable playable, FrameData info)
    {
        UnityEngine.Playables.PlayableBehaviour.OnBehaviourPause(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        UnityEngine.Playables.PlayableExtensions.GetTime<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x0 == 0) goto B6;
        Mysekai.AvatarEmoticonSpriteView.Dispose(/* … */);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Playables.PlayableBehaviour.OnBehaviourPlay(/* … */);
        Mysekai.Timeline.PlayerEmoticonBehaviour.CreateAvatarEmoticonSpriteView(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B14;
        UnityEngine.Component.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w9 == 0) goto B17;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B7:
        return;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B9:
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        if (x0 == 0) goto B14;
        UnityEngine.Transform.set_localRotation(/* … */);
        UnityEngine.Playables.PlayableExtensions.GetGraph<__Il2CppFullySharedGenericStructType>(/* … */);
        UnityEngine.Playables.PlayableGraph.GetRootPlayable(/* … */);
        UnityEngine.Playables.PlayableExtensions.GetTime<__Il2CppFullySharedGenericStructType>(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B6:
        if (w8 == 0) goto B10;
        _ = UnityEngine.Application.isPlaying;
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B8:
        Mysekai.Timeline.PlayerEmoticonBehaviour.SimulateSpriteEmoticonAnimation(/* … */);

    B9:
        UnityEngine.Playables.PlayableBehaviour.ProcessFrame(/* … */);
        return;

    B10:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B9;
    }

    private void ShowPlayerEmoticon(PlayerAvatarView playerAvatarView, PlayerEmoticonClip clip, Action<AvatarEmoticonSpriteView> callback, bool isPlaySE = true)
    {
        // Async MoveNext: 1156 bytes, 72 blocks, 25 conditional branches.
        // Async call: Sekai.Mysekai.EmoticonFactory.CreateEmoticonAsync x1
        // Async call: Sekai.Mysekai.PlayerAvatarView.ShowEmoticon x2
        // Async call: System.String.IsNullOrEmpty x1
        // Async call: UnityEngine.Application.get_isPlaying x1
        // Async call: UnityEngine.Camera.get_main x1
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 2, 1168 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void SimulateSpriteEmoticonAnimation(Playable playable)
    {
        // Generated implementations: 3, 300 bytes total.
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
        UnresolvedCall();

    B2:
        UnityEngine.Playables.PlayableExtensions.GetGraph<__Il2CppFullySharedGenericStructType>(/* … */);
        UnityEngine.Playables.PlayableGraph.GetRootPlayable(/* … */);
        UnityEngine.Playables.PlayableExtensions.GetTime<__Il2CppFullySharedGenericStructType>(/* … */);
        UnityEngine.Playables.PlayableExtensions.GetDuration<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x0 == 0) goto B53;
        _ = UnityEngine.Animator.runtimeAnimatorController;
        if (x0 == 0) goto B53;
        _ = UnityEngine.RuntimeAnimatorController.animationClips;
        if (w8 == 0) goto B7;
        if (x21 != 0) goto B11;
        goto B8;

    B7:
        UnresolvedCall();
        if (x21 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B14;
        if (x22 != 0) goto B18;
        goto B15;

    B14:
        UnresolvedCall();
        if (x22 != 0) goto B18;

    B15:
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B18:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B22;
        if (x23 == 0) goto B23;

    B20:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 != 0) goto B26;
        goto B53;

    B22:
        UnresolvedCall();
        if (x23 != 0) goto B20;

    B23:
        if (w9 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B53;

    B26:
        _ = UnityEngine.AnimationClip.length;
        // fcmp s8, s0
        if (ArmCondition.LS) goto B37;
        if (x23 == 0) goto B53;
        _ = UnityEngine.AnimationClip.length;
        // fcmp s8, s0
        if (ArmCondition.GE) goto B44;
        if (x22 == 0) goto B53;
        _ = UnityEngine.Object.name;
        if (x21 == 0) goto B53;
        UnityEngine.Animator.Play(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B53;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.IndexOf(/* … */);
        if (x20 == 0) goto B53;
        // cmp w0, w8
        if (ArmCondition.HS) goto B54;
        if (x8 == 0) goto B53;
        _ = UnityEngine.Component.gameObject;
        if (x19 == 0) goto B53;
        goto B52;

    B37:
        _ = UnityEngine.Object.name;
        if (x22 == 0) goto B53;
        UnityEngine.Animator.Play(/* … */);
        _ = UnityEngine.AnimationClip.length;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B53;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.IndexOf(/* … */);
        if (x20 == 0) goto B53;
        // cmp w0, w8
        if (ArmCondition.HS) goto B54;
        if (x8 == 0) goto B53;
        _ = UnityEngine.Component.gameObject;
        if (x19 == 0) goto B53;
        goto B51;

    B44:
        _ = UnityEngine.Object.name;
        if (x21 == 0) goto B53;
        UnityEngine.Animator.Play(/* … */);
        _ = UnityEngine.AnimationClip.length;
        _ = UnityEngine.AnimationClip.length;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B53;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.IndexOf(/* … */);
        if (x20 == 0) goto B53;
        // cmp w0, w8
        if (ArmCondition.HS) goto B54;
        if (x8 == 0) goto B53;
        _ = UnityEngine.Component.gameObject;
        if (x19 == 0) goto B53;

    B51:

    B52:
        UnityEngine.AnimationClip.SampleAnimation(/* … */);
        return;

    B53:
        UnresolvedCall();

    B54:
        UnresolvedCall();
    }

    private void TryClearEmoticon(Playable playable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        UnityEngine.Playables.PlayableExtensions.GetTime<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x0 == 0) goto B6;
        Mysekai.AvatarEmoticonSpriteView.Dispose(/* … */);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

}
