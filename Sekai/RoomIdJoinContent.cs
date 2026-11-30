// Sekai.RoomIdJoinContent
namespace Sekai;

class RoomIdJoinContent
{
    public RoomIdJoinContent()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void AddNumber(int number)
    {
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        if (x0 == 0) goto B12;
        // cmp w8, w9
        if (ArmCondition.GE) goto B11;
        if (x20 == 0) goto B12;
        CallIndirect(x9);
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        if (x0 == 0) goto B12;
        if (x20 == 0) goto B12;
        // cmp w8, #0
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        if (x0 == 0) goto B12;
        if (x20 == 0) goto B12;
        // cmp w9, w8
        UnityEngine.Behaviour.set_enabled(/* … */);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void DeleteNumber()
    {
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        if (x0 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;
        if (x20 == 0) goto B15;
        CallIndirect(x9);
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        if (x0 == 0) goto B15;
        if (x21 == 0) goto B15;
        System.String.Remove(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        if (x0 == 0) goto B15;
        if (x20 == 0) goto B15;
        // cmp w8, #0
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        if (x0 == 0) goto B15;
        if (x20 == 0) goto B15;
        // cmp w9, w8
        TailCall(UnityEngine.Behaviour.set_enabled);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    private void OnClickBackSpace()
    {
        TailCall(Sekai.RoomIdJoinContent.DeleteNumber);
    }

    private void OnClickJoin()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        CallIndirect(x9);
        if (x0 == 0) goto B16;
        // cmp w8, w9
        if (ArmCondition.NE) goto B15;
        if (x0 == 0) goto B16;
        CallIndirect(x9);
        System.Int32.Parse(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B16;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        goto B13;

    B12:

    B13:
        CallIndirect(x8);
        if (x8 == 0) goto B15;
        TailJumpIndirect(x2);

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    private void OnClickNumberButton(int number)
    {
        TailCall(Sekai.RoomIdJoinContent.AddNumber);
    }

    private void OnEnable()
    {
        TailCall(Sekai.RoomIdJoinContent.PlayOpenAnimation);
    }

    private void OnFailed(ErrorReason errorReason)
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        return;
    }

    private void OnJoinRoom()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    private void OnProgress(IRoomIdJoinable.ProgressReason reason)
    {
        return;
    }

    public void PlayOpenAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B5;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        TailCall(DG.Tweening.ShortcutExtensions46.DOFade);

    B5:
        UnresolvedCall();
    }

    public void SetActive(bool active)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void Setup(RoomIdJoinContent.Type type, Action onStartJoinRoom, Action onJoinRoom, Action<ErrorReason> onFailJoinRoom)
    {
        // Generated implementations: 2, 256 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w20, #2
        if (ArmCondition.EQ) goto B6;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B7;
        if (w20 != 0) goto B24;
        UnresolvedCall();
        CallConstructor<MultiLive.MultiLivePrivateRoomJoiner>(/* … */);
        goto B23;

    B6:
        UnresolvedCall();
        CallConstructor<SuperVirtualLive.VirtualLivePrivateRoomJoiner>(/* … */);
        goto B23;

    B7:
        UnresolvedCall();
        CallConstructor<CheerfulCarnival.CheerfulCarnivalPrivateRoomJoiner>(/* … */);
        if (w8 == 0) goto B11;
        if (x21 == 0) goto B12;

    B9:
        if (x20 != 0) goto B15;
        goto B37;

    B11:
        UnresolvedCall();
        if (x21 != 0) goto B9;

    B12:
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B37;

    B15:
        UnresolvedCall();
        if (w8 == 0) goto B18;
        if (x21 != 0) goto B22;
        goto B19;

    B18:
        UnresolvedCall();
        if (x21 != 0) goto B22;

    B19:
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();

    B24:
        if (x22 == 0) goto B37;
        // cmp w8, #1
        if (ArmCondition.LT) goto B29;

    B27:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B37;
        RoomIdNumberButton.Setup(/* … */);
        // cmp w23, w8
        if (ArmCondition.LT) goto B27;

    B29:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B37;
        CallIndirect(x9);
        if (x0 == 0) goto B37;
        CallIndirect(x9);
        if (x0 == 0) goto B37;
        if (x20 == 0) goto B37;
        // cmp w8, #0
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B37;
        CallIndirect(x9);
        if (x0 == 0) goto B37;
        if (x20 == 0) goto B37;
        // cmp w9, w8
        TailCall(UnityEngine.Behaviour.set_enabled);

    B37:
        UnresolvedCall();
    }

}
