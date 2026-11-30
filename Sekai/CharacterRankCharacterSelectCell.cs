// Sekai.CharacterRankCharacterSelectCell
namespace Sekai;

class CharacterRankCharacterSelectCell
{
    public CharacterRankCharacterSelectCell()
    {
        TailCall(Sekai.CharacterSelectCellBase..ctor);
    }

    public override void Setup(MasterGameCharacter master, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B8;
        if (x0 == 0) goto B8;
        UserDataManager.GetCharacter(/* … */);
        UnresolvedCall();
        CharacterSelectCellBase.SetupCharacterInfo(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        UIPartsCharacterRankBadge.Setup(/* … */);
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B8:
        UnresolvedCall();
    }

}
