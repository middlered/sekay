// Sekai.CustomProfile.ProfileClearContentView
namespace Sekai.CustomProfile;

class ProfileClearContentView
{
    public ProfileClearContentView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.CustomProfile.ProfileContentViewBase..ctor);
    }

    public override void Release()
    {
        return;
    }

    public void SetEnableButton(bool enable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B28:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B21;
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        if (x0 == 0) goto B22;
        UI.UIPartsTabGroup.Refresh(/* … */);
        if (w8 == 0) goto B17;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;
        goto B20;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;

    B18:
        if (x0 == 0) goto B22;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);

    B20:
        return;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        goto B24;
        goto B24;

    B24:
        // cmp w1, #1
        if (ArmCondition.NE) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B13;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetViewType(int index)
    {
        if (x8 == 0) goto B31;
        // cmp w9, w1
        if (ArmCondition.LS) goto B32;
        if (x8 == 0) goto B31;
        if (w9 == 0) goto B32;
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B31;
        CallIndirect(x9);
        if (x8 == 0) goto B31;
        // cmp w9, w20
        if (ArmCondition.LS) goto B32;
        if (x8 == 0) goto B31;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B32;
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B31;
        CallIndirect(x9);
        if (x8 == 0) goto B31;
        // cmp w9, w20
        if (ArmCondition.LS) goto B32;
        if (x8 == 0) goto B31;
        // cmp w9, #2
        if (ArmCondition.LS) goto B32;
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B31;
        CallIndirect(x9);
        if (x8 == 0) goto B31;
        // cmp w9, w20
        if (ArmCondition.LS) goto B32;
        if (x8 == 0) goto B31;
        // tst w9, #0xfffffffc
        if (ArmCondition.EQ) goto B32;
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B31;
        CallIndirect(x9);
        if (x8 == 0) goto B31;
        // cmp w9, w20
        if (ArmCondition.LS) goto B32;
        if (x8 == 0) goto B31;
        // cmp w9, #4
        if (ArmCondition.LS) goto B32;
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B31;
        CallIndirect(x9);
        if (x8 == 0) goto B31;
        // cmp w9, w20
        if (ArmCondition.LS) goto B32;
        if (x8 == 0) goto B31;
        // cmp w9, #5
        if (ArmCondition.LS) goto B32;
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B31;
        TailJumpIndirect(x3);

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
    }

    public override void Setup(GetAnotherProfileResponse source)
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
        if (x20 == 0) goto B206;
        UnresolvedCall();
        if (x20 == 0) goto B7;
        if (w8 == 0) goto B8;
        if (x23 != 0) goto B12;
        goto B9;

    B7:
        goto B208;

    B8:
        UnresolvedCall();
        if (x23 != 0) goto B12;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B12:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B206;

    B208:
        if (x22 == 0) goto B206;
        if (x8 == 0) goto B205;
        if (x20 == 0) goto B215;
        if (w8 == 0) goto B220;
        if (x1 == 0) goto B221;

    B213:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B224;
        goto B206;

    B215:
        // tst x8, #0xfffffffe
        if (ArmCondition.EQ) goto B205;
        // cmp w8, #2
        if (ArmCondition.LS) goto B205;
        // tst x8, #0xfffffffc
        if (ArmCondition.EQ) goto B205;
        // cmp w8, #4
        if (ArmCondition.LS) goto B205;
        goto B261;

    B220:
        UnresolvedCall();
        if (x1 != 0) goto B213;

    B221:
        if (w9 != 0) goto B223;
        UnresolvedCall();

    B223:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B206;

    B224:
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B205;
        if (w8 == 0) goto B229;
        if (x1 == 0) goto B230;

    B227:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B233;
        goto B206;

    B229:
        UnresolvedCall();
        if (x1 != 0) goto B227;

    B230:
        if (w9 != 0) goto B232;
        UnresolvedCall();

    B232:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B206;

    B233:
        // cmp w9, #2
        if (ArmCondition.LS) goto B205;
        if (w8 == 0) goto B238;
        if (x1 == 0) goto B239;

    B236:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B242;
        goto B206;

    B238:
        UnresolvedCall();
        if (x1 != 0) goto B236;

    B239:
        if (w9 != 0) goto B241;
        UnresolvedCall();

    B241:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B206;

    B242:
        // tst w9, #0xfffffffc
        if (ArmCondition.EQ) goto B205;
        if (w8 == 0) goto B246;
        if (x23 != 0) goto B250;
        goto B247;

    B246:
        UnresolvedCall();
        if (x23 != 0) goto B250;

    B247:
        if (w9 != 0) goto B249;
        UnresolvedCall();

    B249:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B250:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B206;
        // cmp w9, #5
        if (ArmCondition.LO) goto B205;
        if (w8 == 0) goto B255;
        if (x23 != 0) goto B259;
        goto B256;

    B255:
        UnresolvedCall();
        if (x23 != 0) goto B259;

    B256:
        if (w9 != 0) goto B258;
        UnresolvedCall();

    B258:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B259:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B206;

    B261:
        // cmp w8, #5
        if (ArmCondition.LS) goto B205;
        if (x21 == 0) goto B206;
        if (w8 == 0) goto B205;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B268;
        if (w8 == 0) goto B269;
        if (x1 == 0) goto B270;

    B266:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B13;
        goto B206;

    B268:
        goto B14;

    B269:
        UnresolvedCall();
        if (x1 != 0) goto B266;

    B270:
        if (w9 != 0) goto B272;
        UnresolvedCall();

    B272:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B206;

    B13:

    B14:
        if (x22 == 0) goto B206;
        if (x8 == 0) goto B205;
        if (x20 == 0) goto B20;
        if (w8 == 0) goto B25;
        if (x23 != 0) goto B29;
        goto B26;

    B20:
        // tst x8, #0xfffffffe
        if (ArmCondition.EQ) goto B205;
        // cmp w8, #2
        if (ArmCondition.LS) goto B205;
        // tst x8, #0xfffffffc
        if (ArmCondition.EQ) goto B205;
        // cmp w8, #4
        if (ArmCondition.LS) goto B205;
        goto B67;

    B25:
        UnresolvedCall();
        if (x23 != 0) goto B29;

    B26:
        if (w9 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B29:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B206;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B205;
        if (w8 == 0) goto B34;
        if (x23 != 0) goto B38;
        goto B35;

    B34:
        UnresolvedCall();
        if (x23 != 0) goto B38;

    B35:
        if (w9 != 0) goto B37;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B38:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B206;
        // cmp w9, #2
        if (ArmCondition.LS) goto B205;
        if (w8 == 0) goto B43;
        if (x23 != 0) goto B47;
        goto B44;

    B43:
        UnresolvedCall();
        if (x23 != 0) goto B47;

    B44:
        if (w9 != 0) goto B46;
        UnresolvedCall();

    B46:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B47:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B206;
        // tst w9, #0xfffffffc
        if (ArmCondition.EQ) goto B205;
        if (w8 == 0) goto B275;
        if (x1 == 0) goto B53;

    B274:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B57;
        goto B206;

    B275:
        UnresolvedCall();
        if (x1 != 0) goto B274;

    B53:
        if (w9 != 0) goto B276;
        UnresolvedCall();

    B276:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B206;

    B57:
        // cmp w9, #5
        if (ArmCondition.LO) goto B205;
        if (w8 == 0) goto B279;
        if (x1 == 0) goto B62;

    B278:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B66;
        goto B206;

    B279:
        UnresolvedCall();
        if (x1 != 0) goto B278;

    B62:
        if (w9 != 0) goto B280;
        UnresolvedCall();

    B280:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B206;

    B66:

    B67:
        // cmp w8, #5
        if (ArmCondition.LS) goto B205;
        if (x21 == 0) goto B206;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B205;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B74;
        if (w8 == 0) goto B75;
        if (x23 != 0) goto B79;
        goto B76;

    B74:
        goto B81;

    B75:
        UnresolvedCall();
        if (x23 != 0) goto B79;

    B76:
        if (w9 != 0) goto B78;
        UnresolvedCall();

    B78:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B79:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B206;

    B81:
        if (x22 == 0) goto B206;
        if (x8 == 0) goto B205;
        if (x20 == 0) goto B87;
        if (w8 == 0) goto B283;
        if (x1 == 0) goto B93;

    B282:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B97;
        goto B206;

    B87:
        // tst x8, #0xfffffffe
        if (ArmCondition.EQ) goto B205;
        // cmp w8, #2
        if (ArmCondition.LS) goto B205;
        // tst x8, #0xfffffffc
        if (ArmCondition.EQ) goto B205;
        // cmp w8, #4
        if (ArmCondition.LS) goto B205;
        goto B201;

    B283:
        UnresolvedCall();
        if (x1 != 0) goto B282;

    B93:
        if (w9 != 0) goto B284;
        UnresolvedCall();

    B284:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B206;

    B97:
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B205;
        if (w8 == 0) goto B101;
        if (x23 != 0) goto B105;
        goto B102;

    B101:
        UnresolvedCall();
        if (x23 != 0) goto B105;

    B102:
        if (w9 != 0) goto B104;
        UnresolvedCall();

    B104:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B105:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B206;
        // cmp w9, #2
        if (ArmCondition.LS) goto B205;
        if (w8 == 0) goto B110;
        if (x23 != 0) goto B114;
        goto B111;

    B110:
        UnresolvedCall();
        if (x23 != 0) goto B114;

    B111:
        if (w9 != 0) goto B113;
        UnresolvedCall();

    B113:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B114:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B206;
        // tst w9, #0xfffffffc
        if (ArmCondition.EQ) goto B205;
        if (w8 == 0) goto B287;
        if (x1 == 0) goto B120;

    B286:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B191;
        goto B206;

    B287:
        UnresolvedCall();
        if (x1 != 0) goto B286;

    B120:
        if (w9 != 0) goto B288;
        UnresolvedCall();

    B288:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B206;

    B191:
        // cmp w9, #5
        if (ArmCondition.LO) goto B205;
        if (w8 == 0) goto B195;
        if (x23 != 0) goto B199;
        goto B196;

    B195:
        UnresolvedCall();
        if (x23 != 0) goto B199;

    B196:
        if (w9 != 0) goto B198;
        UnresolvedCall();

    B198:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B199:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B206;

    B201:
        // cmp w8, #5
        if (ArmCondition.LS) goto B205;
        if (x21 == 0) goto B206;
        // cmp w8, #2
        if (ArmCondition.LS) goto B205;
        UnresolvedCall();
        CustomProfile.ProfileClearContentView.SetupTabGroup(/* … */);
        return;

    B205:
        UnresolvedCall();

    B206:
        UnresolvedCall();
    }

    public override void Setup(GetUserProfileResponse source)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B65;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        CustomProfile.CustomProfileUtility.ExcludeLimitedTimeMusic(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B65;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        if (x24 != 0) goto B10;
        goto B65;

    B9:
        if (x24 == 0) goto B65;

    B10:
        if (x8 == 0) goto B64;
        if (x21 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B64;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #2
        if (ArmCondition.LS) goto B64;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B64;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #5
        if (ArmCondition.LO) goto B64;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #5
        if (ArmCondition.HI) goto B23;
        goto B64;

    B18:
        // tst x8, #0xfffffffe
        if (ArmCondition.EQ) goto B64;
        // cmp w8, #2
        if (ArmCondition.LS) goto B64;
        // tst x8, #0xfffffffc
        if (ArmCondition.EQ) goto B64;
        // cmp w8, #4
        if (ArmCondition.LS) goto B64;
        // cmp w8, #5
        if (ArmCondition.LS) goto B64;

    B23:
        if (x23 == 0) goto B65;
        if (w8 == 0) goto B64;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B28;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        if (x24 != 0) goto B29;
        goto B65;

    B28:
        if (x24 == 0) goto B65;

    B29:
        if (x8 == 0) goto B64;
        if (x21 == 0) goto B37;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B64;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #2
        if (ArmCondition.LS) goto B64;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B64;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #5
        if (ArmCondition.LO) goto B64;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #5
        if (ArmCondition.HI) goto B42;
        goto B64;

    B37:
        // tst x8, #0xfffffffe
        if (ArmCondition.EQ) goto B64;
        // cmp w8, #2
        if (ArmCondition.LS) goto B64;
        // tst x8, #0xfffffffc
        if (ArmCondition.EQ) goto B64;
        // cmp w8, #4
        if (ArmCondition.LS) goto B64;
        // cmp w8, #5
        if (ArmCondition.LS) goto B64;

    B42:
        if (x23 == 0) goto B65;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B64;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B47;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 != 0) goto B48;
        goto B65;

    B47:
        if (x23 == 0) goto B65;

    B48:
        if (x8 == 0) goto B64;
        if (x21 == 0) goto B56;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B64;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #2
        if (ArmCondition.LS) goto B64;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B64;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #5
        if (ArmCondition.LO) goto B64;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #5
        if (ArmCondition.HI) goto B61;
        goto B64;

    B56:
        // tst x8, #0xfffffffe
        if (ArmCondition.EQ) goto B64;
        // cmp w8, #2
        if (ArmCondition.LS) goto B64;
        // tst x8, #0xfffffffc
        if (ArmCondition.EQ) goto B64;
        // cmp w8, #4
        if (ArmCondition.LS) goto B64;
        // cmp w8, #5
        if (ArmCondition.LS) goto B64;

    B61:
        if (x22 == 0) goto B65;
        // cmp w8, #2
        if (ArmCondition.LS) goto B64;
        UnresolvedCall();
        TailCall(Sekai.CustomProfile.ProfileClearContentView.SetupTabGroup);

    B64:
        UnresolvedCall();

    B65:
        UnresolvedCall();
    }

    private void SetupTabGroup()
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
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UIPartsSelectorCell.ViewData>(/* … */);
        if (x0 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UIPartsSelectorCell.ViewData>(/* … */);
        if (x0 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UIPartsSelectorCell.ViewData>(/* … */);
        if (x0 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x20 == 0) goto B10;
        UI.UIPartsTabGroup.Setup(/* … */);
        if (x8 == 0) goto B10;
        TailCall(Sekai.CustomProfile.ProfileClearContentView.SetViewType);

    B10:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 36.
}
