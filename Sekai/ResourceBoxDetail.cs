// Sekai.ResourceBoxDetail
namespace Sekai;

class ResourceBoxDetail
{
    public ResourceBoxDetail()
    {
        TailCall(System.Object..ctor);
    }

    public void CostumeSetup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterCostume3D(/* … */);
        if (x0 == 0) goto B15;
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);

    B15:
        return;

    B9:
        UnresolvedCall();
    }

    public void OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.String.Intern(/* … */);
        goto B5;

    B4:

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B7;
        System.String.Intern(/* … */);
        goto B8;

    B7:

    B8:
        UnresolvedCall();
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return;
    }

    public void OnBeforeSerialize()
    {
        return;
    }

    public int get_ColorId()
    {
        return Result();
    }

    public int get_Costume3dGroupId()
    {
        return Result();
    }

    public int get_Costume3dId()
    {
        return Result();
    }

    public FigureType get_Figure()
    {
        return Result();
    }

    public CostumePartType get_PartType()
    {
        return Result();
    }

    public ResourceType get_ResourceType()
    {
        return Result();
    }

    private void set_ColorId(int value)
    {
        return;
    }

    private void set_Costume3dGroupId(int value)
    {
        return;
    }

    private void set_Costume3dId(int value)
    {
        return;
    }

    private void set_Figure(FigureType value)
    {
        return;
    }

    private void set_PartType(CostumePartType value)
    {
        return;
    }

    private void set_ResourceType(ResourceType value)
    {
        return;
    }

}
