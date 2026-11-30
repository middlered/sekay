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
        CallConstructor<CardThumbnailViewDataBase>(/* … */);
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
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<CardThumbnailViewDataBase>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B75;
        if (x9 == 0) goto B15;
        if (x8 == 0) goto B23;
        if (x19 == 0) goto B75;
        if (x9 == 0) goto B31;
        // cmp x11, #2
        if (ArmCondition.NE) goto B36;
        if (w11 == 0) goto B76;
        if (x10 == 0) goto B75;
        // cmp w11, #1
        if (ArmCondition.LS) goto B76;
        if (x9 == 0) goto B75;
        // cmp w11, #3
        // cmp w12, #3
        if (w10 != 0) goto B48;
        // cmp w12, #3
        if (ArmCondition.NE) goto B48;
        goto B49;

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

    B31:
        goto B50;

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

    B36:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B75;
        if (x0 == 0) goto B39;
        UnresolvedCall();
        if (x0 == 0) goto B77;

    B39:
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

    B48:
        // cmp w9, #0
        // ccmp w11, #3, #0, eq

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
        if (w22 == 0) goto B70;
        if (x1 == 0) goto B75;
        if (w8 == 0) goto B76;
        // cmp w8, #1
        if (ArmCondition.NE) goto B73;
        goto B76;

    B67:
        UnresolvedCall();
        if (x0 == 0) goto B75;
        if (w8 == 0) goto B76;
        goto B74;

    B70:
        if (x1 == 0) goto B75;
        if (w8 == 0) goto B76;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B76;

    B73:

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
        if (w8 == 0) goto B7;
        TailCall(Sekai.CardUtility.ConvertUnitByte);

    B7:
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
        if (w8 == 0) goto B11;
        TailCall(Sekai.CardUtility.ConvertUnitByte);

    B11:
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
