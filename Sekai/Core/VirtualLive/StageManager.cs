// Sekai.Core.VirtualLive.StageManager
namespace Sekai.Core.VirtualLive;

class StageManager
{
    public StageManager()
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

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public string GetAnimationBundleName(StageAnimationTarget target, string bundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B1;
        UnresolvedCall();

    B1:
        // cmp w20, #4
        if (ArmCondition.NE) goto B5;
        if (w8 == 0) goto B7;
        TailCall(Sekai.AssetBundleNames.GetVirtualLiveExtensionModelAnimationBundleName);

    B5:
        if (w8 == 0) goto B8;
        TailCall(Sekai.AssetBundleNames.GetVirtualLiveStageAnimationBundleName);

    B7:
        UnresolvedCall();
        TailCall(Sekai.AssetBundleNames.GetVirtualLiveExtensionModelAnimationBundleName);

    B8:
        UnresolvedCall();
        TailCall(Sekai.AssetBundleNames.GetVirtualLiveStageAnimationBundleName);
    }

    private int GetAnimationLayer(string bundleName, string[] animationLayerKeyArray)
    {
        if (x2 == 0) goto B10;
        if (x1 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B4:
        System.String.StartsWith(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        // cmp x19, x8
        if (ArmCondition.LT) goto B4;
        goto B8;

    B7:
        // cmp w8, #0
        if (ArmCondition.GT) goto B10;

    B8:

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public SekaiCharacterAmbientLight GetCharacterAmbientLight(int characterIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public SekaiCharacterRimLight GetCharacterRimLight(int characterIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    private EffectController GetEffect(string bundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        if (x0 == 0) goto B24;
        if (x9 == 0) goto B26;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B26:
        UnresolvedCall();
        goto B27;

    B9:

    B27:
        CallIndirect(x9);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B23;
        if (x0 == 0) goto B24;
        UnresolvedCall();
        if (x20 == 0) goto B24;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B24;
        UnityEngine.Transform.SetParent(/* … */);
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        if (x0 == 0) goto B24;
        UnityEngine.Transform.set_localPosition(/* … */);
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        if (x0 == 0) goto B24;
        UnityEngine.Transform.set_localRotation(/* … */);

    B23:
        return Result();

    B24:
        UnresolvedCall();
    }

    public StageAnimationTarget GetStageDecorationAnimationTarget(int index)
    {
        // cmp w1, #1
        // cmp w1, #0
        return Result();
    }

    public void Load()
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
        Core.GraphicsUtility.CreateGlobalSettings(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x20 == 0) goto B34;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B34;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B34;
        CP.PlayableAnimator.Initialize(/* … */);
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x20 == 0) goto B34;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B34;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B34;
        CP.PlayableAnimator.Initialize(/* … */);
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x20 == 0) goto B34;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B34;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B34;
        CP.PlayableAnimator.Initialize(/* … */);
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x20 == 0) goto B34;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B34;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B34;
        CP.PlayableAnimator.Initialize(/* … */);
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x20 == 0) goto B34;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B34;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B34;
        CP.PlayableAnimator.Initialize(/* … */);
        Core.VirtualLive.StageManager.SetupLightObject(/* … */);
        Core.VirtualLive.StageManager.SetupStageObject(/* … */);
        Core.VirtualLive.StageManager.SetupCameraObject(/* … */);
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B37;
        UnresolvedCall();

    B37:
        CP.GameObjectUtility.ChangeLayer(/* … */);
        return;

    B34:
        UnresolvedCall();
    }

    public void PlayAnimation(StageAnimationTarget target, IRhythmEvent rhythmEvent)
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
        if (x19 == 0) goto B82;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B10;
        goto B82;

    B9:
        CallIndirect(x8);
        if (x0 == 0) goto B82;

    B10:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 == 0) goto B82;
        if (x23 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.LT) goto B18;

    B14:
        System.String.StartsWith(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B37;
        // cmp x22, x8
        if (ArmCondition.LT) goto B14;
        goto B18;

    B17:
        // cmp w8, #0
        if (ArmCondition.GT) goto B82;

    B18:
        if (x9 == 0) goto B22;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B20;

    B22:
        UnresolvedCall();
        goto B24;

    B23:

    B24:
        CallIndirect(x8);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B33;
        if ((w8 & (1UL << 0)) == 0) goto B34;

    B26:
        if (w8 == 0) goto B35;

    B27:
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        if (w8 != 0) goto B89;
        UnresolvedCall();

    B89:
        CP.LogUtility.LogError(/* … */);

    B90:
        return;

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B34:
        UnresolvedCall();
        if (w8 != 0) goto B27;

    B35:
        UnresolvedCall();
        goto B27;

    B37:
        if (x9 == 0) goto B41;

    B39:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B42;
        if (ArmCondition.NE) goto B39;

    B41:
        UnresolvedCall();
        goto B43;

    B42:

    B43:
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();

    B45:
        // cmp w20, #4
        if (ArmCondition.NE) goto B50;
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        AssetBundleNames.GetVirtualLiveExtensionModelAnimationBundleName(/* … */);
        if (x9 != 0) goto B53;
        goto B56;

    B50:
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        AssetBundleNames.GetVirtualLiveStageAnimationBundleName(/* … */);
        if (x9 == 0) goto B56;

    B53:

    B54:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B57;
        if (ArmCondition.NE) goto B54;

    B56:
        UnresolvedCall();
        goto B58;

    B57:

    B58:
        CallIndirect(x8);
        if (w8 != 0) goto B60;
        UnresolvedCall();

    B60:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x0 == 0) goto B82;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B82;
        _ = UnityEngine.Object.name;
        if (x24 == 0) goto B82;
        CP.PlayableAnimator.RegisterAnimationClip(/* … */);
        if (x0 == 0) goto B82;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x9 == 0) goto B68;

    B66:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B69;
        if (ArmCondition.NE) goto B66;

    B68:
        UnresolvedCall();
        goto B70;

    B69:

    B70:
        CallIndirect(x8);
        if (x9 == 0) goto B74;

    B72:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B76;
        if (ArmCondition.NE) goto B72;

    B74:
        UnresolvedCall();
        CallIndirect(x8);
        if (x23 != 0) goto B77;
        goto B82;

    B76:
        CallIndirect(x8);
        if (x23 == 0) goto B82;

    B77:
        CP.PlayableAnimator.ChangeAnimation(/* … */);
        if (x0 == 0) goto B82;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B82;
        UnresolvedCall();
        if (x0 == 0) goto B83;
        // cmp w22, w8
        if (ArmCondition.HS) goto B84;
        UnresolvedCall();
        goto B90;

    B82:
        UnresolvedCall();

    B83:
        UnresolvedCall();
        UnresolvedCall();

    B84:
        UnresolvedCall();
    }

    public void Reset()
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

    B2:
        if (x0 == 0) goto B4;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B4:
        if (x0 == 0) goto B6;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B6:
        if (x0 == 0) goto B8;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B8:
        if (x0 == 0) goto B10;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B10:
        if (x0 == 0) goto B12;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B12:
        if (x8 == 0) goto B69;
        goto B15;

    B14:
        if (x8 == 0) goto B69;

    B15:
        // cmp x24, x9
        if (ArmCondition.GE) goto B18;
        if (x0 == 0) goto B14;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        goto B14;

    B18:
        if (x8 == 0) goto B69;
        goto B21;

    B20:
        if (x8 == 0) goto B69;

    B21:
        // cmp x24, x9
        if (ArmCondition.GE) goto B24;
        if (x0 == 0) goto B20;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        goto B20;

    B24:
        if (x0 == 0) goto B69;
        Core.SekaiGlobalSettings.ResetFog(/* … */);
        if (x0 == 0) goto B69;
        SekaiDirectionalLight.Reset(/* … */);
        if (x0 == 0) goto B69;
        SekaiAmbientLight.Reset(/* … */);
        if (x0 == 0) goto B69;
        SekaiGlobalSpotLight.Reset(/* … */);
        if (x0 == 0) goto B69;
        Core.SekaiFlareLight.Reset(/* … */);
        if (x0 == 0) goto B69;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B69;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B32:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B40;
        if ((w9 & (1UL << 0)) != 0) goto B85;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B37;
        goto B38;

    B85:
        if ((w9 & (1UL << 0)) != 0) goto B38;

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B70;
        Core.SekaiCharacterAmbientLight.Reset(/* … */);
        goto B32;

    B40:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B41:
        if (x0 == 0) goto B69;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B69;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B44:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B52;
        if ((w9 & (1UL << 0)) != 0) goto B86;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B49;
        goto B50;

    B86:
        if ((w9 & (1UL << 0)) != 0) goto B50;

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B71;
        Core.SekaiCharacterRimLight.Reset(/* … */);
        goto B44;

    B52:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B53:
        if (x0 == 0) goto B69;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B69;
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B69;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B69;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B69;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B69;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B69;
        UnityEngine.Transform.GetChild(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B89;
        UnresolvedCall();

    B89:
        if (x0 == 0) goto B69;
        UnityEngine.Transform.set_forward(/* … */);
        if (x0 == 0) goto B69;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B93;
        UnresolvedCall();

    B93:
        if (x0 == 0) goto B69;
        UnityEngine.Transform.set_forward(/* … */);
        if (x0 == 0) goto B69;
        Core.MainCamera.Reset(/* … */);
        Core.VirtualLive.StageManager.UnloadTimelineStageTakeOverOnly(/* … */);
        return;

    B69:
        UnresolvedCall();

    B70:
        UnresolvedCall();
        goto B72;

    B71:
        UnresolvedCall();

    B72:
        goto B76;
        goto B80;
        goto B76;
        goto B80;

    B76:
        // cmp w1, #1
        if (ArmCondition.NE) goto B79;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B53;
        goto B82;

    B79:
        UnresolvedCall();
        goto B84;

    B80:
        // cmp w1, #1
        if (ArmCondition.NE) goto B83;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B41;

    B82:
        UnresolvedCall();

    B83:
        UnresolvedCall();

    B84:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetAnimationLayer(StageAnimationTarget target, string[] bundleNames)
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
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B37;
        // cmp w8, #1
        if (x22 == 0) goto B11;
        if (ArmCondition.LT) goto B17;
        goto B7;

    B41:
        // cmp w24, w8
        if (ArmCondition.GE) goto B17;

    B7:
        if (x0 == 0) goto B37;
        System.String.Split(/* … */);
        if (x0 == 0) goto B37;
        // cmp w8, #2
        if (ArmCondition.LT) goto B41;
        System.String.Concat(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B41;

    B11:
        if (ArmCondition.LT) goto B17;

    B13:
        if (x0 == 0) goto B37;
        System.String.Split(/* … */);
        if (x0 == 0) goto B37;
        // cmp w8, #2
        if (ArmCondition.GE) goto B38;
        // cmp w24, w8
        if (ArmCondition.LT) goto B13;

    B17:
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B37;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B37;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B37;
        UnresolvedCall();
        if (x21 == 0) goto B37;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B37;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B37;
        // cmp w8, #0x11
        if (ArmCondition.LT) goto B32;
        if (x8 == 0) goto B33;
        if ((w8 & (1UL << 0)) == 0) goto B34;

    B26:
        if (w8 == 0) goto B35;

    B27:
        if ((w8 & (1UL << 0)) != 0) goto B29;

    B28:
        UnresolvedCall();

    B29:
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        CP.LogUtility.LogError(/* … */);

    B32:
        return;

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B34:
        UnresolvedCall();
        if (w8 != 0) goto B27;

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B28;
        goto B29;

    B37:
        UnresolvedCall();

    B38:
        System.String.Concat(/* … */);
        UnresolvedCall();
    }

    public void Setup(VirtualLiveController controller, Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x21 == 0) goto B8;
        _ = UnityEngine.GameObject.transform;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x21 == 0) goto B8;
        UnityEngine.Transform.set_localEulerAngles(/* … */);
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Transform.SetParent);

    B8:
        UnresolvedCall();
    }

    private void SetupCameraObject()
    {
        // Generated implementations: 1, 204 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Core.CameraUtility.CreateVLMainCamera(/* … */);
        if (x0 != 0) goto B22;
        goto B21;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Core.CameraUtility.CreateVLMainCamera(/* … */);
        if (x0 == 0) goto B21;

    B22:
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B21;
        Core.MainCamera.Setup(/* … */);
        Core.CameraUtility.CreateSubCamera(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B21;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B21;
        UnityEngine.Transform.Rotate(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B21;
        Core.SubCamera.Setup(/* … */);
        if (x8 == 0) goto B21;
        Core.Setup3DUtility.SetupCameraUtility.CreateSubCameraRenderTexture(/* … */);
        if (x0 == 0) goto B21;
        _ = Core.SubCamera.CurrentCamera;
        Core.Setup3DUtility.SetupCameraUtility.SetSubCameraRenderTarget(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        _ = Rendering.Utility.System.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        Core.LiveMonitorManager.IsMonitorExist(/* … */);
        if (x20 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        _ = Rendering.Utility.System.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        Core.LiveMonitorManager.IsMonitorExist(/* … */);
        if (x20 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = Rendering.Utility.System.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B21;
        UnresolvedCall();
        return;

    B21:
        UnresolvedCall();
    }

    private void SetupLightObject()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Core.GraphicsUtility.CreateDirectionalLight(/* … */);
        if (x0 != 0) goto B6;
        goto B17;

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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Core.GraphicsUtility.CreateDirectionalLight(/* … */);
        if (x0 == 0) goto B17;

    B6:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        Core.GraphicsUtility.CreateAmbientLight(/* … */);
        UnresolvedCall();
        Core.GraphicsUtility.CreateGlobalSpotLight(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B17;
        SekaiGlobalSpotLight.SetEnabled(/* … */);

    B8:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        Core.GraphicsUtility.CreateCharacterAmbientLight(/* … */);
        if (x0 == 0) goto B17;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        Core.GraphicsUtility.CreateCharacterRimLight(/* … */);
        if (x0 == 0) goto B17;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B17;
        Core.SekaiCharacterRimLight.Setup(/* … */);
        if (x0 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w8, #6
        if (ArmCondition.LT) goto B8;
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        Core.GraphicsUtility.CreateFlareLight(/* … */);
        UnresolvedCall();
        Core.GraphicsUtility.CreateGlobalCharacterShadowLight(/* … */);
        UnresolvedCall();
        return;

    B17:
        UnresolvedCall();
    }

    private void SetupMCStage(LivePerformanceManager livePerformanceManager, int musicId, StageObject stageObject)
    {
        // Generated implementations: 9, 248 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B293;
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B293:
        if (x20 == 0) goto B257;
        Core.VirtualLive.LivePerformanceManager.GetLiveData(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B257;
        if ((w9 & (1UL << 0)) != 0) goto B481;
        if (x0 == 0) goto B487;
        Core.VirtualLive.LivePerformanceData.GetPerformanceArray(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B487;

    B481:
        goto B10;

    B482:
        UnresolvedCall();

    B9:
        if (x8 == 0) goto B487;

    B10:
        if (x8 == 0) goto B487;
        // cmp w19, w9
        if (ArmCondition.GE) goto B23;
        if (x22 == 0) goto B487;
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (w8 != 0) goto B484;
        UnresolvedCall();

    B484:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x23 == 0) goto B487;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B487;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B487;
        _ = UnityEngine.Component.transform;
        if (x24 == 0) goto B487;
        UnityEngine.Transform.SetParent(/* … */);
        UnityEngine.Playables.PlayableDirector.set_playableAsset(/* … */);
        if (x0 != 0) goto B482;

    B487:
        UnresolvedCall();

    B23:
        if (x0 == 0) goto B487;
        Core.VirtualLive.MusicVideoManager.MCBindObjects(/* … */);
        if (x8 == 0) goto B487;
        if ((w8 & (1UL << 0)) != 0) goto B121;
        if (x0 == 0) goto B487;
        CallIndirect(x9);
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 == 0) goto B492;
        if (x22 != 0) goto B496;
        goto B493;

    B492:
        UnresolvedCall();
        if (x22 != 0) goto B496;

    B493:
        if (w10 != 0) goto B495;
        UnresolvedCall();

    B495:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B496:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B499;
        if (x22 != 0) goto B39;
        goto B500;

    B499:
        UnresolvedCall();
        if (x22 != 0) goto B39;

    B500:
        if (w9 != 0) goto B501;
        UnresolvedCall();

    B501:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B39:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B487;
        if (x9 == 0) goto B44;

    B42:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B45;
        if (ArmCondition.NE) goto B42;

    B44:
        UnresolvedCall();
        goto B502;

    B45:

    B502:
        CallIndirect(x8);
        if (x0 == 0) goto B487;
        CallIndirect(x9);
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B506;
        if (x22 != 0) goto B509;
        goto B507;

    B506:
        UnresolvedCall();
        if (x22 != 0) goto B509;

    B507:
        if (w9 != 0) goto B508;
        UnresolvedCall();

    B508:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B509:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B512;
        if (x22 != 0) goto B515;
        goto B513;

    B512:
        UnresolvedCall();
        if (x22 != 0) goto B515;

    B513:
        if (w9 != 0) goto B514;
        UnresolvedCall();

    B514:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B515:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B487;
        if (x9 == 0) goto B64;

    B62:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B65;
        if (ArmCondition.NE) goto B62;

    B64:
        UnresolvedCall();
        goto B516;

    B65:

    B516:
        CallIndirect(x8);
        if (x0 == 0) goto B487;
        CallIndirect(x9);
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B519;
        if (x23 != 0) goto B521;
        goto B70;

    B519:
        UnresolvedCall();
        if (x23 != 0) goto B521;

    B70:
        if (w9 != 0) goto B520;
        UnresolvedCall();

    B520:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B521:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B523;
        if (x23 != 0) goto B525;
        goto B76;

    B523:
        UnresolvedCall();
        if (x23 != 0) goto B525;

    B76:
        if (w9 != 0) goto B524;
        UnresolvedCall();

    B524:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B525:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B487;
        if (x9 == 0) goto B84;

    B82:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B85;
        if (ArmCondition.NE) goto B82;

    B84:
        UnresolvedCall();
        goto B526;

    B85:

    B526:
        CallIndirect(x8);
        if (x0 == 0) goto B487;
        CallIndirect(x9);
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B529;
        if (x23 != 0) goto B531;
        goto B90;

    B529:
        UnresolvedCall();
        if (x23 != 0) goto B531;

    B90:
        if (w9 != 0) goto B530;
        UnresolvedCall();

    B530:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B531:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B533;
        if (x23 != 0) goto B535;
        goto B96;

    B533:
        UnresolvedCall();
        if (x23 != 0) goto B535;

    B96:
        if (w9 != 0) goto B534;
        UnresolvedCall();

    B534:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B535:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B487;
        if (x9 == 0) goto B104;

    B102:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B105;
        if (ArmCondition.NE) goto B102;

    B104:
        UnresolvedCall();
        goto B536;

    B105:

    B536:
        CallIndirect(x8);
        if (x0 == 0) goto B487;
        CallIndirect(x9);
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B540;
        if (x22 != 0) goto B543;
        goto B541;

    B540:
        UnresolvedCall();
        if (x22 != 0) goto B543;

    B541:
        if (w9 != 0) goto B542;
        UnresolvedCall();

    B542:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B543:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B487;
        if (x9 == 0) goto B118;

    B116:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B119;
        if (ArmCondition.NE) goto B116;

    B118:
        UnresolvedCall();
        goto B120;

    B119:

    B120:
        CallIndirect(x8);

    B121:
        if (x0 == 0) goto B487;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B123:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B131;
        if ((w9 & (1UL << 0)) != 0) goto B545;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B128;
        goto B129;

    B545:
        if ((w9 & (1UL << 0)) != 0) goto B129;

    B128:
        UnresolvedCall();

    B129:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B260;
        UnityEngine.Playables.PlayableDirector.set_time(/* … */);
        UnityEngine.Playables.PlayableDirector.Play(/* … */);
        goto B123;

    B131:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B132:
        if (x0 == 0) goto B487;
        Core.VirtualLive.MusicVideoManager.MCMeshTrackCharacterMute(/* … */);
        if (x0 == 0) goto B487;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B314:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B255;
        if ((w9 & (1UL << 0)) != 0) goto B547;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B140;
        goto B315;

    B547:
        if ((w9 & (1UL << 0)) != 0) goto B315;

    B140:
        UnresolvedCall();

    B315:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B261;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B259;
        // cmp w11, w10
        if (ArmCondition.LO) goto B259;
        // cmp x9, x8
        if (ArmCondition.NE) goto B259;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (x0 == 0) goto B262;
        if (x9 == 0) goto B549;

    B148:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B151;
        if (ArmCondition.NE) goto B148;

    B549:
        UnresolvedCall();
        goto B550;

    B151:

    B550:
        CallIndirect(x9);
        if (x0 != 0) goto B155;

    B153:
        UnresolvedCall();
        goto B264;

    B318:
        if (x23 == 0) goto B153;

    B155:
        if (x9 == 0) goto B159;

    B157:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B160;
        if (ArmCondition.NE) goto B157;

    B159:
        UnresolvedCall();
        goto B161;

    B160:

    B161:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B372;
        if (x23 == 0) goto B237;
        if (x9 == 0) goto B167;

    B165:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B168;
        if (ArmCondition.NE) goto B165;

    B167:
        UnresolvedCall();
        goto B169;

    B168:

    B169:
        CallIndirect(x8);
        if (x0 == 0) goto B238;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (x0 == 0) goto B239;
        if (x9 == 0) goto B552;

    B323:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B326;
        if (ArmCondition.NE) goto B323;

    B552:
        UnresolvedCall();
        goto B553;

    B326:

    B553:
        CallIndirect(x9);

    B328:

    B329:
        if (x23 == 0) goto B360;
        if (x9 == 0) goto B334;

    B332:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B335;
        if (ArmCondition.NE) goto B332;

    B334:
        UnresolvedCall();
        goto B336;

    B335:

    B336:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B348;
        if (x23 == 0) goto B361;
        if (x9 == 0) goto B342;

    B340:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B343;
        if (ArmCondition.NE) goto B340;

    B342:
        UnresolvedCall();
        goto B344;

    B343:

    B344:
        CallIndirect(x8);
        if (x22 == 0) goto B328;
        if (x23 == 0) goto B362;
        _ = UnityEngine.Timeline.TimelineClip.end;
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d8, d0
        if (ArmCondition.LE) goto B329;
        goto B328;

    B348:
        if (x23 == 0) goto B356;

    B349:
        if (x9 == 0) goto B353;

    B351:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B354;
        if (ArmCondition.NE) goto B351;

    B353:
        UnresolvedCall();
        goto B355;

    B354:

    B355:
        CallIndirect(x8);

    B356:
        if (x0 != 0) goto B431;
        // cmp w26, #0x17
        if (ArmCondition.EQ) goto B318;
        if (w26 == 0) goto B318;
        goto B373;

    B360:
        UnresolvedCall();
        goto B264;

    B361:
        UnresolvedCall();
        goto B264;

    B362:
        UnresolvedCall();
        goto B264;
        goto B369;
        goto B369;
        goto B369;
        goto B369;
        goto B369;
        goto B369;

    B369:
        // cmp w23, #1
        if (ArmCondition.NE) goto B241;
        UnresolvedCall();
        UnresolvedCall();
        if (x23 != 0) goto B349;
        goto B356;

    B372:

    B373:
        if (x23 == 0) goto B381;

    B374:
        if (x9 == 0) goto B378;

    B376:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B379;
        if (ArmCondition.NE) goto B376;

    B378:
        UnresolvedCall();
        goto B380;

    B379:

    B380:
        CallIndirect(x8);

    B381:
        if (x0 != 0) goto B461;
        // cmp w26, #0x1c
        if (ArmCondition.EQ) goto B384;
        if (w26 != 0) goto B255;

    B384:
        if (x22 == 0) goto B558;
        UnityEngine.Playables.PlayableDirector.RebuildGraph(/* … */);
        _ = UnityEngine.Timeline.TimelineClip.end;
        UnityEngine.Playables.PlayableDirector.set_time(/* … */);
        UnityEngine.Playables.PlayableDirector.Evaluate(/* … */);

    B558:
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (x0 == 0) goto B263;
        if (x9 == 0) goto B559;

    B389:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B392;
        if (ArmCondition.NE) goto B389;

    B559:
        UnresolvedCall();
        goto B560;

    B392:

    B560:
        CallIndirect(x9);
        if (x0 != 0) goto B396;

    B394:
        UnresolvedCall();
        goto B264;

    B395:
        if (x20 == 0) goto B394;

    B396:
        if (x9 == 0) goto B400;

    B398:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B401;
        if (ArmCondition.NE) goto B398;

    B400:
        UnresolvedCall();
        goto B402;

    B401:

    B402:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B222;
        if (x20 == 0) goto B236;
        if (x9 == 0) goto B408;

    B406:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B409;
        if (ArmCondition.NE) goto B406;

    B408:
        UnresolvedCall();
        goto B410;

    B409:

    B410:
        CallIndirect(x8);
        if (x0 == 0) goto B395;
        // cmp w11, w10
        if (ArmCondition.LO) goto B395;
        // cmp x9, x8
        if (ArmCondition.NE) goto B395;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (x0 == 0) goto B433;
        if (x9 == 0) goto B562;

    B173:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B176;
        if (ArmCondition.NE) goto B173;

    B562:
        UnresolvedCall();
        goto B563;

    B176:

    B563:
        CallIndirect(x9);

    B178:

    B179:
        if (x21 == 0) goto B210;
        if (x9 == 0) goto B184;

    B182:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B185;
        if (ArmCondition.NE) goto B182;

    B184:
        UnresolvedCall();
        goto B186;

    B185:

    B186:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B198;
        if (x21 == 0) goto B211;
        if (x9 == 0) goto B192;

    B190:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B193;
        if (ArmCondition.NE) goto B190;

    B192:
        UnresolvedCall();
        goto B194;

    B193:

    B194:
        CallIndirect(x8);
        if (x20 == 0) goto B178;
        if (x21 == 0) goto B212;
        _ = UnityEngine.Timeline.TimelineClip.end;
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d8, d0
        if (ArmCondition.LE) goto B179;
        goto B178;

    B198:
        if (x21 == 0) goto B206;

    B413:
        if (x9 == 0) goto B203;

    B201:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B204;
        if (ArmCondition.NE) goto B201;

    B203:
        UnresolvedCall();
        goto B205;

    B204:

    B205:
        CallIndirect(x8);

    B206:
        if (x0 != 0) goto B432;
        // cmp w22, #0x23
        if (ArmCondition.EQ) goto B416;
        if (w22 != 0) goto B234;

    B416:
        if (x20 == 0) goto B395;
        if (x8 == 0) goto B395;
        // cmp w12, w11
        if (ArmCondition.LO) goto B395;
        // cmp x10, x9
        if (ArmCondition.NE) goto B395;
        if (x8 == 0) goto B438;
        if (x8 == 0) goto B437;
        if (x9 == 0) goto B436;
        if (x9 == 0) goto B435;
        if (x0 == 0) goto B434;
        Core.VirtualLive.FarAvatarGroup.SetPenlightVisible(/* … */);
        goto B395;

    B210:
        UnresolvedCall();
        goto B264;

    B211:
        UnresolvedCall();
        goto B264;

    B212:
        UnresolvedCall();
        goto B264;
        goto B426;
        goto B426;
        goto B426;
        goto B426;
        goto B426;
        goto B426;

    B426:
        // cmp w23, #1
        if (ArmCondition.NE) goto B440;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B413;
        goto B206;

    B222:

    B234:
        if (x20 == 0) goto B231;

    B427:
        if (x9 == 0) goto B228;

    B226:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B229;
        if (ArmCondition.NE) goto B226;

    B228:
        UnresolvedCall();
        goto B230;

    B229:

    B230:
        CallIndirect(x8);

    B231:
        if (x0 != 0) goto B462;
        // cmp w22, #0x15
        if (ArmCondition.EQ) goto B314;
        if (w22 == 0) goto B314;
        goto B255;

    B236:
        UnresolvedCall();
        goto B264;

    B237:
        UnresolvedCall();
        goto B264;

    B238:
        UnresolvedCall();
        goto B264;

    B239:
        UnresolvedCall();
        goto B264;

    B431:
        UnresolvedCall();
        goto B264;

    B432:
        UnresolvedCall();
        goto B264;

    B433:
        UnresolvedCall();
        goto B264;

    B434:
        UnresolvedCall();
        goto B264;

    B435:
        UnresolvedCall();
        goto B264;

    B436:
        UnresolvedCall();
        goto B264;

    B437:
        UnresolvedCall();
        goto B264;

    B438:
        UnresolvedCall();
        goto B264;

    B440:
        UnresolvedCall();
        goto B459;

    B241:
        UnresolvedCall();
        goto B454;
        goto B458;
        goto B458;
        goto B458;
        goto B458;
        goto B458;
        goto B458;
        goto B458;
        goto B458;
        goto B458;
        goto B458;
        goto B458;
        goto B251;
        goto B251;
        goto B251;
        goto B251;
        goto B251;
        goto B251;
        goto B251;
        goto B458;
        goto B458;
        goto B251;
        goto B251;

    B251:

    B454:
        // cmp w23, #1
        if (ArmCondition.NE) goto B466;
        UnresolvedCall();
        UnresolvedCall();
        if (x23 != 0) goto B374;
        goto B381;
        goto B458;

    B458:

    B459:
        // cmp w23, #1
        if (ArmCondition.NE) goto B464;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B427;
        goto B231;

    B255:

    B256:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B463;

    B257:
        return;

    B259:
        UnresolvedCall();
        goto B264;

    B260:
        UnresolvedCall();
        goto B264;

    B261:
        UnresolvedCall();
        goto B264;

    B262:
        UnresolvedCall();
        goto B264;

    B461:
        UnresolvedCall();
        goto B264;

    B462:
        UnresolvedCall();
        goto B264;

    B263:
        UnresolvedCall();

    B264:

    B463:
        UnresolvedCall();

    B464:
        UnresolvedCall();
        goto B473;
        UnresolvedCall();

    B466:
        UnresolvedCall();
        goto B473;
        goto B472;
        goto B472;
        goto B472;
        goto B472;
        goto B472;
        goto B472;
        goto B472;
        goto B472;
        goto B472;
        goto B472;
        goto B472;
        goto B472;
        goto B472;
        goto B472;
        goto B472;
        goto B472;
        goto B282;
        goto B472;
        goto B282;

    B472:

    B473:
        // cmp w23, #1
        if (ArmCondition.NE) goto B476;
        UnresolvedCall();
        UnresolvedCall();
        goto B256;

    B476:
        UnresolvedCall();
        goto B290;
        goto B282;

    B282:
        // cmp w1, #1
        if (ArmCondition.NE) goto B478;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B132;
        UnresolvedCall();

    B478:
        UnresolvedCall();

    B290:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupStageObject()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        Core.VirtualLive.StageManager.SpawnStage(/* … */);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public CharacterModel SpawnCharacter(int i, int character3dId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Core.VirtualLive.StageManager.UnspawnCharacter(/* … */);
        if (x0 == 0) goto B56;
        CallIndirect(x9);
        if (x0 == 0) goto B56;
        if (x9 == 0) goto B60;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B61;
        if (ArmCondition.NE) goto B6;

    B60:
        UnresolvedCall();
        CallIndirect(x9);
        if (x23 != 0) goto B11;
        goto B56;

    B61:
        CallIndirect(x9);
        if (x23 == 0) goto B56;

    B11:
        if (x0 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B58;

    B13:
        // cmp w8, w19
        if (ArmCondition.LS) goto B57;
        UnresolvedCall();
        if (x8 == 0) goto B56;
        // cmp w9, w19
        if (ArmCondition.LS) goto B57;
        if (x0 == 0) goto B56;
        Core.CharacterModel.SetupFormation(/* … */);
        if (x8 == 0) goto B56;
        // cmp w9, w19
        if (ArmCondition.LS) goto B57;
        if (x0 == 0) goto B56;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B56;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B56;
        UnityEngine.Transform.SetParent(/* … */);
        if (x8 == 0) goto B56;
        // cmp w9, w19
        if (ArmCondition.LS) goto B57;
        if (x0 == 0) goto B56;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B56;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B56;
        // cmp w9, w19
        if (ArmCondition.LS) goto B57;
        if (x0 == 0) goto B56;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B64;
        UnresolvedCall();

    B64:
        if (x0 == 0) goto B56;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x8 == 0) goto B56;
        // cmp w9, w19
        if (ArmCondition.LS) goto B57;
        if (x0 == 0) goto B56;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B68;
        UnresolvedCall();

    B68:
        if (x0 == 0) goto B56;
        UnityEngine.Transform.set_localRotation(/* … */);
        if (x8 == 0) goto B56;
        // cmp w9, w19
        if (ArmCondition.LS) goto B57;
        if (x8 == 0) goto B56;
        if ((w8 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();

    B43:
        if (x21 == 0) goto B56;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x8 == 0) goto B56;
        // cmp w9, w19
        if (ArmCondition.LS) goto B57;
        if (x8 == 0) goto B56;
        if ((w8 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();

    B49:
        if (x21 == 0) goto B56;
        UnityEngine.Transform.set_localRotation(/* … */);
        if (x8 == 0) goto B56;
        // cmp w9, w19
        if (ArmCondition.LS) goto B57;
        if (x0 == 0) goto B56;
        Core.CharacterModel.SetupHeelOffset(/* … */);
        if (x8 == 0) goto B56;
        // cmp w9, w19
        if (ArmCondition.LS) goto B57;
        return Result();

    B56:
        UnresolvedCall();

    B57:
        UnresolvedCall();

    B58:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SpawnCharacterEffect(string bundleName, int characterIndex, float duration, float offset)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B26;
        // cmp w9, w21
        if (ArmCondition.LS) goto B27;
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B15;

    B6:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B8:
        if (w8 == 0) goto B20;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);
        return;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B15:
        Core.VirtualLive.StageManager.GetEffect(/* … */);
        if (w8 == 0) goto B22;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;

    B17:
        return;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;

    B23:
        if (x21 == 0) goto B26;
        if (x19 == 0) goto B26;
        TailCall(Sekai.Core.VirtualLive.EffectController.Play);

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
    }

    public void SpawnEffect(string bundleName, Vector3 position, float offset)
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        Core.VirtualLive.StageManager.GetEffect(/* … */);
        if (w8 == 0) goto B5;

    B3:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B4:
        return;

    B11:
        UnresolvedCall();
        Core.VirtualLive.StageManager.GetEffect(/* … */);
        if (w8 != 0) goto B3;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B6:
        if (x19 == 0) goto B8;
        TailCall(Sekai.Core.VirtualLive.EffectController.Play);

    B8:
        UnresolvedCall();
    }

    public StageObject SpawnStage(StageModelData stageModelData, LivePerformanceManager livePerformanceManager, VirtualLiveAddonSettings addonSettings, bool useMcExtension)
    {
        // Generated implementations: 1, 196 bytes total.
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
        Core.VirtualLive.StageManager.UnspawnStage(/* … */);
        if (x8 == 0) goto B172;
        if (x8 == 0) goto B172;
        if (x26 == 0) goto B172;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        UnresolvedCall();
        if (w8 == 0) goto B9;
        if (x27 == 0) goto B10;

    B7:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B13;
        goto B172;

    B9:
        UnresolvedCall();
        if (x27 != 0) goto B7;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B172;

    B13:
        if (x9 == 0) goto B240;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B242;
        if (ArmCondition.NE) goto B15;

    B240:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B20;
        goto B47;

    B242:
        CallIndirect(x9);
        if (x0 == 0) goto B47;

    B20:

    B21:
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B27;

    B26:

    B27:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B48;
        if (x26 == 0) goto B219;
        if (x9 == 0) goto B33;

    B31:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B34;
        if (ArmCondition.NE) goto B31;

    B33:
        UnresolvedCall();
        goto B35;

    B34:

    B35:
        CallIndirect(x8);
        if ((w9 & (1UL << 0)) != 0) goto B244;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B39;
        goto B40;

    B244:
        if ((w9 & (1UL << 0)) != 0) goto B40;

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B218;
        if (x8 == 0) goto B220;
        UnresolvedCall();
        CallConstructor<Core.CharacterAdjuster.CharacterAdjustData>(/* … */);
        if (x24 == 0) goto B217;
        if (x26 == 0) goto B282;
        UnresolvedCall();
        if (x0 == 0) goto B222;

    B282:
        // cmp w23, w8
        if (ArmCondition.HS) goto B221;
        UnresolvedCall();
        if (x26 != 0) goto B21;

    B47:
        UnresolvedCall();
        goto B223;

    B48:
        if (x27 == 0) goto B247;

    B49:
        if (x9 == 0) goto B53;

    B51:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B54;
        if (ArmCondition.NE) goto B51;

    B53:
        UnresolvedCall();
        goto B55;

    B54:

    B55:
        CallIndirect(x8);

    B247:
        if (x26 != 0) goto B225;
        // cmp w19, #5
        if (ArmCondition.EQ) goto B283;
        if (w19 != 0) goto B216;

    B283:
        if (x22 == 0) goto B59;
        if ((w8 & (1UL << 0)) == 0) goto B59;
        UnresolvedCall();
        if (w8 != 0) goto B71;
        goto B85;

    B59:
        if (x0 == 0) goto B172;
        CallIndirect(x9);
        if (x0 == 0) goto B172;
        if (x9 == 0) goto B249;

    B63:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B66;
        if (ArmCondition.NE) goto B63;

    B249:
        UnresolvedCall();
        goto B250;

    B66:

    B250:
        CallIndirect(x9);
        UnresolvedCall();
        if (x0 == 0) goto B172;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B172;
        UnityEngine.Transform.SetParent(/* … */);
        if (x0 == 0) goto B172;
        UnityEngine.GameObject.SetActive(/* … */);
        Core.CharacterAdjuster.AdjustGameObjects(/* … */);
        if (w8 == 0) goto B85;

    B71:
        if (x0 == 0) goto B172;
        CallIndirect(x9);
        if (x21 == 0) goto B172;
        if (x0 == 0) goto B172;
        if (x9 == 0) goto B254;

    B76:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B257;
        if (ArmCondition.NE) goto B76;

    B254:
        UnresolvedCall();
        CallIndirect(x9);
        if (w0 != 0) goto B81;

    B85:
        if (w8 == 0) goto B88;

    B255:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B89;
        goto B95;

    B257:
        CallIndirect(x9);
        if (w0 == 0) goto B85;

    B81:
        if (x0 == 0) goto B172;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B172;
        UnityEngine.Transform.SetParent(/* … */);
        if (x0 == 0) goto B172;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B255;

    B88:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B95;

    B89:
        if (x22 == 0) goto B172;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B95;
        if (x0 == 0) goto B172;
        _ = UnityEngine.Component.transform;
        Core.StageFactory.CreateVirtualLiveMusicExtensionModel(/* … */);
        if (x0 == 0) goto B172;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B172;
        UnityEngine.Transform.SetParent(/* … */);
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();

    B95:
        if (x0 == 0) goto B172;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B172;
        CallIndirect(x9);
        if (x0 == 0) goto B172;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B172;
        CP.PlayableAnimator.Initialize(/* … */);
        if (w8 == 0) goto B292;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B293;
        goto B295;

    B292:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B295;

    B293:
        if (x0 == 0) goto B172;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B172;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B172;
        CP.PlayableAnimator.FinalizeSetup(/* … */);

    B295:
        if (x21 == 0) goto B172;
        if ((w8 & (1UL << 0)) != 0) goto B261;
        UnresolvedCall();

    B261:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B105;
        if (x0 == 0) goto B172;
        CallIndirect(x9);
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x25 == 0) goto B172;
        if (x9 == 0) goto B112;

    B110:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B115;
        if (ArmCondition.NE) goto B110;

    B112:
        UnresolvedCall();
        goto B116;

    B105:
        UnresolvedCall();
        if (w8 == 0) goto B176;

    B174:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B177;
        goto B179;

    B115:

    B116:
        CallIndirect(x8);
        UnresolvedCall();
        if (x8 == 0) goto B172;
        // cmp w9, #1
        if (ArmCondition.LT) goto B302;
        if (x0 == 0) goto B172;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B172;
        UnityEngine.Transform.SetParent(/* … */);
        if (x8 == 0) goto B172;
        if (w9 == 0) goto B224;
        if (x0 == 0) goto B172;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B172;
        if (w9 == 0) goto B224;
        Core.CharacterAdjuster.AdjustGameObjects(/* … */);
        if (x0 == 0) goto B172;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B172;
        CallIndirect(x9);
        if (x0 == 0) goto B172;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B172;
        CP.PlayableAnimator.Initialize(/* … */);
        if (x8 == 0) goto B172;
        if (w9 == 0) goto B224;
        if (x0 == 0) goto B172;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B172;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B172;
        CP.PlayableAnimator.FinalizeSetup(/* … */);
        if (x8 == 0) goto B172;
        // cmp w9, #2
        if (ArmCondition.LT) goto B302;
        if (x0 == 0) goto B172;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B172;
        UnityEngine.Transform.SetParent(/* … */);
        if (x8 == 0) goto B172;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B224;
        if (x0 == 0) goto B172;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B172;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B224;
        Core.CharacterAdjuster.AdjustGameObjects(/* … */);
        if (x0 == 0) goto B172;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B172;
        CallIndirect(x9);
        if (x0 == 0) goto B172;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B172;
        CP.PlayableAnimator.Initialize(/* … */);
        if (x8 == 0) goto B172;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B224;
        if (x0 == 0) goto B172;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B172;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B172;
        CP.PlayableAnimator.FinalizeSetup(/* … */);
        if (x8 == 0) goto B172;

    B298:
        // cmp w22, w9
        if (ArmCondition.GE) goto B302;
        if (x0 == 0) goto B172;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B172;
        UnityEngine.Transform.SetParent(/* … */);
        if (x8 == 0) goto B172;
        // cmp w22, w9
        if (ArmCondition.HS) goto B224;
        if (x0 == 0) goto B172;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B172;
        // cmp w22, w9
        if (ArmCondition.HS) goto B224;
        Core.CharacterAdjuster.AdjustGameObjects(/* … */);
        if (x0 == 0) goto B172;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B172;
        CallIndirect(x9);
        if (x0 == 0) goto B172;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B172;
        CP.PlayableAnimator.Initialize(/* … */);
        if (x8 == 0) goto B172;
        // cmp w22, w9
        if (ArmCondition.HS) goto B224;
        if (x0 == 0) goto B172;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B172;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B172;
        CP.PlayableAnimator.FinalizeSetup(/* … */);
        if (x8 != 0) goto B298;

    B172:
        UnresolvedCall();

    B302:
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        Core.VirtualLive.StageManager.SetupMCStage(/* … */);
        if (w8 != 0) goto B174;

    B176:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B179;

    B177:
        if (x22 == 0) goto B172;
        // cmp w8, #1
        if (ArmCondition.NE) goto B202;

    B179:
        if (x0 == 0) goto B172;
        CallIndirect(x9);
        if (x0 == 0) goto B172;
        if (x9 == 0) goto B270;

    B183:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B271;
        if (ArmCondition.NE) goto B183;

    B270:
        UnresolvedCall();
        goto B303;

    B271:

    B303:
        CallIndirect(x9);
        UnresolvedCall();
        if (w9 == 0) goto B305;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B191;
        goto B202;

    B305:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B202;

    B191:
        if (x0 == 0) goto B172;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B172;
        UnityEngine.Transform.SetParent(/* … */);
        if (x0 == 0) goto B172;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B172;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B172;
        CallIndirect(x9);
        if (x0 == 0) goto B172;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B172;
        CP.PlayableAnimator.Initialize(/* … */);
        if (x0 == 0) goto B172;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B172;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B172;
        CP.PlayableAnimator.FinalizeSetup(/* … */);

    B202:
        if (x0 == 0) goto B172;
        CallIndirect(x9);
        if (x0 == 0) goto B172;
        if (x9 == 0) goto B276;

    B206:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B277;
        if (ArmCondition.NE) goto B206;

    B276:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B211;
        goto B172;

    B277:
        CallIndirect(x9);
        if (x0 == 0) goto B172;

    B211:
        Core.VirtualLive.StageManager.UpdateGlobalSpotLight(/* … */);
        if (x8 == 0) goto B172;
        if (x0 == 0) goto B214;
        Core.VirtualLive.VirtualLiveCheerMessageCanvas.UpdateTransform(/* … */);

    B214:
        UnresolvedCall();
        _ = Rendering.Utility.System.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B172;
        Core.LiveMonitorManager.Begin(/* … */);

    B216:
        return Result();

    B217:
        UnresolvedCall();
        goto B223;

    B218:
        UnresolvedCall();
        goto B223;

    B219:
        UnresolvedCall();
        goto B223;

    B220:
        UnresolvedCall();
        goto B223;

    B221:
        UnresolvedCall();
        goto B223;

    B222:
        UnresolvedCall();
        UnresolvedCall();

    B223:

    B224:
        UnresolvedCall();

    B225:
        UnresolvedCall();
        goto B279;
        goto B279;
        goto B279;
        goto B279;
        goto B279;
        goto B279;
        goto B279;
        goto B279;

    B279:
        // cmp w1, #1
        if (ArmCondition.NE) goto B281;
        UnresolvedCall();
        UnresolvedCall();
        if (x27 != 0) goto B49;
        goto B247;

    B281:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SpawnStageEffect(string bundleName, float duration, float offset)
    {
        if ((w8 & (1UL << 0)) == 0) goto B13;
        Core.VirtualLive.StageManager.GetEffect(/* … */);
        if (w8 == 0) goto B5;

    B3:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;

    B4:
        return;

    B13:
        UnresolvedCall();
        Core.VirtualLive.StageManager.GetEffect(/* … */);
        if (w8 != 0) goto B3;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x19 == 0) goto B10;
        TailCall(Sekai.Core.VirtualLive.EffectController.Play);

    B10:
        UnresolvedCall();
    }

    public GameObject SpawnStageObject(string stageObjectKey)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        if (x0 == 0) goto B14;
        if (x9 == 0) goto B16;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B6;

    B16:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B11;
        goto B14;

    B17:
        CallIndirect(x9);
        if (x0 == 0) goto B14;

    B11:
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B14;
        UnityEngine.Transform.SetParent(/* … */);
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B14;
        UnresolvedCall();
        return Result();

    B14:
        UnresolvedCall();
    }

    public void Unload()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = Rendering.Utility.System.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        UnresolvedCall();
        TailCall(Sekai.Core.Setup3DUtility.SetupCameraUtility.ReleaseCameraRenderTextures);

    B4:
        UnresolvedCall();
    }

    private void UnloadTimelineStageTakeOverOnly()
    {
        if ((w8 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B43:
        // cmp w8, #1
        if (ArmCondition.NE) goto B33;
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B6;

    B5:
        UnityEngine.Object.Destroy(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B44:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B35;
        UnityEngine.Playables.PlayableDirector.Stop(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B5;
        UnresolvedCall();
        goto B5;

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        if (x20 == 0) goto B31;
        UnresolvedCall();
        if (w0 == 0) goto B22;
        // cmp w2, #1
        if (ArmCondition.LT) goto B20;
        System.Array.Clear(/* … */);

    B20:
        if (x8 != 0) goto B23;
        goto B32;

    B22:
        if (x8 == 0) goto B32;

    B23:

    B24:
        if (x8 == 0) goto B31;
        // cmp x20, x8
        if (ArmCondition.GE) goto B32;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B31;
        // cmp x20, x9
        if (ArmCondition.HS) goto B34;
        if (x0 == 0) goto B31;
        AssetManager.Dispose(/* … */);
        if (x8 != 0) goto B24;

    B31:
        UnresolvedCall();

    B32:

    B33:
        return;

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        goto B39;
        goto B39;
        goto B39;
        goto B39;

    B39:
        // cmp w1, #1
        if (ArmCondition.NE) goto B42;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();

    B42:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UnspawnCharacter(int i)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B25;
        // cmp w9, w19
        if (ArmCondition.LS) goto B26;
        if (w8 == 0) goto B22;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B23;

    B6:
        if (x8 == 0) goto B25;
        if (x9 == 0) goto B25;
        // cmp w10, w19
        if (ArmCondition.LS) goto B26;
        if (x0 == 0) goto B25;
        Core.VirtualLive.LockOnModule.TryClearTarget(/* … */);
        if (x0 == 0) goto B25;
        CallIndirect(x9);
        if (x8 == 0) goto B25;
        // cmp w9, w19
        if (ArmCondition.LS) goto B26;
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x21 == 0) goto B25;
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 == 0) goto B25;

    B20:
        // cmp w9, w19
        if (ArmCondition.LS) goto B26;
        TailCall(Unresolved);

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B23:
        return;

    B24:
        CallIndirect(x8);
        if (x8 != 0) goto B20;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
    }

    public void UnspawnCharacters()
    {
        if (x8 == 0) goto B4;

    B2:
        // cmp w20, w8
        if (ArmCondition.GE) goto B5;
        Core.VirtualLive.StageManager.UnspawnCharacter(/* … */);
        if (x8 != 0) goto B2;

    B4:
        UnresolvedCall();

    B5:
        return;
    }

    public void UnspawnEffects()
    {
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B24:
        if (x0 == 0) goto B23;
        goto B6;

    B4:
        UnresolvedCall();

    B25:
        CallIndirect(x8);
        if (x0 == 0) goto B23;

    B6:
        // cmp w20, w8
        if (ArmCondition.GE) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B23;
        Core.VirtualLive.EffectController.Stop(/* … */);
        if (x0 == 0) goto B23;
        CallIndirect(x9);
        if (x0 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x21 == 0) goto B23;
        if (x9 == 0) goto B4;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;
        goto B4;

    B17:
        goto B25;

    B27:
        UnresolvedCall();
        if (w0 == 0) goto B21;
        // cmp w2, #1
        if (ArmCondition.LT) goto B22;
        System.Array.Clear(/* … */);
        goto B22;

    B21:

    B22:
        return;

    B23:
        UnresolvedCall();
    }

    public void UnspawnStage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B42;
        CallIndirect(x9);
        if (x0 == 0) goto B42;
        if (x9 == 0) goto B44;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B45;
        if (ArmCondition.NE) goto B6;

    B44:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B11;
        goto B42;

    B45:
        CallIndirect(x9);
        if (x0 == 0) goto B42;

    B11:
        CallIndirect(x9);
        if (x0 == 0) goto B42;
        if (x9 == 0) goto B47;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B48;
        if (ArmCondition.NE) goto B14;

    B47:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B19;
        goto B42;

    B48:
        CallIndirect(x9);
        if (x0 == 0) goto B42;

    B19:
        CallIndirect(x9);
        if (x0 == 0) goto B42;
        if (x9 == 0) goto B50;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B52;
        if (ArmCondition.NE) goto B22;

    B50:
        UnresolvedCall();
        CallIndirect(x9);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B28;

    B51:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B37;
        goto B40;

    B52:
        CallIndirect(x9);
        // cmp w8, #1
        if (ArmCondition.NE) goto B51;

    B28:
        if (x0 == 0) goto B42;
        CallIndirect(x9);
        if (x0 == 0) goto B42;
        if (x9 == 0) goto B54;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B32;

    B54:
        UnresolvedCall();
        goto B55;

    B35:

    B55:
        CallIndirect(x9);
        // cmp w8, #1
        if (ArmCondition.NE) goto B40;

    B37:
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        UnityEngine.Object.Destroy(/* … */);

    B40:
        _ = Rendering.Utility.System.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B42;
        TailCall(Sekai.Core.LiveMonitorManager.End);

    B42:
        UnresolvedCall();
    }

    public void UnspawnStageObjects()
    {
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B28:
        if (x0 == 0) goto B27;
        goto B7;

    B4:
        UnresolvedCall();

    B5:
        CallIndirect(x8);

    B29:
        if (x0 == 0) goto B27;

    B7:
        // cmp w20, w8
        if (ArmCondition.GE) goto B31;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B29;
        goto B12;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B29;

    B12:
        if (x0 == 0) goto B27;
        CallIndirect(x9);
        if (x0 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B27;
        _ = UnityEngine.GameObject.gameObject;
        if (x21 == 0) goto B27;
        if (x9 == 0) goto B4;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B18;
        goto B4;

    B21:
        goto B5;

    B31:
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
    }

    public void UpdateCharacterAmbientLight(Color color, float intensity, int characterIndex, float duration, float startTime = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B15;
        if (x8 == 0) goto B15;
        // cmp w9, w19
        if (ArmCondition.LS) goto B16;
        if (x0 == 0) goto B7;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B7:
        Core.VirtualLive.StageManager.GetCharacterAmbientLight(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        if (x24 == 0) goto B15;
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B17;

    B11:
        // cmp w8, w19
        if (ArmCondition.LS) goto B16;
        UnresolvedCall();
        if (x8 == 0) goto B15;
        // cmp w9, w19
        if (ArmCondition.LS) goto B16;
        TailCall(DG.Tweening.TweenExtensions.Goto);

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateCharacterAmbientLight(int index, Color ambientColor, float intensity)
    {
        Core.VirtualLive.StageManager.GetCharacterAmbientLight(/* … */);
        if (x0 == 0) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

    public void UpdateCharacterRimLight(Color color, int characterIndex, float duration, float startTime = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B15;
        if (x8 == 0) goto B15;
        // cmp w9, w19
        if (ArmCondition.LS) goto B16;
        if (x0 == 0) goto B7;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B7:
        Core.VirtualLive.StageManager.GetCharacterRimLight(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        if (x24 == 0) goto B15;
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B17;

    B11:
        // cmp w8, w19
        if (ArmCondition.LS) goto B16;
        UnresolvedCall();
        if (x8 == 0) goto B15;
        // cmp w9, w19
        if (ArmCondition.LS) goto B16;
        TailCall(DG.Tweening.TweenExtensions.Goto);

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateCharacterRimLight(int index, Color rimColor)
    {
        Core.VirtualLive.StageManager.GetCharacterRimLight(/* … */);
        if (x0 == 0) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

    public void UpdateFog(Color color, float near, float far, float duration = 0)
    {
        // Generated implementations: 1, 120 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B5;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B5:
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    public void UpdateGlobalIntensity(float intensity, float duration = 0)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B4:
        if (x8 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    public void UpdateGlobalSpotLight(Color outerColor, Vector3 position, float radiusNear, float radiusFar, float duration = 0, float offset = 0)
    {
        // Generated implementations: 1, 232 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B5;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B5:
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B9;
        _ = UnityEngine.Transform.localPosition;
        if (x8 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        UnresolvedCall();
        TailCall(DG.Tweening.TweenExtensions.Goto);

    B9:
        UnresolvedCall();
    }

    public void UpdateRhythm(MusicScoreInfo info)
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
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B47;
        if (x0 == 0) goto B53;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Keys;
        if (x0 == 0) goto B53;
        System.Collections.Generic.Dictionary.KeyCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B46;
        if ((w9 & (1UL << 0)) != 0) goto B70;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B70:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B49;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B50;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x25 == 0) goto B51;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;
        goto B73;

    B17:
        // cmp x20, x8
        if (ArmCondition.GE) goto B6;

    B73:
        if (x22 == 0) goto B17;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B17;
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        goto B32;

    B31:

    B32:
        CallIndirect(x8);
        if (x9 == 0) goto B36;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B37;
        if (ArmCondition.NE) goto B34;

    B36:
        UnresolvedCall();
        goto B38;

    B37:

    B38:
        CallIndirect(x8);
        if (x9 == 0) goto B42;

    B40:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B43;
        if (ArmCondition.NE) goto B40;

    B42:
        UnresolvedCall();
        goto B44;

    B43:

    B44:
        CallIndirect(x8);
        if (x21 == 0) goto B48;
        CP.PlayableAnimator.SetAnimationNormalizeTime(/* … */);
        goto B17;

    B46:
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B47:
        return;

    B48:
        UnresolvedCall();
        goto B52;

    B49:
        UnresolvedCall();
        goto B52;

    B50:
        UnresolvedCall();
        goto B52;

    B51:
        UnresolvedCall();

    B52:

    B53:
        UnresolvedCall();
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;

    B75:
        // cmp w1, #1
        if (ArmCondition.NE) goto B78;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B47;
        UnresolvedCall();

    B78:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateStageAmbientLight(Color color, float intensity, float duration, float startTime = 0)
    {
        // Generated implementations: 1, 104 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B5;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B5:
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        UnresolvedCall();
        TailCall(DG.Tweening.TweenExtensions.Goto);

    B7:
        UnresolvedCall();
    }

    public void UpdateStageGrowLight(float intensity, float duration, float startTime = 0)
    {
        // Generated implementations: 1, 80 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B5;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B5:
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        UnresolvedCall();
        TailCall(DG.Tweening.TweenExtensions.Goto);

    B7:
        UnresolvedCall();
    }

    public void UpdateStageLight(Color color, float intensity)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public SekaiAmbientLight get_AmbientLight()
    {
        return Result();
    }

    public Dictionary<string, SekaiCharacterAmbientLight> get_CharacterAmbientLights()
    {
        return Result();
    }

    public Dictionary<string, SekaiCharacterRimLight> get_CharacterRimLights()
    {
        return Result();
    }

    public SekaiGlobalCharacterShadowLight get_CharacterShadowLight()
    {
        return Result();
    }

    public StageModelData get_CurrentStageModel()
    {
        return Result();
    }

    public SekaiDirectionalLight get_DirectionalLight()
    {
        return Result();
    }

    public SekaiFlareLight get_FlareLight()
    {
        return Result();
    }

    public SekaiGlobalSpotLight get_GlobalSpotLight()
    {
        return Result();
    }

    public MainCamera get_MainCamera()
    {
        return Result();
    }

    public Transform get_Root()
    {
        return Result();
    }

    public SubCamera get_SubCamera()
    {
        return Result();
    }

    public GameObject get_SubCameraRootObject()
    {
        return Result();
    }

    private void set_AmbientLight(SekaiAmbientLight value)
    {
        TailCall(Unresolved);
    }

    private void set_CharacterAmbientLights(Dictionary<string, SekaiCharacterAmbientLight> value)
    {
        TailCall(Unresolved);
    }

    private void set_CharacterRimLights(Dictionary<string, SekaiCharacterRimLight> value)
    {
        TailCall(Unresolved);
    }

    private void set_CharacterShadowLight(SekaiGlobalCharacterShadowLight value)
    {
        TailCall(Unresolved);
    }

    private void set_CurrentStageModel(StageModelData value)
    {
        TailCall(Unresolved);
    }

    private void set_DirectionalLight(SekaiDirectionalLight value)
    {
        TailCall(Unresolved);
    }

    private void set_FlareLight(SekaiFlareLight value)
    {
        TailCall(Unresolved);
    }

    private void set_GlobalSpotLight(SekaiGlobalSpotLight value)
    {
        TailCall(Unresolved);
    }

    private void set_MainCamera(MainCamera value)
    {
        TailCall(Unresolved);
    }

    private void set_Root(Transform value)
    {
        TailCall(Unresolved);
    }

    private void set_SubCamera(SubCamera value)
    {
        TailCall(Unresolved);
    }

    private void set_SubCameraRootObject(GameObject value)
    {
        TailCall(Unresolved);
    }

    // Generated implementations without a unique parent method: 2.
}
