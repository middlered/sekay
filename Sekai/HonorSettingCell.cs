// Sekai.HonorSettingCell
namespace Sekai;

class HonorSettingCell
{
    public HonorSettingCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    private void OnClickCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B23;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B16;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B23;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        _ = MasterHonor.ExistsLevels;
        if (w0 == 0) goto B18;
        if (x8 == 0) goto B23;
        if (x9 == 0) goto B23;
        if (x9 == 0) goto B23;
        if (w10 == 0) goto B24;
        if (x9 == 0) goto B23;
        goto B20;

    B16:
        if (x8 == 0) goto B22;
        TailJumpIndirect(x3);

    B18:
        if (x8 == 0) goto B23;

    B20:
        if (x20 == 0) goto B23;
        TailCall(Sekai.HonorReleaseInfoSubWindowDialog.Setup);

    B22:
        return;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
    }

    private void OnLongPress()
    {
        if (x8 == 0) goto B11;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B9;
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        TailCall(Sekai.HonorSettingCell.SetupHonorInfoDialog);

    B9:
        TailCall(Sekai.HonorSettingCell.SetupBondsHonorInfoDialog);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public void Setup(HonorUtility.HonorGroupData groupData, HonorUtility.ViewData viewData, HonorSlot equipSlot, bool fullSize = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B32;
        if (x0 == 0) goto B32;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B32;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x21 == 0) goto B32;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x23 == 0) goto B14;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        goto B13;

    B12:

    B13:
        CallIndirect(x8);
        UnresolvedCall();

    B14:
        if (x8 == 0) goto B32;
        if ((w9 & (1UL << 0)) == 0) goto B21;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        HonorUtility.InstantiateEmpty(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B32;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B41;

    B21:
        if (x9 == 0) goto B28;
        // cmp w22, #0
        if (w8 != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        HonorUtility.GetHonorMissionProgress(/* … */);
        if (x8 == 0) goto B32;
        if (x8 == 0) goto B32;
        HonorUtility.FindEquippedProfileHonor(/* … */);
        if (x8 == 0) goto B32;
        HonorCustomize.FromProfileHonor(/* … */);
        HonorUtility.Instantiate(/* … */);
        UnresolvedCall();
        HonorUtility.GetSlotSize(/* … */);
        if (x20 == 0) goto B32;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        HonorSettingCell.UpdateEquipSlotView(/* … */);

    B41:
        HonorSettingCell.UpdateLockView(/* … */);
        HonorSettingCell.SetupLongPress(/* … */);
        if (x0 == 0) goto B32;
        TailCall(UnityEngine.GameObject.SetActive);

    B28:
        if (x0 == 0) goto B32;
        MasterHonor.IsLiveMasterHonor(/* … */);
        // cmp w22, #0
        if (x8 == 0) goto B32;
        if (w8 != 0) goto B24;
        goto B23;

    B32:
        UnresolvedCall();
    }

    public void SetupBondsHonor(HonorUtility.HonorGroupData groupData, HonorUtility.ViewData viewData, HonorSlot equipSlot, bool fullSize = true)
    {
        // Generated implementations: 3, 324 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B60;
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

    B60:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B57;
        if (x0 == 0) goto B57;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B57;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B57;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x23 == 0) goto B14;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        goto B13;

    B12:

    B13:
        CallIndirect(x8);
        UnresolvedCall();

    B14:
        if (x8 == 0) goto B57;
        if ((w8 & (1UL << 0)) == 0) goto B21;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        HonorUtility.InstantiateEmpty(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B57;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B68;

    B21:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x8 == 0) goto B57;
        if (x9 == 0) goto B25;
        // cmp w22, #0
        if (x8 != 0) goto B26;
        goto B57;

    B25:
        // cmp w22, #0
        if (x8 == 0) goto B57;

    B26:
        BondsUtility.FindMasterBondsHonorWordsHasUser(/* … */);
        if (x8 == 0) goto B57;
        if (x8 == 0) goto B57;
        BondsUtility.GetMasterHonors(/* … */);
        if (x25 == 0) goto B57;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B57;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x25 == 0) goto B35;
        if (x8 == 0) goto B57;
        _ = UserProfileHonor.BondsViewType;
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        goto B66;

    B35:
        if (w8 == 0) goto B39;
        if (x25 == 0) goto B40;

    B37:
        if (x24 != 0) goto B43;
        goto B57;

    B39:
        UnresolvedCall();
        if (x25 != 0) goto B37;

    B40:
        if (w9 != 0) goto B42;
        UnresolvedCall();

    B42:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x24 == 0) goto B57;

    B43:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        if (x8 == 0) goto B57;
        if (x21 == 0) goto B57;
        // cmp w8, #0
        // cmp w8, #1
        if (ArmCondition.LT) goto B69;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B57;
        if (w8 != 0) goto B49;

    B48:
        UnresolvedCall();

    B49:

    B66:
        HonorUtility.Instantiate(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        HonorUtility.GetSlotSize(/* … */);
        if (x20 == 0) goto B57;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        HonorSettingCell.UpdateEquipSlotView(/* … */);

    B68:
        HonorSettingCell.UpdateLockView(/* … */);
        HonorSettingCell.SetupLongPress(/* … */);
        if (x0 == 0) goto B57;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B69:
        if (w8 != 0) goto B49;
        goto B48;

    B57:
        UnresolvedCall();
    }

    private void SetupBondsHonorInfoDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B27;
        _ = UnityEngine.GameObject.activeSelf;
        if (w8 == 0) goto B16;
        if (w9 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B27;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        _ = MasterHonor.ExistsLevels;
        if (w0 == 0) goto B23;
        if (x8 == 0) goto B27;
        if (x9 == 0) goto B27;
        if (x9 == 0) goto B27;
        if (w10 == 0) goto B28;
        if (x9 == 0) goto B27;
        goto B25;

    B16:
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B27;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (x8 == 0) goto B27;
        if (x9 == 0) goto B27;
        if (x0 == 0) goto B27;
        TailCall(Sekai.HonorReleaseInfoSubWindowDialog.Setup);

    B23:
        if (x8 == 0) goto B27;

    B25:
        if (x20 == 0) goto B27;
        TailCall(Sekai.HonorReleaseInfoSubWindowDialog.Setup);

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
    }

    private void SetupHonorInfoDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B27;
        _ = UnityEngine.GameObject.activeSelf;
        if (w8 == 0) goto B16;
        if (w9 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B27;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        _ = MasterHonor.ExistsLevels;
        if (w0 == 0) goto B23;
        if (x8 == 0) goto B27;
        if (x9 == 0) goto B27;
        if (x9 == 0) goto B27;
        if (w10 == 0) goto B28;
        if (x9 == 0) goto B27;
        goto B25;

    B16:
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B27;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (x8 == 0) goto B27;
        if (x9 == 0) goto B27;
        if (x0 == 0) goto B27;
        TailCall(Sekai.HonorReleaseInfoSubWindowDialog.Setup);

    B23:
        if (x8 == 0) goto B27;

    B25:
        if (x20 == 0) goto B27;
        TailCall(Sekai.HonorReleaseInfoSubWindowDialog.Setup);

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
    }

    private void SetupLongPress()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x8 == 0) goto B10;
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B6:
        if (x8 == 0) goto B10;
        return;

    B8:
        if (x21 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
    }

    private void UpdateEquipSlotView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B17:
        // cmp w8, #1
        if (ArmCondition.GT) goto B20;
        if (w8 == 0) goto B22;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B16;
        TailCall(Sekai.UI.CustomTextMesh.SetWordingText);

    B20:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B13;
        // cmp w8, #3
        if (ArmCondition.NE) goto B6;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B16;
        TailCall(Sekai.UI.CustomTextMesh.SetWordingText);

    B6:
        return;

    B22:
        if (x0 == 0) goto B16;
        TailCall(UnityEngine.GameObject.SetActive);

    B13:
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B16;
        TailCall(Sekai.UI.CustomTextMesh.SetWordingText);

    B16:
        UnresolvedCall();
    }

    private void UpdateLockView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B24;
        if ((w9 & (1UL << 0)) == 0) goto B6;
        if (x0 == 0) goto B24;
        TailCall(UnityEngine.GameObject.SetActive);

    B6:
        if (x9 != 0) goto B8;
        if (x8 == 0) goto B16;

    B8:
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x19 == 0) goto B24;
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        TailJumpIndirect(x3);

    B15:
        TailJumpIndirect(x3);

    B16:
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x19 == 0) goto B24;
        if (x9 == 0) goto B22;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B20;

    B22:
        UnresolvedCall();
        TailJumpIndirect(x3);

    B23:
        TailJumpIndirect(x3);

    B24:
        UnresolvedCall();
    }

    public HonorUtility.ViewData get_Data()
    {
        return Result();
    }

    public HonorUtility.HonorGroupData get_GroupData()
    {
        return Result();
    }

    public bool get_IsLock()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B5:
        UnresolvedCall();
    }

    public bool get_IsSelected()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B5:
        UnresolvedCall();
    }

    public Action<HonorSettingCell> get_OnClick()
    {
        return Result();
    }

    private void set_GroupData(HonorUtility.HonorGroupData value)
    {
        TailCall(Unresolved);
    }

    public void set_IsLock(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void set_IsSelected(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void set_OnClick(Action<HonorSettingCell> value)
    {
        TailCall(Unresolved);
    }

}
