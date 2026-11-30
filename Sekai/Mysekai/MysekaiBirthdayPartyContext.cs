// Sekai.Mysekai.MysekaiBirthdayPartyContext
namespace Sekai.Mysekai;

class MysekaiBirthdayPartyContext
{
    public MysekaiBirthdayPartyContext(MysekaiBirthdayPartyContext.MysekaiBirthdayPartyParam param)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public override void OnEnter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.ActionButtonEventData>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B4:
        UnresolvedCall();
    }

    public override void OnExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.ActionButtonEventData>(/* … */);
        if (x19 == 0) goto B4;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B4:
        UnresolvedCall();
    }

    public void SetAfterClosedStateType()
    {
        return;
    }

    public MysekaiBirthdayPartyContextType get_BirthdayContextType()
    {
        return Result();
    }

    public override MysekaiContextType get_MysekaiContextType()
    {
        return Result();
    }

    private void set_BirthdayContextType(MysekaiBirthdayPartyContextType value)
    {
        return;
    }

}
