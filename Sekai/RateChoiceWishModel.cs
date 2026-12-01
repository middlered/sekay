// Sekai.RateChoiceWishModel
namespace Sekai;

class RateChoiceWishModel
{
    public RateChoiceWishModel(MasterRateChoiceGachaWishModel gachaWish)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public void AddCard(MasterGachaDetail detail)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B24;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B24;

    B6:
        if (x0 == 0) goto B24;
        _ = MasterRateChoiceGachaWishModel.SelectCount;
        // cmp w21, w8
        if (ArmCondition.GE) goto B10;
        if (x0 == 0) goto B24;
        UnresolvedCall();
        return;

    B10:
        if (x0 == 0) goto B24;
        UnresolvedCall();
        if (x0 == 0) goto B24;
        _ = MasterRateChoiceGachaWishModel.SelectCount;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B14:
        if (w8 == 0) goto B22;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        CP.LogUtility.LogError(/* … */);
        return;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B24:
        UnresolvedCall();
    }

    public void ClearDirty()
    {
        return;
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        UnresolvedCall();
        if (w0 == 0) goto B7;
        // cmp w2, #1
        if (ArmCondition.LT) goto B6;
        System.Array.Clear(/* … */);

    B6:
        return;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void RemoveCard(MasterGachaDetail detail)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        if (x20 == 0) goto B24;

    B5:
        // cmp w21, w8
        if (ArmCondition.GE) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B9;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B16;
        if (x0 != 0) goto B5;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B12:
        if (w8 == 0) goto B21;

    B13:
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B14:
        if (w8 == 0) goto B23;

    B15:
        CP.LogUtility.LogError(/* … */);
        goto B18;

    B16:
        if (x0 == 0) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B23:
        UnresolvedCall();
        goto B15;

    B24:
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
    }

    public void ReplaceCard(MasterGachaDetail replaceSourceDetail, MasterGachaDetail replaceDestinationDetail)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        if (x21 == 0) goto B24;

    B5:
        // cmp w22, w8
        if (ArmCondition.GE) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B9;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B16;
        if (x0 != 0) goto B5;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B12:
        if (w8 == 0) goto B21;

    B13:
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B14:
        if (w8 == 0) goto B23;

    B15:
        CP.LogUtility.LogError(/* … */);
        goto B18;

    B16:
        if (x0 == 0) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B23:
        UnresolvedCall();
        goto B15;

    B24:
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
    }

    public void ResetSelectedCards()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        UnresolvedCall();
        if (w0 == 0) goto B7;
        // cmp w2, #1
        if (ArmCondition.LT) goto B6;
        System.Array.Clear(/* … */);

    B6:
        return;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void SwapCards(MasterGachaDetail swapSourceDetail, MasterGachaDetail swapDestinationDetail)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        if (x21 == 0) goto B35;
        if (x20 == 0) goto B16;
        goto B7;

    B6:
        // cmp w8, w9
        if (x0 == 0) goto B11;

    B7:
        // cmp w24, w8
        if (ArmCondition.GE) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B11;
        // cmp w8, w9
        if (ArmCondition.NE) goto B6;
        if (x0 != 0) goto B7;

    B11:
        UnresolvedCall();

    B12:
        if ((w23 & (1UL << 31)) != 0) goto B22;
        if ((w22 & (1UL << 31)) != 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B31;

    B16:
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;

    B18:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B11;
        // cmp w8, w9
        if (ArmCondition.NE) goto B11;
        if (x0 == 0) goto B11;
        // cmp w22, w8
        if (ArmCondition.LT) goto B18;

    B22:
        UnresolvedCall();
        if (x20 == 0) goto B11;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B32;
        if ((w8 & (1UL << 0)) == 0) goto B33;

    B25:
        if (w8 == 0) goto B34;

    B26:
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        CP.LogUtility.LogError(/* … */);

    B31:
        return;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B33:
        UnresolvedCall();
        if (w8 != 0) goto B26;

    B34:
        UnresolvedCall();
        goto B26;

    B35:
        // cmp w9, #1
        if (ArmCondition.LT) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
    }

    public bool get_CanAddCard()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        _ = MasterRateChoiceGachaWishModel.SelectCount;
        // cmp w19, w0
        return Result();

    B5:
        UnresolvedCall();
    }

    public MasterRateChoiceGachaWishModel get_GachaWish()
    {
        return Result();
    }

    public bool get_IsDirty()
    {
        return Result();
    }

    public IReadOnlyList<MasterGachaDetail> get_SelectedGachaDetails()
    {
        return Result();
    }

    private void set_IsDirty(bool value)
    {
        return;
    }

}
