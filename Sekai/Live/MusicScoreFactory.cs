// Sekai.Live.MusicScoreFactory
namespace Sekai.Live;

class MusicScoreFactory
{
    public MusicScoreFactory()
    {
        TailCall(System.Object..ctor);
    }

    public static MusicScore Create(LiveBootDataBase bootData)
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
        UnresolvedCall();
        CallConstructor<SUS.Converter>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        if (w8 != 0) goto B7;

    B6:
        UnresolvedCall();

    B7:
        AssetBundleNames.GetLiveMusicScoreName(/* … */);
        if (x20 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x0 == 0) goto B20;
        _ = UnityEngine.TextAsset.text;
        if (x19 == 0) goto B20;
        TailCall(Sekai.SUS.Converter.Convert);

    B15:
        if (x20 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B20;
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (w8 != 0) goto B7;
        goto B6;

    B20:
        UnresolvedCall();
    }

    public static MusicScore Create(string assetBundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<SUS.Converter>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleNames.GetLiveMusicScoreName(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.TextAsset.text;
        if (x19 == 0) goto B9;
        TailCall(Sekai.SUS.Converter.Convert);

    B9:
        UnresolvedCall();
    }

}
