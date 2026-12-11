// Sekai.CardDetailViewDataBase
namespace Sekai;

class CardDetailViewDataBase
{
    protected CardDetailViewDataBase()
    {
        TailCall(System.Object..ctor);
    }

    public CardDetailViewDataBase(MultiLivePartyMember multiLivePartyMember)
    {
        CallConstructor<CardViewDataBase>(/* … */);
        return Result();
    }

    public CardDetailViewDataBase(UserCard userCard)
    {
        TailCall(Sekai.CardViewDataBase..ctor);
    }

    public CardDetailViewDataBase(UserResource resource)
    {
        TailCall(Sekai.CardViewDataBase..ctor);
    }

    protected override void SetupCardIdDataExtensions()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterSkill(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetAnother3DMVCutInsByCardId(/* … */);
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B18;
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B10:
        if (w8 == 0) goto B19;
        UnresolvedCall();
        if (x8 == 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B14:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B19;
        UnresolvedCall();
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogError(/* … */);
        return;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void SetupUserCardDataExtensions(bool updatedUserCard = true)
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

    B2:
        if (x8 == 0) goto B23;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B58;
        if (x8 == 0) goto B99;
        if (x8 == 0) goto B99;
        // cmp w9, #2
        if (ArmCondition.NE) goto B36;
        if (x8 == 0) goto B99;
        UnresolvedCall();
        CallConstructor<MasterCardEpisodeModel>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B73;
        if (x8 == 0) goto B99;
        if (x8 == 0) goto B99;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B100;
        if (x8 == 0) goto B99;
        UnresolvedCall();
        CallConstructor<MasterCardEpisodeModel>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B83;
        if (x8 == 0) goto B99;
        if (x8 == 0) goto B99;
        if (w9 == 0) goto B100;
        UnresolvedCall();
        CallConstructor<UserCardEpisodeModel>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B99;
        // cmp w8, #3
        if (x8 == 0) goto B99;
        if (x8 == 0) goto B99;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B100;
        UnresolvedCall();
        CallConstructor<UserCardEpisodeModel>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B99;
        // cmp w8, #3
        goto B58;

    B23:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B99;
        MasterDataManager.GetMasterCardEpisodeByCardId(/* … */);
        if (x0 == 0) goto B27;
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B27;
        UnresolvedCall();
        CallConstructor<MasterCardEpisodeModel>(/* … */);
        goto B28;

    B27:

    B28:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B99;
        MasterDataManager.GetMasterCardEpisodeByCardId(/* … */);
        if (x0 == 0) goto B32;
        ImprovedLinq.LastOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B32;
        UnresolvedCall();
        CallConstructor<MasterCardEpisodeModel>(/* … */);
        goto B33;

    B32:

    B33:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B99;
        UserDataManager.GetCard(/* … */);
        if (x0 == 0) goto B49;
        UserCardExtensions.UserCardEpisodeFirst(/* … */);
        goto B50;

    B36:
        UnresolvedCall();
        if (x8 == 0) goto B99;
        UnresolvedCall();
        if (x20 == 0) goto B99;
        if (x0 == 0) goto B40;
        UnresolvedCall();
        if (x0 == 0) goto B101;

    B40:
        if (w8 == 0) goto B100;
        UnresolvedCall();
        if (x8 == 0) goto B99;
        if (x8 == 0) goto B99;
        UnresolvedCall();
        if (x0 == 0) goto B45;
        UnresolvedCall();
        if (x0 == 0) goto B101;

    B45:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B100;
        UnresolvedCall();
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        goto B98;

    B49:

    B50:
        UnresolvedCall();
        CallConstructor<UserCardEpisodeModel>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B99;
        UserDataManager.GetCard(/* … */);
        if (x0 == 0) goto B53;
        UserCardExtensions.UserCardEpisodeSecond(/* … */);
        goto B109;

    B53:

    B109:
        UnresolvedCall();
        CallConstructor<UserCardEpisodeModel>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B57;
        // cmp x8, #0
        if (x8 == 0) goto B58;
        goto B58;

    B57:

    B58:
        if (x8 == 0) goto B99;
        if (w9 != 0) goto B104;
        UnresolvedCall();

    B104:
        CardUtility.GetCardLvMax(/* … */);
        // cmp w9, w8
        if (w9 != 0) goto B106;
        UnresolvedCall();

    B106:
        CardUtility.GetNeedsCardLvUpExp(/* … */);
        CardUtility.GetNeedsCardLvUpExp(/* … */);
        CardUtility.GetSkillLvMax(/* … */);
        // cmp w8, w0
        if (w9 != 0) goto B108;
        UnresolvedCall();

    B108:
        CardUtility.GetNeedsSkillLvUpExp(/* … */);
        CardUtility.GetNeedsSkillLvUpExp(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B72;
        if (x0 == 0) goto B69;
        _ = MasterCardEpisodeModel.Title;
        UnresolvedCall();
        if (x0 == 0) goto B70;

    B68:
        _ = MasterCardEpisodeModel.Title;
        goto B71;

    B69:
        UnresolvedCall();
        if (x0 != 0) goto B68;

    B70:

    B71:
        UnresolvedCall();

    B72:
        return;

    B73:
        UnresolvedCall();
        if (x8 == 0) goto B99;
        UnresolvedCall();
        if (x20 == 0) goto B99;
        if (x0 == 0) goto B77;
        UnresolvedCall();
        if (x0 == 0) goto B101;

    B77:
        if (w8 == 0) goto B100;
        UnresolvedCall();
        if (x8 == 0) goto B99;
        if (x8 == 0) goto B99;
        if (w9 == 0) goto B100;
        if (x8 != 0) goto B92;
        goto B99;

    B83:
        UnresolvedCall();
        if (x8 == 0) goto B99;
        UnresolvedCall();
        if (x20 == 0) goto B99;
        if (x0 == 0) goto B87;
        UnresolvedCall();
        if (x0 == 0) goto B101;

    B87:
        if (w8 == 0) goto B100;
        UnresolvedCall();
        if (x8 == 0) goto B99;
        if (x8 == 0) goto B99;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B100;
        if (x8 == 0) goto B99;

    B92:
        UnresolvedCall();
        if (x0 == 0) goto B94;
        UnresolvedCall();
        if (x0 == 0) goto B101;

    B94:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B100;
        UnresolvedCall();
        if (w8 != 0) goto B97;
        UnresolvedCall();

    B97:

    B98:
        CP.LogUtility.LogError(/* … */);
        return;

    B99:
        UnresolvedCall();

    B100:
        UnresolvedCall();

    B101:
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool get_BackupIllustNormal()
    {
        return Result();
    }

    public int get_CardExp()
    {
        return Result();
    }

    public int get_CardExpNeedNextLv()
    {
        return Result();
    }

    public int get_CardExpNeedNowLv()
    {
        return Result();
    }

    public string get_EpisodeNameFirst()
    {
        return Result();
    }

    public string get_EpisodeNameLast()
    {
        return Result();
    }

    public bool get_ExistEpisode()
    {
        return Result();
    }

    public bool get_HasAnother3dmvCutin()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Linq.Enumerable.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w0, #0

    B4:
        return Result();
    }

    public bool get_IsLockEpisodeFirst()
    {
        return Result();
    }

    public bool get_IsLockEpisodeLast()
    {
        return Result();
    }

    public bool get_IsUnreadEpisodeFirst()
    {
        return Result();
    }

    public bool get_IsUnreadEpisodeLast()
    {
        return Result();
    }

    public IEnumerable<MasterAnother3dmvCutIn> get_MasterAnother3dmvCutIns()
    {
        return Result();
    }

    public MasterCardEpisodeModel get_MasterCardEpisodeFirst()
    {
        return Result();
    }

    public MasterCardEpisodeModel get_MasterCardEpisodeLast()
    {
        return Result();
    }

    public MasterSkill get_MasterSkill()
    {
        return Result();
    }

    public int get_SkillExp()
    {
        return Result();
    }

    public int get_SkillExpNeedNextLv()
    {
        return Result();
    }

    public int get_SkillExpNeedNowLv()
    {
        return Result();
    }

    public int get_Unit()
    {
        return Result();
    }

    public UserCardEpisodeModel get_UserCardEpisodeFirst()
    {
        return Result();
    }

    public UserCardEpisodeModel get_UserCardEpisodeLast()
    {
        return Result();
    }

    public void set_BackupIllustNormal(bool value)
    {
        return;
    }

    public void set_CardExp(int value)
    {
        return;
    }

    public void set_CardExpNeedNextLv(int value)
    {
        return;
    }

    public void set_CardExpNeedNowLv(int value)
    {
        return;
    }

    public void set_EpisodeNameFirst(string value)
    {
        TailCall(Unresolved);
    }

    public void set_EpisodeNameLast(string value)
    {
        TailCall(Unresolved);
    }

    public void set_ExistEpisode(bool value)
    {
        return;
    }

    public void set_IsLockEpisodeFirst(bool value)
    {
        return;
    }

    public void set_IsLockEpisodeLast(bool value)
    {
        return;
    }

    public void set_IsUnreadEpisodeFirst(bool value)
    {
        return;
    }

    public void set_IsUnreadEpisodeLast(bool value)
    {
        return;
    }

    private void set_MasterAnother3dmvCutIns(IEnumerable<MasterAnother3dmvCutIn> value)
    {
        TailCall(Unresolved);
    }

    public void set_MasterCardEpisodeFirst(MasterCardEpisodeModel value)
    {
        TailCall(Unresolved);
    }

    public void set_MasterCardEpisodeLast(MasterCardEpisodeModel value)
    {
        TailCall(Unresolved);
    }

    public void set_MasterSkill(MasterSkill value)
    {
        TailCall(Unresolved);
    }

    public void set_SkillExp(int value)
    {
        return;
    }

    public void set_SkillExpNeedNextLv(int value)
    {
        return;
    }

    public void set_SkillExpNeedNowLv(int value)
    {
        return;
    }

    public void set_Unit(int value)
    {
        return;
    }

    public void set_UserCardEpisodeFirst(UserCardEpisodeModel value)
    {
        TailCall(Unresolved);
    }

    public void set_UserCardEpisodeLast(UserCardEpisodeModel value)
    {
        TailCall(Unresolved);
    }

}
