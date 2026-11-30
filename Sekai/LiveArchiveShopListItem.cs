// Sekai.LiveArchiveShopListItem
namespace Sekai;

class LiveArchiveShopListItem
{
    public LiveArchiveShopListItem()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected void Awake()
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B5;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;

    B5:
        UnresolvedCall();
    }

    public void Setup(LiveArchiveShopListItemViewData viewData)
    {
        // Generated implementations: 1, 88 bytes total.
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

    B2:
        UnresolvedCall();
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B18;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B6:
        if (x8 == 0) goto B63;
        if (x8 == 0) goto B63;
        if (w9 == 0) goto B64;
        if (x8 == 0) goto B63;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        AssetBundleNames.GetPaidVirtualLiveThumbnail(/* … */);
        if (x8 == 0) goto B63;
        if (x8 == 0) goto B63;
        if (w9 == 0) goto B64;
        if (x8 == 0) goto B63;
        if (x21 == 0) goto B63;
        UI.UITextureLoader.Load(/* … */);

    B18:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B63;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B63;
        if (x8 == 0) goto B63;
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        if (w8 == 0) goto B37;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B63;
        if (x8 == 0) goto B63;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x23 == 0) goto B63;
        MasterDataManager.GetMasterPaidVirtualLiveShopItemGroup(/* … */);
        if (x0 == 0) goto B63;
        if (x8 == 0) goto B63;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B63;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x21 == 0) goto B63;
        _ = UnityEngine.RectTransform.sizeDelta;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x20 == 0) goto B63;
        if (w8 == 0) goto B58;

    B33:
        if (x0 == 0) goto B63;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B63;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 != 0) goto B61;
        goto B63;

    B37:
        if (x8 == 0) goto B63;
        if (x8 == 0) goto B63;
        if (x0 == 0) goto B63;
        UI.CustomTextMesh.SetText(/* … */);
        if (x20 == 0) goto B63;
        if (x8 == 0) goto B63;
        if (w8 == 0) goto B45;
        if (x24 != 0) goto B49;
        goto B46;

    B45:
        UnresolvedCall();
        if (x24 != 0) goto B49;

    B46:
        if (w9 != 0) goto B48;
        UnresolvedCall();

    B48:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B49:
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B63;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B63;
        if (x8 == 0) goto B63;
        if (w9 == 0) goto B64;
        if (x8 == 0) goto B63;
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B63;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B63;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x21 == 0) goto B63;
        _ = UnityEngine.RectTransform.sizeDelta;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (w8 != 0) goto B33;

    B58:
        if (x0 == 0) goto B63;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B63;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B63;

    B61:
        if (x0 == 0) goto B63;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B63:
        UnresolvedCall();

    B64:
        UnresolvedCall();
    }

    public Action<LiveArchiveShopListItemViewData> get_OnTapIcon()
    {
        return Result();
    }

    public void set_OnTapIcon(Action<LiveArchiveShopListItemViewData> value)
    {
        TailCall(Unresolved);
    }

}
