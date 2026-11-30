// Sekai.BlockList
namespace Sekai;

class BlockList
{
    public BlockList()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Initialize(bool resetContentPosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        BlockListUtility.CreateBlockUserDataList(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B8;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.AddListener(/* … */);
        TailCall(Sekai.BlockList.Refresh);

    B8:
        UnresolvedCall();
    }

    private void OnOpenProfile(int dataIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B5;
        if (x0 == 0) goto B6;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CallIndirect(x8);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void OnUpdateItem(int dataIndex, int itemIndex, GameObject instance)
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
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (x22 == 0) goto B14;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B14;
        UnresolvedCall();

    B9:
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B14;
        if (x0 == 0) goto B14;
        BlockUserItemView.Setup(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    public void Refresh(List<BlockUserViewData> viewList, bool resetContentPosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        FixedSizeReuseScroller.Refresh(/* … */);
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B20;
        // cmp w21, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B20;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B20;
        // cmp w21, #1
        UnityEngine.GameObject.SetActive(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B20;
        UnresolvedCall();
        if (x21 == 0) goto B20;
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B22;

    B14:
        if (w8 == 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B22;

    B17:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B21;
        UnresolvedCall();
        if (x20 == 0) goto B20;
        UI.CustomTextMesh.SetWordingText(/* … */);
        return;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
    }

}
