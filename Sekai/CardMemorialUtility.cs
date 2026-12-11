// Sekai.CardMemorialUtility
namespace Sekai;

class CardMemorialUtility
{
    public static bool AreAllMissionsCompleted(MasterCardMemorialization cardMemorialization)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B12;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterCardMemorializationMissions(/* … */);
        if (x0 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B7:
        CardMemorialUtility.GetMissionProgress(/* … */);
        if (x21 == 0) goto B12;
        // cmp w0, w8
        if (ArmCondition.LT) goto B11;
        // cmp w22, w8
        if (ArmCondition.LT) goto B7;

    B10:

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    public static bool CanPlayMemorialAnimation(bool shouldPlayMemorialAnimation, bool isOtherUser)
    {
        if (w0 == 0) goto B4;
        if (w1 == 0) goto B4;
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.ApplicationLocalSettings.get_PlayOtherUserMemorialAnimation);

    B4:
        return Result();

    B5:
        UnresolvedCall();
    }

    public static bool CanPlayMemorialAnimation(bool shouldPlayMemorialAnimation, string userId)
    {
        CardMemorialUtility.IsOtherUser(/* … */);
        if (w0 == 0) goto B4;
        if (w19 == 0) goto B4;
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.ApplicationLocalSettings.get_PlayOtherUserMemorialAnimation);

    B4:
        return Result();

    B5:
        UnresolvedCall();
    }

    public static bool CanShowOtherUserMemorialEffect()
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.ApplicationLocalSettings.get_PlayOtherUserMemorialAnimation);

    B2:
        UnresolvedCall();
    }

    public static bool CanShowOtherUserMemorialEffect(UserCard userCard, UserCardMemorialization memorialization)
    {
        if (x0 == 0) goto B3;
        CardMemorialUtility.IsAfterTrainingIllust(/* … */);
        if (w0 == 0) goto B3;
        TailCall(Sekai.CardMemorialUtility.CanShowOtherUserMemorialEffect);

    B3:
        return Result();
    }

    public static bool CanShowOtherUserMemorialEffect(int cardId, UserCardMemorialization memorialization)
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B10;
        _ = ApplicationLocalSettings.PlayOtherUserMemorialAnimation;
        if (w0 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x19 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterCardMemorialization(/* … */);
        if (x0 == 0) goto B9;
        // cmp w8, w9
        if (ArmCondition.NE) goto B9;
        return Result();

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public static bool CanShowOtherUserMemorialEffect(int cardId, UserCardMemorialization[] memorializations)
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B17;
        _ = ApplicationLocalSettings.PlayOtherUserMemorialAnimation;
        if (x19 == 0) goto B15;
        if (w8 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.LT) goto B16;
        goto B7;

    B5:

    B6:
        // cmp x22, x9
        if (ArmCondition.GE) goto B16;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x26 == 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        MasterDataManager.GetMasterCardMemorialization(/* … */);
        if (x0 == 0) goto B6;
        // cmp w9, w10
        if (ArmCondition.NE) goto B6;
        if ((w9 & (1UL << 0)) == 0) goto B6;

    B15:
        return Result();

    B16:
        return Result();

    B17:
        UnresolvedCall();
    }

    public static bool CanShowSyncedMemorialEffect(CardViewDataBase viewData, bool shouldPlayMemorialAnimation, string userId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        _ = CardViewDataBase.FileSuffixName;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B5:
        return Result();

    B6:
        CardMemorialUtility.IsOtherUser(/* … */);
        if (w0 == 0) goto B5;
        if (w19 == 0) goto B5;
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B10;
        TailCall(Sekai.ApplicationLocalSettings.get_PlayOtherUserMemorialAnimation);

    B10:
        UnresolvedCall();
    }

    public static bool ExistCardMemorialization(SuiteMaster masterDataAll, int cardId)
    {
        if (x0 == 0) goto B8;
        if (x8 == 0) goto B7;
        if (ArmCondition.LT) goto B7;

    B4:
        if (x10 == 0) goto B8;
        // cmp w10, w1
        // ccmp w9, #0, #4, ne
        if (ArmCondition.NE) goto B4;
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public static CardMemorialDisplayState GetCurrentDisplayState(int cardId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterCardMemorialization(/* … */);
        if (x0 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        UserDataManager.GetUserCardMemorialization(/* … */);
        if (x0 == 0) goto B8;

    B7:
        return Result();

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        // cmp x20, #1
        if (ArmCondition.LT) goto B13;
        if (w8 == 0) goto B16;
        TimeUtility.IsPassedCurrentTime(/* … */);
        if (w0 == 0) goto B17;

    B13:
        CardMemorialUtility.HasTermLimitedMission(/* … */);
        if (w0 == 0) goto B15;
        CardMemorialUtility.IsAllTermLimitedMissionInPeriodOrCompleted(/* … */);
        if (w0 == 0) goto B18;

    B15:
        return Result();

    B16:
        UnresolvedCall();
        TimeUtility.IsPassedCurrentTime(/* … */);
        if (w0 != 0) goto B13;

    B17:
        return Result();

    B18:
        return Result();

    B19:
        UnresolvedCall();
    }

    public static CardMemorialDisplayState GetDisplayState(MasterCardMemorialization cardMemorialMaster, bool isMemorialized)
    {
        // cmp x0, #0
        if (x19 == 0) goto B10;
        if ((w1 & (1UL << 0)) != 0) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        // cmp x20, #1
        if (ArmCondition.LT) goto B7;
        if (w8 == 0) goto B11;
        TimeUtility.IsPassedCurrentTime(/* … */);
        if (w0 == 0) goto B12;

    B7:
        CardMemorialUtility.HasTermLimitedMission(/* … */);
        if (w0 == 0) goto B9;
        CardMemorialUtility.IsAllTermLimitedMissionInPeriodOrCompleted(/* … */);
        if (w0 == 0) goto B13;

    B9:

    B10:
        return Result();

    B11:
        UnresolvedCall();
        TimeUtility.IsPassedCurrentTime(/* … */);
        if (w0 != 0) goto B7;

    B12:
        return Result();

    B13:
        return Result();
    }

    public static Nullable<long> GetMissionDeadline(MasterEvent masterEvent, MasterCardMemorializationMission mission)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        ApiData.MasterCardMemorializationMission.HasTermLimited(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        _ = ApiData.MasterCardMemorializationMission.MissionType;
        // cmp w0, #2
        if (ArmCondition.NE) goto B8;
        if (x19 == 0) goto B11;
        goto B10;

    B7:
        return Result();

    B8:
        if (x19 == 0) goto B11;

    B10:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        return Result();

    B11:
        UnresolvedCall();
    }

    public static int GetMissionProgress(int cardId, MasterCardMemorializationMission mission)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B17;
        _ = ApiData.MasterCardMemorializationMission.MissionType;
        // cmp w0, #4
        if (ArmCondition.EQ) goto B13;
        // cmp w0, #3
        if (ArmCondition.EQ) goto B10;
        // cmp w0, #2
        if (ArmCondition.NE) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        UserDataManager.GetHonor(/* … */);
        if (x0 == 0) goto B9;

    B9:
        return Result();

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        UserDataManager.GetCard(/* … */);
        if (x0 == 0) goto B9;
        return Result();

    B13:
        TailCall(Sekai.CardMemorialUtility.GetReadCardEpisodeCount);

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        UserDataManager.GetUserCardMemorializationMission(/* … */);
        if (x0 == 0) goto B9;
        return Result();

    B17:
        UnresolvedCall();
    }

    public static Nullable<long> GetNextDisplayStateChangeAt(MasterCardMemorialization cardMemorialMaster, bool isMemorialized)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B18;
        if (w20 != 0) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        // cmp x0, #1
        if (ArmCondition.LT) goto B9;
        if (w9 == 0) goto B36;
        TimeUtility.IsPassedCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B37;

    B9:
        CardMemorialUtility.HasTermLimitedMission(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;
        MasterDataManager.GetMasterEvent(/* … */);
        if (x0 == 0) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;
        MasterDataManager.GetMasterCardMemorializationMissions(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x21 == 0) goto B39;
        // cmp w8, #1
        if (ArmCondition.LT) goto B38;
        goto B22;

    B18:

    B19:
        return Result();

    B20:
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B21:
        // cmp x26, x8
        if (ArmCondition.GE) goto B38;

    B22:
        CardMemorialUtility.GetMissionDeadline(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B21;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (w8 == 0) goto B28;
        TimeUtility.IsPassedTime(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;
        goto B29;

    B28:
        UnresolvedCall();
        TimeUtility.IsPassedTime(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;

    B29:
        CardMemorialUtility.GetMissionProgress(/* … */);
        if (x23 == 0) goto B39;
        // cmp w0, w8
        if (ArmCondition.GE) goto B21;
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B20;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        // cmp x23, x8
        if (ArmCondition.LT) goto B20;
        goto B21;

    B36:
        UnresolvedCall();
        TimeUtility.IsPassedCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B37:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B19;

    B38:
        goto B19;

    B39:
        UnresolvedCall();
    }

    private static int GetReadCardEpisodeCount(int cardId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        UserDataManager.GetCard(/* … */);
        if (x0 == 0) goto B11;
        if (x20 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;
        goto B8;

    B7:
        // cmp x21, w8, sxtw
        if (ArmCondition.GE) goto B12;

    B8:
        if (x0 == 0) goto B7;
        _ = UserCardEpisode.IsAlreadyRead;
        goto B7;

    B10:
        return Result();

    B11:

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    public static bool HasEnoughStorageForMemorialAnimation(MasterCard masterCard)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleNames.GetEffectMemorialBundleName(/* … */);
        if (x20 == 0) goto B9;
        UnresolvedCall();
        if (x19 == 0) goto B9;
        AssetBundleNames.GetEffectMemorialCardBundleName(/* … */);
        UnresolvedCall();
        AssetBundleNames.GetMemorialCardHighQualitySizeName(/* … */);
        UnresolvedCall();
        AssetBundleNames.GetCardMemorialMovieInfoName(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        AssetBundleManager.GetRequiredDownloadSize(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        AssetBundleNames.GetMemorialCardHighQualitySizeName(/* … */);
        if (x21 == 0) goto B9;
        AssetBundleManager.GetServerBundleFileSize(/* … */);
        DeviceStorageUtility.GetAvailableBytes(/* … */);
        // cmn x0, #1
        // ccmp x0, x19, #0, ne
        return Result();

    B9:
        UnresolvedCall();
    }

    public static bool HasIncompleteTermLimitedMission(MasterCardMemorialization cardMemorialization)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B16;
        if (x0 == 0) goto B16;
        MasterDataManager.GetMasterCardMemorializationMissions(/* … */);
        if (x0 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.LT) goto B15;
        goto B8;

    B7:
        // cmp w22, w8
        if (ArmCondition.GE) goto B15;

    B8:
        if (x0 == 0) goto B16;
        ApiData.MasterCardMemorializationMission.HasTermLimited(/* … */);
        if (w0 == 0) goto B7;
        // cmp w22, w8
        if (ArmCondition.HS) goto B17;
        CardMemorialUtility.GetMissionProgress(/* … */);
        if (x21 == 0) goto B16;
        // cmp w0, w8
        if (ArmCondition.GE) goto B7;

    B14:
        return Result();

    B15:
        return Result();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
    }

    private static bool HasTermLimitedMission(MasterCardMemorialization cardMemorialMaster)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterCardMemorializationMissions(/* … */);
        if (x0 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;

    B8:
        if (x0 == 0) goto B13;
        ApiData.MasterCardMemorializationMission.HasTermLimited(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        // cmp w20, w8
        if (ArmCondition.LT) goto B8;

    B11:
        return Result();

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    private static bool IsAfterTrainingIllust(UserCard userCard)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B8;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B7;
        _ = MasterCard.IsOnlyAfterTraining;
        if ((w0 & (1UL << 0)) == 0) goto B7;
        return Result();

    B7:
        TailCall(System.String.op_Equality);

    B8:
        UnresolvedCall();
    }

    private static bool IsAllTermLimitedMissionInPeriodOrCompleted(MasterCardMemorialization cardMemorialMaster)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B19;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterCardMemorializationMissions(/* … */);
        if (x0 == 0) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterEvent(/* … */);
        if (x0 == 0) goto B18;
        if (w8 == 0) goto B10;
        TimeUtility.GetCurrentTimestamp(/* … */);
        // cmp w8, #1
        if (ArmCondition.GE) goto B11;
        goto B18;

    B10:
        UnresolvedCall();
        TimeUtility.GetCurrentTimestamp(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B18;

    B11:
        goto B13;

    B12:
        // cmp w24, w8
        if (ArmCondition.GE) goto B18;

    B13:
        if (x23 == 0) goto B19;
        ApiData.MasterCardMemorializationMission.HasTermLimited(/* … */);
        if (w0 == 0) goto B12;
        CardMemorialUtility.GetMissionProgress(/* … */);
        // cmp w0, w8
        if (ArmCondition.GE) goto B12;
        CardMemorialUtility.IsEventPeriodOver(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        return Result();

    B18:
        return Result();

    B19:
        UnresolvedCall();
    }

    public static bool IsAnimatedFromShared(int cardId, UserCardMemorialization memorialization)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterCardMemorialization(/* … */);
        if (x0 == 0) goto B7;
        // cmp w8, w9
        if (ArmCondition.NE) goto B7;
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public static bool IsAnimatedFromShared(int cardId, UserCardMemorialization[] memorializations)
    {
        if (x1 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;
        goto B5;

    B3:

    B4:
        // cmp x22, x9
        if (ArmCondition.GE) goto B13;

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x26 == 0) goto B3;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterCardMemorialization(/* … */);
        if (x0 == 0) goto B4;
        // cmp w9, w10
        if (ArmCondition.NE) goto B4;
        if ((w9 & (1UL << 0)) == 0) goto B4;
        return Result();

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    private static bool IsEventPeriodOver(MasterEvent masterEvent, long currentTime, MasterCardMemorializationMission mission)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CardMemorialUtility.GetMissionDeadline(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        TimeUtility.IsPassedTime(/* … */);
        return Result();

    B8:
        return Result();
    }

    public static bool IsMemorializeAllowed(MasterCardMemorialization cardMemorialMaster)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        if (w8 == 0) goto B5;
        TailCall(Sekai.TimeUtility.IsPassedCurrentTime);

    B5:
        UnresolvedCall();
        TailCall(Sekai.TimeUtility.IsPassedCurrentTime);

    B6:
        UnresolvedCall();
    }

    public static bool IsMissionCompleted(int cardId, MasterCardMemorializationMission mission)
    {
        CardMemorialUtility.GetMissionProgress(/* … */);
        if (x19 == 0) goto B2;
        // cmp w0, w8
        return Result();

    B2:
        UnresolvedCall();
    }

    private static bool IsOtherUser(string userId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return Result();

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        if (x8 == 0) goto B7;
        System.Int64.ToString(/* … */);
        System.String.op_Inequality(/* … */);
        return Result();

    B7:
        UnresolvedCall();
    }

    private static bool IsPublished(MasterCardMemorialization cardMemorialMaster)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        // cmp x19, #1
        if (ArmCondition.LT) goto B6;
        if (w8 == 0) goto B7;
        TailCall(Sekai.TimeUtility.IsPassedCurrentTime);

    B6:
        return Result();

    B7:
        UnresolvedCall();
        TailCall(Sekai.TimeUtility.IsPassedCurrentTime);

    B8:
        UnresolvedCall();
    }

    public static bool IsPublishedMemorializationFeature(long currentTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterConfigToString(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return Result();

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        TimeUtility.ConvertYYYYMMDDHHmmssToDateTime(/* … */);
        TimeUtility.DateTimeToTimestamp(/* … */);
        TailCall(Sekai.TimeUtility.IsPassedTime);

    B8:
        UnresolvedCall();
    }

    private static bool IsTermLimitedMissionAchievable(MasterCardMemorialization cardMemorialMaster)
    {
        CardMemorialUtility.HasTermLimitedMission(/* … */);
        if (w0 == 0) goto B2;
        TailCall(Sekai.CardMemorialUtility.IsAllTermLimitedMissionInPeriodOrCompleted);

    B2:
        return Result();
    }

    public static UniTask PlayCardMemorialAnimationAsync(MasterCard masterCard, Action onFinished, Action onPlaybackStarted)
    {
        // Async MoveNext: 2684 bytes, 157 blocks, 61 conditional branches.
        // Async call: CP.LogUtility.LogError x3
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: ImprovedLinq.First<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.MasterDataManager.GetMasterCardMemorializationsByCardId x1
        // Async call: Sekai.MemorialCard.CardMemorializedAnimationExecutor..ctor x1
        // Async call: Sekai.MemorialCard.CardMemorializedAnimationExecutor.Dispose x1
        // Async call: Sekai.MemorialCard.CardMemorializedAnimationExecutor.PlayAsync x1
        // Async call: Sekai.MemorialCard.CardMemorializedAnimationExecutor.SetupAsync x1
        // Async call: Sekai.MemorialCard.MemorializeCardInfo..ctor x1
        // Async call: Sekai.ScreenManager.GetLayerObject x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.String.Format x1
        // Async call: UnityEngine.GameObject.get_transform x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 2696 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static bool ShouldPlayMemorialAnimation(int cardId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterCardMemorialization(/* … */);
        if (x0 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        UserDataManager.GetUserCardMemorialization(/* … */);
        if (x0 == 0) goto B7;
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public static void ShowStorageShortageDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static UniTask<ValueTuple<bool, int>> TryLoadLoopStartFrameAsync(string assetBundleName, CancellationToken ct)
    {
        // Async MoveNext: 2592 bytes, 133 blocks, 46 conditional branches.
        // Async call: CP.LogUtility.LogError x4
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x7
        // Async call: Sekai.AssetBundleManager.CheckNeedsDownloadWithDependencies x1
        // Async call: Sekai.AssetManager.Dispose x4
        // Async call: Sekai.AssetManager.DownloadAssetBundleAsync x1
        // Async call: Sekai.AssetManager.LoadAssetBundle x1
        // Async call: System.String.Concat x3
        // Async call: System.String.Format x1
        // Async call: System.String.IsNullOrEmpty x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Async call: System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x6
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 2684 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
