// Sekai.MultiLiveMatchingRoomPlayerCell
namespace Sekai;

class MultiLiveMatchingRoomPlayerCell
{
    public MultiLiveMatchingRoomPlayerCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Empty(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        if (x0 == 0) goto B11;
        MultiLivePlayerCellCommonInfo.Empty(/* … */);
        CardDeckCutOutViewDataBase.CreateEmptyCardData(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        MultiLivePlayerDeckCardView.Setup(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UI.CustomImage.SetActive(/* … */);
        if (x0 == 0) goto B11;
        UIPartsMultiLiveDifficulty.Hide(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.MultiLivePlayerCellBase.SetupFrame);

    B11:
        UnresolvedCall();
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void PlayScreenInTween(float delay)
    {
        // Generated implementations: 1, 4 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B9;
        goto B6;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B9:
        TailCall(CP.SystemUtility.DelayCall);
    }

    public void PlayScreenOutTween(float delay)
    {
        // Generated implementations: 1, 4 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B9;
        goto B6;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B9:
        TailCall(CP.SystemUtility.DelayCall);
    }

    private void SetActiveIndexColor(bool isActive)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void SetIndexColor(int Index)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        ColorUtility.GetMultiLivePlayerColor(/* … */);
        if (x19 == 0) goto B6;

    B3:
        TailJumpIndirect(x2);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        ColorUtility.GetMultiLivePlayerColor(/* … */);
        if (x19 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public void SetPreparingReferenceTween(TweenBase reference)
    {
        return;
    }

    public void Setup(PlayerInfo data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();
        UnresolvedCall();

    B43:
        MultiLive.PlayerInfo.PlayerEquals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B44;
        if (x0 == 0) goto B42;
        MultiLivePlayerCellCommonInfo.Setup(/* … */);

    B44:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B8;
        MultiLivePlayerCellBase.SetupFrame(/* … */);
        if (x0 != 0) goto B9;
        goto B42;

    B8:
        MultiLivePlayerCellBase.SetupFrame(/* … */);
        if (x0 == 0) goto B42;

    B9:
        UnityEngine.GameObject.SetActive(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        CardDeckCutOutViewDataBase.CreateEmptyCardData(/* … */);
        if (x0 == 0) goto B42;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B42;
        goto B33;

    B13:
        UnresolvedCall();
        CallConstructor<CardDeckCutOutViewDataBase>(/* … */);
        _ = MultiLive.MultiLiveRoomMatchingController.Exist;
        if (w0 == 0) goto B27;
        _ = MultiLive.MultiLiveRoomMatchingController.Instance;
        if (x0 == 0) goto B42;
        if (x8 == 0) goto B27;
        _ = MultiLive.MultiLiveRoomMatchingController.Instance;
        if (x0 == 0) goto B42;
        if (x0 == 0) goto B42;
        MultiLive.MatchingRoom.GetPlayerStatus(/* … */);
        if (x0 == 0) goto B42;
        // cmp w8, #0xe
        UnityEngine.GameObject.SetActive(/* … */);
        _ = MultiLive.MultiLiveRoomMatchingController.Instance;
        if (x0 == 0) goto B42;
        if (x0 == 0) goto B42;
        CP.Realtime.Room.GetPlayer(/* … */);
        if (x0 == 0) goto B42;
        // cmp w8, #1
        if (ArmCondition.NE) goto B47;
        _ = MultiLive.MultiLiveRoomMatchingController.Instance;
        if (x0 == 0) goto B42;
        if (x0 == 0) goto B42;
        _ = MultiLive.MultiLiveRoomBase.IsCustomRoom;
        goto B48;

    B27:
        if (x0 == 0) goto B42;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 != 0) goto B32;
        goto B42;

    B47:

    B48:
        if (x22 == 0) goto B42;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B42;

    B32:

    B33:
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B42;
        MultiLivePlayerDeckCardView.Setup(/* … */);
        if (x0 == 0) goto B42;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B42;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B40;
        if (w8 == 0) goto B41;

    B38:
        ColorUtility.GetMultiLivePlayerColor(/* … */);
        if (x19 == 0) goto B42;

    B39:
        CallIndirect(x9);
        return;

    B40:
        UnresolvedCall();
        if (w8 != 0) goto B38;

    B41:
        UnresolvedCall();
        ColorUtility.GetMultiLivePlayerColor(/* … */);
        if (x19 != 0) goto B39;

    B42:
        UnresolvedCall();
    }

    public void SetupCheerfulCarnival(PlayerInfo data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();

    B29:
        MultiLive.PlayerInfo.PlayerEquals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B30;
        if (x0 == 0) goto B24;
        MultiLivePlayerCellCommonInfo.Setup(/* … */);

    B30:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B7;
        goto B31;

    B7:

    B31:
        MultiLivePlayerCellBase.SetupFrame(/* … */);
        System.String.op_Inequality(/* … */);
        UnresolvedCall();
        CallConstructor<CardDeckCutOutViewDataBase>(/* … */);
        if (w22 == 0) goto B11;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);

    B11:
        MultiLiveMatchingRoomPlayerCell.UpdatePlayerStatus(/* … */);
        if (x0 == 0) goto B24;
        MultiLivePlayerDeckCardView.Setup(/* … */);
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B18;
        if (w8 == 0) goto B19;

    B16:
        ColorUtility.GetMultiLivePlayerColor(/* … */);
        if (x21 != 0) goto B25;
        goto B24;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B19:
        UnresolvedCall();
        ColorUtility.GetMultiLivePlayerColor(/* … */);
        if (x21 == 0) goto B24;

    B25:
        CallIndirect(x9);
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        UI.CustomImage.SetActive(/* … */);
        if (x0 == 0) goto B24;
        UIPartsMultiLiveDifficulty.Hide(/* … */);
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        return;

    B24:
        UnresolvedCall();
    }

    public override void SetupReady(bool isReady)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        UI.CustomImage.SetActive(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.UIPartsDifficultyReadyInfo.Setup);

    B3:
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

    public override void ShowReady()
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        UI.CustomImage.SetActive(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.UIPartsDifficultyReadyInfo.Setup);

    B14:
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        TailCall(Sekai.UI.CustomImage.SetActive);

    B8:
        UnresolvedCall();
    }

    public void UpdatePlayerStatus()
    {
        if ((w8 & (1UL << 0)) == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B12:
        if (x8 != 0) goto B6;
        goto B9;

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B14:
        UnresolvedCall();
        if (x8 == 0) goto B9;

    B6:
        if (x0 == 0) goto B9;
        CheerfulCarnival.CarnivalRoomBase.GetPlayerStatus(/* … */);
        if (x0 == 0) goto B9;
        // cmp w8, #0xf
        TailCall(UnityEngine.GameObject.SetActive);

    B9:
        UnresolvedCall();
    }

    public RectTransform get_CardTransform()
    {
        if (x19 == 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B6;
        // cmp x9, x8

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public RectTransform get_CardViewTransform()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        // cmp x9, x8

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public MultilivePlayerCellOverlay get_Overlay()
    {
        return Result();
    }

    public RectTransform get_StampRect()
    {
        return Result();
    }

    public RectTransform get_Transform()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B4;
        // cmp x9, x8

    B4:
        return Result();
    }

    public void set_StampRect(RectTransform value)
    {
        TailCall(Unresolved);
    }

}
