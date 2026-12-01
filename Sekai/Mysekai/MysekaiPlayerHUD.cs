// Sekai.Mysekai.MysekaiPlayerHUD
namespace Sekai.Mysekai;

class MysekaiPlayerHUD
{
    public MysekaiPlayerHUD()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Destroy()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B9;

    B7:
        TailCall(UnityEngine.Object.Destroy);

    B8:
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B7;

    B9:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);
    }

    private Vector3 LobbyToUIPosition(Vector3 worldPosition)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;

    B6:
        ScreenManager.GetUICamera(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UnityEngine.Camera.WorldToScreenPoint(/* … */);
        if (x19 == 0) goto B11;
        TailCall(UnityEngine.Camera.ScreenToWorldPoint);

    B11:
        UnresolvedCall();
    }

    public void OnDisable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B4;
        TailCall(Sekai.UserDataManager.remove_OnUpdateFriend);

    B4:
        UnresolvedCall();
    }

    public void OnEnable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B4;
        TailCall(Sekai.UserDataManager.add_OnUpdateFriend);

    B4:
        UnresolvedCall();
    }

    private void SetActiveIcons(PlayerPropertyConst.PlayerStatusIconType status)
    {
        if (x20 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B3:
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        // cmp w23, w19
        if (x0 == 0) goto B7;
        // cmp w23, w19
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B3;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void SetHideFlag()
    {
        return;
    }

    public void SetNameTextVisible(bool isVisible)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void SetShowFlag()
    {
        return;
    }

    public void Setup(string userId, string nickName, Transform followTarget, Transform useTimelineFixtureFollowTarget, bool isMine, Func<bool> followTargetIsVisible, Func<float> targetHudScale, Func<bool> isInSamePlace, Func<bool> useTimelineFixture)
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B10;

    B3:
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        TailCall(UnityEngine.Object.Destroy);

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        UnresolvedCall();
        if (x21 == 0) goto B18;
        _ = UnityEngine.Transform.position;
        Mysekai.MysekaiPlayerHUD.LobbyToUIPosition(/* … */);
        if (x21 == 0) goto B18;
        UnityEngine.Transform.set_position(/* … */);
        Mysekai.MysekaiPlayerHUD.UpdatePlayerNameText(/* … */);
        Mysekai.MysekaiPlayerHUD.UpdateColor(/* … */);
        if (x0 == 0) goto B18;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B18;
        Mysekai.ScreenLayerMysekaiHUD.AddMysekaiPlayerHUD(/* … */);
        Mysekai.MysekaiPlayerHUD.SetupIcons(/* … */);
        return;

    B18:
        UnresolvedCall();
    }

    public void SetupBusy(PlayerPropertyConst.PlayerStatusIconType status)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, w20
        if (ArmCondition.EQ) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        Mysekai.MysekaiUtility.GetPlayerHUDIconName(/* … */);
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        Mysekai.MysekaiPlayerHUD.SetActiveIcons(/* … */);
        if ((w21 & (1UL << 0)) == 0) goto B11;
        if (x0 == 0) goto B12;
        TailCall(Sekai.TweenBase.SetCallback);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void SetupIcons()
    {
        if (x20 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B3:
        if (x19 == 0) goto B7;
        Mysekai.MysekaiPlayerBusyIcon.Setup(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B3;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void UpdateColor()
    {
        if ((w8 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();

    B48:
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        ColorUtility.Create(/* … */);
        if (x20 == 0) goto B21;
        CallIndirect(x9);
        if (x0 == 0) goto B22;
        TMPro.TMP_Text.set_fontMaterial(/* … */);

    B8:
        return;

    B9:
        System.Int64.TryParse(/* … */);
        FriendUtility.GetApprovalStatusTypeOf(/* … */);
        if (x10 == 0) goto B16;
        // cmp w8, #2
        if (ArmCondition.NE) goto B16;
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        ColorUtility.Create(/* … */);
        if (x20 == 0) goto B24;
        CallIndirect(x9);
        if (x0 == 0) goto B26;
        TMPro.TMP_Text.set_fontMaterial(/* … */);
        goto B8;

    B16:
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        ColorUtility.Create(/* … */);
        if (x20 == 0) goto B23;
        CallIndirect(x9);
        if (x0 == 0) goto B25;
        TMPro.TMP_Text.set_fontMaterial(/* … */);
        goto B8;

    B21:
        UnresolvedCall();
        goto B46;

    B22:
        UnresolvedCall();
        goto B46;

    B23:
        UnresolvedCall();
        goto B46;

    B24:
        UnresolvedCall();
        goto B46;

    B25:
        UnresolvedCall();
        goto B46;

    B26:
        UnresolvedCall();
        goto B46;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;

    B40:
        // cmp w1, #1
        if (ArmCondition.NE) goto B47;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B45;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        CP.LogUtility.LogException(/* … */);
        return;

    B45:
        UnresolvedCall();
        UnresolvedCall();

    B46:
        UnresolvedCall();

    B47:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateHud()
    {
        if ((w8 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B52:
        // cmp w8, #1
        if (ArmCondition.NE) goto B48;
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B11;

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();

    B53:
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B55;
        UnresolvedCall();

    B55:
        TailCall(UnityEngine.Object.Destroy);

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B5;

    B11:
        if (x8 == 0) goto B14;
        CallIndirect(x9);
        if (x8 != 0) goto B56;
        goto B16;

    B14:
        if (x8 == 0) goto B16;

    B56:
        CallIndirect(x9);
        // cmp w8, #1
        if (ArmCondition.NE) goto B23;

    B16:
        if (w8 == 0) goto B23;
        if (w8 == 0) goto B22;
        // fcmp s8, s0
        if (ArmCondition.LE) goto B23;

    B19:
        if (x8 == 0) goto B49;
        CallIndirect(x9);
        if (w8 != 0) goto B25;
        goto B24;

    B22:
        UnresolvedCall();
        // fcmp s8, s0
        if (ArmCondition.GT) goto B19;

    B23:
        if (w8 != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        Mysekai.MysekaiUtility.GetPlayerHUDIconName(/* … */);
        if (x0 == 0) goto B51;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B51;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B51;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w21 & (1UL << 0)) == 0) goto B48;
        if (x8 == 0) goto B34;
        CallIndirect(x9);
        // cmp w8, #1
        if (ArmCondition.NE) goto B34;
        if (x0 == 0) goto B51;
        _ = UnityEngine.Transform.position;
        Mysekai.MysekaiPlayerHUD.LobbyToUIPosition(/* … */);
        if (x21 != 0) goto B60;
        goto B51;

    B34:
        if (x0 == 0) goto B51;
        _ = UnityEngine.Transform.position;
        Mysekai.MysekaiPlayerHUD.LobbyToUIPosition(/* … */);
        if (x21 == 0) goto B51;

    B60:
        UnityEngine.Transform.set_position(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();

    B38:
        if (x21 == 0) goto B51;
        UnityEngine.Transform.set_localScale(/* … */);
        if ((w20 & (1UL << 0)) == 0) goto B48;
        if (x8 == 0) goto B44;
        CallIndirect(x9);
        // cmp w8, #1
        if (ArmCondition.NE) goto B44;
        if (x0 == 0) goto B51;
        _ = UnityEngine.Transform.position;
        goto B46;

    B44:
        if (x0 == 0) goto B51;
        _ = UnityEngine.Transform.position;

    B46:
        Mysekai.MysekaiPlayerHUD.LobbyToUIPosition(/* … */);
        if (x19 == 0) goto B51;
        UnityEngine.Transform.set_position(/* … */);

    B48:
        return;

    B49:
        if (w8 != 0) goto B25;
        goto B24;

    B51:
        UnresolvedCall();
    }

    public void UpdatePlayerNameText(string nickName)
    {
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (x0 == 0) goto B7;
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (x0 == 0) goto B7;
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B7;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x19 == 0) goto B7;
        TailCall(UnityEngine.RectTransform.set_sizeDelta);

    B7:
        UnresolvedCall();
    }

    private Transform get__transform()
    {
        return Result();
    }

    private void set__transform(Transform value)
    {
        TailCall(Unresolved);
    }

}
