// Sekai.Mysekai.ChatButtonList
namespace Sekai.Mysekai;

class ChatButtonList
{
    public ChatButtonList()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void SetButtonListX()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Screen.width;
        // cmp w0, #0
        _ = UnityEngine.Camera.main;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Transform.position;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.RectTransformUtility.WorldToScreenPoint(/* … */);
        if (x0 == 0) goto B11;
        // fcmp s0, s9
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        // fcmp s8, s9
        UnityEngine.GameObject.SetActive(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B11;
        // cmp x9, x8
        if (ArmCondition.NE) goto B11;
        // fcmp s8, s9
        _ = UnityEngine.RectTransform.anchoredPosition;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B11:
        UnresolvedCall();
    }

    public void SetButtonListY(Vector3 buttonRootPosition)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;

    B6:
        ScreenManager.GetUICamera(/* … */);
        if (x0 == 0) goto B13;
        UnityEngine.Camera.WorldToScreenPoint(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B13;
        // cmp x9, x8
        if (ArmCondition.NE) goto B13;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        ScreenManager.GetUICamera(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(/* … */);
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    public void SetEnableReportButton(long otherUserId)
    {
        // Generated implementations: 2, 120 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CommunityReportUtility.CanReportUserId(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w9 == 0) goto B11;
        if (x20 != 0) goto B20;
        goto B12;

    B8:
        if (w9 == 0) goto B15;
        if (x20 != 0) goto B20;
        goto B16;

    B11:
        UnresolvedCall();
        if (x20 != 0) goto B20;

    B12:
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        goto B19;

    B15:
        UnresolvedCall();
        if (x20 != 0) goto B20;

    B16:
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);

    B19:
        UnresolvedCall();

    B20:
        TailCall(Sekai.Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>);
    }

    private void SetKickButton(Action onClickKickButton)
    {
        // Generated implementations: 2, 232 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
    }

    public void SetupButton(string otherUserId, Action onClickCommunityReportButton, Action onClickProfileButton, Action onClickKickButton, Vector3 buttonRootPosition)
    {
        // Generated implementations: 6, 660 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        CP.TextUtility.StringToLong(/* … */);
        Mysekai.ChatButtonList.SetEnableReportButton(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        Mysekai.ChatButtonList.SetKickButton(/* … */);
        Mysekai.ChatButtonList.SetButtonListY(/* … */);
        TailCall(Sekai.Mysekai.ChatButtonList.SetButtonListX);

    B4:
        UnresolvedCall();
    }

    public void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

}
