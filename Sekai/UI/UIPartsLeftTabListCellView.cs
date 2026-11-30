// Sekai.UI.UIPartsLeftTabListCellView
namespace Sekai.UI;

class UIPartsLeftTabListCellView
{
    static UIPartsLeftTabListCellView()
    {
        // Generated implementations: 1, 272 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Lazy<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public UIPartsLeftTabListCellView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetActiveText(bool isActive)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.CustomTextMesh.SetActive);

    B2:
        UnresolvedCall();
    }

    public void SetAttentionBadge(bool showsBadge)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void SetLine(bool isSub)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        UI.CustomImage.SetActive(/* … */);
        if ((w20 & (1UL << 0)) == 0) goto B7;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        goto B10;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:

    B10:
        if (x19 == 0) goto B12;
        TailJumpIndirect(x2);

    B12:
        UnresolvedCall();
    }

    public void SetLockBalloon(bool showsBalloon, string text)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if ((w21 & (1UL << 0)) == 0) goto B22;
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B14;
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B25;
        UI.UIPartsCommonBalloon.Initialize(/* … */);

    B14:
        if (x20 == 0) goto B25;
        if (x0 == 0) goto B25;
        UI.CustomTextMesh.SetText(/* … */);
        if (w8 == 0) goto B18;
        CallIndirect(x9);

    B18:
        UI.UIPartsCommonBalloon.SetCanvas(/* … */);
        if (x0 == 0) goto B25;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x0 == 0) goto B21;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B21:
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        TailCall(Unresolved);

    B22:
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        TailCall(UnityEngine.GameObject.SetActive);

    B25:
        UnresolvedCall();
    }

    public void SetLocked(bool isLocked)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        _ = UI.CustomTextMesh.Text;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        Extensions.GraphicExtensions.ShowDisable<object>(/* … */);

    B5:
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.GameObject.SetActive);

    B7:
        UnresolvedCall();
    }

    public virtual void SetSelected(bool isSelected)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B14;
        _ = System.Lazy<__Il2CppFullySharedGenericType>.Value;
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B14;
        UI.GraphicButtonTapEffect.SetDefaultColor(/* … */);
        if (w20 == 0) goto B11;
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        goto B13;

    B11:
        if (x0 == 0) goto B14;
        CallIndirect(x9);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public void SetSubTabObject(bool hasSubData, bool isSelected, bool isDisplayingSubTab)
    {
        if ((w1 & (1UL << 0)) == 0) goto B14;
        if (x22 == 0) goto B25;
        if (w8 == 0) goto B26;
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B25;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B26;
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B25;
        if (w9 == 0) goto B26;
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B25;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B26;
        if (x0 == 0) goto B25;
        TailCall(UnityEngine.GameObject.SetActive);

    B14:
        if (x22 == 0) goto B25;
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;

    B17:
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B17;

    B19:
        if (x19 == 0) goto B25;
        // cmp w8, #1
        if (ArmCondition.LT) goto B24;

    B22:
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B22;

    B24:
        return;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
    }

    public void SetText(string name)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B2:
        UnresolvedCall();
    }

}
