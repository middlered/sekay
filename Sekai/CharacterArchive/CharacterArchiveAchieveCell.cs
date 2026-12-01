// Sekai.CharacterArchive.CharacterArchiveAchieveCell
namespace Sekai.CharacterArchive;

class CharacterArchiveAchieveCell
{
    public CharacterArchiveAchieveCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private MasterCharacterMissionV2ParameterGroup GetNormalCurrentParamGroup(CharacterArchiveAchieveCell.ViewData viewData, List<MasterCharacterMissionV2ParameterGroup> paramGroup)
    {
        // Generated implementations: 1, 68 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<CharacterArchive.CharacterArchiveAchieveCell.<>c__DisplayClass38_0>(/* … */);
        if (x21 == 0) goto B10;
        UnresolvedCall();
        if (x8 == 0) goto B10;
        // cmp w9, #0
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

    private UserCharacterMissionV2Status GetUserCharacterMissionV2Status(CharacterArchiveAchieveCell.ViewData viewData, int seq)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B10;
        // cmp w8, #0
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        UserDataManager.GetCharacterMissionStatus(/* … */);
        if (x0 == 0) goto B7;
        return Result();

    B7:
        UnresolvedCall();
        CallConstructor<UserCharacterMissionV2Status>(/* … */);
        if (x21 == 0) goto B10;
        // cmp w8, #0
        if (x8 == 0) goto B10;
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        return Result();

    B10:
        UnresolvedCall();
    }

    public void Setup(CharacterArchiveAchieveCell.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        AssetManager.AbortDownload(/* … */);

    B6:
        if (x19 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // cmp w8, #0
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        MasterDataManager.GetCharacterMissionV2ParameterGroup(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B13;
        // cmp w8, #0
        if (x8 == 0) goto B19;
        UnresolvedCall();
        goto B23;

    B12:
        return;

    B13:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B16;
        if (w8 != 0) goto B17;
        TailCall(Sekai.CharacterArchive.CharacterArchiveAchieveCell.SetupNormalMission);

    B16:
        TailCall(Sekai.CharacterArchive.CharacterArchiveAchieveCell.SetupExMission);

    B17:
        UnresolvedCall();

    B23:
        System.String.Format(/* … */);
        if (w9 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnityEngine.Debug.LogError(/* … */);
        return;

    B19:
        UnresolvedCall();
    }

    private void SetupExChangeButton(bool couldTryExMission)
    {
        PaletteUtility.GetColor(/* … */);
        if (x21 == 0) goto B7;
        CallIndirect(x9);
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B7:
        UnresolvedCall();
    }

    private void SetupExMission(CharacterArchiveAchieveCell.ViewData viewData, List<MasterCharacterMissionV2ParameterGroup> paramGroups)
    {
        // Generated implementations: 4, 152 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B59;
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

    B59:
        UnresolvedCall();
        CallConstructor<CharacterArchive.CharacterArchiveAchieveCell.<>c__DisplayClass40_0>(/* … */);
        if (x20 == 0) goto B45;
        UnresolvedCall();
        if (x0 == 0) goto B45;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B45;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B45;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B45;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B45;
        UserDataManager.GetCharacterMissionStatusAll(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B49;
        UnresolvedCall();

    B49:
        if (x1 != 0) goto B52;
        if (w9 != 0) goto B51;
        UnresolvedCall();

    B51:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B52:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 == 0) goto B45;
        UnresolvedCall();
        if (x8 == 0) goto B45;
        if (x8 == 0) goto B26;
        if (w8 != 0) goto B53;

    B18:
        UnresolvedCall();

    B53:
        if (x1 != 0) goto B55;
        if (w9 != 0) goto B54;
        UnresolvedCall();

    B54:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B55:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x26 == 0) goto B28;
        if (x8 != 0) goto B29;
        goto B45;

    B26:
        if (w8 != 0) goto B53;
        goto B18;

    B28:
        if (x8 == 0) goto B45;

    B29:
        if (x9 != 0) goto B31;
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B45;

    B31:
        // cmp w9, #0
        if ((w8 & (1UL << 0)) != 0) goto B56;
        UnresolvedCall();

    B56:
        CharacterArchiveMissionUtility.GetMissionTitle(/* … */);
        if (w9 != 0) goto B58;
        UnresolvedCall();

    B58:
        WordingManager.Get(/* … */);
        if (x24 == 0) goto B45;
        CallIndirect(x9);
        if (x8 == 0) goto B45;
        // cmp w9, #0
        if (x8 == 0) goto B41;
        if (x26 == 0) goto B42;

    B39:
        CharacterArchive.CharacterArchiveAchieveCell.SetupExProgressGauge(/* … */);
        if (x8 != 0) goto B43;
        goto B45;

    B41:
        if (x26 != 0) goto B39;

    B42:
        CharacterArchive.CharacterArchiveAchieveCell.SetupExProgressGauge(/* … */);
        if (x8 == 0) goto B45;

    B43:
        CharacterArchive.CharacterArchiveAchieveCell.SetupExChangeButton(/* … */);
        CharacterArchive.CharacterArchiveAchieveCell.SetupExMissionLoopCount(/* … */);
        if (x8 == 0) goto B45;
        // cmp w9, #0
        CharacterArchive.CharacterArchiveAchieveCell.SetupRewardThumbnail(/* … */);
        CharacterArchive.CharacterArchiveAchieveCell.SetupExMissionText(/* … */);
        return;

    B45:
        UnresolvedCall();
    }

    private void SetupExMissionLoopCount(CharacterArchiveAchieveCell.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B16;
        if (x9 == 0) goto B5;
        goto B6;

    B5:

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B16;
        if (x0 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B18;

    B9:
        if (w8 == 0) goto B17;
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        WordingManager.GetFormat(/* … */);
        if (x20 == 0) goto B16;
        CallIndirect(x9);
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupExMissionText(CharacterArchiveAchieveCell.ViewData viewData, int progress, int requirement)
    {
        if (x1 == 0) goto B7;
        // cmp w8, #0
        if (x8 == 0) goto B7;
        CharacterArchiveMissionUtility.ReplaceMissionProgressSentence(/* … */);
        if (x22 == 0) goto B7;
        CallIndirect(x9);
        // cmp w8, #0
        if (x8 == 0) goto B7;
        CharacterArchiveMissionUtility.ReplaceMissionSentence(/* … */);
        if (x21 == 0) goto B7;
        CallIndirect(x9);
        PaletteUtility.GetColor(/* … */);
        if (x19 == 0) goto B7;
        TailJumpIndirect(x2);

    B7:
        UnresolvedCall();
    }

    private void SetupExProgressGauge(int progress, int requirement)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        PaletteUtility.GetColor(/* … */);
        if (x22 == 0) goto B10;
        CallIndirect(x9);
        PaletteUtility.GetColor(/* … */);
        if (x22 == 0) goto B10;
        CallIndirect(x9);
        PaletteUtility.GetColor(/* … */);
        if (x22 == 0) goto B10;
        CallIndirect(x9);
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B10;
        CallIndirect(x9);
        return;

    B10:
        UnresolvedCall();
    }

    private void SetupNormalChangeButton(bool couldTryExMission)
    {
        PaletteUtility.GetColor(/* … */);
        if (x21 == 0) goto B7;
        CallIndirect(x9);
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B7:
        UnresolvedCall();
    }

    private void SetupNormalMission(CharacterArchiveAchieveCell.ViewData viewData, List<MasterCharacterMissionV2ParameterGroup> paramGroup)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        CharacterArchive.CharacterArchiveAchieveCell.GetNormalCurrentParamGroup(/* … */);
        if (x0 == 0) goto B9;
        if (x20 != 0) goto B10;
        goto B22;

    B9:
        if (x20 == 0) goto B22;

    B10:
        // cmp w8, #0
        if (x8 == 0) goto B13;
        if (x24 != 0) goto B23;
        goto B22;

    B13:
        if (x24 == 0) goto B22;

    B23:
        // cmp w22, w8
        CharacterArchive.CharacterArchiveAchieveCell.GetUserCharacterMissionV2Status(/* … */);
        UnresolvedCall();
        // cmp w23, w21
        // cmp w8, #0
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        CharacterArchiveMissionUtility.GetMissionTitle(/* … */);
        if (w9 != 0) goto B26;
        UnresolvedCall();

    B26:
        WordingManager.Get(/* … */);
        if (x25 == 0) goto B22;
        CallIndirect(x9);
        CharacterArchive.CharacterArchiveAchieveCell.SetupNormalProgressGauge(/* … */);
        CharacterArchive.CharacterArchiveAchieveCell.SetupNormalChangeButton(/* … */);
        // cmp w8, #0
        CharacterArchive.CharacterArchiveAchieveCell.SetupRewardThumbnail(/* … */);
        CharacterArchive.CharacterArchiveAchieveCell.SetupNormalMissionText(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        TailCall(UnityEngine.GameObject.SetActive);

    B22:
        UnresolvedCall();
    }

    private void SetupNormalMissionText(CharacterArchiveAchieveCell.ViewData viewData, int progress, int requirement)
    {
        if (x1 == 0) goto B7;
        // cmp w8, #0
        if (x8 == 0) goto B7;
        CharacterArchiveMissionUtility.ReplaceMissionProgressSentence(/* … */);
        if (x22 == 0) goto B7;
        CallIndirect(x9);
        // cmp w8, #0
        if (x8 == 0) goto B7;
        CharacterArchiveMissionUtility.ReplaceMissionSentence(/* … */);
        if (x21 == 0) goto B7;
        CallIndirect(x9);
        PaletteUtility.GetColor(/* … */);
        if (x19 == 0) goto B7;
        TailJumpIndirect(x2);

    B7:
        UnresolvedCall();
    }

    private void SetupNormalProgressGauge(bool isLastMissionCleared, int progress, int requirement)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w23 == 0) goto B8;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x22 == 0) goto B19;
        CallIndirect(x9);
        if (x0 == 0) goto B19;
        goto B21;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x22 == 0) goto B19;
        CallIndirect(x9);
        if (x0 == 0) goto B19;

    B21:
        CallIndirect(x9);
        PaletteUtility.GetColor(/* … */);
        if (x22 == 0) goto B19;
        CallIndirect(x9);
        if (x0 == 0) goto B19;
        CallIndirect(x9);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B19;
        CallIndirect(x9);
        return;

    B19:
        UnresolvedCall();
    }

    private void SetupRewardThumbnail(MasterCharacterMissionV2 master, int seq)
    {
        // Generated implementations: 1, 12 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CharacterArchiveMissionUtility.GetNearestParameterGroupIfExMission(/* … */);
        if (x0 == 0) goto B8;
        CharacterArchiveMissionUtility.GetRewardUserResource(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B8;
        UIPartsItemThumbnail.Setup(/* … */);
        if (x20 == 0) goto B8;
        if (x0 == 0) goto B8;
        UIPartsThumbnail.SetQuantity(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.UIPartsThumbnail.set_VisibleInnerText);

    B8:
        UnresolvedCall();
    }

    private void SetupTitleText(CharacterMissionType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        CharacterArchiveMissionUtility.GetMissionTitle(/* … */);
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B6;
        TailJumpIndirect(x3);

    B6:
        UnresolvedCall();
    }

    public CustomBookButton get_Button()
    {
        return Result();
    }

    public CustomButton get_ChangeExMissionButton()
    {
        return Result();
    }

    private CharacterArchiveAchieveCell.ViewData get_Data()
    {
        return Result();
    }

    public CustomButton get_ExMissionPointPlusButton()
    {
        return Result();
    }

    public bool get_loadFinished()
    {
        return Result();
    }

    private void set_Data(CharacterArchiveAchieveCell.ViewData value)
    {
        TailCall(Unresolved);
    }

    private void set_loadFinished(bool value)
    {
        return;
    }

}
