// Sekai.UI.Dialog.CollectionUseResourceConfirmDialog
namespace Sekai.UI.Dialog;

class CollectionUseResourceConfirmDialog
{
    static CollectionUseResourceConfirmDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public CollectionUseResourceConfirmDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private void AdjustSize(bool canSpin)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B14;

    B5:
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B7:
        if (w8 == 0) goto B20;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.LogUtility.LogError(/* … */);
        return;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B5;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x19 == 0) goto B22;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        return;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B22:
        UnresolvedCall();
    }

    public void DisablePositiveButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B7;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B8;

    B7:
        return;

    B8:
        _ = UnityEngine.RectTransform.anchoredPosition;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B9:
        UnresolvedCall();
    }

    private void OnClickSpecifiedCommercialTransactionLawArticle12()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        return;

    B8:
        UnresolvedCall();
    }

    private void SetBalloon(long endAt)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        UIPartsBalloon.set_Enable(/* … */);
        if (x19 == 0) goto B13;
        if (x0 == 0) goto B14;
        UIPartsBalloon.set_Enable(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        WordingManager.Get(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        TimeUtility.TimestampToDateTime(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        System.DateTime.ToString(/* … */);
        System.String.Format(/* … */);
        if (x20 == 0) goto B14;
        UIPartsBalloon.set_MessageText(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public void Setup(CollectionUseResourceConfirmDialog.ViewData viewData, Action<CollectionUseResourceConfirmDialog> externalSettingAction)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B39;
        Common2ButtonDialog.SetMessageBodyText(/* … */);
        if (x0 == 0) goto B39;
        UIPartsUseResourceAmount.Setup(/* … */);
        if (x0 == 0) goto B39;
        _ = UnityEngine.Component.gameObject;
        _ = UI.Dialog.CollectionUseResourceConfirmDialog.ViewData.IsSufficient;
        if (x22 == 0) goto B39;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B39;
        UI.CustomTextMesh.SetText(/* … */);
        _ = UI.Dialog.CollectionUseResourceConfirmDialog.ViewData.IsSufficient;
        if (x0 == 0) goto B39;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;
        goto B49;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B49;

    B12:
        if (x23 == 0) goto B39;
        UI.UIPartsCommonButton.SetImage(/* … */);

    B49:
        _ = UI.Dialog.CollectionUseResourceConfirmDialog.ViewData.IsSufficient;
        if (x0 == 0) goto B39;
        // cmp w8, #0
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B39;
        UI.CustomTextMesh.SetText(/* … */);
        _ = UI.Dialog.CollectionUseResourceConfirmDialog.ViewData.IsSufficient;
        // cmp w0, #0
        UnresolvedCall();
        if (x21 == 0) goto B52;
        CallIndirect(x8);

    B52:
        if (x8 == 0) goto B20;
        _ = UI.Dialog.CollectionUseResourceConfirmDialog.ViewData.IsSufficient;
        if (w0 == 0) goto B20;
        UI.Dialog.CollectionUseResourceConfirmDialog.SetBalloon(/* … */);
        if (x0 == 0) goto B39;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B39;
        // cmp x9, x8
        if (ArmCondition.NE) goto B39;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (w8 != 0) goto B59;
        UnresolvedCall();

    B59:
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        goto B61;

    B20:
        if (x0 == 0) goto B39;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B39;
        // cmp x9, x8
        if (ArmCondition.NE) goto B39;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x21 == 0) goto B39;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B39;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);

    B61:
        if (x0 == 0) goto B39;
        _ = UnityEngine.Component.gameObject;
        _ = UI.Dialog.CollectionUseResourceConfirmDialog.ViewData.IsSufficient;
        if (x21 == 0) goto B39;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B39;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B39;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        return;

    B39:
        UnresolvedCall();
    }

}
