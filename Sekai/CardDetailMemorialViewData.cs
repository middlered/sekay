// Sekai.CardDetailMemorialViewData
namespace Sekai;

class CardDetailMemorialViewData
{
    public CardDetailMemorialViewData(int cardId, bool isTrainedIllust)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B45;
        MasterDataManager.GetMasterCardMemorialization(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<UserCardMemorializationModel>(/* … */);
        UnresolvedCall();
        CardDetailMemorialViewData.BuildMissions(/* … */);
        UnresolvedCall();
        CardDetailMemorialViewData.AreAllMissionsCompleted(/* … */);
        if (x0 == 0) goto B17;
        _ = UserCardMemorializationModel.IsMemorialized;
        goto B18;

    B6:
        if (x8 == 0) goto B36;
        if ((w8 & (1UL << 0)) == 0) goto B37;

    B8:
        if (w8 == 0) goto B38;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        if (x8 == 0) goto B40;
        if ((w8 & (1UL << 0)) == 0) goto B41;

    B13:
        if (w8 == 0) goto B42;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        TailCall(Unresolved);

    B17:

    B18:
        CardMemorialUtility.GetDisplayState(/* … */);
        CardMemorialUtility.IsMemorializeAllowed(/* … */);
        if (x0 == 0) goto B34;
        _ = UserCardMemorializationModel.IsMemorialized;
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        if (w23 == 0) goto B27;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B45;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B44;
        _ = MasterCard.IsOnlyAfterTraining;
        if ((w0 & (1UL << 0)) != 0) goto B28;
        // cmp x9, #0
        // tst w9, w20
        if (x8 != 0) goto B29;
        goto B45;

    B27:

    B28:
        if (x8 == 0) goto B45;

    B29:
        CardDetailMemorialViewData.BuildCosts(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B45;
        _ = UserCardMemorializationModel.IsMemorialized;
        if (w0 == 0) goto B33;
        if (x0 == 0) goto B45;
        _ = UserCardMemorializationModel.IsAnimated;

    B33:
        return Result();

    B34:
        if ((w8 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B36:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B37:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B38:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B40:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B41:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B42:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B44:
        if (x8 != 0) goto B29;

    B45:
        UnresolvedCall();
    }

    private static bool AreAllMissionsCompleted(IReadOnlyList<CardDetailMemorialViewData.MissionInfo> missions)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B20;

    B4:
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w20, w0
        if (ArmCondition.LT) goto B11;
        goto B19;

    B10:
        CallIndirect(x8);
        // cmp w20, w0
        if (ArmCondition.GE) goto B19;

    B11:
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B18;
        goto B20;

    B17:
        CallIndirect(x8);
        if (x0 == 0) goto B20;

    B18:
        if ((w9 & (1UL << 0)) != 0) goto B4;

    B19:
        // cmp w20, w21
        return Result();

    B20:
        UnresolvedCall();
    }

    private static List<CardDetailMemorialViewData.CostInfo> BuildCosts(int masterMemorializationId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterCardMemorializationCosts(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;
        if (x20 == 0) goto B10;

    B7:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B12;
        _ = ApiData.MasterCardMemorializationCost.ResourceType;
        Utility.UserDataUtility.GetHaveQuantity(/* … */);
        // cmp w0, w8
        UnresolvedCall();
        // cmp w24, w8
        if (ArmCondition.LT) goto B7;

    B9:
        return Result();

    B10:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B12;
        _ = ApiData.MasterCardMemorializationCost.ResourceType;
        Utility.UserDataUtility.GetHaveQuantity(/* … */);
        // cmp w0, w8

    B12:
        UnresolvedCall();
    }

    private static List<CardDetailMemorialViewData.MissionInfo> BuildMissions(MasterCardMemorialization master)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B16;
        _ = ApiData.MasterCardMemorialization.IsEventLimited;
        if (w0 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        MasterDataManager.GetMasterEvent(/* … */);

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        MasterDataManager.GetMasterCardMemorializationMissions(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;
        if (x22 == 0) goto B14;

    B11:
        CardMemorialUtility.GetMissionProgress(/* … */);
        if (x23 == 0) goto B16;
        // cmp w0, w8
        UnresolvedCall();
        CallConstructor<CardDetailMemorialViewData.MissionInfo>(/* … */);
        UnresolvedCall();
        // cmp w28, w8
        if (ArmCondition.LT) goto B11;

    B13:
        return Result();

    B14:
        CardMemorialUtility.GetMissionProgress(/* … */);
        if (x21 == 0) goto B16;
        // cmp w0, w8
        UnresolvedCall();
        CallConstructor<CardDetailMemorialViewData.MissionInfo>(/* … */);

    B16:
        UnresolvedCall();
    }

    private static CardDetailMemorialViewData.AnimationToggleState GetAnimationToggleState(int cardId, bool isMemorialized, bool isTrainedIllust)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w21 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B9;
        _ = MasterCard.IsOnlyAfterTraining;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        // cmp x8, #0
        // tst w8, w19

    B7:
        return Result();

    B8:
        return Result();

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public void RefreshAnimatedState(int cardId, bool isTrainedIllust)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        if (x0 == 0) goto B10;
        _ = UserCardMemorializationModel.IsMemorialized;
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B3:
        UnresolvedCall();

    B4:
        if (w21 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B12;
        _ = MasterCard.IsOnlyAfterTraining;
        if ((w0 & (1UL << 0)) != 0) goto B13;
        // cmp x9, #0
        // tst w9, w22
        goto B13;

    B9:
        goto B13;

    B10:
        if ((w8 & (1UL << 0)) == 0) goto B3;
        goto B4;

    B12:

    B13:

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    public void SetAnimated(bool isAnimated)
    {
        return;
    }

    public MasterCardMemorialization get_CardMemorialization()
    {
        return Result();
    }

    public IReadOnlyList<CardDetailMemorialViewData.CostInfo> get_Costs()
    {
        return Result();
    }

    public CardMemorialDisplayState get_DisplayState()
    {
        return Result();
    }

    public bool get_HasMemorialization()
    {
        return Result();
    }

    public bool get_IsAllMissionsCompleted()
    {
        return Result();
    }

    public bool get_IsAnimated()
    {
        return Result();
    }

    public bool get_IsMemorialButtonInteractable()
    {
        // cmp w8, #4
        return Result();
    }

    public bool get_IsMemorialButtonVisible()
    {
        // cmp w8, #1
        // ccmp w8, #4, #4, ne
        return Result();
    }

    public bool get_IsMemorializeAllowed()
    {
        return Result();
    }

    public bool get_IsMemorialized()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UserCardMemorializationModel.get_IsMemorialized);

    B2:
        return Result();
    }

    public IReadOnlyList<CardDetailMemorialViewData.MissionInfo> get_Missions()
    {
        return Result();
    }

    public int get_PointEventId()
    {
        return Result();
    }

    public CardDetailMemorialViewData.AnimationToggleState get_ToggleState()
    {
        return Result();
    }

    private UserCardMemorializationModel get_UserModel()
    {
        return Result();
    }

    private void set_CardMemorialization(MasterCardMemorialization value)
    {
        TailCall(Unresolved);
    }

    private void set_IsAnimated(bool value)
    {
        return;
    }

    private void set_ToggleState(CardDetailMemorialViewData.AnimationToggleState value)
    {
        return;
    }

}
