// Sekai.Mysekai.CustomPhotoSiteLayoutedData
namespace Sekai.Mysekai;

class CustomPhotoSiteLayoutedData
{
    public CustomPhotoSiteLayoutedData(int photoSeq)
    {
        TailCall(Sekai.Mysekai.SiteLayoutedDataBase..ctor);
    }

    public override void DecrementLayoutedCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.SiteLayoutedDataBase.DecrementLayoutedCount(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateCustomPhotoSiteLayoutedCountEventData>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B4:
        UnresolvedCall();
    }

    public override void IncrementLayoutedCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.SiteLayoutedDataBase.IncrementLayoutedCount(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateCustomPhotoSiteLayoutedCountEventData>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B4:
        UnresolvedCall();
    }

}
