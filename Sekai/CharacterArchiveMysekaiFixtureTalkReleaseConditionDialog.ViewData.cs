// Sekai.CharacterArchiveMysekaiFixtureTalkReleaseConditionDialog.ViewData
namespace Sekai;

class CharacterArchiveMysekaiFixtureTalkReleaseConditionDialog.ViewData
{
    public ViewData(FixtureTalkCategoryMysekaiPageCellData cellData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B23;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B13;
        if (x8 == 0) goto B23;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B7:
        if (w8 == 0) goto B21;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B13:
        _ = CharacterArchive.Mysekai.FixtureTalkCategoryMysekaiPageCellData.TweetText;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        WordingManager.Get(/* … */);
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiTalkReleaseConditionBuilder>(/* … */);
        if (x8 == 0) goto B23;
        if (x21 == 0) goto B23;
        Mysekai.MysekaiTalkReleaseConditionBuilder.CreateReleaseConditionText(/* … */);
        UnresolvedCall();
        _ = CharacterArchive.Mysekai.FixtureTalkCategoryMysekaiPageCellData.MainFixture;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B23;
        // cmp w8, #1
        return Result();

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B23:
        UnresolvedCall();
    }

}
