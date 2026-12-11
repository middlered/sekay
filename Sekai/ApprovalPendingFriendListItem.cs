// Sekai.ApprovalPendingFriendListItem
namespace Sekai;

class ApprovalPendingFriendListItem
{
    public ApprovalPendingFriendListItem()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        // Generated implementations: 4, 432 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B11;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B11;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B11;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B11;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B11:
        UnresolvedCall();
    }

    public void EnabledCommunityReportButton(long userId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        CommunityReportUtility.CanReportUserId(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B3:
        if (x0 == 0) goto B11;
        UI.CustomButton.HideCover(/* … */);
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        CommunityReportUtility.CanReportUserId(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B8:
        if (x0 == 0) goto B11;
        UI.CustomButton.ShowCover(/* … */);
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B11:
        UnresolvedCall();
    }

    public void Refresh(int dataIndex, ApprovalPendingFriendList.ViewData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B80;
        if (x0 == 0) goto B80;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B80;
        UI.CustomTextMesh.SetText(/* … */);
        if (x1 == 0) goto B8;
        if (x0 == 0) goto B80;
        CallIndirect(x9);
        if (x0 == 0) goto B80;
        UIPartsCardThumbnail.SetMemorialEffect(/* … */);

    B8:
        if (x8 != 0) goto B11;
        if (x8 == 0) goto B80;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B80;

    B11:
        goto B14;

    B13:
        if (x8 == 0) goto B80;

    B14:
        // cmp x23, x9
        if (ArmCondition.GE) goto B34;
        if (x22 == 0) goto B13;
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B23;
        goto B80;

    B22:
        CallIndirect(x8);
        if (x8 == 0) goto B80;

    B23:
        // cmp x23, x9
        if (ArmCondition.HS) goto B93;
        if (x22 == 0) goto B80;
        if (x9 == 0) goto B29;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B27;

    B29:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B81;
        goto B80;

    B31:
        CallIndirect(x8);
        if (x8 == 0) goto B80;

    B81:
        // cmp x23, x9
        if (ArmCondition.HS) goto B93;
        UnresolvedCall();
        goto B13;

    B34:
        if (x8 == 0) goto B80;
        goto B39;

    B38:
        if (x8 == 0) goto B80;

    B39:
        // cmp w27, w9
        if (ArmCondition.GE) goto B85;
        if (x0 == 0) goto B80;
        _ = Honor.HonorInfo.IsValid;
        if (w0 == 0) goto B38;
        if (x8 == 0) goto B80;
        // cmp w27, w9
        if (ArmCondition.HS) goto B93;
        if (x8 == 0) goto B80;
        if (x22 == 0) goto B80;
        if (x9 == 0) goto B80;
        // cmp w28, w10
        if (ArmCondition.HS) goto B93;
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        HonorUtility.Instantiate(/* … */);
        if (x26 == 0) goto B80;
        if (x0 == 0) goto B36;
        UnresolvedCall();
        if (x0 == 0) goto B67;

    B36:
        // cmp w28, w8
        if (ArmCondition.HS) goto B93;
        UnresolvedCall();
        goto B38;

    B85:
        if (x25 == 0) goto B80;
        goto B88;

    B56:
        // cmp x27, x8
        if (ArmCondition.HS) goto B93;
        UnresolvedCall();

    B87:
        if (x25 == 0) goto B80;

    B88:
        // cmp x22, x8
        if (ArmCondition.GE) goto B68;
        if (x8 != 0) goto B87;
        if (x8 == 0) goto B80;
        // cmp x27, x9
        if (ArmCondition.HS) goto B93;
        if (w8 != 0) goto B92;
        UnresolvedCall();

    B92:
        HonorUtility.InstantiateEmpty(/* … */);
        if (x0 == 0) goto B56;
        UnresolvedCall();
        if (x0 != 0) goto B56;

    B67:
        UnresolvedCall();
        UnresolvedCall();

    B68:
        if (x8 == 0) goto B71;
        ApprovalPendingFriendListItem.EnabledCommunityReportButton(/* … */);
        if (x0 != 0) goto B72;
        goto B80;

    B71:
        ApprovalPendingFriendListItem.EnabledCommunityReportButton(/* … */);
        if (x0 == 0) goto B80;

    B72:
        _ = PlayerFrameModel.ExistPlayerFrame;
        if (w8 == 0) goto B77;
        if (x0 == 0) goto B80;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B80;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B80;
        TailCall(Sekai.PlayerFrameListCell.Setup);

    B77:
        if (x0 == 0) goto B80;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B80;
        TailCall(UnityEngine.GameObject.SetActive);

    B80:
        UnresolvedCall();

    B93:
        UnresolvedCall();
    }

    public void SetInteractableContent(bool interactable)
    {
        if (x0 == 0) goto B4;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.UI.Selectable.set_interactable);

    B4:
        UnresolvedCall();
    }

}
