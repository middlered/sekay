// Sekai.CharacterArchive.Voice.CardMemorial.CardMemorialVoicePageCellViewData
namespace Sekai.CharacterArchive.Voice.CardMemorial;

class CardMemorialVoicePageCellViewData
{
    public CardMemorialVoicePageCellViewData(MasterCharacterArchiveVoiceModel voiceModel, MasterCard masterCard, MasterCardMemorialization cardMemorialMaster, UserCardMemorialization userCardMemorial)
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
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B19;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B19;
        // cmp x9, #0
        CharacterArchive.Voice.CardMemorial.CardMemorialVoicePageCellViewData.CreateCellDisplayPhrase(/* … */);
        UnresolvedCall();
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        AssetBundleNames.GetMemorialVoiceBundleName(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        WordingManager.Get(/* … */);
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B13;
        _ = MasterGameCharacter.FullName;
        if (x0 != 0) goto B14;

    B13:

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        WordingManager.Get(/* … */);
        System.String.Concat(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        TailCall(Unresolved);

    B19:
        UnresolvedCall();
    }

    private static string CreateCellDisplayPhrase(bool isMemorialized, string displayPhrase)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w20 & (1UL << 0)) == 0) goto B5;
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B7;
        goto B12;

    B5:
        if (w8 == 0) goto B13;
        TailCall(Sekai.WordingManager.Get);

    B7:
        if (x19 == 0) goto B14;
        // cmp w8, #0x13
        if (ArmCondition.LT) goto B12;
        System.String.Substring(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        WordingManager.Get(/* … */);
        TailCall(System.String.Concat);

    B12:
        return Result();

    B13:
        UnresolvedCall();
        TailCall(Sekai.WordingManager.Get);

    B14:
        UnresolvedCall();
    }

    public string get_CardNamePrefix()
    {
        return Result();
    }

    public string get_CellDisplayPhrase()
    {
        return Result();
    }

    public string get_CharacterFullName()
    {
        return Result();
    }

    public string get_DisplayPhrase()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public bool get_IsLocked()
    {
        // cmp x8, #0
        return Result();
    }

    public bool get_IsMemorialized()
    {
        // cmp x8, #0
        return Result();
    }

    public MasterCard get_MasterCard()
    {
        return Result();
    }

    public string get_ReleaseCondition()
    {
        return Result();
    }

    public VoiceAssetInfo get_VoiceAssetInfo()
    {
        return Result();
    }

}
