// Sekai.CustomProfile.CustomProfileSelectShapeSubWindow
namespace Sekai.CustomProfile;

class CustomProfileSelectShapeSubWindow
{
    public CustomProfileSelectShapeSubWindow()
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

    private SelectContentInfo BuildData(int dataId, int colorId, int outlineColorId, float alpha, float outlineAlpha, float outlineSize)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<CustomProfile.GenerateShapeData>(/* … */);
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
        CustomProfile.CustomProfileSelectShapeSubWindow.BuildData(/* … */);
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

    B2:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        CustomProfile.CustomProfileUtility.GetAllShapeMasterData(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B23;
        FixedSizeReuseScroller.Refresh(/* … */);
        if (w8 == 0) goto B10;
        if (x21 == 0) goto B11;

    B8:
        if (x20 != 0) goto B14;
        goto B23;

    B10:
        UnresolvedCall();
        if (x21 != 0) goto B8;

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B23;

    B14:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        // cmp w8, #1
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B23;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        FixedSizeReuseScroller.Refresh(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B23:
        UnresolvedCall();
    }

}
