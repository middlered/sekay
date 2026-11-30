// Sekai.Live.Model.MusicVideoCharacterModel
namespace Sekai.Live.Model;

class MusicVideoCharacterModel
{
    public MusicVideoCharacterModel(CharacterModel[] characterList, CharacterInfo[] characterInfos)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public MusicVideoCharacterModel(IVLCharacterResource characterResource)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public CharacterModel GetCharacter(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        // cmp w9, w20
        if (ArmCondition.LE) goto B6;
        if (ArmCondition.LS) goto B11;
        return Result();

    B6:
        UnresolvedCall();
        if (x8 == 0) goto B10;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Debug.LogError(/* … */);
        return Result();

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    public CharacterModel GetCharacterModelByIndex(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B14;

    B8:
        if (x8 == 0) goto B19;
        if (x9 == 0) goto B19;
        // cmp w9, w19
        if (ArmCondition.LE) goto B15;
        if (ArmCondition.LS) goto B20;
        return Result();

    B13:

    B14:
        TailJumpIndirect(x3);

    B15:
        UnresolvedCall();
        if (x8 == 0) goto B21;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.Debug.LogError(/* … */);

    B19:
        return Result();

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
    }

    public bool TryGetCharacter(int characterNumber, bool isInsert, out CharacterInfo outCharacterInfo)
    {
        if (x8 == 0) goto B17;
        // cmp w11, #1
        if (ArmCondition.LT) goto B8;
        goto B5;

    B4:
        // cmp x9, x12
        // cmp x11, x9
        if (ArmCondition.EQ) goto B14;

    B5:
        // cmp w21, #0
        if ((w13 & (1UL << 0)) != 0) goto B4;
        // cmp w10, w1
        if (ArmCondition.EQ) goto B16;
        goto B4;

    B8:

    B14:
        // cmp x9, x8
        if (ArmCondition.NE) goto B10;

    B15:
        return Result();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.EQ) goto B15;

    B10:
        UnresolvedCall();

    B17:
        UnresolvedCall();
    }

    public int get_CharacterCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B8:
        if (x8 == 0) goto B11;
        return Result();

    B10:
        TailJumpIndirect(x2);

    B11:
        UnresolvedCall();
    }

    public CharacterInfo[] get_CharacterInfoList()
    {
        return Result();
    }

    public CharacterModel[] get_CharacterModelList()
    {
        return Result();
    }

}
