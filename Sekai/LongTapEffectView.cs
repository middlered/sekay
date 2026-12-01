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
        if ((w0 & (1UL << 0)) != 0) goto B32;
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

    B32:
        return;

    B11:
        CallIndirect(x8);
        if (x0 != 0) goto B32;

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
        if (ArmCondition.LT) goto B32;

    B21:
        if (x2 == 0) goto B29;
        if ((w9 & (1UL << 0)) == 0) goto B25;
        // cmp w8, w22
        if (ArmCondition.NE) goto B21;
        goto B32;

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
        if ((w8 & (1UL << 0)) != 0) goto B60;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B60:
        if (x0 == 0) goto B39;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B39;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B32;
        if ((w9 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B55:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B5;
        if (x26 == 0) goto B35;
        if (x0 == 0) goto B63;
        UnityEngine.ParticleSystem.Stop(/* … */);

    B63:
        if (x8 == 0) goto B35;

    B65:
        // cmp x27, x9
        if (ArmCondition.GE) goto B69;
        if (x0 == 0) goto B35;
        UnityEngine.ParticleSystem.Stop(/* … */);
        if (x8 != 0) goto B65;
        goto B35;

    B69:
        if (x26 == 0) goto B36;
        if (x0 == 0) goto B72;
        UnityEngine.ParticleSystem.Stop(/* … */);

    B72:
        if (x8 == 0) goto B36;

    B74:
        // cmp x27, x9
        if (ArmCondition.GE) goto B78;
        if (x0 == 0) goto B36;
        UnityEngine.ParticleSystem.Stop(/* … */);
        if (x8 != 0) goto B74;
        goto B36;

    B78:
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
        if ((w9 & (1UL << 0)) != 0) goto B211;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B211:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B212;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B212:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B213;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B213:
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
        if (x0 == 0) goto B141;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B139;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B140;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B142;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B144;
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
        if (x20 == 0) goto B145;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x28 == 0) goto B143;
        if (x8 == 0) goto B273;

    B236:
        // cmp x23, x9
        if (ArmCondition.GE) goto B75;
        if (x0 == 0) goto B273;
        _ = UnityEngine.ParticleSystem.particleCount;
        if (x8 != 0) goto B236;
        goto B273;

    B75:
        if (x0 == 0) goto B273;
        _ = UnityEngine.ParticleSystem.isPlaying;
        // cmp w20, #0
        if ((w8 & (1UL << 0)) == 0) goto B249;
        if (x28 == 0) goto B151;
        if (x8 == 0) goto B136;

    B244:
        // cmp x23, x9
        if (ArmCondition.GE) goto B84;
        if (x0 == 0) goto B136;
        _ = UnityEngine.ParticleSystem.particleCount;
        if (x8 != 0) goto B244;
        goto B136;

    B84:
        if (x0 == 0) goto B136;
        _ = UnityEngine.ParticleSystem.isPlaying;
        // cmp w20, #0
        if ((w8 & (1UL << 0)) != 0) goto B103;

    B249:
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
        goto B252;

    B93:

    B252:
        CallIndirect(x8);
        // cmp w8, #1
        if (ArmCondition.NE) goto B98;
        if (w9 != 0) goto B221;
        UnresolvedCall();

    B221:
        goto B224;

    B98:
        if (w9 != 0) goto B223;
        UnresolvedCall();

    B223:

    B224:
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
        if (x19 == 0) goto B274;
        if (x0 == 0) goto B257;
        UnityEngine.ParticleSystem.Stop(/* … */);

    B257:
        if (x8 == 0) goto B274;

    B259:
        // cmp x20, x9
        if (ArmCondition.GE) goto B263;
        if (x0 == 0) goto B274;
        UnityEngine.ParticleSystem.Stop(/* … */);
        if (x8 != 0) goto B259;
        goto B274;

    B263:
        if (x19 == 0) goto B135;
        if (x0 == 0) goto B266;
        UnityEngine.ParticleSystem.Stop(/* … */);

    B266:
        if (x8 == 0) goto B135;

    B268:
        // cmp x20, x9
        if (ArmCondition.GE) goto B272;
        if (x0 == 0) goto B135;
        UnityEngine.ParticleSystem.Stop(/* … */);
        if (x8 != 0) goto B268;
        goto B135;

    B272:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B150;
        SoundManager.StopSE(/* … */);
        goto B4;

    B131:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B132:
        return;

    B273:
        UnresolvedCall();
        goto B152;

    B274:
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
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;

    B227:
        // cmp w1, #1
        if (ArmCondition.NE) goto B230;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B132;
        UnresolvedCall();

    B230:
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
        if (x0 == 0) goto B33;
        UnityEngine.ParticleSystem.Stop(/* … */);

    B33:
        if (x8 == 0) goto B28;

    B35:
        // cmp x21, x9
        if (ArmCondition.GE) goto B39;
        if (x0 == 0) goto B28;
        UnityEngine.ParticleSystem.Stop(/* … */);
        if (x8 != 0) goto B35;
        goto B28;

    B39:
        if (x19 == 0) goto B28;
        if (x0 == 0) goto B42;
        UnityEngine.ParticleSystem.Stop(/* … */);

    B42:
        if (x8 == 0) goto B28;

    B44:
        // cmp x21, x9
        if (ArmCondition.GE) goto B47;
        if (x0 == 0) goto B28;
        UnityEngine.ParticleSystem.Stop(/* … */);
        if (x8 != 0) goto B44;

    B28:
        UnresolvedCall();

    B47:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        SoundManager.StopSE(/* … */);

    B27:
        return;
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B108;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B108:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        if (w8 == 0) goto B13;
        if (w8 == 0) goto B14;

    B109:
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
        if (ArmCondition.HS) goto B107;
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
        if (ArmCondition.HS) goto B107;
        UnresolvedCall();
        // cmp x19, #0x70
        if (ArmCondition.NE) goto B3;
        goto B15;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B109;

    B14:
        UnresolvedCall();
        goto B109;

    B15:
        if (x8 == 0) goto B78;
        if (w9 == 0) goto B107;
        if (x8 == 0) goto B78;
        if (x0 == 0) goto B78;
        ParticleSystemController.Play(/* … */);
        if (x8 == 0) goto B78;
        if (w9 == 0) goto B107;
        if (x8 == 0) goto B78;
        if (x0 == 0) goto B78;
        ParticleSystemController.Play(/* … */);
        if (x8 == 0) goto B78;
        if (w9 == 0) goto B107;
        if (x8 == 0) goto B78;
        if (x19 == 0) goto B78;
        if (x0 == 0) goto B115;
        UnityEngine.ParticleSystem.Stop(/* … */);

    B115:
        if (x8 == 0) goto B78;

    B117:
        // cmp x20, x9
        if (ArmCondition.GE) goto B121;
        if (x0 == 0) goto B78;
        UnityEngine.ParticleSystem.Stop(/* … */);
        if (x8 != 0) goto B117;
        goto B78;

    B121:
        if (x8 == 0) goto B78;
        if (w9 == 0) goto B107;
        if (x8 == 0) goto B78;
        if (x19 == 0) goto B78;
        if (x0 == 0) goto B127;
        UnityEngine.ParticleSystem.Stop(/* … */);

    B127:
        if (x8 == 0) goto B78;

    B129:
        // cmp x20, x9
        if (ArmCondition.GE) goto B133;
        if (x0 == 0) goto B78;
        UnityEngine.ParticleSystem.Stop(/* … */);
        if (x8 != 0) goto B129;
        goto B78;

    B133:
        if (x8 == 0) goto B78;
        if (w9 == 0) goto B107;
        if (x8 == 0) goto B78;
        if (x0 == 0) goto B78;
        ParticleSystemController.Play(/* … */);
        if (x8 == 0) goto B78;
        if (w9 == 0) goto B107;
        if (x8 == 0) goto B78;
        if (x0 == 0) goto B78;
        ParticleSystemController.Play(/* … */);
        if (x8 == 0) goto B78;
        if (w9 == 0) goto B107;
        if (x8 == 0) goto B78;
        if (x19 == 0) goto B78;
        if (x0 == 0) goto B144;
        UnityEngine.ParticleSystem.Stop(/* … */);

    B144:
        if (x8 == 0) goto B78;

    B146:
        // cmp x20, x9
        if (ArmCondition.GE) goto B150;
        if (x0 == 0) goto B78;
        UnityEngine.ParticleSystem.Stop(/* … */);
        if (x8 != 0) goto B146;
        goto B78;

    B150:
        if (x8 == 0) goto B78;
        if (w9 == 0) goto B107;
        if (x8 == 0) goto B78;
        if (x19 == 0) goto B78;
        if (x0 == 0) goto B156;
        UnityEngine.ParticleSystem.Stop(/* … */);

    B156:
        if (x8 == 0) goto B78;

    B158:
        // cmp x20, x9
        if (ArmCondition.GE) goto B161;
        if (x0 == 0) goto B78;
        UnityEngine.ParticleSystem.Stop(/* … */);
        if (x8 != 0) goto B158;

    B78:
        UnresolvedCall();

    B161:
        return;

    B107:
        UnresolvedCall();

    B80:
        UnresolvedCall();
        UnresolvedCall();
    }

}
