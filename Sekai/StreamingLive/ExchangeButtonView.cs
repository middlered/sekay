// Sekai.StreamingLive.ExchangeButtonView
namespace Sekai.StreamingLive;

class ExchangeButtonView
{
    public ExchangeButtonView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetupView(ExchangeButtonView.ViewModel viewModel, int index)
    {
        // Generated implementations: 1, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B74;
        UnresolvedCall();
        if (x8 == 0) goto B11;
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B74;
        CallIndirect(x9);
        if (x8 == 0) goto B74;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B20;
        // cmp w8, #7
        if (ArmCondition.EQ) goto B24;
        // cmp w8, #6
        if (ArmCondition.NE) goto B27;
        if (x0 != 0) goto B22;
        goto B74;

    B11:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B74;
        _ = UnityEngine.Object.name;
        System.String.Concat(/* … */);
        if (x8 == 0) goto B56;
        if ((w8 & (1UL << 0)) == 0) goto B57;

    B14:
        if (w8 == 0) goto B58;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        TailCall(CP.LogUtility.LogError);

    B20:
        if (x0 == 0) goto B74;

    B22:
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 != 0) goto B35;
        goto B74;

    B24:
        if (x0 == 0) goto B74;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 != 0) goto B35;
        goto B74;

    B27:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B65;
        if ((w8 & (1UL << 0)) == 0) goto B66;

    B29:
        if (w8 == 0) goto B67;

    B30:
        if ((w8 & (1UL << 0)) != 0) goto B32;

    B31:
        UnresolvedCall();

    B32:
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        CP.LogUtility.LogError(/* … */);
        if (x0 == 0) goto B74;

    B35:
        AtlasImage.set_SpriteName(/* … */);
        if (x8 == 0) goto B74;
        if (x0 == 0) goto B74;
        CallIndirect(x9);
        if (x0 == 0) goto B74;
        _ = TMPro.TMP_Text.rectTransform;
        if (x8 == 0) goto B74;
        if (w9 == 0) goto B42;
        if (w9 != 0) goto B42;
        if (w8 == 0) goto B69;

    B42:
        if (x0 == 0) goto B74;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x22 == 0) goto B74;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x8 == 0) goto B74;

    B45:
        if (w9 == 0) goto B48;
        if (x0 != 0) goto B49;
        goto B74;

    B48:
        // cmp w8, #0
        if (x0 == 0) goto B74;

    B49:
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B74;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x8 == 0) goto B74;
        if (w9 != 0) goto B53;
        if (w8 == 0) goto B60;

    B53:
        if (x0 == 0) goto B74;
        UnityEngine.UI.Selectable.set_interactable(/* … */);

    B55:
        return;

    B56:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B57:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B58:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B60:
        if (x8 == 0) goto B74;
        if (x0 == 0) goto B74;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B74;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x19 == 0) goto B74;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        goto B55;

    B65:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B29;

    B66:
        UnresolvedCall();
        if (w8 != 0) goto B30;

    B67:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B31;
        goto B32;

    B69:
        if (x0 == 0) goto B74;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B74;
        if (x0 == 0) goto B74;
        UI.CustomTextMesh.SetText(/* … */);
        if (x22 == 0) goto B74;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x8 != 0) goto B45;

    B74:
        UnresolvedCall();
    }

}
