// Sekai.CustomProfile.ProfileClearContentView
namespace Sekai.CustomProfile;

class ProfileClearContentView
{
    public ProfileClearContentView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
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
        goto B14;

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
        if (w8 == 0) goto B52;
        if (x23 != 0) goto B56;
        goto B53;

    B52:
        UnresolvedCall();
        if (x23 != 0) goto B56;

    B53:
        if (w9 != 0) goto B55;
        UnresolvedCall();

    B55:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B56:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B206;
        // cmp w9, #5
        if (ArmCondition.LO) goto B205;
        if (w8 == 0) goto B61;
        if (x23 != 0) goto B65;
        goto B62;

    B61:
        UnresolvedCall();
        if (x23 != 0) goto B65;

    B62:
        if (w9 != 0) goto B64;
        UnresolvedCall();

    B64:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B65:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B206;

    B67:
        // cmp w8, #5
        if (ArmCondition.LS) goto B205;
        if (x21 == 0) goto B206;
        if (w8 == 0) goto B205;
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
        if (w8 == 0) goto B92;
        if (x23 != 0) goto B96;
        goto B93;

    B87:
        // tst x8, #0xfffffffe
        if (ArmCondition.EQ) goto B205;
        // cmp w8, #2
        if (ArmCondition.LS) goto B205;
        // tst x8, #0xfffffffc
        if (ArmCondition.EQ) goto B205;
        // cmp w8, #4
        if (ArmCondition.LS) goto B205;
        goto B134;

    B92:
        UnresolvedCall();
        if (x23 != 0) goto B96;

    B93:
        if (w9 != 0) goto B95;
        UnresolvedCall();

    B95:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B96:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B206;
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
        if (w8 == 0) goto B119;
        if (x23 != 0) goto B123;
        goto B120;

    B119:
        UnresolvedCall();
        if (x23 != 0) goto B123;

    B120:
        if (w9 != 0) goto B122;
        UnresolvedCall();

    B122:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B123:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B206;
        // cmp w9, #5
        if (ArmCondition.LO) goto B205;
        if (w8 == 0) goto B128;
        if (x23 != 0) goto B132;
        goto B129;

    B128:
        UnresolvedCall();
        if (x23 != 0) goto B132;

    B129:
        if (w9 != 0) goto B131;
        UnresolvedCall();

    B131:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B132:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B206;

    B134:
        // cmp w8, #5
        if (ArmCondition.LS) goto B205;
        if (x21 == 0) goto B206;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B205;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B141;
        if (w8 == 0) goto B142;
        if (x23 != 0) goto B146;
        goto B143;

    B141:
        goto B148;

    B142:
        UnresolvedCall();
        if (x23 != 0) goto B146;

    B143:
        if (w9 != 0) goto B145;
        UnresolvedCall();

    B145:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B146:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B206;

    B148:
        if (x22 == 0) goto B206;
        if (x8 == 0) goto B205;
        if (x20 == 0) goto B154;
        if (w8 == 0) goto B159;
        if (x23 != 0) goto B163;
        goto B160;

    B154:
        // tst x8, #0xfffffffe
        if (ArmCondition.EQ) goto B205;
        // cmp w8, #2
        if (ArmCondition.LS) goto B205;
        // tst x8, #0xfffffffc
        if (ArmCondition.EQ) goto B205;
        // cmp w8, #4
        if (ArmCondition.LS) goto B205;
        goto B201;

    B159:
        UnresolvedCall();
        if (x23 != 0) goto B163;

    B160:
        if (w9 != 0) goto B162;
        UnresolvedCall();

    B162:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B163:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B206;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B205;
        if (w8 == 0) goto B168;
        if (x23 != 0) goto B172;
        goto B169;

    B168:
        UnresolvedCall();
        if (x23 != 0) goto B172;

    B169:
        if (w9 != 0) goto B171;
        UnresolvedCall();

    B171:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B172:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B206;
        // cmp w9, #2
        if (ArmCondition.LS) goto B205;
        if (w8 == 0) goto B177;
        if (x23 != 0) goto B181;
        goto B178;

    B177:
        UnresolvedCall();
        if (x23 != 0) goto B181;

    B178:
        if (w9 != 0) goto B180;
        UnresolvedCall();

    B180:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B181:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B206;
        // tst w9, #0xfffffffc
        if (ArmCondition.EQ) goto B205;
        if (w8 == 0) goto B186;
        if (x23 != 0) goto B190;
        goto B187;

    B186:
        UnresolvedCall();
        if (x23 != 0) goto B190;

    B187:
        if (w9 != 0) goto B189;
        UnresolvedCall();

    B189:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B190:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B206;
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
