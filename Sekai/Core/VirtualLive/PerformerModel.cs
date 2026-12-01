// Sekai.Core.VirtualLive.PerformerModel
namespace Sekai.Core.VirtualLive;

class PerformerModel
{
    public PerformerModel()
    {
        if ((w8 & (1UL << 0)) == 0) goto B13;
        if (w8 == 0) goto B14;

    B11:
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 == 0) goto B15;

    B12:
        System.Enum.GetNames(/* … */);
        if (x0 == 0) goto B3;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B14:
        UnresolvedCall();
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B12;

    B15:
        UnresolvedCall();
        System.Enum.GetNames(/* … */);
        if (x0 != 0) goto B7;

    B3:
        UnresolvedCall();
    }

    public void AddLookAtWatcher(WeakReference<PerformerLookAt> peformer)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Resources.Load<object>(/* … */);
        TailCall(Unresolved);
    }

    public void ChangeFacial(string motionName, float fade = 0.5, float startTime = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleNames.GetVirtualLivePerformerFacialBundleName(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.Core.Model.MotionController.ChangeMotion);

    B8:
        UnresolvedCall();
    }

    public void ChangeFootMotion(string motionName, float fade = 0.5, float startTime = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        // fcmp s0, #0.0
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleNames.GetVirtualLivePerformerMotionBundleName(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.Core.Model.MotionController.ChangeMotion);

    B8:
        UnresolvedCall();
    }

    public void ChangeMotion(string motionName, float fade = 0.5, float startTime = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        // fcmp s0, #0.0
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleNames.GetVirtualLivePerformerMotionBundleName(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (x0 == 0) goto B13;
        goto B12;

    B9:
        if (x0 == 0) goto B13;
        Core.Model.MotionController.ChangeMotion(/* … */);
        if (x0 == 0) goto B13;

    B12:
        Core.Model.MotionController.ChangeMotion(/* … */);
        TailCall(Unresolved);

    B13:
        UnresolvedCall();
    }

    public bool IsPlayingVoice()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        return Result();

    B13:
        return Result();
    }

    public void Move(Vector3 position, float duration, float startTime = 0)
    {
        // Generated implementations: 1, 168 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<Core.VirtualLive.PerformerModel.<>c__DisplayClass51_0>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B5;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B5:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B7;
        _ = UnityEngine.Transform.position;
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        TailCall(DG.Tweening.TweenExtensions.Goto);

    B7:
        UnresolvedCall();
    }

    private float MoveTween(float time, float duration, float fadeTime = 0.1)
    {
        // fcmp s0, s1
        if (ArmCondition.GE) goto B5;
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B5;
        // fcmp s3, s2
        // fcmp s2, #0.0
        // fcmp s0, s2
        if (ArmCondition.LS) goto B6;
        // fcmp s0, s3
        if (ArmCondition.LS) goto B7;

    B5:
        return Result();

    B6:
        return Result();

    B7:
        return Result();
    }

    private void OnDestroy()
    {
        if (x0 == 0) goto B2;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B2:
        if (x0 == 0) goto B4;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B4:
        if (x0 == 0) goto B6;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B6:
        if (x19 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;
        goto B10;

    B9:
        // cmp x20, w8, sxtw
        if (ArmCondition.GE) goto B12;

    B10:
        if (x0 == 0) goto B9;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        goto B9;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private void OnFinishVoice()
    {
        if (x0 == 0) goto B2;
        UnresolvedCall();

    B2:
        return;
    }

    public void OnUnspawn(float addTime)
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
        if (x0 == 0) goto B30;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B30;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B30;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B40:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B27;
        System.WeakReference<object>.TryGetTarget(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnityEngine.Object.op_Implicit(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        if (x8 == 0) goto B28;
        if (x9 == 0) goto B28;
        goto B6;

    B20:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B21:
        if (x19 == 0) goto B30;
        UnresolvedCall();
        if (w0 == 0) goto B25;
        // cmp w2, #1
        if (ArmCondition.LT) goto B26;
        System.Array.Clear(/* … */);
        goto B26;

    B25:

    B26:
        return;

    B27:
        UnresolvedCall();
        goto B29;

    B28:
        UnresolvedCall();

    B29:

    B30:
        UnresolvedCall();
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;

    B36:
        // cmp w1, #1
        if (ArmCondition.NE) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B21;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void PlayAlphaTween(float from, float to, float fadeTime, Action onFinished)
    {
        // Generated implementations: 2, 68 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<Core.VirtualLive.PerformerModel.<>c__DisplayClass49_0>(/* … */);
        if (x19 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B5;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B5:
        if (x0 == 0) goto B7;
        Core.CharacterModel.UpdateDitherAlpha(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    public void PlayVoice(string cueName, float startTime)
    {
        // Generated implementations: 1, 20 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Core.VirtualLive.PerformerModel.IsPlayingVoice(/* … */);
        if (w0 == 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x21 == 0) goto B10;
        SoundManager.Stop(/* … */);

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        SoundManager.GetCueLength(/* … */);
        // fcmp s0, s8
        if (ArmCondition.LS) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B10;
        SoundManager.PlayVoiceForVirtualLive(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void RemoveLookAtWatcher(WeakReference<PerformerLookAt> peformer)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove);

    B4:
        UnresolvedCall();
    }

    public void ResetSpringBone()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Core.CharacterModel.CalmDownSpringBone);

    B5:
        UnresolvedCall();
    }

    public void Rotation(Vector3 position, float duration = 0, float startTime = 0)
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B6;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        TailCall(Sekai.Core.VirtualLive.PerformerModel.Rotation);

    B6:
        UnresolvedCall();
    }

    public void Rotation(float rotationY, float duration = 0, float startTime = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B8:
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        DG.Tweening.ShortcutExtensions.DOLocalRotate(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        TailCall(DG.Tweening.TweenExtensions.Goto);
    }

    public void SetCharacterParent(Transform character)
    {
        if (x1 == 0) goto B5;
        TailCall(UnityEngine.Transform.SetParent);

    B5:
        UnresolvedCall();
    }

    public void SetLayerWeight(MotionController.PLAYABLE_LAYER layer, float weight, float duration = 0, float startTime = 0)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<Core.VirtualLive.PerformerModel.<>c__DisplayClass40_0>(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();
        if (x8 == 0) goto B15;
        // cmp w9, w21
        if (ArmCondition.LS) goto B16;
        if (x0 == 0) goto B7;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B7:
        if (x0 == 0) goto B15;
        Core.Model.MotionController.GetLayerWeight(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        if (x22 == 0) goto B15;
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B17;

    B11:
        // cmp w23, w8
        if (ArmCondition.HS) goto B16;
        UnresolvedCall();
        if (x8 == 0) goto B15;
        // cmp w9, w10
        if (ArmCondition.HS) goto B16;
        TailCall(DG.Tweening.TweenExtensions.Goto);

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetPosition(Vector3 position)
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Transform.set_position);

    B2:
        UnresolvedCall();
    }

    public void SetSpeed(MotionController.PLAYABLE_LAYER layer, float speed)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Core.Model.MotionController.SetSpeed);

    B5:
        UnresolvedCall();
    }

    public void SetUp(PerformerModel.SetupDescription setupDesc)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B72;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B72;
        UnityEngine.Transform.SetParent(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B72;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 != 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B72;
        UnityEngine.GameObject.AddComponent<object>(/* … */);

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B72;
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        if (x0 == 0) goto B72;
        Core.Model.MotionController.Setup(/* … */);
        if (w8 == 0) goto B22;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B23;

    B14:
        if (x8 == 0) goto B40;
        if ((w8 & (1UL << 0)) == 0) goto B41;

    B16:
        if (w8 == 0) goto B42;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B74;
        UnresolvedCall();

    B74:
        CP.LogUtility.LogError(/* … */);
        goto B71;

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B14;

    B23:
        if (x22 == 0) goto B72;
        Core.VirtualLive.UniqueControlFaceData.GetAnimationNameBlinkDisableFaceList(/* … */);
        if (x23 == 0) goto B72;
        Core.Model.MotionController.SetBlinkDisableFaceList(/* … */);
        Core.VirtualLive.UniqueControlFaceData.GetAnimationNameBlinkFacialControllDict(/* … */);
        if (x23 == 0) goto B72;
        UnresolvedCall();
        if (x8 == 0) goto B72;
        Core.VirtualLive.UniqueControlFaceData.GetAnimationNameEyeMoveFacialControllDict(/* … */);
        if (x23 == 0) goto B72;
        UnresolvedCall();
        if (x0 == 0) goto B72;
        UnresolvedCall();
        UnityEngine.Resources.Load<object>(/* … */);
        if (x0 == 0) goto B72;
        Core.Model.MotionController.SetLayerMask(/* … */);
        if (x0 == 0) goto B72;
        Core.Model.MotionController.SetLayerWeight(/* … */);
        UnresolvedCall();
        UnityEngine.Resources.Load<object>(/* … */);
        if (x0 == 0) goto B72;
        Core.Model.LipSyncExcludeShape.CreateInstance(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B72;
        Core.Model.LipSyncExcludeShape.SetupShapeMap(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B72;
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B72;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B72;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B72;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B72;
        Core.VirtualLive.PerformerLookAt.Setup(/* … */);
        if (w8 == 0) goto B76;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B45;
        goto B47;

    B40:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B41:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B42:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B76:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B47;

    B45:
        if (x22 == 0) goto B72;
        UnresolvedCall();
        Ik.LookAtCore.set_EyeMoveEnabled(/* … */);

    B47:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B72;
        UnityEngine.Transform.Find(/* … */);
        if (w8 == 0) goto B51;
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B52;
        goto B71;

    B51:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B71;

    B52:
        if (x20 == 0) goto B72;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B56;
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B57;
        goto B71;

    B56:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B71;

    B57:
        if (x20 == 0) goto B72;
        _ = UnityEngine.SkinnedMeshRenderer.bones;
        if (w9 != 0) goto B79;
        UnresolvedCall();

    B79:
        if (x1 != 0) goto B83;
        if (w10 != 0) goto B82;
        UnresolvedCall();

    B82:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B83:
        System.Array.Find<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B67;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B68;
        goto B70;

    B67:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B70;

    B68:
        if (x20 == 0) goto B72;
        _ = UnityEngine.Component.gameObject;

    B70:
        UnresolvedCall();

    B71:
        return;

    B72:
        UnresolvedCall();
    }

    public void SetupFacial(string motionName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleNames.GetVirtualLivePerformerFacialBundleName(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.Core.Model.MotionController.CreateMotion);

    B8:
        UnresolvedCall();
    }

    public void SetupFootMotion(string motionName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleNames.GetVirtualLivePerformerMotionBundleName(/* … */);
        if (x0 == 0) goto B10;
        Core.Model.MotionController.CreateMotion(/* … */);
        if (x0 == 0) goto B10;
        Core.Model.MotionController.CreateMotion(/* … */);
        if (x0 == 0) goto B10;
        TailCall(Sekai.Core.Model.MotionController.CreateMotion);

    B10:
        UnresolvedCall();
    }

    public void SetupMotion(string motionName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleNames.GetVirtualLivePerformerMotionBundleName(/* … */);
        if (x0 == 0) goto B10;
        Core.Model.MotionController.CreateMotion(/* … */);
        if (x0 == 0) goto B10;
        Core.Model.MotionController.CreateMotion(/* … */);
        if (x0 == 0) goto B10;
        TailCall(Sekai.Core.Model.MotionController.CreateMotion);

    B10:
        UnresolvedCall();
    }

    public void StopVoice()
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 == 0) goto B8;
        SoundManager.Stop(/* … */);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public CharacterModel get_Character()
    {
        return Result();
    }

    public GameObject get_HeadJoint()
    {
        return Result();
    }

    public PerformerLookAt get_LookAt()
    {
        return Result();
    }

    public Action get_MotionCallback()
    {
        return Result();
    }

    public MotionController get_MotionController()
    {
        return Result();
    }

    private void set_Character(CharacterModel value)
    {
        TailCall(Unresolved);
    }

    private void set_HeadJoint(GameObject value)
    {
        TailCall(Unresolved);
    }

    private void set_LookAt(PerformerLookAt value)
    {
        TailCall(Unresolved);
    }

    public void set_MotionCallback(Action value)
    {
        TailCall(Unresolved);
    }

    private void set_MotionController(MotionController value)
    {
        TailCall(Unresolved);
    }

}
