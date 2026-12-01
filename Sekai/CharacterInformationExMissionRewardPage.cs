// Sekai.CharacterInformationExMissionRewardPage
namespace Sekai;

class CharacterInformationExMissionRewardPage
{
    public CharacterInformationExMissionRewardPage()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void CreateLeaderPlayRewardCells(int characterId)
    {
        CharacterInformationExMissionRewardPage.CreateRewardCells(/* … */);
        TailCall(Sekai.CharacterInformationExMissionRewardPage.ScrollToCurrentPosition);
    }

    private void CreateRewardCell(Transform targetTransform, MasterCharacterMissionV2ParameterGroup masterParam, bool shouldShowGetIcon, int seq, MasterCharacterMissionV2 masterCharacterMission, bool isLastCell = false)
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
        if (x20 == 0) goto B14;
        CharacterArchiveMissionUtility.GetRewardUserResource(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.Instantiate<object>(/* … */);
        // cmp w24, #0
        UnresolvedCall();
        UnresolvedCall();
        if (x25 == 0) goto B14;
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B16;

    B8:
        if (w8 == 0) goto B15;
        UnresolvedCall();
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        WordingManager.GetFormat(/* … */);
        if (x8 == 0) goto B14;
        CharacterArchiveMissionUtility.ReplaceMissionSentence(/* … */);
        CharacterArchiveMissionUtility.GetRewardUserResource(/* … */);
        if (x22 == 0) goto B14;
        ExMissionRewardInformationCell.Setup(/* … */);
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
    }

    private int CreateRewardCells(List<MasterCharacterMissionV2ParameterGroup> exMissionParameterGroups, int exMissionSeq, Transform targetTransform, MasterCharacterMissionV2 masterCharacterMission)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B14;
        // cmp w1, #1
        if (ArmCondition.LT) goto B11;
        goto B6;

    B5:
        // cmp w26, w1
        if (ArmCondition.GE) goto B12;

    B6:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B14;

    B8:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B14;
        // cmp w27, w8
        if (ArmCondition.GE) goto B5;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w27, w24
        CharacterInformationExMissionRewardPage.CreateRewardCell(/* … */);
        goto B8;

    B11:

    B12:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B14;
        CharacterInformationExMissionRewardPage.CreateRewardCell(/* … */);
        return Result();

    B14:
        UnresolvedCall();
    }

    private int CreateRewardCells(int characterId, CharacterMissionType targetMissionType, Transform targetTransform)
    {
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B21;
        CharacterArchiveMissionUtility.GetCharacterMissions(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B27;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        MasterDataManager.GetCharacterMissionV2ParameterGroup(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        UserDataManager.GetCharacterMissionStatusAll(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        if (x1 != 0) goto B26;
        if (w9 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B26:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B20;
        if (x20 == 0) goto B21;

    B15:
        CharacterInformationExMissionRewardPage.CreateRewardCells(/* … */);
        goto B19;

    B27:
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w9 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnityEngine.Debug.LogError(/* … */);

    B19:
        return Result();

    B20:
        if (x20 != 0) goto B15;

    B21:
        UnresolvedCall();
    }

    private void CreateWaitingRoomRewardCells(int characterId)
    {
        CharacterInformationExMissionRewardPage.CreateRewardCells(/* … */);
        TailCall(Sekai.CharacterInformationExMissionRewardPage.ScrollToCurrentPosition);
    }

    private void OnSelectTab(int tabIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Type.GetTypeFromHandle(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B8;
        System.Enum.IsDefined(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;

    B6:
        if (x0 != 0) goto B12;
        goto B16;

    B8:
        UnresolvedCall();
        System.Enum.IsDefined(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B17:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnityEngine.Debug.LogError(/* … */);
        if (x0 == 0) goto B16;

    B12:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        // cmp w20, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        // cmp w20, #1
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

    private void ScrollToCurrentPosition(Transform targetTransform, VerticalLayoutGroup targetLayout, int completeCount)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x19 != 0) goto B6;
        goto B7;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x19 == 0) goto B7;

    B6:
        // cmp x8, x1
        if (ArmCondition.NE) goto B21;

    B7:
        UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(/* … */);
        // cmp w20, #1
        if (ArmCondition.LT) goto B11;
        if (x21 == 0) goto B22;
        // cmp w20, #1
        if (ArmCondition.NE) goto B12;
        goto B15;

    B11:
        goto B17;

    B12:

    B13:
        if (ArmCondition.NE) goto B13;
        // cmp w8, w20
        if (ArmCondition.EQ) goto B17;

    B15:

    B16:
        if (ArmCondition.NE) goto B16;

    B17:
        if (x19 == 0) goto B22;
        // cmp x8, x1
        if (ArmCondition.NE) goto B21;
        _ = UnityEngine.RectTransform.anchoredPosition;
        // cmp x8, x1
        if (ArmCondition.NE) goto B21;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
    }

    public void Setup(int characterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CharacterInformationExMissionRewardPage.CreateRewardCells(/* … */);
        CharacterInformationExMissionRewardPage.ScrollToCurrentPosition(/* … */);
        CharacterInformationExMissionRewardPage.CreateRewardCells(/* … */);
        CharacterInformationExMissionRewardPage.ScrollToCurrentPosition(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B5;
        UI.UIPartsTabGroup.Setup(/* … */);
        TailCall(Sekai.CharacterInformationExMissionRewardPage.OnSelectTab);

    B5:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 3.
}
