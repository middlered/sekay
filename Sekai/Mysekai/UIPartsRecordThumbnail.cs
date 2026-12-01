// Sekai.Mysekai.UIPartsRecordThumbnail
namespace Sekai.Mysekai;

class UIPartsRecordThumbnail
{
    public UIPartsRecordThumbnail()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(Sekai.UIPartsThumbnail..ctor);
    }

    public void Setup(UserResource userResource, Action<AssetManager.BundleElement> onSuccess, Action<AssetManager.BundleElement> onError)
    {
        if (x1 == 0) goto B5;
        TailCall(Sekai.Mysekai.UIPartsRecordThumbnail.Setup);

    B5:
        UnresolvedCall();
    }

    public void Setup(int recordId, Action<AssetManager.BundleElement> onSuccess, Action<AssetManager.BundleElement> onError)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiMusicRecordModel>(/* … */);
        if (x23 == 0) goto B5;
        CallIndirect(x9);
        if (x0 == 0) goto B6;
        Mysekai.SystemFixtureIcon.Setup(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B5:
        UnresolvedCall();
        goto B18;

    B6:
        UnresolvedCall();
        goto B18;
        goto B12;
        goto B12;
        goto B12;
        goto B12;
        goto B12;

    B12:
        // cmp w1, #1
        if (ArmCondition.NE) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        CP.LogUtility.LogException(/* … */);
        TailCall(Sekai.UIPartsThumbnail.Hide);

    B17:
        UnresolvedCall();
        UnresolvedCall();

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
    }

}
