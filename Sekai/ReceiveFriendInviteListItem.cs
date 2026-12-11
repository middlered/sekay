// Sekai.ReceiveFriendInviteListItem
namespace Sekai;

class ReceiveFriendInviteListItem
{
    public ReceiveFriendInviteListItem()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Approve()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if ((w8 & (1UL << 0)) == 0) goto B4;

    B2:
        return;

    B6:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B4:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B7;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B7;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B7:
        UnresolvedCall();
    }

    private void Expire()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if ((w8 & (1UL << 0)) == 0) goto B4;

    B2:
        return;

    B6:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B4:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnDestroy()
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void Refresh(int dataIndex, ReceiveFriendInviteViewData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B15;
        if (x0 == 0) goto B15;
        UI.CustomTextMesh.SetText(/* … */);
        if (x1 == 0) goto B7;
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        if (x0 == 0) goto B15;
        UIPartsCardThumbnail.SetMemorialEffect(/* … */);

    B7:
        if (x0 == 0) goto B15;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        if (x0 == 0) goto B15;
        AtlasImage.set_SpriteName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterConfigToFloat(/* … */);
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        TimeUtility.GeAvailableTimeRemain(/* … */);
        ReceiveFriendInviteListItem.UpdateRestTextView(/* … */);
        if (x0 == 0) goto B15;
        TailCall(Sekai.PlayerFrameListCell.Setup);

    B15:
        UnresolvedCall();
    }

    private void Reject()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if ((w8 & (1UL << 0)) == 0) goto B4;

    B2:
        return;

    B6:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B4:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public void SetInteractableContent(bool interactable)
    {
        if (x0 == 0) goto B3;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.UI.Selectable.set_interactable);

    B3:
        UnresolvedCall();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TimeUtility.GeAvailableTimeRemain(/* … */);
        ReceiveFriendInviteListItem.UpdateRestTextView(/* … */);
        // fcmp s8, #0.0
        if (ArmCondition.HI) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);

    B8:
        return;
    }

    private void UpdateRestTextView(float time)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        // fcmp s8, s0
        UnresolvedCall();
        if (x20 == 0) goto B8;
        if (x0 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B10;

    B5:
        if (w8 == 0) goto B9;
        UnresolvedCall();
        if (x19 == 0) goto B8;
        UI.CustomTextMesh.SetWordingText(/* … */);
        return;

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
    }

    public Action<int> get_OnClickApprove()
    {
        return Result();
    }

    public Action<int> get_OnClickReject()
    {
        return Result();
    }

    public Action<int> get_OnDataExpire()
    {
        return Result();
    }

    public void set_OnClickApprove(Action<int> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnClickReject(Action<int> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnDataExpire(Action<int> value)
    {
        TailCall(Unresolved);
    }

}
