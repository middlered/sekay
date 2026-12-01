// Sekai.Gacha.CharacterSelect.UIPartsCharacterIconSelectButton
namespace Sekai.Gacha.CharacterSelect;

class UIPartsCharacterIconSelectButton
{
    public UIPartsCharacterIconSelectButton()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnButtonClicked()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B3:
        if (x8 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B9;
        TailCall(UnityEngine.Events.UnityEvent.RemoveListener);

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void SetLabelActive(bool isActive)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void SetSelected(bool isSelected)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void Setup(int characterId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B11;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B3:
        if (w8 == 0) goto B14;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B15;

    B5:
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B6:
        if (w9 == 0) goto B19;

    B7:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

    B8:
        if (x0 == 0) goto B21;
        TailCall(UnityEngine.GameObject.SetActive);

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B12:
        if (x0 == 0) goto B21;
        UIPartsCharacterIcon.set_CharacterId(/* … */);
        if (w8 != 0) goto B4;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B15:
        if (x8 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B21;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B18:
        UnresolvedCall();
        if (w9 != 0) goto B7;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B20:
        return;

    B21:
        UnresolvedCall();
    }

    public int get_CharacterId()
    {
        return Result();
    }

    public bool get_IsSelected()
    {
        return Result();
    }

}
