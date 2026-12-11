// Sekai.Core.Streaming.StageManager
namespace Sekai.Core.Streaming;

class StageManager
{
    public StageManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private static void AppendContainerStatus(StringBuilder builder, MovieMaterialPlayer.MovieMaterialContainer container, string label)
    {
        if (x1 == 0) goto B2;
        TailCall(Sekai.Core.Streaming.StageManager.AppendManaMovieMaterialStatus);

    B2:
        return;
    }

    private static void AppendManaMovieMaterialStatus(StringBuilder builder, CriManaMovieMaterial[] manaMovieMaterials, string[] assetNames, string label)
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
        if (x19 == 0) goto B42;
        // cmp w8, #1
        if (ArmCondition.LT) goto B42;
        if (x22 == 0) goto B32;
        goto B8;

    B6:
        System.Text.StringBuilder.Append(/* … */);

    B7:
        // cmp x23, x8
        if (ArmCondition.GE) goto B42;

    B8:
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        goto B12;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B12:
        if (x24 == 0) goto B41;
        if (x0 == 0) goto B7;
        _ = CriWare.CriMana.Player.status;
        // cmp w0, #0
        // ccmp w0, #7, #4, ne
        if (ArmCondition.EQ) goto B7;
        if (x21 == 0) goto B18;
        // cmp x23, x8
        if (ArmCondition.GE) goto B18;
        goto B19;

    B18:

    B19:
        System.Text.StringBuilder.Append(/* … */);
        if (x0 == 0) goto B41;
        System.Text.StringBuilder.Append(/* … */);
        if (x0 == 0) goto B41;
        System.Text.StringBuilder.Append(/* … */);
        if (x0 == 0) goto B41;
        System.Text.StringBuilder.Append(/* … */);
        UnresolvedCall();
        if (x26 == 0) goto B41;
        System.Text.StringBuilder.Append(/* … */);
        if (x0 == 0) goto B41;
        System.Text.StringBuilder.Append(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if (x26 == 0) goto B41;
        // cmp w0, #0
        System.Text.StringBuilder.Append(/* … */);
        if (x0 == 0) goto B41;
        System.Text.StringBuilder.Append(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B41;
        _ = UnityEngine.GameObject.activeInHierarchy;
        if (x25 == 0) goto B41;
        System.Text.StringBuilder.Append(/* … */);
        if (x0 == 0) goto B41;
        System.Text.StringBuilder.Append(/* … */);
        _ = UnityEngine.Behaviour.enabled;
        if (x25 == 0) goto B41;
        System.Text.StringBuilder.Append(/* … */);
        if (x0 != 0) goto B6;
        goto B41;

    B32:
        goto B34;

    B33:
        // cmp x21, x8
        if (ArmCondition.GE) goto B42;

    B34:
        if (w8 == 0) goto B37;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B33;
        goto B38;

    B37:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B33;

    B38:
        if (x20 == 0) goto B41;
        if (x0 == 0) goto B33;
        _ = CriWare.CriMana.Player.status;
        // cmp w0, #0
        // ccmp w0, #7, #4, ne
        if (ArmCondition.EQ) goto B33;

    B41:
        UnresolvedCall();

    B42:
        return;
    }

    private static void AppendManaMovieMaterialStatus(StringBuilder builder, MovieMaterialPlayer player)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        if (x8 == 0) goto B5;
        Core.Streaming.StageManager.AppendManaMovieMaterialStatus(/* … */);

    B5:
        if (x8 == 0) goto B7;
        TailCall(Sekai.Core.Streaming.StageManager.AppendManaMovieMaterialStatus);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void ApplyScreenFade()
    {
        // fcmp s0, s1
        if (ArmCondition.LE) goto B4;
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        goto B10;

    B4:
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;

    B10:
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
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B6:
        Core.Streaming.StageManager.BindComponents<object>(/* … */);
        Core.Streaming.StageManager.BindComponents<object>(/* … */);
        Core.Streaming.StageManager.BindComponents<object>(/* … */);
        if (x20 == 0) goto B13;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;

    B10:
        if (x0 == 0) goto B13;
        LivePerformance.ActivationTrackBindSetup.BindTimeline(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B10;

    B12:
        return;

    B13:
        UnresolvedCall();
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
        if (x8 == 0) goto B81;
        if (x0 == 0) goto B81;
        Core.Streaming.StreamingLivePerformanceController.BindShortTimeline<object>(/* … */);
        if (x8 == 0) goto B81;
        if (x0 == 0) goto B81;
        Core.Streaming.StreamingLivePerformanceController.BindShortTimeline<object>(/* … */);
        if (x8 == 0) goto B81;
        if (x8 == 0) goto B81;
        if (w9 == 0) goto B66;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B81;
        Core.Streaming.StreamingLivePerformanceController.BindShortTimeline<object>(/* … */);
        if (x8 == 0) goto B81;
        if (x8 == 0) goto B81;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B66;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B81;
        Core.Streaming.StreamingLivePerformanceController.BindShortTimeline<object>(/* … */);
        if (x8 == 0) goto B81;
        if (x8 == 0) goto B81;
        // cmp x9, #3
        if (ArmCondition.LO) goto B66;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B81;
        Core.Streaming.StreamingLivePerformanceController.BindShortTimeline<object>(/* … */);

    B19:
        if (x8 == 0) goto B81;
        if (x8 == 0) goto B81;
        // cmp x26, x9
        if (ArmCondition.HS) goto B66;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B81;
        Core.Streaming.StreamingLivePerformanceController.BindShortTimeline<object>(/* … */);
        // cmp x26, #0xa
        if (ArmCondition.NE) goto B19;
        if (x8 == 0) goto B81;
        if (x0 == 0) goto B81;
        Core.Streaming.StreamingLivePerformanceController.BindShortTimeline<object>(/* … */);
        if (x8 == 0) goto B81;
        if (x0 == 0) goto B81;
        Core.Streaming.StreamingLivePerformanceController.BindShortTimeline<object>(/* … */);
        if (x8 == 0) goto B81;
        if (x0 == 0) goto B81;
        Core.Streaming.StreamingLivePerformanceController.BindShortTimeline<object>(/* … */);
        if (x0 == 0) goto B81;
        Core.Streaming.StreamingLivePerformanceController.BindShortTimeline(/* … */);
        if (x8 == 0) goto B81;
        if (x8 == 0) goto B81;
        if (x8 == 0) goto B72;
        if (x0 != 0) goto B73;
        goto B81;

    B72:
        if (x0 == 0) goto B81;

    B73:
        Core.Streaming.StreamingLivePerformanceController.BindShortTimeline<object>(/* … */);
        if (x8 == 0) goto B81;
        if (x8 == 0) goto B81;
        if (x8 == 0) goto B77;
        if (x0 != 0) goto B78;
        goto B81;

    B77:
        if (x0 == 0) goto B81;

    B78:
        Core.Streaming.StreamingLivePerformanceController.BindShortTimeline<object>(/* … */);
        Core.Streaming.StageManager.BindCommonComponentsToShortTimeline(/* … */);
        if (x8 == 0) goto B81;
        goto B45;

    B44:
        if (x8 == 0) goto B81;

    B45:
        // cmp w21, w9
        if (ArmCondition.GE) goto B50;
        if (x20 == 0) goto B81;
        _ = UnityEngine.GameObject.activeInHierarchy;
        if (w0 == 0) goto B44;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x0 == 0) goto B81;
        Core.Streaming.StreamingLivePerformanceController.BindShortTimeline(/* … */);
        Core.Streaming.StageManager.BindCommonComponentsToShortTimeline(/* … */);
        goto B44;

    B50:
        if (x0 == 0) goto B81;
        Core.Streaming.StreamingLivePerformanceController.BindShortTimelineCriTracks(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B81;
        Core.Streaming.MovieMaterialManager.BindMovieMaterialPlayer(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B81;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B81;
        _ = UnityEngine.Transform.parent;
        if (x8 == 0) goto B81;
        UnresolvedCall();
        CallConstructor<LivePerformance.SekaiManaResolver>(/* … */);
        if (x20 == 0) goto B81;
        Core.Streaming.StreamingLivePerformanceController.SetManaResolverShort(/* … */);
        if (x8 == 0) goto B62;

    B58:
        // cmp x22, x9
        if (ArmCondition.GE) goto B62;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B81;
        Core.Streaming.StreamingLivePerformanceController.BindShortTimeline<object>(/* … */);
        if (x8 != 0) goto B58;

    B81:
        UnresolvedCall();

    B62:
        if (x0 == 0) goto B81;
        Core.Streaming.StreamingLivePerformanceController.SetupStageSwitchClipShort(/* … */);
        if (x0 == 0) goto B81;
        Core.Streaming.StreamingLivePerformanceController.SetupRenderGlobalSettingsClipShort(/* … */);
        if (x0 == 0) goto B81;
        Core.Streaming.StreamingLivePerformanceController.SetupRenderGlobalScreenFadeClipShort(/* … */);
        return;

    B66:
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
        if (x8 == 0) goto B78;
        if (x0 == 0) goto B78;
        Core.Streaming.StreamingLivePerformanceController.BindTimeline<object>(/* … */);
        if (x8 == 0) goto B78;
        if (x0 == 0) goto B78;
        Core.Streaming.StreamingLivePerformanceController.BindTimeline<object>(/* … */);
        if (x8 == 0) goto B78;
        if (x8 == 0) goto B78;
        if (w9 == 0) goto B73;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B78;
        Core.Streaming.StreamingLivePerformanceController.BindTimeline<object>(/* … */);
        if (x8 == 0) goto B78;
        if (x8 == 0) goto B78;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B73;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x22 == 0) goto B78;
        Core.Streaming.StreamingLivePerformanceController.BindTimeline<object>(/* … */);
        if (x8 == 0) goto B78;
        if (x8 == 0) goto B78;
        // cmp x9, #3
        if (ArmCondition.LO) goto B73;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x22 == 0) goto B78;
        Core.Streaming.StreamingLivePerformanceController.BindTimeline<object>(/* … */);

    B19:
        if (x8 == 0) goto B78;
        if (x8 == 0) goto B78;
        // cmp x27, x9
        if (ArmCondition.HS) goto B73;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B78;
        Core.Streaming.StreamingLivePerformanceController.BindTimeline<object>(/* … */);
        // cmp x27, #0xa
        if (ArmCondition.NE) goto B19;
        if (x8 == 0) goto B78;
        if (x0 == 0) goto B78;
        Core.Streaming.StreamingLivePerformanceController.BindTimeline<object>(/* … */);
        if (x8 == 0) goto B78;
        if (x0 == 0) goto B78;
        Core.Streaming.StreamingLivePerformanceController.BindTimeline<object>(/* … */);
        if (x8 == 0) goto B78;
        if (x0 == 0) goto B78;
        Core.Streaming.StreamingLivePerformanceController.BindTimeline<object>(/* … */);
        if (x0 == 0) goto B78;
        Core.Streaming.StreamingLivePerformanceController.BindTimeline(/* … */);
        Core.Streaming.StageManager.BindCommonComponentsToTimeline(/* … */);
        if (x0 == 0) goto B78;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B43;
        if (x0 == 0) goto B78;

    B35:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B78;
        // cmp w21, w8
        if (ArmCondition.GE) goto B43;
        if (x0 == 0) goto B78;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B78;
        // cmp w9, w10
        if (ArmCondition.HS) goto B73;
        System.Int32.ToString(/* … */);
        System.String.Format(/* … */);
        if (x22 == 0) goto B78;
        Core.Streaming.StreamingLivePerformanceController.BindTimeline(/* … */);
        Core.Streaming.StageManager.BindCommonComponentsToTimeline(/* … */);
        if (x0 != 0) goto B35;
        goto B78;

    B43:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B78;
        Core.Streaming.MovieMaterialManager.BindMovieMaterialPlayer(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B78;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B78;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B78;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B78;
        UnresolvedCall();
        CallConstructor<LivePerformance.SekaiManaResolver>(/* … */);
        if (x21 == 0) goto B78;
        Core.Streaming.StreamingLivePerformanceController.SetManaResolver(/* … */);
        if (x8 == 0) goto B55;

    B51:
        // cmp x23, x9
        if (ArmCondition.GE) goto B55;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B78;
        Core.Streaming.StreamingLivePerformanceController.BindTimeline<object>(/* … */);
        if (x8 != 0) goto B51;
        goto B78;

    B55:
        if (x8 == 0) goto B75;

    B57:
        // cmp x23, x9
        if (ArmCondition.GE) goto B75;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B78;
        Core.Streaming.StreamingLivePerformanceController.BindTimeline<object>(/* … */);
        if (x8 != 0) goto B57;

    B78:
        UnresolvedCall();

    B75:
        if (x8 == 0) goto B78;
        if (x8 == 0) goto B78;
        if (x0 == 0) goto B78;
        Core.Streaming.CharacterManager.BindTimeline(/* … */);
        UnresolvedCall();
        CallConstructor<LivePerformance.SekaiAtomResolver>(/* … */);
        if (x21 == 0) goto B78;
        Core.Streaming.StreamingLivePerformanceController.SetAtomResolver(/* … */);
        UnresolvedCall();
        CallConstructor<LivePerformance.SekaiAtomResolver>(/* … */);
        if (x21 == 0) goto B78;
        Core.Streaming.StreamingLivePerformanceController.SetAtomResolver(/* … */);
        UnresolvedCall();
        CallConstructor<LivePerformance.SekaiAtomResolver>(/* … */);
        if (x21 == 0) goto B78;
        Core.Streaming.StreamingLivePerformanceController.SetAtomResolver(/* … */);
        if (x0 == 0) goto B78;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B78;
        Core.Streaming.StreamingLivePerformanceController.SetupStageSwitchClip(/* … */);
        if (x0 == 0) goto B78;
        Core.Streaming.StreamingLivePerformanceController.SetupRenderGlobalSettingsClip(/* … */);
        if (x0 == 0) goto B78;
        Core.Streaming.StreamingLivePerformanceController.SetupRenderGlobalScreenFadeClip(/* … */);
        if (x8 == 0) goto B72;
        CallIndirect(x9);

    B72:
        return;

    B73:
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

    private void CollectStopWaitMoviePlayer(int index, MovieMaterialPlayer player)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B6:
        if (x19 == 0) goto B12;
        Core.Streaming.MovieMaterialPlayer.Stop(/* … */);
        if (x0 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B9:
        return;

    B10:
        if (x0 == 0) goto B12;
        TailCall(Unresolved);

    B12:
        UnresolvedCall();
    }

    private void CollectStopWaitMoviePlayers(MovieMaterialManager manager)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x19 == 0) goto B8;
        TailCall(Sekai.Core.Streaming.MovieMaterialManager.BindMovieMaterialPlayer);

    B8:
        UnresolvedCall();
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
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();

    B26:
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        if (x0 == 0) goto B23;
        _ = Core.Streaming.StreamingLiveController.MusicManipulator;
        if (x0 == 0) goto B23;
        if (x9 == 0) goto B29;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B9;

    B29:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B25;
        goto B23;

    B13:
        return;

    B30:
        CallIndirect(x9);
        if (x0 == 0) goto B23;

    B25:
        _ = Core.Streaming.StreamingLiveController.MusicManipulator;
        if (x0 == 0) goto B23;
        if (x9 == 0) goto B32;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B18;

    B32:
        UnresolvedCall();
        TailJumpIndirect(x3);

    B33:
        TailJumpIndirect(x3);

    B23:
        UnresolvedCall();
    }

    public Transform GetDecorationTransformByAssetName(string assetName)
    {
        // Generated implementations: 1, 16 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B14;
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        if (x20 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Array.FindIndex<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B13;
        if ((w0 & (1UL << 31)) != 0) goto B13;
        // cmp w0, w9
        if (ArmCondition.GE) goto B13;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;
        if (x19 == 0) goto B14;
        TailCall(UnityEngine.GameObject.get_transform);

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    public string GetPendingStopWaitStatusText()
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
        UnresolvedCall();
        CallConstructor<System.Text.StringBuilder>(/* … */);
        if (x0 == 0) goto B40;
        if (x20 == 0) goto B27;
        goto B6;

    B5:
        if (x0 == 0) goto B40;

    B6:
        // cmp w21, w8
        if (ArmCondition.GE) goto B41;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        goto B11;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B11:
        if (x22 == 0) goto B40;
        if (x8 == 0) goto B15;
        Core.Streaming.StageManager.IsManaMovieMaterialsStopped(/* … */);
        if (w0 != 0) goto B16;
        goto B20;

    B15:
        Core.Streaming.StageManager.IsManaMovieMaterialsStopped(/* … */);
        if (w0 == 0) goto B20;

    B16:
        if (x8 == 0) goto B19;
        Core.Streaming.StageManager.IsManaMovieMaterialsStopped(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        goto B20;

    B19:
        Core.Streaming.StageManager.IsManaMovieMaterialsStopped(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B20:
        _ = System.Text.StringBuilder.Length;
        // cmp w0, #1
        if (ArmCondition.LT) goto B22;
        System.Text.StringBuilder.Append(/* … */);

    B22:
        System.Text.StringBuilder.Append(/* … */);
        if (x0 == 0) goto B40;
        System.Text.StringBuilder.Append(/* … */);
        if (x0 == 0) goto B40;
        System.Text.StringBuilder.Append(/* … */);
        Core.Streaming.StageManager.AppendManaMovieMaterialStatus(/* … */);
        goto B5;

    B25:
        Core.Streaming.StageManager.IsManaMovieMaterialsStopped(/* … */);
        if (w0 != 0) goto B39;
        goto B40;

    B27:
        // cmp w21, w8
        if (ArmCondition.GE) goto B41;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B31;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B32;
        goto B39;

    B31:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B39;

    B32:
        if (x22 == 0) goto B40;
        if (x8 == 0) goto B36;
        Core.Streaming.StageManager.IsManaMovieMaterialsStopped(/* … */);
        if (w0 != 0) goto B37;
        goto B40;

    B36:
        Core.Streaming.StageManager.IsManaMovieMaterialsStopped(/* … */);
        if (w0 == 0) goto B40;

    B37:
        if (x8 != 0) goto B25;
        Core.Streaming.StageManager.IsManaMovieMaterialsStopped(/* … */);
        if (w0 == 0) goto B40;

    B39:
        if (x0 != 0) goto B27;

    B40:
        UnresolvedCall();

    B41:
        if (x20 == 0) goto B40;
        _ = System.Text.StringBuilder.Length;
        // cmp w0, #0
        if (ArmCondition.LE) goto B45;
        CallIndirect(x9);
        if (x0 == 0) goto B40;
        System.String.TrimEnd(/* … */);
        goto B46;

    B45:

    B46:
        return Result();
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

    private static bool IsManaMovieMaterialsStopped(CriManaMovieMaterial[] manaMovieMaterials)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;
        goto B6;

    B5:
        // cmp x21, x8
        if (ArmCondition.GE) goto B14;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        goto B10;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B10:
        if (x20 == 0) goto B15;
        if (x0 == 0) goto B5;
        _ = CriWare.CriMana.Player.status;
        // cmp w0, #7
        // ccmp w0, #0, #4, ne
        if (ArmCondition.EQ) goto B5;
        return Result();

    B14:
        return Result();

    B15:
        UnresolvedCall();
    }

    private static bool IsMoviePlayerStopped(MovieMaterialPlayer player)
    {
        if (x0 == 0) goto B8;
        if (x8 == 0) goto B5;
        Core.Streaming.StageManager.IsManaMovieMaterialsStopped(/* … */);
        if (w0 == 0) goto B6;

    B3:
        if (x8 == 0) goto B7;
        TailCall(Sekai.Core.Streaming.StageManager.IsManaMovieMaterialsStopped);

    B5:
        Core.Streaming.StageManager.IsManaMovieMaterialsStopped(/* … */);
        if (w0 != 0) goto B3;

    B6:
        return Result();

    B7:
        TailCall(Sekai.Core.Streaming.StageManager.IsManaMovieMaterialsStopped);

    B8:
        UnresolvedCall();
    }

    public bool IsSpotlightTargetCharacter(int index)
    {
        if (x8 == 0) goto B5;
        // cmp w8, w1
        return Result();

    B5:
        UnresolvedCall();
    }

    private static bool IsStopWaitFinishedStatus(Player.Status status)
    {
        // cmp w0, #0
        // ccmp w0, #7, #4, ne
        return Result();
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

    B31:
        UnresolvedCall();
        System.String.Format(/* … */);
        UnityEngine.AssetBundle.LoadAsset<object>(/* … */);
        // cmp x27, x8
        if (ArmCondition.HS) goto B27;
        UnresolvedCall();
        // cmp x27, x8
        if (ArmCondition.HS) goto B27;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B14;
        // cmp x27, x8
        if (ArmCondition.LT) goto B31;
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
        if ((w0 & (1UL << 0)) == 0) goto B12;

    B17:
        return;

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        SoundManager.LoadSoundBundle(/* … */);
        if (x0 == 0) goto B18;
        UnresolvedCall();
        if (x19 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;

    B12:
        TailCall(Unresolved);

    B18:
        UnresolvedCall();
    }

    private void OnApplicationPause(bool pause)
    {
        if (x8 == 0) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        if ((w1 & (1UL << 0)) != 0) goto B9;
        TailCall(Sekai.Core.Streaming.StageManager.ForceAdjustTimeline);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void OnDisable()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        _ = UnityEngine.GameObject.activeInHierarchy;
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    private void OnStop(Action onStop)
    {
        if (x1 == 0) goto B10;
        CallIndirect(x9);

    B10:
        TailCall(Sekai.Core.Streaming.StageManager.UnloadUnusedAssets);
    }

    private string PathResolveFunc(string videoName, MovieType movieType)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Core.Streaming.MovieMaterialManager.GetPath);

    B5:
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
        if (ArmCondition.LE) goto B15;
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B10;
        TailCall(Sekai.Core.Streaming.StageManager.ResumeMusicTimeline);

    B15:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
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
        // Generated implementations: 3, 104 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B106;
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

    B106:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B82;
        UnresolvedCall();

    B82:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (x8 == 0) goto B92;
        if ((w9 & (1UL << 0)) != 0) goto B84;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B9:
        if (w8 == 0) goto B95;
        if (x21 != 0) goto B96;
        goto B63;

    B84:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B107;
        UnresolvedCall();

    B107:
        UnresolvedCall();
        // cmp w24, w22
        if (ArmCondition.GT) goto B89;
        if ((w8 & (1UL << 0)) == 0) goto B89;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w9 != 0) goto B88;
        UnresolvedCall();

    B88:
        UnityEngine.Debug.LogError(/* … */);
        goto B79;

    B89:
        if ((w8 & (1UL << 0)) != 0) goto B90;
        UnresolvedCall();

    B90:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B109;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x22 == 0) goto B92;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B92;
        Core.Streaming.StreamingLivePerformanceController.DestroyEffectTrackObjects(/* … */);
        if (x0 == 0) goto B92;
        Core.Streaming.StreamingLivePerformanceController.DestroyScreenChangeEffectTrackObjects(/* … */);

    B109:
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x22 == 0) goto B92;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B92;
        // cmp w8, #1
        if (ArmCondition.LT) goto B33;

    B32:
        Core.Streaming.StageManager.LoadSoundBundle(/* … */);
        // cmp x24, x8
        if (ArmCondition.LT) goto B32;

    B33:
        if (x0 == 0) goto B92;
        Core.Streaming.StreamingLivePerformanceController.SetShortTimeline(/* … */);
        Core.Streaming.StageManager.BindShortTimeline(/* … */);
        if (x0 == 0) goto B92;
        Core.Rendering.RenderLightingInterface.Reset(/* … */);
        Core.Streaming.StageManager.ResetShoutTime(/* … */);
        if (x8 == 0) goto B42;

    B110:
        // cmp x22, x9
        if (ArmCondition.GE) goto B42;
        if (x0 == 0) goto B92;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B92;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 != 0) goto B110;

    B92:
        UnresolvedCall();

    B42:
        if (x8 == 0) goto B92;
        if (x8 == 0) goto B92;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B50;
        if (x22 == 0) goto B92;
        // cmp w8, #1
        if (ArmCondition.LT) goto B50;

    B48:
        if (x0 == 0) goto B92;
        Streaming.StageObjectActiveController.OnPlayMcTimeline(/* … */);
        // cmp w23, w8
        if (ArmCondition.LT) goto B48;

    B50:
        if ((w8 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();

    B52:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B58;
        if (x22 == 0) goto B92;
        // cmp w8, #1
        if (ArmCondition.LT) goto B58;

    B56:
        if (x0 == 0) goto B92;
        Streaming.StageObjectTransformResetController.Reset(/* … */);
        // cmp x23, x8
        if (ArmCondition.LT) goto B56;

    B58:
        if (x0 == 0) goto B92;
        CallIndirect(x9);
        if (x21 == 0) goto B92;
        if (x0 == 0) goto B118;
        // cmp w11, w10
        if (ArmCondition.HS) goto B119;
        // cmp w12, w10
        if (ArmCondition.LO) goto B120;

    B117:
        // cmp x10, x9
        goto B121;

    B95:
        UnresolvedCall();
        if (x21 != 0) goto B96;

    B63:
        if (w9 != 0) goto B65;
        UnresolvedCall();

    B65:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B96:
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        Core.Streaming.StageManager.StopTimeline(/* … */);

    B79:
        return;

    B118:
        goto B121;

    B119:
        // cmp x8, x9
        // cmp w12, w10
        if (ArmCondition.HS) goto B117;

    B120:

    B121:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B92;
        Core.Streaming.StreamingLivePerformanceController.PlayShortTimeline(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B67;
        goto B100;

    B67:
        if (x0 == 0) goto B92;
        _ = Core.Streaming.StreamingLiveController.MusicManipulator;
        if (x0 == 0) goto B92;
        if (x9 == 0) goto B98;

    B71:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B74;
        if (ArmCondition.NE) goto B71;

    B98:
        UnresolvedCall();
        goto B99;

    B74:

    B99:
        CallIndirect(x9);

    B100:
        if (x8 == 0) goto B92;
        if ((w8 & (1UL << 0)) != 0) goto B79;
        // cmp w8, #1
        if (ArmCondition.NE) goto B79;
        Core.Streaming.StageManager.ForceAdjustTimeline(/* … */);
        goto B79;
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
        // Generated implementations: 6, 584 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void PreLoadMusic(int musicSetListIndex, Action onStop, Action onPause, Action onResume)
    {
        // Generated implementations: 1, 72 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B21;
        // cmp w9, w22
        if (ArmCondition.LE) goto B24;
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

    B24:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w9 != 0) goto B26;
        UnresolvedCall();

    B26:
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
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;
        if (x8 == 0) goto B22;
        if ((w9 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B24:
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
        if ((w8 & (1UL << 0)) == 0) goto B19;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w9 != 0) goto B28;
        UnresolvedCall();

    B28:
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
        // cmp w8, #1
        if (ArmCondition.EQ) goto B17;
        _ = UnityEngine.AI.NavMeshDataInstance.valid;
        if (w0 != 0) goto B18;

    B15:
        if (x0 != 0) goto B19;
        goto B12;

    B17:
        Core.Streaming.StageManager.StopMusic(/* … */);
        _ = UnityEngine.AI.NavMeshDataInstance.valid;
        if (w0 == 0) goto B15;

    B18:
        UnityEngine.AI.NavMeshDataInstance.Remove(/* … */);
        if (x0 == 0) goto B12;

    B19:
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

    private void RemoveDestroyedStopWaitMoviePlayers()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B15;
        // cmp w20, #1
        if (ArmCondition.MI) goto B14;
        goto B6;

    B5:
        // cmp w20, #0
        if (ArmCondition.LE) goto B14;

    B6:
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        goto B11;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B11:
        if (x22 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        goto B5;

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    private void ResetLight()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Core.Rendering.RenderLightingInterface.Reset);

    B5:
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
        if (x9 == 0) goto B20;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B8;

    B20:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 == 0) goto B17;

    B21:
        if (x9 == 0) goto B22;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B13;

    B22:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B23:
        CallIndirect(x9);
        if (x0 != 0) goto B21;

    B17:
        UnresolvedCall();

    B24:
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
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B24;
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
        if ((w20 & (1UL << 31)) != 0) goto B11;
        if (x8 == 0) goto B8;
        // cmp w9, w20
        if (ArmCondition.LE) goto B11;
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.GameObject.SetActive);

    B11:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Debug.LogError(/* … */);
        return;

    B8:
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
        if (x0 == 0) goto B5;
        TailCall(Sekai.Core.Rendering.RenderLightingInterface.SetFlareLightPosition);

    B5:
        UnresolvedCall();
    }

    public void Setup(string streamingDataId, StreamingLiveData data, StreamingLiveController controller, Transform characterRoot)
    {
        // Generated implementations: 1, 64 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B43;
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

    B43:
        UnresolvedCall();
        if (x19 == 0) goto B55;
        _ = UnityEngine.Component.transform;
        Core.Streaming.StageFactory.CreateStage(/* … */);
        UnresolvedCall();
        _ = Streaming.StreamingLiveData.StageDecorations;
        UnresolvedCall();
        if (x23 == 0) goto B55;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w9, #1
        if (ArmCondition.LT) goto B44;

    B6:
        // cmp w8, w9
        if (ArmCondition.HS) goto B39;
        _ = UnityEngine.Component.transform;
        Core.Streaming.StageFactory.CreateStageProp(/* … */);
        if (x21 == 0) goto B55;
        // cmp w22, w8
        if (ArmCondition.HS) goto B39;
        UnresolvedCall();
        if (x8 == 0) goto B55;
        // cmp w9, w10
        if (ArmCondition.HS) goto B39;
        System.Int32.ToString(/* … */);
        System.String.Format(/* … */);
        if (x25 == 0) goto B55;
        UnityEngine.Object.set_name(/* … */);
        Core.Streaming.StageManager.SetActiveStageDecoration(/* … */);
        // cmp w8, w9
        if (ArmCondition.LT) goto B6;

    B44:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B55;
        goto B46;

    B15:
        if (x8 == 0) goto B55;

    B46:
        // cmp x21, x8
        if (ArmCondition.GE) goto B34;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x8 == 0) goto B55;
        // cmp x21, x9
        if (ArmCondition.HS) goto B39;
        if (x26 == 0) goto B55;
        UnresolvedCall();
        if (x8 == 0) goto B55;
        UnresolvedCall();
        if (x27 == 0) goto B55;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x8 == 0) goto B55;

    B50:
        // cmp w9, w8
        if (ArmCondition.GE) goto B15;
        if (x27 != 0) goto B27;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B27:
        System.Array.FindIndex<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B55;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B55;
        // cmp w27, w9
        if (ArmCondition.HS) goto B39;
        if (x9 == 0) goto B55;
        // cmp w10, w11
        if (ArmCondition.HS) goto B39;
        UnresolvedCall();
        if (x8 != 0) goto B50;

    B55:
        UnresolvedCall();

    B34:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B55;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B55;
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
        if (x21 == 0) goto B55;
        Core.Streaming.StreamingLivePerformanceController.Setup(/* … */);
        Core.Streaming.StageManager.SetupShortTimeline(/* … */);
        if (x0 == 0) goto B55;
        Core.Rendering.RenderLightingInterface.Reset(/* … */);
        return;

    B39:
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
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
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
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B14:
        UnresolvedCall();
    }

    private void SetupMusicSetlist(StreamingLiveData data)
    {
        if (x1 == 0) goto B5;
        TailCall(Unresolved);

    B5:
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
        if (w0 != 0) goto B19;

    B13:
        return;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B19:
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
        if (x21 != 0) goto B19;
        goto B18;

    B7:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        if (x21 != 0) goto B19;
        goto B18;

    B10:
        if (x21 == 0) goto B18;

    B19:
        if (x22 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;

    B14:
        if (x0 == 0) goto B18;
        Core.Streaming.StreamingLivePerformanceController.LoadShortTimeline(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B18;
        UnresolvedCall();
        // cmp x23, x8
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
        if ((w19 & (1UL << 31)) != 0) goto B13;
        if (x8 == 0) goto B8;
        // cmp w9, w19
        if (ArmCondition.LE) goto B13;

    B6:
        // cmp w21, w8
        if (ArmCondition.GE) goto B12;
        // cmp w19, w21
        Core.Streaming.StageManager.SetActiveStageDecoration(/* … */);
        if (x8 != 0) goto B6;

    B8:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Debug.LogError(/* … */);
        return;

    B12:
        TailCall(Sekai.Core.Streaming.StageManager.RefreshManaClips);
    }

    public void StopAllMovies()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (x8 == 0) goto B5;

    B2:
        Core.Streaming.StageManager.RemoveDestroyedStopWaitMoviePlayers(/* … */);
        if (x8 != 0) goto B6;
        goto B21;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B5:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        Core.Streaming.StageManager.RemoveDestroyedStopWaitMoviePlayers(/* … */);
        if (x8 == 0) goto B21;

    B6:
        if ((w8 & (1UL << 0)) == 0) goto B13;
        if (w8 == 0) goto B14;

    B8:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;

    B9:
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B10:
        if (w8 == 0) goto B18;

    B11:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;

    B12:
        return;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B15:
        if (x20 == 0) goto B21;
        Core.Streaming.MovieMaterialManager.BindMovieMaterialPlayer(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B19:
        if (x20 == 0) goto B21;
        TailCall(Sekai.Core.Streaming.MovieMaterialManager.BindMovieMaterialPlayer);

    B21:
        UnresolvedCall();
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
        if (x8 == 0) goto B39;
        if (x8 == 0) goto B39;
        if (x8 == 0) goto B39;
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

    B39:
        UnresolvedCall();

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

    B21:
        UnresolvedCall();

    B18:
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B21;
        return;
    }

    public void StopTimelineForExit()
    {
        if (x0 == 0) goto B3;
        Core.Streaming.StreamingLivePerformanceController.StopShortTimeline(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.Core.Streaming.StreamingLivePerformanceController.UnbindShortTimeline);

    B3:
        return;

    B4:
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
        if ((w9 & (1UL << 0)) != 0) goto B61;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B61:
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
        if ((w9 & (1UL << 0)) != 0) goto B62;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B28;
        goto B29;

    B62:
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
        if ((w1 & (1UL << 0)) != 0) goto B9;
        if (w20 != 0) goto B9;

    B8:
        return;

    B9:
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        return;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        if (x0 != 0) goto B8;
        return;
        goto B15;

    B15:
        // cmp w1, #1
        if (ArmCondition.NE) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
    }

    private IEnumerator UnloadUnusedAssetsAndGcCollectCoroutine(bool isUnloadAssets, bool isGcCollect)
    {
        // Generated implementations: 6, 524 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    private void UnloadUnusedAssetsFromStageIntensity(float intensity)
    {
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B13;
        if (w8 == 0) goto B14;
        return;

    B13:
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B14:
        return;

    B16:
        TailCall(Sekai.Core.Streaming.StageManager.UnloadUnusedAssets);
    }

    private IEnumerator UnloadUnusedAssetsRunnerCoroutine(bool isUnloadAssets, bool isGcCollect)
    {
        // Generated implementations: 7, 640 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public void UpdateCharacterSpotlight(int index, float intensity)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Streaming.StageCharacterSpotlight.UpdateParameter);

    B5:
        UnresolvedCall();
    }

    public void UpdateCharacterSpotlightPosition(Vector3 position)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Streaming.StageCharacterSpotlight.UpdateLightPosition);

    B5:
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
        if (w8 == 0) goto B29;

    B28:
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
        if (w8 != 0) goto B28;

    B29:
        UnresolvedCall();
        goto B28;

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
        if (ArmCondition.EQ) goto B21;
        // fcmp s0, s1
        if (ArmCondition.LT) goto B21;
        TailCall(Sekai.Core.Streaming.StageManager.UnloadUnusedAssets);

    B21:
        return;

    B14:
        UnresolvedCall();
    }

    public void UpdateScreenFadeFromTimeline(Color color, float fade)
    {
        // fcmp s4, s5
        // fcmp s4, #0.0
        // fcmp s0, s1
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
        if (ArmCondition.LE) goto B14;
        if (w8 == 0) goto B18;
        return;

    B14:
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B18:
        return;

    B19:
        TailCall(Sekai.Core.Streaming.StageManager.UnloadUnusedAssets);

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

    public bool get_IsStopWaitCompleted()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B19;
        goto B6;

    B4:
        Core.Streaming.StageManager.IsManaMovieMaterialsStopped(/* … */);
        if (w0 != 0) goto B18;
        goto B20;

    B6:
        // cmp w20, w24
        if (ArmCondition.GE) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        goto B18;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;

    B11:
        if (x21 == 0) goto B19;
        if (x8 == 0) goto B15;
        Core.Streaming.StageManager.IsManaMovieMaterialsStopped(/* … */);
        if (w0 != 0) goto B16;
        goto B20;

    B15:
        Core.Streaming.StageManager.IsManaMovieMaterialsStopped(/* … */);
        if (w0 == 0) goto B20;

    B16:
        if (x8 == 0) goto B4;
        Core.Streaming.StageManager.IsManaMovieMaterialsStopped(/* … */);
        if (w0 == 0) goto B20;

    B18:
        if (x0 != 0) goto B6;

    B19:
        UnresolvedCall();

    B20:
        // cmp w20, w24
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
