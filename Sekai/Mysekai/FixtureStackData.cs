// Sekai.Mysekai.FixtureStackData
namespace Sekai.Mysekai;

class FixtureStackData
{
    public FixtureStackData(FixtureBundleMeta meta)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B4:
        return Result();

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B6:
        if (x19 == 0) goto B8;
        UnresolvedCall();
        return Result();

    B8:
        UnresolvedCall();
    }

    public void AddStackFixtureUId(MysekaiUniqueID uid)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add);

    B4:
        return;
    }

    public void ClearStackFixtureUIdList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear);

    B4:
        return;
    }

    public void ClearUnderFixtureUId()
    {
        TailCall(Unresolved);
    }

    public void RemoveStackFixtureUId(MysekaiUniqueID uid)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (x0 == 0) goto B6;
        TailCall(System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Remove);

    B6:
        UnresolvedCall();
    }

    public void SetUnderFixtureUId(MysekaiUniqueID uid)
    {
        TailCall(Unresolved);
    }

    public float get_Height()
    {
        return Result();
    }

    public HashSet<MysekaiUniqueID> get_StackFixtureUIdList()
    {
        return Result();
    }

    public MysekaiUniqueID get_UnderFixtureUId()
    {
        return Result();
    }

    private void set_Height(float value)
    {
        return;
    }

    private void set_StackFixtureUIdList(HashSet<MysekaiUniqueID> value)
    {
        TailCall(Unresolved);
    }

    private void set_UnderFixtureUId(MysekaiUniqueID value)
    {
        TailCall(Unresolved);
    }

}
