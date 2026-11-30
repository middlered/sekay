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
        if (x8 == 0) goto B15;
        if (x21 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<CardThumbnailViewDataBase>(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B17;
        goto B29;

    B15:
        UnresolvedCall();
        UnresolvedCall();
        goto B39;

    B16:
        UnresolvedCall();
        if (x8 == 0) goto B29;

    B17:
        if (x8 == 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B29;

    B20:
        if (x9 == 0) goto B29;
        // cmp x19, x10
        if (ArmCondition.GE) goto B30;
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        HonorUtility.TryFindUserHonorMission(/* … */);
        UnresolvedCall();
        CallConstructor<Honor.HonorInfo>(/* … */);
        if (x27 == 0) goto B29;
        if (x22 == 0) goto B27;
        UnresolvedCall();
        if (x0 == 0) goto B41;

    B27:
        // cmp x19, x8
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
        goto B39;

    B34:
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B29;
        if (w9 == 0) goto B40;
        if (x8 == 0) goto B29;
        UnresolvedCall();
        CallConstructor<PlayerFrameModel>(/* … */);

    B39:
        TailCall(Unresolved);

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();
        UnresolvedCall();
    }

    public FriendViewData(string name, string comment, bool isFavorite, LoginStatus status, long registerDate, int playerFrameId = 0, CardThumbnailViewDataBase leaderCardInfo, HonorInfo[] honorInfoes)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B9;
        if (x8 == 0) goto B10;
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B5:
        if (w8 == 0) goto B12;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B7:
        UnresolvedCall();

    B8:

    B9:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<PlayerFrameModel>(/* … */);
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B7;
        goto B8;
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
        if (ArmCondition.HI) goto B11;
        TailJumpIndirect(x10);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        goto B15;

    B10:
        return;

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        goto B15;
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
