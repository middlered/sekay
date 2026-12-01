// Sekai.Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility
namespace Sekai.Mysekai.MysekaiHousingCompetition;

class MysekaiHousingCompetitionUtility
{
    public static UniTask<SubmitInfoData> CreateSubmittedInfoData(int mysekaiHousingCompetitionId, CancellationToken ct)
    {
        // Async MoveNext: 1420 bytes, 72 blocks, 22 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.SubmitInfoData..ctor x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.SubmitInfoData.CreateEmpty x2
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.SubmitThumbnailTextureLoader..ctor x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.SubmitThumbnailTextureLoader.ExecuteAsync x1
        // Async call: Sekai.UserMysekaiHousingCompetitionDataModel..ctor x1
        // Async call: Sekai.UserMysekaiHousingCompetitionDataModel.get_Comment x1
        // Async call: Sekai.UserMysekaiHousingCompetitionDataModel.get_IsValid x1
        // Async call: Sekai.UserMysekaiHousingCompetitionDataModel.get_Name x1
        // Async call: Sekai.UserMysekaiHousingCompetitionDataModel.get_SearchId x1
        // Async call: Sekai.UserMysekaiHousingCompetitionDataModel.get_ThumbnailPath x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 1512 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static string GetBackgroundImageAssetbundleFileName(int mysekaiHousingCompetitionId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.GetMysekaiHousingCompetition(/* … */);
        if (x0 == 0) goto B5;
        if (x0 == 0) goto B5;
        return Result();

    B5:
        return Result();
    }

    public static IEnumerable<MasterMysekaiHousingCompetition> GetCurrentMysekaiHousingCompetitions()
    {
        // Generated implementations: 1, 136 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        MasterDataManager.GetMysekaiHousingCompetitionList(/* … */);
        if (x0 == 0) goto B12;
        if (w9 == 0) goto B26;
        if (x19 == 0) goto B27;

    B25:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B12;

    B7:
        return Result();

    B26:
        UnresolvedCall();
        if (x19 != 0) goto B25;

    B27:
        if (w10 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B7;

    B12:
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B14:
        if (w8 == 0) goto B20;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        return Result();

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B22:
        UnresolvedCall();
    }

    public static MasterMysekaiHousingCompetition GetMysekaiHousingCompetition(int mysekaiHousingCompetitionId)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMysekaiHousingCompetitionList(/* … */);
        if (x0 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public static string GetPeriodOnlyEndAt(int mysekaiHousingCompetitionId, string format)
    {
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B20:
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.GetMysekaiHousingCompetition(/* … */);
        if (x0 == 0) goto B14;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TimeUtility.TimestampToDateTime(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        System.DateTime.ToString(/* … */);
        if (x20 == 0) goto B15;
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B17;

    B10:
        if (w8 == 0) goto B16;
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        WordingManager.GetFormat(/* … */);
        return Result();

    B14:
        return Result();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static ReviewRestrictionInfo GetReviewRestrictionInfo(int mysekaiHousingCompetitionId, bool isReviewed)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w19 & (1UL << 0)) != 0) goto B8;
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.TryGetReviewRank(/* … */);
        if (x0 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        // cmp w8, w9
        return Result();

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public static int GetSearchIdLength()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.MasterDataManager.GetMasterConfigToInt);

    B4:
        UnresolvedCall();
    }

    public static string GetSubmitPeriodOnlyEndAt(int mysekaiHousingCompetitionId, string format)
    {
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B20:
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.GetMysekaiHousingCompetition(/* … */);
        if (x0 == 0) goto B14;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TimeUtility.TimestampToDateTime(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        System.DateTime.ToString(/* … */);
        if (x20 == 0) goto B15;
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B17;

    B10:
        if (w8 == 0) goto B16;
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        WordingManager.GetFormat(/* … */);
        return Result();

    B14:
        return Result();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static string GetSubmittablePeriod(int mysekaiHousingCompetitionId, string format)
    {
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B23:
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.GetMysekaiHousingCompetition(/* … */);
        if (x0 == 0) goto B17;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TimeUtility.TimestampToDateTime(/* … */);
        TimeUtility.TimestampToDateTime(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        System.DateTime.ToString(/* … */);
        if (x20 == 0) goto B20;
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B19;

    B10:
        if (w8 == 0) goto B18;
        UnresolvedCall();
        System.DateTime.ToString(/* … */);
        if (x0 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B19;

    B13:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B18;
        UnresolvedCall();
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        WordingManager.GetFormat(/* … */);
        return Result();

    B17:
        return Result();

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();

    B20:
        UnresolvedCall();
    }

    public static string GetTheme(int mysekaiHousingCompetitionId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.GetMysekaiHousingCompetition(/* … */);
        if (x0 == 0) goto B5;
        if (x0 == 0) goto B5;
        return Result();

    B5:
        return Result();
    }

    public static bool HasSubmitted(int mysekaiHousingCompetitionId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UserMysekaiHousingCompetitionDataModel>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Sekai.UserMysekaiHousingCompetitionDataModel.get_IsValid);

    B4:
        UnresolvedCall();
    }

    public static bool IsAnyCompetitionCurrentlyActive()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.GetCurrentMysekaiHousingCompetitions(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public static bool IsCapturing()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.GameStateManager.HasContext);

    B4:
        UnresolvedCall();
    }

    public static bool IsVisiting()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.GameStateManager.HasContext);

    B4:
        UnresolvedCall();
    }

    public static bool IsWithinSubmissionPeriod(int mysekaiHousingCompetitionId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.GetMysekaiHousingCompetition(/* … */);
        if (x0 == 0) goto B5;
        if (w8 == 0) goto B6;
        TailCall(Sekai.TimeUtility.IsWithinCurrentTime);

    B5:
        return Result();

    B6:
        UnresolvedCall();
        TailCall(Sekai.TimeUtility.IsWithinCurrentTime);
    }

    public static void ShowMysekaiHousingCompetition()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static void ShowMysekaiHousingCompetitionBackNumber()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private static MasterMysekaiHousingCompetitionReviewRank TryGetReviewRank(int mysekaiHousingCompetitionId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.GetMysekaiHousingCompetition(/* … */);
        if (x0 == 0) goto B12;
        if (w19 == 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMysekaiHousingCompetitionReviewRankList(/* … */);
        if (x0 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B8:
        if (x0 == 0) goto B13;
        // cmp w10, w19
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B8;

    B11:

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

}
