// Sekai.ScreenLayerGachaAnimation
namespace Sekai;

class ScreenLayerGachaAnimation
{
    static ScreenLayerGachaAnimation()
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.KeyValuePair<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B11;
        if (w8 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.KeyValuePair<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B10;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.KeyValuePair<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #2
        if (ArmCondition.LS) goto B10;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.KeyValuePair<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B10;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.KeyValuePair<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #4
        if (ArmCondition.LS) goto B10;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.KeyValuePair<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #5
        if (ArmCondition.LS) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    public ScreenLayerGachaAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer..ctor);
    }

    protected override void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayer.Awake(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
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

    private Queue<IGachaState> CreateState()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<GachaTapWaitState>(/* … */);
        if (x19 == 0) goto B10;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);
        UnresolvedCall();
        CallConstructor<GachaSpawnAnimationState>(/* … */);
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);
        if (x8 == 0) goto B10;
        if (x23 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B8:
        UnresolvedCall();
        CallConstructor<GachaDisplayState>(/* … */);
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);
        // cmp x24, x8
        if (ArmCondition.LT) goto B8;

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    private bool DequeueNext(out IGachaState nextState)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B25;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Dequeue(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B23;

    B5:
        if (x21 == 0) goto B25;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        goto B23;

    B12:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B23;

    B13:
        if (x21 == 0) goto B25;
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B21;
        goto B25;

    B20:
        CallIndirect(x8);
        if (x0 == 0) goto B25;

    B21:
        if (w8 == 0) goto B24;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Dequeue(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B5;

    B23:
        return Result();

    B24:
        return Result();

    B25:
        UnresolvedCall();
    }

    private void ExecuteBackKey()
    {
        UnityEngine.Input.GetKeyDown(/* … */);
        if (w0 == 0) goto B2;
        TailCall(Sekai.ScreenLayerGachaAnimation.OnClickSkipButton);

    B2:
        return;
    }

    private void Load()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        ScreenLayerGachaAnimation.Release(/* … */);
        if (x8 == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B16;

    B4:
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
        ScreenLayerGachaAnimation.Release(/* … */);
        if (x8 != 0) goto B2;

    B5:
        ScreenLayerGachaAnimation.CreateState(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B16;

    B6:
        if (x20 == 0) goto B84;
        // cmp w8, #1
        if (ArmCondition.LT) goto B16;
        goto B10;

    B9:
        // cmp w21, w8
        if (ArmCondition.GE) goto B16;

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x24 == 0) goto B84;
        if (x8 == 0) goto B84;
        if (x0 == 0) goto B84;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B84;
        // cmp w8, w9
        if (ArmCondition.LE) goto B9;
        goto B9;

    B16:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        AssetBundleNames.GetGachaSEBundleName(/* … */);
        if (x20 == 0) goto B84;
        SoundManager.LoadSoundBundle(/* … */);
        ScreenLayerGachaAnimation.LoadMainTimeline(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B84;
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B89;
        UnresolvedCall();

    B89:
        if (x0 == 0) goto B84;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B84;
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B93;
        UnresolvedCall();

    B93:
        if (x0 == 0) goto B84;
        UnityEngine.Transform.set_position(/* … */);
        if (x0 == 0) goto B84;
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B96;
        UnresolvedCall();

    B96:
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (x21 == 0) goto B84;
        UnityEngine.Transform.set_rotation(/* … */);
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        if (x22 == 0) goto B84;
        // cmp w8, #1
        if (ArmCondition.LT) goto B57;

    B36:
        if ((w9 & (1UL << 0)) != 0) goto B98;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B40;
        goto B41;

    B98:
        if ((w9 & (1UL << 0)) != 0) goto B41;

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B100;
        UnresolvedCall();

    B100:
        AssetBundleUtility.LoadGameObject(/* … */);
        if (x0 == 0) goto B84;
        _ = UnityEngine.GameObject.transform;
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B84;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B84;
        // cmp w8, #1
        if (ArmCondition.LT) goto B50;

    B48:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B84;
        UnresolvedCall();
        // cmp w20, w8
        if (ArmCondition.LT) goto B48;

    B50:
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B101;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B54;
        goto B55;

    B101:
        if ((w9 & (1UL << 0)) != 0) goto B55;

    B54:
        UnresolvedCall();

    B55:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B84;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp x26, x8
        if (ArmCondition.LT) goto B36;

    B57:
        UnityEngine.Resources.Load<object>(/* … */);
        if (x21 == 0) goto B84;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        UnityEngine.Resources.Load<object>(/* … */);
        if (x21 == 0) goto B84;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        UnityEngine.LayerMask.NameToLayer(/* … */);
        CP.GameObjectUtility.ChangeLayer(/* … */);
        if (x0 == 0) goto B84;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B84;

    B62:
        // cmp w22, w9
        if (ArmCondition.GE) goto B85;
        if (x0 == 0) goto B84;
        UnityEngine.Camera.set_cullingMask(/* … */);
        if (x8 == 0) goto B84;
        // cmp w22, w9
        if (ArmCondition.HS) goto B86;
        if (x0 == 0) goto B84;
        _ = UnityEngine.Camera.fieldOfView;
        if (x8 == 0) goto B84;
        // cmp w22, w9
        if (ArmCondition.HS) goto B86;
        if (w8 != 0) goto B71;
        UnresolvedCall();

    B71:
        Core.SekaiCameraAspect.CalculateVerticalFov(/* … */);
        if (x21 == 0) goto B84;
        UnityEngine.Camera.set_fieldOfView(/* … */);
        if (x8 == 0) goto B84;
        // cmp w22, w9
        if (ArmCondition.HS) goto B86;
        if (x0 == 0) goto B84;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B84;
        _ = UnityEngine.Transform.position;
        if (x8 == 0) goto B84;
        // cmp w22, w9
        if (ArmCondition.HS) goto B86;
        if (x0 == 0) goto B84;
        _ = UnityEngine.Camera.fieldOfView;
        CP.CameraAspectUtility.CalculateVerticalPositionOffset(/* … */);
        if (x8 == 0) goto B84;
        // cmp w22, w9
        if (ArmCondition.HS) goto B86;
        if (x0 == 0) goto B84;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B84;
        UnityEngine.Transform.set_position(/* … */);
        if (x8 != 0) goto B62;

    B84:
        UnresolvedCall();

    B85:
        return;

    B86:
        UnresolvedCall();
    }

    private void LoadMainTimeline()
    {
        // Generated implementations: 1, 204 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x21 == 0) goto B7;

    B3:
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B10;
        goto B65;

    B5:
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x21 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B65;

    B10:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B66;
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B70;
        UnresolvedCall();

    B70:
        if (x0 == 0) goto B66;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B66;
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B74;
        UnresolvedCall();

    B74:
        if (x0 == 0) goto B66;
        UnityEngine.Transform.set_position(/* … */);
        if (x0 == 0) goto B66;
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B77;
        UnresolvedCall();

    B77:
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (x21 == 0) goto B66;
        UnityEngine.Transform.set_rotation(/* … */);
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        AssetBundleUtility.LoadGameObject(/* … */);
        if (x0 == 0) goto B66;
        _ = UnityEngine.GameObject.transform;
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B66;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B66;
        UnityEngine.Transform.Find(/* … */);
        if (x0 == 0) goto B66;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B66;
        UnityEngine.Playables.PlayableDirector.set_playOnAwake(/* … */);
        if (x0 == 0) goto B66;
        UnityEngine.Playables.PlayableDirector.Stop(/* … */);
        if (x0 == 0) goto B66;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B66;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B66;
        Live.LiveEffectTimelineManager.Setup(/* … */);
        if (x0 == 0) goto B66;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        AssetBundleUtility.LoadAsset<object>(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityEvent>(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x23 == 0) goto B66;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x22 == 0) goto B66;
        UnityEngine.Timeline.SignalReceiver.AddReaction(/* … */);
        AssetBundleUtility.LoadAsset<object>(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityEvent>(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        UnityEngine.Timeline.SignalReceiver.AddReaction(/* … */);
        if (x0 == 0) goto B66;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B66;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B41;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B42;
        goto B52;

    B41:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B52;

    B42:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B66;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B66;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        UnresolvedCall();
        if (x26 == 0) goto B66;
        _ = MasterGameCharacterUnit.SkinColor;
        if (x24 == 0) goto B66;
        if (w8 == 0) goto B67;
        _ = MasterGameCharacterUnit.SkinShadowColor1;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B67;
        _ = MasterGameCharacterUnit.SkinShadowColor2;
        // cmp w8, #2
        if (ArmCondition.LS) goto B67;
        UnresolvedCall();
        CallConstructor<Live.CharacterSetupSignals>(/* … */);
        if (x25 == 0) goto B66;
        UnresolvedCall();
        CallConstructor<Scripts.Live.Common.CharacterLightData>(/* … */);
        if (x22 == 0) goto B66;
        Core.CharacterModel.Setup(/* … */);

    B52:
        if (x0 == 0) goto B66;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnityEngine.LayerMask.NameToLayer(/* … */);
        UnityEngine.Rendering.Universal.CameraExtensions.GetUniversalAdditionalCameraData(/* … */);
        if (x0 == 0) goto B66;
        UnresolvedCall();
        CallConstructor<GachaCameraNode>(/* … */);
        UnresolvedCall();
        _ = UnityEngine.GameObject.transform;
        if (x23 == 0) goto B66;
        CallIndirect(x9);
        if (x19 == 0) goto B66;
        _ = UnityEngine.Camera.depth;
        UnityEngine.Camera.set_depth(/* … */);
        if (x0 == 0) goto B66;
        UnityEngine.Camera.set_cullingMask(/* … */);
        if (x0 == 0) goto B66;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B61;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B62;
        goto B65;

    B61:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B65;

    B62:
        if (w8 != 0) goto B64;
        UnresolvedCall();

    B64:
        UnityEngine.Object.Destroy(/* … */);

    B65:
        return;

    B66:
        UnresolvedCall();

    B67:
        UnresolvedCall();
    }

    public void NextState()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B32;
        // cmp w8, #1
        if (ArmCondition.LT) goto B32;
        if (x21 == 0) goto B12;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        goto B11;

    B10:

    B11:
        CallIndirect(x8);

    B12:
        ScreenLayerGachaAnimation.DequeueNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if (x20 == 0) goto B23;
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        goto B21;

    B19:
        ScreenLayerGachaAnimation.OnFinished(/* … */);
        goto B22;

    B20:

    B21:
        CallIndirect(x8);

    B22:
        return;

    B23:
        UnresolvedCall();
        goto B34;
        goto B27;
        goto B27;
        goto B27;

    B27:
        // cmp w1, #1
        if (ArmCondition.NE) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnityEngine.Debug.LogError(/* … */);

    B32:
        TailCall(Sekai.ScreenLayerGachaAnimation.OnFinished);

    B33:
        UnresolvedCall();
        UnresolvedCall();

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        ScreenLayer.ScreenBootDone(/* … */);
        if (w8 == 0) goto B5;

    B2:
        Core.Rendering.RenderConfig.DestroySekaiRenderers(/* … */);
        if (x8 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        ScreenLayer.ScreenBootDone(/* … */);
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Core.Rendering.RenderConfig.DestroySekaiRenderers(/* … */);
        if (x8 == 0) goto B10;

    B6:
        if (x0 == 0) goto B10;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.Events.UnityEventBase.RemoveAllListeners);

    B10:
        UnresolvedCall();
    }

    public void OnChangeTimelineBGM()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.SoundManager.SetValueToBGMAISAC);

    B4:
        UnresolvedCall();
    }

    private void OnClickScreenButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        TailJumpIndirect(x3);

    B8:
        return;

    B9:
        TailJumpIndirect(x3);
    }

    private void OnClickSkipButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        SoundManager.PlaySEOneShot(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        SoundManager.StopSEAll(/* … */);
        TailCall(Sekai.ScreenLayerGachaAnimation.NextState);

    B6:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
    {
        ScreenLayerGachaAnimation.Release(/* … */);
        ScreenLayerGachaAnimation.Unload(/* … */);
        // cmp w8, #0x1b
        if (ArmCondition.NE) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x0 == 0) goto B6;
        TailCall(Sekai.OutGameController.PlayBgm);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        // Async MoveNext: 1208 bytes, 69 blocks, 26 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.ScreenLayerGachaAnimation.NextState x1
        // Async call: Sekai.ScreenManager.WhiteIn x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Events.UnityAction..ctor x2
        // Async call: UnityEngine.Events.UnityEvent.AddListener x2
        // Generated implementations: 3, 1360 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnFinished()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B21;
        ScreenManager.ActiveArea(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w9 == 0) goto B17;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B21;
        ScreenManager.ChangeUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B21;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B16;
        ScreenLayerGachaResult.SetData(/* … */);

    B16:
        return;

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B21;
        ScreenManager.RemoveScreen(/* … */);
        return;

    B21:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        // Async MoveNext: 580 bytes, 33 blocks, 11 conditional branches.
        // Async call: Sekai.ScreenLayerGachaAnimation.Load x1
        // Async call: Sekai.ScreenLayerGachaAnimation.OnFinished x1
        // Async call: Sekai.ScreenLayerGachaAnimation.UpdateRenderTarget x1
        // Async call: Sekai.ScreenManager.EnableRenderArea x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: SekaiCharacterReflectionOffSettings.Clear x1
        // Async call: UnityEngine.Debug.LogError x1
        // Generated implementations: 2, 592 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnPlayAnimationSE(string cueName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B4:
        UnresolvedCall();
    }

    public void OnPlayTimelineSE()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // cmp w19, #4
        if (ArmCondition.NE) goto B5;
        if (x0 == 0) goto B8;
        goto B7;

    B5:
        if (x0 == 0) goto B8;

    B7:
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B8:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B16;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        ScreenManager.HideBackground(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        ScreenManager.ActiveArea(/* … */);
        if (x20 == 0) goto B10;
        ScreenLayerInsertNoti.CancelFriendNotice(/* … */);

    B10:
        // cmp w8, #0x1b
        if (ArmCondition.NE) goto B15;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        TailCall(Sekai.ScreenManager.ShowBackground);

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    private void Release()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B8;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        if (x0 == 0) goto B41;
        UnityEngine.RenderTexture.Release(/* … */);
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B27;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B11;

    B10:
        UnityEngine.Object.Destroy(/* … */);

    B11:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if ((w9 & (1UL << 0)) != 0) goto B47;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B47:
        if ((w9 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B48:
        if ((w9 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B10;
        UnresolvedCall();
        goto B10;

    B24:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B25:
        if (x0 == 0) goto B41;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);

    B27:
        if (w8 == 0) goto B32;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B49;

    B29:
        if (w8 == 0) goto B36;

    B30:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B52;
        goto B40;

    B32:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;

    B49:
        if (w9 != 0) goto B51;
        UnresolvedCall();

    B51:
        UnityEngine.Object.Destroy(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B30;

    B36:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B40;

    B52:
        if (w9 != 0) goto B54;
        UnresolvedCall();

    B54:
        UnityEngine.Object.Destroy(/* … */);
        UnresolvedCall();

    B40:
        return;

    B41:
        UnresolvedCall();
        goto B43;
        goto B43;

    B43:
        // cmp w1, #1
        if (ArmCondition.NE) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B25;
        UnresolvedCall();

    B46:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetData(Queue<IGachaState> states, MenuScreenType nextScreenType = (MenuScreenType)0)
    {
        UnresolvedCall();
        return;
    }

    public void SetData(ScreenLayerGachaAnimation.DataShip data, MenuScreenType nextScreenType = (MenuScreenType)0)
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void SetTapToObjectActive(bool isActive)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    private void Unload()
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleNames.GetGachaEffectAssetBundlelName(/* … */);
        if (x20 == 0) goto B31;
        AssetManager.DisposeImmediate(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        AssetManager.DisposeImmediate(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        AssetManager.DisposeImmediate(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        AssetManager.DisposeImmediate(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        AssetManager.DisposeImmediate(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        AssetManager.DisposeImmediate(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        SoundManager.UnloadSoundBundle(/* … */);
        if (x0 == 0) goto B13;
        CallIndirect(x9);

    B13:
        if (x0 == 0) goto B31;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B15:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B27;
        if ((w9 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B37:
        if ((w9 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B38:
        if ((w9 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Resources.UnloadAsset(/* … */);
        goto B15;

    B27:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B28:
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        Core.Rendering.RenderConfig.DestroySekaiRenderers(/* … */);
        return;

    B31:
        UnresolvedCall();
        goto B39;
        goto B39;

    B39:
        // cmp w1, #1
        if (ArmCondition.NE) goto B42;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B28;
        UnresolvedCall();

    B42:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = UnityEngine.Time.realtimeSinceStartup;
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B18;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B18;
        _ = UnityEngine.RectTransform.rect;
        // fcmp s8, s0
        if (ArmCondition.EQ) goto B9;
        ScreenLayerGachaAnimation.UpdateRenderTarget(/* … */);

    B9:
        if (x20 == 0) goto B15;
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        goto B17;

    B15:
        return;

    B16:

    B17:
        TailJumpIndirect(x3);

    B18:
        UnresolvedCall();
    }

    private void UpdateRenderTarget()
    {
        // Generated implementations: 1, 204 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B16;
        if (w8 == 0) goto B17;

    B2:
        if (x21 == 0) goto B18;

    B3:
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B21;

    B4:
        if (x0 == 0) goto B28;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B28;
        _ = UnityEngine.RectTransform.rect;
        if (w8 == 0) goto B24;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B25;

    B8:
        if (w8 == 0) goto B27;

    B9:
        Live.LiveConfig.GetRenderTextureSize(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.RenderTexture>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B28;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x8 == 0) goto B28;

    B12:
        // cmp w20, w9
        if (ArmCondition.GE) goto B22;
        if (x0 == 0) goto B28;
        UnityEngine.Camera.set_targetTexture(/* … */);
        if (x8 != 0) goto B12;

    B28:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B17:
        UnresolvedCall();
        if (x21 != 0) goto B3;

    B18:
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B4;

    B21:
        return;

    B22:
        Core.Setup3DUtility.SetupCameraUtility.SetMainCameraRenderTexture(/* … */);
        if (x0 == 0) goto B28;
        GachaCameraNode.OnLoadCameraObject(/* … */);
        TailCall(Sekai.ScreenLayerGachaAnimation.BindTimeline);

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B25:
        if (x0 == 0) goto B28;
        UnityEngine.RenderTexture.Release(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B27:
        UnresolvedCall();
        goto B9;
    }

    public Dictionary<EffectType, GameObject> get_Effects()
    {
        return Result();
    }

    public Dictionary<TextType, Material> get_LoadedMaterial()
    {
        return Result();
    }

    public void set_Effects(Dictionary<EffectType, GameObject> value)
    {
        TailCall(Unresolved);
    }

    private void set_LoadedMaterial(Dictionary<TextType, Material> value)
    {
        TailCall(Unresolved);
    }

}
