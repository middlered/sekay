// Sekai.Mysekai.AvatarEmoticonParticleView
namespace Sekai.Mysekai;

class AvatarEmoticonParticleView
{
    public AvatarEmoticonParticleView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public UniTask DestroyGameObject(CancellationToken ct)
    {
        // Async MoveNext: 1372 bytes, 74 blocks, 33 conditional branches.
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach x1
        // Generated implementations: 3, 1412 bytes total.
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
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B4;
        return;

    B4:
        if (w8 == 0) goto B16;
        if (x21 == 0) goto B17;

    B6:
        if (x20 == 0) goto B20;

    B7:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (w8 == 0) goto B13;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        SoundUtility.StopSe(/* … */);

    B13:
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        TailCall(UnityEngine.Object.Destroy);

    B16:
        UnresolvedCall();
        if (x21 != 0) goto B6;

    B17:
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 != 0) goto B7;

    B20:
        UnresolvedCall();
    }

    public void FadePlaySe(string input)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B5;
        if (w8 == 0) goto B6;
        TailCall(Sekai.SoundUtility.FadePlaySe);

    B5:
        return;

    B6:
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

    public void PlaySe(string input)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (w8 == 0) goto B12;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if (w0 == 0) goto B7;
        _ = UnityEngine.Component.transform;
        if (x0 != 0) goto B9;
        goto B13;

    B7:
        if (x0 == 0) goto B13;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B13;

    B9:
        _ = UnityEngine.Transform.position;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        SoundUtility.PlayRandomSe3d(/* … */);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public void SetEmoticonRootType(AvatarEmoticonRootType emoticonRootType)
    {
        return;
    }

    public void SetIsPlaySe(bool isPlaySe)
    {
        return;
    }

    public void Setup(GameObject rootGameObject, Camera camera, bool isPlaySe = true)
    {
        // Generated implementations: 1, 28 bytes total.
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
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;
        goto B9;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B9;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        if (x8 == 0) goto B17;

    B9:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B13;
        if (x22 == 0) goto B14;

    B11:
        if (x21 == 0) goto B17;

    B12:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);
        Mysekai.AvatarEmoticonParticleView.SetupPlayLabel(/* … */);
        TailCall(Sekai.Mysekai.AvatarEmoticonParticleView.SetupAnimationClipSoundEvent);

    B13:
        UnresolvedCall();
        if (x22 != 0) goto B11;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x21 != 0) goto B12;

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
        if (ArmCondition.HI) goto B23;
        TailJumpIndirect(x10);
        TailCall(Sekai.Mysekai.AvatarEmoticonParticleView.PlaySe);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (w8 == 0) goto B23;
        if (w8 == 0) goto B24;
        TailCall(Sekai.SoundUtility.StopSe);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (w8 == 0) goto B23;
        if (w8 == 0) goto B25;
        TailCall(Sekai.SoundUtility.FadePlaySe);
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (w8 == 0) goto B23;
        if (w8 == 0) goto B26;
        TailCall(Sekai.SoundUtility.FadeSeVolume);
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        if (w8 == 0) goto B23;
        if (w8 == 0) goto B27;
        TailCall(Sekai.SoundUtility.FadeStopSe);

    B23:
        return;

    B24:
        UnresolvedCall();
        TailCall(Sekai.SoundUtility.StopSe);

    B25:
        UnresolvedCall();
        TailCall(Sekai.SoundUtility.FadePlaySe);

    B26:
        UnresolvedCall();
        TailCall(Sekai.SoundUtility.FadeSeVolume);

    B27:
        UnresolvedCall();
        TailCall(Sekai.SoundUtility.FadeStopSe);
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
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B23;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;

    B6:
        if (w8 == 0) goto B23;
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B24;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B24;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B24;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B24;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B24;
        _ = UnityEngine.Transform.forward;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        // fcmp s0, s1
        if (ArmCondition.MI) goto B21;
        // fcmp s0, s1
        // fcmp s0, s2
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();

    B21:
        _ = UnityEngine.Component.transform;
        // fcmp s11, #0.0
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (x19 == 0) goto B24;
        TailCall(UnityEngine.Transform.set_localRotation);

    B23:
        return;

    B24:
        UnresolvedCall();
    }

    private UniTask WaitAndDelete(CancellationToken ct)
    {
        // Async MoveNext: 1140 bytes, 69 blocks, 31 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.SoundUtility.StopSe x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.Object.Destroy x1
        // Generated implementations: 2, 1152 bytes total.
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

    public AvatarEmoticonRootType get_AvatarEmoticonRootType()
    {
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

}
