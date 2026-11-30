// Sekai.ItemPurchasedSubWindowDialog
namespace Sekai;

class ItemPurchasedSubWindowDialog
{
    public ItemPurchasedSubWindowDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    public void Setup(DateTime dateTime)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        System.DateTime.op_Inequality(/* … */);
        if (x21 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        System.DateTime.op_Inequality(/* … */);
        if (x21 == 0) goto B10;

    B6:
        UI.CustomTextMesh.SetActive(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        System.DateTime.op_Inequality(/* … */);
        if (x21 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        Extensions.DateTimeExtenstions.ToDisplayString(/* … */);
        if (x20 == 0) goto B10;
        TailJumpIndirect(x3);

    B10:
        UnresolvedCall();
    }

}
