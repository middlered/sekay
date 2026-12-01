// Sekai.CharacterArchiveCharacterSelectCell
namespace Sekai;

class CharacterArchiveCharacterSelectCell
{
    public CharacterArchiveCharacterSelectCell()
    {
        TailCall(Sekai.CharacterSelectCellBase..ctor);
    }

    public override void Setup(MasterGameCharacter master, int index)
    {
        TailCall(Sekai.CharacterSelectCellBase.SetupCharacterInfo);
    }

}
