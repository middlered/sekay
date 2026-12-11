// Sekai.CharacterArchive.Voice.OneWord.VoicePageOneWordCellViewData
namespace Sekai.CharacterArchive.Voice.OneWord;

class VoicePageOneWordCellViewData
{
    public VoicePageOneWordCellViewData(MasterCharacterArchiveVoiceModel voiceModel, MasterLoginBonusLive2DModel loginBonusLive2D)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        _ = MasterLoginBonusLive2DModel.Serif;
        _ = MasterLoginBonusLive2DModel.AssetBundleName;
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        AssetBundleNames.GetSystemLive2DVoiceBundleName(/* … */);
        _ = MasterLoginBonusLive2DModel.VoiceCueName;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CharacterArchive.Voice.OneWord.VoicePageOneWordCellViewData>(/* … */);
        UnresolvedCall();
        CallConstructor<Live2DViewData>(/* … */);
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public VoicePageOneWordCellViewData(MasterCharacterArchiveVoiceModel voiceModel, MasterSystemLive2DModel systemLive2D)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        _ = MasterSystemLive2DModel.Serif;
        _ = MasterSystemLive2DModel.AssetBundleName;
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        AssetBundleNames.GetSystemLive2DVoiceBundleName(/* … */);
        _ = MasterSystemLive2DModel.VoiceCueName;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CharacterArchive.Voice.OneWord.VoicePageOneWordCellViewData>(/* … */);
        UnresolvedCall();
        CallConstructor<Live2DViewData>(/* … */);
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public VoicePageOneWordCellViewData(MasterCharacterArchiveVoiceModel voiceModel, string displayPhrase, VoiceAssetInfo voiceAssetInfo, UnitType cellBackgroundUnitType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x24 == 0) goto B14;
        _ = MasterCharacterArchiveVoiceModel.GameCharacterId;
        if (x25 == 0) goto B14;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B14;
        // cmp w8, #1
        if (x0 == 0) goto B14;
        MasterCharacterArchiveVoiceModel.ContainsTag(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B13;

    B8:
        if (x0 == 0) goto B14;
        MasterCharacterArchiveVoiceModel.ContainsTag(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        goto B13;

    B11:
        if (x0 == 0) goto B14;
        MasterCharacterArchiveVoiceModel.ContainsTag(/* … */);
        // cmp w0, #0

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    private int GetSeq()
    {
        if (x0 == 0) goto B8;
        MasterCharacterArchiveVoiceModel.ContainsTag(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B3;
        return Result();

    B3:
        if (x0 == 0) goto B8;
        MasterCharacterArchiveVoiceModel.ContainsTag(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        return Result();

    B6:
        if (x0 == 0) goto B8;
        MasterCharacterArchiveVoiceModel.ContainsTag(/* … */);
        // cmp w0, #0
        return Result();

    B8:
        UnresolvedCall();
    }

    public UnitType get_CellBackgroundUnitType()
    {
        return Result();
    }

    public string get_DisplayPhrase()
    {
        return Result();
    }

    public bool get_ExistsTags()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if (x19 == 0) goto B9;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B11;

    B9:
        return Result();

    B10:

    B11:
        CallIndirect(x8);
        // cmp w0, #0
        return Result();

    B12:
        UnresolvedCall();
    }

    public MasterGameCharacter get_GameCharacter()
    {
        return Result();
    }

    public bool get_IsLive2DTalk()
    {
        // cmp x8, #0
        return Result();
    }

    public Live2DViewData get_Live2DViewData()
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

    public int get_VoiceTagSeq()
    {
        return Result();
    }

}
