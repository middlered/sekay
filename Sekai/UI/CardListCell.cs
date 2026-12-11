// Sekai.UI.CardListCell
namespace Sekai.UI;

class CardListCell
{
    public CardListCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    private Sprite GetDeckInfoImageSprite(CardListCell.ViewData.EditType editType, bool isNotShowLeaderLabel = false)
    {
        // cmp w1, #4
        if (ArmCondition.GT) goto B5;
        // cmp w1, #2
        if (ArmCondition.GT) goto B9;
        // cmp w1, #1
        if (ArmCondition.EQ) goto B15;
        // cmp w1, #2
        if (ArmCondition.NE) goto B11;
        // cmp w2, #0
        return Result();

    B5:
        // cmp w1, #6
        if (ArmCondition.GT) goto B12;
        // cmp w1, #5
        if (ArmCondition.EQ) goto B16;
        // cmp w1, #6
        if (ArmCondition.NE) goto B11;
        return Result();

    B9:
        // cmp w1, #3
        if (ArmCondition.EQ) goto B17;
        // cmp w1, #4
        if (ArmCondition.EQ) goto B15;

    B11:
        return Result();

    B12:
        // cmp w1, #7
        if (ArmCondition.EQ) goto B18;
        // cmp w1, #8
        if (ArmCondition.NE) goto B11;

    B15:
        return Result();

    B16:
        return Result();

    B17:
        // cmp w2, #0
        return Result();

    B18:
        return Result();
    }

    public virtual void Initialize()
    {
        return;
    }

    private bool IsInfoViewRequired(CardListCell.ViewData.EditType type)
    {
        // cmp w8, #3
        return Result();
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

    public void SetActiveDeckInfoImage(bool active)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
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
        // cmn w8, #3
        if (x0 == 0) goto B28;
        // cmn w8, #3
        UIPartsCardThumbnail.set_Interactable(/* … */);
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B28;
        // cmp w20, #0
        _ = UnityEngine.GameObject.activeSelf;
        // cmp w22, w0
        if (ArmCondition.EQ) goto B33;
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B28;
        // cmp w20, #0
        UnityEngine.GameObject.SetActive(/* … */);

    B33:
        if (w20 == 0) goto B14;
        if (ArmCondition.GT) goto B39;
        // cmp w20, #2
        if (ArmCondition.GT) goto B43;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B53;
        // cmp w20, #2
        if (ArmCondition.NE) goto B54;
        // cmp w21, #0
        goto B51;

    B39:
        // cmp w20, #6
        if (ArmCondition.GT) goto B46;
        // cmp w20, #5
        if (ArmCondition.EQ) goto B49;
        // cmp w20, #6
        if (ArmCondition.NE) goto B54;
        goto B53;

    B43:
        // cmp w20, #3
        if (ArmCondition.EQ) goto B50;
        // cmp w20, #4
        if (ArmCondition.EQ) goto B53;
        goto B54;

    B46:
        // cmp w20, #7
        if (ArmCondition.EQ) goto B52;
        // cmp w20, #8
        if (ArmCondition.NE) goto B54;
        goto B53;

    B49:
        goto B53;

    B50:
        // cmp w21, #0

    B51:
        goto B53;

    B52:

    B53:

    B54:
        if (x0 == 0) goto B28;
        UnityEngine.UI.Image.set_sprite(/* … */);
        // cmp w22, #2
        if (ArmCondition.HI) goto B14;
        TailCall(Sekai.UI.CardListCell.SetupInfoView);

    B14:
        return;

    B28:
        UnresolvedCall();
    }

    public void SetCheck(bool flag)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsCardThumbnail.set_IsCheck);

    B5:
        UnresolvedCall();
    }

    public void SetCover(bool showCover)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsThumbnail.set_Enabled);

    B5:
        UnresolvedCall();
    }

    public void SetEnableLongPress(bool isEnable)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsCardThumbnail.SetEnableLongPress);

    B5:
        UnresolvedCall();
    }

    public void SetMemorialIcons(bool showTermImage, bool showMemorializableImage)
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B3:
        if (w8 == 0) goto B13;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B5:
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        TailCall(UnityEngine.GameObject.SetActive);

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B10:
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B4;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    public void SetReferenceTween(UIPartsMasterLevel master)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsCardThumbnail.SetReferenceTween);

    B5:
        UnresolvedCall();
    }

    public virtual void Setup(CardThumbnailViewDataBase data, Action<CardThumbnailViewDataBase> onClick, Action<CardThumbnailViewDataBase> onLongPress)
    {
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();

    B18:
        if (x1 == 0) goto B6;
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

    private void SetupInfoView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UI.UIPartsIconInfoView.ViewData>(/* … */);
        if (x20 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B6;
        UI.UIPartsIconInfoView.Setup(/* … */);
        if (x0 == 0) goto B6;
        TailCall(Sekai.UI.UIPartsIconInfoView.Show);

    B6:
        UnresolvedCall();
    }

    private void SetupInteractable(CardListCell.ViewData.EditType editType)
    {
        // cmn w8, #3
        if (x0 == 0) goto B2;
        // cmn w8, #3
        TailCall(Sekai.UIPartsCardThumbnail.set_Interactable);

    B2:
        UnresolvedCall();
    }

    public virtual void SetupSpecialTraining(CardThumbnailViewDataBase data, Action<CardThumbnailViewDataBase> onClick, Action<CardThumbnailViewDataBase> onLongPress, string maxLevelTextKey, bool showsMaxLevelText)
    {
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B24:
        if (x1 == 0) goto B6;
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
        if (w9 != 0) goto B29;
        goto B31;

    B13:
        if (x0 == 0) goto B21;
        UI.UIPartsIconInfoView.Hide(/* … */);
        if (w9 == 0) goto B31;

    B29:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

    B16:
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        TailCall(UnityEngine.GameObject.SetActive);

    B31:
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
