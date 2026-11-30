// Sekai.Mysekai.MysekaiPresetCell
namespace Sekai.Mysekai;

class MysekaiPresetCell
{
    public MysekaiPresetCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ClearCache()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B5:
        if (x8 == 0) goto B12;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Object.Destroy(/* … */);
        if (x0 == 0) goto B12;
        TailCall(UnityEngine.UI.RawImage.set_texture);

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public int GetCurrentPhenomenaId()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public string GetLayoutName()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public Texture2D GetTexture()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B5;
        // cmp x10, x9
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public bool HasData()
    {
        // cmp x8, #0
        return Result();
    }

    private void OnEditSlotName(UserMysekaiSiteHousingPresetSlot slotData, bool isLock, Action<int, string> onEndEditName, string str)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x23 == 0) goto B20;
        if ((w22 & (1UL << 0)) != 0) goto B20;
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B12;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        WordingManager.Get(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B21;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (x8 != 0) goto B14;
        goto B21;

    B12:
        NGWordChecker.CheckNGWords(/* … */);
        if (w0 == 0) goto B17;
        NGWordChecker.ShowNGWordSubWindow(/* … */);
        if (x8 == 0) goto B21;

    B14:
        if (x1 == 0) goto B20;
        if (x0 == 0) goto B21;
        TailCall(TMPro.TMP_InputField.set_text);

    B17:
        if (x0 == 0) goto B21;
        TMPro.TMP_InputField.set_text(/* … */);
        if (x21 == 0) goto B20;
        CallIndirect(x8);

    B20:
        return;

    B21:
        UnresolvedCall();
    }

    public void SetLoading(bool isLoading)
    {
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w20 == 0) goto B6;
        TailCall(Sekai.Mysekai.MysekaiPresetCell.ClearCache);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void SetSelect(bool isSelected)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void SetTexture(Texture2D texture)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B8;

    B3:
        Mysekai.MysekaiPresetCell.ClearCache(/* … */);
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        TailCall(UnityEngine.GameObject.SetActive);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B8:
        if (x0 == 0) goto B12;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x20 == 0) goto B12;
        CallIndirect(x9);
        CallIndirect(x9);
        if (x21 == 0) goto B12;
        UnityEngine.UI.AspectRatioFitter.set_aspectRatio(/* … */);
        TailCall(Sekai.Mysekai.MysekaiPresetCell.SetLoading);

    B12:
        UnresolvedCall();
    }

    public void Setup(UserMysekaiSiteHousingPresetSlot slotData, int slotID, bool isLock, Action<MysekaiPresetCell> clickEvent, Action<int, string> onEndEditName)
    {
        // Generated implementations: 2, 92 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (x20 == 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StopAllCoroutines(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B24;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (w8 == 0) goto B7;
        if (x0 != 0) goto B8;
        goto B24;

    B7:
        // cmp x8, #0
        if (x0 == 0) goto B24;

    B8:
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w8 == 0) goto B11;
        if (x0 != 0) goto B12;
        goto B24;

    B11:
        // cmp x8, #0
        if (x0 == 0) goto B24;

    B12:
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B24;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B20;
        if (x1 == 0) goto B20;
        if (x0 == 0) goto B24;
        TailCall(TMPro.TMP_InputField.set_text);

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        WordingManager.Get(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x19 == 0) goto B24;
        TMPro.TMP_InputField.set_text(/* … */);
        return;

    B24:
        UnresolvedCall();
    }

    public bool get_IsCellLock()
    {
        return Result();
    }

    public int get_SlotID()
    {
        return Result();
    }

    public string get_ThumbnailPath()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    private void set_IsCellLock(bool value)
    {
        return;
    }

    private void set_SlotID(int value)
    {
        return;
    }

}
