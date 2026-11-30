// Sekai.ACUtility
namespace Sekai;

class ACUtility
{
    public static CDCParam GetStatus()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B4;
        SGE.SSS.Anatomia.GetString(/* … */);
        UnresolvedCall();
        SGE.SSS.Anatomia.GetBoolean(/* … */);
        SGE.SSS.Anatomia.GetBoolean(/* … */);
        SGE.SSS.Anatomia.GetString(/* … */);
        UnresolvedCall();
        SGE.SSS.Anatomia.GetBoolean(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public static void SendStatus()
    {
        ACUtility.GetStatus(/* … */);
        TailCall(Sekai.ACUtility.SendStatus);
    }

    public static void SendStatus(CDCParam param)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<PostUserParamAPI>(/* … */);
        _ = APIExecutor.Instance;
        if (x0 == 0) goto B4;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

}
