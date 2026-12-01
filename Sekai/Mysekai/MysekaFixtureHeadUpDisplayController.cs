// Sekai.Mysekai.MysekaFixtureHeadUpDisplayController
namespace Sekai.Mysekai;

class MysekaFixtureHeadUpDisplayController
{
    public MysekaFixtureHeadUpDisplayController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void ClearConvertFixtureList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Keys;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;

    B6:
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnityEngine.Object.Destroy(/* … */);
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        // cmp x22, x8
        if (ArmCondition.LT) goto B6;

    B12:
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    public void Dispose()
    {
        TailCall(Sekai.Mysekai.MysekaFixtureHeadUpDisplayController.ClearConvertFixtureList);
    }

    private void HideAll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B22:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        goto B5;

    B13:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        goto B18;
        goto B18;

    B18:
        // cmp w1, #1
        if (ArmCondition.NE) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B14;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Refresh()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Mysekai.MysekaiUtility.IsNormalGameAtOwnerMysekai(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        Mysekai.MysekaFixtureHeadUpDisplayController.ShowAtCurrentSite(/* … */);
        TailCall(Sekai.Mysekai.MysekaFixtureHeadUpDisplayController.RefreshConvertFixture);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Mysekai.MysekaiUtility.IsNormalGameAtOwnerMysekai(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        TailCall(Sekai.Mysekai.MysekaFixtureHeadUpDisplayController.HideAll);
    }

    private void RefreshConvertFixture()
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B81;
        _ = Mysekai.MysekaiConvertSlotStateDetector.HasCompleteSlot;
        if ((w0 & (1UL << 0)) == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B81;
        Mysekai.FixtureManager.GetSystemFixtureList(/* … */);
        if (x0 == 0) goto B81;
        if (x9 == 0) goto B117;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B119;
        if (ArmCondition.NE) goto B8;

    B117:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B14;
        goto B77;

    B11:
        TailCall(Sekai.Mysekai.MysekaFixtureHeadUpDisplayController.ClearConvertFixtureList);

    B119:
        CallIndirect(x9);
        if (x0 == 0) goto B77;

    B14:
        goto B16;

    B15:
        if (x21 == 0) goto B77;

    B16:
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        goto B22;

    B21:

    B22:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B35;
        if (x21 == 0) goto B80;
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        goto B30;

    B29:

    B30:
        CallIndirect(x8);
        if (x0 == 0) goto B78;
        _ = Mysekai.FixtureController.LocatedSiteType;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B79;
        // cmp w22, w8
        if (ArmCondition.NE) goto B15;
        _ = Mysekai.FixtureController.UId;
        if (x20 == 0) goto B83;
        UnresolvedCall();
        goto B15;

    B35:
        if (x22 == 0) goto B43;

    B36:
        if (x9 == 0) goto B40;

    B38:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B41;
        if (ArmCondition.NE) goto B38;

    B40:
        UnresolvedCall();
        goto B42;

    B41:

    B42:
        CallIndirect(x8);

    B43:
        if (x21 != 0) goto B108;
        // cmp w23, #5
        if (ArmCondition.EQ) goto B46;
        if (w23 != 0) goto B76;

    B46:
        if (x20 == 0) goto B81;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B50;

    B48:
        if (x22 == 0) goto B84;

    B49:
        Mysekai.FixtureAttentionHeadUpDisplay.Refresh(/* … */);

    B50:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B63;
        if ((w9 & (1UL << 0)) != 0) goto B120;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B55;
        goto B56;

    B120:
        if ((w9 & (1UL << 0)) != 0) goto B56;

    B55:
        UnresolvedCall();

    B56:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B82;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B48;
        if (w8 != 0) goto B60;
        UnresolvedCall();

    B60:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B85;
        Mysekai.FixtureAttentionHeadUpDisplay.Setup(/* … */);
        if (x0 == 0) goto B86;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B49;

    B63:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B64:
        if (x0 == 0) goto B81;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Keys;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B81;
        // cmp w8, #1
        if (ArmCondition.LT) goto B76;
        goto B71;

    B121:
        UnityEngine.Object.Destroy(/* … */);
        if (x0 == 0) goto B81;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B122:
        // cmp x23, x8
        if (ArmCondition.GE) goto B76;

    B71:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B122;
        if (x0 == 0) goto B81;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B81;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B121;
        UnresolvedCall();
        goto B121;

    B76:
        return;

    B77:
        UnresolvedCall();
        goto B87;

    B78:
        UnresolvedCall();
        goto B87;

    B79:
        UnresolvedCall();
        goto B87;

    B80:
        UnresolvedCall();
        goto B87;

    B81:
        UnresolvedCall();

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
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B111;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B111;
        goto B111;
        goto B111;
        goto B111;
        goto B111;
        goto B111;
        goto B111;

    B106:
        // cmp w1, #1
        if (ArmCondition.NE) goto B109;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B64;

    B108:
        UnresolvedCall();

    B109:
        UnresolvedCall();
        goto B115;
        goto B111;

    B111:
        // cmp w1, #1
        if (ArmCondition.NE) goto B114;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B36;
        goto B43;

    B114:
        UnresolvedCall();

    B115:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void ShowAtCurrentSite()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = Mysekai.Site.SiteManager.Instance;
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B4:
        return;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B6:
        if (x0 == 0) goto B21;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B21;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x19 == 0) goto B18;

    B10:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if ((w9 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B37:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B20;
        Mysekai.FixtureAttentionHeadUpDisplay.SetupView(/* … */);
        goto B10;

    B18:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B22;

    B19:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        return;

    B20:
        UnresolvedCall();
        goto B27;

    B21:
        UnresolvedCall();

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();

    B27:
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;

    B33:
        // cmp w1, #1
        if (ArmCondition.NE) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B4;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
