// Sekai.Mysekai.MysekaiBirthdayDeliveryViewData
namespace Sekai.Mysekai;

class MysekaiBirthdayDeliveryViewData
{
    public MysekaiBirthdayDeliveryViewData(BirthdayPartySiteData siteData, MasterBirthdayPartyDeliveryReward[] masterBirthdayPartyDeliveryRewards)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        Mysekai.MysekaiBirthdayDeliveryViewData.GetMemberBonusAmount(/* … */);
        Mysekai.MysekaiBirthdayDeliveryViewData.GetMaxDeliveryPoint(/* … */);
        _ = Mysekai.BirthdayPartySiteData.CurrentCostItemQuantity;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x8 == 0) goto B6;
        if (x21 == 0) goto B6;
        UnresolvedCall();
        _ = Mysekai.BirthdayPartySiteData.CurrentDeliveryPoint;
        return Result();

    B6:
        UnresolvedCall();
    }

    public float GetDeliveryGaugeFill()
    {
        UnresolvedCall();
        // fcmp s0, s1
        // fcmp s0, #0.0
        return Result();
    }

    private int GetMaxDeliveryPoint()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B6;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Debug.LogWarning(/* … */);
        return Result();

    B6:
        ImprovedLinq.Last<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B8;
        return Result();

    B8:
        UnresolvedCall();
    }

    private int GetMemberBonusAmount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        MasterDataManager.GetMasterBirthdayPartyDeliveryPointBonusesByPartyId(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B6:
        return Result();

    B7:
        if (x19 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.LT) goto B15;
        goto B11;

    B10:
        // cmp w21, w8
        if (ArmCondition.GE) goto B6;

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x24 == 0) goto B16;
        if (x0 == 0) goto B16;
        UserDataManager.GetCard(/* … */);
        if (x0 == 0) goto B10;
        goto B10;

    B15:
        return Result();

    B16:
        UnresolvedCall();
    }

    public void ResetAnimationTime()
    {
        return;
    }

    public void UpdateMaterialQuantity(int materialQuantity)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void UpdateViewData(UpdateBirthdayPartyProgressViewEventData eventData)
    {
        if (x1 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;

    B8:
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        if (x9 == 0) goto B7;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public int get_AddPointInLoop()
    {
        return Result();
    }

    public int get_AfterRequirePoint()
    {
        return Result();
    }

    public float get_AnimationTime()
    {
        return Result();
    }

    public int get_BeforePoint()
    {
        return Result();
    }

    public int get_BeforeRequirePoint()
    {
        return Result();
    }

    public int get_BirthdayDeliveryId()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool get_CanDelivery()
    {
        // cmp w8, #0
        return Result();
    }

    public MysekaiDeliveryCharacterCell.ViewData get_CellViewData()
    {
        return Result();
    }

    public int get_CharacterUnitId()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public int get_CurrentPoint()
    {
        return Result();
    }

    public int get_MaterialItemId()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public int get_MemberBonus()
    {
        return Result();
    }

    private void set_AddPointInLoop(int value)
    {
        return;
    }

    private void set_AfterRequirePoint(int value)
    {
        return;
    }

    private void set_BeforePoint(int value)
    {
        return;
    }

    private void set_BeforeRequirePoint(int value)
    {
        return;
    }

    private void set_CellViewData(MysekaiDeliveryCharacterCell.ViewData value)
    {
        TailCall(Unresolved);
    }

    private void set_CurrentPoint(int value)
    {
        return;
    }

}
