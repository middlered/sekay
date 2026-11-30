// Sekai.ScreenLayerCommonCharacterSelectModel
namespace Sekai;

class ScreenLayerCommonCharacterSelectModel
{
    public ScreenLayerCommonCharacterSelectModel(ScreenLayerCommonCharacterSelect.BootArg bootArg)
    {
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    public void Dispose()
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void InvokeCallbackBackButton()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public void InvokeCallbackCharacterSelect(MasterGameCharacter gameCharacter)
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    public string get_DescriptionMessage()
    {
        return Result();
    }

    public CharacterSelectCellBase get_MSizeCharacterSelectCellPrefab()
    {
        return Result();
    }

    public CharacterSelectCellBase get_SSizeCharacterSelectCellPrefab()
    {
        return Result();
    }

}
