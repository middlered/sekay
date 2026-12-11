// Sekai.CustomProfile.CustomProfileSelectHonorSubWindow
namespace Sekai.CustomProfile;

class CustomProfileSelectHonorSubWindow
{
    public CustomProfileSelectHonorSubWindow()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    public override void Close()
    {
        UnityEngine.MonoBehaviour.StopAllCoroutines(/* … */);
        TailCall(Sekai.SubWindowDialog.Close);
    }

    private IEnumerator CreateAssetCacheCoroutine(CustomProfileSelectHonorSubWindow.TabIndex tab)
    {
        // Generated implementations: 13, 3656 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private List<ValueTuple<HonorUtility.HonorGroupData, ProfileHonorButton.ViewData>> CreateBondsViewData()
    {
        // Generated implementations: 2, 80 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        BondsUtility.GetUserBondHonors(/* … */);
        if (x0 == 0) goto B84;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if ((w9 & (1UL << 0)) != 0) goto B119;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B119:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B120;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B120:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B18;
        if (x21 != 0) goto B22;
        goto B19;

    B18:
        UnresolvedCall();
        if (x21 != 0) goto B22;

    B19:
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B22:
        if (x19 == 0) goto B75;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        goto B4;

    B24:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B25:
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B28;

    B26:
        if (w8 == 0) goto B72;

    B27:
        CP.LogUtility.LogError(/* … */);

    B28:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B73;
        if ((w9 & (1UL << 0)) != 0) goto B121;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B33;
        goto B34;

    B121:
        if ((w9 & (1UL << 0)) != 0) goto B34;

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B122;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B38;
        goto B39;

    B122:
        if ((w9 & (1UL << 0)) != 0) goto B39;

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B76;
        // cmp w8, #1
        if (ArmCondition.LT) goto B44;
        if ((w9 & (1UL << 0)) != 0) goto B123;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B48;
        goto B49;

    B44:
        if (x8 == 0) goto B66;
        if ((w8 & (1UL << 0)) == 0) goto B67;
        goto B68;

    B123:
        if ((w9 & (1UL << 0)) != 0) goto B49;

    B48:
        UnresolvedCall();

    B49:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B77;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B79;
        BondsUtility.FindMasterBondsHonorWordsHasUser(/* … */);
        if (w8 == 0) goto B54;
        if (x21 != 0) goto B58;
        goto B55;

    B54:
        UnresolvedCall();
        if (x21 != 0) goto B58;

    B55:
        if (w9 != 0) goto B57;
        UnresolvedCall();

    B57:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B58:
        if (x20 == 0) goto B80;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        // cmp w8, #0
        if (x24 == 0) goto B81;
        // cmp w8, #0
        if (ArmCondition.LE) goto B63;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B82;
        goto B64;

    B63:

    B64:
        UnresolvedCall();
        CallConstructor<CustomProfile.ProfileHonorButton.ViewData>(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B78;
        UnresolvedCall();
        goto B28;

    B66:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B68;

    B67:
        UnresolvedCall();

    B68:
        if (w8 != 0) goto B70;
        UnresolvedCall();

    B70:
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        goto B26;

    B72:
        UnresolvedCall();
        goto B27;

    B73:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B74:
        return Result();

    B75:
        UnresolvedCall();
        goto B83;

    B76:
        UnresolvedCall();
        goto B83;

    B77:
        UnresolvedCall();
        goto B83;

    B78:
        UnresolvedCall();
        goto B83;

    B79:
        UnresolvedCall();
        goto B83;

    B80:
        UnresolvedCall();
        goto B83;

    B81:
        UnresolvedCall();
        goto B83;

    B82:
        UnresolvedCall();

    B83:

    B84:
        UnresolvedCall();
        goto B109;
        goto B109;
        goto B114;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B114;
        goto B109;
        goto B114;
        goto B109;
        goto B114;
        goto B114;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;

    B109:
        // cmp w1, #1
        if (ArmCondition.NE) goto B112;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B74;
        UnresolvedCall();

    B112:
        UnresolvedCall();
        goto B118;
        goto B114;

    B114:
        // cmp w1, #1
        if (ArmCondition.NE) goto B117;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B25;
        UnresolvedCall();

    B117:
        UnresolvedCall();

    B118:
        UnresolvedCall();
        UnresolvedCall();
    }

    private List<ValueTuple<HonorUtility.HonorGroupData, ProfileHonorButton.ViewData>> CreateHonorViewDataBy(string filterType)
    {
        // Generated implementations: 1, 40 bytes total.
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

    B2:
        if (x8 == 0) goto B47;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B47;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B7;

    B5:
        if (w8 == 0) goto B37;

    B6:
        CP.LogUtility.LogError(/* … */);

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B38;
        if ((w9 & (1UL << 0)) != 0) goto B81;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B81:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B48;
        _ = HonorUtility.HonorGroupData.MainViewData;
        _ = HonorUtility.HonorGroupData.MainViewData;
        if (x0 == 0) goto B49;
        if (x8 == 0) goto B19;
        _ = HonorUtility.HonorGroupData.MainViewData;
        if (x0 == 0) goto B50;
        if (x8 == 0) goto B24;
        goto B25;

    B19:
        if (x22 == 0) goto B52;
        if (x8 == 0) goto B51;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B31;
        if ((w8 & (1UL << 0)) == 0) goto B32;
        goto B33;

    B24:

    B25:
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x22 == 0) goto B54;
        if (x8 == 0) goto B56;
        if (x9 == 0) goto B53;
        UnresolvedCall();
        CallConstructor<CustomProfile.ProfileHonorButton.ViewData>(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B55;
        UnresolvedCall();
        goto B7;

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B33;

    B32:
        UnresolvedCall();

    B33:
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        goto B5;

    B37:
        UnresolvedCall();
        goto B6;

    B38:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B39:
        if (w8 == 0) goto B43;
        if (x20 == 0) goto B44;

    B41:
        if (x19 == 0) goto B47;

    B42:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        return Result();

    B43:
        UnresolvedCall();
        if (x20 != 0) goto B41;

    B44:
        if (w9 != 0) goto B46;
        UnresolvedCall();

    B46:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B42;

    B47:
        UnresolvedCall();

    B48:
        UnresolvedCall();
        goto B57;

    B49:
        UnresolvedCall();
        goto B57;

    B50:
        UnresolvedCall();
        goto B57;

    B51:
        UnresolvedCall();
        goto B57;

    B52:
        UnresolvedCall();
        goto B57;

    B53:
        UnresolvedCall();
        goto B57;

    B54:
        UnresolvedCall();
        goto B57;

    B55:
        UnresolvedCall();
        goto B57;

    B56:
        UnresolvedCall();

    B57:
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;

    B82:
        // cmp w1, #1
        if (ArmCondition.NE) goto B85;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B39;
        UnresolvedCall();

    B85:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public List<ValueTuple<HonorUtility.HonorGroupData, ProfileHonorButton.ViewData>> GetHonorListInCurrentState()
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
        if (x0 == 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B52;
        if (x0 == 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.GT) goto B33;
        if (w8 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B36;
        CustomProfile.CustomProfileSelectHonorSubWindow.CreateBondsViewData(/* … */);
        goto B38;

    B33:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B13;
        // cmp w8, #3
        if (ArmCondition.NE) goto B36;
        CustomProfile.CustomProfileSelectHonorSubWindow.CreateHonorViewDataBy(/* … */);
        CustomProfile.CustomProfileSelectHonorSubWindow.CreateHonorViewDataBy(/* … */);
        System.Linq.Enumerable.Concat<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 != 0) goto B46;
        UnresolvedCall();

    B46:
        if (x1 != 0) goto B50;
        if (w10 != 0) goto B49;
        UnresolvedCall();

    B49:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B50:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        CustomProfile.CustomProfileSelectHonorSubWindow.CreateHonorViewDataBy(/* … */);
        if (x20 == 0) goto B28;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        CustomProfile.CustomProfileSelectHonorSubWindow.CreateHonorViewDataBy(/* … */);
        if (x20 == 0) goto B28;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        goto B39;

    B36:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        goto B39;

    B8:
        goto B37;

    B13:

    B37:
        CustomProfile.CustomProfileSelectHonorSubWindow.CreateHonorViewDataBy(/* … */);

    B38:

    B39:
        if (x0 == 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B28;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (w0 == 0) goto B52;
        if (x0 == 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();

    B51:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);

    B52:
        return Result();

    B28:
        UnresolvedCall();
    }

    private void OnToggleChange(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    private void OnUpdateItem(int dataIndex, int itemIndex, GameObject obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (x22 == 0) goto B11;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);

    B8:
        if (x8 == 0) goto B10;
        CallIndirect(x9);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public UniTask<bool> RefreshItemAsync(int dataIndex, ProfileHonorButton.ViewData viewData, ProfileHonorButton instance)
    {
        // Async MoveNext: 976 bytes, 58 blocks, 23 conditional branches.
        // Async call: Sekai.CustomProfile.ProfileHonorButton.RefreshAsync x1
        // Async call: Sekai.CustomProfile.ProfileHonorButton.SetShowLoadIndicator x1
        // Generated implementations: 2, 1068 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void RefreshList(int dataCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.NE) goto B30;
        if (x0 == 0) goto B7;
        FixedSizeReuseScroller.Refresh(/* … */);
        goto B23;

    B30:
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        if (x22 == 0) goto B7;
        FixedSizeReuseScroller.GetScrollPosition(/* … */);
        if (x21 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B7;
        FixedSizeReuseScroller.Refresh(/* … */);
        if (x0 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();

    B37:
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B23;
        if (x21 == 0) goto B7;
        FixedSizeReuseScroller.SetScrollPosition(/* … */);

    B23:
        if (x0 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B7;
        // cmp w19, #1
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public void SelectHonor(GenerateHonorData generateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.BinarySerializer.Serialize<__Il2CppFullySharedGenericType>(/* … */);
        CallConstructor<CustomProfile.SelectContentInfo>(/* … */);
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public void SetUpdateItemCallback(Action<int, int, ProfileHonorButton> callback)
    {
        TailCall(Unresolved);
    }

    public override void Setup(CustomProfileSubWindowData data)
    {
        // Generated implementations: 2, 64 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B96;
        CustomProfile.CustomProfileUtility.GetSelectableUserHonor(/* … */);
        if (w8 == 0) goto B82;

    B81:
        if (x1 != 0) goto B85;
        goto B83;

    B96:
        UnresolvedCall();
        CustomProfile.CustomProfileUtility.GetSelectableUserHonor(/* … */);
        if (w8 != 0) goto B81;

    B82:
        UnresolvedCall();
        if (x1 != 0) goto B85;

    B83:
        if (w9 != 0) goto B84;
        UnresolvedCall();

    B84:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B85:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B87;
        UnresolvedCall();

    B87:
        if (x1 != 0) goto B90;
        if (w9 != 0) goto B89;
        UnresolvedCall();

    B89:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B90:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B52;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x20 == 0) goto B34;

    B20:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B35;
        if ((w9 & (1UL << 0)) != 0) goto B92;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B92:
        if ((w9 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B60;
        if (x8 == 0) goto B62;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B31;
        if (x8 == 0) goto B53;
        UnresolvedCall();
        CallConstructor<HonorUtility.HonorGroupData>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B31:
        if (x8 == 0) goto B51;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B50;
        HonorUtility.HonorGroupData.AddHonor(/* … */);
        goto B20;

    B34:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B54;

    B35:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B36:
        if (x20 == 0) goto B52;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B52;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B52;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.AddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<FSM.StateMachine<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CustomProfile.SelectHonorState>(/* … */);
        if (x21 == 0) goto B52;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<CustomProfile.SelectHonorState>(/* … */);
        if (x21 == 0) goto B52;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<CustomProfile.SelectHonorState>(/* … */);
        if (x21 == 0) goto B52;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<CustomProfile.SelectBondsHonorState>(/* … */);
        if (x21 == 0) goto B52;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B52;
        UnresolvedCall();
        if (x0 == 0) goto B52;
        UI.UIPartsTabGroup.Setup(/* … */);
        if (x8 == 0) goto B52;
        if ((w8 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();

    B48:
        if (x0 == 0) goto B52;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        return;

    B50:
        UnresolvedCall();
        goto B64;

    B51:
        UnresolvedCall();
        goto B64;

    B52:
        UnresolvedCall();

    B53:
        UnresolvedCall();
        goto B64;

    B54:
        if ((w9 & (1UL << 0)) != 0) goto B56;
        UnresolvedCall();
        goto B57;

    B56:

    B57:
        if ((w9 & (1UL << 0)) != 0) goto B59;
        UnresolvedCall();

    B59:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B61;

    B60:
        UnresolvedCall();
        goto B64;

    B61:
        if (x8 != 0) goto B63;

    B62:
        UnresolvedCall();
        goto B64;

    B63:
        UnresolvedCall();

    B64:
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;

    B77:
        // cmp w1, #1
        if (ArmCondition.NE) goto B80;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B36;
        UnresolvedCall();

    B80:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
