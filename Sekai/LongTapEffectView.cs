// Sekai.LongTapEffectView
namespace Sekai;

class LongTapEffectView
{
    public LongTapEffectView()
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

    public void Add(INote note)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        if (x19 == 0) goto B29;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B12;

    B10:
        return;

    B11:
        CallIndirect(x8);
        if (x0 != 0) goto B10;

    B12:
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B18;

    B17:

    B18:
        CallIndirect(x8);
        // cmp w0, #0
        if (x21 == 0) goto B29;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B21:
        if (x2 == 0) goto B29;
        if (w10 == 0) goto B25;
        // cmp w8, w22
        if (ArmCondition.NE) goto B21;
        goto B10;

    B25:
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w22, w8
        if (ArmCondition.HS) goto B30;
        if (x8 == 0) goto B29;
        return;

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
    }

    public void Clear()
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
        if (x0 == 0) goto B39;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B39;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B32;
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B5;
        if (x26 == 0) goto B35;
        if (x0 == 0) goto B15;
        UnityEngine.ParticleSystem.Stop(/* … */);

    B15:
        if (x8 == 0) goto B35;

    B17:
        // cmp x27, x9
        if (ArmCondition.GE) goto B21;
        if (x0 == 0) goto B35;
        UnityEngine.ParticleSystem.Stop(/* … */);
        if (x8 != 0) goto B17;
        goto B35;

    B21:
        if (x26 == 0) goto B36;
        if (x0 == 0) goto B24;
        UnityEngine.ParticleSystem.Stop(/* … */);

    B24:
        if (x8 == 0) goto B36;

    B26:
        // cmp x27, x9
        if (ArmCondition.GE) goto B30;
        if (x0 == 0) goto B36;
        UnityEngine.ParticleSystem.Stop(/* … */);
        if (x8 != 0) goto B26;
        goto B36;

    B30:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B37;
        SoundManager.StopSE(/* … */);
        goto B5;

    B32:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B33:
        if (x0 == 0) goto B39;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        return;

    B35:
        UnresolvedCall();
        goto B38;

    B36:
        UnresolvedCall();
        goto B38;

    B37:
        UnresolvedCall();

    B38:

    B39:
        UnresolvedCall();
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;

    B49:
        // cmp w1, #1
        if (ArmCondition.NE) goto B52;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B33;
        UnresolvedCall();

    B52:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Excute(float time)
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
        if (x0 == 0) goto B153;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B131;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B13:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B18:
        if ((w9 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B137;
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B27;

    B26:

    B27:
        CallIndirect(x8);
        // cmp w0, #2
        if (ArmCondition.EQ) goto B35;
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
        // cmp w0, #3
        if (ArmCondition.NE) goto B103;

    B35:
        if (x9 == 0) goto B39;

    B37:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B40;
        if (ArmCondition.NE) goto B37;

    B39:
        UnresolvedCall();
        goto B41;

    B40:

    B41:
        CallIndirect(x8);
        if (x9 == 0) goto B45;

    B43:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B46;
        if (ArmCondition.NE) goto B43;

    B45:
        UnresolvedCall();
        goto B47;

    B46:

    B47:
        CallIndirect(x8);
        if (w8 != 0) goto B49;
        UnresolvedCall();

    B49:
        LiveUtility.CalcLaneTransformX(/* … */);
        if (x27 == 0) goto B138;
        if (x0 == 0) goto B139;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B140;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B141;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B142;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B143;
        _ = UnityEngine.Component.transform;
        if (x9 == 0) goto B59;

    B57:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B60;
        if (ArmCondition.NE) goto B57;

    B59:
        UnresolvedCall();
        goto B61;

    B60:

    B61:
        CallIndirect(x8);
        if (x9 == 0) goto B65;

    B63:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B66;
        if (ArmCondition.NE) goto B63;

    B65:
        UnresolvedCall();
        goto B67;

    B66:

    B67:
        CallIndirect(x8);
        if (x20 == 0) goto B144;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x28 == 0) goto B145;
        if (x8 == 0) goto B133;

    B71:
        // cmp x23, x9
        if (ArmCondition.GE) goto B75;
        if (x0 == 0) goto B133;
        _ = UnityEngine.ParticleSystem.particleCount;
        if (x8 != 0) goto B71;
        goto B133;

    B75:
        if (x0 == 0) goto B133;
        _ = UnityEngine.ParticleSystem.isPlaying;
        // cmp w20, #0
        if ((w8 & (1UL << 0)) == 0) goto B86;
        if (x28 == 0) goto B151;
        if (x8 == 0) goto B136;

    B80:
        // cmp x23, x9
        if (ArmCondition.GE) goto B84;
        if (x0 == 0) goto B136;
        _ = UnityEngine.ParticleSystem.particleCount;
        if (x8 != 0) goto B80;
        goto B136;

    B84:
        if (x0 == 0) goto B136;
        _ = UnityEngine.ParticleSystem.isPlaying;
        // cmp w20, #0
        if ((w8 & (1UL << 0)) != 0) goto B103;

    B86:
        if (x0 == 0) goto B146;
        ParticleSystemController.Play(/* … */);
        if (x0 == 0) goto B148;
        ParticleSystemController.Play(/* … */);
        if (x9 == 0) goto B92;

    B90:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B93;
        if (ArmCondition.NE) goto B90;

    B92:
        UnresolvedCall();
        goto B94;

    B93:

    B94:
        CallIndirect(x8);
        // cmp w8, #1
        if (ArmCondition.NE) goto B98;
        if (w9 != 0) goto B97;
        UnresolvedCall();

    B97:
        goto B101;

    B98:
        if (w9 != 0) goto B100;
        UnresolvedCall();

    B100:

    B101:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B147;
        SoundManager.PlayIngameSE(/* … */);

    B103:
        if (x9 == 0) goto B107;

    B105:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B108;
        if (ArmCondition.NE) goto B105;

    B107:
        UnresolvedCall();
        goto B109;

    B108:

    B109:
        CallIndirect(x8);
        // cmp w0, #4
        if (ArmCondition.NE) goto B4;
        if (x27 == 0) goto B149;
        if (x19 == 0) goto B134;
        if (x0 == 0) goto B114;
        UnityEngine.ParticleSystem.Stop(/* … */);

    B114:
        if (x8 == 0) goto B134;

    B116:
        // cmp x20, x9
        if (ArmCondition.GE) goto B120;
        if (x0 == 0) goto B134;
        UnityEngine.ParticleSystem.Stop(/* … */);
        if (x8 != 0) goto B116;
        goto B134;

    B120:
        if (x19 == 0) goto B135;
        if (x0 == 0) goto B123;
        UnityEngine.ParticleSystem.Stop(/* … */);

    B123:
        if (x8 == 0) goto B135;

    B125:
        // cmp x20, x9
        if (ArmCondition.GE) goto B129;
        if (x0 == 0) goto B135;
        UnityEngine.ParticleSystem.Stop(/* … */);
        if (x8 != 0) goto B125;
        goto B135;

    B129:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B150;
        SoundManager.StopSE(/* … */);
        goto B4;

    B131:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B132:
        return;

    B133:
        UnresolvedCall();
        goto B152;

    B134:
        UnresolvedCall();
        goto B152;

    B135:
        UnresolvedCall();
        goto B152;

    B136:
        UnresolvedCall();
        goto B152;

    B137:
        UnresolvedCall();
        goto B152;

    B138:
        UnresolvedCall();
        goto B152;

    B139:
        UnresolvedCall();
        goto B152;

    B140:
        UnresolvedCall();
        goto B152;

    B141:
        UnresolvedCall();
        goto B152;

    B142:
        UnresolvedCall();
        goto B152;

    B143:
        UnresolvedCall();
        goto B152;

    B144:
        UnresolvedCall();
        goto B152;

    B145:
        UnresolvedCall();
        goto B152;

    B146:
        UnresolvedCall();
        goto B152;

    B147:
        UnresolvedCall();
        goto B152;

    B148:
        UnresolvedCall();
        goto B152;

    B149:
        UnresolvedCall();
        goto B152;

    B150:
        UnresolvedCall();
        goto B152;

    B151:
        UnresolvedCall();

    B152:

    B153:
        UnresolvedCall();
        goto B205;
        goto B205;
        goto B205;
        goto B205;
        goto B205;
        goto B205;
        goto B205;
        goto B205;
        goto B205;
        goto B205;
        goto B205;
        goto B205;
        goto B205;
        goto B205;
        goto B205;
        goto B205;
        goto B205;
        goto B205;
        goto B205;
        goto B205;
        goto B205;
        goto B205;
        goto B205;
        goto B205;
        goto B205;
        goto B205;
        goto B205;
        goto B205;
        goto B205;
        goto B205;
        goto B205;
        goto B205;
        goto B205;
        goto B205;
        goto B205;
        goto B205;
        goto B205;
        goto B205;
        goto B205;
        goto B205;
        goto B205;
        goto B205;
        goto B205;
        goto B205;
        goto B205;
        goto B205;
        goto B205;
        goto B205;
        goto B205;
        goto B205;
        goto B205;
        goto B205;

    B205:
        // cmp w1, #1
        if (ArmCondition.NE) goto B208;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B132;
        UnresolvedCall();

    B208:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Remove(INote note)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B27;
        if (x0 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        if (x20 == 0) goto B27;
        if (x19 == 0) goto B28;
        if (x0 == 0) goto B10;
        UnityEngine.ParticleSystem.Stop(/* … */);

    B10:
        if (x8 == 0) goto B28;

    B12:
        // cmp x21, x9
        if (ArmCondition.GE) goto B16;
        if (x0 == 0) goto B28;
        UnityEngine.ParticleSystem.Stop(/* … */);
        if (x8 != 0) goto B12;
        goto B28;

    B16:
        if (x19 == 0) goto B28;
        if (x0 == 0) goto B19;
        UnityEngine.ParticleSystem.Stop(/* … */);

    B19:
        if (x8 == 0) goto B28;

    B21:
        // cmp x21, x9
        if (ArmCondition.GE) goto B25;
        if (x0 == 0) goto B28;
        UnityEngine.ParticleSystem.Stop(/* … */);
        if (x8 != 0) goto B21;
        goto B28;

    B25:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        SoundManager.StopSE(/* … */);

    B27:
        return;

    B28:
        UnresolvedCall();
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        if (w8 == 0) goto B13;
        if (w8 == 0) goto B14;

    B5:
        _ = UnityEngine.Component.transform;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        LongTapEffectView.EffectPair.LoadTapEffect(/* … */);
        UnresolvedCall();
        LongTapEffectView.EffectPair.LoadTapEffect(/* … */);
        UnresolvedCall();
        if (x27 == 0) goto B78;
        UnresolvedCall();
        if (x0 == 0) goto B80;
        // cmp x20, x8
        if (ArmCondition.HS) goto B81;
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        LongTapEffectView.EffectPair.LoadTapEffect(/* … */);
        UnresolvedCall();
        LongTapEffectView.EffectPair.LoadTapEffect(/* … */);
        UnresolvedCall();
        if (x27 == 0) goto B78;
        UnresolvedCall();
        if (x0 == 0) goto B80;
        // cmp x20, x8
        if (ArmCondition.HS) goto B81;
        UnresolvedCall();
        // cmp x19, #0x70
        if (ArmCondition.NE) goto B3;
        goto B15;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B14:
        UnresolvedCall();
        goto B5;

    B15:
        if (x8 == 0) goto B78;
        if (w9 == 0) goto B81;
        if (x8 == 0) goto B78;
        if (x0 == 0) goto B78;
        ParticleSystemController.Play(/* … */);
        if (x8 == 0) goto B78;
        if (w9 == 0) goto B81;
        if (x8 == 0) goto B78;
        if (x0 == 0) goto B78;
        ParticleSystemController.Play(/* … */);
        if (x8 == 0) goto B78;
        if (w9 == 0) goto B81;
        if (x8 == 0) goto B78;
        if (x19 == 0) goto B78;
        if (x0 == 0) goto B29;
        UnityEngine.ParticleSystem.Stop(/* … */);

    B29:
        if (x8 == 0) goto B78;

    B31:
        // cmp x20, x9
        if (ArmCondition.GE) goto B35;
        if (x0 == 0) goto B78;
        UnityEngine.ParticleSystem.Stop(/* … */);
        if (x8 != 0) goto B31;
        goto B78;

    B35:
        if (x8 == 0) goto B78;
        if (w9 == 0) goto B81;
        if (x8 == 0) goto B78;
        if (x19 == 0) goto B78;
        if (x0 == 0) goto B41;
        UnityEngine.ParticleSystem.Stop(/* … */);

    B41:
        if (x8 == 0) goto B78;

    B43:
        // cmp x20, x9
        if (ArmCondition.GE) goto B47;
        if (x0 == 0) goto B78;
        UnityEngine.ParticleSystem.Stop(/* … */);
        if (x8 != 0) goto B43;
        goto B78;

    B47:
        if (x8 == 0) goto B78;
        if (w9 == 0) goto B81;
        if (x8 == 0) goto B78;
        if (x0 == 0) goto B78;
        ParticleSystemController.Play(/* … */);
        if (x8 == 0) goto B78;
        if (w9 == 0) goto B81;
        if (x8 == 0) goto B78;
        if (x0 == 0) goto B78;
        ParticleSystemController.Play(/* … */);
        if (x8 == 0) goto B78;
        if (w9 == 0) goto B81;
        if (x8 == 0) goto B78;
        if (x19 == 0) goto B78;
        if (x0 == 0) goto B61;
        UnityEngine.ParticleSystem.Stop(/* … */);

    B61:
        if (x8 == 0) goto B78;

    B63:
        // cmp x20, x9
        if (ArmCondition.GE) goto B67;
        if (x0 == 0) goto B78;
        UnityEngine.ParticleSystem.Stop(/* … */);
        if (x8 != 0) goto B63;
        goto B78;

    B67:
        if (x8 == 0) goto B78;
        if (w9 == 0) goto B81;
        if (x8 == 0) goto B78;
        if (x19 == 0) goto B78;
        if (x0 == 0) goto B73;
        UnityEngine.ParticleSystem.Stop(/* … */);

    B73:
        if (x8 == 0) goto B78;

    B75:
        // cmp x20, x9
        if (ArmCondition.GE) goto B79;
        if (x0 == 0) goto B78;
        UnityEngine.ParticleSystem.Stop(/* … */);
        if (x8 != 0) goto B75;

    B78:
        UnresolvedCall();

    B79:
        return;

    B80:
        UnresolvedCall();
        UnresolvedCall();

    B81:
        UnresolvedCall();
    }

}
