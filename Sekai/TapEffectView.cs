// Sekai.TapEffectView
namespace Sekai;

class TapEffectView
{
    static TapEffectView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public TapEffectView()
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Clear()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear);

    B4:
        UnresolvedCall();
    }

    private void Connection()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B9;
        if (x10 == 0) goto B9;
        // cmp w9, w11
        if (ArmCondition.HS) goto B14;
        // cmp w10, w11
        if (x20 == 0) goto B9;
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        LiveUtility.CalcLaneTransformX(/* … */);
        if (x21 == 0) goto B9;
        UnityEngine.Transform.set_localPosition(/* … */);
        ParticleSystemController.Play(/* … */);
        return;

    B9:
        UnresolvedCall();

    B14:
        UnresolvedCall();
    }

    private void CreateFrictionEffect(string effectName, NoteType type)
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
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Type.GetTypeFromHandle(/* … */);
        if (x22 == 0) goto B17;
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B19;

    B7:
        if (w8 == 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x23 == 0) goto B17;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B17;
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Component.transform;
        if (x23 == 0) goto B17;
        UnityEngine.Transform.SetParent(/* … */);
        if (w8 == 0) goto B15;
        if (w8 == 0) goto B16;

    B20:
        AssetBundleUtility.LoadGameObject(/* … */);
        EffectPool.Setup(/* … */);
        if (x0 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        return;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B16:
        UnresolvedCall();
        goto B20;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void CreateTapEffect(string effectName, string genName, NoteCategory category, NoteType type, NoteResult result = (NoteResult)7)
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
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Type.GetTypeFromHandle(/* … */);
        if (x25 == 0) goto B25;
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B27;

    B7:
        if (w8 == 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x26 == 0) goto B25;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x25 == 0) goto B25;
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Component.transform;
        if (x26 == 0) goto B25;
        UnityEngine.Transform.SetParent(/* … */);
        if (w8 == 0) goto B23;
        if (w8 == 0) goto B24;

    B28:
        AssetBundleUtility.LoadGameObject(/* … */);
        EffectPool.Setup(/* … */);
        if (x0 == 0) goto B25;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        System.Type.GetTypeFromHandle(/* … */);
        if (x21 == 0) goto B25;
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B27;

    B17:
        if (w8 == 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x22 == 0) goto B25;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B25;
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Component.transform;
        if (x22 == 0) goto B25;
        UnityEngine.Transform.SetParent(/* … */);
        AssetBundleUtility.LoadGameObject(/* … */);
        EffectPool.Setup(/* … */);
        if (x0 == 0) goto B25;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        return;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B28;

    B24:
        UnresolvedCall();
        goto B28;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Dispose()
    {
        TailCall(Unresolved);
    }

    public void Excute(INote note, Func<bool> checkPlayedHaptic)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B66;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        // cmp w8, #2
        if (ArmCondition.LO) goto B54;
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
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        goto B22;

    B21:

    B22:
        CallIndirect(x8);
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        goto B28;

    B27:

    B28:
        CallIndirect(x8);
        if (x9 == 0) goto B32;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B30;

    B32:
        UnresolvedCall();
        goto B34;

    B33:

    B34:
        CallIndirect(x8);
        if (x9 == 0) goto B38;

    B36:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B39;
        if (ArmCondition.NE) goto B36;

    B38:
        UnresolvedCall();
        goto B40;

    B39:

    B40:
        CallIndirect(x8);
        if (x9 == 0) goto B44;

    B42:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B45;
        if (ArmCondition.NE) goto B42;

    B44:
        UnresolvedCall();
        goto B46;

    B45:

    B46:
        CallIndirect(x8);
        UnresolvedCall();
        if (x9 == 0) goto B50;

    B48:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B51;
        if (ArmCondition.NE) goto B48;

    B50:
        UnresolvedCall();
        goto B52;

    B51:

    B52:
        CallIndirect(x8);
        // cmp w8, #0xb
        if (ArmCondition.HI) goto B60;
        TailJumpIndirect(x10);

    B54:
        return;
        // cmp w21, w8
        if (ArmCondition.GT) goto B57;

    B56:
        TapEffectView.TapLane(/* … */);
        // cmp w21, w8
        if (ArmCondition.LE) goto B56;

    B57:
        TapEffectView.TapAura(/* … */);
        TapEffectView.TapGen(/* … */);
        TapEffectView.FlickSlash(/* … */);
        goto B67;
        TapEffectView.Friction(/* … */);
        goto B67;
        TapEffectView.Connection(/* … */);
        goto B67;

    B60:
        // cmp w21, w8
        if (ArmCondition.GT) goto B62;

    B61:
        TapEffectView.TapLane(/* … */);
        // cmp w21, w8
        if (ArmCondition.LE) goto B61;

    B62:
        TapEffectView.TapAura(/* … */);
        TapEffectView.TapGen(/* … */);

    B67:
        if (x8 == 0) goto B69;
        CallIndirect(x9);

    B69:
        if (x20 == 0) goto B66;
        CallIndirect(x8);
        if (w8 != 0) goto B54;
        TapEffectView.PlayHaptic(/* … */);
        return;

    B66:
        UnresolvedCall();
    }

    private void FlickSlash()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B9;
        if (x10 == 0) goto B9;
        // cmp w9, w11
        if (ArmCondition.HS) goto B14;
        // cmp w10, w11
        if (x20 == 0) goto B9;
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        LiveUtility.CalcLaneTransformX(/* … */);
        if (x21 == 0) goto B9;
        // cmp w22, #2
        // cmp w22, #1
        UnityEngine.Transform.set_localPosition(/* … */);
        UnityEngine.Transform.set_localScale(/* … */);
        UnityEngine.Transform.set_localEulerAngles(/* … */);
        ParticleSystemController.Play(/* … */);
        return;

    B9:
        UnresolvedCall();

    B14:
        UnresolvedCall();
    }

    private void Friction()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B9;
        if (x10 == 0) goto B9;
        // cmp w9, w11
        if (ArmCondition.HS) goto B14;
        // cmp w10, w11
        if (x20 == 0) goto B9;
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        LiveUtility.CalcLaneTransformX(/* … */);
        if (x21 == 0) goto B9;
        UnityEngine.Transform.set_localPosition(/* … */);
        ParticleSystemController.Play(/* … */);
        return;

    B9:
        UnresolvedCall();

    B14:
        UnresolvedCall();
    }

    private string GetCollaborationSECategory(TapEffectView.NoteInfo noteInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #0xd
        if (ArmCondition.HS) goto B4;
        if ((w9 & (1UL << 0)) != 0) goto B5;

    B4:
        // cmp w10, #0
        return Result();

    B5:
        return Result();
    }

    private bool IsCollaborationMode(LiveBootDataBase bootData)
    {
        if (x1 == 0) goto B3;
        if (x8 == 0) goto B4;
        // cmp w8, #1
        return Result();

    B3:
        return Result();

    B4:
        UnresolvedCall();
    }

    private ParticleSystemController LoadTapEffect(string name)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (w8 == 0) goto B7;

    B3:
        AssetBundleUtility.LoadGameObject(/* … */);
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.GameObject.AddComponent<object>);

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        goto B3;

    B8:
        UnresolvedCall();
    }

    private void PlayCollaborationSE()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B6:
        // cmp w8, #0xd
        if (ArmCondition.HS) goto B8;
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B8:
        // cmp w20, #0
        if (w8 != 0) goto B12;
        goto B11;

    B10:
        if (w8 != 0) goto B12;

    B11:
        if (w8 == 0) goto B15;

    B12:

    B13:
        TapEffectView.PlaySE(/* … */);

    B14:
        return;

    B15:
        // cmp w8, #4
        if (ArmCondition.HI) goto B14;
        TailJumpIndirect(x10);
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        goto B13;
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        goto B13;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        goto B13;

    B26:
        UnresolvedCall();
    }

    private void PlayHaptic()
    {
        if (w8 == 0) goto B2;
        // cmp w8, #4
        if (ArmCondition.NE) goto B3;

    B2:
        return;

    B3:
        // cmp w8, #8
        if (ArmCondition.HI) goto B2;
        // tst w8, w9
        if (ArmCondition.NE) goto B8;
        // tst w8, w9
        if (ArmCondition.EQ) goto B11;
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        goto B10;

    B8:
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        TailCall(CP.NativePlugin.Haptic.Selection);

    B10:
        TailCall(CP.NativePlugin.Haptic.Light);

    B11:
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;

    B12:
        TailCall(CP.NativePlugin.Haptic.Medium);

    B13:
        TailCall(CP.NativePlugin.Haptic.Heavy);
    }

    private void PlayLaneEffect()
    {
        // cmp w20, w8
        if (ArmCondition.GT) goto B3;

    B2:
        TapEffectView.TapLane(/* … */);
        // cmp w20, w8
        if (ArmCondition.LE) goto B2;

    B3:
        return;
    }

    private void PlaySE(string seName, string category, int myNoteId, INote pairNote)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B9;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x24 != 0) goto B12;
        goto B43;

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B43;
        TailCall(Sekai.SoundManager.PlayIngameSEOneShot);

    B11:
        CallIndirect(x8);
        if (x24 == 0) goto B43;

    B12:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        CallIndirect(x8);
        if (x24 != 0) goto B31;
        goto B43;

    B19:
        if (x24 == 0) goto B43;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B27;
        if (x0 == 0) goto B43;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B25;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B43;
        SoundManager.PlayIngameSEOneShot(/* … */);

    B25:
        if (x0 == 0) goto B43;
        goto B40;

    B27:
        if (x0 == 0) goto B43;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B43;
        SoundManager.PlayIngameSEOneShot(/* … */);
        goto B41;

    B30:
        CallIndirect(x8);
        if (x24 == 0) goto B43;

    B31:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B34;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B43;
        SoundManager.PlayIngameSEOneShot(/* … */);

    B34:
        if (x9 == 0) goto B38;

    B36:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B42;
        if (ArmCondition.NE) goto B36;

    B38:
        UnresolvedCall();
        CallIndirect(x8);
        if (x19 == 0) goto B43;

    B39:

    B40:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B41:
        return;

    B42:
        CallIndirect(x8);
        if (x19 != 0) goto B39;

    B43:
        UnresolvedCall();
    }

    private void PlaySe()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B8;
        if (w8 != 0) goto B6;
        if (w8 == 0) goto B9;

    B6:

    B7:
        TapEffectView.PlaySE(/* … */);

    B8:
        return;

    B9:
        // cmp w8, #4
        if (ArmCondition.HI) goto B8;
        TailJumpIndirect(x10);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        goto B20;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        goto B21;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:

    B20:

    B21:
        goto B7;

    B22:
        UnresolvedCall();
    }

    private void PlayUnpickedEffect(int lane)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        // cmp w9, w19
        if (ArmCondition.LS) goto B13;
        if (x20 == 0) goto B12;
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        LiveUtility.CalcLaneTransformX(/* … */);
        if (x21 == 0) goto B12;
        UnityEngine.Transform.set_localPosition(/* … */);
        ParticleSystemController.Play(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x19 == 0) goto B12;
        TailCall(Sekai.SoundManager.PlayIngameSEOneShot);

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
    }

    public void Setup(BaseLiveController liveBaseController)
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

    B2:
        if (x20 == 0) goto B71;
        if (x8 == 0) goto B71;
        if (w8 != 0) goto B74;
        UnresolvedCall();

    B74:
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
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B7:
        if (w8 != 0) goto B75;
        UnresolvedCall();

    B75:
        TapEffectView.LoadTapEffect(/* … */);
        if (x26 == 0) goto B71;
        if (x0 == 0) goto B76;
        UnresolvedCall();
        if (x0 == 0) goto B73;

    B76:
        // cmp x23, x8
        if (ArmCondition.HS) goto B72;
        UnresolvedCall();
        TapEffectView.LoadTapEffect(/* … */);
        if (x26 == 0) goto B71;
        if (x0 == 0) goto B78;
        UnresolvedCall();
        if (x0 == 0) goto B73;

    B78:
        // cmp x23, x8
        if (ArmCondition.HS) goto B72;
        UnresolvedCall();
        TapEffectView.LoadTapEffect(/* … */);
        if (x26 == 0) goto B71;
        if (x0 == 0) goto B80;
        UnresolvedCall();
        if (x0 == 0) goto B73;

    B80:
        // cmp x23, x8
        if (ArmCondition.HS) goto B72;
        UnresolvedCall();
        TapEffectView.LoadTapEffect(/* … */);
        if (x26 == 0) goto B71;
        if (x0 == 0) goto B82;
        UnresolvedCall();
        if (x0 == 0) goto B73;

    B82:
        // cmp x23, x8
        if (ArmCondition.HS) goto B72;
        UnresolvedCall();
        TapEffectView.LoadTapEffect(/* … */);
        if (x26 == 0) goto B71;
        if (x0 == 0) goto B84;
        UnresolvedCall();
        if (x0 == 0) goto B73;

    B84:
        // cmp x23, x8
        if (ArmCondition.HS) goto B72;
        UnresolvedCall();
        // cmp x28, #0x80
        if (ArmCondition.NE) goto B7;
        if (w8 != 0) goto B86;
        UnresolvedCall();

    B86:
        TapEffectView.CreateTapEffect(/* … */);
        TapEffectView.CreateTapEffect(/* … */);
        TapEffectView.CreateTapEffect(/* … */);
        TapEffectView.CreateTapEffect(/* … */);
        TapEffectView.CreateFrictionEffect(/* … */);
        TapEffectView.CreateFrictionEffect(/* … */);
        TapEffectView.CreateTapEffect(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B87;
        UnresolvedCall();

    B87:
        System.Type.GetTypeFromHandle(/* … */);
        if (x21 == 0) goto B71;
        if (x0 == 0) goto B37;
        UnresolvedCall();
        if (x0 == 0) goto B73;

    B37:
        if (w8 == 0) goto B72;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x22 == 0) goto B71;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B71;
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Component.transform;
        if (x22 == 0) goto B71;
        UnityEngine.Transform.SetParent(/* … */);
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        if (w8 != 0) goto B112;
        UnresolvedCall();

    B112:
        AssetBundleUtility.LoadGameObject(/* … */);
        EffectPool.Setup(/* … */);
        if (x0 == 0) goto B71;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        TapEffectView.CreateTapEffect(/* … */);
        UnresolvedCall();
        System.Type.GetTypeFromHandle(/* … */);
        if (x21 == 0) goto B71;
        if (x0 == 0) goto B64;
        UnresolvedCall();
        if (x0 == 0) goto B73;

    B64:
        if (w8 == 0) goto B72;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x22 == 0) goto B71;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B71;
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Component.transform;
        if (x22 == 0) goto B71;
        UnityEngine.Transform.SetParent(/* … */);
        AssetBundleUtility.LoadGameObject(/* … */);
        EffectPool.Setup(/* … */);
        if (x0 == 0) goto B71;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        TapEffectView.CreateTapEffect(/* … */);
        TapEffectView.CreateTapEffect(/* … */);
        UnresolvedCall();
        System.Type.GetTypeFromHandle(/* … */);
        if (x21 == 0) goto B71;
        if (x0 == 0) goto B95;
        UnresolvedCall();
        if (x0 == 0) goto B73;

    B95:
        if (w8 == 0) goto B72;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x22 == 0) goto B71;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B71;
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Component.transform;
        if (x22 == 0) goto B71;
        UnityEngine.Transform.SetParent(/* … */);
        AssetBundleUtility.LoadGameObject(/* … */);
        EffectPool.Setup(/* … */);
        UnresolvedCall();
        System.Type.GetTypeFromHandle(/* … */);
        if (x22 == 0) goto B71;
        if (x0 == 0) goto B102;
        UnresolvedCall();
        if (x0 == 0) goto B73;

    B102:
        if (w8 == 0) goto B72;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x23 == 0) goto B71;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B71;
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Component.transform;
        if (x23 == 0) goto B71;
        UnityEngine.Transform.SetParent(/* … */);
        AssetBundleUtility.LoadGameObject(/* … */);
        EffectPool.Setup(/* … */);
        if (x0 == 0) goto B71;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B71;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x8 == 0) goto B110;
        if (x8 == 0) goto B71;
        // cmp w8, #1
        goto B111;

    B110:

    B111:
        TapEffectView.SetupSEDict(/* … */);
        TapEffectView.SetupPlaySE(/* … */);
        return;

    B71:
        UnresolvedCall();

    B72:
        UnresolvedCall();

    B73:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupPlaySE(bool isCollaborationMode)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        // cmp w20, #0
        CallConstructor<System.Action>(/* … */);
        if (x19 == 0) goto B4;
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    private void SetupSEDict(bool isCollaborationMode)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B23;

    B22:
        if (x21 != 0) goto B6;
        goto B20;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B23:
        UnresolvedCall();
        if (x21 == 0) goto B20;

    B6:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if ((w20 & (1UL << 0)) == 0) goto B31;
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        goto B34;

    B31:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:

    B34:
        if (x21 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        if (x20 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        return;

    B20:
        UnresolvedCall();
    }

    private void TapAura()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B14;

    B6:
        // cmp w20, w8
        if (ArmCondition.GT) goto B14;

    B16:
        if (x8 == 0) goto B15;
        if (x10 == 0) goto B15;
        // cmp w9, w11
        if (ArmCondition.HS) goto B20;
        // cmp w10, w11
        if (x21 == 0) goto B15;
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        LiveUtility.CalcLaneTransformX(/* … */);
        if (x22 == 0) goto B15;
        UnityEngine.Transform.set_localPosition(/* … */);
        ParticleSystemController.Play(/* … */);
        // cmp w20, w8
        if (ArmCondition.LE) goto B16;

    B14:
        return;

    B15:
        UnresolvedCall();

    B20:
        UnresolvedCall();
    }

    private void TapGen()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B12;

    B14:
        if (x8 == 0) goto B13;
        if (x10 == 0) goto B13;
        // cmp w9, w11
        if (ArmCondition.HS) goto B18;
        // cmp w10, w11
        if (x20 == 0) goto B13;
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        LiveUtility.CalcLaneTransformX(/* … */);
        if (x21 == 0) goto B13;
        UnityEngine.Transform.set_localPosition(/* … */);
        ParticleSystemController.Play(/* … */);

    B12:
        return;

    B13:
        UnresolvedCall();

    B18:
        UnresolvedCall();
    }

    private void TapLane(int lane)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #8
        // ccmp w8, #3, #4, ne
        if (ArmCondition.NE) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        if (x8 != 0) goto B12;
        goto B18;

    B6:
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        if (x8 != 0) goto B12;
        goto B18;

    B9:
        if (x8 != 0) goto B12;
        goto B18;

    B11:
        if (x8 == 0) goto B18;

    B12:
        // cmp w9, w19
        if (ArmCondition.LS) goto B19;
        if (x20 == 0) goto B18;
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        LiveUtility.CalcLaneTransformX(/* … */);
        if (x21 == 0) goto B18;
        UnityEngine.Transform.set_localPosition(/* … */);
        TailCall(Sekai.ParticleSystemController.Play);

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
    }

    public void Unpicked(int lane, ref LiveTouch touch)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        TapEffectView.PlayUnpickedEffect(/* … */);
        _ = UnityEngine.Time.frameCount;
        if (x8 == 0) goto B15;
        // cmp w9, w10
        if (ArmCondition.GE) goto B5;
        // cmp w9, w10
        if (ArmCondition.HS) goto B16;

    B5:
        return;

    B6:
        _ = UnityEngine.Time.frameCount;
        // cmp w22, w8
        if (ArmCondition.LT) goto B5;
        if (x8 == 0) goto B15;
        // cmp w9, w10
        if (ArmCondition.GE) goto B14;
        // cmp w9, w10
        if (ArmCondition.HS) goto B16;
        // cmp w8, w19
        if (ArmCondition.EQ) goto B14;
        TapEffectView.PlayUnpickedEffect(/* … */);
        if (x8 == 0) goto B15;
        // cmp w9, w10
        if (ArmCondition.HS) goto B16;

    B14:
        _ = UnityEngine.Time.frameCount;
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
    }

}
