// Sekai.CharacterArchive.Voice.CharacterArchiveVoiceCellCommonBackground
namespace Sekai.CharacterArchive.Voice;

class CharacterArchiveVoiceCellCommonBackground
{
    public CharacterArchiveVoiceCellCommonBackground()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Initialize(int gameCharacterId, UnitType unitType)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        ColorUtility.GetCharacterColor(/* … */);
        if (x21 == 0) goto B6;

    B3:
        CallIndirect(x9);
        TailCall(Sekai.CharacterArchive.Voice.CharacterArchiveVoiceCellCommonBackground.InitializeUnitIcon);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        ColorUtility.GetCharacterColor(/* … */);
        if (x21 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private void InitializeUnitIcon(UnitType unitType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #7
        if (ArmCondition.HI) goto B7;
        // tst w8, w9
        if (ArmCondition.EQ) goto B7;
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        TailCall(UnityEngine.GameObject.SetActive);

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnitUtility.GetUnitNonLineLargeIconSpriteName(/* … */);
        if (x21 == 0) goto B17;
        AtlasImage.set_SpriteName(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

}
