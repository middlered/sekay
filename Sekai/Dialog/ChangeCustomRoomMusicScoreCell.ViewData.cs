// Sekai.Dialog.ChangeCustomRoomMusicScoreCell.ViewData
namespace Sekai.Dialog;

class ChangeCustomRoomMusicScoreCell.ViewData
{
    private ViewData(bool isOfficialScore, string musicScoreId, string musicScoreName, string authorName, MusicDifficulty musicDifficulty, MusicClearStatus clearStatus, int playLevel, int playerIndex, bool isMyScore, bool showsClearStatus, bool isPlus = false)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static ChangeCustomRoomMusicScoreCell.ViewData CreateData(UserCustomMusicScorePublishedResponse data, long myUserId, int playerIndex, bool showsClearStatus)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B11;
        if (x8 == 0) goto B11;
        _ = ApiData.UserCustomMusicScorePublishedResponse.ResolvedUserName;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();

    B12:
        Utility.UserDataUtility.IsOwnBlockedUser(/* … */);
        if (w0 == 0) goto B13;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        WordingManager.Get(/* … */);

    B13:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        ApiData.UserCustomMusicScorePublishedResponse.GetClearStatus(/* … */);
        UnresolvedCall();
        // cmp x20, x21
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B11:
        UnresolvedCall();
    }

    public static ChangeCustomRoomMusicScoreCell.ViewData CreateOfficialData()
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
