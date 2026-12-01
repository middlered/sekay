// Sekai.OptionCommunicationSetting
namespace Sekai;

class OptionCommunicationSetting
{
    public OptionCommunicationSetting()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public FriendRequestStatus GetFriendRequestStatus()
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        if (x0 == 0) goto B14;
        TailCall(Sekai.UI.CustomIndexToggleGroup.get_SelectedIndex);

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        if (x0 == 0) goto B8;
        _ = UserConfig.FriendRequestStatus;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B9;

    B8:

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        return Result();

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    private void OnPushedBlockListButton()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B7;

    B3:
        ScreenManager.PushUIScreen(/* … */);
        if (x8 == 0) goto B8;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B7:
        UnresolvedCall();

    B8:
        return;
    }

    public void Setup(ApplicationLocalSettings settings, bool enabledBlockListButton)
    {
        // Generated implementations: 3, 100 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B46;
        if (x8 == 0) goto B46;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x22 == 0) goto B46;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B46;
        if (x0 == 0) goto B11;
        _ = UserConfig.FriendRequestStatus;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x8 != 0) goto B12;
        goto B46;

    B11:
        if (x8 == 0) goto B46;

    B12:
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        if (x1 != 0) goto B50;
        if (w9 != 0) goto B49;
        UnresolvedCall();

    B49:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B50:
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B46;
        if (w8 == 0) goto B52;
        if (x1 != 0) goto B54;
        goto B23;

    B52:
        UnresolvedCall();
        if (x1 != 0) goto B54;

    B23:
        if (w9 != 0) goto B53;
        UnresolvedCall();

    B53:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B54:
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();

    B55:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B33;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x21 == 0) goto B46;
        if (x22 == 0) goto B46;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        if (x0 == 0) goto B46;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);

    B33:
        if (x8 == 0) goto B46;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B46;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w8 == 0) goto B38;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B39;
        goto B45;

    B38:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B45;

    B39:
        if (x0 == 0) goto B46;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B46;
        if (x0 == 0) goto B46;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B46;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B46;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);

    B45:
        return;

    B46:
        UnresolvedCall();
    }

    private void SetupObject(CustomIndexToggleGroup toggleGroup, FriendRequestStatus status, bool isHideStoryFavoriteComment)
    {
        if (x1 == 0) goto B3;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.CustomIndexToggleGroup.set_SelectedIndex);

    B3:
        UnresolvedCall();
    }

    public void UpdateLocalData(ApplicationLocalSettings settings)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        if (x0 == 0) goto B5;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        if (x19 == 0) goto B5;
        // cmp w0, #0

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public Action get_OnPushedListManagementButton()
    {
        return Result();
    }

    public void set_OnPushedListManagementButton(Action value)
    {
        TailCall(Unresolved);
    }

}
