// Sekai.Mysekai.CharacterTalkButton
namespace Sekai.Mysekai;

class CharacterTalkButton
{
    public CharacterTalkButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.ActionButton.MysekaiActionButtonBase..ctor);
    }

    private bool CanTalk(out Vector3 avoidancePos)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        if (w8 == 0) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = Mysekai.PlayerAvatarPresenter.UserId;
        if (x21 == 0) goto B10;
        Mysekai.Multi.MysekaiMultiplayNPCController.CanTalkToNPC(/* … */);
        return Result();

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public void ChangeStateCantTalkBalloon(bool state)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w20, #0
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public override void Setup(List<ValueTuple<PlayerActionButtonType, MysekaiUniqueID>> onShowButtonStack, Action onAction, CancellationToken cancellationToken)
    {
        Mysekai.ActionButton.MysekaiActionButtonBase.Setup(/* … */);
        TailCall(Unresolved);
    }

    public override void ShowObject(bool flag)
    {
        // Generated implementations: 1, 292 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.ActionButton.MysekaiActionButtonBase.ShowObject(/* … */);
        Mysekai.CharacterTalkButton.ChangeStateCantTalkBalloon(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailJumpIndirect(x3);
    }

}
