// Sekai.Mysekai.MysekaiAnimationCommand
namespace Sekai.Mysekai;

class MysekaiAnimationCommand
{
    public MysekaiAnimationCommand()
    {
        TailCall(Sekai.CommandAnimator..ctor);
    }

    public void PublishAvatarItemUseLeft(string ItemName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        Mysekai.AvatarDataStore.FindPlayer(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.AvatarItemUseAnimationEventData>(/* … */);
        if (x21 == 0) goto B5;
        Mysekai.PlayerAvatarPresenter.OnAvatarItemUseEvent(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    public void PublishAvatarItemUseRight(string ItemName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        Mysekai.AvatarDataStore.FindPlayer(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.AvatarItemUseAnimationEventData>(/* … */);
        if (x21 == 0) goto B5;
        Mysekai.PlayerAvatarPresenter.OnAvatarItemUseEvent(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    public void PublishCurrentFixtureEffectEnd()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.FixtureEffectEventData>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B4:
        UnresolvedCall();
    }

    public void PublishCurrentFixtureEffectPlay()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.FixtureEffectEventData>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B4:
        UnresolvedCall();
    }

    public void PublishFlyingEffectEnd()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.PlayerEffectEventData>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B4:
        UnresolvedCall();
    }

    public void PublishFlyingEffectPlay()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.PlayerEffectEventData>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B4:
        UnresolvedCall();
    }

    public void PublishFootSE()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        Mysekai.AvatarDataStore.FindPlayer(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.PlayerAvatarPresenter.OnFootSEAnimationEvent);

    B5:
        UnresolvedCall();
    }

    public void PublishHarvestAction()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.HarvestAnimationEventData>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B4:
        UnresolvedCall();
    }

    public void PublishHarvestActionEffectOnly()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        Mysekai.AvatarDataStore.FindPlayer(/* … */);
        if (x0 == 0) goto B8;
        _ = Mysekai.PlayerAvatarPresenter.CurrentState;
        // cmp w0, #7
        if (ArmCondition.NE) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.HarvestAnimationEventData>(/* … */);
        if (x20 == 0) goto B8;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void PublishHarvestActionHit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        Mysekai.AvatarDataStore.FindPlayer(/* … */);
        if (x0 == 0) goto B8;
        _ = Mysekai.PlayerAvatarPresenter.CurrentState;
        // cmp w0, #7
        if (ArmCondition.NE) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.HarvestAnimationEventData>(/* … */);
        if (x20 == 0) goto B8;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void PublishHarvestActionObject()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.HarvestAnimationEventData>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B4:
        UnresolvedCall();
    }

    public void Setup(string userId)
    {
        TailCall(Unresolved);
    }

}
