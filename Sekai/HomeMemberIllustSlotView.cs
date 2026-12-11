// Sekai.HomeMemberIllustSlotView
namespace Sekai;

class HomeMemberIllustSlotView
{
    public HomeMemberIllustSlotView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void LoadThumbnail(SlotEditData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B11;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B10;
        System.String.op_Equality(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        AssetBundleNames.GetMemberStillName(/* … */);
        if (x0 == 0) goto B11;
        // cmp w21, #0
        UI.UITextureLoader.Load(/* … */);
        HomeMemberIllustConstants.RefreshRarityImages(/* … */);
        if (x0 == 0) goto B10;
        TailCall(Sekai.CardFrameView.Refresh);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void OnClickSlot()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public void Refresh(SlotEditData data, bool isSelected = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B12;
        // cmp w8, #1
        if (w8 == 0) goto B13;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;

    B5:
        if (w8 == 0) goto B16;

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;

    B7:
        if (w8 == 0) goto B19;

    B8:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B20;

    B9:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;

    B10:
        if (w21 == 0) goto B35;

    B11:
        TailCall(Unresolved);

    B12:
        if (w8 != 0) goto B4;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B14:
        if (x0 == 0) goto B45;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B6;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B17:
        if (x0 == 0) goto B45;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B8;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B20:
        if (x0 == 0) goto B45;
        UnityEngine.GameObject.SetActive(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B29;
        _ = UnityEngine.Component.transform;
        if (w8 == 0) goto B26;
        if (x23 != 0) goto B27;
        goto B28;

    B26:
        UnresolvedCall();
        if (x23 == 0) goto B28;

    B27:
        // cmp x8, x1
        if (ArmCondition.NE) goto B46;

    B28:
        UI.CustomUIParticle.SetCullingRectInChildren(/* … */);

    B29:
        if ((w21 & (1UL << 0)) == 0) goto B31;
        goto B33;

    B31:
        if (x20 == 0) goto B45;

    B33:
        if (x0 == 0) goto B45;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w21 != 0) goto B11;

    B35:
        if (w9 == 0) goto B38;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B39;
        goto B44;

    B38:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B44;

    B39:
        if (x20 == 0) goto B45;
        // cmp w8, w9
        if (ArmCondition.NE) goto B43;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B44;

    B43:
        UnresolvedCall();
        TailCall(Sekai.HomeMemberIllustSlotView.LoadThumbnail);

    B44:
        return;

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();
    }

    public void SetOnClick(Action onClick)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B4:
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B11;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B4;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

}
