// Sekai.GachaTapWaitState
namespace Sekai;

class GachaTapWaitState
{
    static GachaTapWaitState()
    {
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
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B15;
        if (w8 == 0) goto B14;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B14;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B14;
        UnresolvedCall();
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B14;
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.LS) goto B14;
        UnresolvedCall();
        // cmp w8, #5
        if (ArmCondition.LS) goto B14;
        UnresolvedCall();
        // cmp w8, #6
        if (ArmCondition.LS) goto B14;
        UnresolvedCall();
        // tst w8, #0xfffffff8
        if (ArmCondition.EQ) goto B14;
        UnresolvedCall();
        // cmp w8, #8
        if (ArmCondition.LS) goto B14;
        UnresolvedCall();
        // cmp w8, #9
        if (ArmCondition.LS) goto B14;
        UnresolvedCall();
        TailCall(Unresolved);

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    public GachaTapWaitState(UserGachaSpinObtainPrize[] obtainPrize)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    private void BindTimeline()
    {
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
        if (x0 == 0) goto B57;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B57;
        // cmp w11, w10
        if (ArmCondition.LO) goto B57;
        // cmp x10, x9
        if (ArmCondition.NE) goto B57;
        CallIndirect(x9);
        if (x0 == 0) goto B57;
        if (x9 == 0) goto B77;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B79;
        if (ArmCondition.NE) goto B9;

    B77:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B14;
        goto B51;

    B79:
        CallIndirect(x9);
        if (x0 == 0) goto B51;

    B14:
        goto B16;

    B15:
        if (x20 == 0) goto B51;

    B16:
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        goto B22;

    B21:

    B22:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B39;
        if (x20 == 0) goto B53;
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        goto B30;

    B29:

    B30:
        CallIndirect(x9);
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        _ = UnityEngine.Playables.PlayableBinding.streamName;
        if (x20 == 0) goto B52;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        _ = UnityEngine.Playables.PlayableBinding.streamName;
        if (x20 == 0) goto B55;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        _ = UnityEngine.Playables.PlayableBinding.sourceObject;
        if (x21 == 0) goto B54;
        UnityEngine.Playables.PlayableDirector.SetGenericBinding(/* … */);
        goto B15;

    B39:
        if (x21 == 0) goto B47;

    B40:
        if (x9 == 0) goto B44;

    B42:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B45;
        if (ArmCondition.NE) goto B42;

    B44:
        UnresolvedCall();
        goto B46;

    B45:

    B46:
        CallIndirect(x8);

    B47:
        if (x20 != 0) goto B58;
        if (x0 == 0) goto B57;
        UnityEngine.Playables.PlayableDirector.set_time(/* … */);
        if (x0 == 0) goto B57;
        UnityEngine.Playables.PlayableDirector.Evaluate(/* … */);
        return;

    B51:
        UnresolvedCall();
        goto B56;

    B52:
        UnresolvedCall();
        goto B56;

    B53:
        UnresolvedCall();
        goto B56;

    B54:
        UnresolvedCall();
        goto B56;

    B55:
        UnresolvedCall();

    B56:

    B57:
        UnresolvedCall();

    B58:
        UnresolvedCall();
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;

    B72:
        // cmp w1, #1
        if (ArmCondition.NE) goto B75;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B40;
        goto B47;

    B75:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Click(ScreenLayerGachaAnimation controller)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        ScreenLayerGachaAnimation.SetTapToObjectActive(/* … */);
        if (x0 == 0) goto B7;
        CP.Timeline.LoopWaitTimeline.set_Trigger(/* … */);
        ScreenLayerGachaAnimation.NextState(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        SoundManager.PlaySEOneShot(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        TailCall(Sekai.SoundManager.SetValueToBGMAISAC);

    B7:
        UnresolvedCall();
    }

    private T DisableObject<T>(Transform transform, string objectName)
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x21 == 0) goto B11;
        UnityEngine.Transform.Find(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w8 == 0) goto B10;
        if (x20 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    public void Execute(ScreenLayerGachaAnimation controller)
    {
        return;
    }

    public void Exit(ScreenLayerGachaAnimation controller)
    {
        return;
    }

    public void Init(ScreenLayerGachaAnimation controller)
    {
        // Generated implementations: 1, 96 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B54;
        ScreenLayerGachaAnimation.SetTapToObjectActive(/* … */);
        if (x0 == 0) goto B54;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B54;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B54;
        UnityEngine.Transform.Find(/* … */);
        if (x0 == 0) goto B54;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B54;
        UnityEngine.Playables.PlayableDirector.Stop(/* … */);
        if (x0 == 0) goto B54;
        UnityEngine.Playables.PlayableDirector.set_playOnAwake(/* … */);
        if (x0 == 0) goto B54;
        UnityEngine.Playables.PlayableDirector.set_extrapolationMode(/* … */);
        if (x0 == 0) goto B54;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B54;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B54;
        UnityEngine.Transform.Find(/* … */);
        if (x0 == 0) goto B54;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B54;
        UnityEngine.Transform.Find(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B19;
        if (w8 == 0) goto B20;

    B17:
        Core.GraphicsUtility.CreateGlobalSpotLight(/* … */);
        if (x0 != 0) goto B21;
        goto B54;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B20:
        UnresolvedCall();
        Core.GraphicsUtility.CreateGlobalSpotLight(/* … */);
        if (x0 == 0) goto B54;

    B21:
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B54;
        // cmp w11, w10
        if (ArmCondition.LO) goto B54;
        // cmp x9, x8
        if (ArmCondition.NE) goto B54;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        if (x23 != 0) goto B30;
        if (w9 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B30:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B34;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B35;

    B32:
        if (x23 == 0) goto B54;
        goto B43;

    B34:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B32;

    B35:
        if (x8 == 0) goto B50;
        if ((w8 & (1UL << 0)) == 0) goto B51;

    B37:
        if (w8 == 0) goto B52;

    B38:
        if ((w8 & (1UL << 0)) != 0) goto B40;

    B39:
        UnresolvedCall();

    B40:
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        CP.LogUtility.LogError(/* … */);

    B43:
        GachaTapWaitState.SetupPrize(/* … */);
        GachaTapWaitState.SetupRaritySuggestion(/* … */);
        GachaTapWaitState.BindTimeline(/* … */);
        if (x0 == 0) goto B54;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B54;
        UnityEngine.Playables.PlayableDirector.Play(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B56;
        UnresolvedCall();

    B56:
        if (x0 == 0) goto B54;
        OutGameController.PlayBgm(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B54;
        SoundManager.SetValueToBGMAISAC(/* … */);
        return;

    B50:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B37;

    B51:
        UnresolvedCall();
        if (w8 != 0) goto B38;

    B52:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B39;
        goto B40;

    B54:
        UnresolvedCall();
    }

    private void ReplaceAnimationClip(IEnumerable<TrackAsset> tracks, string trackName, string clipName, string animationClipName)
    {
        // Generated implementations: 2, 92 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;
        goto B21;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B21;

    B7:
        if (x20 == 0) goto B22;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B21;
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;
        goto B21;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B21;

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B22;
        // cmp w11, w10
        if (ArmCondition.LO) goto B22;
        // cmp x9, x8
        if (ArmCondition.NE) goto B22;
        UnityEngine.Timeline.AnimationPlayableAsset.set_clip(/* … */);
        System.String.Concat(/* … */);
        if (w9 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnityEngine.Debug.Log(/* … */);

    B21:
        return;

    B22:
        UnresolvedCall();
    }

    private void ReplaceBindObject(Transform targetTrans, string trackName, string replacePath)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B6;
        UnityEngine.Transform.Find(/* … */);
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item);

    B6:
        UnresolvedCall();
    }

    private void ReplaceEmitEffect(IEnumerable<TrackAsset> tracks, string trackName, string clipName, string prefabName)
    {
        // Generated implementations: 2, 92 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B22;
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

    B22:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;
        goto B20;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

    B7:
        if (x20 == 0) goto B21;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B20;
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;
        goto B20;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

    B13:
        if (x8 == 0) goto B21;
        // cmp w12, w11
        if (ArmCondition.LO) goto B21;
        // cmp x10, x9
        if (ArmCondition.NE) goto B21;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        AssetBundleUtility.LoadGameObject(/* … */);
        if (x20 == 0) goto B21;
        UnresolvedCall();

    B20:
        return;

    B21:
        UnresolvedCall();
    }

    private void SetupBindObject(Transform targetTrans, string trackName, string prefabName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        AssetBundleUtility.LoadGameObject(/* … */);
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item);

    B8:
        UnresolvedCall();
    }

    private void SetupGlobalObject(Transform targetTrans)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.Core.GraphicsUtility.CreateGlobalSpotLight);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.Core.GraphicsUtility.CreateGlobalSpotLight);
    }

    private void SetupLightObject(Transform targetTrans)
    {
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
        GachaTapWaitState.DisableObject<object>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Core.GraphicsUtility.CreateDirectionalLight(/* … */);
        if (x0 == 0) goto B45;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B45;
        UnityEngine.Object.set_name(/* … */);
        _ = UnityEngine.Component.transform;
        if (x21 == 0) goto B45;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B45;
        _ = UnityEngine.Transform.position;
        if (x23 == 0) goto B45;
        UnityEngine.Transform.set_position(/* … */);
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B45;
        _ = UnityEngine.Transform.rotation;
        if (x23 == 0) goto B45;
        UnityEngine.Transform.set_rotation(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x23 == 0) goto B45;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B48;
        UnresolvedCall();

    B48:
        UnityEngine.Object.Destroy(/* … */);
        GachaTapWaitState.DisableObject<object>(/* … */);
        Core.GraphicsUtility.CreateAmbientLight(/* … */);
        if (x0 == 0) goto B45;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B45;
        UnityEngine.Object.set_name(/* … */);
        _ = UnityEngine.Component.transform;
        if (x21 == 0) goto B45;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B45;
        _ = UnityEngine.Transform.position;
        if (x23 == 0) goto B45;
        UnityEngine.Transform.set_position(/* … */);
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B45;
        _ = UnityEngine.Transform.rotation;
        if (x23 == 0) goto B45;
        UnityEngine.Transform.set_rotation(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x23 == 0) goto B45;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        _ = UnityEngine.Component.gameObject;
        UnityEngine.Object.Destroy(/* … */);

    B23:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        GachaTapWaitState.DisableObject<object>(/* … */);
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        Core.GraphicsUtility.CreateCharacterAmbientLight(/* … */);
        if (x0 == 0) goto B45;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B45;
        UnityEngine.Object.set_name(/* … */);
        _ = UnityEngine.Component.transform;
        if (x22 == 0) goto B45;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B45;
        _ = UnityEngine.Transform.position;
        if (x24 == 0) goto B45;
        UnityEngine.Transform.set_position(/* … */);
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B45;
        _ = UnityEngine.Transform.rotation;
        if (x24 == 0) goto B45;
        UnityEngine.Transform.set_rotation(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x24 == 0) goto B45;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B51;
        UnresolvedCall();

    B51:
        UnityEngine.Object.Destroy(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        GachaTapWaitState.DisableObject<object>(/* … */);
        Core.GraphicsUtility.CreateCharacterRimLight(/* … */);
        if (x0 == 0) goto B45;
        Core.SekaiCharacterRimLight.Setup(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B45;
        UnityEngine.Object.set_name(/* … */);
        _ = UnityEngine.Component.transform;
        if (x23 == 0) goto B45;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B45;
        _ = UnityEngine.Transform.position;
        if (x24 == 0) goto B45;
        UnityEngine.Transform.set_position(/* … */);
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B45;
        _ = UnityEngine.Transform.rotation;
        if (x24 == 0) goto B45;
        UnityEngine.Transform.set_rotation(/* … */);
        _ = UnityEngine.Component.gameObject;
        UnityEngine.Object.Destroy(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x23 == 0) goto B45;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w8, w28
        if (ArmCondition.HI) goto B23;
        return;

    B45:
        UnresolvedCall();
    }

    private void SetupPrize(Transform rootTransform)
    {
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x23 == 0) goto B34;
        if (x21 == 0) goto B11;
        // cmp w8, #1
        if (x20 == 0) goto B31;
        if (ArmCondition.LT) goto B12;

    B38:
        UnityEngine.Transform.Find(/* … */);
        CP.GameObjectUtility.DestroyInTransform(/* … */);
        UnresolvedCall();
        // cmp x25, x8
        if (ArmCondition.LT) goto B38;
        goto B12;

    B11:
        // cmp w8, #0
        if (ArmCondition.GT) goto B34;

    B12:
        if (x8 == 0) goto B33;
        if (x20 == 0) goto B34;
        // cmp w9, w10
        if (ArmCondition.LT) goto B33;
        goto B17;

    B16:
        if (x8 == 0) goto B34;

    B17:
        // cmp w21, w9
        if (ArmCondition.GE) goto B33;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B34;
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B34;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B34;
        // cmp w9, #4
        // cmp w8, #3
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        AssetBundleUtility.LoadGameObject(/* … */);
        if (w8 == 0) goto B28;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B29;

    B26:
        // cmp w8, w9
        if (ArmCondition.LE) goto B16;
        goto B30;

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B26;

    B29:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CP.GameObjectUtility.Instantiate(/* … */);
        // cmp w8, w9
        if (ArmCondition.LE) goto B16;

    B30:
        goto B16;

    B31:
        if (ArmCondition.GE) goto B35;
        if (x8 != 0) goto B34;

    B33:
        return;

    B34:
        UnresolvedCall();

    B35:
        UnityEngine.Transform.Find(/* … */);
        CP.GameObjectUtility.DestroyInTransform(/* … */);
        UnresolvedCall();
    }

    private void SetupRaritySuggestion(IEnumerable<TrackAsset> tracks)
    {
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B82;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B82;
        UnityEngine.Transform.Find(/* … */);
        if (x0 == 0) goto B82;
        UnityEngine.Transform.GetEnumerator(/* … */);

    B6:
        if (x22 == 0) goto B77;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        goto B13;

    B12:

    B13:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        if (x22 == 0) goto B78;
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        goto B21;

    B20:

    B21:
        CallIndirect(x8);
        if (x0 == 0) goto B80;
        // cmp w10, w9
        if (ArmCondition.LO) goto B76;
        // cmp x8, x1
        if (ArmCondition.NE) goto B76;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B79;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B6;

    B26:
        UnresolvedCall();
        if (x0 == 0) goto B34;

    B94:
        if (x9 == 0) goto B95;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B95:
        UnresolvedCall();
        goto B96;

    B32:

    B96:
        CallIndirect(x9);

    B34:
        if (x22 != 0) goto B83;
        UnityEngine.Random.Range(/* … */);
        // cmp w9, #2
        if (ArmCondition.LO) goto B98;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B41;
        // cmp w8, #3
        if (ArmCondition.NE) goto B43;
        goto B99;

    B98:
        // cmp w0, w8
        if (ArmCondition.LE) goto B42;
        goto B99;

    B41:
        goto B99;

    B42:
        goto B99;

    B43:

    B99:
        GachaTapWaitState.ReplaceBindObject(/* … */);
        GachaTapWaitState.ReplaceBindObject(/* … */);
        if (x0 == 0) goto B82;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B82;
        UnityEngine.Transform.Find(/* … */);
        if (w8 == 0) goto B49;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B50;
        goto B59;

    B49:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B59;

    B50:
        if (x21 == 0) goto B82;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B54;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B55;
        goto B59;

    B54:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B59;

    B55:
        if (w8 != 0) goto B57;
        UnresolvedCall();

    B57:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (w8 == 0) goto B64;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B65;

    B59:
        // cmp w9, #2
        if (ArmCondition.LO) goto B70;

    B60:
        // cmp w8, #3
        if (ArmCondition.EQ) goto B101;
        // cmp w8, #2
        if (ArmCondition.NE) goto B109;
        goto B74;

    B101:
        goto B107;

    B64:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B59;

    B65:
        if (x21 == 0) goto B82;
        _ = UnityEngine.Renderer.sharedMaterial;
        if (w9 != 0) goto B104;
        UnresolvedCall();

    B104:
        if (x0 == 0) goto B82;
        UnityEngine.Material.SetTexture(/* … */);
        // cmp w9, #2
        if (ArmCondition.HS) goto B60;

    B70:
        // cmp w9, #3
        if (ArmCondition.NE) goto B108;

    B107:
        goto B109;

    B108:
        // cmp w8, #4
        if (ArmCondition.NE) goto B109;

    B74:

    B109:
        GachaTapWaitState.ReplaceEmitEffect(/* … */);
        GachaTapWaitState.ReplaceAnimationClip(/* … */);
        return;

    B76:
        UnresolvedCall();
        goto B81;

    B77:
        UnresolvedCall();
        goto B81;

    B78:
        UnresolvedCall();
        goto B81;

    B79:
        UnresolvedCall();
        goto B81;

    B80:
        UnresolvedCall();

    B81:

    B82:
        UnresolvedCall();

    B83:
        UnresolvedCall();
        goto B110;
        goto B110;
        goto B110;
        goto B110;
        goto B110;
        goto B110;

    B110:
        // cmp w1, #1
        if (ArmCondition.NE) goto B112;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B94;
        goto B34;

    B112:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool get_IsEnableSkip()
    {
        return Result();
    }

}
