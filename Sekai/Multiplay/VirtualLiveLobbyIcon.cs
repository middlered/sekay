// Sekai.Multiplay.VirtualLiveLobbyIcon
namespace Sekai.Multiplay;

class VirtualLiveLobbyIcon
{
    public VirtualLiveLobbyIcon()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnClickIcon()
    {
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B20:
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;
        goto B10;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B7:
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        CallIndirect(x9);

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        SoundManager.PlaySEOneShot(/* … */);
        if (x8 == 0) goto B19;
        // cmp w8, #7
        if (ArmCondition.NE) goto B16;
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);

    B16:
        if (x8 == 0) goto B18;
        TailJumpIndirect(x3);

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    public void Setup(VirtualLiveLobbyCamera camera)
    {
        // Generated implementations: 1, 136 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return;

    B4:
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        if (x8 == 0) goto B25;
        // cmp w8, #7
        if (ArmCondition.NE) goto B12;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        ReadHistoryData.LoadFromStorage(/* … */);
        if (x22 == 0) goto B25;
        UnresolvedCall();
        if (x8 == 0) goto B25;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        goto B15;

    B12:
        goto B15;

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterPaidVirtualLiveShopItems(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);

    B15:
        UnityEngine.Resources.Load<object>(/* … */);
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B25;
        CallIndirect(x9);
        if (x23 == 0) goto B25;
        UnresolvedCall();
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        Multiplay.VirtualLiveLobbyIconView.CreateIcon(/* … */);
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B25;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B25;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        return;

    B25:
        UnresolvedCall();
    }

    public VirtualLiveLobbyIcon.Data get_IconData()
    {
        return Result();
    }

    public bool get_IsDisable()
    {
        return Result();
    }

    public bool get_IsEnableIconTap()
    {
        return Result();
    }

    public Action<VirtualLiveLobbyIcon> get_OnClick()
    {
        return Result();
    }

    public VirtualLiveLobbyIconView get_ViewData()
    {
        return Result();
    }

    public void set_IsDisable(bool value)
    {
        return;
    }

    public void set_IsEnableIconTap(bool value)
    {
        return;
    }

    public void set_OnClick(Action<VirtualLiveLobbyIcon> value)
    {
        TailCall(Unresolved);
    }

}
