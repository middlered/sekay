// Sekai.SideStoryCharacterSelectCell
namespace Sekai;

class SideStoryCharacterSelectCell
{
    public SideStoryCharacterSelectCell()
    {
        TailCall(Sekai.CharacterSelectCellBase..ctor);
    }

    public override void Setup(MasterGameCharacter master, int index)
    {
        CharacterSelectCellBase.SetupCharacterInfo(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B2:
        UnresolvedCall();
    }

}
