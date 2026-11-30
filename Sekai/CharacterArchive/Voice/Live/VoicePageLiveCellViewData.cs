// Sekai.CharacterArchive.Voice.Live.VoicePageLiveCellViewData
namespace Sekai.CharacterArchive.Voice.Live;

class VoicePageLiveCellViewData
{
    public VoicePageLiveCellViewData(MasterCharacterArchiveVoiceModel voiceModel, string displayPhrase, string displayPhrase2, VoiceAssetInfo voiceAssetInfo, VoiceAssetInfo voiceAssetInfo2, Character2DModel callCharacter2D, Character2DModel responseCharacter2D, bool isAlreadyRead, UnitType cellBackgroundUnitType, IReadOnlyList<string> releaseConditions)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B22;
        _ = MasterCharacterArchiveVoiceModel.ExistsVoiceTags;
        if (w0 == 0) goto B11;
        if (x24 == 0) goto B22;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B13;
        goto B22;

    B11:
        goto B14;

    B12:
        CallIndirect(x8);
        if (x0 == 0) goto B22;

    B13:
        _ = MasterCharacterArchiveVoiceTagModel.Seq;
        // cmp x19, #0
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B14:
        System.String.IsNullOrEmpty(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w24 == 0) goto B17;
        _ = MasterCharacterArchiveVoiceModel.GameCharacterId;
        if (x23 == 0) goto B22;
        goto B21;

    B17:
        if (x21 == 0) goto B22;
        _ = Character2DModel.CharacterId;
        if (x23 == 0) goto B22;
        UnresolvedCall();
        if (x20 == 0) goto B22;
        _ = Character2DModel.CharacterId;

    B21:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B22:
        UnresolvedCall();
    }

    public IReadOnlyList<int> get_AppearanceGameCharacterIds()
    {
        return Result();
    }

    public Character2DModel get_CallCharacter2D()
    {
        return Result();
    }

    public UnitType get_CellBackgroundUnitType()
    {
        return Result();
    }

    public string get_DisplayPhrase()
    {
        return Result();
    }

    public string get_DisplayPhrase2()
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

    public bool get_IsAlreadyRead()
    {
        return Result();
    }

    public bool get_IsPairVoice()
    {
        System.String.IsNullOrEmpty(/* … */);
        return Result();
    }

    public IReadOnlyList<string> get_RelaseConditions()
    {
        return Result();
    }

    public Character2DModel get_ResponseCharacter2D()
    {
        return Result();
    }

    public int get_Seq()
    {
        return Result();
    }

    public VoiceAssetInfo get_VoiceAssetInfo()
    {
        return Result();
    }

    public VoiceAssetInfo get_VoiceAssetInfo2()
    {
        return Result();
    }

    public MasterCharacterArchiveVoiceModel get_VoiceModel()
    {
        return Result();
    }

}
