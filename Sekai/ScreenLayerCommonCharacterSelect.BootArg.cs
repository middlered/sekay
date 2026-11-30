// Sekai.ScreenLayerCommonCharacterSelect.BootArg
namespace Sekai;

class ScreenLayerCommonCharacterSelect.BootArg
{
    public BootArg(CharacterSelectCellBase sSizeCellPrefab, CharacterSelectCellBase mSizeCellPrefab, string descriptionMessage, Action<MasterGameCharacter> onSelectCharacter, Action onClickScreenBackButton)
    {
        CallConstructor<ScreenLayer.BootArgBase>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public string get_DescriptionMessage()
    {
        return Result();
    }

    public CharacterSelectCellBase get_MSizeCellPrefab()
    {
        return Result();
    }

    public Action get_OnClickScreenBackButton()
    {
        return Result();
    }

    public Action<MasterGameCharacter> get_OnSelectCharacter()
    {
        return Result();
    }

    public CharacterSelectCellBase get_SSizeCellPrefab()
    {
        return Result();
    }

}
