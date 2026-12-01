// Sekai.CustomProfile.ProfileSelectCell
namespace Sekai.CustomProfile;

class ProfileSelectCell
{
    public ProfileSelectCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ClearCache()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.Destroy(/* … */);
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.UI.RawImage.set_texture);

    B7:
        UnresolvedCall();
    }

    public void SetActiveLoadIndicator(bool active)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void SetCopy(bool isSelected)
    {
        if (x0 == 0) goto B9;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        if (x0 == 0) goto B9;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.GameObject.SetActive);

    B9:
        UnresolvedCall();
    }

    private void SetCopySelect(bool isSelected)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void SetEmptyCopy(Texture2D texture)
    {
        if (x0 == 0) goto B10;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        if (x0 == 0) goto B10;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        CustomProfile.ProfileSelectCell.SetTexture(/* … */);
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.GameObject.SetActive);

    B10:
        UnresolvedCall();
    }

    public void SetNonCopy()
    {
        if (x0 == 0) goto B9;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        if (x0 == 0) goto B9;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.GameObject.SetActive);

    B9:
        UnresolvedCall();
    }

    private void SetNonCopyableFilter(bool isFilter)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void SetSelect(bool isSelected, bool isSorting)
    {
        if (w2 == 0) goto B4;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.GameObject.SetActive);

    B7:
        UnresolvedCall();
    }

    public void SetTexture(Texture2D texture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if (x21 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        UnityEngine.Object.op_Equality(/* … */);
        if (x20 == 0) goto B9;
        TailCall(UnityEngine.GameObject.SetActive);

    B9:
        UnresolvedCall();
    }

    public void Setup(int cardId, bool isEmpty, Action<int> clickEvent)
    {
        // Generated implementations: 1, 72 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StopAllCoroutines(/* … */);
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B20;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B13;
        if (x20 == 0) goto B21;
        // cmp x9, x8

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        goto B18;

    B13:
        if (x20 == 0) goto B22;
        // cmp x9, x8

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:

    B18:
        if (x20 == 0) goto B20;
        UnityEngine.RectTransform.set_pivot(/* … */);
        TailCall(Sekai.CustomProfile.ProfileSelectCell.SetNonCopy);

    B20:
        UnresolvedCall();
    }

    public int get_CardId()
    {
        return Result();
    }

    public bool get_IsSelect()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B5:
        UnresolvedCall();
    }

    public Texture get_Texture()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    private void set_CardId(int value)
    {
        return;
    }

}
