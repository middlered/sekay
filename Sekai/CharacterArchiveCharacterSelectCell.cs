// Sekai.CharacterArchiveCharacterSelectCell
namespace Sekai;

class CharacterArchiveCharacterSelectCell
{
    public CharacterArchiveCharacterSelectCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public override void Setup(MasterGameCharacter master, int index)
    {
        TailCall(Sekai.CharacterSelectCellBase.SetupCharacterInfo);
    }

}
