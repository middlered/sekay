// Sekai.Core.VirtualLive.VirtualLiveItemMessageDialog
namespace Sekai.Core.VirtualLive;

class VirtualLiveItemMessageDialog
{
    public VirtualLiveItemMessageDialog()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private bool CheckNGWord(string message)
    {
        NGWordChecker.CheckNGWords(/* … */);
        if (x0 == 0) goto B2;
        UnityEngine.GameObject.SetActive(/* … */);
        return Result();

    B2:
        UnresolvedCall();
    }

    public void CloseDialog(bool avoidKeyboard = false)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        if (x0 == 0) goto B8;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x8 == 0) goto B12;
        CallIndirect(x9);

    B12:
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);

    B13:
        return;

    B8:
        UnresolvedCall();
    }

    private MasterVirtualLiveCheerMessage GetMasterFromMessageLengthLimit(int messageLengthLimit, CheerMessageResourceType resourceType)
    {
        if (x9 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;
        goto B4;

    B3:
        if (ArmCondition.EQ) goto B8;

    B4:
        if (x0 == 0) goto B9;
        // cmp w10, w2
        if (ArmCondition.NE) goto B3;
        // cmp w10, w1
        if (ArmCondition.NE) goto B3;
        return Result();

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    private MasterVirtualLiveCheerMessage GetMasterFromQuantity(int quantity, CheerMessageResourceType resourceType)
    {
        if (x23 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B3:
        if (x22 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        ColorfulPassUtility.GetVirtualLiveCheerMessageCost(/* … */);
        // cmp w9, w19
        // ccmp w0, w20, #0, eq
        // ccmp w8, w20, #8, le
        if (ArmCondition.LT) goto B10;
        goto B12;

    B9:
        // cmp w9, w19
        // ccmp w0, w20, #0, eq
        // ccmp w8, w20, #8, le
        if (ArmCondition.GE) goto B12;

    B10:
        // cmp w24, w8
        if (ArmCondition.LT) goto B3;

    B11:

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    private MasterVirtualLiveCheerMessage GetNextSizeMasterFromQuantity(int quantity, CheerMessageResourceType resourceType)
    {
        if (x23 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B3:
        if (x22 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        ColorfulPassUtility.GetVirtualLiveCheerMessageCost(/* … */);
        // cmp w8, w19
        // ccmp w0, w20, #8, eq
        if (ArmCondition.LT) goto B10;
        goto B12;

    B9:
        // cmp w8, w19
        // ccmp w0, w20, #8, eq
        if (ArmCondition.GE) goto B12;

    B10:
        // cmp w24, w8
        if (ArmCondition.LT) goto B3;

    B11:

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    public bool IsSelectedMessageQuantity(VirtualLiveCurrencyType currencyType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, #0
        return Result();

    B4:
        UnresolvedCall();
    }

    private void OnChangeMessageInputField(string message)
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x3);

    B5:
        UnresolvedCall();
    }

    private void OnChangeQuantitySlider(float quantity)
    {
        // Generated implementations: 1, 24 bytes total.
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
        if (x0 == 0) goto B94;
        _ = UnityEngine.UI.Slider.normalizedValue;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B6;
        if (x0 == 0) goto B94;
        _ = UnityEngine.UI.Slider.normalizedValue;
        // fcmp s0, #0.0
        goto B7;

    B6:

    B7:
        if (x8 == 0) goto B94;
        if (x8 == 0) goto B94;
        if ((w8 & (1UL << 0)) == 0) goto B13;
        Extensions.VirtualLiveCurrencyTypeExtensions.ToCheerMessageResourceType(/* … */);
        // fcmp s0, s1
        Core.VirtualLive.VirtualLiveItemMessageDialog.GetMasterFromQuantity(/* … */);
        if (x0 == 0) goto B14;

    B11:
        // fcmp s8, s0
        Core.VirtualLive.VirtualLiveItemMessageDialog.SetQuantity(/* … */);

    B12:
        return;

    B13:
        // fcmp s8, s0
        TailCall(Sekai.Core.VirtualLive.VirtualLiveItemMessageDialog.SetQuantity);

    B14:
        if (w8 == 0) goto B92;
        if (x1 == 0) goto B18;

    B91:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B94;

    B81:
        if (x9 == 0) goto B82;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B24;

    B82:
        UnresolvedCall();
        goto B83;

    B92:
        UnresolvedCall();
        if (x1 != 0) goto B91;

    B18:
        if (w9 != 0) goto B93;
        UnresolvedCall();

    B93:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B81;

    B94:
        UnresolvedCall();

    B27:

    B83:
        CallIndirect(x9);

    B29:
        if (x22 == 0) goto B61;
        if (x9 == 0) goto B34;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        goto B36;

    B35:

    B36:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B49;
        if (x22 == 0) goto B63;
        if (x9 == 0) goto B42;

    B40:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B43;
        if (ArmCondition.NE) goto B40;

    B42:
        UnresolvedCall();
        goto B95;

    B43:

    B95:
        CallIndirect(x8);
        ColorfulPassUtility.GetVirtualLiveCheerMessageCost(/* … */);
        if (x23 == 0) goto B64;
        Extensions.VirtualLiveCurrencyTypeExtensions.ToCheerMessageResourceType(/* … */);
        // cmp w23, w0
        // ccmp w21, w22, #0, eq
        if (ArmCondition.GT) goto B29;
        if (x0 == 0) goto B66;
        // fcmp s1, s2
        // fcmp s0, s2
        // fcmp s0, s1
        CallIndirect(x9);
        Core.VirtualLive.VirtualLiveItemMessageDialog.SetQuantity(/* … */);
        if (x22 != 0) goto B50;
        goto B57;

    B49:
        if (x22 == 0) goto B57;

    B50:
        if (x9 == 0) goto B54;

    B52:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B55;
        if (ArmCondition.NE) goto B52;

    B54:
        UnresolvedCall();
        goto B56;

    B55:

    B56:
        CallIndirect(x8);

    B57:
        if (x21 != 0) goto B65;
        // cmp w23, #5
        if (ArmCondition.EQ) goto B11;
        if (w23 == 0) goto B11;
        goto B12;

    B61:
        UnresolvedCall();
        goto B67;

    B63:
        UnresolvedCall();
        goto B67;

    B64:
        UnresolvedCall();
        goto B67;

    B65:
        UnresolvedCall();

    B66:
        UnresolvedCall();

    B67:
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;

    B75:
        // cmp w1, #1
        if (ArmCondition.NE) goto B79;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B50;
        goto B57;

    B79:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnEndEditMessageField(string message)
    {
        if (x0 == 0) goto B2;
        CallIndirect(x9);
        // fcmp s0, s1
        TailCall(Sekai.Core.VirtualLive.VirtualLiveItemMessageDialog.ValidateInputField);

    B2:
        UnresolvedCall();
    }

    private void OnEndEditQuantityField(string quantityText)
    {
        System.Int32.TryParse(/* … */);
        if (w8 == 0) goto B3;
        if (x0 == 0) goto B5;
        // fcmp s1, s2
        // fcmp s0, s2
        // fcmp s0, s1
        CallIndirect(x9);
        Core.VirtualLive.VirtualLiveItemMessageDialog.SetQuantity(/* … */);
        return;

    B3:
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        // fcmp s0, s1
        Core.VirtualLive.VirtualLiveItemMessageDialog.SetQuantity(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    private void OnSendInputMessage(bool isAnonymous)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B13;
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

    B13:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B10;
        UnresolvedCall();
        if (x8 == 0) goto B10;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B9;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B10;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

    B9:
        TailCall(Sekai.Core.VirtualLive.VirtualLiveItemMessageDialog.SendInputMessage);

    B10:
        UnresolvedCall();
    }

    public void OpenDialog(VirtualLiveCurrencyType currencyType, int haveQuantity, int coin, int jewel, int paidJewel, int messageLengthLimit = -1, List<long> startTempLimitTimestampList)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B44;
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B44:
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        if (x8 == 0) goto B33;
        if ((w8 & (1UL << 0)) == 0) goto B34;

    B5:
        if (w8 == 0) goto B35;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TailCall(CP.LogUtility.LogError);

    B11:
        if (x0 == 0) goto B43;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x26 == 0) goto B43;
        CallIndirect(x9);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x25 == 0) goto B43;
        CallIndirect(x9);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x24 == 0) goto B43;
        CallIndirect(x9);
        Extensions.VirtualLiveCurrencyTypeExtensions.ToCheerMessageResourceType(/* … */);
        if (x0 == 0) goto B43;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B43;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Core.VirtualLive.VirtualLiveItemMessageDialog.ResetValues(/* … */);
        // cmp w20, #1
        if (ArmCondition.LT) goto B36;
        if (x8 == 0) goto B43;
        // cmp w9, #1
        if (ArmCondition.LT) goto B40;
        goto B26;

    B25:
        if (ArmCondition.EQ) goto B40;

    B26:
        if (x0 == 0) goto B43;
        // cmp w10, w23
        if (ArmCondition.NE) goto B25;
        // cmp w10, w20
        if (ArmCondition.NE) goto B25;
        if (x8 == 0) goto B43;
        if (x8 == 0) goto B43;
        // cmp w8, #1
        if (ArmCondition.NE) goto B39;
        ColorfulPassUtility.GetVirtualLiveCheerMessageCost(/* … */);
        goto B40;

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B34:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B35:
        UnresolvedCall();
        goto B6;

    B36:
        if (x0 == 0) goto B43;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B43;
        goto B49;

    B39:

    B40:
        if (x0 == 0) goto B43;

    B49:
        CallIndirect(x9);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        return;

    B43:
        UnresolvedCall();
    }

    private void ResetInputField()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TMPro.TMP_InputField.set_text(/* … */);
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    private void ResetValues(VirtualLiveCurrencyType currencyType, int min, int max, int haveQuantity, bool withoutInput = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B31;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B31;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B31;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B31;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w24 & (1UL << 0)) != 0) goto B32;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x0 == 0) goto B31;
        TMPro.TMP_InputField.set_text(/* … */);
        UnresolvedCall();

    B32:
        Extensions.VirtualLiveCurrencyTypeExtensions.ToCheerMessageResourceType(/* … */);
        Core.VirtualLive.VirtualLiveItemMessageDialog.GetMasterFromQuantity(/* … */);
        if (x8 == 0) goto B14;
        if (x0 != 0) goto B15;
        goto B31;

    B14:
        if (x0 == 0) goto B31;

    B15:
        TMPro.TMP_InputField.set_characterLimit(/* … */);
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x0 == 0) goto B31;
        UnityEngine.UI.Slider.set_minValue(/* … */);
        if (x0 == 0) goto B31;
        // cmp w22, w21
        UnityEngine.UI.Slider.set_maxValue(/* … */);
        if (x0 == 0) goto B31;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w22, w21
        if (ArmCondition.LE) goto B23;
        if (x0 == 0) goto B31;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B23:
        if (x0 == 0) goto B31;
        CallIndirect(x9);
        Core.VirtualLive.VirtualLiveItemMessageDialog.SetQuantity(/* … */);
        if (x8 == 0) goto B31;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B31;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x0 == 0) goto B31;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B31;
        // cmp w20, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B31;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B31;
        // cmp w20, #1
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w20, #3
        Core.VirtualLive.VirtualLiveItemMessageDialog.SetupOverrideCostLabel(/* … */);
        return;

    B31:
        UnresolvedCall();
    }

    private void SendInputMessage(bool isAnonymous)
    {
        // Generated implementations: 2, 168 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B30:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B27;
        UnresolvedCall();
        if (x8 == 0) goto B27;
        UnresolvedCall();
        if (x0 == 0) goto B27;
        CallIndirect(x9);
        if (x0 == 0) goto B18;
        if (x0 == 0) goto B27;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        Extensions.VirtualLiveCurrencyTypeExtensions.ToCheerMessageResourceType(/* … */);
        Core.VirtualLive.VirtualLiveItemMessageDialog.GetMasterFromQuantity(/* … */);
        if (x0 == 0) goto B27;
        if (x0 == 0) goto B27;
        if (x8 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        ColorfulPassUtility.GetVirtualLiveCheerMessageCost(/* … */);
        // cmp x0, #0
        if (x0 == 0) goto B27;

    B12:
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x24 == 0) goto B27;
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        goto B23;

    B18:
        if (x8 == 0) goto B20;
        CallIndirect(x9);

    B20:
        Core.VirtualLive.VirtualLiveItemMessageDialog.CloseDialog(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B22:

    B23:
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        if (x0 == 0) goto B27;
        TMPro.TMP_InputField.set_text(/* … */);
        UnresolvedCall();
        return;

    B27:
        UnresolvedCall();
    }

    private void SendMessageItem(string message, bool isAnonymous)
    {
        if (x9 == 0) goto B5;
        CallIndirect(x10);

    B5:
        return;
    }

    private void SetQuantity(int baseQuantity, bool isRound, bool saveCache = true)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w22 != 0) goto B5;

    B2:
        if (x19 != 0) goto B6;
        goto B22;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w22 == 0) goto B2;

    B5:
        if (x19 == 0) goto B22;

    B6:
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B22;
        // cmp x0, #0
        TMPro.TMP_InputField.set_text(/* … */);
        if (w20 == 0) goto B25;
        if (x0 == 0) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B25:
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        if (x0 == 0) goto B22;
        CallIndirect(x9);
        if (x20 == 0) goto B22;
        // fcmp s0, s1
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B14:
        Core.VirtualLive.VirtualLiveItemMessageDialog.ValidateInputField(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;
        if (x8 == 0) goto B22;
        if (x8 == 0) goto B22;
        // cmp w8, #1
        if (ArmCondition.NE) goto B21;
        Extensions.VirtualLiveCurrencyTypeExtensions.ToCheerMessageResourceType(/* … */);
        Core.VirtualLive.VirtualLiveItemMessageDialog.GetMasterFromQuantity(/* … */);
        if (x0 == 0) goto B21;
        if (x0 == 0) goto B22;
        CallIndirect(x9);
        Core.VirtualLive.VirtualLiveItemMessageDialog.SetQuantity(/* … */);

    B21:
        return;

    B22:
        UnresolvedCall();
    }

    public void Setup(VirtualLiveController controller)
    {
        // Generated implementations: 7, 248 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B153;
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B153:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x24 == 0) goto B215;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B215;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B215;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B215;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x0 == 0) goto B215;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x8 == 0) goto B215;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B215;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B215;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B215;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B215;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B215;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B215;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B215;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B215;
        if (x8 == 0) goto B215;
        if (x8 == 0) goto B123;
        if (x0 != 0) goto B154;
        goto B215;

    B123:
        if (x0 == 0) goto B215;

    B154:
        MasterDataManager.GetMasterVirtualLiveCheerMessageFromType(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w9 == 0) goto B156;
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 == 0) goto B129;

    B126:
        System.Enum.GetValues(/* … */);
        if (x0 != 0) goto B157;
        goto B215;

    B156:
        UnresolvedCall();
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B126;

    B129:
        UnresolvedCall();
        System.Enum.GetValues(/* … */);
        if (x0 == 0) goto B215;

    B157:
        System.Array.GetEnumerator(/* … */);
        if (x0 == 0) goto B58;

    B28:
        if (x9 == 0) goto B32;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B30;

    B32:
        UnresolvedCall();
        goto B34;

    B33:

    B34:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B59;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x27 == 0) goto B211;
        if (x9 == 0) goto B40;

    B38:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B41;
        if (ArmCondition.NE) goto B38;

    B40:
        UnresolvedCall();
        goto B132;

    B41:

    B132:
        CallIndirect(x8);
        if (x26 == 0) goto B213;
        if (x0 == 0) goto B213;
        // cmp x8, x9
        if (ArmCondition.NE) goto B212;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B164;
        if (x20 != 0) goto B163;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B163:
        System.Linq.Enumerable.Min<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B137;
        if (x20 != 0) goto B165;
        goto B51;

    B164:
        goto B166;

    B137:
        UnresolvedCall();
        if (x20 != 0) goto B165;

    B51:
        if (w9 != 0) goto B53;
        UnresolvedCall();

    B53:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B165:
        System.Linq.Enumerable.Max<__Il2CppFullySharedGenericType>(/* … */);

    B166:
        UnresolvedCall();
        CallConstructor<System.Tuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B214;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x26 != 0) goto B28;

    B58:
        UnresolvedCall();
        goto B87;

    B59:

    B60:
        UnresolvedCall();
        if (x0 == 0) goto B168;
        if (x9 == 0) goto B142;

    B63:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B66;
        if (ArmCondition.NE) goto B63;

    B142:
        UnresolvedCall();
        goto B143;

    B66:

    B143:
        CallIndirect(x9);

    B168:
        if (x24 != 0) goto B218;
        // cmp w20, #9
        if (ArmCondition.EQ) goto B171;
        if (w20 != 0) goto B210;

    B171:
        if (w9 != 0) goto B173;
        UnresolvedCall();

    B173:
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B175;
        UnresolvedCall();

    B175:
        System.Enum.GetValues(/* … */);
        if (x0 == 0) goto B215;
        System.Array.GetEnumerator(/* … */);
        if (x0 == 0) goto B216;
        goto B178;

    B177:
        if (x24 == 0) goto B216;

    B178:
        if (x9 == 0) goto B182;

    B180:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B183;
        if (ArmCondition.NE) goto B180;

    B182:
        UnresolvedCall();
        goto B184;

    B183:

    B184:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B199;
        if (x24 == 0) goto B82;
        if (x9 == 0) goto B190;

    B188:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B191;
        if (ArmCondition.NE) goto B188;

    B190:
        UnresolvedCall();
        goto B192;

    B191:

    B192:
        CallIndirect(x8);
        if (x0 == 0) goto B81;
        // cmp x8, x9
        if (ArmCondition.NE) goto B217;
        UnresolvedCall();
        // cmp w24, #2
        if (ArmCondition.EQ) goto B177;
        Extensions.VirtualLiveCurrencyTypeExtensions.ToCheerMessageResourceType(/* … */);
        if (x20 == 0) goto B85;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B83;
        UnresolvedCall();
        UnresolvedCall();
        if (x25 == 0) goto B86;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B84;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B177;

    B199:
        UnresolvedCall();
        if (x0 == 0) goto B68;

    B200:
        if (x9 == 0) goto B204;

    B202:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B205;
        if (ArmCondition.NE) goto B202;

    B204:
        UnresolvedCall();
        goto B206;

    B205:

    B206:
        CallIndirect(x9);

    B68:
        if (x22 != 0) goto B89;
        // cmp w20, #0xc
        if (ArmCondition.EQ) goto B69;
        if (w20 != 0) goto B210;

    B69:
        if (x0 == 0) goto B215;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B215;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B215;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B215;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B215;
        Core.VirtualLive.VirtualLiveItemMessageDialog.ResetValues(/* … */);
        if (x8 == 0) goto B215;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B215;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B215;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B215;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B215;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B215;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);

    B210:
        return;

    B211:
        UnresolvedCall();
        goto B87;

    B212:
        UnresolvedCall();
        goto B87;

    B213:
        UnresolvedCall();
        goto B87;

    B214:
        UnresolvedCall();
        goto B87;

    B215:
        UnresolvedCall();

    B216:
        UnresolvedCall();
        goto B87;

    B217:
        UnresolvedCall();
        goto B87;

    B81:
        UnresolvedCall();
        goto B87;

    B82:
        UnresolvedCall();
        goto B87;

    B83:
        UnresolvedCall();
        goto B87;

    B84:
        UnresolvedCall();
        goto B87;

    B85:
        UnresolvedCall();
        goto B87;

    B86:
        UnresolvedCall();

    B87:

    B218:
        UnresolvedCall();

    B89:
        UnresolvedCall();
        goto B231;
        goto B231;
        goto B231;
        goto B231;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B231;
        goto B231;
        goto B231;
        goto B231;
        goto B223;
        goto B223;
        goto B223;
        goto B231;
        goto B231;
        goto B231;
        goto B231;
        goto B231;
        goto B223;
        goto B223;
        goto B231;

    B223:
        // cmp w1, #1
        if (ArmCondition.NE) goto B226;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B200;
        goto B68;

    B226:
        UnresolvedCall();
        goto B234;
        goto B231;
        goto B231;
        goto B231;
        goto B231;

    B231:
        // cmp w1, #1
        if (ArmCondition.NE) goto B233;
        UnresolvedCall();
        UnresolvedCall();
        goto B60;

    B233:
        UnresolvedCall();

    B234:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupOverrideCostLabel(bool isActive)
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
        if (w20 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        _ = Core.VirtualLive.VirtualLiveOverrideCostData.IconAssetbundleName;
        if (x19 != 0) goto B12;

    B10:
        UnresolvedCall();

    B11:
        if (x0 == 0) goto B10;

    B12:
        TailCall(Sekai.UIPartsVirtualLiveOverrideCostIcon.Setup);
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B31;
        if ((w8 & (1UL << 0)) == 0) goto B6;
        goto B47;

    B6:
        if (x8 == 0) goto B31;

    B47:
        if (x0 == 0) goto B31;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B31;
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        if (w8 == 0) goto B14;

    B13:
        return;

    B14:
        if (x0 == 0) goto B31;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B31;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B31;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B18:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        if ((w9 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B50:
        if ((w9 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        _ = ClientConfig.VirtualLive.VirtualLiveItemSendTempLimitTime;
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        TimeUtility.SecToTimestamp(/* … */);
        TimeUtility.GetCurrentTimestamp(/* … */);
        // cmp x8, x0
        if (ArmCondition.LE) goto B18;
        if (x0 == 0) goto B32;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B33;
        UnityEngine.Behaviour.set_enabled(/* … */);

    B30:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        return;

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        goto B34;

    B33:
        UnresolvedCall();

    B34:
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;

    B40:
        // cmp w1, #1
        if (ArmCondition.NE) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B13;
        UnresolvedCall();

    B43:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateDialog(VirtualLiveCurrencyType currencyType, int haveQuantity)
    {
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B25:
        // cmp w8, #1
        if (ArmCondition.NE) goto B37;
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        Extensions.VirtualLiveCurrencyTypeExtensions.ToCheerMessageResourceType(/* … */);
        // fcmp s8, s0
        Core.VirtualLive.VirtualLiveItemMessageDialog.GetMasterFromQuantity(/* … */);
        if (x0 == 0) goto B24;
        Extensions.VirtualLiveCurrencyTypeExtensions.ToCheerMessageResourceType(/* … */);
        if (x0 == 0) goto B24;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B24;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Core.VirtualLive.VirtualLiveItemMessageDialog.ResetValues(/* … */);
        if (x8 == 0) goto B24;
        // cmp w9, #1
        if (ArmCondition.LT) goto B20;
        goto B13;

    B12:
        if (ArmCondition.EQ) goto B20;

    B13:
        if (x0 == 0) goto B24;
        // cmp w10, w22
        if (ArmCondition.NE) goto B12;
        // cmp w10, w25
        if (ArmCondition.NE) goto B12;
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.NE) goto B30;
        ColorfulPassUtility.GetVirtualLiveCheerMessageCost(/* … */);
        goto B20;

    B30:

    B20:
        if (x0 == 0) goto B24;
        CallIndirect(x9);

    B37:
        return;

    B24:
        UnresolvedCall();
    }

    private bool ValidateInputField(int quantity)
    {
        if ((w8 & (1UL << 0)) != 0) goto B60;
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
        UnresolvedCall();
        UnresolvedCall();

    B60:
        Extensions.VirtualLiveCurrencyTypeExtensions.ToCheerMessageResourceType(/* … */);
        Core.VirtualLive.VirtualLiveItemMessageDialog.GetMasterFromQuantity(/* … */);
        if (x0 == 0) goto B63;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        WordingManager.Get(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Format(/* … */);
        if (x21 == 0) goto B49;
        CallIndirect(x9);
        if (x8 == 0) goto B49;
        if (x8 == 0) goto B49;
        // cmp w24, w25
        if (ArmCondition.LE) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B49;
        if (w8 == 0) goto B50;
        UnresolvedCall();
        PaletteUtility.GetColorCode(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B50;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B50;
        UnresolvedCall();
        if (x8 == 0) goto B49;
        if (x8 == 0) goto B49;
        System.Int32.ToString(/* … */);
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B50;
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.LS) goto B50;
        UnresolvedCall();
        System.Int32.ToString(/* … */);
        // cmp w8, #5
        if (ArmCondition.LS) goto B50;
        UnresolvedCall();
        System.String.Concat(/* … */);
        goto B20;

    B19:
        System.Int32.ToString(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);

    B20:
        if (x21 == 0) goto B49;
        CallIndirect(x9);
        if (x8 == 0) goto B49;
        // cmp w24, w25
        if (w9 != 0) goto B29;
        UnresolvedCall();

    B29:
        if (x21 == 0) goto B49;
        CallIndirect(x9);
        if (x0 == 0) goto B49;
        // cmp w24, w25
        UnityEngine.GameObject.SetActive(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B49;
        AssetManager.LoadResource<object>(/* … */);
        if (x0 == 0) goto B49;
        CallIndirect(x9);
        Extensions.VirtualLiveCurrencyTypeExtensions.ToCheerMessageResourceType(/* … */);
        // fcmp s8, s0
        Core.VirtualLive.VirtualLiveItemMessageDialog.GetMasterFromQuantity(/* … */);
        if (x0 == 0) goto B49;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B49;
        UnityEngine.U2D.SpriteAtlas.GetSprite(/* … */);
        if (x22 == 0) goto B49;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        ColorUtility.Create(/* … */);
        if (x21 == 0) goto B49;
        CallIndirect(x9);
        if (x8 == 0) goto B49;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B44;
        if (x8 == 0) goto B49;
        NGWordChecker.CheckNGWords(/* … */);
        if (x0 == 0) goto B49;
        UnityEngine.GameObject.SetActive(/* … */);

    B44:
        if (x8 == 0) goto B49;
        // cmp w24, w25
        UnresolvedCall();
        if (x0 == 0) goto B49;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B49;
        UnityEngine.Behaviour.set_enabled(/* … */);

    B63:
        // cmp x20, #0
        return Result();

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
    }

    public Action get_OnCloseDialog()
    {
        return Result();
    }

    public void set_OnCloseDialog(Action value)
    {
        TailCall(Unresolved);
    }

}
