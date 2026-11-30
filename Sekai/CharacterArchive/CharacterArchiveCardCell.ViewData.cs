// Sekai.CharacterArchive.CharacterArchiveCardCell.ViewData
namespace Sekai.CharacterArchive;

class CharacterArchiveCardCell.ViewData
{
    public ViewData(int cardId, bool isAfterTraining)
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
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;
        MasterDataManager.GetMasterCard(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        CardUtility.GetUserCard(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B9;
        if (w20 == 0) goto B15;
        _ = UserCard.DoneSpecialTraining;
        if (x0 != 0) goto B19;
        goto B41;

    B9:
        if (x8 == 0) goto B41;
        if (w8 == 0) goto B17;
        TimeUtility.IsPassedCurrentTime(/* … */);
        if (w0 == 0) goto B18;

    B12:
        if (x0 == 0) goto B41;
        _ = MasterCard.ArchiveDisplayType;
        // cmp w0, #1
        if (x0 != 0) goto B19;
        goto B41;

    B15:
        if (x0 != 0) goto B19;
        goto B41;

    B17:
        UnresolvedCall();
        TimeUtility.IsPassedCurrentTime(/* … */);
        if (w0 != 0) goto B12;

    B18:
        if (x0 == 0) goto B41;

    B19:
        _ = MasterCard.ArchiveDisplayType;
        // cmp w0, #2
        if (ArmCondition.NE) goto B21;
        goto B22;

    B21:
        // cmp w8, #0

    B22:
        if (x8 == 0) goto B41;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        AssetBundleNames.GetMemberStillName(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B41;
        AssetBundleNames.GetMemberSmallName(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B41;
        AssetBundleNames.GetMemberCutOutName(/* … */);
        UnresolvedCall();
        if ((w20 & (1UL << 0)) == 0) goto B29;
        goto B31;

    B29:
        if (x8 == 0) goto B41;

    B31:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        AssetBundleNames.GetMemberCutoutFileName(/* … */);
        UnresolvedCall();
        // cmp w20, #0
        UnresolvedCall();
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        WordingManager.Get(/* … */);
        if (x8 == 0) goto B41;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B41;
        if (x0 == 0) goto B41;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B41;
        _ = MasterGameCharacter.FullName;
        System.String.Format(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B41;
        return Result();

    B41:
        UnresolvedCall();
    }

}
