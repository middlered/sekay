// Sekai.Mysekai.MysekaiMissionInfoDialog
namespace Sekai.Mysekai;

class MysekaiMissionInfoDialog
{
    public MysekaiMissionInfoDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    private void OnSetupCell(ListViewItem item, int index)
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
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B14;
        Mysekai.MysekaiMissionCell.Setup(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    public void Setup(MysekaiMissionListViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B25:
        UnresolvedCall();
        if (x8 == 0) goto B22;
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        CallIndirect(x9);
        if (x8 == 0) goto B22;
        if (x8 == 0) goto B22;
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B22;
        if (x9 == 0) goto B22;
        if (x0 == 0) goto B22;
        // cmp w9, #1
        if (ArmCondition.LT) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        Mysekai.MysekaiMissionUtility.CreateMissionRewardTopThumbnail(/* … */);
        if (x8 == 0) goto B22;

    B14:
        if (x8 == 0) goto B22;
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        // cmp w8, #2
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B22;
        UnresolvedCall();
        if (x8 == 0) goto B22;
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        UI.ListView.CreateViewItem(/* … */);
        return;

    B22:
        UnresolvedCall();
    }

    public MysekaiMissionListViewData get_ViewData()
    {
        return Result();
    }

    private void set_ViewData(MysekaiMissionListViewData value)
    {
        TailCall(Unresolved);
    }

}
