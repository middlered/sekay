// Sekai.ApiData.MasterMysekaiPhenomenaTimePeriodTypeIntValue
namespace Sekai.ApiData;

class MasterMysekaiPhenomenaTimePeriodTypeIntValue
{
    public MasterMysekaiPhenomenaTimePeriodTypeIntValue()
    {
        TailCall(System.Object..ctor);
    }

    public void OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        System.Type.GetTypeFromHandle(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        System.Enum.Parse(/* … */);
        if (x0 == 0) goto B11;
        // cmp x8, x9
        if (ArmCondition.NE) goto B12;
        UnresolvedCall();

    B10:
        return;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    public void OnBeforeSerialize()
    {
        return;
    }

    public MysekaiPhenomenaTimePeriodType get_MysekaiPhenomenaTimePeriodType()
    {
        return Result();
    }

    private void set_MysekaiPhenomenaTimePeriodType(MysekaiPhenomenaTimePeriodType value)
    {
        return;
    }

}
