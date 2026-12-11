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
        if (x8 == 0) goto B53;
        if (x22 == 0) goto B40;
        UnresolvedCall();
        CallConstructor<CardThumbnailViewDataBase>(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B12;
        goto B25;

    B53:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B56;

    B54:
        goto B58;

    B40:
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
        // cmp x25, x10
        if (ArmCondition.GE) goto B26;
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        HonorUtility.TryFindUserHonorMission(/* … */);
        UnresolvedCall();
        CallConstructor<Honor.HonorInfo>(/* … */);
        if (x19 == 0) goto B25;
        if (x22 == 0) goto B45;
        UnresolvedCall();
        if (x0 == 0) goto B37;

    B45:
        // cmp x25, x8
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
        goto B55;

    B30:
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B25;
        if (w9 == 0) goto B36;
        UnresolvedCall();
        CallConstructor<PlayerFrameModel>(/* … */);

    B55:
        UnresolvedCall();
        if (x8 == 0) goto B54;

    B56:
        if (x0 == 0) goto B58;
        CardMemorialUtility.CanShowOtherUserMemorialEffect(/* … */);

    B58:
        return Result();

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

    public bool get_IsOtherUserMemorialAnimationEnabled()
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
