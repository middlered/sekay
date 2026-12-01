// Sekai.RateChoiceCardList
namespace Sekai;

class RateChoiceCardList
{
    public RateChoiceCardList()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void CreateCell()
    {
        // Generated implementations: 2, 136 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B17;
        _ = MasterRateChoiceGachaWishModel.SelectCount;
        // cmp w0, #1
        if (ArmCondition.LT) goto B16;

    B5:
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x8 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B13;

    B10:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 != 0) goto B14;
        goto B17;

    B12:
        if (x8 != 0) goto B10;

    B13:
        if (x22 == 0) goto B17;

    B14:
        RateChoiceGachaSelectedCardListCell.Setup(/* … */);
        if (x0 == 0) goto B17;
        UnresolvedCall();
        // cmp w20, w21
        if (ArmCondition.NE) goto B5;

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B17;
        // cmp w20, #1
        if (ArmCondition.MI) goto B12;
        goto B6;

    B5:
        UnityEngine.Object.Destroy(/* … */);
        // cmp w20, #0
        if (ArmCondition.LE) goto B11;

    B6:
        if (x0 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B17;
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B5;
        UnresolvedCall();
        goto B5;

    B11:
        if (x21 == 0) goto B17;

    B12:
        UnresolvedCall();
        if (w0 == 0) goto B16;
        // cmp w2, #1
        if (ArmCondition.LT) goto B15;
        System.Array.Clear(/* … */);

    B15:
        return;

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    private float GetGridHeight()
    {
        if (x0 == 0) goto B23;
        _ = MasterRateChoiceGachaWishModel.SelectCount;
        // cmp w0, #0
        if (ArmCondition.LE) goto B11;
        if (x8 == 0) goto B23;
        // cmp w9, #2
        if (ArmCondition.EQ) goto B16;
        // cmp w9, #1
        if (ArmCondition.NE) goto B17;
        // cmp w8, #1
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        // fcmp s0, s1
        if (x8 != 0) goto B18;
        goto B23;

    B11:
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        _ = UnityEngine.RectOffset.top;
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        _ = UnityEngine.RectOffset.bottom;
        return Result();

    B16:
        // cmp w9, #1
        goto B18;

    B17:

    B18:
        if (x0 == 0) goto B23;
        _ = UnityEngine.RectOffset.top;
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        _ = UnityEngine.RectOffset.bottom;
        if (x8 == 0) goto B23;
        return Result();

    B23:
        UnresolvedCall();
    }

    public float GetGridWidth()
    {
        if (x0 == 0) goto B7;
        _ = MasterRateChoiceGachaWishModel.SelectCount;
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        _ = UnityEngine.RectOffset.left;
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        _ = UnityEngine.RectOffset.right;
        if (x8 == 0) goto B7;
        return Result();

    B7:
        UnresolvedCall();
    }

    private Color GetHeaderColor()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B19;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B6;
        // cmp w8, #2
        if (ArmCondition.NE) goto B7;
        TailCall(Sekai.PaletteUtility.GetColor);

    B6:
        TailCall(Sekai.PaletteUtility.GetColor);

    B7:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B9:
        if (w8 == 0) goto B17;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CP.LogUtility.LogError(/* … */);
        PaletteUtility.GetColor(/* … */);
        return Result();

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B19:
        UnresolvedCall();
    }

    private string GetHeaderText()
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

    B2:
        if (x8 == 0) goto B23;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B8;
        // cmp w8, #2
        if (ArmCondition.NE) goto B11;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        TailCall(Sekai.WordingManager.Get);

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TailCall(Sekai.WordingManager.Get);

    B11:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B13:
        if (w8 == 0) goto B21;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B23:
        UnresolvedCall();
    }

    public float GetHeight()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B3;
        _ = UnityEngine.RectTransform.rect;
        RateChoiceCardList.GetGridHeight(/* … */);
        return Result();

    B3:
        UnresolvedCall();
    }

    public void HideSelectedFrame()
    {
        TailCall(Sekai.RateChoiceCardList.RefreshSelectedFrame);
    }

    private void RefreshSelectedFrame()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        goto B5;

    B4:
        if (x0 == 0) goto B14;

    B5:
        // cmp w20, w8
        if (ArmCondition.GE) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w20, w9
        if (ArmCondition.NE) goto B10;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        UI.CustomImage.Show(/* … */);
        goto B4;

    B10:
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        UI.CustomImage.Hide(/* … */);
        goto B4;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public void SetHeaderWidth(float width)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.RectTransform.SetSizeWithCurrentAnchors);

    B3:
        UnresolvedCall();
    }

    public void Setup(MasterRateChoiceGachaWishModel rateChoiceGachaWish, Action<MasterRateChoiceGachaWishModel, int, MasterGachaDetail> onClickCell, Action<MasterRateChoiceGachaWishModel, int, MasterGachaDetail> onLongPressCell)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        RateChoiceCardList.SetupHeader(/* … */);
        TailCall(Sekai.RateChoiceCardList.CreateCell);
    }

    private void SetupHeader()
    {
        RateChoiceCardList.GetHeaderText(/* … */);
        if (x0 == 0) goto B4;
        UI.CustomTextMesh.SetText(/* … */);
        RateChoiceCardList.GetHeaderColor(/* … */);
        if (x0 == 0) goto B4;
        CallIndirect(x9);
        if (x0 == 0) goto B4;
        TailJumpIndirect(x2);

    B4:
        UnresolvedCall();
    }

    public void ShowSelectedFrame(int cellIndex)
    {
        TailCall(Sekai.RateChoiceCardList.RefreshSelectedFrame);
    }

    public void UpdateCards(IReadOnlyList<MasterGachaDetail> selectedDetails)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B24;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B10;
        goto B24;

    B9:
        CallIndirect(x8);
        if (x0 == 0) goto B24;

    B10:
        goto B13;

    B11:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B24;
        RateChoiceGachaSelectedCardListCell.SetEmpty(/* … */);
        if (x0 == 0) goto B24;

    B13:
        // cmp w22, w8
        if (ArmCondition.GE) goto B25;
        // cmp w22, w21
        if (ArmCondition.GE) goto B11;
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        goto B21;

    B20:

    B21:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<RateChoiceGachaSelectedCardListCell.ViewData>(/* … */);
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B24;
        RateChoiceGachaSelectedCardListCell.SetCard(/* … */);
        if (x0 != 0) goto B13;

    B24:
        UnresolvedCall();

    B25:
        RateChoiceCardList.RefreshSelectedFrame(/* … */);
        return;
    }

}
