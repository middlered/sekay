// Sekai.TutorialSlideDialog
namespace Sekai;

class TutorialSlideDialog
{
    public TutorialSlideDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private void EnableButtonsByPageCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.GT) goto B12;
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B13;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x19 == 0) goto B13;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private IEnumerator Load()
    {
        // Generated implementations: 6, 1580 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    protected override void OnClickCancel()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.PageChanger.Prev);

    B5:
        UnresolvedCall();
    }

    private void OnClickClose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        CallIndirect(x9);

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        AssetManager.DisposeWaitOfFrame(/* … */);
        TailJumpIndirect(x2);

    B6:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        if (x8 == 0) goto B12;
        // cmp w9, w8
        if (ArmCondition.GE) goto B6;
        TailCall(Sekai.UI.PageChanger.Next);

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x8 == 0) goto B10;
        CallIndirect(x9);

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        AssetManager.DisposeWaitOfFrame(/* … */);
        TailJumpIndirect(x2);

    B12:
        UnresolvedCall();
    }

    protected override void OnCloseExternal()
    {
        return;
    }

    private void OnCreateCell(PageChangerCell cell, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B33;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B33;
        // cmp w11, w10
        if (ArmCondition.LO) goto B33;
        // cmp x9, x8
        if (ArmCondition.NE) goto B33;
        TutorialSlideCell.Setup(/* … */);
        if (x8 == 0) goto B33;
        if (ArmCondition.LE) goto B14;
        if (w20 == 0) goto B19;
        // cmp w8, w20
        if (ArmCondition.NE) goto B23;
        if (x0 == 0) goto B33;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B33;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B33;
        goto B27;

    B14:
        if (x0 == 0) goto B33;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B33;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B33;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B33;
        goto B29;

    B19:
        if (x0 == 0) goto B33;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B33;
        UI.CustomButton.SetActive(/* … */);
        if (x0 != 0) goto B26;
        goto B33;

    B23:
        if (x0 == 0) goto B33;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B33;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B33;

    B26:

    B27:
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B33;

    B29:
        UI.CustomButton.SetActive(/* … */);
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        // cmp w8, w20
        UI.CustomTextMesh.SetWordingKey(/* … */);
        if (x0 == 0) goto B33;
        UI.CustomTextMesh.UpdateWordingText(/* … */);
        return;

    B33:
        UnresolvedCall();
    }

    protected override void OnHardwareBackKeyProcess()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        if (x8 == 0) goto B12;
        // cmp w9, w8
        if (ArmCondition.NE) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x8 == 0) goto B9;
        CallIndirect(x9);

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        AssetManager.DisposeWaitOfFrame(/* … */);
        TailJumpIndirect(x2);

    B11:
        TailCall(Sekai.UI.PageChanger.Next);

    B12:
        UnresolvedCall();
    }

    public override void Open()
    {
        return;
    }

    public void Setup(string assetBundleName, Action callback)
    {
        // Generated implementations: 2, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B7;
        UI.CustomTextMesh.SetWordingKey(/* … */);
        if (x0 == 0) goto B7;
        UI.CustomTextMesh.SetWordingKey(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B7:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 1.
}
