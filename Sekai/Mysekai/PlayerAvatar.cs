// Sekai.Mysekai.PlayerAvatar
namespace Sekai.Mysekai;

class PlayerAvatar
{
    public PlayerAvatar()
    {
        TailCall(Sekai.Avatar.AvatarBase..ctor);
    }

    public void ChangeLeftPenlightColor(PenlightColorData colorData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        Avatar.AvatarBase.SetLeftPenlightColor(/* … */);
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public void ChangeRightPenlightColor(PenlightColorData colorData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        Avatar.AvatarBase.SetRightPenlightColor(/* … */);
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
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

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B3:
        if (x0 == 0) goto B10;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Object.Destroy(/* … */);
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public float GetDitherValue()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B6:
        if (x0 == 0) goto B13;
        _ = UnityEngine.Renderer.sharedMaterial;
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B9:
        return Result();

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B11:
        if (x0 == 0) goto B13;
        _ = UnityEngine.Renderer.sharedMaterial;
        TailCall(Sekai.Mysekai.MysekaiMaterialExtension.GetDitherAlpha);

    B13:
        UnresolvedCall();
    }

    private void OnEnable()
    {
        return;
    }

    public override void PlayIdle(float fadeTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Sekai.Avatar.AvatarBase.ChangeMotion);
    }

    public void Setup(Transform parent, AvatarData data, string userId)
    {
        // Generated implementations: 1, 96 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Avatar.AvatarBase.Setup(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B17;
        UnityEngine.Transform.SetParent(/* … */);
        Avatar.AvatarBase.IsDisposed(/* … */);
        if (w0 == 0) goto B16;
        if (w8 == 0) goto B7;
        if (x22 != 0) goto B11;
        goto B8;

    B7:
        UnresolvedCall();
        if (x22 != 0) goto B11;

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
        if (x0 == 0) goto B17;
        _ = UnityEngine.SkinnedMeshRenderer.bones;
        UnresolvedCall();
        if (x0 == 0) goto B17;
        _ = UnityEngine.Renderer.enabled;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B17;
        UnresolvedCall();
        CallIndirect(x9);

    B16:
        return;

    B17:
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
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CP.PlayableAnimator.UpdateInfo>(/* … */);
        if (x21 == 0) goto B21;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        if (x0 == 0) goto B21;
        CP.PlayableAnimator.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<Avatar.AvatarMotionLoader>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        AssetBundleNames.GetVirtualLiveAvatarMotionBundleName(/* … */);
        if (x22 == 0) goto B21;
        Avatar.AvatarMotionLoader.LoadMotionAssetBundle(/* … */);
        AssetBundleNames.GetMysekaiPlayerMotionName(/* … */);
        if (x21 == 0) goto B21;
        Avatar.AvatarMotionLoader.LoadMotionAssetBundle(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B21;
        CP.PlayableAnimator.ForceUpdate(/* … */);
        if (x0 == 0) goto B21;
        CP.PlayableAnimator.FinalizeSetup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B21;
        CP.PlayableAnimator.RegisterAnimationFinishCallBack(/* … */);
        if (x0 == 0) goto B21;
        CP.PlayableAnimator.SetLayerWeight(/* … */);
        if (x0 == 0) goto B21;
        CP.PlayableAnimator.SetLayerWeight(/* … */);
        AssetBundleNames.GetVirtualLiveAvatarMotionBundleName(/* … */);
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x0 == 0) goto B21;
        CP.PlayableAnimator.SetLayerMask(/* … */);
        return;

    B21:
        UnresolvedCall();
    }

    public UniTask UpdateAvatarAsync(AvatarData data)
    {
        // Async MoveNext: 1316 bytes, 77 blocks, 27 conditional branches.
        // Async call: Sekai.Utility.AvatarUtility.CreateMysekaiAssetAsync x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.Object.Destroy x3
        // Async call: UnityEngine.Renderer.get_sharedMaterial x1
        // Async call: UnityEngine.Renderer.set_enabled x2
        // Async call: UnityEngine.Renderer.set_sharedMaterial x1
        // Async call: UnityEngine.SkinnedMeshRenderer.get_sharedMesh x1
        // Async call: UnityEngine.SkinnedMeshRenderer.set_bones x1
        // Async call: UnityEngine.SkinnedMeshRenderer.set_sharedMesh x1
        // Async call: UnityEngine.Transform.GetChild x1
        // Async call: UnityEngine.Transform.get_childCount x1
        // Generated implementations: 2, 1328 bytes total.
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

    public void UpdateDitherValue(float value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B6:
        if (x0 == 0) goto B13;
        _ = UnityEngine.Renderer.sharedMaterial;
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B9:
        return;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B11:
        if (x0 == 0) goto B13;
        _ = UnityEngine.Renderer.sharedMaterial;
        TailCall(Sekai.Mysekai.MysekaiMaterialExtension.SetDitherAlpha);

    B13:
        UnresolvedCall();
    }

    public Animator get_Animator()
    {
        return Result();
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
