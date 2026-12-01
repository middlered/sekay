// Sekai.CustomProfile.LeaderCardContentView
namespace Sekai.CustomProfile;

class LeaderCardContentView
{
    public LeaderCardContentView()
    {
        TailCall(Sekai.CustomProfile.ProfileContentViewBase..ctor);
    }

    public override void Release()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsCardSmallStill.Unload);

    B5:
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

    B2:
        if (x20 == 0) goto B12;
        if (x8 == 0) goto B11;
        if (x22 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B12;
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        CardUtility.IsDefaultImage(/* … */);
        if (x19 == 0) goto B12;
        UIPartsCardSmallStill.Setup(/* … */);

    B11:
        return;

    B12:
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B19;
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B19;
        if (x21 == 0) goto B19;
        if (x22 == 0) goto B19;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 != 0) goto B12;
        if (x8 == 0) goto B19;
        if (w9 == 0) goto B20;
        if (x22 == 0) goto B18;

    B12:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B19;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B19;
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        CardUtility.IsDefaultImage(/* … */);
        if (x19 == 0) goto B19;
        UIPartsCardSmallStill.Setup(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 3.
}
