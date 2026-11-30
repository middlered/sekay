// Sekai.UnitIconFancyScroll
namespace Sekai;

class UnitIconFancyScroll
{
    public UnitIconFancyScroll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.FancyScrollView.CustomFancyScrollView<__Il2CppFullySharedGenericType, object>..ctor);
    }

    private void ChangeStateParam(bool isOpen)
    {
        if (x0 == 0) goto B4;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
    }

    public virtual void Close()
    {
        UnitIconFancyScroll.OnCompleteCloseTween(/* … */);
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B4;
        TailJumpIndirect(x2);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public int FindIndex(int colorId)
    {
        // Generated implementations: 1, 120 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B11;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        CallIndirect(x8);
        return Result();

    B11:
        UnresolvedCall();
    }

    public VirtualLivePenlightSelectorUnitIconConfiguration GetItemByIndex(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B20;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if ((w19 & (1UL << 31)) == 0) goto B10;
        goto B17;

    B9:
        CallIndirect(x8);
        if ((w19 & (1UL << 31)) != 0) goto B17;

    B10:
        // cmp w0, w19
        if (ArmCondition.LT) goto B17;
        if (x20 == 0) goto B20;
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B19;

    B17:
        return Result();

    B18:

    B19:
        TailJumpIndirect(x3);

    B20:
        UnresolvedCall();
    }

    protected override void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        FancyScrollView.CustomFancyScrollView<__Il2CppFullySharedGenericType, object>.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public bool IsInAreaWindowRect(Vector2 localPointerPos, Canvas canvas)
    {
        if (x1 == 0) goto B5;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B5;
        UnityEngine.Transform.InverseTransformPoint(/* … */);
        if (x0 == 0) goto B5;
        _ = UnityEngine.RectTransform.rect;
        // fcmp s8, s0
        return Result();

    B5:
        UnresolvedCall();
    }

    private void OnClick(int index)
    {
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

    B2:
        // cmp w8, w20
        if (ArmCondition.EQ) goto B5;
        if (x0 == 0) goto B53;
        CallIndirect(x9);

    B5:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B14;
        if (w8 != 0) goto B21;
        if (x21 == 0) goto B53;
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B34;
        goto B53;

    B14:
        if (x21 == 0) goto B53;
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B41;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B42;
        goto B53;

    B21:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B29;
        if ((w8 & (1UL << 0)) == 0) goto B30;

    B23:
        if (w8 == 0) goto B31;

    B24:
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        CP.LogUtility.LogError(/* … */);
        goto B50;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B30:
        UnresolvedCall();
        if (w8 != 0) goto B24;

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B33:
        CallIndirect(x8);
        if (x0 == 0) goto B53;

    B34:
        if (w8 == 0) goto B37;
        if (x21 != 0) goto B38;
        goto B50;

    B37:
        UnresolvedCall();
        if (x21 == 0) goto B50;

    B38:
        _ = MasterPenlightColorModel.IsExist;
        if (w0 == 0) goto B50;
        if (x0 == 0) goto B53;
        goto B49;

    B41:
        CallIndirect(x8);
        if (x0 == 0) goto B53;

    B42:
        if (w8 == 0) goto B45;
        if (x21 != 0) goto B46;
        goto B50;

    B45:
        UnresolvedCall();
        if (x21 == 0) goto B50;

    B46:
        _ = MasterSubGameCharacterPenlightColorModel.IsExist;
        if (w0 == 0) goto B50;
        if (x0 == 0) goto B53;

    B49:
        VirtualLivePenlightSelector.SetUnitType(/* … */);

    B50:
        FancyScrollView.CustomFancyScrollView<__Il2CppFullySharedGenericType, object>.SelectCell(/* … */);
        if (x8 == 0) goto B53;
        if (x0 == 0) goto B53;
        VirtualLivePenlightSelector.CloseUnitSelector(/* … */);
        return;

    B53:
        UnresolvedCall();
    }

    private void OnCompleteCloseTween()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B5;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    private void OnCompleteOpenTween()
    {
        if (x0 == 0) goto B4;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
    }

    public void Open()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B5;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void ScrollImmediate(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(FancyScrollView.Scroller.ScrollTo);

    B5:
        UnresolvedCall();
    }

    public void Setup(VirtualLivePenlightSelector parentSelector, VirtualLivePenlightSelector.DisplayType displayType)
    {
        // Generated implementations: 1, 88 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    protected override void UpdatePosition(float position)
    {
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

    B2:
        FancyScrollView.FancyScrollView<__Il2CppFullySharedGenericType, object>.UpdatePosition(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B52;
        if (w8 == 0) goto B13;
        if (w8 == 0) goto B14;

    B5:
        // fcmp s0, s1
        if (x20 == 0) goto B55;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        CallIndirect(x8);
        if ((w20 & (1UL << 31)) != 0) goto B16;

    B11:
        if (x21 != 0) goto B24;
        goto B55;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B14:
        UnresolvedCall();
        goto B5;

    B15:
        CallIndirect(x8);
        if ((w20 & (1UL << 31)) == 0) goto B11;

    B16:
        if (x21 == 0) goto B55;
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        goto B23;

    B22:

    B23:
        CallIndirect(x8);
        if (x21 == 0) goto B55;

    B24:
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B31;
        goto B55;

    B30:
        CallIndirect(x8);
        if (x0 == 0) goto B55;

    B31:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        if (x22 == 0) goto B55;
        if (x9 == 0) goto B38;

    B36:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B40;
        if (ArmCondition.NE) goto B36;

    B38:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B41;
        goto B55;

    B40:
        CallIndirect(x8);
        if (x0 == 0) goto B55;

    B41:
        if (x21 == 0) goto B55;
        _ = MasterPenlightColorModel.IsExist;
        if (w0 == 0) goto B45;
        if (x0 == 0) goto B55;
        goto B49;

    B45:
        if (x22 == 0) goto B55;
        _ = MasterSubGameCharacterPenlightColorModel.IsExist;
        if (w0 == 0) goto B50;
        if (x0 == 0) goto B55;

    B49:
        VirtualLivePenlightSelector.SetUnitType(/* … */);

    B50:
        if (x8 == 0) goto B55;
        // cmp w9, w20
        if (ArmCondition.NE) goto B53;

    B52:
        return;

    B53:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B55;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B55:
        UnresolvedCall();
    }

    protected override GameObject get_CellPrefab()
    {
        return Result();
    }

    public bool get_IsOpen()
    {
        return Result();
    }

    protected void set_IsOpen(bool value)
    {
        return;
    }

}
