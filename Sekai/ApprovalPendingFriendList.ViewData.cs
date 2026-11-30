// Sekai.ApprovalPendingFriendList.ViewData
namespace Sekai;

class ApprovalPendingFriendList.ViewData
{
    public ViewData(UserFriend data)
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
        if (x20 == 0) goto B25;
        if (x8 == 0) goto B5;
        if (x1 != 0) goto B6;

    B5:

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if (x21 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<CardThumbnailViewDataBase>(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B12;
        goto B25;

    B10:
        UnresolvedCall();
        UnresolvedCall();
        goto B35;

    B11:
        UnresolvedCall();
        if (x8 == 0) goto B25;

    B12:
        if (x9 == 0) goto B27;
        if (x8 == 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B25;

    B16:
        if (x9 == 0) goto B25;
        // cmp x19, x10
        if (ArmCondition.GE) goto B26;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        HonorUtility.TryFindUserHonorMission(/* … */);
        UnresolvedCall();
        CallConstructor<Honor.HonorInfo>(/* … */);
        if (x27 == 0) goto B25;
        if (x22 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B37;

    B23:
        // cmp x19, x8
        if (ArmCondition.HS) goto B36;
        UnresolvedCall();
        if (x8 != 0) goto B16;

    B25:
        UnresolvedCall();

    B26:
        goto B28;

    B27:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B25;

    B28:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        UnresolvedCall();
        CallConstructor<PlayerFrameModel>(/* … */);
        goto B35;

    B30:
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B25;
        if (w9 == 0) goto B36;
        if (x8 == 0) goto B25;
        UnresolvedCall();
        CallConstructor<PlayerFrameModel>(/* … */);

    B35:
        TailCall(Unresolved);

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
    }

    public ViewData(string name, string message)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public HonorInfo[] get_HonorInfoes()
    {
        return Result();
    }

    public CardThumbnailViewDataBase get_LeaderCardInfo()
    {
        return Result();
    }

    public string get_Message()
    {
        return Result();
    }

    public string get_Name()
    {
        return Result();
    }

    public UserFriend get_Source()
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

}
