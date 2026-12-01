// Sekai.CharacterArchive.CharacterArchiveAchieveCell.ViewData
namespace Sekai.CharacterArchive;

class CharacterArchiveAchieveCell.ViewData
{
    public ViewData(int characterId, CharacterMissionType missionType)
    {
        // Generated implementations: 4, 164 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B41;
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B41:
        UnresolvedCall();
        CallConstructor<CharacterArchive.CharacterArchiveAchieveCell.ViewData.<>c__DisplayClass32_0>(/* … */);
        if (x22 == 0) goto B28;
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CharacterArchive.CharacterArchiveAchieveCell.ViewData.GetDisplayCharacterMissionType(/* … */);
        // cmp w0, w8
        CharacterArchiveMissionUtility.GetCharacterMissions(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.Enum.ToString(/* … */);
        if (x23 == 0) goto B28;
        UserDataManager.GetCharacterMission(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;
        CharacterArchiveMissionUtility.GetCharacterMissions(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.Enum.ToString(/* … */);
        if (x24 == 0) goto B28;
        UserDataManager.GetCharacterMission(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        UserDataManager.GetCharacterMissionStatusAll(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 == 0) goto B33;
        if (x1 != 0) goto B13;
        goto B34;

    B33:
        UnresolvedCall();
        if (x1 != 0) goto B13;

    B34:
        if (w10 != 0) goto B36;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B13:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B38;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 != 0) goto B17;
        goto B28;

    B38:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B28;

    B17:
        if (x0 == 0) goto B28;
        MasterDataManager.GetCharacterMissionV2ParameterGroup(/* … */);
        if (x8 == 0) goto B40;
        CharacterArchive.CharacterArchiveAchieveCell.ViewData.CalcTotalExMissionAdditionPoint(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B25;

    B20:
        if (x8 == 0) goto B28;
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B28;
        LocalCharacterMissionDisplayStatusDataExtensions.GetLastLastMissionDisplayStatus(/* … */);
        LocalCharacterMissionDisplayStatusDataExtensions.GetDisplayStatus(/* … */);
        CharacterArchive.CharacterArchiveAchieveCell.ViewData.GetNormalCurrentParamGroup(/* … */);
        if (x0 != 0) goto B26;

    B23:
        goto B27;

    B40:
        CharacterArchive.CharacterArchiveAchieveCell.ViewData.CalcTotalExMissionAdditionPoint(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B25:
        CharacterArchive.CharacterArchiveAchieveCell.ViewData.GetNormalCurrentParamGroup(/* … */);
        if (x0 == 0) goto B23;

    B26:

    B27:
        return Result();

    B28:
        UnresolvedCall();
    }

    private int CalcTotalExMissionAdditionPoint(int nextExMissionSeq, List<MasterCharacterMissionV2ParameterGroup> exMissionParameterGroups, int progress)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B15;

    B5:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B20;
        // cmp w27, w20

    B8:
        // cmp w27, w8
        if (ArmCondition.GE) goto B13;
        // cmp w28, w27
        if (ArmCondition.EQ) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 != 0) goto B8;
        goto B20;

    B13:
        // cmp w23, w8
        if (ArmCondition.LT) goto B5;
        goto B16;

    B15:

    B16:
        ImprovedLinq.Last<__Il2CppFullySharedGenericType>(/* … */);
        if (ArmCondition.LE) goto B19;
        if (x9 == 0) goto B20;

    B19:
        return Result();

    B20:
        UnresolvedCall();
    }

    private static CharacterMissionType GetDisplayCharacterMissionType(int characterId, CharacterMissionType baseMissionType)
    {
        // Generated implementations: 2, 108 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B14;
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

    B14:
        UnresolvedCall();
        CallConstructor<CharacterArchive.CharacterArchiveAchieveCell.ViewData.<>c__DisplayClass33_0>(/* … */);
        if (x20 == 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterCharacterMissionV2ExAll(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        MasterDataManager.GetCharacterMissionV2Map(/* … */);
        if (x0 == 0) goto B13;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        UserDataManager.GetCharacterMission(/* … */);
        if (x0 != 0) goto B11;
        CharacterArchiveMissionUtility.IsAllMissionCleared(/* … */);
        if (w0 == 0) goto B12;

    B11:

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    private ViewMode GetLocalDisplaySetting(int characterId, int characterMissionV2Id)
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B2;
        LocalCharacterMissionDisplayStatusDataExtensions.GetLastLastMissionDisplayStatus(/* … */);
        TailCall(Sekai.LocalCharacterMissionDisplayStatusDataExtensions.GetDisplayStatus);

    B2:
        UnresolvedCall();
    }

    private MasterCharacterMissionV2ParameterGroup GetNormalCurrentParamGroup()
    {
        // Generated implementations: 1, 68 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // cmp w8, #0
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        MasterDataManager.GetCharacterMissionV2ParameterGroup(/* … */);
        // cmp w8, #0
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B8;
        return Result();

    B7:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        goto B9;

    B8:
        ImprovedLinq.Last<__Il2CppFullySharedGenericType>(/* … */);

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public bool IsExMission()
    {
        TailCall(Sekai.CharacterArchiveMissionUtility.IsExMissionByMissionType);
    }

    public bool get_CouldTryExMission()
    {
        return Result();
    }

    public CharacterMissionType get_CurrentCharacterMissionType()
    {
        // cmp w8, #0
        return Result();
    }

    public MasterCharacterMissionV2 get_CurrentMasterCharacterMission()
    {
        // cmp w8, #0
        return Result();
    }

    public UserCharacterMissionV2 get_CurrentUserCharacterMission()
    {
        // cmp w8, #0
        return Result();
    }

    public MasterCharacterMissionV2 get_MasterExCharacterMission()
    {
        return Result();
    }

    public int get_NextMissionSeq()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public int get_NormalMissionSeq()
    {
        return Result();
    }

    public int get_TotalExMissionAdditionPoint()
    {
        return Result();
    }

    public UserCharacterMissionV2 get_UserExCharacterMission()
    {
        return Result();
    }

    private void set_CouldTryExMission(bool value)
    {
        return;
    }

}
