// Sekai.ExMissionAdditionPointDialog
namespace Sekai;

class ExMissionAdditionPointDialog
{
    public ExMissionAdditionPointDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private List<MasterCharacterMissionV2ParameterGroup> CreateGaugeParameterGroups(List<MasterCharacterMissionV2ParameterGroup> exMissionParameterGroups, int exMissionCount, int maxAfterAdditionValue)
    {
        // Generated implementations: 1, 40 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B28;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B28;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindLastIndex(/* … */);
        // cmn w0, #1
        if (ArmCondition.NE) goto B8;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.Debug.LogError(/* … */);

    B8:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w23, w8
        if (ArmCondition.GE) goto B29;
        if (x22 == 0) goto B21;
        goto B12;

    B11:
        // cmp w24, w8
        if (ArmCondition.GE) goto B30;

    B12:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B28;
        goto B15;

    B14:

    B15:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B28;
        // cmp w28, w8
        if (ArmCondition.GE) goto B11;
        // cmp w28, w8
        if (ArmCondition.LT) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B28;
        // cmp w25, w19
        if (ArmCondition.LE) goto B14;
        goto B35;

    B21:
        goto B23;

    B22:
        // cmp w24, w8
        if (ArmCondition.GE) goto B29;

    B23:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B28;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B28;

    B25:
        // cmp w26, w8
        if (ArmCondition.GE) goto B22;
        // cmp w26, w8
        if (ArmCondition.GE) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 != 0) goto B25;

    B28:
        UnresolvedCall();

    B29:

    B30:
        ImprovedLinq.Last<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w25, w19
        if (ArmCondition.GT) goto B35;
        if (x22 == 0) goto B28;
        if (x20 == 0) goto B37;

    B34:
        UnresolvedCall();
        // cmp w25, w19
        if (ArmCondition.LE) goto B34;

    B35:
        return Result();

    B36:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnChangeSliderValue(int sliderValue, int gaugeIndex, int gaugeValue)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ExMissionAdditionPointDialog.SetupSliderValueText(/* … */);
        ExMissionAdditionPointDialog.SetupNormalMissionText(/* … */);
        if (x8 == 0) goto B10;
        ExMissionAdditionPointDialog.SetupExMissionText(/* … */);
        if (x0 == 0) goto B10;
        _ = CharacterArchive.CharacterArchiveAchieveCell.ViewData.CurrentMasterCharacterMission;
        if (x0 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        ExMissionAdditionPointDialog.SetupMissionProgress(/* … */);
        ExMissionAdditionPointDialog.SetupMissionCountLabel(/* … */);
        if (x0 == 0) goto B10;
        // cmp w21, #0
        UnityEngine.Behaviour.set_enabled(/* … */);
        // cmp w8, w20
        if (ArmCondition.EQ) goto B9;
        if (x0 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        ExMissionAdditionPointDialog.SetupRewardThumbnail(/* … */);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void OnClickDecrementButton()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.SliderWithInterlockingGauge.Decrement);

    B2:
        UnresolvedCall();
    }

    private void OnClickIncrementButton()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.SliderWithInterlockingGauge.Increment);

    B2:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        Common2ButtonDialog.OnClickOK(/* … */);
        if (x0 == 0) goto B5;
        if (x8 == 0) goto B5;
        _ = CharacterArchive.CharacterArchiveAchieveCell.ViewData.CurrentCharacterMissionType;
        if (x8 == 0) goto B5;
        if (x20 == 0) goto B5;
        CallIndirect(x8);
        return;

    B5:
        UnresolvedCall();
    }

    public void Setup(CharacterArchiveAchieveCell.ViewData viewData, Action<int, CharacterMissionType, int> onClickAddProgressButton)
    {
        // Generated implementations: 1, 28 bytes total.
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
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B35;
        if (x8 == 0) goto B7;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        MasterDataManager.GetCharacterMissionV2ParameterGroup(/* … */);
        ImprovedLinq.LastOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B16;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        System.Math.Max(/* … */);
        System.Math.Min(/* … */);
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B21;

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 != 0) goto B22;
        goto B35;

    B16:
        if (x8 == 0) goto B35;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnityEngine.Debug.LogError(/* … */);
        goto B34;

    B20:
        if (x8 != 0) goto B14;

    B21:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B35;

    B22:
        if (x0 == 0) goto B35;
        MasterDataManager.GetCharacterMissionV2ParameterGroup(/* … */);
        ExMissionAdditionPointDialog.CreateGaugeParameterGroups(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        if (x22 != 0) goto B29;
        if (w9 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B29:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        ExMissionAdditionPointDialog.SetupSliderValueText(/* … */);
        ExMissionAdditionPointDialog.SetupNormalMissionText(/* … */);
        ExMissionAdditionPointDialog.SetupExMissionText(/* … */);
        if (x0 == 0) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        ExMissionAdditionPointDialog.SetupRewardThumbnail(/* … */);
        _ = CharacterArchive.CharacterArchiveAchieveCell.ViewData.CurrentMasterCharacterMission;
        if (x0 == 0) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        ExMissionAdditionPointDialog.SetupMissionProgress(/* … */);
        ExMissionAdditionPointDialog.SetupMissionCountLabel(/* … */);
        if (x0 == 0) goto B35;
        UnityEngine.Behaviour.set_enabled(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B35;
        SliderWithInterlockingGauge.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);

    B34:
        return;

    B35:
        UnresolvedCall();
    }

    private void SetupExMissionText(int from, int to)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B5;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B5;
        UI.CustomTextMesh.SetText(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    private void SetupMissionCountLabel(int count)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B6;
        UI.CustomTextMesh.SetText(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    private void SetupMissionProgress(MasterCharacterMissionV2 masterMission, MasterCharacterMissionV2ParameterGroup masterParam, int progress)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B7;
        if (x19 == 0) goto B7;
        CharacterArchiveMissionUtility.ReplaceMissionSentence(/* … */);
        if (x23 == 0) goto B7;
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x22 == 0) goto B7;
        CallIndirect(x9);
        return;

    B7:
        UnresolvedCall();
    }

    private void SetupNormalMissionText(int from, int to)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B5;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B5;
        UI.CustomTextMesh.SetText(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    private void SetupRewardThumbnail(MasterCharacterMissionV2ParameterGroup master)
    {
        if (x1 == 0) goto B6;
        CharacterArchiveMissionUtility.GetRewardUserResource(/* … */);
        if (x0 == 0) goto B6;
        UIPartsItemThumbnail.Setup(/* … */);
        if (x20 == 0) goto B6;
        if (x0 == 0) goto B6;
        UIPartsThumbnail.SetQuantity(/* … */);
        if (x0 == 0) goto B6;
        TailCall(Sekai.UIPartsThumbnail.set_VisibleInnerText);

    B6:
        UnresolvedCall();
    }

    private void SetupSliderValueText(int sliderValue, int maxSliderValue)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B5;
        CallIndirect(x9);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B5;
        CallIndirect(x9);
        return;

    B5:
        UnresolvedCall();
    }

}
