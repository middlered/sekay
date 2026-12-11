// Sekai.CardViewDataBase
namespace Sekai;

class CardViewDataBase
{
    public CardViewDataBase()
    {
        TailCall(System.Object..ctor);
    }

    public CardViewDataBase(CardViewDataBase src)
    {
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B2;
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
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    public CardViewDataBase(MultiLivePartyMember multiLivePartyMember)
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        CallConstructor<System.Object>(/* … */);
        CardViewDataBase.SetupCardIdData(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        System.String.op_Equality(/* … */);
        CardViewDataBase.OverrideMemorializationFromRemote(/* … */);
        CallIndirect(x8);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        if (x20 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        goto B8;

    B7:

    B8:
        // cmp x9, x8
        if (ArmCondition.NE) goto B11;
        return Result();

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    public CardViewDataBase(PlayerInfo playerInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x8 == 0) goto B11;
        CardViewDataBase.SetupCardIdData(/* … */);
        CardViewDataBase.SetupMultiLivePartyMemberData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        if (x20 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        goto B10;

    B9:

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    public CardViewDataBase(UserCard userCard, MasterCard[] deckInfo, CardUtility.MultiUnitBonusEvaluation multiUnitEval = (CardUtility.MultiUnitBonusEvaluation)0)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CardViewDataBase.SetupCardIdData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        UserDataManager.GetCharacter(/* … */);
        UnresolvedCall();
        CardViewDataBase.SetupUserCardData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        if (x21 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B10:
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B12:
        if (w8 == 0) goto B21;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        TailCall(CP.LogUtility.LogError);

    B18:
        return Result();

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B23:
        UnresolvedCall();
    }

    public CardViewDataBase(UserCard userCard, bool isIllustNormal, MasterCard[] deckInfo, CardUtility.MultiUnitBonusEvaluation multiUnitEval = (CardUtility.MultiUnitBonusEvaluation)0)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B24;
        UnresolvedCall();
        CardViewDataBase.SetupCardIdData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        UserDataManager.GetCharacter(/* … */);
        UnresolvedCall();
        CardViewDataBase.SetupUserCardData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        if (x20 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        goto B19;

    B10:
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B12:
        if (w8 == 0) goto B22;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        TailCall(CP.LogUtility.LogError);

    B18:

    B19:
        return Result();

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B24:
        UnresolvedCall();
    }

    public CardViewDataBase(UserResource resource)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B7;
        // cmp w8, #1
        CardViewDataBase.SetupCardIdData(/* … */);
        CardViewDataBase.SetupUserCardData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        if (x20 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public CardViewDataBase(UserResource resource, bool isIllustNormal)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B7;
        // cmp w8, #1
        CardViewDataBase.SetupCardIdData(/* … */);
        CardViewDataBase.SetupUserCardData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        if (x20 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public CardViewDataBase(int cardId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        CardViewDataBase.SetupCardIdData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        if (x20 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public void ApplyOtherUserMemorialization(UserCardMemorialization[] memorializations)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CardMemorialUtility.IsAnimatedFromShared(/* … */);
        if (w0 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterCardMemorialization(/* … */);
        UnresolvedCall();
        CallConstructor<ApiData.UserCardMemorialization>(/* … */);
        if (x21 == 0) goto B8;
        if (x20 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<UserCardMemorializationModel>(/* … */);

    B7:
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    public void ApplyOtherUserMemorializationFromMaster()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterCardMemorialization(/* … */);
        if (x0 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<ApiData.UserCardMemorialization>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<UserCardMemorializationModel>(/* … */);

    B6:
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    public bool ExistsCard()
    {
        // cmp w8, #0
        return Result();
    }

    public CardViewDataBase.CardUnitType GetCardUnitType()
    {
        if (x8 == 0) goto B3;
        if (x9 == 0) goto B3;
        // cmp w8, #1
        // cmp w9, #0
        return Result();

    B3:
        UnresolvedCall();
    }

    public UnitType GetUnit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        if (x9 == 0) goto B14;
        // cmp w8, #1
        // cmp w0, #0
        if (w9 == 0) goto B8;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B26;

    B26:
        return Result();

    B8:
        return Result();

    B14:
        UnresolvedCall();
    }

    public UnitType GetUnitType()
    {
        if (x8 == 0) goto B6;
        if (x9 == 0) goto B6;
        // cmp w8, #1
        // ccmp w9, #0, #0, eq
        return Result();

    B6:
        UnresolvedCall();
    }

    private void OverrideMemorializationFromRemote(bool shouldPlayMemorialAnimation, string userId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterCardMemorialization(/* … */);
        if (x0 == 0) goto B8;
        CardMemorialUtility.CanPlayMemorialAnimation(/* … */);
        if (w0 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<ApiData.UserCardMemorialization>(/* … */);
        if (x20 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<UserCardMemorializationModel>(/* … */);

    B7:
        TailCall(Unresolved);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void RefreshMemorialization()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterCardMemorialization(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<UserCardMemorializationModel>(/* … */);
        goto B6;

    B5:

    B6:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CardMemorializationViewData>(/* … */);
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    public void SetEventBonus(bool isLeaderCard, bool eventCardBonusLimit)
    {
        if (w2 == 0) goto B8;
        if ((w1 & (1UL << 0)) == 0) goto B5;
        return;

    B8:
        if ((w1 & (1UL << 0)) == 0) goto B6;
        return;

    B5:
        return;

    B6:
        return;
    }

    public void SetEventSupportBonus(int gameCharacterId)
    {
        WorldBloomChapterUtility.GetTotalSupportDeckBonus(/* … */);
        return;
    }

    private void SetupCardIdData()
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

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CardUtility.GetMasterCard(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B22;
        CharacterUtility.GetMasterGameCharacter(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B29;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        CardUtility.GetRarityInfo(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B42;
        if (x8 == 0) goto B79;
        if (w8 == 0) goto B51;
        CardUtility.ConvertAttributeByte(/* … */);
        if (w0 == 0) goto B52;

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B79;
        if (x0 == 0) goto B79;
        MasterDataManager.GetMasterSkill(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B63;
        if (x0 == 0) goto B79;
        _ = MasterCard.HasSpecialTrainingSkill;
        if (w0 == 0) goto B20;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B79;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x22 == 0) goto B79;
        MasterDataManager.GetMasterSkill(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B71;

    B20:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B79;
        MasterDataManager.GetAnother3DMVCutInsByCardId(/* … */);
        UnresolvedCall();
        CardViewDataBase.RefreshMemorialization(/* … */);
        CallIndirect(x9);
        return;

    B22:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B79;
        if (x0 == 0) goto B25;
        UnresolvedCall();
        if (x0 == 0) goto B81;

    B25:
        if (w8 == 0) goto B80;
        UnresolvedCall();
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        goto B49;

    B29:
        UnresolvedCall();
        if (x8 == 0) goto B79;
        UnresolvedCall();
        if (x19 == 0) goto B79;
        if (x0 == 0) goto B33;
        UnresolvedCall();
        if (x0 == 0) goto B81;

    B33:
        if (w8 == 0) goto B80;
        UnresolvedCall();
        if (x8 == 0) goto B79;
        UnresolvedCall();
        if (x0 == 0) goto B37;
        UnresolvedCall();
        if (x0 == 0) goto B81;

    B37:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B80;
        UnresolvedCall();
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:

    B41:
        goto B50;

    B42:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B79;
        if (x0 == 0) goto B45;
        UnresolvedCall();
        if (x0 == 0) goto B81;

    B45:
        if (w8 == 0) goto B80;
        UnresolvedCall();
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:

    B49:

    B50:
        CP.LogUtility.LogError(/* … */);
        return;

    B51:
        UnresolvedCall();
        CardUtility.ConvertAttributeByte(/* … */);
        if (w0 != 0) goto B12;

    B52:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B79;
        if (x0 == 0) goto B55;
        UnresolvedCall();
        if (x0 == 0) goto B81;

    B55:
        if (w8 == 0) goto B80;
        UnresolvedCall();
        if (x8 == 0) goto B79;
        if (x19 == 0) goto B59;
        UnresolvedCall();
        if (x0 == 0) goto B81;

    B59:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B80;
        UnresolvedCall();
        if (w8 != 0) goto B62;
        UnresolvedCall();

    B62:
        goto B50;

    B63:
        UnresolvedCall();
        if (x8 == 0) goto B79;
        UnresolvedCall();
        if (x19 == 0) goto B79;
        if (x0 == 0) goto B67;
        UnresolvedCall();
        if (x0 == 0) goto B81;

    B67:
        if (w8 == 0) goto B80;
        UnresolvedCall();
        if (w8 != 0) goto B70;
        UnresolvedCall();

    B70:
        goto B41;

    B71:
        UnresolvedCall();
        if (x8 == 0) goto B79;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        UnresolvedCall();
        if (x19 == 0) goto B79;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B78;
        UnresolvedCall();

    B78:
        goto B41;

    B79:
        UnresolvedCall();

    B80:
        UnresolvedCall();

    B81:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected virtual void SetupCardIdDataExtensions()
    {
        return;
    }

    private void SetupMultiLivePartyMemberData(MultiLivePartyMember multiLivePartyMember)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        System.String.op_Equality(/* … */);
        CardViewDataBase.OverrideMemorializationFromRemote(/* … */);
        CallIndirect(x9);
        return;
    }

    private void SetupMultiLivePartyMemberData(PlayerInfo playerInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        System.String.op_Equality(/* … */);
        if (x8 == 0) goto B4;
        CardViewDataBase.OverrideMemorializationFromRemote(/* … */);
        CallIndirect(x9);
        return;

    B4:
        UnresolvedCall();
    }

    protected virtual void SetupMultiLivePartyMemberDataExtensions(MultiLivePartyMember multiLivePartyMember)
    {
        return;
    }

    protected virtual void SetupMultiLivePartyMemberDataExtensions(PlayerInfo playerInfo)
    {
        return;
    }

    public void SetupUserCardData(bool updatedUserCard = true)
    {
        // Generated implementations: 1, 36 bytes total.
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

    B2:
        if (x8 == 0) goto B17;
        if (w19 == 0) goto B50;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B49;
        if (x8 == 0) goto B49;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Array.Find<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B24;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B49;
        if (x0 == 0) goto B49;
        UserDataManager.GetCharacter(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B32;
        CardViewDataBase.RefreshMemorialization(/* … */);
        if (x8 == 0) goto B49;

    B50:
        System.String.op_Equality(/* … */);
        if (x1 == 0) goto B49;
        if (w9 != 0) goto B58;
        UnresolvedCall();

    B58:
        CardUtility.GetTotalPower(/* … */);
        CardUtility.GetAreaItemPower(/* … */);
        CardUtility.GetCharacterRankBonusPower(/* … */);
        CardUtility.GetGateBonus(/* … */);
        CardUtility.GetFixtureBonus(/* … */);
        if (x8 == 0) goto B49;
        System.String.op_Equality(/* … */);
        EventUtility.GetCurrentOnlyComponentDisplayEventCache(/* … */);
        if (x0 == 0) goto B23;
        EventLiveResult.EventResultScoreBonusCalculator.TryCalcBonusRateByCard(/* … */);
        EventLiveResult.EventResultScoreBonusCalculator.TryCalcBonusRateByCard(/* … */);
        EventLiveResult.EventResultScoreBonusCalculator.TryCalcBonusRateByCard(/* … */);
        EventLiveResult.EventResultScoreBonusCalculator.TryCalcBonusRateByCard(/* … */);
        EventLiveResult.EventResultScoreBonusCalculator.GetHonorBonusRate(/* … */);
        goto B23;

    B17:
        if (x0 == 0) goto B19;
        _ = MasterCard.IsOnlyAfterTraining;
        goto B20;

    B19:

    B20:
        if (x0 == 0) goto B22;
        _ = MasterCard.IsOnlyAfterTraining;

    B22:

    B23:
        CallIndirect(x9);
        return;

    B24:
        if (x8 == 0) goto B41;
        if ((w8 & (1UL << 0)) == 0) goto B42;

    B26:
        if (w8 == 0) goto B43;

    B27:
        if ((w8 & (1UL << 0)) != 0) goto B29;

    B28:
        UnresolvedCall();

    B29:
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:
        goto B57;

    B32:
        if (x8 == 0) goto B45;
        if ((w8 & (1UL << 0)) == 0) goto B46;

    B34:
        if (w8 == 0) goto B47;

    B35:
        if ((w8 & (1UL << 0)) != 0) goto B37;

    B36:
        UnresolvedCall();

    B37:
        if (w8 != 0) goto B56;
        UnresolvedCall();

    B56:

    B57:
        CP.LogUtility.LogError(/* … */);
        return;

    B41:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B42:
        UnresolvedCall();
        if (w8 != 0) goto B27;

    B43:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B28;
        goto B29;

    B45:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B34;

    B46:
        UnresolvedCall();
        if (w8 != 0) goto B35;

    B47:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B36;
        goto B37;

    B49:
        UnresolvedCall();
    }

    protected virtual void SetupUserCardDataExtensions(bool updatedUserCard = true)
    {
        return;
    }

    public void UpdateUserCard(UserCard userCard)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x8 == 0) goto B7;
        if (x20 == 0) goto B19;
        CardViewDataBase.SetupCardIdData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        UserDataManager.GetCharacter(/* … */);
        UnresolvedCall();
        CardViewDataBase.SetupUserCardData(/* … */);
        return;

    B7:
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B9:
        if (w8 == 0) goto B17;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        TailCall(CP.LogUtility.LogError);

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B19:
        UnresolvedCall();
    }

    public bool get_AllowGrowthOnDetail()
    {
        return Result();
    }

    public int get_AreaItemPower()
    {
        return Result();
    }

    public byte get_Attribute()
    {
        return Result();
    }

    public bool get_CanSwitchIllust()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        if (x0 == 0) goto B4;
        _ = MasterCard.IsOnlyAfterTraining;
        return Result();

    B3:
        return Result();

    B4:
        UnresolvedCall();
    }

    public int get_CardId()
    {
        return Result();
    }

    public CardTrainingType get_CardTrainingType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        if (x0 == 0) goto B5;
        _ = MasterCard.IsOnlyAfterTraining;
        if (w0 == 0) goto B4;

    B3:

    B4:
        return Result();

    B5:
        UnresolvedCall();
    }

    public int get_CharacterRankBonusPower()
    {
        return Result();
    }

    public MasterSkill get_CurrentMasterSkill()
    {
        if (x0 == 0) goto B5;
        _ = MasterCard.HasSpecialTrainingSkill;
        if (w0 == 0) goto B4;
        // cmp w8, #0
        return Result();

    B4:
        return Result();

    B5:
        UnresolvedCall();
    }

    public MasterCard[] get_DeckInfo()
    {
        return Result();
    }

    public float get_EventBonus()
    {
        return Result();
    }

    public decimal get_EventSupportBonus()
    {
        return Result();
    }

    public bool get_ExistsMasterCard()
    {
        // cmp x8, #0
        return Result();
    }

    public string get_FileSuffixName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        _ = MasterCard.IsOnlyAfterTraining;
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x8 == 0) goto B7;
        System.String.op_Equality(/* … */);
        // cmp w0, #0

    B6:
        return Result();

    B7:
        // cmp w8, #0
        return Result();

    B8:
        UnresolvedCall();
    }

    public int get_FixtureBonusPower()
    {
        return Result();
    }

    public int get_GateBonusPower()
    {
        return Result();
    }

    public bool get_IsCheck()
    {
        return Result();
    }

    public bool get_IsCreatedCanvas()
    {
        return Result();
    }

    public bool get_IsIllustNormal()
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

    public bool get_IsOnlyAfterTraining()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.MasterCard.get_IsOnlyAfterTraining);

    B5:
        UnresolvedCall();
    }

    public bool get_IsShowDoubleSkill()
    {
        if (x0 == 0) goto B4;
        _ = MasterCard.HasSpecialTrainingSkill;
        if (w0 == 0) goto B6;
        return Result();

    B6:
        return Result();

    B4:
        UnresolvedCall();
    }

    public bool get_IsTraining()
    {
        return Result();
    }

    public int get_Lv()
    {
        return Result();
    }

    public IEnumerable<MasterAnother3dmvCutIn> get_MasterAnother3dmvCutIns()
    {
        return Result();
    }

    public MasterCard get_MasterCard()
    {
        return Result();
    }

    public MasterCardRarity get_MasterCardRarity()
    {
        return Result();
    }

    public MasterGameCharacter get_MasterCharacter()
    {
        return Result();
    }

    public int get_MasterLv()
    {
        return Result();
    }

    public MasterSkill get_MasterSkill()
    {
        return Result();
    }

    public CardMemorializationViewData get_Memorialization()
    {
        return Result();
    }

    public CardUtility.MultiUnitBonusEvaluation get_MultiUnitEval()
    {
        return Result();
    }

    public bool get_ShouldPlayMemorialAnimation()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UserCardMemorializationModel.get_IsAnimated);

    B2:
        return Result();
    }

    public bool get_ShouldShowAfterTrainingView()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (x0 == 0) goto B8;
        TailCall(Sekai.MasterCard.get_IsOnlyAfterTraining);

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public int get_SkillLv()
    {
        return Result();
    }

    public MasterSkill get_SpecialTrainingMasterSkill()
    {
        return Result();
    }

    public int get_TotalPower()
    {
        return Result();
    }

    public int get_TotalPowerBuff()
    {
        return Result();
    }

    public int get_TotalPowerIncludeBuff()
    {
        return Result();
    }

    public UserCard get_UserCard()
    {
        return Result();
    }

    public UserCharacter get_UserCharacter()
    {
        return Result();
    }

    public void set_AllowGrowthOnDetail(bool value)
    {
        return;
    }

    protected void set_AreaItemPower(int value)
    {
        return;
    }

    public void set_Attribute(byte value)
    {
        return;
    }

    public void set_CardId(int value)
    {
        return;
    }

    private void set_CharacterRankBonusPower(int value)
    {
        return;
    }

    public void set_DeckInfo(MasterCard[] value)
    {
        TailCall(Unresolved);
    }

    private void set_EventBonus(float value)
    {
        return;
    }

    private void set_EventSupportBonus(decimal value)
    {
        return;
    }

    private void set_FixtureBonusPower(int value)
    {
        return;
    }

    private void set_GateBonusPower(int value)
    {
        return;
    }

    public void set_IsCheck(bool value)
    {
        return;
    }

    public void set_IsIllustNormal(bool value)
    {
        return;
    }

    public void set_IsTraining(bool value)
    {
        return;
    }

    public void set_Lv(int value)
    {
        return;
    }

    private void set_MasterAnother3dmvCutIns(IEnumerable<MasterAnother3dmvCutIn> value)
    {
        TailCall(Unresolved);
    }

    public void set_MasterCard(MasterCard value)
    {
        TailCall(Unresolved);
    }

    public void set_MasterCardRarity(MasterCardRarity value)
    {
        TailCall(Unresolved);
    }

    public void set_MasterCharacter(MasterGameCharacter value)
    {
        TailCall(Unresolved);
    }

    public void set_MasterLv(int value)
    {
        return;
    }

    public void set_MasterSkill(MasterSkill value)
    {
        TailCall(Unresolved);
    }

    private void set_Memorialization(CardMemorializationViewData value)
    {
        TailCall(Unresolved);
    }

    public void set_MultiUnitEval(CardUtility.MultiUnitBonusEvaluation value)
    {
        return;
    }

    public void set_SkillLv(int value)
    {
        return;
    }

    public void set_SpecialTrainingMasterSkill(MasterSkill value)
    {
        TailCall(Unresolved);
    }

    public void set_TotalPower(int value)
    {
        return;
    }

    public void set_TotalPowerBuff(int value)
    {
        return;
    }

    public void set_TotalPowerIncludeBuff(int value)
    {
        return;
    }

    public void set_UserCard(UserCard value)
    {
        TailCall(Unresolved);
    }

    public void set_UserCharacter(UserCharacter value)
    {
        TailCall(Unresolved);
    }

    // Generated implementations without a unique parent method: 7.
}
