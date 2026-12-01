// Sekai.CharacterArchive.Mysekai.CharacterArchiveMysekaiCellCharacterIconView
namespace Sekai.CharacterArchive.Mysekai;

class CharacterArchiveMysekaiCellCharacterIconView
{
    public CharacterArchiveMysekaiCellCharacterIconView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void CreateSingleLineCharacterIcons(Character2DModel[] character2Ds)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x22 == 0) goto B7;

    B3:
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 != 0) goto B10;
        goto B21;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x22 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B21;

    B10:
        if (w8 == 0) goto B13;
        System.Math.Min(/* … */);
        // cmp w0, #1
        if (ArmCondition.GE) goto B14;
        goto B20;

    B13:
        UnresolvedCall();
        System.Math.Min(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B20;

    B14:

    B15:
        if (x8 == 0) goto B21;
        // cmp w22, w9
        if (ArmCondition.HS) goto B22;
        // cmp w22, w9
        if (ArmCondition.HS) goto B22;
        if (x21 == 0) goto B21;
        Mysekai.CharacterBandIcon.Setup(/* … */);
        Mysekai.CharacterBandIcon.Show(/* … */);
        // cmp w24, w22
        if (ArmCondition.NE) goto B15;

    B20:
        return;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
    }

    private void CreateTwoLineCharacterIcons(Character2DModel[] character2Ds)
    {
        // Generated implementations: 2, 56 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B41;

    B40:
        if (x1 != 0) goto B43;
        goto B6;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B40;

    B41:
        UnresolvedCall();
        if (x1 != 0) goto B43;

    B6:
        if (w9 != 0) goto B42;
        UnresolvedCall();

    B42:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B43:
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B50;
        if (x1 == 0) goto B33;

    B45:
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B36;

    B12:
        if (x8 == 0) goto B39;
        if (w9 == 0) goto B38;
        if (w9 == 0) goto B38;
        if (x21 == 0) goto B39;
        Mysekai.CharacterBandIcon.Setup(/* … */);
        Mysekai.CharacterBandIcon.Show(/* … */);
        if (x8 == 0) goto B39;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B38;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B38;
        if (x21 == 0) goto B39;
        Mysekai.CharacterBandIcon.Setup(/* … */);
        Mysekai.CharacterBandIcon.Show(/* … */);
        if (x8 == 0) goto B39;
        // cmp x9, #3
        if (ArmCondition.LO) goto B38;
        // cmp x9, #3
        if (ArmCondition.LO) goto B38;
        if (x21 == 0) goto B39;
        Mysekai.CharacterBandIcon.Setup(/* … */);
        Mysekai.CharacterBandIcon.Show(/* … */);
        // cmp w8, #6
        // cmp w23, #1
        if (ArmCondition.LT) goto B31;

    B26:
        if (x9 == 0) goto B39;
        // cmp w8, w10
        if (ArmCondition.HS) goto B38;
        // cmp w24, w10
        if (ArmCondition.HS) goto B38;
        if (x21 == 0) goto B39;
        Mysekai.CharacterBandIcon.Setup(/* … */);
        Mysekai.CharacterBandIcon.Show(/* … */);
        // cmp w8, w23
        if (ArmCondition.NE) goto B26;

    B31:
        return;

    B50:
        UnresolvedCall();
        if (x1 != 0) goto B45;

    B33:
        if (w9 != 0) goto B35;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 != 0) goto B12;

    B36:
        if (x8 == 0) goto B39;
        if (w8 != 0) goto B39;

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
    }

    private int GetBottomLineCharacterIconCount(Character2DModel[] character2Ds)
    {
        if (x1 == 0) goto B5;
        // cmp w8, #6
        return Result();

    B5:
        UnresolvedCall();
    }

    public void Setup(Character2DModel[] character2Ds)
    {
        if (x1 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        // cmp w21, #5
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        // cmp w21, #4
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        // cmp w21, #4
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w21, #5
        if (ArmCondition.LT) goto B9;
        TailCall(Sekai.CharacterArchive.Mysekai.CharacterArchiveMysekaiCellCharacterIconView.CreateTwoLineCharacterIcons);

    B9:
        TailCall(Sekai.CharacterArchive.Mysekai.CharacterArchiveMysekaiCellCharacterIconView.CreateSingleLineCharacterIcons);

    B10:
        UnresolvedCall();
    }

}
