// Sekai.Mysekai.VisitModelRoomSelectDialog
namespace Sekai.Mysekai;

class VisitModelRoomSelectDialog
{
    public VisitModelRoomSelectDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private void OnSelect(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B4:
        UnresolvedCall();
    }

    public void Setup(Action<int> onClickOk)
    {
        // Generated implementations: 1, 112 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterMysekaiHousingExhibitionInSeason(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B15;
        // cmp w8, #1
        if (x21 == 0) goto B11;
        if (ArmCondition.LT) goto B12;

    B8:
        if (x8 == 0) goto B15;
        UnresolvedCall();
        // cmp w23, w8
        if (ArmCondition.LT) goto B8;
        goto B12;

    B11:
        if (ArmCondition.GE) goto B14;

    B12:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B15;
        UI.CustomDropdown.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Unresolved);

    B14:

    B15:
        UnresolvedCall();
    }

}
