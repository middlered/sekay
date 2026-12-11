// Sekai.Dialog.ChangeCustomMusicScoreCell.ViewData
namespace Sekai.Dialog;

class ChangeCustomMusicScoreCell.ViewData
{
    private ViewData(bool isOfficialScore, string musicScoreId, string musicScoreName, long authorId, string authorName, MusicDifficulty musicDifficulty, MusicClearStatus clearStatus, int playLevel, bool isPlus = false)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static ChangeCustomMusicScoreCell.ViewData CreateData(UserCustomMusicScorePublishedResponse data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        if (x8 == 0) goto B11;
        _ = ApiData.UserCustomMusicScorePublishedResponse.ResolvedUserName;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();

    B6:
        Utility.UserDataUtility.IsOwnBlockedUser(/* … */);
        if (w0 == 0) goto B12;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        WordingManager.Get(/* … */);

    B12:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        ApiData.UserCustomMusicScorePublishedResponse.GetClearStatus(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B11:
        UnresolvedCall();
    }

    public static ChangeCustomMusicScoreCell.ViewData CreateOfficialData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
