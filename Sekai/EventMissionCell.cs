// Sekai.EventMissionCell
namespace Sekai;

class EventMissionCell
{
    public EventMissionCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void SetAllProgress(int currentProgress, int maxProgress)
    {
        if (x0 == 0) goto B6;
        TailCall(Sekai.MissionCellView.SetProgress);

    B6:
        UnresolvedCall();
    }

    public void Setup(EventMissionCellViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B18;
        if (x8 == 0) goto B6;
        if (x0 != 0) goto B7;
        goto B18;

    B6:
        if (x0 == 0) goto B18;

    B7:
        _ = MasterEventMissionModel.Requirement1;
        if (x0 == 0) goto B18;
        _ = MasterEventMissionModel.Sentence;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B18;
        _ = MasterEventMissionModel.Requirement1;
        // cmp w22, w0
        EventMissionCell.SetupColorfulPass(/* … */);
        if (x8 != 0) goto B27;
        goto B18;

    B26:
        EventMissionCell.SetupColorfulPass(/* … */);
        if (x8 == 0) goto B18;

    B27:
        EventMissionCell.SetupView(/* … */);
        if (x0 == 0) goto B18;
        MissionCellView.SetProgress(/* … */);
        if (x8 == 0) goto B18;
        CP.Extensions.StringExtensions.ChangeNonBreakingSpace(/* … */);
        if (x20 == 0) goto B18;
        CallIndirect(x9);
        if (x0 == 0) goto B18;
        MissionCellView.SetCompleteLabel(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B18:
        UnresolvedCall();
    }

    private void SetupColorfulPass(EventMissionCellViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        _ = UserDataManager.UserColorfulPassV2;
        if (x0 == 0) goto B18;
        _ = UserColorfulPassV2.HasColorfulPass;
        if (w0 == 0) goto B8;
        if (x20 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = MasterEventMissionModel.IsCompleteSelectableReward;
        if (w0 == 0) goto B10;

    B8:
        if (x0 == 0) goto B18;
        TailCall(UnityEngine.GameObject.SetActive);

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        _ = UserDataManager.UserColorfulPassV2;
        if (x0 == 0) goto B18;
        if (x20 == 0) goto B18;
        MasterDataManager.GetMasterColorfulPassV2(/* … */);
        if (x0 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x20 == 0) goto B18;
        // cmp w8, #0
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B18;
        TailCall(UnityEngine.GameObject.SetActive);

    B18:
        UnresolvedCall();
    }

    private void SetupCompleteView(string defaultIcon, string doneIcon)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        AssetBundleNames.GetEventMissionCompleteIcon(/* … */);
        if (x22 != 0) goto B6;
        goto B19;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        AssetBundleNames.GetEventMissionCompleteIcon(/* … */);
        if (x22 == 0) goto B19;

    B6:
        UI.UITextureLoader.LoadAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget<__Il2CppFullySharedGenericType>(/* … */);
        AssetBundleNames.GetEventMissionCompleteIcon(/* … */);
        if (x21 == 0) goto B19;
        UI.UITextureLoader.LoadAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B22;
        _ = UserMissionStatus.MissionStatus;
        // cmp w8, #0
        if (x20 != 0) goto B23;
        goto B19;

    B22:
        if (x0 == 0) goto B19;

    B23:
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B27;
        _ = UserMissionStatus.MissionStatus;
        // cmp w8, #0
        if (x19 == 0) goto B19;

    B26:
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B27:
        if (x0 != 0) goto B26;

    B19:
        UnresolvedCall();
    }

    private void SetupIconSize()
    {
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B7;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        // cmp w8, #0
        UI.UITextureLoader.SetupSize(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.UI.UITextureLoader.SetupSize);

    B7:
        UnresolvedCall();
    }

    private void SetupView(EventMissionCategory category)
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

    B2:
        // cmp w20, #3
        if (ArmCondition.EQ) goto B53;
        // cmp w20, #2
        if (ArmCondition.EQ) goto B36;
        // cmp w20, #1
        if (ArmCondition.NE) goto B85;
        if (x8 == 0) goto B86;
        // cmp w8, #0
        if (x8 == 0) goto B86;
        if (x0 == 0) goto B86;
        UnityEngine.RectOffset.set_left(/* … */);
        if (x8 == 0) goto B86;
        if (x0 == 0) goto B86;
        UnityEngine.RectOffset.set_right(/* … */);
        if (x8 == 0) goto B86;
        if (x0 == 0) goto B86;
        UnityEngine.UI.HorizontalOrVerticalLayoutGroup.set_childScaleWidth(/* … */);
        if (x0 == 0) goto B86;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B86;
        UnityEngine.Transform.GetEnumerator(/* … */);
        goto B16;

    B15:
        UnityEngine.Object.Destroy(/* … */);

    B16:
        if (x20 == 0) goto B88;
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        goto B23;

    B22:

    B23:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B54;
        if (x20 == 0) goto B89;
        if (x9 == 0) goto B29;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B27;

    B29:
        UnresolvedCall();
        goto B31;

    B30:

    B31:
        CallIndirect(x8);
        if (x0 == 0) goto B90;
        // cmp w10, w9
        if (ArmCondition.LO) goto B87;
        // cmp x8, x1
        if (ArmCondition.NE) goto B87;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B15;
        UnresolvedCall();
        goto B15;

    B36:
        if (x8 == 0) goto B86;
        if (x0 == 0) goto B86;
        _ = MasterEventMissionModel.Rewards;
        if (x0 == 0) goto B86;
        // cmp w8, #1
        if (ArmCondition.LT) goto B61;
        goto B101;

    B41:
        // cmp w23, w8
        if (ArmCondition.GE) goto B62;

    B101:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B86;
        if (x0 == 0) goto B86;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B41;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B41;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B41;
        if (x9 == 0) goto B86;
        // cmp w8, #1
        if (ArmCondition.LT) goto B41;

    B50:
        if (x10 == 0) goto B86;
        if (ArmCondition.NE) goto B50;
        goto B41;

    B53:
        EventMissionCell.SetupCompleteView(/* … */);
        TailCall(Sekai.EventMissionCell.SetupIconSize);

    B54:

    B55:
        UnresolvedCall();
        if (x0 == 0) goto B65;
        if (x9 == 0) goto B103;

    B58:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B63;
        if (ArmCondition.NE) goto B58;

    B103:
        UnresolvedCall();
        goto B104;

    B61:

    B62:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        EventMissionCell.SetupCompleteView(/* … */);
        EventMissionCell.SetupIconSize(/* … */);
        goto B85;

    B63:

    B104:
        CallIndirect(x9);

    B65:
        if (x20 != 0) goto B92;
        // cmp w22, #0xa
        if (ArmCondition.EQ) goto B68;
        if (w22 != 0) goto B85;

    B68:
        if (x8 == 0) goto B86;
        if (x0 == 0) goto B86;
        _ = MasterEventMissionModel.Rewards;
        if (x0 == 0) goto B86;
        // cmp w8, #1
        if (ArmCondition.LT) goto B85;
        goto B106;

    B73:
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);

    B74:
        // cmp w24, w8
        if (ArmCondition.GE) goto B85;

    B106:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B86;
        if (x0 == 0) goto B86;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B74;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B74;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B73;
        if (x26 == 0) goto B86;
        // cmp w8, #1
        if (ArmCondition.LT) goto B110;

    B108:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        // cmp x27, x8
        if (ArmCondition.LT) goto B108;

    B110:
        goto B74;

    B85:
        return;

    B86:
        UnresolvedCall();

    B87:
        UnresolvedCall();
        goto B91;

    B88:
        UnresolvedCall();
        goto B91;

    B89:
        UnresolvedCall();
        goto B91;

    B90:
        UnresolvedCall();

    B91:

    B92:
        UnresolvedCall();
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;

    B97:
        // cmp w1, #1
        if (ArmCondition.NE) goto B100;
        UnresolvedCall();
        UnresolvedCall();
        goto B55;

    B100:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool get_IsExistData()
    {
        // cmp x8, #0
        return Result();
    }

    public EventMissionCellViewData get_ViewData()
    {
        return Result();
    }

    private void set_ViewData(EventMissionCellViewData value)
    {
        TailCall(Unresolved);
    }

}
