// Sekai.Mysekai.MysekaiSoundObjectManager
namespace Sekai.Mysekai;

class MysekaiSoundObjectManager
{
    public MysekaiSoundObjectManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiSingletonMonoBehaviour<object>..ctor);
    }

    private ValueTuple<MysekaiSoundObject, float> GetNearestSoundObject(Vector3 playerPosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B15;
        Mysekai.MysekaiSoundObject.CalculateSoundVolume(/* … */);
        // fcmp s0, s11
        if (ArmCondition.LE) goto B4;
        goto B4;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        goto B19;
        goto B19;
        goto B19;

    B19:
        // cmp w1, #1
        if (ArmCondition.NE) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnUpdate()
    {
        TailCall(Sekai.Mysekai.MysekaiSoundObjectManager.OnUpdateSoundObject);
    }

    private void OnUpdateSoundObject()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        if (x0 == 0) goto B23;
        Mysekai.PlayerAvatarPresenter.GetViewTransform(/* … */);
        if (x0 == 0) goto B23;
        _ = UnityEngine.Transform.position;
        Mysekai.MysekaiSoundObjectManager.GetNearestSoundObject(/* … */);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B7:
        return;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B9:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B13;

    B11:
        if (x20 == 0) goto B23;
        Mysekai.MysekaiSoundObjectManager.PlaySE(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);

    B13:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        // fcmp s0, s1
        // fcmp s0, s1
        // fcmp s1, s0
        if (ArmCondition.MI) goto B7;
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B23;
        if (x8 == 0) goto B23;
        TailCall(Sekai.Mysekai.MysekaiSoundObjectManager.UpdateSEValue);

    B20:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        SoundManager.Stop(/* … */);
        if (x20 == 0) goto B23;
        Mysekai.MysekaiSoundObjectManager.PlaySE(/* … */);
        return;

    B23:
        UnresolvedCall();
    }

    private uint PlaySE(string cueName, float volume)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        SoundManager.PlaySE(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        SoundManager.GetPlayback(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

    public void RegisterTargetObject(MysekaiSoundObject mysekaiSoundObject)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public void RemoveTargetObject(MysekaiSoundObject mysekaiSoundObject)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove);

    B4:
        UnresolvedCall();
    }

    private void Update()
    {
        TailCall(Sekai.Mysekai.MysekaiSoundObjectManager.OnUpdateSoundObject);
    }

    private void UpdateSEValue(float volume)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        SoundManager.GetPlayback(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x19 == 0) goto B9;
        SoundManager.SetSoundEffectPlayerVolume(/* … */);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

}
