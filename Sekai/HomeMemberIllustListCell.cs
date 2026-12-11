// Sekai.HomeMemberIllustListCell
namespace Sekai;

class HomeMemberIllustListCell
{
    public HomeMemberIllustListCell()
    {
        TailCall(Sekai.UI.CardListCell..ctor);
    }

    private void OnClickCell()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    private void RefreshGrayOutCover()
    {
        if (x0 == 0) goto B3;
        if ((w9 & (1UL << 0)) == 0) goto B4;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        return;

    B4:
        TailCall(UnityEngine.GameObject.SetActive);
    }

    public void SetGrayedOut(bool isGrayedOut)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        return;
    }

    public void SetNewBadge(bool isVisible)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.GameObject.SetActive);

    B6:
        UnresolvedCall();
    }

    public void SetSelected(bool isSelected)
    {
        if (x0 == 0) goto B2;
        UnityEngine.GameObject.SetActive(/* … */);

    B2:
        if (x0 == 0) goto B5;
        if ((w8 & (1UL << 0)) == 0) goto B6;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        return;

    B6:
        TailCall(UnityEngine.GameObject.SetActive);
    }

    public void Setup(CardThumbnailViewDataBase data, Action<CardThumbnailViewDataBase> onClick)
    {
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

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B4:
        if (x19 != 0) goto B13;
        goto B26;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B7:
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B35;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x21 == 0) goto B35;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B35;
        if (x19 == 0) goto B26;

    B13:
        if (x8 == 0) goto B26;
        // cmp w22, #0
        // cmp w8, w9
        if (ArmCondition.NE) goto B17;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B22;

    B17:
        UnresolvedCall();
        if (x8 == 0) goto B35;
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        AssetBundleNames.GetMemberStillName(/* … */);
        if (x0 == 0) goto B22;
        // cmp w22, #0
        UI.UITextureLoader.Load(/* … */);

    B22:
        if (x8 == 0) goto B35;
        HomeMemberIllustConstants.RefreshRarityImages(/* … */);
        if (x0 == 0) goto B25;
        CardFrameView.Refresh(/* … */);

    B25:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B27;

    B26:
        return;

    B27:
        if ((w8 & (1UL << 0)) != 0) goto B33;
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        if (x22 == 0) goto B32;
        // cmp x8, x1
        if (ArmCondition.NE) goto B36;

    B32:
        UI.CustomUIParticle.SetCullingRectInChildren(/* … */);

    B33:
        if (x0 == 0) goto B35;
        TailCall(UnityEngine.GameObject.SetActive);

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();
    }

}
