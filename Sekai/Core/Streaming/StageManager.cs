// Sekai.Core.Streaming.StageManager
namespace Sekai.Core.Streaming;

class StageManager
{
    public StageManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void ApplyScreenFade()
    {
        // fcmp s0, s1
        if (ArmCondition.LE) goto B4;
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        goto B7;

    B4:
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void BindCommonComponents(GameObject rootObject, Action<Component> bindAction)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Core.Streaming.StageManager.BindComponents<object>(/* … */);
        Core.Streaming.StageManager.BindComponents<object>(/* … */);
        TailCall(Sekai.Core.Streaming.StageManager.BindComponents<object>);
    }

    private void BindCommonComponentsToShortTimeline(GameObject rootObject)
    {
        // Generated implementations: 1, 124 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B4:
        Core.Streaming.StageManager.BindComponents<object>(/* … */);
        Core.Streaming.StageManager.BindComponents<object>(/* … */);
        TailCall(Sekai.Core.Streaming.StageManager.BindComponents<object>);
    }

    private void BindCommonComponentsToTimeline(GameObject rootObject)
    {
        // Generated implementations: 1, 128 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B4:
        Core.Streaming.StageManager.BindComponents<object>(/* … */);
        Core.Streaming.StageManager.BindComponents<object>(/* … */);
        TailCall(Sekai.Core.Streaming.StageManager.BindComponents<object>);
    }

    private void BindComponents<T>(GameObject rootObject, Action<T> bindAction)
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B12;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (x20 == 0) goto B12;
        if (x19 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B8:
        CallIndirect(x8);
        // cmp x21, x8
        if (ArmCondition.LT) goto B8;
        goto B11;

    B10:
        // cmp w8, #0
        if (ArmCondition.GT) goto B12;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void BindShortTimeline()
    {
        // Generated implementations: 1, 172 bytes total.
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

    B2:
        if (x8 == 0) goto B66;
        if (x0 == 0) goto B66;
        Core.Streaming.StreamingLivePerformanceController.BindShortTimeline<object>(/* … */);
        if (x8 == 0) goto B66;
        if (x0 == 0) goto B66;
        Core.Streaming.StreamingLivePerformanceController.BindShortTimeline<object>(/* … */);
        if (x8 == 0) goto B66;
        if (x8 == 0) goto B66;
        if (w9 == 0) goto B67;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B66;
        Core.Streaming.StreamingLivePerformanceController.BindShortTimeline<object>(/* … */);
        if (x8 == 0) goto B66;
        if (x8 == 0) goto B66;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B67;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B66;
        Core.Streaming.StreamingLivePerformanceController.BindShortTimeline<object>(/* … */);
        if (x8 == 0) goto B66;
        if (x8 == 0) goto B66;
        // cmp x9, #3
        if (ArmCondition.LO) goto B67;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B66;
        Core.Streaming.StreamingLivePerformanceController.BindShortTimeline<object>(/* … */);

    B19:
        if (x8 == 0) goto B66;
        if (x8 == 0) goto B66;
        // cmp x26, x9
        if (ArmCondition.HS) goto B67;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B66;
        Core.Streaming.StreamingLivePerformanceController.BindShortTimeline<object>(/* … */);
        // cmp x26, #0xa
        if (ArmCondition.NE) goto B19;
        if (x8 == 0) goto B66;
        if (x0 == 0) goto B66;
        Core.Streaming.StreamingLivePerformanceController.BindShortTimeline<object>(/* … */);
        if (x8 == 0) goto B66;
        if (x0 == 0) goto B66;
        Core.Streaming.StreamingLivePerformanceController.BindShortTimeline<object>(/* … */);
        if (x8 == 0) goto B66;
        if (x0 == 0) goto B66;
        Core.Streaming.StreamingLivePerformanceController.BindShortTimeline<object>(/* … */);
        if (x0 == 0) goto B66;
        Core.Streaming.StreamingLivePerformanceController.BindShortTimeline(/* … */);
        if (x0 == 0) goto B66;
        _ = Core.Streaming.StreamingLiveController.MobAvatarManager;
        if (x0 == 0) goto B35;
        if (x20 != 0) goto B36;
        goto B66;

    B35:
        if (x20 == 0) goto B66;

    B36:
        Core.Streaming.StreamingLivePerformanceController.BindShortTimeline<object>(/* … */);
        if (x0 == 0) goto B66;
        _ = Core.Streaming.StreamingLiveController.MobAvatarManager;
        if (x0 == 0) goto B40;
        if (x20 != 0) goto B41;
        goto B66;

    B40:
        if (x20 == 0) goto B66;

    B41:
        Core.Streaming.StreamingLivePerformanceController.BindShortTimeline<object>(/* … */);
        Core.Streaming.StageManager.BindCommonComponentsToShortTimeline(/* … */);
        if (x8 == 0) goto B66;
        goto B45;

    B43:
        Core.Streaming.StreamingLivePerformanceController.BindShortTimeline(/* … */);
        Core.Streaming.StageManager.BindCommonComponentsToShortTimeline(/* … */);

    B44:
        if (x8 == 0) goto B66;

    B45:
        // cmp w21, w9
        if (ArmCondition.GE) goto B50;
        if (x20 == 0) goto B66;
        _ = UnityEngine.GameObject.activeInHierarchy;
        if (w0 == 0) goto B44;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x0 != 0) goto B43;
        goto B66;

    B50:
        if (x0 == 0) goto B66;
        Core.Streaming.StreamingLivePerformanceController.BindShortTimelineCriTracks(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B66;
        Core.Streaming.MovieMaterialManager.BindMovieMaterialPlayer(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B66;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B66;
        _ = UnityEngine.Transform.parent;
        if (x8 == 0) goto B66;
        UnresolvedCall();
        CallConstructor<LivePerformance.SekaiManaResolver>(/* … */);
        if (x20 == 0) goto B66;
        Core.Streaming.StreamingLivePerformanceController.SetManaResolverShort(/* … */);
        if (x8 == 0) goto B62;

    B58:
        // cmp x22, x9
        if (ArmCondition.GE) goto B62;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B66;
        Core.Streaming.StreamingLivePerformanceController.BindShortTimeline<object>(/* … */);
        if (x8 != 0) goto B58;
        goto B66;

    B62:
        if (x0 == 0) goto B66;
        Core.Streaming.StreamingLivePerformanceController.SetupStageSwitchClipShort(/* … */);
        if (x0 == 0) goto B66;
        Core.Streaming.StreamingLivePerformanceController.SetupRenderGlobalSettingsClipShort(/* … */);
        if (x0 == 0) goto B66;
        Core.Streaming.StreamingLivePerformanceController.SetupRenderGlobalScreenFadeClipShort(/* … */);
        return;

    B66:
        UnresolvedCall();

    B67:
        UnresolvedCall();
    }

    private void BindTimeline(int musicIndex)
    {
        // Generated implementations: 1, 176 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B73;
        if (x0 == 0) goto B73;
        Core.Streaming.StreamingLivePerformanceController.BindTimeline<object>(/* … */);
        if (x8 == 0) goto B73;
        if (x0 == 0) goto B73;
        Core.Streaming.StreamingLivePerformanceController.BindTimeline<object>(/* … */);
        if (x8 == 0) goto B73;
        if (x8 == 0) goto B73;
        if (w9 == 0) goto B74;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B73;
        Core.Streaming.StreamingLivePerformanceController.BindTimeline<object>(/* … */);
        if (x8 == 0) goto B73;
        if (x8 == 0) goto B73;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B74;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x22 == 0) goto B73;
        Core.Streaming.StreamingLivePerformanceController.BindTimeline<object>(/* … */);
        if (x8 == 0) goto B73;
        if (x8 == 0) goto B73;
        // cmp x9, #3
        if (ArmCondition.LO) goto B74;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x22 == 0) goto B73;
        Core.Streaming.StreamingLivePerformanceController.BindTimeline<object>(/* … */);

    B19:
        if (x8 == 0) goto B73;
        if (x8 == 0) goto B73;
        // cmp x27, x9
        if (ArmCondition.HS) goto B74;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B73;
        Core.Streaming.StreamingLivePerformanceController.BindTimeline<object>(/* … */);
        // cmp x27, #0xa
        if (ArmCondition.NE) goto B19;
        if (x8 == 0) goto B73;
        if (x0 == 0) goto B73;
        Core.Streaming.StreamingLivePerformanceController.BindTimeline<object>(/* … */);
        if (x8 == 0) goto B73;
        if (x0 == 0) goto B73;
        Core.Streaming.StreamingLivePerformanceController.BindTimeline<object>(/* … */);
        if (x8 == 0) goto B73;
        if (x0 == 0) goto B73;
        Core.Streaming.StreamingLivePerformanceController.BindTimeline<object>(/* … */);
        if (x0 == 0) goto B73;
        Core.Streaming.StreamingLivePerformanceController.BindTimeline(/* … */);
        Core.Streaming.StageManager.BindCommonComponentsToTimeline(/* … */);
        if (x0 == 0) goto B73;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B43;
        if (x0 == 0) goto B73;

    B35:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B73;
        // cmp w21, w8
        if (ArmCondition.GE) goto B43;
        if (x0 == 0) goto B73;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B73;
        // cmp w9, w10
        if (ArmCondition.HS) goto B74;
        System.Int32.ToString(/* … */);
        System.String.Format(/* … */);
        if (x22 == 0) goto B73;
        Core.Streaming.StreamingLivePerformanceController.BindTimeline(/* … */);
        Core.Streaming.StageManager.BindCommonComponentsToTimeline(/* … */);
        if (x0 != 0) goto B35;
        goto B73;

    B43:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B73;
        Core.Streaming.MovieMaterialManager.BindMovieMaterialPlayer(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B73;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B73;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B73;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B73;
        UnresolvedCall();
        CallConstructor<LivePerformance.SekaiManaResolver>(/* … */);
        if (x21 == 0) goto B73;
        Core.Streaming.StreamingLivePerformanceController.SetManaResolver(/* … */);
        if (x8 == 0) goto B55;

    B51:
        // cmp x23, x9
        if (ArmCondition.GE) goto B55;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B73;
        Core.Streaming.StreamingLivePerformanceController.BindTimeline<object>(/* … */);
        if (x8 != 0) goto B51;
        goto B73;

    B55:
        if (x8 == 0) goto B61;

    B57:
        // cmp x23, x9
        if (ArmCondition.GE) goto B61;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B73;
        Core.Streaming.StreamingLivePerformanceController.BindTimeline<object>(/* … */);
        if (x8 != 0) goto B57;
        goto B73;

    B61:
        if (x0 == 0) goto B73;
        _ = Core.Streaming.StreamingLiveController.CharacterManager;
        if (x0 == 0) goto B73;
        Core.Streaming.CharacterManager.BindTimeline(/* … */);
        UnresolvedCall();
        CallConstructor<LivePerformance.SekaiAtomResolver>(/* … */);
        if (x21 == 0) goto B73;
        Core.Streaming.StreamingLivePerformanceController.SetAtomResolver(/* … */);
        UnresolvedCall();
        CallConstructor<LivePerformance.SekaiAtomResolver>(/* … */);
        if (x21 == 0) goto B73;
        Core.Streaming.StreamingLivePerformanceController.SetAtomResolver(/* … */);
        UnresolvedCall();
        CallConstructor<LivePerformance.SekaiAtomResolver>(/* … */);
        if (x21 == 0) goto B73;
        Core.Streaming.StreamingLivePerformanceController.SetAtomResolver(/* … */);
        if (x0 == 0) goto B73;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B73;
        Core.Streaming.StreamingLivePerformanceController.SetupStageSwitchClip(/* … */);
        if (x0 == 0) goto B73;
        Core.Streaming.StreamingLivePerformanceController.SetupRenderGlobalSettingsClip(/* … */);
        if (x0 == 0) goto B73;
        Core.Streaming.StreamingLivePerformanceController.SetupRenderGlobalScreenFadeClip(/* … */);
        if (x8 == 0) goto B72;
        CallIndirect(x9);

    B72:
        return;

    B73:
        UnresolvedCall();

    B74:
        UnresolvedCall();
    }

    private void CacheStagePropShaderProperties()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x8 == 0) goto B9;

    B5:
        // cmp w21, w9
        if (ArmCondition.GE) goto B10;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x8 != 0) goto B5;

    B9:
        UnresolvedCall();

    B10:
        return;
    }

    public static StageManager Create(Transform parent)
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Type.GetTypeFromHandle(/* … */);
        if (x20 == 0) goto B12;
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B14;

    B7:
        if (w8 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x21 == 0) goto B12;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B12;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B12;
        UnityEngine.Transform.SetParent(/* … */);
        return Result();

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ForceAdjustTimeline()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        if (w8 == 0) goto B13;
        if (x0 == 0) goto B23;
        _ = Core.Streaming.StreamingLiveController.MusicManipulator;
        if (x0 == 0) goto B23;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B15;
        goto B23;

    B13:
        return;

    B14:
        CallIndirect(x8);
        if (x0 == 0) goto B23;

    B15:
        _ = Core.Streaming.StreamingLiveController.MusicManipulator;
        if (x0 == 0) goto B23;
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
        TailJumpIndirect(x3);

    B23:
        UnresolvedCall();
    }

    public void HideStageDecoration()
    {
        if (x8 == 0) goto B4;

    B2:
        // cmp w20, w8
        if (ArmCondition.GE) goto B5;
        Core.Streaming.StageManager.SetActiveStageDecoration(/* … */);
        if (x8 != 0) goto B2;

    B4:
        UnresolvedCall();

    B5:
        return;
    }

    public bool IsSpotlightTargetCharacter(int index)
    {
        if (x8 == 0) goto B2;
        // cmp w8, w1
        return Result();

    B2:
        UnresolvedCall();
    }

    private Texture2D[] LoadImageSequenceTextures(AssetBundle assetBundle, ImageSequenceBundleBuildData imageSequenceBundleBuildData)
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
        if (x20 == 0) goto B28;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;
        if (x19 == 0) goto B29;
        if (x21 == 0) goto B30;

    B7:
        UnresolvedCall();
        System.String.Format(/* … */);
        UnityEngine.AssetBundle.LoadAsset<object>(/* … */);
        // cmp x28, x8
        if (ArmCondition.HS) goto B27;
        UnresolvedCall();
        // cmp x28, x8
        if (ArmCondition.HS) goto B27;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B14;
        // cmp x28, x8
        if (ArmCondition.LT) goto B7;
        goto B22;

    B14:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B23;
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B16:
        if (w8 == 0) goto B25;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.LogUtility.LogError(/* … */);

    B22:
        return Result();

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();

    B30:
        UnresolvedCall();
        System.String.Format(/* … */);
        UnityEngine.AssetBundle.LoadAsset<object>(/* … */);
        UnresolvedCall();
    }

    private void LoadSoundBundle(string cueAssetName, List<string> loadedSoundBundles)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleNames.GetStreamingLiveMusicName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        SoundManager.IsLoadedSoundBundle(/* … */);
        if (w0 == 0) goto B13;
        if (x0 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        if (x0 == 0) goto B18;
        UnresolvedCall();

    B10:
        if (x19 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;

    B12:
        TailCall(Unresolved);

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        SoundManager.LoadSoundBundle(/* … */);
        if (x0 == 0) goto B18;
        UnresolvedCall();
        if (x19 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    private void OnApplicationPause(bool pause)
    {
        if (x8 == 0) goto B5;
        if (w8 != 0) goto B4;
        if ((w1 & (1UL << 0)) != 0) goto B4;
        TailCall(Sekai.Core.Streaming.StageManager.ForceAdjustTimeline);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    private void OnStop(Action onStop)
    {
        if (x1 == 0) goto B2;
        CallIndirect(x8);

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<Core.Streaming.StageManager.<UnloadUnusedAssetsAndGcCollectCoroutine>d__99>(/* … */);
        if (x20 == 0) goto B6;
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B6:
        UnresolvedCall();
    }

    private string PathResolveFunc(string videoName, MovieType movieType)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Core.Streaming.MovieMaterialManager.GetPath);

    B2:
        UnresolvedCall();
    }

    public void PlayMusic(int setlistIndex, float startTime = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        // cmp w8, w20
        if (ArmCondition.LE) goto B7;
        if (x8 == 0) goto B13;
        if (w8 == 0) goto B10;
        TailCall(Sekai.Core.Streaming.StageManager.ResumeMusicTimeline);

    B7:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Debug.LogError(/* … */);
        return;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TailCall(UnityEngine.Debug.LogError);

    B13:
        UnresolvedCall();
    }

    public void PlayTimeline(Nullable<int> timelineId, ResourceManager resourceManager)
    {
        // Generated implementations: 1, 32 bytes total.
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
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        if (w8 == 0) goto B9;
        if (x8 == 0) goto B80;
        if ((w9 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B9:
        if (w8 == 0) goto B62;
        if (x21 != 0) goto B66;
        goto B63;

    B12:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        // cmp w23, w21
        if (ArmCondition.GT) goto B21;
        if (w8 == 0) goto B21;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnityEngine.Debug.LogError(/* … */);
        goto B79;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        if (w8 == 0) goto B28;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x22 == 0) goto B80;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B80;
        Core.Streaming.StreamingLivePerformanceController.DestroyEffectTrackObjects(/* … */);
        if (x0 == 0) goto B80;
        Core.Streaming.StreamingLivePerformanceController.DestroyScreenChangeEffectTrackObjects(/* … */);

    B28:
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x21 == 0) goto B80;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B80;
        // cmp w8, #1
        if (ArmCondition.LT) goto B33;

    B32:
        Core.Streaming.StageManager.LoadSoundBundle(/* … */);
        // cmp x24, x8
        if (ArmCondition.LT) goto B32;

    B33:
        if (x0 == 0) goto B80;
        Core.Streaming.StreamingLivePerformanceController.SetShortTimeline(/* … */);
        Core.Streaming.StageManager.BindShortTimeline(/* … */);
        if (x0 == 0) goto B80;
        Core.Rendering.RenderLightingInterface.Reset(/* … */);
        Core.Streaming.StageManager.ResetShoutTime(/* … */);
        if (x8 == 0) goto B42;

    B37:
        // cmp x21, x9
        if (ArmCondition.GE) goto B42;
        if (x0 == 0) goto B80;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B80;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 != 0) goto B37;
        goto B80;

    B42:
        if (x8 == 0) goto B80;
        if (x8 == 0) goto B80;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B50;
        if (x21 == 0) goto B80;
        // cmp w8, #1
        if (ArmCondition.LT) goto B50;

    B48:
        if (x0 == 0) goto B80;
        Streaming.StageObjectActiveController.OnPlayMcTimeline(/* … */);
        // cmp w23, w8
        if (ArmCondition.LT) goto B48;

    B50:
        if ((w8 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();

    B52:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B58;
        if (x21 == 0) goto B80;
        // cmp w8, #1
        if (ArmCondition.LT) goto B58;

    B56:
        if (x0 == 0) goto B80;
        Streaming.StageObjectTransformResetController.Reset(/* … */);
        // cmp x23, x8
        if (ArmCondition.LT) goto B56;

    B58:
        if (x0 == 0) goto B80;
        Core.Streaming.StreamingLivePerformanceController.PlayShortTimeline(/* … */);
        if (w8 == 0) goto B67;
        if (x8 != 0) goto B76;
        goto B80;

    B62:
        UnresolvedCall();
        if (x21 != 0) goto B66;

    B63:
        if (w9 != 0) goto B65;
        UnresolvedCall();

    B65:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B66:
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        Core.Streaming.StageManager.StopTimeline(/* … */);
        goto B79;

    B67:
        if (x0 == 0) goto B80;
        _ = Core.Streaming.StreamingLiveController.MusicManipulator;
        if (x0 == 0) goto B80;
        if (x9 == 0) goto B73;

    B71:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B74;
        if (ArmCondition.NE) goto B71;

    B73:
        UnresolvedCall();
        goto B75;

    B74:

    B75:
        CallIndirect(x8);
        if (x8 == 0) goto B80;

    B76:
        if (w8 != 0) goto B79;
        if (w8 == 0) goto B79;
        Core.Streaming.StageManager.ForceAdjustTimeline(/* … */);

    B79:
        return;

    B80:
        UnresolvedCall();
    }

    private void PreLoadMcAudios(StageManager.ShortTimelineData shortTimelineData)
    {
        if (x20 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.LT) goto B4;

    B3:
        Core.Streaming.StageManager.LoadSoundBundle(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B3;

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    private IEnumerator PreLoadMovieMaterialManager(StreamingLiveData data)
    {
        // Generated implementations: 6, 568 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Core.Streaming.StageManager.<PreLoadMovieMaterialManager>d__60>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    public void PreLoadMusic(int musicSetListIndex, Action onStop, Action onPause, Action onResume)
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Core.Streaming.StageManager.<>c__DisplayClass78_0>(/* … */);
        if (x23 == 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B21;
        // cmp w9, w22
        if (ArmCondition.LE) goto B18;
        // cmp w9, w22
        if (ArmCondition.LS) goto B22;
        Core.Streaming.StageManager.LoadSoundBundle(/* … */);
        if (x25 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B9:
        Core.Streaming.StageManager.LoadSoundBundle(/* … */);
        // cmp x26, x8
        if (ArmCondition.LT) goto B9;

    B10:
        if (x0 == 0) goto B21;
        Core.Streaming.StreamingLivePerformanceController.ResetTimeline(/* … */);
        if (x8 == 0) goto B21;
        // cmp w9, w22
        if (ArmCondition.LS) goto B22;
        if (x0 == 0) goto B21;
        Core.Streaming.StreamingLivePerformanceController.LoadTimeline(/* … */);
        if (x0 == 0) goto B21;
        Core.Streaming.StreamingLivePerformanceController.PrepareMovieTimeline(/* … */);
        Core.Streaming.StageManager.StopMusic(/* … */);
        Core.Streaming.StageManager.BindTimeline(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B21;
        Core.Streaming.StreamingLivePerformanceController.Play(/* … */);
        if (x0 == 0) goto B21;
        TailCall(Sekai.Core.Streaming.StreamingLivePerformanceController.Pause);

    B18:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnityEngine.Debug.LogError(/* … */);
        return;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
    }

    public void PrepareTimeline(Nullable<int> timelineId, ResourceManager resourceManager)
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
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        if (w8 == 0) goto B18;
        if (x8 == 0) goto B22;
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        // cmp w22, w20
        if (ArmCondition.GT) goto B19;
        if (w8 == 0) goto B19;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnityEngine.Debug.LogError(/* … */);

    B18:
        return;

    B19:
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B22;
        Core.Streaming.StreamingLivePerformanceController.PrepareMovieTimeline(/* … */);
        return;

    B22:
        UnresolvedCall();
    }

    private void RefreshManaClips()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B8;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B8;
        _ = UnityEngine.Transform.parent;
        if (x8 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<LivePerformance.SekaiManaResolver>(/* … */);
        if (x20 == 0) goto B8;
        Core.Streaming.StreamingLivePerformanceController.SetManaResolver(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.Core.Streaming.StreamingLivePerformanceController.SetUpManaMaterial);

    B8:
        UnresolvedCall();
    }

    public void Release()
    {
        if (x8 == 0) goto B12;
        if (w8 == 0) goto B3;
        Core.Streaming.StageManager.StopMusic(/* … */);

    B3:
        _ = UnityEngine.AI.NavMeshDataInstance.valid;
        if (w0 == 0) goto B5;
        UnityEngine.AI.NavMeshDataInstance.Remove(/* … */);

    B5:
        if (x0 == 0) goto B12;
        Core.Streaming.MovieMaterialManager.Release(/* … */);
        if (x19 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B9:
        if (x0 == 0) goto B12;
        LivePerformance.CharacterMonitorCamera.Dispose(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B9;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void ResetLight()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Core.Rendering.RenderLightingInterface.Reset);

    B2:
        UnresolvedCall();
    }

    private void ResetShoutTime()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        ScreenLayerVirtualLiveFrontView.SetActiveTimeEventButton(/* … */);
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        if (x0 == 0) goto B17;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B17;

    B11:
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B16:
        CallIndirect(x8);
        if (x0 != 0) goto B11;

    B17:
        UnresolvedCall();

    B18:
        TailJumpIndirect(x2);
    }

    private void ResetStageObjectTransform()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (x19 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B6:
        if (x0 == 0) goto B9;
        Streaming.StageObjectTransformResetController.Reset(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B6;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void ResumeMusicTimeline(float startTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B24;
        Core.Rendering.RenderLightingInterface.Reset(/* … */);
        if (x0 == 0) goto B24;
        _ = Core.Streaming.StreamingLiveController.CharacterManager;
        if (x0 == 0) goto B24;
        Core.Streaming.CharacterManager.BindTimeline(/* … */);
        if (x0 == 0) goto B24;
        Core.Streaming.StreamingLivePerformanceController.Seek(/* … */);
        if (x0 == 0) goto B24;
        Core.Streaming.StreamingLivePerformanceController.Resume(/* … */);
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B24;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        if (x20 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.LT) goto B15;

    B13:
        if (x0 == 0) goto B24;
        Streaming.StageObjectActiveController.OnPlayMusicTimeline(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B13;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;
        if (x19 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.LT) goto B23;

    B21:
        if (x0 == 0) goto B24;
        Streaming.StageObjectTransformResetController.Reset(/* … */);
        // cmp x20, x8
        if (ArmCondition.LT) goto B21;

    B23:
        return;

    B24:
        UnresolvedCall();
    }

    private void SetActiveCharacterMonitor(bool active)
    {
        if (x8 == 0) goto B7;

    B2:
        // cmp w21, w9
        if (ArmCondition.GE) goto B7;
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 != 0) goto B2;

    B6:
        UnresolvedCall();

    B7:
        return;
    }

    private void SetActiveStageDecoration(int index, bool active)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w20 & (1UL << 31)) != 0) goto B7;
        if (x8 == 0) goto B10;
        // cmp w9, w20
        if (ArmCondition.LE) goto B7;
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.GameObject.SetActive);

    B7:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Debug.LogError(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    private void SetLastUpdateLightParameter()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return;

    B3:
        UnresolvedCall();
    }

    public void SetStageCenterPosition(Vector3 stageCenterPosition)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Core.Rendering.RenderLightingInterface.SetFlareLightPosition);

    B2:
        UnresolvedCall();
    }

    public void Setup(string streamingDataId, StreamingLiveData data, StreamingLiveController controller, Transform characterRoot)
    {
        // Generated implementations: 1, 64 bytes total.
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
        if (x27 == 0) goto B39;
        _ = UnityEngine.Component.transform;
        Core.Streaming.StageFactory.CreateStage(/* … */);
        UnresolvedCall();
        _ = Streaming.StreamingLiveData.StageDecorations;
        if (x0 == 0) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w9, #1
        if (ArmCondition.LT) goto B13;

    B6:
        // cmp w8, w9
        if (ArmCondition.HS) goto B40;
        _ = UnityEngine.Component.transform;
        Core.Streaming.StageFactory.CreateStageProp(/* … */);
        if (x21 == 0) goto B39;
        // cmp w22, w8
        if (ArmCondition.HS) goto B40;
        UnresolvedCall();
        if (x8 == 0) goto B39;
        // cmp w9, w10
        if (ArmCondition.HS) goto B40;
        System.Int32.ToString(/* … */);
        System.String.Format(/* … */);
        if (x25 == 0) goto B39;
        UnityEngine.Object.set_name(/* … */);
        Core.Streaming.StageManager.SetActiveStageDecoration(/* … */);
        // cmp w8, w9
        if (ArmCondition.LT) goto B6;

    B13:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B39;
        goto B16;

    B15:
        if (x8 == 0) goto B39;

    B16:
        // cmp x22, x8
        if (ArmCondition.GE) goto B34;
        UnresolvedCall();
        CallConstructor<Core.Streaming.StageManager.<>c__DisplayClass54_0>(/* … */);
        if (x8 == 0) goto B39;
        // cmp x22, x9
        if (ArmCondition.HS) goto B40;
        if (x26 == 0) goto B39;
        UnresolvedCall();
        if (x8 == 0) goto B39;
        UnresolvedCall();
        if (x27 == 0) goto B39;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x9 == 0) goto B39;

    B24:
        // cmp w8, w9
        if (ArmCondition.GE) goto B15;
        if (x28 != 0) goto B27;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B27:
        System.Array.FindIndex<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B39;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B39;
        // cmp w28, w9
        if (ArmCondition.HS) goto B40;
        if (x9 == 0) goto B39;
        // cmp w10, w11
        if (ArmCondition.HS) goto B40;
        UnresolvedCall();
        if (x9 != 0) goto B24;
        goto B39;

    B34:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B39;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B39;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        Core.Streaming.StageManager.SetupSettings(/* … */);
        UnresolvedCall();
        Core.Streaming.StageManager.SetupNavMesh(/* … */);
        Core.Streaming.StageManager.SetupMovie(/* … */);
        Core.Streaming.StageManager.SetupImageSequence(/* … */);
        Core.Streaming.StageManager.SetupCharacterMonitor(/* … */);
        Core.Streaming.StageManager.CacheStagePropShaderProperties(/* … */);
        UnresolvedCall();
        CallConstructor<Core.Streaming.StreamingLivePerformanceController>(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if (x21 == 0) goto B39;
        Core.Streaming.StreamingLivePerformanceController.Setup(/* … */);
        Core.Streaming.StageManager.SetupShortTimeline(/* … */);
        if (x0 == 0) goto B39;
        Core.Rendering.RenderLightingInterface.Reset(/* … */);
        return;

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
    }

    private void SetupCharacterMonitor(StreamingLiveData data, Transform characterNode)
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
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x21 == 0) goto B21;
        _ = UnityEngine.GameObject.transform;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Transform.parent;
        if (x22 == 0) goto B21;
        UnityEngine.Transform.set_parent(/* … */);
        if (x23 == 0) goto B21;
        // cmp w1, #1
        if (ArmCondition.LT) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B21;

    B9:
        // cmp w28, w8
        if (ArmCondition.GE) goto B22;
        UnresolvedCall();
        System.String.Format(/* … */);
        _ = UnityEngine.GameObject.transform;
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        LivePerformance.CharacterMonitorCamera.Create(/* … */);
        if (x19 == 0) goto B21;
        if (x0 == 0) goto B15;
        UnresolvedCall();
        if (x0 == 0) goto B24;

    B15:
        // cmp w28, w8
        if (ArmCondition.HS) goto B23;
        UnresolvedCall();
        if (x8 == 0) goto B21;
        // cmp w28, w9
        if (ArmCondition.HS) goto B23;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 != 0) goto B9;

    B21:
        UnresolvedCall();

    B22:
        return;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupImageSequence(StreamingLiveData data)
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

    B2:
        if (x19 == 0) goto B52;
        if (x8 == 0) goto B51;
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x21 == 0) goto B52;
        _ = UnityEngine.GameObject.transform;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B52;
        _ = UnityEngine.Transform.parent;
        if (x22 == 0) goto B52;
        UnityEngine.Transform.set_parent(/* … */);
        if (x8 == 0) goto B52;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B52;
        goto B13;

    B10:

    B11:
        CP.LogUtility.LogError(/* … */);

    B12:
        if (x8 == 0) goto B52;

    B13:
        // cmp x27, x9
        if (ArmCondition.GE) goto B51;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B52;
        AssetBundleManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B25;
        if (x23 == 0) goto B52;
        UnityEngine.AssetBundle.LoadAsset<object>(/* … */);
        if (w8 == 0) goto B31;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B32;

    B19:
        if (x8 == 0) goto B46;
        if ((w8 & (1UL << 0)) == 0) goto B47;

    B21:
        if (w8 == 0) goto B48;

    B22:
        if ((w8 & (1UL << 0)) == 0) goto B49;

    B23:
        if (w8 == 0) goto B50;

    B24:
        goto B11;

    B25:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B41;
        if ((w8 & (1UL << 0)) == 0) goto B42;

    B27:
        if (w8 == 0) goto B43;

    B28:
        if ((w8 & (1UL << 0)) == 0) goto B44;

    B29:
        if (w8 != 0) goto B10;
        goto B45;

    B31:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B19;

    B32:
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x25 == 0) goto B52;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        _ = UnityEngine.GameObject.transform;
        _ = UnityEngine.GameObject.transform;
        if (x25 == 0) goto B52;
        UnityEngine.Transform.set_parent(/* … */);
        Core.Streaming.StageManager.LoadImageSequenceTextures(/* … */);
        if (x0 == 0) goto B12;
        if (x22 == 0) goto B52;
        if (x24 == 0) goto B52;
        LivePerformance.ImageSequenceTextureBuffer.Setup(/* … */);
        if (x22 == 0) goto B52;
        UnresolvedCall();
        if (x0 == 0) goto B53;
        // cmp x27, x8
        if (ArmCondition.HS) goto B54;
        UnresolvedCall();
        goto B12;

    B41:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B42:
        UnresolvedCall();
        if (w8 != 0) goto B28;

    B43:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B29;

    B44:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B45:
        UnresolvedCall();
        goto B10;

    B46:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B47:
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B48:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B49:
        UnresolvedCall();
        if (w8 != 0) goto B24;

    B50:
        UnresolvedCall();
        goto B24;

    B51:
        return;

    B52:
        UnresolvedCall();

    B53:
        UnresolvedCall();
        UnresolvedCall();

    B54:
        UnresolvedCall();
    }

    private void SetupMovie(StreamingLiveData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B14;
        _ = UnityEngine.Transform.parent;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        Core.Streaming.MovieMaterialManager.Create(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B14;
        _ = UnityEngine.Transform.parent;
        Core.Streaming.MovieMaterialManager.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<LivePerformance.ManaMeshInfoContainer>(/* … */);
        UnresolvedCall();
        UnityEngine.Shader.Find(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x23 == 0) goto B14;
        Core.Streaming.MovieMaterialManager.Setup(/* … */);
        if (x0 == 0) goto B14;
        Core.Streaming.MovieMaterialManager.Setup(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<Core.Streaming.StageManager.<PreLoadMovieMaterialManager>d__60>(/* … */);
        if (x21 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B14:
        UnresolvedCall();
    }

    private void SetupMusicSetlist(StreamingLiveData data)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    private void SetupNavMesh(string streamingDataId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleNames.GetVirtualLiveNavMeshName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        AssetBundleManager.ExistsBundleFile(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        AssetBundleNames.GetVirtualLiveNavMeshName(/* … */);

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B15;

    B13:
        return;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B15:
        _ = UnityEngine.AI.NavMeshDataInstance.valid;
        if (w0 == 0) goto B17;
        UnityEngine.AI.NavMeshDataInstance.Remove(/* … */);

    B17:
        UnityEngine.AI.NavMesh.AddNavMeshData(/* … */);
        return;

    B18:
        UnresolvedCall();
    }

    private void SetupSettings()
    {
        _ = UnityEngine.Component.transform;
        Core.Rendering.RenderLightingInterface.Create(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        Streaming.StageCharacterSpotlight.Create(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B2;
        TailCall(Sekai.Streaming.StageCharacterSpotlight.Setup);

    B2:
        UnresolvedCall();
    }

    private void SetupShortTimeline(StreamingLiveData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B7;
        UnresolvedCall();
        if (w0 == 0) goto B10;
        // cmp w2, #1
        if (ArmCondition.LT) goto B8;
        System.Array.Clear(/* … */);
        if (x21 != 0) goto B11;
        goto B18;

    B7:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        if (x21 != 0) goto B11;
        goto B18;

    B10:
        if (x21 == 0) goto B18;

    B11:
        if (x23 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;

    B14:
        if (x0 == 0) goto B18;
        Core.Streaming.StreamingLivePerformanceController.LoadShortTimeline(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B18;
        UnresolvedCall();
        // cmp x24, x8
        if (ArmCondition.LT) goto B14;

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    public void ShowStageDecoration(int stageSetListIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w19 & (1UL << 31)) != 0) goto B9;
        if (x8 == 0) goto B8;
        // cmp w9, w19
        if (ArmCondition.LE) goto B9;

    B6:
        // cmp w21, w8
        if (ArmCondition.GE) goto B12;
        // cmp w19, w21
        Core.Streaming.StageManager.SetActiveStageDecoration(/* … */);
        if (x8 != 0) goto B6;

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Debug.LogError(/* … */);
        return;

    B12:
        TailCall(Sekai.Core.Streaming.StageManager.RefreshManaClips);
    }

    public void StopMusic(bool isResetLight)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B39;
        Core.Streaming.StreamingLivePerformanceController.Stop(/* … */);
        if (x0 == 0) goto B39;
        Core.Streaming.StreamingLivePerformanceController.ResetTimeline(/* … */);
        if (x0 == 0) goto B39;
        Core.Streaming.StreamingLivePerformanceController.UnbindTimeline(/* … */);
        if (x0 == 0) goto B39;
        _ = Core.Streaming.StreamingLiveController.CharacterManager;
        if (x0 == 0) goto B39;
        if (x22 == 0) goto B39;
        // cmp w8, #1
        if (ArmCondition.LT) goto B18;
        goto B11;

    B10:
        // cmp w23, w8
        if (ArmCondition.GE) goto B18;

    B11:
        if (x26 == 0) goto B39;
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        goto B16;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B16:
        if (x8 == 0) goto B39;
        goto B10;

    B18:
        Core.Streaming.StageManager.UnloadSoundBundles(/* … */);
        if (x8 == 0) goto B25;

    B20:
        // cmp x21, x9
        if (ArmCondition.GE) goto B25;
        if (x0 == 0) goto B39;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B39;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 != 0) goto B20;
        goto B39;

    B25:
        if (w20 == 0) goto B30;
        if (x0 == 0) goto B39;
        Core.Rendering.RenderLightingInterface.Reset(/* … */);
        if (x8 == 0) goto B39;
        if (x8 == 0) goto B39;

    B30:
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B38;
        if (x19 == 0) goto B39;
        // cmp w8, #1
        if (ArmCondition.LT) goto B38;

    B36:
        if (x0 == 0) goto B39;
        Streaming.StageObjectTransformResetController.Reset(/* … */);
        // cmp x20, x8
        if (ArmCondition.LT) goto B36;

    B38:
        return;

    B39:
        UnresolvedCall();
    }

    public void StopTimeline()
    {
        if (x0 == 0) goto B21;
        Core.Streaming.StreamingLivePerformanceController.StopShortTimeline(/* … */);
        if (x0 == 0) goto B21;
        Core.Streaming.StreamingLivePerformanceController.UnbindShortTimeline(/* … */);
        if (x0 == 0) goto B21;
        Core.Rendering.RenderLightingInterface.Reset(/* … */);
        Core.Streaming.StageManager.ResetShoutTime(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (x20 == 0) goto B21;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B9:
        if (x0 == 0) goto B21;
        Streaming.StageObjectTransformResetController.Reset(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B9;

    B11:
        if (x8 == 0) goto B18;

    B13:
        // cmp x20, x9
        if (ArmCondition.GE) goto B18;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 != 0) goto B13;
        goto B21;

    B18:
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B21;
        return;

    B21:
        UnresolvedCall();
    }

    private void UnloadSoundBundles()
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
        if (x0 == 0) goto B42;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B39;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B40;
        SoundManager.UnloadSoundBundle(/* … */);
        goto B4;

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        if (x20 == 0) goto B42;
        UnresolvedCall();
        if (w0 == 0) goto B20;
        // cmp w2, #1
        if (ArmCondition.LT) goto B21;
        System.Array.Clear(/* … */);
        goto B21;

    B20:

    B21:
        if (x0 == 0) goto B42;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B23:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        if ((w9 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B28;
        goto B29;

    B27:
        if ((w9 & (1UL << 0)) != 0) goto B29;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B38;
        UnresolvedCall();
        goto B23;

    B31:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B32:
        if (x19 == 0) goto B42;
        UnresolvedCall();
        if (w0 == 0) goto B36;
        // cmp w2, #1
        if (ArmCondition.LT) goto B37;
        System.Array.Clear(/* … */);
        goto B37;

    B36:

    B37:
        return;

    B38:
        UnresolvedCall();
        goto B41;

    B39:
        UnresolvedCall();
        goto B41;

    B40:
        UnresolvedCall();

    B41:

    B42:
        UnresolvedCall();
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B56;
        goto B56;
        goto B52;
        goto B56;

    B52:
        // cmp w1, #1
        if (ArmCondition.NE) goto B55;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B16;
        goto B58;

    B55:
        UnresolvedCall();
        goto B60;

    B56:
        // cmp w1, #1
        if (ArmCondition.NE) goto B59;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B32;

    B58:
        UnresolvedCall();

    B59:
        UnresolvedCall();

    B60:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UnloadUnusedAssets(bool isUnloadAssets = true, bool isGcCollect = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Core.Streaming.StageManager.<UnloadUnusedAssetsAndGcCollectCoroutine>d__99>(/* … */);
        if (x22 == 0) goto B4;
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B4:
        UnresolvedCall();
    }

    private IEnumerator UnloadUnusedAssetsAndGcCollectCoroutine(bool isUnloadAssets, bool isGcCollect)
    {
        // Generated implementations: 6, 440 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Core.Streaming.StageManager.<UnloadUnusedAssetsAndGcCollectCoroutine>d__99>(/* … */);
        if (x21 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    private void UnloadUnusedAssetsFromStageIntensity(float intensity)
    {
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B3;
        if (w8 == 0) goto B4;
        return;

    B3:
        if (w8 == 0) goto B5;

    B4:
        return;

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<Core.Streaming.StageManager.<UnloadUnusedAssetsAndGcCollectCoroutine>d__99>(/* … */);
        if (x20 == 0) goto B9;
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B9:
        UnresolvedCall();
    }

    public void UpdateCharacterSpotlight(int index, float intensity)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Streaming.StageCharacterSpotlight.UpdateParameter);

    B2:
        UnresolvedCall();
    }

    public void UpdateCharacterSpotlightPosition(Vector3 position)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Streaming.StageCharacterSpotlight.UpdateLightPosition);

    B2:
        UnresolvedCall();
    }

    public void UpdateDecorationShaderProperty(int stagePropIndex)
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
        if ((w19 & (1UL << 31)) != 0) goto B14;
        if (x8 == 0) goto B27;
        // cmp w8, w19
        if (ArmCondition.LE) goto B14;
        if (x0 == 0) goto B27;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        if (x0 == 0) goto B27;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x19 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;

    B11:
        if (x0 == 0) goto B27;
        Core.ShaderProperty.OnUpdate(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B11;

    B13:
        return;

    B14:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        if ((w8 & (1UL << 0)) == 0) goto B21;
        if (w8 == 0) goto B22;

    B18:
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B19:
        if (w8 == 0) goto B24;

    B20:
        CP.LogUtility.LogError(/* … */);
        return;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B24:
        UnresolvedCall();
        goto B20;

    B25:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 != 0) goto B16;
        goto B15;

    B27:
        UnresolvedCall();
    }

    public void UpdateScreenFade(Color color, float fade)
    {
        // fcmp s4, s5
        // fcmp s4, #0.0
        // fcmp s0, s4
        if (ArmCondition.LE) goto B4;
        if (x10 == 0) goto B14;
        if (x10 == 0) goto B14;
        goto B7;

    B4:
        if (x10 == 0) goto B14;
        if (x10 == 0) goto B14;

    B7:
        // fcmp s0, s1
        // cmp w9, w8
        if (ArmCondition.EQ) goto B13;
        // fcmp s0, s1
        if (ArmCondition.LT) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<Core.Streaming.StageManager.<UnloadUnusedAssetsAndGcCollectCoroutine>d__99>(/* … */);
        if (x20 == 0) goto B14;
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public void UpdateScreenFadeFromTimeline(Color color, float fade)
    {
        // fcmp s4, s5
        // fcmp s4, #0.0
        // fcmp s4, s0
        if (ArmCondition.LE) goto B4;
        if (x10 == 0) goto B8;
        if (x10 == 0) goto B8;
        goto B7;

    B4:
        if (x10 == 0) goto B8;
        if (x10 == 0) goto B8;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void UpdateStageLight(float intensity)
    {
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        // fcmp s0, s1
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B5;
        if (w8 == 0) goto B6;
        return;

    B5:
        if (w8 == 0) goto B7;

    B6:
        return;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<Core.Streaming.StageManager.<UnloadUnusedAssetsAndGcCollectCoroutine>d__99>(/* … */);
        if (x20 == 0) goto B11;
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B11:
        UnresolvedCall();
    }

    public float get_CameraPitch()
    {
        return Result();
    }

    public bool get_IsFinishedMoivePreLoad()
    {
        return Result();
    }

    public StreamingLivePerformanceController get_LivePerformanceController()
    {
        return Result();
    }

    public IMusicManipulator get_MusicManipulator()
    {
        return Result();
    }

    public float get_TimelineScreenFade()
    {
        return Result();
    }

    public Color get_TimelineScreenFadeColor()
    {
        return Result();
    }

    public void set_CameraPitch(float value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        if (x8 == 0) goto B14;
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;
        goto B11;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B11:
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        // fcmp s0, s1
        // fcmp s0, #0.0
        return;

    B14:
        UnresolvedCall();
    }

    private void set_IsFinishedMoivePreLoad(bool value)
    {
        return;
    }

}
