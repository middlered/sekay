// Sekai.Mysekai.MysekaiItemModel
namespace Sekai.Mysekai;

class MysekaiItemModel
{
    public MysekaiItemModel(MysekaiItemType mysekaiItemType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B9;
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMysekaiItems(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B8;
        UnresolvedCall();
        if (x8 == 0) goto B9;
        UnresolvedCall();
        if (x8 == 0) goto B9;
        UnresolvedCall();
        Mysekai.MysekaiItemModel.SetupUserData(/* … */);

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public MysekaiItemModel(int mysekaiItemId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMysekaiItem(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B7;
        UnresolvedCall();
        if (x8 == 0) goto B7;
        UnresolvedCall();
        if (x8 == 0) goto B7;
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiItemModel.SetupUserData);

    B7:
        UnresolvedCall();
    }

    public void SetupUserData()
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        if (x20 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B8;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B9;
        goto B10;

    B7:
        if (x19 != 0) goto B5;

    B8:
        UnresolvedCall();

    B9:

    B10:
        // cmp w20, #0
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B14;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        TimeUtility.TimestampToDateTime(/* … */);
        goto B15;

    B14:

    B15:
        return;
    }

    public string get_Description()
    {
        return Result();
    }

    public string get_IconAssetBundleName()
    {
        return Result();
    }

    public bool get_InPossession()
    {
        return Result();
    }

    public string get_ItemName()
    {
        return Result();
    }

    public DateTime get_LastObtainedAt()
    {
        return Result();
    }

    private MasterMysekaiItem get_MasterMysekaiItem()
    {
        return Result();
    }

    public int get_MysekaiItemId()
    {
        return Result();
    }

    public MysekaiItemType get_MysekaiItemType()
    {
        return Result();
    }

    public int get_Quantity()
    {
        return Result();
    }

    private UserMysekaiItem get_UserMysekaiItem()
    {
        return Result();
    }

    public UserResource get_UserResource()
    {
        return Result();
    }

    private void set_InPossession(bool value)
    {
        return;
    }

    private void set_LastObtainedAt(DateTime value)
    {
        return;
    }

    private void set_Quantity(int value)
    {
        return;
    }

    private void set_UserMysekaiItem(UserMysekaiItem value)
    {
        TailCall(Unresolved);
    }

    private void set_UserResource(UserResource value)
    {
        TailCall(Unresolved);
    }

    // Generated implementations without a unique parent method: 1.
}
