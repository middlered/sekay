// Sekai.Core.VirtualLive.MyArm
namespace Sekai.Core.VirtualLive;

class MyArm
{
    static MyArm()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        TailCall(Unresolved);
    }

    public MyArm()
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

    public void ChangeColor(PenlightColorData colorData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x21 == 0) goto B8;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B8;
        Core.VirtualLive.Penlight.ChangeColor(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    public void ChangeMotion(string motionName, float fadeTime = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.String.Concat(/* … */);
        UnityEngine.Resources.Load<object>(/* … */);
        if (x21 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B12;
        CP.PlayableAnimator.ExistsAnimation(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B12;
        CP.PlayableAnimator.RegisterAnimationClip(/* … */);

    B10:
        if (x0 == 0) goto B12;
        CP.PlayableAnimator.ChangeAnimation(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    private void OnFinishMotion(string motionName, int loopCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        CP.PlayableAnimator.GetCurrentAnimationClip(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Motion.isLooping;
        if ((w0 & (1UL << 0)) == 0) goto B6;
        return;

    B6:
        if (x0 == 0) goto B14;
        CP.PlayableAnimator.GetCurrentAnimationName(/* … */);
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        goto B13;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x0 == 0) goto B14;
        CP.PlayableAnimator.SetSpeed(/* … */);

    B13:
        TailCall(Sekai.Core.VirtualLive.MyArm.ChangeMotion);

    B14:
        UnresolvedCall();
    }

    public void PlayIdle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        CP.PlayableAnimator.SetSpeed(/* … */);
        TailCall(Sekai.Core.VirtualLive.MyArm.ChangeMotion);

    B4:
        UnresolvedCall();
    }

    public void PlaySwing()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        CP.PlayableAnimator.SetSpeed(/* … */);
        TailCall(Sekai.Core.VirtualLive.MyArm.ChangeMotion);

    B4:
        UnresolvedCall();
    }

    public void Sasage(float progress, float speed = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        CP.PlayableAnimator.SetSpeed(/* … */);
        if (x0 == 0) goto B8;
        CP.PlayableAnimator.GetCurrentAnimationName(/* … */);
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B6;
        Core.VirtualLive.MyArm.ChangeMotion(/* … */);

    B6:
        if (x0 == 0) goto B8;
        TailCall(CP.PlayableAnimator.SetAnimationNormalizeTime);

    B8:
        UnresolvedCall();
    }

    public UniTask Setup()
    {
        // Async MoveNext: 2136 bytes, 118 blocks, 45 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.AssetBundleNames.GetVirtualLivePenlightBundleName x1
        // Async call: Sekai.AssetBundleUtility.LoadOrDownloadGameObject_Old x1
        // Async call: Sekai.Core.VirtualLive.MyArm.SetupAnimation x1
        // Async call: Sekai.Core.VirtualLive.Penlight.Setup x1
        // Async call: Sekai.MasterDataManager.GetMasterPenlight x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.Object.Instantiate<object> x1
        // Async call: UnityEngine.Resources.Load<object> x1
        // Generated implementations: 3, 2176 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetupAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B11;
        CP.PlayableAnimator.Initialize(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x0 == 0) goto B11;
        CP.PlayableAnimator.SetSpeed(/* … */);
        Core.VirtualLive.MyArm.ChangeMotion(/* … */);
        if (x0 == 0) goto B11;
        CP.PlayableAnimator.FinalizeSetup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B11;
        CP.PlayableAnimator.RegisterAnimationFinishCallBack(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    public void UpdateMotion(string motionName, float progress)
    {
        if (x0 == 0) goto B5;
        CP.PlayableAnimator.GetCurrentAnimationName(/* … */);
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B3;
        Core.VirtualLive.MyArm.ChangeMotion(/* … */);

    B3:
        if (x0 == 0) goto B5;
        TailCall(CP.PlayableAnimator.SetAnimationNormalizeTime);

    B5:
        UnresolvedCall();
    }

    public void WaveLeft(float progress)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        CP.PlayableAnimator.SetSpeed(/* … */);
        if (x0 == 0) goto B8;
        CP.PlayableAnimator.GetCurrentAnimationName(/* … */);
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B6;
        Core.VirtualLive.MyArm.ChangeMotion(/* … */);

    B6:
        if (x0 == 0) goto B8;
        TailCall(CP.PlayableAnimator.SetAnimationNormalizeTime);

    B8:
        UnresolvedCall();
    }

    public void WaveRight(float progress, float speed = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        CP.PlayableAnimator.SetSpeed(/* … */);
        if (x0 == 0) goto B8;
        CP.PlayableAnimator.GetCurrentAnimationName(/* … */);
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B6;
        Core.VirtualLive.MyArm.ChangeMotion(/* … */);

    B6:
        if (x0 == 0) goto B8;
        TailCall(CP.PlayableAnimator.SetAnimationNormalizeTime);

    B8:
        UnresolvedCall();
    }

    public Penlight get_Penlight()
    {
        return Result();
    }

    private void set_Penlight(Penlight value)
    {
        TailCall(Unresolved);
    }

}
