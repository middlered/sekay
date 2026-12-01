// Sekai.GachaAnotherColorDialog
namespace Sekai;

class GachaAnotherColorDialog
{
    public GachaAnotherColorDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    public void Setup(int cardId)
    {
        // Generated implementations: 2, 732 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        MasterDataManager.GetMasterCard(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x24 == 0) goto B17;
        if (x0 == 0) goto B17;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B17;
        if (x24 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B19;

    B8:
        if (w8 == 0) goto B18;
        UnresolvedCall();
        if (x23 == 0) goto B17;
        _ = MasterGameCharacter.FullName;
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B19;

    B12:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B18;
        UnresolvedCall();
        if (x21 == 0) goto B17;
        UI.CustomTextMesh.SetWordingText(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        MasterDataManager.GetMasterMasterLessonReward(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B17;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach);

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
    }

}
