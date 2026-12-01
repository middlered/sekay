// Sekai.Mysekai.SiteEnvironmentEditState
namespace Sekai.Mysekai;

class SiteEnvironmentEditState
{
    public SiteEnvironmentEditState(SiteLayoutEditor controller)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailJumpIndirect(x2);
    }

    public override FixtureController GetTouchedFixture(Ray ray)
    {
        return Result();
    }

    public override void Initialize()
    {
        return;
    }

    public override void OnClickCancelButton()
    {
        return;
    }

    public override void OnClickDecideButton()
    {
        return;
    }

    public override UniTask OnClickFixtureSelectCell(FixtureSelectorEventData eventData, CancellationToken ct)
    {
        // Async MoveNext: 200 bytes, 10 blocks, 5 conditional branches.
        // Generated implementations: 2, 212 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override void OnDrag(Ray ray, GestureEventData data)
    {
        return;
    }

    protected override void OnDragEnd(Ray ray)
    {
        return;
    }

    protected override void OnDragStart(Ray ray)
    {
        return;
    }

    public void OnEnter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<Mysekai.ChangeEditLayoutEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B5:
        UnresolvedCall();
    }

    public void OnExit()
    {
        return;
    }

    protected override void OnLongTap(GestureEventData eventData, Ray ray)
    {
        return;
    }

    public override void OnPushLayoutCheckButton()
    {
        return;
    }

    protected override void OnTap(GestureEventData eventData, Ray ray)
    {
        return;
    }

    public void OnUpdate()
    {
        return;
    }

    public override void RemoveFixture()
    {
        return;
    }

    public override void RemoveFixtureAll()
    {
        return;
    }

    protected override void SetupEditAction()
    {
        return;
    }

}
