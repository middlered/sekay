// Sekai.Menu.InventoryPamphletDetailDialog
namespace Sekai.Menu;

class InventoryPamphletDetailDialog
{
    public InventoryPamphletDetailDialog()
    {
        TailCall(Sekai.DialogBase..ctor);
    }

    public IEnumerator Initialize(string assetBundleName)
    {
        // Generated implementations: 15, 3296 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<Menu.InventoryPamphletDetailDialog.<Initialize>d__15>(/* … */);
        if (x21 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    protected override void OnCloseExternal()
    {
        DialogBase.OnCloseExternal(/* … */);
        TailJumpIndirect(x2);
    }

    private void OnSetCurrentPage(BookView bookView, float index)
    {
        if (x1 == 0) goto B2;
        TailCall(Sekai.UI.Book.BookView.SetPageAnim);

    B2:
        UnresolvedCall();
    }

    private void SetArrows(float index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        // fcmp s8, s0
        UnresolvedCall();
        if (x21 == 0) goto B44;
        if (x0 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B46;

    B5:
        if (w8 == 0) goto B45;
        UnresolvedCall();
        if (x8 == 0) goto B44;
        if (x0 == 0) goto B44;
        _ = UI.Book.BookView.ViewCount;
        UnresolvedCall();
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B46;

    B10:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B45;
        UnresolvedCall();
        if (x20 == 0) goto B44;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x8 == 0) goto B44;
        if (x0 == 0) goto B44;
        _ = UI.Book.BookView.ViewCount;
        // cmp w0, #1
        if (ArmCondition.LE) goto B24;
        // fcmp s8, #0.0
        if (ArmCondition.LS) goto B29;
        if (x8 == 0) goto B44;
        if (x0 == 0) goto B44;
        _ = UI.Book.BookView.ViewCount;
        // fcmp s0, s8
        if (ArmCondition.LS) goto B36;
        if (x0 == 0) goto B44;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B44;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B44;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B44;
        goto B43;

    B24:
        if (x0 == 0) goto B44;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B44;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B44;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B44;
        goto B43;

    B29:
        if (x0 == 0) goto B44;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B44;
        if (x0 == 0) goto B44;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B44;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B44;
        if (x0 == 0) goto B44;
        goto B43;

    B36:
        if (x0 == 0) goto B44;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B44;
        if (x0 == 0) goto B44;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B44;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B44;
        if (x0 == 0) goto B44;

    B43:
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B44:
        UnresolvedCall();

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UIFadeIn()
    {
        // Generated implementations: 1, 156 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B4:
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    private void UIFadeOut()
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B4:
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        TailCall(Unresolved);
    }

    private bool get_showsUI()
    {
        return Result();
    }

    private void set_showsUI(bool value)
    {
        return;
    }

}
