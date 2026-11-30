// Sekai.Avatar.AudienceAvatar
namespace Sekai.Avatar;

class AudienceAvatar
{
    public AudienceAvatar()
    {
        TailCall(Sekai.Avatar.AvatarBase..ctor);
    }

    public void ChangeLeftPenlightColor(PenlightColorData colorData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = Core.VirtualLive.PenlightColorData.ExistMasterPenlightColor;
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x11 == 0) goto B15;
        goto B13;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x11 == 0) goto B15;

    B13:
        if (x19 == 0) goto B15;
        Avatar.AvatarBase.SetLeftPenlightColor(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

    public void ChangeRightPenlightColor(PenlightColorData colorData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = Core.VirtualLive.PenlightColorData.ExistMasterPenlightColor;
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x11 == 0) goto B15;
        goto B13;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x11 == 0) goto B15;

    B13:
        if (x19 == 0) goto B15;
        Avatar.AvatarBase.SetRightPenlightColor(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

    private void DestroyAsset(SkinnedMeshRenderer meshRenderer)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        _ = UnityEngine.SkinnedMeshRenderer.sharedMesh;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.Destroy(/* … */);
        _ = UnityEngine.Renderer.sharedMaterial;
        TailCall(UnityEngine.Object.Destroy);

    B6:
        UnresolvedCall();
    }

    private void DestroyComponents<T>(GameObject obj)
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x19 == 0) goto B11;
        UnityEngine.GameObject.GetComponents<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;
        goto B8;

    B7:
        UnityEngine.Object.Destroy(/* … */);
        // cmp x21, x8
        if (ArmCondition.GE) goto B10;

    B8:
        if (w8 != 0) goto B7;
        UnresolvedCall();
        goto B7;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public void DestroyFirstPersonMode()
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
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Object.Destroy(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
    }

    public void EndAdjustRhythm()
    {
        return;
    }

    public GameObject GetCloneAvatar(Transform root)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.Instantiate<object>(/* … */);
        Avatar.AudienceAvatar.DestroyComponents<object>(/* … */);
        Avatar.AudienceAvatar.DestroyComponents<object>(/* … */);
        return Result();
    }

    private void OnEnable()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.Destroy(/* … */);
        TailJumpIndirect(x2);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B8:
        return;
    }

    public override void PlayIdle(float fadeTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.Avatar.AvatarBase.ChangeMotion);
    }

    public void SetPenlightReflection(bool enableReflection)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        _ = UnityEngine.Renderer.sharedMaterial;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 == 0) goto B7;
        // cmp w19, #0
        TailCall(UnityEngine.Material.SetFloat);

    B7:
        UnresolvedCall();
    }

    public void Setup(Transform parent, AvatarData data)
    {
        // Generated implementations: 1, 96 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        Avatar.AvatarBase.Setup(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B15;
        UnityEngine.Transform.SetParent(/* … */);
        _ = UnityEngine.Component.transform;
        UnresolvedCall();
        Avatar.AvatarBase.IsDisposed(/* … */);
        if (w0 == 0) goto B14;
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
        UnresolvedCall();
        if (x0 == 0) goto B15;
        _ = UnityEngine.SkinnedMeshRenderer.bones;
        UnresolvedCall();
        if (x0 == 0) goto B15;
        _ = UnityEngine.Renderer.enabled;
        CallIndirect(x9);

    B14:
        return;

    B15:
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CP.PlayableAnimator.UpdateInfo>(/* … */);
        if (x21 == 0) goto B20;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        if (x0 == 0) goto B20;
        CP.PlayableAnimator.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<Avatar.AvatarMotionLoader>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        AssetBundleNames.GetVirtualLiveAvatarMotionBundleName(/* … */);
        if (x21 == 0) goto B20;
        Avatar.AvatarMotionLoader.LoadMotionAssetBundle(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B20;
        CP.PlayableAnimator.ForceUpdate(/* … */);
        if (x0 == 0) goto B20;
        CP.PlayableAnimator.FinalizeSetup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B20;
        CP.PlayableAnimator.RegisterAnimationFinishCallBack(/* … */);
        if (x0 == 0) goto B20;
        CP.PlayableAnimator.SetLayerWeight(/* … */);
        if (x0 == 0) goto B20;
        CP.PlayableAnimator.SetLayerWeight(/* … */);
        AssetBundleNames.GetVirtualLiveAvatarMotionBundleName(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x0 == 0) goto B20;
        CP.PlayableAnimator.SetLayerMask(/* … */);
        return;

    B20:
        UnresolvedCall();
    }

    public UniTask<Transform> SetupFirstPersonMode(Transform cameraRoot, Vector3 cameraPositionOffset)
    {
        // Async MoveNext: 2360 bytes, 153 blocks, 45 conditional branches.
        // Async call: CP.GameObjectUtility.ChangeLayer x2
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.AssetBundleNames.GetVirtualLivePenlightBundleName x1
        // Async call: Sekai.AssetBundleUtility.LoadOrDownloadGameObject_Old x1
        // Async call: Sekai.Avatar.AvatarBase.SetupPenlight x1
        // Async call: Sekai.Core.VirtualLive.Penlight.ChangeColor x2
        // Async call: Sekai.Core.VirtualLive.Penlight.SetDitherTexture x2
        // Async call: Sekai.Core.VirtualLive.Penlight.Setup x2
        // Async call: Sekai.Core.VirtualLive.PenlightColorData..ctor x1
        // Async call: Sekai.MasterDataManager.GetMasterPenlightColor x1
        // Async call: Sekai.MasterPenlightColorModel..ctor x1
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.Component.get_transform x4
        // Async call: UnityEngine.GameObject..ctor x2
        // Async call: UnityEngine.GameObject.get_transform x2
        // Async call: UnityEngine.LayerMask.NameToLayer x2
        // Async call: UnityEngine.Object.op_Equality x2
        // Async call: UnityEngine.Object.op_Inequality x1
        // Async call: UnityEngine.Transform.SetParent x4
        // Async call: UnityEngine.Transform.get_position x1
        // Async call: UnityEngine.Transform.get_rotation x1
        // Async call: UnityEngine.Transform.set_localPosition x1
        // Async call: UnityEngine.Transform.set_localRotation x1
        // Async call: UnityEngine.Transform.set_position x1
        // Async call: UnityEngine.Transform.set_rotation x1
        // Generated implementations: 2, 2452 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void StartAdjustRhythm()
    {
        return;
    }

    public UniTask UpdateAvatarAsync(AvatarData data)
    {
        // Async MoveNext: 2328 bytes, 152 blocks, 54 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Avatar.AvatarBase.SetLeftPenlightColor x1
        // Async call: Sekai.Avatar.AvatarBase.SetRightPenlightColor x1
        // Async call: Sekai.Core.VirtualLive.PenlightColorData..ctor x1
        // Async call: Sekai.Core.VirtualLive.PenlightColorData.get_ExistMasterPenlightColor x2
        // Async call: Sekai.MasterDataManager.GetMasterPenlightColor x1
        // Async call: Sekai.MasterPenlightColorModel..ctor x1
        // Async call: Sekai.Utility.AvatarUtility.CreateAssetAsync x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.Material.SetColor x2
        // Async call: UnityEngine.Material.SetFloat x1
        // Async call: UnityEngine.Material.SetTexture x1
        // Async call: UnityEngine.Object.Destroy x3
        // Async call: UnityEngine.Renderer.get_sharedMaterial x5
        // Async call: UnityEngine.Renderer.set_enabled x2
        // Async call: UnityEngine.Renderer.set_sharedMaterial x1
        // Async call: UnityEngine.SkinnedMeshRenderer.get_sharedMesh x1
        // Async call: UnityEngine.SkinnedMeshRenderer.set_bones x1
        // Async call: UnityEngine.SkinnedMeshRenderer.set_sharedMesh x1
        // Async call: UnityEngine.Transform.GetChild x1
        // Async call: UnityEngine.Transform.get_childCount x1
        // Generated implementations: 2, 2340 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void UpdateFirstPersonMode(Quaternion rotation)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B21;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;

    B6:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B22;
        _ = UnityEngine.Transform.worldToLocalMatrix;
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B22;
        _ = UnityEngine.Transform.position;
        UnityEngine.Matrix4x4.MultiplyPoint(/* … */);
        if (x20 == 0) goto B22;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Matrix4x4.rotation;
        if (x0 == 0) goto B22;
        _ = UnityEngine.Transform.rotation;
        if (x20 == 0) goto B22;
        UnityEngine.Transform.set_localRotation(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B22;
        _ = UnityEngine.Transform.position;
        UnityEngine.Matrix4x4.MultiplyPoint(/* … */);
        if (x20 == 0) goto B22;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Matrix4x4.rotation;
        if (x0 == 0) goto B22;
        _ = UnityEngine.Transform.rotation;
        if (x20 == 0) goto B22;
        UnityEngine.Transform.set_localRotation(/* … */);
        if (x0 == 0) goto B22;
        UnityEngine.Transform.set_rotation(/* … */);

    B21:
        return;

    B22:
        UnresolvedCall();
    }

    public void UpdatePenlightReflectionParam()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B17;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;

    B6:
        if (x0 == 0) goto B30;
        _ = UnityEngine.Renderer.sharedMaterial;
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        goto B17;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;

    B11:
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        goto B17;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;

    B15:
        if (w8 == 0) goto B18;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;

    B17:
        return;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;

    B19:
        if (x0 == 0) goto B30;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B30;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B30;
        _ = UnityEngine.Transform.lossyScale;
        if (x0 == 0) goto B30;
        _ = UnityEngine.Transform.lossyScale;
        if (x0 == 0) goto B30;
        _ = UnityEngine.Renderer.sharedMaterial;
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        if (x20 == 0) goto B30;
        UnityEngine.Material.SetVector(/* … */);
        if (x0 == 0) goto B30;
        _ = UnityEngine.Renderer.sharedMaterial;
        if (x0 == 0) goto B30;
        TailCall(UnityEngine.Material.SetVector);

    B30:
        UnresolvedCall();
    }

    public void UpdatePlayableAnimatorLevel(Vector3 basePosition)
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
        if (x0 == 0) goto B47;
        _ = CP.PlayableAnimator.UpdateMode;
        if (w0 == 0) goto B46;
        // cmp w8, #1
        if (ArmCondition.LE) goto B10;
        if (w8 == 0) goto B11;
        if (x0 == 0) goto B47;
        _ = UnityEngine.Transform.position;
        // fcmp s8, s2
        if (ArmCondition.LE) goto B14;
        if (x0 == 0) goto B47;
        goto B13;

    B10:
        goto B46;

    B11:
        if (x0 == 0) goto B47;

    B13:
        TailCall(CP.PlayableAnimator.SetManualUpdateLevel);

    B14:
        if (x0 == 0) goto B47;
        _ = UnityEngine.Transform.position;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x0 == 0) goto B47;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B19:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B43;
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B29;
        goto B30;

    B28:
        if ((w9 & (1UL << 0)) != 0) goto B30;

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
        // fcmp s8, s0
        if (ArmCondition.MI) goto B37;
        if ((w9 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B35;
        goto B36;

    B34:
        if ((w9 & (1UL << 0)) != 0) goto B36;

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();
        UnresolvedCall();
        goto B19;

    B37:
        if ((w9 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B41;
        goto B42;

    B40:
        if ((w9 & (1UL << 0)) != 0) goto B42;

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();
        UnresolvedCall();

    B43:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B44:
        if (x0 == 0) goto B47;
        CP.PlayableAnimator.SetManualUpdateLevel(/* … */);

    B46:
        return;

    B47:
        UnresolvedCall();
        goto B51;
        goto B51;
        goto B51;
        goto B51;

    B51:
        // cmp w1, #1
        if (ArmCondition.NE) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B44;
        UnresolvedCall();

    B54:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateRhythm(MusicScoreInfo info, AvatarEvent performanceEvent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B10;
        if (x0 == 0) goto B11;
        CP.PlayableAnimator.GetCurrentAnimationName(/* … */);
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x19 == 0) goto B10;
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (x22 == 0) goto B11;
        UnresolvedCall();
        CP.PlayableAnimator.SetAnimationNormalizeTime(/* … */);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public Transform get_HeadRoot()
    {
        return Result();
    }

    private void set_HeadRoot(Transform value)
    {
        TailCall(Unresolved);
    }

}
