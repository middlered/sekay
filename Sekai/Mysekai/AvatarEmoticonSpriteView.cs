// Sekai.Mysekai.AvatarEmoticonSpriteView
namespace Sekai.Mysekai;

class AvatarEmoticonSpriteView
{
    static AvatarEmoticonSpriteView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Animator.StringToHash(/* … */);
        return Result();
    }

    public AvatarEmoticonSpriteView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public UniTask DestroyGameObject(CancellationToken ct)
    {
        // Async MoveNext: 1116 bytes, 66 blocks, 29 conditional branches.
        // Generated implementations: 2, 1128 bytes total.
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

    public void Dispose()
    {
        Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    public UniTask DisposeAsync(CancellationToken ct)
    {
        // Async MoveNext: 1124 bytes, 62 blocks, 28 conditional branches.
        // Generated implementations: 2, 1136 bytes total.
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

    public void DisposeImmediate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B4;

    B3:
        return;

    B4:
        _ = UnityEngine.Component.gameObject;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (w8 == 0) goto B11;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        SoundUtility.StopSe(/* … */);

    B11:
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Object.Destroy(/* … */);
        return;
    }

    private UniTask EndAsync(CancellationToken ct)
    {
        // Async MoveNext: 1932 bytes, 127 blocks, 53 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: UnityEngine.Animator.GetCurrentAnimatorStateInfo x1
        // Async call: UnityEngine.Animator.SetBool x1
        // Async call: UnityEngine.AnimatorStateInfo.get_length x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.Object.op_Equality x3
        // Generated implementations: 2, 1944 bytes total.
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

    public void FadePlaySe(string input)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (w8 == 0) goto B6;
        if (w8 == 0) goto B7;
        TailCall(Sekai.SoundUtility.FadePlaySe);

    B6:
        return;

    B7:
        UnresolvedCall();
        TailCall(Sekai.SoundUtility.FadePlaySe);
    }

    public void FadeSeVolume(string input)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B5;
        if (w8 == 0) goto B6;
        TailCall(Sekai.SoundUtility.FadeSeVolume);

    B5:
        return;

    B6:
        UnresolvedCall();
        TailCall(Sekai.SoundUtility.FadeSeVolume);
    }

    public void FadeStopSe(string input)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B5;
        if (w8 == 0) goto B6;
        TailCall(Sekai.SoundUtility.FadeStopSe);

    B5:
        return;

    B6:
        UnresolvedCall();
        TailCall(Sekai.SoundUtility.FadeStopSe);
    }

    private void LookAt(Vector3 target)
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B4;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B4;
        _ = UnityEngine.Transform.position;
        UnityEngine.Quaternion.LookRotation(/* … */);
        if (x19 == 0) goto B4;
        TailCall(UnityEngine.Transform.set_rotation);

    B4:
        UnresolvedCall();
    }

    public void PlaySe(string input)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (w8 == 0) goto B8;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B9;
        _ = UnityEngine.Transform.position;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        SoundUtility.PlayRandomSe3d(/* … */);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void PlaySe3d(string input, Vector3 position)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (w8 == 0) goto B7;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        SoundUtility.PlayRandomSe3d(/* … */);

    B7:
        return;
    }

    public void SetIsPlaySe(bool isPlaySe)
    {
        return;
    }

    public void Setup(GameObject rootGameObject, Camera targetCamera, bool isPlaySE)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x22 == 0) goto B17;
        _ = UnityEngine.GameObject.transform;
        if (x23 == 0) goto B17;
        UnityEngine.Transform.SetParent(/* … */);
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x22 == 0) goto B17;
        UnityEngine.Transform.set_localPosition(/* … */);
        Mysekai.AvatarEmoticonSpriteView.SetupPlayLabel(/* … */);
        Mysekai.AvatarEmoticonSpriteView.SetupAnimationClipSoundEvent(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B11;
        goto B14;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B14;

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        if (x8 == 0) goto B17;

    B14:
        if (x20 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        _ = UnityEngine.GameObject.transform;
        TailCall(Unresolved);

    B17:
        UnresolvedCall();
    }

    private void SetupAnimationClipSoundEvent()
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
        UnityEngine.Component.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B4:
        return;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B6:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        return;

    B12:
        UnresolvedCall();
    }

    private void SetupPlayLabel()
    {
        // cmp w8, #4
        if (ArmCondition.HI) goto B25;
        TailJumpIndirect(x10);
        TailCall(Sekai.Mysekai.AvatarEmoticonSpriteView.PlaySe);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (w8 == 0) goto B25;
        if (w8 == 0) goto B27;
        TailCall(Sekai.SoundUtility.StopSe);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;
        if (w8 == 0) goto B25;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        TailCall(Sekai.SoundUtility.FadePlaySe);
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if (w8 == 0) goto B25;
        if (w8 == 0) goto B28;
        TailCall(Sekai.SoundUtility.FadeSeVolume);
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        if (w8 == 0) goto B25;
        if (w8 == 0) goto B26;
        TailCall(Sekai.SoundUtility.FadeStopSe);

    B25:
        return;

    B26:
        UnresolvedCall();
        TailCall(Sekai.SoundUtility.FadeStopSe);

    B27:
        UnresolvedCall();
        TailCall(Sekai.SoundUtility.StopSe);

    B28:
        UnresolvedCall();
        TailCall(Sekai.SoundUtility.FadeSeVolume);
    }

    public void StopSe()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B5;
        if (w8 == 0) goto B6;
        TailCall(Sekai.SoundUtility.StopSe);

    B5:
        return;

    B6:
        UnresolvedCall();
        TailCall(Sekai.SoundUtility.StopSe);
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (x0 == 0) goto B6;
        _ = UnityEngine.Transform.position;
        TailCall(Sekai.Mysekai.AvatarEmoticonSpriteView.LookAt);

    B6:
        UnresolvedCall();
    }

    private UniTask WaitAndDelete(CancellationToken ct)
    {
        // Async MoveNext: 1340 bytes, 79 blocks, 33 conditional branches.
        // Async call: CP.GameObjectUtility.IsNull<object> x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.SoundUtility.StopSe x1
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.Object.Destroy x1
        // Generated implementations: 2, 1352 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public AvatarEmoticonViewType get_AvatarEmoticonViewType()
    {
        return Result();
    }

    public bool get_IsDestroyed()
    {
        return Result();
    }

    public string get_Name()
    {
        TailCall(UnityEngine.Object.get_name);
    }

    public Transform get_TargetTransform()
    {
        return Result();
    }

    private void set_TargetTransform(Transform value)
    {
        TailCall(Unresolved);
    }

}
