// Sekai.Mysekai.ContentList.ContentListSelectorCell
namespace Sekai.Mysekai.ContentList;

class ContentListSelectorCell
{
    public ContentListSelectorCell()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.UIPartsSelectorCell..ctor);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.UIPartsSelectorCell..ctor);
    }

    protected override Color GetTextColor(bool isSelected)
    {
        // cmp w1, #0
        return Result();
    }

    public void SetHorizontalFitUnconstrained()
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
        TailCall(UnityEngine.UI.ContentSizeFitter.set_horizontalFit);

    B8:
        UnresolvedCall();
    }

    public void SetMission(bool isMission)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void SetMissionIconPositionOffset(Vector2 offset)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B18;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B3;
        // cmp x9, x8
        if (ArmCondition.NE) goto B3;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;
        _ = UnityEngine.RectTransform.anchoredPosition;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B17:
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        return;

    B18:
        UnresolvedCall();
    }

    public void SetMissionIconScale(float scale)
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
        if (x0 == 0) goto B9;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.Transform.set_localScale);

    B9:
        UnresolvedCall();
    }

    public override void SetSelected(bool isSelected)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UI.UIPartsSelectorCellBase<object>.SetSelected(/* … */);
        if (x21 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B7;

    B5:
        if (x0 == 0) goto B21;
        TailCall(Sekai.UI.CustomImage.SetActive);

    B7:
        if ((w20 & (1UL << 0)) == 0) goto B10;
        if (x8 == 0) goto B21;
        goto B12;

    B10:
        if (x8 == 0) goto B21;

    B12:
        if (x0 == 0) goto B21;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if ((w20 & (1UL << 0)) == 0) goto B25;
        if (x8 == 0) goto B21;
        goto B18;

    B25:
        if (x8 == 0) goto B21;

    B18:
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        if (x19 == 0) goto B21;
        if (w9 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnityEngine.Object.op_Inequality(/* … */);
        TailCall(Sekai.UI.CustomImage.SetActive);

    B21:
        UnresolvedCall();
    }

}
