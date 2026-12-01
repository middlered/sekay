// Sekai.Avatar.RenderAudienceAvatar
namespace Sekai.Avatar;

class RenderAudienceAvatar
{
    public RenderAudienceAvatar()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Avatar.AvatarBase..ctor);
    }

    private void DestoryDecoration()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        if (x0 == 0) goto B47;
        UnityEngine.Transform.GetEnumerator(/* … */);
        goto B9;

    B8:
        UnityEngine.Object.Destroy(/* … */);

    B9:
        if (x20 == 0) goto B43;
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        goto B16;

    B15:

    B16:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if (x20 == 0) goto B44;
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
        if (x0 == 0) goto B45;
        // cmp w10, w9
        if (ArmCondition.LO) goto B42;
        // cmp x8, x1
        if (ArmCondition.NE) goto B42;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B8;
        UnresolvedCall();
        goto B8;

    B29:

    B30:
        UnresolvedCall();
        if (x0 == 0) goto B38;
        if (x9 == 0) goto B58;

    B33:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B33;

    B58:
        UnresolvedCall();
        goto B59;

    B36:

    B59:
        CallIndirect(x9);

    B38:
        if (x20 != 0) goto B48;
        // cmp w22, #5
        if (ArmCondition.EQ) goto B41;
        if (w22 != 0) goto B3;

    B41:
        UnresolvedCall();
        return;

    B42:
        UnresolvedCall();
        goto B46;

    B43:
        UnresolvedCall();
        goto B46;

    B44:
        UnresolvedCall();
        goto B46;

    B45:
        UnresolvedCall();

    B46:

    B47:
        UnresolvedCall();

    B48:
        UnresolvedCall();
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;

    B60:
        // cmp w1, #1
        if (ArmCondition.NE) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        goto B30;

    B62:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void DestoryPenlight()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B40;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B40;

    B6:
        if (x0 == 0) goto B88;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B88;
        UnityEngine.Transform.GetEnumerator(/* … */);
        goto B10;

    B9:
        UnityEngine.Object.Destroy(/* … */);

    B10:
        if (x20 == 0) goto B81;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        if (x20 == 0) goto B83;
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
        if (x0 == 0) goto B84;
        // cmp w10, w9
        if (ArmCondition.LO) goto B79;
        // cmp x8, x1
        if (ArmCondition.NE) goto B79;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B9;
        UnresolvedCall();
        goto B9;

    B30:

    B31:
        UnresolvedCall();
        if (x0 == 0) goto B39;
        if (x9 == 0) goto B108;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B37;
        if (ArmCondition.NE) goto B34;

    B108:
        UnresolvedCall();
        goto B109;

    B37:

    B109:
        CallIndirect(x9);

    B39:
        if (x20 != 0) goto B89;

    B40:
        if (w8 == 0) goto B43;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B44;
        goto B78;

    B43:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B78;

    B44:
        if (x0 == 0) goto B88;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B88;
        UnityEngine.Transform.GetEnumerator(/* … */);
        goto B48;

    B47:
        UnityEngine.Object.Destroy(/* … */);

    B48:
        if (x19 == 0) goto B82;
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
        if ((w0 & (1UL << 0)) == 0) goto B68;
        if (x19 == 0) goto B85;
        if (x9 == 0) goto B61;

    B59:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B62;
        if (ArmCondition.NE) goto B59;

    B61:
        UnresolvedCall();
        goto B63;

    B62:

    B63:
        CallIndirect(x8);
        if (x0 == 0) goto B86;
        // cmp w10, w9
        if (ArmCondition.LO) goto B80;
        // cmp x8, x1
        if (ArmCondition.NE) goto B80;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B47;
        UnresolvedCall();
        goto B47;

    B68:

    B69:
        UnresolvedCall();
        if (x0 == 0) goto B77;
        if (x9 == 0) goto B111;

    B72:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B75;
        if (ArmCondition.NE) goto B72;

    B111:
        UnresolvedCall();
        goto B112;

    B75:

    B112:
        CallIndirect(x9);

    B77:
        if (x19 != 0) goto B90;

    B78:
        return;

    B79:
        UnresolvedCall();
        goto B87;

    B80:
        UnresolvedCall();
        goto B87;

    B81:
        UnresolvedCall();
        goto B87;

    B82:
        UnresolvedCall();
        goto B87;

    B83:
        UnresolvedCall();
        goto B87;

    B84:
        UnresolvedCall();
        goto B87;

    B85:
        UnresolvedCall();
        goto B87;

    B86:
        UnresolvedCall();

    B87:

    B88:
        UnresolvedCall();

    B89:
        UnresolvedCall();

    B90:
        UnresolvedCall();
        goto B100;
        goto B103;
        goto B100;
        goto B103;
        goto B100;
        goto B103;
        goto B100;
        goto B103;
        goto B100;
        goto B103;

    B100:
        // cmp w1, #1
        if (ArmCondition.NE) goto B102;
        UnresolvedCall();
        UnresolvedCall();
        goto B69;

    B102:
        UnresolvedCall();
        goto B106;

    B103:
        // cmp w1, #1
        if (ArmCondition.NE) goto B105;
        UnresolvedCall();
        UnresolvedCall();
        goto B31;

    B105:
        UnresolvedCall();

    B106:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void DestroyCameraPenlight()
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
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B28;
        UnityEngine.Transform.SetParent(/* … */);
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        if (x0 == 0) goto B28;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();

    B37:
        if (x0 == 0) goto B28;
        UnityEngine.Transform.set_localRotation(/* … */);
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B28;
        UnityEngine.Transform.SetParent(/* … */);
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();

    B41:
        if (x0 == 0) goto B28;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();

    B45:
        if (x0 == 0) goto B28;
        UnityEngine.Transform.set_localRotation(/* … */);
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B49;
        UnresolvedCall();

    B49:
        TailCall(UnityEngine.Object.Destroy);

    B28:
        UnresolvedCall();
    }

    public Transform GetBoneTransform(string boneName)
    {
        // Generated implementations: 1, 56 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B25;
        UnresolvedCall();
        if (x0 == 0) goto B25;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B25;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B20;

    B7:
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.First<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B17;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B18;

    B9:
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B11:
        if (w8 == 0) goto B23;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        CP.LogUtility.LogError(/* … */);
        goto B20;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B9;

    B18:
        if (x0 == 0) goto B25;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B20:
        return Result();

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B25:
        UnresolvedCall();
    }

    public override void PlayIdle(float fadeTime = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.Avatar.AvatarBase.ChangeMotion);
    }

    public void SetAvatarAlpha(float alpha)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        UnityEngine.Renderer.GetPropertyBlock(/* … */);

    B4:
        if (x0 == 0) goto B17;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.Renderer.SetPropertyBlock(/* … */);

    B7:
        if (x0 == 0) goto B9;
        UnityEngine.Renderer.GetPropertyBlock(/* … */);

    B9:
        if (x0 == 0) goto B17;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.Renderer.SetPropertyBlock(/* … */);

    B12:
        if (x0 == 0) goto B14;
        Core.VirtualLive.Penlight.ChangeAlpha(/* … */);

    B14:
        if (x0 == 0) goto B16;
        TailCall(Sekai.Core.VirtualLive.Penlight.ChangeAlpha);

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    public void SetDistance(float value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        UnityEngine.Renderer.GetPropertyBlock(/* … */);

    B4:
        UnityEngine.Shader.PropertyToID(/* … */);
        if (x20 == 0) goto B13;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.Renderer.SetPropertyBlock(/* … */);

    B7:
        if (x0 == 0) goto B9;
        UnityEngine.Renderer.GetPropertyBlock(/* … */);

    B9:
        UnityEngine.Shader.PropertyToID(/* … */);
        if (x20 == 0) goto B13;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x0 == 0) goto B12;
        TailCall(UnityEngine.Renderer.SetPropertyBlock);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public void Setup(Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        Avatar.AvatarBase.Setup(/* … */);
        Avatar.AvatarBase.IsDisposed(/* … */);
        if (w0 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B6;
        UnityEngine.Renderer.GetPropertyBlock(/* … */);
        CallIndirect(x9);
        Avatar.AvatarBase.SetupPenlight(/* … */);
        TailJumpIndirect(x2);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    protected override void SetupAnimation()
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
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B16;
        CP.PlayableAnimator.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<Avatar.AvatarMotionLoader>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        AssetBundleNames.GetVirtualLiveAvatarMotionBundleName(/* … */);
        if (x21 == 0) goto B16;
        Avatar.AvatarMotionLoader.LoadMotionAssetBundle(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B16;
        CP.PlayableAnimator.FinalizeSetup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B16;
        CP.PlayableAnimator.RegisterAnimationFinishCallBack(/* … */);
        if (x0 == 0) goto B16;
        CP.PlayableAnimator.SetLayerWeight(/* … */);
        if (x0 == 0) goto B16;
        CP.PlayableAnimator.SetLayerWeight(/* … */);
        AssetBundleNames.GetVirtualLiveAvatarMotionBundleName(/* … */);
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x0 == 0) goto B16;
        CP.PlayableAnimator.SetLayerMask(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

    public Transform SetupCameraPenlight(Transform cameraRoot)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B8;

    B4:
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
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B6:
        if (w8 == 0) goto B19;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B20;

    B8:
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B10:
        if (w8 == 0) goto B18;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B18:
        UnresolvedCall();
        goto B11;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B8;

    B20:
        if (w8 == 0) goto B23;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B24;

    B22:
        return Result();

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B22;

    B24:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x22 == 0) goto B41;
        _ = UnityEngine.GameObject.transform;
        UnresolvedCall();
        if (x0 == 0) goto B41;
        UnityEngine.Transform.SetParent(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        if (x21 == 0) goto B41;
        UnityEngine.Transform.set_localPosition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        if (x21 == 0) goto B41;
        UnityEngine.Transform.set_localRotation(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x21 == 0) goto B41;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B41;
        UnityEngine.Transform.SetParent(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B41;
        _ = UnityEngine.Transform.position;
        UnityEngine.Transform.set_position(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B41;
        _ = UnityEngine.Transform.rotation;
        UnityEngine.Transform.set_rotation(/* … */);
        if (x0 == 0) goto B41;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B41;
        UnityEngine.Transform.SetParent(/* … */);
        if (x0 == 0) goto B41;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B41;
        UnityEngine.Transform.SetParent(/* … */);
        return Result();

    B41:
        UnresolvedCall();
    }

    public UniTask UpdateAvatarAsync(AvatarData data, int layer)
    {
        // Async MoveNext: 4988 bytes, 295 blocks, 101 conditional branches.
        // Async call: CP.GameObjectUtility.ChangeLayer x2
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.AssetBundleNames.GetVirtualLiveAvatarDecorationBundleName x1
        // Async call: Sekai.AssetBundleNames.GetVirtualLiveAvatarSkinBundleName x1
        // Async call: Sekai.AssetBundleNames.GetVirtualLivePenlightBundleName x1
        // Async call: Sekai.AssetBundleUtility.LoadOrDownloadAsset_Old<object> x2
        // Async call: Sekai.AssetBundleUtility.LoadOrDownloadGameObject_Old x2
        // Async call: Sekai.Avatar.AvatarBase.IsDisposed x5
        // Async call: Sekai.Avatar.RenderAudienceAvatar.DestoryDecoration x2
        // Async call: Sekai.Avatar.RenderAudienceAvatar.DestoryPenlight x1
        // Async call: Sekai.Avatar.RenderAudienceAvatar.SetDistance x1
        // Async call: Sekai.Core.VirtualLive.Penlight.ChangeColor x2
        // Async call: Sekai.Core.VirtualLive.Penlight.SetDitherTexture x2
        // Async call: Sekai.Core.VirtualLive.Penlight.Setup x2
        // Async call: Sekai.Core.VirtualLive.PenlightColorData..ctor x1
        // Async call: Sekai.MasterDataManager.GetMasterPenlightColor x1
        // Async call: Sekai.MasterPenlightColorModel..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindAll x1
        // Async call: System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType> x1
        // Async call: System.Object..ctor x1
        // Async call: System.Predicate<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.String.Split x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.Material.SetTexture x2
        // Async call: UnityEngine.MaterialPropertyBlock.SetColor x1
        // Async call: UnityEngine.MaterialPropertyBlock.SetTexture x2
        // Async call: UnityEngine.Object.Instantiate<object> x1
        // Async call: UnityEngine.Object.get_name x1
        // Async call: UnityEngine.Renderer.GetPropertyBlock x1
        // Async call: UnityEngine.Renderer.SetPropertyBlock x1
        // Async call: UnityEngine.Renderer.get_sharedMaterial x2
        // Async call: UnityEngine.Shader.PropertyToID x3
        // Generated implementations: 3, 5056 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void UpdateCameraPenlight(Quaternion rotation)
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
        if (x0 == 0) goto B26;
        _ = UnityEngine.Transform.parent;
        _ = UnityEngine.Component.transform;
        if (x21 == 0) goto B26;
        UnityEngine.Transform.SetParent(/* … */);
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B26;
        _ = UnityEngine.Transform.localPosition;
        if (x21 == 0) goto B26;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B26;
        _ = UnityEngine.Transform.localRotation;
        if (x21 == 0) goto B26;
        UnityEngine.Transform.set_localRotation(/* … */);
        if (x0 == 0) goto B26;
        UnityEngine.Transform.SetParent(/* … */);
        if (x0 == 0) goto B26;
        _ = UnityEngine.Transform.parent;
        _ = UnityEngine.Component.transform;
        if (x21 == 0) goto B26;
        UnityEngine.Transform.SetParent(/* … */);
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B26;
        _ = UnityEngine.Transform.localPosition;
        if (x21 == 0) goto B26;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B26;
        _ = UnityEngine.Transform.localRotation;
        if (x21 == 0) goto B26;
        UnityEngine.Transform.set_localRotation(/* … */);
        if (x0 == 0) goto B26;
        UnityEngine.Transform.SetParent(/* … */);
        if (x0 == 0) goto B26;
        TailCall(UnityEngine.Transform.set_rotation);

    B26:
        UnresolvedCall();
    }

}
