// Sekai.UI.MusicSelectCellBase.ViewData
namespace Sekai.UI;

class MusicSelectCellBase.ViewData
{
    public ViewData()
    {
        TailCall(System.Object..ctor);
    }

    public MusicClearStatus GetClearStatus(MusicDifficulty difficulty)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp w8, #0
        // ccmp x0, #0, #4, ne
        if (ArmCondition.NE) goto B7;

    B4:
        if (x0 == 0) goto B6;
        MusicViewDataBase.GetClearStatus(/* … */);

    B6:
        return Result();

    B7:
        ApiData.UserCustomMusicScorePublishedResponse.GetClearStatus(/* … */);
        return Result();
    }

    public bool GetIsPlus(MusicDifficulty difficulty)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B12;

    B6:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B14;

    B11:
        return Result();

    B12:
        if (x0 == 0) goto B11;
        MusicViewDataBase.GetIsPlus(/* … */);
        return Result();

    B14:
        UnresolvedCall();
    }

    public int GetPlayLevel(MusicDifficulty difficulty)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp w0, #0
        // ccmp x8, #0, #4, ne
        if (ArmCondition.NE) goto B7;

    B4:
        if (x0 == 0) goto B6;
        MusicViewDataBase.GetPlayLevel(/* … */);

    B6:
        return Result();

    B7:
        return Result();
    }

    public bool HasSelectedCustomScore(MusicDifficulty difficulty)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B5;
        // cmp x8, #0

    B5:
        return Result();
    }

    public bool IsPreliminaryTournamentMusic()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        if (x0 == 0) goto B4;
        _ = MusicViewDataBase.MusicId;
        TailCall(Sekai.PreliminaryTournamentUtility.IsSpecifiedMusic);

    B3:
        return Result();

    B4:
        UnresolvedCall();
    }

    public int get_MusicId()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

}
