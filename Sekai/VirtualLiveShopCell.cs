// Sekai.VirtualLiveShopCell
namespace Sekai;

class VirtualLiveShopCell
{
    public VirtualLiveShopCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    private void OnClickCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    public void Setup(VirtualLiveShopCell.ViewData data)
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

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B62;
        _ = UnityEngine.Component.gameObject;
        CP.GameObjectUtility.GetAllChildren(/* … */);
        if (x0 == 0) goto B62;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B6;

    B5:
        UnityEngine.Object.Destroy(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B68;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B68:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();
        goto B5;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        if (x20 == 0) goto B62;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B62;
        UIPartsThumbnail.Stretch(/* … */);
        if (x0 == 0) goto B62;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B62;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B62;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x21 == 0) goto B62;
        if ((w8 & (1UL << 0)) != 0) goto B71;
        UnresolvedCall();

    B71:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B47;
        if (x8 == 0) goto B62;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        TimeUtility.TimestampToDateTime(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B73;
        UnresolvedCall();

    B73:
        _ = System.DateTime.Month;
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B62;
        if (w8 == 0) goto B63;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B63;
        UnresolvedCall();
        _ = System.DateTime.Day;
        System.Int32.ToString(/* … */);
        // cmp w8, #2
        if (ArmCondition.LS) goto B63;
        UnresolvedCall();
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B63;
        UnresolvedCall();
        _ = System.DateTime.Hour;
        System.Int32.ToString(/* … */);
        // cmp w8, #4
        if (ArmCondition.LS) goto B63;
        UnresolvedCall();
        // cmp w8, #5
        if (ArmCondition.LS) goto B63;
        UnresolvedCall();
        _ = System.DateTime.Minute;
        System.Int32.ToString(/* … */);
        // cmp w8, #6
        if (ArmCondition.LS) goto B63;
        UnresolvedCall();
        System.String.Concat(/* … */);
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        WordingManager.Get(/* … */);
        System.String.Format(/* … */);
        if (x21 == 0) goto B62;
        CallIndirect(x9);
        if (x0 == 0) goto B62;
        UI.CustomTextMesh.SetActive(/* … */);
        if (x0 == 0) goto B62;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B49;

    B43:
        if (x0 == 0) goto B62;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B62;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B62;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B62;
        CallIndirect(x9);
        if (x8 == 0) goto B62;
        goto B81;

    B47:
        if (x0 == 0) goto B62;
        UI.CustomTextMesh.SetActive(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B43;

    B49:
        if (x0 == 0) goto B62;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B62;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B62;

    B81:
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B62;
        CallIndirect(x9);
        if (x8 == 0) goto B62;
        if (x0 == 0) goto B62;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B62;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B62;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B62;
        return;

    B62:
        UnresolvedCall();

    B63:
        UnresolvedCall();
        goto B83;

    B83:
        // cmp w1, #1
        if (ArmCondition.NE) goto B86;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B15;
        UnresolvedCall();

    B86:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public VirtualLiveShopCell.ViewData get_Data()
    {
        return Result();
    }

    public bool get_IsSelected()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B5:
        UnresolvedCall();
    }

    public bool get_IsSoldOut()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B5:
        UnresolvedCall();
    }

    public Action<VirtualLiveShopCell> get_OnClick()
    {
        return Result();
    }

    public void set_IsSelected(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void set_IsSoldOut(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void set_OnClick(Action<VirtualLiveShopCell> value)
    {
        TailCall(Unresolved);
    }

}
