// Sekai.Rendering.SekaiVolume
namespace Sekai.Rendering;

class SekaiVolume
{
    public SekaiVolume()
    {
        TailCall(System.Object..ctor);
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Rendering.CoreUtils.Destroy(/* … */);
        TailCall(Unresolved);
    }

    private void SetupProfile(VolumeProfile target, VolumeProfile template)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B17;
        if (x0 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x19 == 0) goto B14;

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B10:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B24;
        System.Object.GetType(/* … */);
        UnityEngine.Rendering.VolumeProfile.Add(/* … */);
        goto B6;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B18;

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        return;

    B17:
        UnresolvedCall();

    B18:
        if ((w9 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        goto B21;

    B20:

    B21:
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B25;

    B24:
        UnresolvedCall();
        goto B26;

    B25:
        System.Object.GetType(/* … */);
        UnresolvedCall();

    B26:
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;

    B34:
        // cmp w1, #1
        if (ArmCondition.NE) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B16;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetupVolume(GameObject gameObject, string profileName)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B30;
        UnityEngine.GameObject.TryGetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();

    B5:
        if (x8 == 0) goto B30;
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B10;
        goto B12;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B12;

    B10:
        System.String.Concat(/* … */);
        UnityEngine.Resources.Load<object>(/* … */);
        UnityEngine.ScriptableObject.CreateInstance<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B30;
        UnityEngine.Object.set_hideFlags(/* … */);
        Rendering.SekaiVolume.SetupProfile(/* … */);

    B12:
        if (x0 == 0) goto B30;
        UnresolvedCall();
        if (x0 == 0) goto B30;
        UnityEngine.Rendering.VolumeProfile.TryGet<object>(/* … */);
        if (x0 == 0) goto B30;
        UnityEngine.Rendering.VolumeProfile.TryGet<object>(/* … */);
        if (x0 == 0) goto B30;
        UnityEngine.Rendering.VolumeProfile.TryGet<object>(/* … */);
        if (x0 == 0) goto B30;
        UnityEngine.Rendering.VolumeProfile.TryGet<object>(/* … */);
        if (x0 == 0) goto B30;
        UnityEngine.Rendering.VolumeProfile.TryGet<object>(/* … */);
        if (x0 == 0) goto B30;
        UnityEngine.Rendering.VolumeProfile.TryGet<object>(/* … */);
        if (x0 == 0) goto B30;
        UnityEngine.Rendering.VolumeProfile.TryGet<object>(/* … */);
        if (x0 == 0) goto B30;
        UnityEngine.Rendering.VolumeProfile.TryGet<object>(/* … */);
        if (x0 == 0) goto B30;
        UnityEngine.Rendering.VolumeProfile.TryGet<object>(/* … */);
        if (x0 == 0) goto B30;
        UnityEngine.Rendering.VolumeProfile.TryGet<object>(/* … */);
        if (x0 == 0) goto B30;
        UnityEngine.Rendering.VolumeProfile.TryGet<object>(/* … */);
        if (x0 == 0) goto B30;
        UnityEngine.Rendering.VolumeProfile.TryGet<object>(/* … */);
        if (x0 == 0) goto B30;
        UnityEngine.Rendering.VolumeProfile.TryGet<object>(/* … */);
        if (x0 == 0) goto B30;
        UnityEngine.Rendering.VolumeProfile.TryGet<object>(/* … */);
        if (x0 == 0) goto B30;
        UnityEngine.Rendering.VolumeProfile.TryGet<object>(/* … */);
        if (x0 == 0) goto B30;
        TailCall(UnityEngine.Rendering.VolumeProfile.TryGet<object>);

    B30:
        UnresolvedCall();
    }

    public bool get_Enabled()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Behaviour.get_enabled);

    B2:
        UnresolvedCall();
    }

    public void set_Enabled(bool value)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B2:
        UnresolvedCall();
    }

}
