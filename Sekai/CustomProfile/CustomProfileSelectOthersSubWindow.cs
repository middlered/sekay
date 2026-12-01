// Sekai.CustomProfile.CustomProfileSelectOthersSubWindow
namespace Sekai.CustomProfile;

class CustomProfileSelectOthersSubWindow
{
    public CustomProfileSelectOthersSubWindow()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    private SelectContentInfo BuildData(int dataId, string assetBundleName, string fileName, string viewName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<CustomProfile.GenerateImageData>(/* … */);
        CP.BinarySerializer.Serialize<__Il2CppFullySharedGenericType>(/* … */);
        CallConstructor<CustomProfile.SelectContentInfo>(/* … */);
        return Result();
    }

    public override void Close()
    {
        UnityEngine.MonoBehaviour.StopAllCoroutines(/* … */);
        TailCall(Sekai.SubWindowDialog.Close);
    }

    private IEnumerator LoadTextureCoroutine()
    {
        // Generated implementations: 8, 1780 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private void OnSelectedItem(int dataIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B6;
        CustomProfile.CustomProfileSelectOthersSubWindow.BuildData(/* … */);
        if (x19 == 0) goto B6;
        CallIndirect(x8);
        return;

    B6:
        UnresolvedCall();
    }

    private void OnUpdateItem(int dataIndex, int itemIndex, GameObject instance)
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
        if (x0 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        goto B11;

    B5:
        if (x22 == 0) goto B17;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);

    B11:
        if (x0 == 0) goto B17;
        CustomProfile.ProfileImageButton.Refresh(/* … */);
        if (x0 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B16;
        if (x0 == 0) goto B17;
        CustomProfile.ProfileImageButton.SetTextureFitScale(/* … */);

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    public override void Setup(CustomProfileSubWindowData data)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B61;
        UnresolvedCall();

    B61:
        CustomProfile.CustomProfileUtility.GetAllOtherMasterData(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B43;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B43;
        if (x8 == 0) goto B43;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B43;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B11;

    B9:
        // cmp x9, x8

    B10:
        UnresolvedCall();

    B11:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if ((w9 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B55:
        if ((w9 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B42;
        CallIndirect(x9);
        // cmp w0, #8
        if (ArmCondition.NE) goto B11;
        _ = CustomProfile.ProfileContentViewBase.IsValid;
        if ((w0 & (1UL << 0)) == 0) goto B11;
        if (x0 == 0) goto B44;
        // cmp w11, w10
        if (ArmCondition.HS) goto B9;
        goto B10;

    B23:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B24:
        if (x0 == 0) goto B43;
        FixedSizeReuseScroller.Refresh(/* … */);
        if (w8 == 0) goto B29;
        if (x21 == 0) goto B30;

    B27:
        if (x20 != 0) goto B33;
        goto B43;

    B29:
        UnresolvedCall();
        if (x21 != 0) goto B27;

    B30:
        if (w9 != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B43;

    B33:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        if (x8 == 0) goto B43;
        if (x0 == 0) goto B43;
        // cmp w8, #1
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B43;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B43;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B43;
        if (x0 == 0) goto B43;
        FixedSizeReuseScroller.Refresh(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();

    B41:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        return;

    B42:
        UnresolvedCall();
        goto B45;

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();

    B45:
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;

    B56:
        // cmp w1, #1
        if (ArmCondition.NE) goto B59;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B24;
        UnresolvedCall();

    B59:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
