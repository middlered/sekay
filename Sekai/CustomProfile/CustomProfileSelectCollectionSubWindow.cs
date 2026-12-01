// Sekai.CustomProfile.CustomProfileSelectCollectionSubWindow
namespace Sekai.CustomProfile;

class CustomProfileSelectCollectionSubWindow
{
    public CustomProfileSelectCollectionSubWindow()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    private SelectContentInfo BuildData(int dataId, ResourceCollectionType collectionType, int targetId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<CustomProfile.GenerateCollectionData>(/* … */);
        CP.BinarySerializer.Serialize<__Il2CppFullySharedGenericType>(/* … */);
        CallConstructor<CustomProfile.SelectContentInfo>(/* … */);
        return Result();
    }

    public override void Close()
    {
        UnityEngine.MonoBehaviour.StopAllCoroutines(/* … */);
        TailCall(Sekai.SubWindowDialog.Close);
    }

    private IEnumerator LoadCoroutine()
    {
        // Generated implementations: 8, 2108 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private void OnCreateItem(MasterResource masterResource, int targetId)
    {
        if (x1 == 0) goto B3;
        _ = CustomProfile.MasterResource.ResourceCollectionType;
        CustomProfile.CustomProfileSelectCollectionSubWindow.BuildData(/* … */);
        if (x21 == 0) goto B3;
        CallIndirect(x8);
        return;

    B3:
        UnresolvedCall();
    }

    private void OnSelectedItem(int dataIndex)
    {
        // Generated implementations: 2, 132 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B26;
        UnresolvedCall();
        if (x0 == 0) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B26;
        // cmp w8, #0
        if (ArmCondition.LE) goto B15;
        if (x0 == 0) goto B26;
        _ = CustomProfile.MasterResource.ResourceCollectionType;
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;
        if (x0 == 0) goto B26;
        LotteryGame.LotteryGameUtility.GetUserOmikujis(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B21;
        if (x20 == 0) goto B22;

    B13:
        if (w8 == 0) goto B25;

    B27:
        CustomProfile.CustomProfileUtility.OpenSelectOmikujiDaialog(/* … */);
        return;

    B15:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        CustomProfile.CustomProfileUtility.OpenCollectionUseLimitDialog(/* … */);
        return;

    B18:
        if (x0 == 0) goto B26;
        _ = CustomProfile.MasterResource.ResourceCollectionType;
        CustomProfile.CustomProfileSelectCollectionSubWindow.BuildData(/* … */);
        if (x20 == 0) goto B26;
        CallIndirect(x8);
        return;

    B21:
        UnresolvedCall();
        if (x20 != 0) goto B13;

    B22:
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B27;

    B25:
        UnresolvedCall();
        goto B27;

    B26:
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        if (x22 == 0) goto B28;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B28;
        UnresolvedCall();
        if (x0 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);

    B10:
        if (x0 == 0) goto B28;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B28;
        if (x22 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x26 == 0) goto B28;
        // cmp w25, #1
        PaletteUtility.GetColor(/* … */);
        if (x0 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B28;
        CallIndirect(x9);
        if (x0 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B28;
        CallIndirect(x9);
        if (x0 == 0) goto B28;
        // cmp w25, #0
        CustomProfile.ProfileImageButton.Refresh(/* … */);
        if (x0 == 0) goto B28;
        CustomProfile.ProfileImageButton.set_EnableButton(/* … */);
        if (x0 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B24;
        if (x0 == 0) goto B28;
        CustomProfile.ProfileImageButton.SetTexture(/* … */);

    B24:
        if (x0 == 0) goto B28;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B28;
        _ = CustomProfile.MasterResource.ResourceCollectionType;
        if (x20 == 0) goto B28;
        // cmp w0, #0
        CustomProfile.ProfileImageButton.set_PlaySeType(/* … */);
        return;

    B28:
        UnresolvedCall();
    }

    public override void Setup(CustomProfileSubWindowData data)
    {
        // Generated implementations: 2, 168 bytes total.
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
        if (x20 == 0) goto B14;
        if (x0 == 0) goto B32;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B14;
        if (x0 == 0) goto B32;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B32;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w9 != 0) goto B36;
        UnresolvedCall();

    B36:
        CustomProfile.CustomProfileUtility.GetValidateRemainCollectionResources(/* … */);
        UnresolvedCall();
        CustomProfile.CustomProfileUtility.GetAllCollectionMasterData(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAll(/* … */);
        if (w8 == 0) goto B17;
        if (x21 == 0) goto B18;

    B12:
        if (x20 != 0) goto B21;
        goto B32;

    B14:
        if (x0 == 0) goto B32;
        FixedSizeReuseScroller.Refresh(/* … */);
        if (x8 != 0) goto B28;
        goto B32;

    B17:
        UnresolvedCall();
        if (x21 != 0) goto B12;

    B18:
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B32;

    B21:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        if (x8 == 0) goto B32;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B32;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B32;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B32;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B32;
        if (x0 == 0) goto B32;
        FixedSizeReuseScroller.Refresh(/* … */);
        if (x8 == 0) goto B32;

    B28:
        if (x0 == 0) goto B32;
        // cmp w8, #1
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        return;

    B32:
        UnresolvedCall();
    }

}
