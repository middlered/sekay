// Sekai.ColorfulPassCellContinuousBonusViewModel
namespace Sekai;

class ColorfulPassCellContinuousBonusViewModel
{
    public ColorfulPassCellContinuousBonusViewModel(IReadOnlyList<UserOfflineEvent> userOfflineEvents)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        _ = UserDataManager.UserColorfulPassV2;
        if (x0 == 0) goto B6;
        if (x20 == 0) goto B7;

    B5:
        TailCall(Unresolved);

    B6:
        if (x20 != 0) goto B5;

    B7:
        UnresolvedCall();
    }

    public bool EnabledContinuousBonusView()
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x20 == 0) goto B8;
        if (x19 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>);

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public string GetApplyEventButtonText()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        ColorfulPassCellContinuousBonusViewModel.HasAvailableToApplyEvent(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        // cmp w19, #0
        TailCall(Sekai.WordingManager.Get);
    }

    public string GetContinuousBuyHighTierCountText()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B9;
        if (x0 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B11;

    B5:
        if (w8 == 0) goto B10;
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        WordingManager.GetFormat(/* … */);
        return Result();

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool HasAvailableToApplyEvent()
    {
        // Generated implementations: 1, 44 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        if (w8 == 0) goto B7;
        if (x20 != 0) goto B11;
        goto B8;

    B6:
        return Result();

    B7:
        UnresolvedCall();
        if (x20 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        TailCall(System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>);
    }

    public bool ShowsRegisterEventButton()
    {
        return Result();
    }

}
