// Sekai.EventItemHeaderExtension
namespace Sekai;

class EventItemHeaderExtension
{
    public EventItemHeaderExtension()
    {
        TailCall(Sekai.HeaderExtensionBase..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Sekai.UserDataManager.add_OnUpdateEventItem);

    B4:
        UnresolvedCall();
    }

    private MasterEventItem GetMasterEventItem(int eventId, Nullable<int> currentCharacterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.MasterDataManager.GetMasterEventItemByEventIdAndCharacterId);

    B4:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B6;
        TailCall(Sekai.UserDataManager.remove_OnUpdateEventItem);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void OnUpdateEventItem(UserEventItem[] update)
    {
        TailCall(Sekai.EventItemHeaderExtension.UpdateEventItem);
    }

    public void Setup(int eventId, Nullable<int> currentCharacterId)
    {
        EventItemHeaderExtension.SetupEventItem(/* … */);
        TailJumpIndirect(x2);
    }

    private void SetupEventItem(int eventId, Nullable<int> currentCharacterId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B6;
        goto B22;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;

    B6:
        MasterDataManager.GetMasterEventItemByEventIdAndCharacterId(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        MasterDataManager.GetMasterEvent(/* … */);
        UnresolvedCall();
        if (x9 == 0) goto B12;
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.EventUtility.GetIconTextureLoader);

    B12:
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B22;
        if (x0 == 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B24;

    B18:
        if (w8 == 0) goto B23;
        UnresolvedCall();
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.LogUtility.LogError(/* … */);
        return;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdateEventItem()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        UserDataManager.GetUserEventItem(/* … */);
        if (x0 == 0) goto B7;

    B7:
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B10;
        UI.CustomTextMesh.SetText(/* … */);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public override void UpdateInfo()
    {
        HeaderExtensionBase.UpdateInfo(/* … */);
        TailCall(Sekai.EventItemHeaderExtension.UpdateEventItem);
    }

    public override HeaderCategory get_HeaderCategory()
    {
        return Result();
    }

}
