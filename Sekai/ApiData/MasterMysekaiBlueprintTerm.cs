// Sekai.ApiData.MasterMysekaiBlueprintTerm
namespace Sekai.ApiData;

class MasterMysekaiBlueprintTerm
{
    public MasterMysekaiBlueprintTerm()
    {
        TailCall(System.Object..ctor);
    }

    public void OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;

    B2:
        return;

    B3:
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B2;

    B4:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return;
    }

    public void OnBeforeSerialize()
    {
        return;
    }

}
