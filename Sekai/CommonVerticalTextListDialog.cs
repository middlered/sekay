// Sekai.CommonVerticalTextListDialog
namespace Sekai;

class CommonVerticalTextListDialog
{
    public CommonVerticalTextListDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    public void Setup(CommonTextListCellViewData[] viewDataList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B12;
        if (x27 == 0) goto B12;
        if (x0 == 0) goto B12;
        UI.CustomTextMesh.SetText(/* … */);
        // cmp w23, w8
        if (ArmCondition.LT) goto B5;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

}
