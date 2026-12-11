// Sekai.CardList.CellData
namespace Sekai;

class CardList.CellData
{
    public CellData(CardList.CellData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B5;
        if (x8 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<CardViewDataBase>(/* … */);
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    public CellData(CardThumbnailViewDataBase viewData, CardList.CellData.EpisodeState episodeReadState, CardRarityFilterType rarityFilterType, SkillFilterType[] skillFilterTypes, long craetedAtDate, bool isSkipped)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public CellData(UserCard userCard)
    {
        if ((w8 & (1UL << 0)) != 0) goto B92;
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

    B92:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<CardViewDataBase>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B75;
        if (x9 == 0) goto B15;
        if (x8 == 0) goto B23;
        if (x19 == 0) goto B75;
        if (x9 == 0) goto B49;
        // cmp w10, #2
        if (ArmCondition.NE) goto B36;
        if (x10 == 0) goto B75;
        if (x9 == 0) goto B75;
        // cmp w12, #3
        // cmp w10, #3
        goto B50;

    B15:
        if (x8 == 0) goto B32;
        if ((w8 & (1UL << 0)) == 0) goto B33;

    B17:
        if (w8 == 0) goto B34;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        TailCall(CP.LogUtility.LogError);

    B23:
        UnresolvedCall();
        if (x8 == 0) goto B75;
        UnresolvedCall();
        if (x19 == 0) goto B75;
        if (x0 == 0) goto B27;
        UnresolvedCall();
        if (x0 == 0) goto B77;

    B27:
        if (w8 == 0) goto B76;
        UnresolvedCall();
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        goto B47;

    B49:

    B50:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B75;
        if (x8 == 0) goto B75;
        if (x0 == 0) goto B75;
        MasterDataManager.GetMasterSkill(/* … */);
        if (x0 == 0) goto B75;
        if (x8 == 0) goto B75;
        if (x8 == 0) goto B75;
        _ = MasterCard.HasSpecialTrainingSkill;
        if (w0 == 0) goto B67;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B75;
        if (x8 == 0) goto B75;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x22 == 0) goto B75;
        MasterDataManager.GetMasterSkill(/* … */);
        if (x0 == 0) goto B75;
        if (x8 == 0) goto B75;
        UnresolvedCall();
        if ((w22 & (1UL << 0)) == 0) goto B70;
        if (x1 == 0) goto B75;
        if (w8 == 0) goto B76;
        goto B90;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B33:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B67:
        UnresolvedCall();
        if (x0 == 0) goto B75;
        if (w8 == 0) goto B76;
        goto B74;

    B36:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B75;
        if (x0 == 0) goto B85;
        UnresolvedCall();
        if (x0 == 0) goto B77;

    B85:
        if (w8 == 0) goto B76;
        UnresolvedCall();
        if (x8 == 0) goto B75;
        UnresolvedCall();
        if (x0 == 0) goto B43;
        UnresolvedCall();
        if (x0 == 0) goto B77;

    B43:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B76;
        UnresolvedCall();
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:

    B47:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B70:
        if (x1 == 0) goto B75;
        if (w8 == 0) goto B76;

    B90:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B76;

    B74:
        UnresolvedCall();
        return Result();

    B75:
        UnresolvedCall();

    B76:
        UnresolvedCall();

    B77:
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool IsAnotherCutInMatch(CardList.FilterAnotherCutIn filterAnotherCutIn)
    {
        if (w1 == 0) goto B8;
        // cmp w1, #1
        if (ArmCondition.NE) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B7;
        System.Linq.Enumerable.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w0, #0

    B7:
        return Result();

    B8:
        return Result();

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public bool IsAttributeMatch(CardList.FilterAttribute filterAttribute)
    {
        if (w1 == 0) goto B3;
        if (x8 == 0) goto B4;
        // cmp w8, w1
        return Result();

    B3:
        return Result();

    B4:
        UnresolvedCall();
    }

    public bool IsCharacterMatch(int[] unCheckedCharacterIds)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return Result();

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B11;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B11:
        UnresolvedCall();
    }

    public bool IsEpisodeMatch(CardList.CellData.EpisodeState[] filteredEpisodeStates)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return Result();

    B4:
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B6;
        return Result();

    B6:
        return Result();
    }

    public bool IsRarityMatch(CardRarityFilterType[] unCheckedFilterRarityTypes)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return Result();

    B4:
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public bool IsSkillMatch(SkillFilterType[] unCheckedFilterSkillTypes)
    {
        // Generated implementations: 1, 108 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B6;
        UnresolvedCall();
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public static bool IsSpecialTrainingDisplayTarget(UserCard userCard)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B7;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B6;
        _ = MasterCard.IsOnlyAfterTraining;

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public bool IsUnitMatch(CardList.FilterUnit filterUnit)
    {
        if (w1 == 0) goto B3;
        _ = CardList.CellData.Unit;
        // cmp w0, w19
        if (ArmCondition.NE) goto B4;
        return Result();

    B3:
        return Result();

    B4:
        _ = CardList.CellData.SubUnit;
        // cmp w0, w19
        return Result();
    }

    public void Refresh()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.CardViewDataBase.RefreshMemorialization);

    B2:
        UnresolvedCall();
    }

    public long get_CreatedAtDate()
    {
        return Result();
    }

    public CardList.CellData.EpisodeState get_EpisodeReadState()
    {
        return Result();
    }

    public bool get_HasAnother3dmvCutin()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B5;
        System.Linq.Enumerable.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w0, #0

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public bool get_IsCardLvMax()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x19 == 0) goto B7;
        _ = UserCard.DoneSpecialTraining;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(Sekai.CardUtility.IsCardLvMax);

    B7:
        UnresolvedCall();
    }

    public bool get_IsDisplayStateOutdated()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.CardMemorializationViewData.get_IsDisplayStateOutdated);

    B3:
        UnresolvedCall();
    }

    public bool get_IsMasterLvMax()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (w8 == 0) goto B5;
        TailCall(Sekai.CardUtility.IsMasterLvMax);

    B5:
        UnresolvedCall();
        TailCall(Sekai.CardUtility.IsMasterLvMax);

    B6:
        UnresolvedCall();
    }

    public bool get_IsSkillLvMax()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (w8 == 0) goto B5;
        TailCall(Sekai.CardUtility.IsSkillLvMax);

    B5:
        UnresolvedCall();
        TailCall(Sekai.CardUtility.IsSkillLvMax);

    B6:
        UnresolvedCall();
    }

    public bool get_IsSkipped()
    {
        return Result();
    }

    public MasterGameCharacter get_MasterCharacter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        TailCall(Sekai.MasterDataManager.GetMasterGameCharacter);

    B6:
        UnresolvedCall();
    }

    public CardRarityFilterType get_RarityFilterType()
    {
        return Result();
    }

    public SkillFilterType[] get_SkillFilterTypes()
    {
        return Result();
    }

    public byte get_SubUnit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B8;
        if (w9 == 0) goto B11;
        TailCall(Sekai.CardUtility.ConvertUnitByte);

    B11:
        UnresolvedCall();
        TailCall(Sekai.CardUtility.ConvertUnitByte);

    B8:
        UnresolvedCall();
    }

    public byte get_Unit()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B12;

    B6:
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B12;
        if (w9 == 0) goto B15;
        TailCall(Sekai.CardUtility.ConvertUnitByte);

    B15:
        UnresolvedCall();
        TailCall(Sekai.CardUtility.ConvertUnitByte);

    B12:
        UnresolvedCall();
    }

    public CardThumbnailViewDataBase get_ViewData()
    {
        return Result();
    }

    public void set_CreatedAtDate(long value)
    {
        return;
    }

    public void set_EpisodeReadState(CardList.CellData.EpisodeState value)
    {
        return;
    }

    public void set_IsSkipped(bool value)
    {
        return;
    }

    public void set_RarityFilterType(CardRarityFilterType value)
    {
        return;
    }

    public void set_SkillFilterTypes(SkillFilterType[] value)
    {
        TailCall(Unresolved);
    }

    public void set_ViewData(CardThumbnailViewDataBase value)
    {
        TailCall(Unresolved);
    }

}
