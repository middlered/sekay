// Sekai.CustomProfile.ClearContentView
namespace Sekai.CustomProfile;

class ClearContentView
{
    public ClearContentView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        TailCall(Sekai.CustomProfile.ProfileContentViewBase..ctor);
    }

    private bool IsMusicClear(UserMusicResult result, MusicDifficulty difficulty)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        _ = UserMusicResult.MusicDifficulty;
        // cmp w0, w20
        if (ArmCondition.NE) goto B5;
        TailCall(System.String.op_Inequality);

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public override void Release()
    {
        return;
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

    B2:
        if (x20 == 0) goto B76;
        if (x22 == 0) goto B13;
        if (w8 == 0) goto B7;
        if (x23 != 0) goto B11;
        goto B8;

    B7:
        UnresolvedCall();
        if (x23 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B13;
        System.Int32.ToString(/* … */);
        if (x0 != 0) goto B14;

    B13:

    B14:
        if (x21 == 0) goto B76;
        CallIndirect(x9);
        if (x22 == 0) goto B25;
        if (w8 == 0) goto B19;
        if (x23 != 0) goto B23;
        goto B20;

    B19:
        UnresolvedCall();
        if (x23 != 0) goto B23;

    B20:
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B23:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B25;
        System.Int32.ToString(/* … */);
        if (x0 != 0) goto B26;

    B25:

    B26:
        if (x21 == 0) goto B76;
        CallIndirect(x9);
        if (x22 == 0) goto B37;
        if (w8 == 0) goto B79;
        if (x1 == 0) goto B32;

    B78:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B36;
        goto B37;

    B79:
        UnresolvedCall();
        if (x1 != 0) goto B78;

    B32:
        if (w9 != 0) goto B80;
        UnresolvedCall();

    B80:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B37;

    B36:
        System.Int32.ToString(/* … */);
        if (x0 != 0) goto B38;

    B37:

    B38:
        if (x21 == 0) goto B76;
        CallIndirect(x9);
        if (x22 == 0) goto B49;
        if (w8 == 0) goto B83;
        if (x1 == 0) goto B44;

    B82:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B48;
        goto B49;

    B83:
        UnresolvedCall();
        if (x1 != 0) goto B82;

    B44:
        if (w9 != 0) goto B84;
        UnresolvedCall();

    B84:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B49;

    B48:
        System.Int32.ToString(/* … */);
        if (x0 != 0) goto B50;

    B49:

    B50:
        if (x21 == 0) goto B76;
        CallIndirect(x9);
        if (x22 == 0) goto B61;
        if (w8 == 0) goto B87;
        if (x1 == 0) goto B56;

    B86:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B60;
        goto B61;

    B87:
        UnresolvedCall();
        if (x1 != 0) goto B86;

    B56:
        if (w9 != 0) goto B88;
        UnresolvedCall();

    B88:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B61;

    B60:
        System.Int32.ToString(/* … */);
        if (x0 != 0) goto B62;

    B61:

    B62:
        if (x21 == 0) goto B76;
        CallIndirect(x9);
        if (x20 == 0) goto B73;
        if (w8 == 0) goto B91;
        if (x1 == 0) goto B68;

    B90:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B72;
        goto B73;

    B91:
        UnresolvedCall();
        if (x1 != 0) goto B90;

    B68:
        if (w9 != 0) goto B92;
        UnresolvedCall();

    B92:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B73;

    B72:
        System.Int32.ToString(/* … */);
        if (x0 != 0) goto B74;

    B73:

    B74:
        if (x21 == 0) goto B76;
        CallIndirect(x9);
        return;

    B76:
        UnresolvedCall();
    }

    public override void Setup(GetUserProfileResponse source)
    {
        if ((w8 & (1UL << 0)) != 0) goto B32;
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

    B32:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B31;
        UnresolvedCall();
        if (x21 == 0) goto B31;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        CustomProfile.CustomProfileUtility.ExcludeLimitedTimeMusic(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        System.Int32.ToString(/* … */);
        if (x0 != 0) goto B9;

    B8:

    B9:
        if (x22 == 0) goto B31;
        CallIndirect(x9);
        if (x21 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        System.Int32.ToString(/* … */);
        if (x0 != 0) goto B13;

    B12:

    B13:
        if (x22 == 0) goto B31;
        CallIndirect(x9);
        if (x21 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        System.Int32.ToString(/* … */);
        if (x0 != 0) goto B17;

    B16:

    B17:
        if (x22 == 0) goto B31;
        CallIndirect(x9);
        if (x21 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        System.Int32.ToString(/* … */);
        if (x0 != 0) goto B21;

    B20:

    B21:
        if (x22 == 0) goto B31;
        CallIndirect(x9);
        if (x21 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        System.Int32.ToString(/* … */);
        if (x0 != 0) goto B25;

    B24:

    B25:
        if (x22 == 0) goto B31;
        CallIndirect(x9);
        if (x21 == 0) goto B28;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        System.Int32.ToString(/* … */);
        if (x0 != 0) goto B29;

    B28:

    B29:
        if (x22 == 0) goto B31;
        CallIndirect(x9);
        return;

    B31:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 12.
}
