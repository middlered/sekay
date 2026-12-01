// Sekai.Core.VirtualLive.FarBaseAvatar
namespace Sekai.Core.VirtualLive;

class FarBaseAvatar
{
    public FarBaseAvatar()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void BakeMesh()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.SkinnedMeshRenderer.BakeMesh);

    B5:
        UnresolvedCall();
    }

    public void ChangeMotion(MasterAvatarMotion motion, float fadeTime = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B15;
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B15;
        CP.PlayableAnimator.ExistsAnimation(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        AssetBundleNames.GetVirtualLiveAvatarMotionBundleName(/* … */);
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x0 == 0) goto B15;
        CP.PlayableAnimator.RegisterAnimationClip(/* … */);

    B12:
        if (x0 == 0) goto B15;
        CP.PlayableAnimator.ChangeAnimation(/* … */);
        if (x0 == 0) goto B15;
        TailCall(CP.PlayableAnimator.SetAnimationNormalizeTime);

    B15:
        UnresolvedCall();
    }

    public void EndAdjustRhythm()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Sekai.Core.VirtualLive.FarBaseAvatar.ChangeMotion);
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (w8 == 0) goto B8;
        TailCall(UnityEngine.Object.Destroy);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);
    }

    private void OnFinishMotion(string motionName, int loopCount)
    {
        if (x0 == 0) goto B9;
        CP.PlayableAnimator.GetCurrentAnimationClip(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Motion.isLooping;
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        TailCall(Sekai.Core.VirtualLive.FarBaseAvatar.ChangeMotion);

    B9:
        UnresolvedCall();
    }

    public void PlayIdle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Sekai.Core.VirtualLive.FarBaseAvatar.ChangeMotion);
    }

    public void Setup(string bundleName, float animationOffset, int index)
    {
        _ = UnityEngine.Component.transform;
        Utility.AvatarUtility.CreateRenderAvatar(/* … */);
        Core.VirtualLive.FarBaseAvatar.SetupMesh(/* … */);
        TailCall(Sekai.Core.VirtualLive.FarBaseAvatar.SetupAnimation);
    }

    public void SetupAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B12;
        CP.PlayableAnimator.Initialize(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        Core.VirtualLive.FarBaseAvatar.ChangeMotion(/* … */);
        if (x0 == 0) goto B12;
        CP.PlayableAnimator.FinalizeSetup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        CP.PlayableAnimator.RegisterAnimationFinishCallBack(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    public void SetupMesh(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Mesh>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B10;
        UnityEngine.SkinnedMeshRenderer.BakeMesh(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.Renderer.sharedMaterial;
        UnresolvedCall();
        CallConstructor<UnityEngine.Material>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B10;
        UnityEngine.Material.set_renderQueue(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.Material.set_enableInstancing(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.Renderer.set_sharedMaterial(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.Renderer.set_enabled(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    public void StartAdjustRhythm()
    {
        return;
    }

    public void UpdateRhythm(MusicScoreInfo info, AvatarBehaviour.EventData timelineEvent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        CP.PlayableAnimator.GetCurrentAnimationName(/* … */);
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if (x8 == 0) goto B11;
        if (x19 == 0) goto B10;
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (x0 == 0) goto B11;
        CP.PlayableAnimator.SetAnimationNormalizeTime(/* … */);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public void UpdateRhythm(MusicScoreInfo info, AvatarEvent performanceEvent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        CP.PlayableAnimator.GetCurrentAnimationName(/* … */);
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if (x8 == 0) goto B11;
        if (x19 == 0) goto B10;
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (x0 == 0) goto B11;
        CP.PlayableAnimator.SetAnimationNormalizeTime(/* … */);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public bool get_AdjustRhythm()
    {
        return Result();
    }

    public Mesh get_BakedMesh()
    {
        return Result();
    }

    public Material get_Material()
    {
        return Result();
    }

    private void set_AdjustRhythm(bool value)
    {
        return;
    }

    public void set_BakedMesh(Mesh value)
    {
        TailCall(Unresolved);
    }

    private void set_Material(Material value)
    {
        TailCall(Unresolved);
    }

}
