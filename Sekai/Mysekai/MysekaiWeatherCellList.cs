// Sekai.Mysekai.MysekaiWeatherCellList
namespace Sekai.Mysekai;

class MysekaiWeatherCellList
{
    public MysekaiWeatherCellList()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public MysekaiWeatherCell[] GetWeatherCell()
    {
        return Result();
    }

    public void InitWeatherCell(List<MysekaiPhenomenaSchedule> weatherList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B29;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B29;
        if (x23 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B31;

    B8:
        if (w8 == 0) goto B30;
        UnresolvedCall();
        if (x8 == 0) goto B29;
        if (w9 == 0) goto B30;
        if (x0 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B29;
        Mysekai.MysekaiWeatherCell.SetWeatherIcon(/* … */);
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        CallIndirect(x9);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B29;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B29;
        if (x21 == 0) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B31;

    B21:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B30;
        UnresolvedCall();
        if (x8 == 0) goto B29;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B30;
        if (x0 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x19 == 0) goto B29;
        Mysekai.MysekaiWeatherCell.SetWeatherIcon(/* … */);
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        CallIndirect(x9);
        return;

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
    }

}
