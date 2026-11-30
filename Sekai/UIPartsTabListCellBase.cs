// Sekai.UIPartsTabListCellBase
namespace Sekai;

class UIPartsTabListCellBase
{
    public UIPartsTabListCellBase()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public virtual void ChangeNotSelectedDisplay()
    {
        return;
    }

    public virtual void ChangeSelectDisplay()
    {
        return;
    }

    public virtual void OnClick()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    public void ReverseSubTabListArrowRotation()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B3:
        if (x0 == 0) goto B14;
        _ = UnityEngine.GameObject.transform;
        if (w8 == 0) goto B11;
        if (x0 == 0) goto B14;
        // cmp x9, x8
        if (ArmCondition.NE) goto B14;
        goto B13;

    B8:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B10:
        return;

    B11:
        if (x0 == 0) goto B14;
        // cmp x9, x8
        if (ArmCondition.NE) goto B14;

    B13:
        TailCall(UnityEngine.Transform.set_rotation);

    B14:
        UnresolvedCall();
    }

    public void SetSubTabListArrowRotation(bool reverse)
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B3:
        if (x0 == 0) goto B15;
        _ = UnityEngine.GameObject.transform;
        if (w19 == 0) goto B11;
        if (x0 == 0) goto B15;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B14;
        goto B15;

    B8:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B10:
        return;

    B11:
        if (x0 == 0) goto B15;
        // cmp x9, x8
        if (ArmCondition.NE) goto B15;

    B14:
        TailCall(UnityEngine.Transform.set_rotation);

    B15:
        UnresolvedCall();
    }

    public virtual void Setup(UIPartsTabListCellBase.ViewData data, Action<UIPartsTabListCellBase.ViewData> onSelect)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B12;

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;

    B5:
        if (w8 == 0) goto B15;

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B7:
        if (x0 == 0) goto B17;
        _ = UnityEngine.GameObject.gameObject;
        if (x19 == 0) goto B17;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B17;
        TailCall(UnityEngine.GameObject.SetActive);

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B13:
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B6;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    public bool get_IsShowBadge()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B8:
        UnresolvedCall();
    }

    public void set_IsShowBadge(bool value)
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
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.GameObject.SetActive);

    B8:
        UnresolvedCall();
    }

}
