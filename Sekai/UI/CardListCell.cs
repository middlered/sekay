// Sekai.UI.CardListCell
namespace Sekai.UI;

class CardListCell
{
    public CardListCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public virtual void Initialize()
    {
        return;
    }

    public void SetActiveCanvasBonusIcon(bool active)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B3:
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.GameObject.SetActive);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void SetActiveInfoView(bool isActive)
    {
        if (w1 == 0) goto B3;
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.UIPartsIconInfoView.Show);

    B3:
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.UIPartsIconInfoView.Hide);

    B5:
        UnresolvedCall();
    }

    protected void SetCard(CardListCell.ViewData.EditType type, bool isNotShowLeaderLabel = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w21, #4
        if (x0 == 0) goto B28;
        // cmp w21, #4
        UIPartsCardThumbnail.set_Interactable(/* … */);
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B28;
        // cmp w21, #0
        _ = UnityEngine.GameObject.activeSelf;
        // cmp w22, w0
        if (ArmCondition.EQ) goto B9;
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B28;
        // cmp w21, #0
        UnityEngine.GameObject.SetActive(/* … */);

    B9:
        if (w21 == 0) goto B14;
        // cmp w8, #5
        if (ArmCondition.HI) goto B14;
        TailJumpIndirect(x10);
        if (x0 == 0) goto B28;
        TailCall(UnityEngine.UI.Image.set_sprite);

    B14:
        return;
        if (x0 == 0) goto B28;
        // cmp w20, #0
        goto B19;
        if (x0 == 0) goto B28;
        // cmp w20, #0

    B19:
        TailCall(UnityEngine.UI.Image.set_sprite);
        UnresolvedCall();
        CallConstructor<UI.UIPartsIconInfoView.ViewData>(/* … */);
        if (x20 == 0) goto B28;
        UnresolvedCall();
        if (x0 == 0) goto B28;
        UI.UIPartsIconInfoView.Setup(/* … */);
        if (x0 == 0) goto B28;
        TailCall(Sekai.UI.UIPartsIconInfoView.Show);
        if (x0 == 0) goto B28;
        TailCall(UnityEngine.UI.Image.set_sprite);
        if (x0 == 0) goto B28;
        TailCall(UnityEngine.UI.Image.set_sprite);

    B28:
        UnresolvedCall();
    }

    public void SetCheck(bool flag)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UIPartsCardThumbnail.set_IsCheck);

    B2:
        UnresolvedCall();
    }

    public void SetCover(bool showCover)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UIPartsThumbnail.set_Enabled);

    B2:
        UnresolvedCall();
    }

    public void SetEnableLongPress(bool isEnable)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UIPartsCardThumbnail.SetEnableLongPress);

    B2:
        UnresolvedCall();
    }

    public void SetReferenceTween(UIPartsMasterLevel master)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UIPartsCardThumbnail.SetReferenceTween);

    B2:
        UnresolvedCall();
    }

    public virtual void Setup(CardThumbnailViewDataBase data, Action<CardThumbnailViewDataBase> onClick, Action<CardThumbnailViewDataBase> onLongPress)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x9, x8
        if (ArmCondition.NE) goto B6;
        UI.CardListCell.SetCard(/* … */);

    B6:
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        if (x0 == 0) goto B15;
        UI.UIPartsIconInfoView.Hide(/* … */);
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B10:
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        TailCall(UnityEngine.GameObject.SetActive);

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    private void SetupInteractable(CardListCell.ViewData.EditType editType)
    {
        // cmp w1, #4
        if (x0 == 0) goto B2;
        // cmp w1, #4
        TailCall(Sekai.UIPartsCardThumbnail.set_Interactable);

    B2:
        UnresolvedCall();
    }

    public virtual void SetupSpecialTraining(CardThumbnailViewDataBase data, Action<CardThumbnailViewDataBase> onClick, Action<CardThumbnailViewDataBase> onLongPress, string maxLevelTextKey, bool showsMaxLevelText)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x23 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x9, x8
        if (ArmCondition.NE) goto B6;
        UI.CardListCell.SetCard(/* … */);

    B6:
        if (x0 == 0) goto B21;
        // cmp w20, #0
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<UI.UIPartsIconInfoView.ViewData>(/* … */);
        if (x22 == 0) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B21;
        UI.UIPartsIconInfoView.Setup(/* … */);
        if (w20 == 0) goto B13;
        if (x0 == 0) goto B21;
        UI.UIPartsIconInfoView.Show(/* … */);
        if (w8 != 0) goto B15;
        goto B19;

    B13:
        if (x0 == 0) goto B21;
        UI.UIPartsIconInfoView.Hide(/* … */);
        if (w8 == 0) goto B19;

    B15:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

    B16:
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        TailCall(UnityEngine.GameObject.SetActive);

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;

    B20:
        return;

    B21:
        UnresolvedCall();
    }

    public virtual void SetupWaitingRoom(CardThumbnailViewDataBase data, Action<CardThumbnailViewDataBase> onClick, Action<CardThumbnailViewDataBase> onLongPress)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x9, x8
        if (ArmCondition.NE) goto B6;
        UI.CardListCell.SetCard(/* … */);

    B6:
        if (x0 == 0) goto B15;
        UI.UIPartsIconInfoView.Hide(/* … */);
        if (x0 == 0) goto B15;
        UIPartsCardThumbnail.SetWaitingRoomResourceDisplay(/* … */);
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B10:
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        TailCall(UnityEngine.GameObject.SetActive);

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    public UIPartsCardThumbnail get_CardThumbnail()
    {
        return Result();
    }

}
