// Sekai.CustomProfile.MultiLiveContentView
namespace Sekai.CustomProfile;

class MultiLiveContentView
{
    public MultiLiveContentView()
    {
        TailCall(Sekai.CustomProfile.ProfileContentViewBase..ctor);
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

    B2:
        if (x20 == 0) goto B24;
        if (x8 == 0) goto B5;
        System.Int32.ToString(/* … */);
        if (x0 != 0) goto B6;

    B5:

    B6:
        UnresolvedCall();
        if (x0 == 0) goto B24;
        if (x23 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B26;

    B9:
        if (w8 == 0) goto B25;
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        WordingManager.GetFormat(/* … */);
        if (x21 == 0) goto B24;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B15;
        System.Int32.ToString(/* … */);
        if (x0 != 0) goto B16;

    B15:

    B16:
        UnresolvedCall();
        if (x0 == 0) goto B24;
        if (x21 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B26;

    B19:
        if (w8 == 0) goto B25;
        UnresolvedCall();
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        WordingManager.GetFormat(/* … */);
        if (x19 == 0) goto B24;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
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

    B2:
        if (x20 == 0) goto B38;
        if (x21 == 0) goto B12;
        if (w8 == 0) goto B7;
        if (x22 != 0) goto B11;
        goto B8;

    B7:
        UnresolvedCall();
        if (x22 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>(/* … */);
        System.Int32.ToString(/* … */);
        if (x0 != 0) goto B13;

    B12:

    B13:
        UnresolvedCall();
        if (x0 == 0) goto B38;
        if (x23 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B40;

    B16:
        if (w8 == 0) goto B39;
        UnresolvedCall();
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        WordingManager.GetFormat(/* … */);
        if (x21 == 0) goto B38;
        UI.CustomTextMesh.SetText(/* … */);
        if (x20 == 0) goto B29;
        if (w8 == 0) goto B24;
        if (x21 != 0) goto B28;
        goto B25;

    B24:
        UnresolvedCall();
        if (x21 != 0) goto B28;

    B25:
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B28:
        System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>(/* … */);
        System.Int32.ToString(/* … */);
        if (x0 != 0) goto B30;

    B29:

    B30:
        UnresolvedCall();
        if (x0 == 0) goto B38;
        if (x21 == 0) goto B33;
        UnresolvedCall();
        if (x0 == 0) goto B40;

    B33:
        if (w8 == 0) goto B39;
        UnresolvedCall();
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        WordingManager.GetFormat(/* … */);
        if (x19 == 0) goto B38;
        UI.CustomTextMesh.SetText(/* … */);
        return;

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 2.
}
