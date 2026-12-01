// Sekai.Mysekai.MysekaiPlayerStatusUpdateDialog
namespace Sekai.Mysekai;

class MysekaiPlayerStatusUpdateDialog
{
    public MysekaiPlayerStatusUpdateDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    public override void Open()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        SoundManager.PlaySEOneShot(/* … */);
        TailCall(Sekai.DialogBase.Open);

    B4:
        UnresolvedCall();
    }

    public void Setup(MysekaiPlayerStatusUpdateDialog.ViewData viewData)
    {
        if (x0 == 0) goto B4;
        UI.UITextureLoader.Load(/* … */);
        if (x0 == 0) goto B4;
        CallIndirect(x9);
        Mysekai.MysekaiPlayerStatusUpdateDialog.SetupDiff(/* … */);
        if (x0 == 0) goto B4;
        // tst w8, #1
        TailCall(UnityEngine.UI.HorizontalOrVerticalLayoutGroup.set_spacing);

    B4:
        UnresolvedCall();
    }

    private void SetupDiff(MysekaiPlayerStatusUpdateDialog.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        if ((w8 & (1UL << 0)) == 0) goto B25;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B18;
        CallIndirect(x9);
        if (x21 == 0) goto B18;
        CallIndirect(x9);
        if (x0 == 0) goto B18;
        CallIndirect(x9);
        if (x0 == 0) goto B18;
        CallIndirect(x9);
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.transform;
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        if (x0 == 0) goto B24;
        // cmp x9, x8

    B24:
        TailCall(UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate);

    B25:
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        TailCall(UnityEngine.GameObject.SetActive);

    B18:
        UnresolvedCall();
    }

}
