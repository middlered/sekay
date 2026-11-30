// Sekai.CharacterArchive.State.VoicePageGachaCellViewData
namespace Sekai.CharacterArchive.State;

class VoicePageGachaCellViewData
{
    public VoicePageGachaCellViewData(MasterCharacterArchiveVoiceModel voiceModel, MasterCard masterCard, string displayPhrase, VoiceAssetInfo voiceAssetInfo, VoicePageGachaCellViewData.DisplayStatusType displayStatus)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UserDataManager.GetCard(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CharacterArchive.State.VoicePageGachaCellViewData.GetCellDisplayPhrase(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        WordingManager.Get(/* … */);
        if (x8 == 0) goto B11;
        System.String.Format(/* … */);
        UnresolvedCall();
        WordingManager.Get(/* … */);
        if (x0 == 0) goto B11;
        _ = MasterGameCharacter.FullName;
        System.String.Format(/* … */);
        UnresolvedCall();
        CharacterArchive.State.VoicePageGachaCellViewData.GetSeq(/* … */);
        return Result();

    B11:
        UnresolvedCall();
    }

    private string GetCellDisplayPhrase(string displayPhrase)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        // cmp w8, #0x13
        if (ArmCondition.LT) goto B7;
        System.String.Substring(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        WordingManager.Get(/* … */);
        TailCall(System.String.Concat);

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    private int GetSeq()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B17;
        // cmp w8, #3
        if (ArmCondition.HS) goto B5;
        return Result();

    B5:
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B7:
        if (w8 == 0) goto B15;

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
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B17:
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

    public string get_DisplayPhrase()
    {
        return Result();
    }

    public VoicePageGachaCellViewData.DisplayStatusType get_DisplayStatus()
    {
        return Result();
    }

    public MasterGameCharacter get_GameCharacter()
    {
        return Result();
    }

    public bool get_IsAcquiredCard()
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

    public int get_Seq()
    {
        return Result();
    }

    private UserCard get_UserCard()
    {
        return Result();
    }

    public VoiceAssetInfo get_VoiceAssetInfo()
    {
        return Result();
    }

    public MasterCharacterArchiveVoiceModel get_VoiceModel()
    {
        return Result();
    }

}
