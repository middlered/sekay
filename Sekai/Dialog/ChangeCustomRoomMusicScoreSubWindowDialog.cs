// Sekai.Dialog.ChangeCustomRoomMusicScoreSubWindowDialog
namespace Sekai.Dialog;

class ChangeCustomRoomMusicScoreSubWindowDialog
{
    public ChangeCustomRoomMusicScoreSubWindowDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    private void CreateViewDataDictionary(Dictionary<int, List<UserCustomMusicScorePublishedResponse>> selectableMusicScoreList)
    {
        // Generated implementations: 3, 948 bytes total.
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
        if (x21 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.ToDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B10;
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
    }

    private List<ChangeCustomRoomMusicScoreCell.ViewData> GetCurrentTabViewDataList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        System.Collections.Generic.CollectionExtensions.GetValueOrDefault<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    private void OnCellSelectedOff(ListViewItem item, int _)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        // cmp w11, w10
        if (ArmCondition.LO) goto B8;
        // cmp x9, x8
        if (ArmCondition.NE) goto B8;
        if (x0 == 0) goto B8;
        UnityEngine.UI.Toggle.set_isOn(/* … */);
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.UI.Selectable.set_interactable);

    B8:
        UnresolvedCall();
    }

    private void OnClickCell(ChangeCustomRoomMusicScoreCell cell)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B10;
        UI.ListView.OnExcuteAllCell(/* … */);
        if (x20 == 0) goto B10;
        if (x0 == 0) goto B10;
        UnityEngine.UI.Toggle.set_isOn(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.UI.Toggle.set_isOn(/* … */);
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.UI.Selectable.set_interactable);

    B10:
        UnresolvedCall();
    }

    private void OnClickOfficialCell(ChangeCustomRoomMusicScoreCell cell)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        UI.ListView.OnExcuteAllCell(/* … */);
        if (x19 == 0) goto B7;
        if (x0 == 0) goto B7;
        UnityEngine.UI.Toggle.set_isOn(/* … */);
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.UI.Selectable.set_interactable);

    B7:
        UnresolvedCall();
    }

    private void OnCreateCell(ListViewItem item, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Dialog.ChangeCustomRoomMusicScoreSubWindowDialog.GetCurrentTabViewDataList(/* … */);
        if (x21 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.HS) goto B5;
        goto B6;

    B5:
        // cmp x9, x8

    B6:
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B15;
        Dialog.ChangeCustomRoomMusicScoreCell.Setup(/* … */);
        // cmp w8, w20
        if (ArmCondition.NE) goto B11;
        if (x8 == 0) goto B15;
        // cmp w9, w8
        goto B12;

    B11:

    B12:
        if (x0 == 0) goto B15;
        UnityEngine.UI.Toggle.set_isOn(/* … */);
        if (x0 == 0) goto B15;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

    private void OnInstantiate(ListViewItem item)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        // cmp w12, w11
        if (ArmCondition.HS) goto B8;

    B5:
        if (w8 == 0) goto B9;

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B7:
        return;

    B8:
        // cmp x10, x9
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B10:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        TailCall(Unresolved);

    B12:
        UnresolvedCall();
    }

    private void RefreshList(int playerIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Dialog.ChangeCustomRoomMusicScoreSubWindowDialog.GetCurrentTabViewDataList(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B11;
        if (x20 == 0) goto B22;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B6:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B22;
        System.String.op_Equality(/* … */);
        if (w0 != 0) goto B13;
        // cmp w21, w8
        if (ArmCondition.LT) goto B6;

    B9:
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B16;

    B11:
        if (x20 != 0) goto B16;
        goto B22;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B14:
        // cmn w8, #1
        if (ArmCondition.NE) goto B16;

    B16:
        if (x0 == 0) goto B22;
        UI.ListView.CreateViewItem(/* … */);
        if (x0 == 0) goto B22;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x20 == 0) goto B22;
        if (x0 == 0) goto B22;
        // cmn w19, #1
        UnityEngine.UI.Toggle.set_isOn(/* … */);
        if (x0 == 0) goto B22;
        // cmn w19, #1
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        return;

    B22:
        UnresolvedCall();
    }

    public void Setup(string scoreId, int defaultTabIndex, bool hasOfficialScore, int myPlayerIndex, UIPartsCustomScorePlayerSelectorCell.ViewData[] selectorViewData, Dictionary<int, List<UserCustomMusicScorePublishedResponse>> selectableMusicScoreList)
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

    B2:
        UnresolvedCall();
        Dialog.ChangeCustomRoomMusicScoreSubWindowDialog.CreateViewDataDictionary(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B17;
        UI.UIPartsCustomScorePlayerTabGroup.SetupReuseOrCreate(/* … */);
        Dialog.ChangeCustomRoomMusicScoreSubWindowDialog.RefreshList(/* … */);
        if (x0 == 0) goto B17;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B17;
        UnresolvedCall();
        Dialog.ChangeCustomRoomMusicScoreCell.ViewData.CreateOfficialData(/* … */);
        if (x20 == 0) goto B17;
        Dialog.ChangeCustomRoomMusicScoreCell.Setup(/* … */);
        if (x20 == 0) goto B17;
        if (x0 == 0) goto B17;
        // cmn w19, #1
        UnityEngine.UI.Toggle.set_isOn(/* … */);
        if (x0 == 0) goto B17;
        // cmn w19, #1
        TailCall(UnityEngine.UI.Selectable.set_interactable);

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    public string get_SelectMusicScoreId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmn w8, #1
        if (ArmCondition.EQ) goto B9;
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B9;
        if (x0 == 0) goto B10;
        // cmp w1, w8
        if (ArmCondition.GE) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B10;
        return Result();

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public int get_SelectPlayerTabIndex()
    {
        return Result();
    }

}
