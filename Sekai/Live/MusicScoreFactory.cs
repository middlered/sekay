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
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<SUS.Converter>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        if (w9 != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        AssetBundleNames.GetLiveMusicScoreName(/* … */);
        if (x20 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (w9 != 0) goto B28;
        UnresolvedCall();

    B28:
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
        if (w9 != 0) goto B25;
        goto B24;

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
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        AssetBundleNames.GetLiveMusicScoreName(/* … */);
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.TextAsset.text;
        if (x19 == 0) goto B9;
        TailCall(Sekai.SUS.Converter.Convert);

    B9:
        UnresolvedCall();
    }

}
