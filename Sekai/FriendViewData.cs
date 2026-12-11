// Sekai.FriendViewData
namespace Sekai;

class FriendViewData
{
    public FriendViewData(UserFriend data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (x20 == 0) goto B29;
        if (x8 == 0) goto B7;
        if (x1 == 0) goto B7;
        UnresolvedCall();
        if (x8 != 0) goto B8;
        goto B10;

    B7:
        UnresolvedCall();
        if (x8 == 0) goto B10;

    B8:
        if (x8 == 0) goto B10;
        if (x1 != 0) goto B11;

    B10:

    B11:
        UnresolvedCall();
        FriendViewData.SetupLoginStatus(/* … */);
        if (x8 == 0) goto B43;
        if (x22 == 0) goto B44;
        UnresolvedCall();
        CallConstructor<CardThumbnailViewDataBase>(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B17;
        goto B29;

    B43:
        UnresolvedCall();
        UnresolvedCall();
        goto B53;

    B44:
        UnresolvedCall();
        if (x8 == 0) goto B29;

    B17:
        if (x8 == 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B29;

    B20:
        if (x9 == 0) goto B29;
        // cmp x25, x10
        if (ArmCondition.GE) goto B30;
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        HonorUtility.TryFindUserHonorMission(/* … */);
        UnresolvedCall();
        CallConstructor<Honor.HonorInfo>(/* … */);
        if (x19 == 0) goto B29;
        if (x22 == 0) goto B49;
        UnresolvedCall();
        if (x0 == 0) goto B41;

    B49:
        // cmp x25, x8
        if (ArmCondition.HS) goto B40;
        UnresolvedCall();
        if (x8 != 0) goto B20;

    B29:
        UnresolvedCall();

    B30:
        goto B32;

    B31:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B29;

    B32:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B34;
        UnresolvedCall();
        CallConstructor<PlayerFrameModel>(/* … */);
        goto B56;

    B34:
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B29;
        if (w9 == 0) goto B40;
        UnresolvedCall();
        CallConstructor<PlayerFrameModel>(/* … */);

    B56:

    B53:
        TailCall(Unresolved);

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();
        UnresolvedCall();
    }

    public FriendViewData(string name, string comment, bool isFavorite, LoginStatus status, long registerDate, int playerFrameId = 0, CardThumbnailViewDataBase leaderCardInfo, HonorInfo[] honorInfoes, PlayerFrameModel playerFrameModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();

    B15:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B3;
        UnresolvedCall();
        if (x21 == 0) goto B19;

    B17:
        TailCall(Unresolved);

    B3:
        if (x8 == 0) goto B10;
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B5:
        if (w8 == 0) goto B12;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B7:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        if (x21 != 0) goto B17;

    B19:
        UnresolvedCall();
        CallConstructor<PlayerFrameModel>(/* … */);
        goto B17;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B7;
        goto B18;
    }

    public void ApplyOtherUserMemorialEffect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B7;
        CardMemorialUtility.CanShowOtherUserMemorialEffect(/* … */);
        goto B7;

    B6:

    B7:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B8:
        return;
    }

    private void SetupLoginStatus(UserLoginStatus userLoginStatus)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B21;
        _ = UserLoginStatus.LoginStatus;
        // cmp w0, #7
        if (ArmCondition.HI) goto B27;
        // tst w8, w9
        if (ArmCondition.NE) goto B7;
        // tst w8, w9
        if (ArmCondition.EQ) goto B24;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        goto B15;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        goto B15;

    B24:
        // cmp w21, #6
        if (ArmCondition.NE) goto B27;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        goto B15;

    B27:
        if (w21 != 0) goto B13;

    B10:
        return;

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;

    B15:
        MasterDataManager.GetMasterConfigToFloat(/* … */);
        // fcmp s0, s1
        if (w8 == 0) goto B18;
        TimeUtility.GetCurrentTimestamp(/* … */);
        // cmp x0, x8
        if (ArmCondition.LE) goto B19;

    B17:
        return;

    B18:
        UnresolvedCall();
        TimeUtility.GetCurrentTimestamp(/* … */);
        // cmp x0, x8
        if (ArmCondition.GT) goto B17;

    B19:
        if (w21 == 0) goto B10;
        return;

    B21:
        UnresolvedCall();
    }

    private static bool ShouldShowOtherUserMemorialEffect(UserFriend data)
    {
        if (x0 == 0) goto B5;
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        TailCall(Sekai.CardMemorialUtility.CanShowOtherUserMemorialEffect);

    B4:
        return Result();

    B5:
        UnresolvedCall();
    }

    public string get_Comment()
    {
        return Result();
    }

    public HonorInfo[] get_HonorInfoes()
    {
        return Result();
    }

    public bool get_IsFavorite()
    {
        return Result();
    }

    public bool get_IsMysekaiOwnerAcceptVisitForFriend()
    {
        return Result();
    }

    public bool get_IsOtherUserMemorialAnimationEnabled()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w9 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B6;
        goto B7;

    B5:
        if ((w9 & (1UL << 0)) != 0) goto B7;

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public CardThumbnailViewDataBase get_LeaderCardInfo()
    {
        return Result();
    }

    public int get_LoginStatusSortFactor()
    {
        return Result();
    }

    public string get_Name()
    {
        return Result();
    }

    public long get_RegisterDate()
    {
        return Result();
    }

    public bool get_ShouldOverrideMemorialEffect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        return Result();
    }

    public UserFriend get_Source()
    {
        return Result();
    }

    public LoginStatus get_Status()
    {
        return Result();
    }

    public long get_UserId()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public void set_IsFavorite(bool value)
    {
        return;
    }

    public void set_IsMysekaiOwnerAcceptVisitForFriend(bool value)
    {
        return;
    }

    private void set_LoginStatusSortFactor(int value)
    {
        return;
    }

    private void set_RegisterDate(long value)
    {
        return;
    }

    public void set_Status(LoginStatus value)
    {
        return;
    }

}
