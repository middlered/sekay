// Sekai.Dialog.ChangeFreeLiveMusicScoreSubWindowDialog
namespace Sekai.Dialog;

class ChangeFreeLiveMusicScoreSubWindowDialog
{
    public ChangeFreeLiveMusicScoreSubWindowDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.SubWindowDialog..ctor);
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

    private void OnClickCell(ChangeCustomMusicScoreCell cell)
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

    private void OnClickOfficialCell(ChangeCustomMusicScoreCell cell)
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
        if (x21 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.HS) goto B5;
        goto B6;

    B5:
        // cmp x9, x8

    B6:
        if (x0 == 0) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B11;
        Dialog.ChangeCustomMusicScoreCell.Setup(/* … */);
        if (x0 == 0) goto B11;
        // cmp w20, w19
        UnityEngine.UI.Toggle.set_isOn(/* … */);
        if (x0 == 0) goto B11;
        // cmp w20, w19
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        return;

    B11:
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

    public void Setup(string selectedScoreId, bool hasOfficialScore, List<UserCustomMusicScorePublishedResponse> selectableMusicScoreList)
    {
        // Generated implementations: 1, 36 bytes total.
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

    B2:
        UnresolvedCall();
        if (x21 != 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

    B4:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B8;

    B6:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);

    B8:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B23;
        UnresolvedCall();
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        UI.ListView.CreateViewItem(/* … */);
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w20 == 0) goto B22;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B23;
        UnresolvedCall();
        Dialog.ChangeCustomMusicScoreCell.ViewData.CreateOfficialData(/* … */);
        if (x20 == 0) goto B23;
        Dialog.ChangeCustomMusicScoreCell.Setup(/* … */);
        if (x20 == 0) goto B23;
        if (x0 == 0) goto B23;
        // cmn w19, #1
        UnityEngine.UI.Toggle.set_isOn(/* … */);
        if (x0 == 0) goto B23;
        // cmn w19, #1
        TailCall(UnityEngine.UI.Selectable.set_interactable);

    B22:
        return;

    B23:
        UnresolvedCall();
    }

    public string get_SelectMusicScoreId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmn w1, #1
        if (ArmCondition.EQ) goto B6;
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B7;
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

}
