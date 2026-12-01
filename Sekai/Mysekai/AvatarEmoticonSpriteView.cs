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
        // Async MoveNext: 1088 bytes, 64 blocks, 27 conditional branches.
        // Generated implementations: 2, 1100 bytes total.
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

    public void Dispose()
    {
        Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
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
        // Async MoveNext: 1076 bytes, 59 blocks, 25 conditional branches.
        // Generated implementations: 2, 1088 bytes total.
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

    public void DisposeImmediate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        SoundUtility.StopSe(/* … */);

    B16:
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.Object.Destroy(/* … */);

    B3:
        return;
    }

    private UniTask EndAsync(CancellationToken ct)
    {
        // Async MoveNext: 1908 bytes, 125 blocks, 51 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: UnityEngine.Animator.GetCurrentAnimatorStateInfo x1
        // Async call: UnityEngine.Animator.SetBool x1
        // Async call: UnityEngine.AnimatorStateInfo.get_length x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.Object.op_Equality x3
        // Generated implementations: 2, 1920 bytes total.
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

    public void FadePlaySe(string input)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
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
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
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
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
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
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B9;
        _ = UnityEngine.Transform.position;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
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
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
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
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        if (x0 == 0) goto B17;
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
        // cmp w8, #1
        if (ArmCondition.LE) goto B37;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B41;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B15;
        // cmp w8, #4
        if (ArmCondition.NE) goto B25;
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;
        if (w8 == 0) goto B26;
        TailCall(Sekai.SoundUtility.FadeStopSe);

    B37:
        if (w8 == 0) goto B45;
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;
        if ((w8 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();

    B40:
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;
        if (w8 == 0) goto B27;
        TailCall(Sekai.SoundUtility.StopSe);

    B41:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        TailCall(Sekai.SoundUtility.FadePlaySe);

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();

    B44:
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;
        if (w8 == 0) goto B28;
        TailCall(Sekai.SoundUtility.FadeSeVolume);

    B25:
        return;

    B45:
        TailCall(Sekai.Mysekai.AvatarEmoticonSpriteView.PlaySe);

    B28:
        UnresolvedCall();
        TailCall(Sekai.SoundUtility.FadeSeVolume);

    B26:
        UnresolvedCall();
        TailCall(Sekai.SoundUtility.FadeStopSe);

    B27:
        UnresolvedCall();
        TailCall(Sekai.SoundUtility.StopSe);
    }

    public void StopSe()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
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
        // Async MoveNext: 1328 bytes, 78 blocks, 32 conditional branches.
        // Async call: CP.GameObjectUtility.IsNull<object> x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.SoundUtility.StopSe x1
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.Object.Destroy x1
        // Generated implementations: 2, 1340 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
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
