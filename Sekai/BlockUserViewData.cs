// Sekai.BlockUserViewData
namespace Sekai;

class BlockUserViewData
{
    public BlockUserViewData(UserBlockData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B33;
        if (x8 == 0) goto B33;
        UnresolvedCall();
        if (x8 == 0) goto B33;
        if (x8 == 0) goto B33;
        UnresolvedCall();
        if (x8 == 0) goto B33;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B41;
        goto B10;

    B41:
        UnresolvedCall();
        CallConstructor<CardViewDataBase>(/* … */);

    B10:
        UnresolvedCall();
        if (x8 == 0) goto B33;
        CardMemorialUtility.CanShowOtherUserMemorialEffect(/* … */);
        if (x8 == 0) goto B33;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if (x8 == 0) goto B29;
        if ((w8 & (1UL << 0)) == 0) goto B30;

    B14:
        if (w8 == 0) goto B31;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        goto B20;

    B18:
        if (x8 == 0) goto B33;

    B20:
        UnresolvedCall();
        if (x8 == 0) goto B33;
        UnresolvedCall();
        if (x8 == 0) goto B33;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<PlayerFrameModel>(/* … */);
        goto B40;

    B24:
        if (x8 == 0) goto B33;
        if (x8 == 0) goto B33;
        if (w9 == 0) goto B34;
        UnresolvedCall();
        CallConstructor<PlayerFrameModel>(/* … */);

    B40:
        TailCall(Unresolved);

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B30:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();
    }

    public string get_Comment()
    {
        return Result();
    }

    public UserProfileHonor[] get_HonorInfoes()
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

    public string get_Name()
    {
        return Result();
    }

    public PlayerFrameModel get_PlayerFrameModel()
    {
        return Result();
    }

    public UserHonorMission[] get_UserHonorMissions()
    {
        return Result();
    }

    public long get_UserId()
    {
        return Result();
    }

}
