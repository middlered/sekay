// Sekai.PracticeResultEffect
namespace Sekai;

class PracticeResultEffect
{
    public PracticeResultEffect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.PracticeResultEffectBase..ctor);
    }

    protected override int GetCardLvTarget(int exp)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Sekai.CardUtility.GetCardLvFromExp);
    }

    protected override void SetCardInfo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        _ = DataShipBase.MasterCard;
        if (x0 == 0) goto B8;
        _ = PracticeResultSubWindowDialog.DataShip.IsTraining;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        CardUtility.GetCardLvMax(/* … */);
        if (x8 == 0) goto B8;
        CardUtility.GetCardLvFromExp(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    protected override void SetNeedCountLv(int cardLvTarget)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CardUtility.GetNeedsCardLvUpExp(/* … */);
        // cmp w9, w8
        // cmp w20, w9
        CardUtility.GetNeedsCardLvUpExp(/* … */);
        return;
    }

    protected override void UpdateDisplay(int exp)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        PracticeResultCountUpEffectBase.UpdateDisplay(/* … */);
        if (x8 == 0) goto B11;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        CardUtility.GetCardLvFromExp(/* … */);
        if (x0 == 0) goto B11;
        _ = DataShipBase.MasterCard;
        if (x0 == 0) goto B11;
        _ = DataShipBase.UserCard;
        CardUtility.GetTotalPower(/* … */);
        if (x0 == 0) goto B11;
        _ = DataShipBase.MasterCard;
        if (x0 == 0) goto B11;
        _ = DataShipBase.UserCard;
        CallIndirect(x9);
        CardUtility.GetTotalPower(/* … */);
        if (x0 == 0) goto B11;
        TailCall(Sekai.UIPartsNumberChanger.SetUp);

    B11:
        UnresolvedCall();
    }

}
