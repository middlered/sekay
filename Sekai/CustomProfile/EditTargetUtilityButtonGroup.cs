// Sekai.CustomProfile.EditTargetUtilityButtonGroup
namespace Sekai.CustomProfile;

class EditTargetUtilityButtonGroup
{
    public EditTargetUtilityButtonGroup()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        // Generated implementations: 1, 8 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        // cmp x10, x9
        // cmp x10, x9
        UnresolvedCall();
        if (x8 != 0) goto B6;
        goto B15;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B15;

    B6:
        goto B9;

    B7:

    B8:
        UnresolvedCall();
        if (x8 == 0) goto B15;

    B9:
        // cmp w23, w9
        if (ArmCondition.GE) goto B14;
        if (x20 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x0 != 0) goto B8;
        UnresolvedCall();

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    public void ChangePlaceType(EditTargetUtilityButtonGroup.PlacedType type)
    {
        // cmp w8, w1
        if (ArmCondition.EQ) goto B11;
        if (x0 == 0) goto B12;
        _ = UnityEngine.RectTransform.anchorMin;
        if (x0 == 0) goto B12;
        _ = UnityEngine.RectTransform.pivot;
        // cmp w19, #1
        if (ArmCondition.NE) goto B6;
        if (x0 != 0) goto B7;
        goto B12;

    B6:
        if (x0 == 0) goto B12;

    B7:
        _ = UnityEngine.RectTransform.anchorMin;
        if (x0 == 0) goto B12;
        UnityEngine.RectTransform.set_anchorMin(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.RectTransform.set_anchorMax(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.RectTransform.set_pivot(/* … */);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void Hide()
    {
        if (x0 == 0) goto B6;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x1 == 0) goto B3;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);

    B3:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B6:
        UnresolvedCall();
    }

    private IEnumerator OnHideCoroutine()
    {
        // Generated implementations: 6, 360 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private IEnumerator OnShowCoroutine()
    {
        // Generated implementations: 6, 384 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public void Refresh()
    {
        return;
    }

    public void SetForceShowStatus(bool show)
    {
        if (x0 == 0) goto B3;
        // cmp w1, #0
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B3:
        UnresolvedCall();
    }

    public void Show()
    {
        if (x0 == 0) goto B6;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x1 == 0) goto B3;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);

    B3:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B6:
        UnresolvedCall();
    }

    public Button.ButtonClickedEvent get_OnSelectedLayerBack()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public Button.ButtonClickedEvent get_OnSelectedLayerDown()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public Button.ButtonClickedEvent get_OnSelectedLayerFront()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public Button.ButtonClickedEvent get_OnSelectedLayerUp()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public RectTransform get_RectTransform()
    {
        return Result();
    }

    public EditCommandType get_SelectedType()
    {
        return Result();
    }

    private void set_SelectedType(EditCommandType value)
    {
        return;
    }

}
