// Sekai.Mysekai.CanvasSiteLayoutedData
namespace Sekai.Mysekai;

class CanvasSiteLayoutedData
{
    public CanvasSiteLayoutedData(int fixtureId, int cardId, bool isSpecialTraining)
    {
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public override void DecrementLayoutedCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        System.Math.Max(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateFixtureEventData>(/* … */);
        if (x20 == 0) goto B8;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B8:
        UnresolvedCall();
    }

    public override void IncrementLayoutedCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateFixtureEventData>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B4:
        UnresolvedCall();
    }

}
