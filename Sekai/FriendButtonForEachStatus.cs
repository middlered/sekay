// Sekai.FriendButtonForEachStatus
namespace Sekai;

class FriendButtonForEachStatus
{
    public FriendButtonForEachStatus()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        // Generated implementations: 1, 208 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B5;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B5:
        UnresolvedCall();
    }

    public void Refresh(FriendUtility.ApprovalStatusType status)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B19;
        goto B5;

    B4:
        if (x8 == 0) goto B19;

    B5:
        // cmp w21, w9
        if (ArmCondition.GE) goto B11;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B19;
        // cmp w21, w9
        if (ArmCondition.HS) goto B20;
        // cmp w9, w20
        if (ArmCondition.NE) goto B4;
        FriendButtonForEachStatus.RefreshInternal(/* … */);
        goto B4;

    B11:
        if ((w23 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnityEngine.Debug.LogWarning(/* … */);
        if (x1 == 0) goto B19;
        if (x8 == 0) goto B18;
        if (w8 == 0) goto B20;
        FriendButtonForEachStatus.RefreshInternal(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
    }

    private void RefreshInternal(ref FriendButtonForEachStatus.StatusInfo info)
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
        if (w0 != 0) goto B14;

    B5:
        if (w8 == 0) goto B16;

    B6:
        if (x0 == 0) goto B17;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B10:
        if (x8 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B17;
        UI.CustomText.UpdateWordingText(/* … */);
        if (w8 != 0) goto B4;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B14:
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B6;

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    public void RemoveAllAndAddListener(Action onClick)
    {
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

    public bool get_Enable()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.get_enabled);

    B5:
        UnresolvedCall();
    }

    public Button.ButtonClickedEvent get_OnClick()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public void set_Enable(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

}
