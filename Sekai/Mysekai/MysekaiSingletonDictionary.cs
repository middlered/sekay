// Sekai.Mysekai.MysekaiSingletonDictionary
namespace Sekai.Mysekai;

class MysekaiSingletonDictionary
{
    static MysekaiSingletonDictionary()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public static void Clear()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B16;

    B15:
        if ((w8 & (1UL << 0)) == 0) goto B10;

    B3:
        if (w8 == 0) goto B11;

    B4:
        if (x19 == 0) goto B12;

    B5:
        UnresolvedCall();
        if (w0 == 0) goto B13;
        // cmp w2, #1
        if (ArmCondition.LT) goto B14;
        TailCall(System.Array.Clear);

    B8:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B11:
        UnresolvedCall();
        if (x19 != 0) goto B5;

    B12:
        UnresolvedCall();

    B13:

    B14:
        return;
    }

    public static List<ISingletonMonoBehaviour> get_Dictionary()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

}
