// Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreCreatorInfoData
namespace Sekai.MusicScoreMaker.OutGame.Search.Category.Content;

class MusicScoreCreatorInfoData
{
    public MusicScoreCreatorInfoData(long creatorUserId, UserFriendProfile profile, int createdMusicScoreCount, int totalFavoriteCount)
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
        if (x22 == 0) goto B16;
        UnresolvedCall();
        if (x24 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<CardThumbnailViewDataBase>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        if (x8 == 0) goto B16;
        // cmp x8, x23
        if (ArmCondition.EQ) goto B5;
        CardMemorialUtility.CanShowOtherUserMemorialEffect(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B5:
        if (x8 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B16;

    B8:
        // cmp x27, x9
        if (ArmCondition.GE) goto B23;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        HonorUtility.TryFindUserHonorMission(/* … */);
        UnresolvedCall();
        CallConstructor<Honor.HonorInfo>(/* … */);
        if (x21 == 0) goto B16;
        if (x24 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B29;

    B14:
        // cmp x27, x8
        if (ArmCondition.HS) goto B28;
        UnresolvedCall();
        if (x8 != 0) goto B8;

    B16:
        UnresolvedCall();

    B17:
        if (x8 == 0) goto B24;
        if ((w8 & (1UL << 0)) == 0) goto B25;

    B19:
        if (w8 == 0) goto B26;

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();

    B23:
        return Result();

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
    }

    public HonorInfo[] get_HonorInfos()
    {
        return Result();
    }

    public Nullable<bool> get_IsOtherUserMemorialAnimationEnabled()
    {
        return Result();
    }

    public CardThumbnailViewDataBase get_LeaderCardInfo()
    {
        return Result();
    }

    public string get_RawName()
    {
        return Result();
    }

}
