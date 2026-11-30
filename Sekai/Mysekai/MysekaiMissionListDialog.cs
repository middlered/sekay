// Sekai.Mysekai.MysekaiMissionListDialog
namespace Sekai.Mysekai;

class MysekaiMissionListDialog
{
    public MysekaiMissionListDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    private void OnCreateCell(ListViewItem item, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B5;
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
        if (x0 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B13;
        Mysekai.MysekaiMissionSheetCell.Setup(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    public void Setup(List<MysekaiMissionListViewData> missionViewList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B6;
        UnresolvedCall();
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        UI.ListView.CreateViewItem(/* … */);
        TailCall(Sekai.Mysekai.MysekaiMissionListDialog.SetupFirstView);

    B6:
        UnresolvedCall();
    }

    private void SetupFirstView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.MysekaiMissionUtility.IsAllCompleted(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (x0 == 0) goto B16;
        goto B14;

    B5:
        if (x0 == 0) goto B16;

    B7:
        // cmp w20, w8
        if (ArmCondition.GE) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        Mysekai.MysekaiMissionUtility.GetCurrentMissionSheetId(/* … */);
        // cmp w22, w0
        if (ArmCondition.EQ) goto B14;
        if (x0 != 0) goto B7;
        goto B16;

    B13:

    B14:
        if (x0 == 0) goto B16;
        UI.ListView.SetContentFirstIndex(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

}
