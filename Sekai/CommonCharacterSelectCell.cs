// Sekai.CommonCharacterSelectCell
namespace Sekai;

class CommonCharacterSelectCell
{
    public CommonCharacterSelectCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public override void Setup(MasterGameCharacter master, int index)
    {
        CharacterSelectCellBase.SetupCharacterInfo(/* … */);
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

}
