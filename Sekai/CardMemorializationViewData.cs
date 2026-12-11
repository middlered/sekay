// Sekai.CardMemorializationViewData
namespace Sekai;

class CardMemorializationViewData
{
    public CardMemorializationViewData(MasterCardMemorialization master, UserCardMemorializationModel model)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B3;
        _ = UserCardMemorializationModel.IsMemorialized;
        if (x20 == 0) goto B4;

    B2:
        CardMemorialUtility.HasIncompleteTermLimitedMission(/* … */);
        goto B5;

    B3:
        if (x20 != 0) goto B2;

    B4:

    B5:
        CardMemorialUtility.GetDisplayState(/* … */);
        CardMemorialUtility.GetNextDisplayStateChangeAt(/* … */);
        return Result();
    }

    public static CardMemorializationViewData CreateFromCardId(int cardId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        MasterDataManager.GetMasterCardMemorialization(/* … */);
        UserCardMemorializationModel.CreateModel(/* … */);
        UnresolvedCall();
        CallConstructor<CardMemorializationViewData>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    private static bool GetHasIncompleteTermLimitedMission(MasterCardMemorialization master)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.CardMemorialUtility.HasIncompleteTermLimitedMission);

    B2:
        return Result();
    }

    private bool GetShouldShowMissionCompletedNoti()
    {
        if (x0 == 0) goto B2;
        if ((w8 & (1UL << 0)) == 0) goto B3;

    B2:
        return Result();

    B3:
        TailCall(Sekai.CardMemorialUtility.AreAllMissionsCompleted);
    }

    public CardMemorialDisplayState get_DisplayState()
    {
        return Result();
    }

    public bool get_HasIncompleteTermLimitedMission()
    {
        return Result();
    }

    public bool get_HasMemorialization()
    {
        // cmp x8, #0
        return Result();
    }

    public bool get_IsAnimated()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UserCardMemorializationModel.get_IsAnimated);

    B2:
        return Result();
    }

    public bool get_IsDisplayStateOutdated()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        TimeUtility.IsPassedCurrentTime(/* … */);
        return Result();

    B8:
        return Result();
    }

    public bool get_IsMemorialized()
    {
        return Result();
    }

    public bool get_ShouldShowMissionCompletedNoti()
    {
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B3:
        UnresolvedCall();

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;
        if (x0 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B11:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B3;
        goto B4;

    B13:
        CardMemorialUtility.AreAllMissionsCompleted(/* … */);

    B14:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B15:
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        return Result();
    }

}
