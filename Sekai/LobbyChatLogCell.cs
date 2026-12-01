// Sekai.LobbyChatLogCell
namespace Sekai;

class LobbyChatLogCell
{
    public LobbyChatLogCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void ChangeBlockStatus(bool enable)
    {
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B28;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B28;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B28;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        if (x0 == 0) goto B28;
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B28;
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B28;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x0 == 0) goto B28;
        CallIndirect(x9);
        if (x20 == 0) goto B28;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B28;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B28;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B28;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x20 == 0) goto B28;
        TailCall(UnityEngine.RectTransform.set_sizeDelta);

    B17:
        if (x0 == 0) goto B28;
        CallIndirect(x9);
        if (x0 == 0) goto B28;
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B28;
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B28;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x0 == 0) goto B28;
        CallIndirect(x9);
        if (x20 == 0) goto B28;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B28;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B28;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B28;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x20 == 0) goto B28;
        TailCall(UnityEngine.RectTransform.set_sizeDelta);

    B28:
        UnresolvedCall();
    }

    public void ChangeTapImageAlpha(float alpha)
    {
        TailCall(Sekai.Extensions.GraphicExtensions.SetOpacity);
    }

    public float GetCellHeight()
    {
        return Result();
    }

    private void SetButton(string userId)
    {
        // Generated implementations: 1, 132 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B16;
        UI.CustomImage.set_Alpha(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        System.Int64.ToString(/* … */);
        System.String.op_Equality(/* … */);
        if (w8 == 0) goto B10;
        if (x0 == 0) goto B16;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B10:
        if (x0 == 0) goto B16;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x19 == 0) goto B16;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B16:
        UnresolvedCall();
    }

    public void Setup(LobbyChatLogCell.ViewData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        System.Int64.ToString(/* … */);
        System.String.op_Equality(/* … */);
        LobbyChatLogCell.SetupName(/* … */);
        LobbyChatLogCell.SetupContent(/* … */);
        LobbyChatLogCell.SetButton(/* … */);
        TailCall(Sekai.LobbyChatLogCell.SetupColor);

    B7:
        UnresolvedCall();
    }

    private void SetupColor()
    {
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        // cmp w9, #1
        if (ArmCondition.NE) goto B9;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 == 0) goto B15;
        CallIndirect(x9);
        if (x0 == 0) goto B15;
        goto B19;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x20 == 0) goto B15;
        CallIndirect(x9);
        if (x0 == 0) goto B15;

    B19:
        CallIndirect(x9);
        if (x0 == 0) goto B15;
        TailJumpIndirect(x2);

    B15:
        UnresolvedCall();
    }

    private void SetupContent(string message)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Text.StringBuilder>(/* … */);
        // fcmp s8, s0
        // ccmp w22, #1, #8, ne
        if (ArmCondition.LT) goto B7;
        if (x21 == 0) goto B24;

    B6:
        System.Text.StringBuilder.Append(/* … */);
        if (ArmCondition.NE) goto B6;

    B7:
        if (x21 == 0) goto B24;
        System.Text.StringBuilder.Append(/* … */);
        CallIndirect(x9);
        if (x20 == 0) goto B24;
        CallIndirect(x9);
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        if (x0 == 0) goto B24;
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B24;
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B24;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        if (x20 == 0) goto B24;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B24;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B24;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B24;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x20 == 0) goto B24;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B24;
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        if (x20 == 0) goto B24;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        return;

    B24:
        UnresolvedCall();
    }

    private void SetupName(string nameText)
    {
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (x0 == 0) goto B7;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B7;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B7;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x20 == 0) goto B7;
        TailCall(UnityEngine.RectTransform.set_sizeDelta);

    B7:
        UnresolvedCall();
    }

    public Vector3 get_ButtonRootPosition()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Transform.get_position);

    B5:
        UnresolvedCall();
    }

    public bool get_Selected()
    {
        return Result();
    }

    public void set_Selected(bool value)
    {
        // cmp w1, #0
        TailCall(Sekai.Extensions.GraphicExtensions.SetOpacity);
    }

}
