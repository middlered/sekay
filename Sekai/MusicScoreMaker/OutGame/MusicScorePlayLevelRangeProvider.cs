// Sekai.MusicScoreMaker.OutGame.MusicScorePlayLevelRangeProvider
namespace Sekai.MusicScoreMaker.OutGame;

class MusicScorePlayLevelRangeProvider
{
    public MusicScorePlayLevelRangeProvider()
    {
        TailCall(System.Object..ctor);
    }

    private static MasterCustomMusicScoreDifficultyPlayLevel FindDifficultyEntry(MusicDifficulty difficulty)
    {
        // Generated implementations: 1, 368 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterCustomMusicScoreDifficultyPlayLevels(/* … */);
        if (x0 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    public ValueTuple<int, int> GetPlayLevelRange(MusicDifficulty difficulty)
    {
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B30:
        if (w19 == 0) goto B32;
        MusicScoreMaker.OutGame.MusicScorePlayLevelRangeProvider.FindDifficultyEntry(/* … */);
        if (x0 == 0) goto B33;
        goto B34;

    B32:
        MusicScoreMaker.OutGame.MusicScorePlayLevelRangeProvider.GetPlayLevelRangeForAll(/* … */);
        return Result();

    B33:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B23;
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B16:
        if (w8 == 0) goto B25;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.LogUtility.LogError(/* … */);

    B34:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;
    }

    private ValueTuple<int, int> GetPlayLevelRangeForAll()
    {
        // Generated implementations: 2, 48 bytes total.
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        MasterDataManager.GetMasterCustomMusicScoreDifficultyPlayLevels(/* … */);
        if (x0 == 0) goto B13;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B14;

    B5:
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B7:
        if (w8 == 0) goto B19;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.LogUtility.LogError(/* … */);
        goto B33;

    B13:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B5;

    B14:
        if (w8 == 0) goto B21;
        if (x20 != 0) goto B25;
        goto B22;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B21:
        UnresolvedCall();
        if (x20 != 0) goto B25;

    B22:
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B25:
        System.Linq.Enumerable.Min<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B28;
        if (x21 != 0) goto B32;
        goto B29;

    B28:
        UnresolvedCall();
        if (x21 != 0) goto B32;

    B29:
        if (w9 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B32:
        System.Linq.Enumerable.Max<__Il2CppFullySharedGenericType>(/* … */);

    B33:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B34:
        UnresolvedCall();
    }

    public bool IsPlusAllowed(MusicDifficulty difficulty, int playLevel)
    {
        MusicScoreMaker.OutGame.MusicScorePlayLevelRangeProvider.FindDifficultyEntry(/* … */);
        if (x0 == 0) goto B3;
        // cmp w8, w19
        if (ArmCondition.NE) goto B4;
        return Result();

    B3:
        return Result();

    B4:
        return Result();
    }

}
