// Sekai.Mysekai.HarvestPlayerLocalData
namespace Sekai.Mysekai;

class HarvestPlayerLocalData
{
    public HarvestPlayerLocalData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public ToolDataModel get_SelectToolDataModel()
    {
        return Result();
    }

    public Dictionary<MysekaiToolType, ToolDataModel> get_UsedTools()
    {
        return Result();
    }

    public List<ToolDataModel> get_UserToolList()
    {
        return Result();
    }

    public void set_SelectToolDataModel(ToolDataModel value)
    {
        TailCall(Unresolved);
    }

    public void set_UsedTools(Dictionary<MysekaiToolType, ToolDataModel> value)
    {
        TailCall(Unresolved);
    }

}
