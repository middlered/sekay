// Sekai.CardMemorialMovieDataCreator
namespace Sekai;

class CardMemorialMovieDataCreator
{
    public CardMemorialMovieDataCreator(MasterCard masterCard, CardMemorialMovieDataCreator.MovieSize movieSize, bool isLoop = true)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public CardMemorialMoviePlayerData Create()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CardMemorialMovieDataCreator.GetMovieAssetBundleName(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (x8 == 0) goto B8;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleNames.GetCardMemorialMovieInfoName(/* … */);

    B7:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B8:
        UnresolvedCall();
    }

    private string GetMovieAssetBundleName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B13;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B9;
        if (w8 != 0) goto B17;
        if (x8 == 0) goto B32;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        TailCall(Sekai.AssetBundleNames.GetMemorialCardFullSizeName);

    B9:
        if (x8 == 0) goto B32;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TailCall(Sekai.AssetBundleNames.GetMemorialCardClipSizeName);

    B13:
        if (x8 == 0) goto B32;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        TailCall(Sekai.AssetBundleNames.GetMemorialCardHighQualitySizeName);

    B17:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B28;
        if ((w8 & (1UL << 0)) == 0) goto B29;

    B19:
        if (w8 == 0) goto B30;

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        CP.LogUtility.LogError(/* … */);
        if (x8 == 0) goto B32;
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        AssetBundleNames.GetMemorialCardFullSizeName(/* … */);
        return Result();

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B29:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B32:
        UnresolvedCall();
    }

}
