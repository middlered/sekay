// Sekai.MasterGachaExtraModel
namespace Sekai;

class MasterGachaExtraModel
{
    public MasterGachaExtraModel(MasterGachaExtra master)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        if (x8 == 0) goto B8;
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        TailCall(UnityEngine.Debug.LogError);

    B8:
        UnresolvedCall();
    }

    public GachaExtraResourceDisplayType get_DisplayType()
    {
        return Result();
    }

    public int get_Id()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public int get_ResourceBoxId()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    private string get_gachaExtraResourceDisplayType()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public MasterGachaExtra get_master()
    {
        return Result();
    }

    private void set_master(MasterGachaExtra value)
    {
        TailCall(Unresolved);
    }

}
