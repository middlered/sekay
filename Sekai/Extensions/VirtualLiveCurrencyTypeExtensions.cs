// Sekai.Extensions.VirtualLiveCurrencyTypeExtensions
namespace Sekai.Extensions;

class VirtualLiveCurrencyTypeExtensions
{
    public static CheerMessageResourceType ToCheerMessageResourceType(VirtualLiveCurrencyType self)
    {
        // cmp w0, #2
        if (ArmCondition.HS) goto B2;
        return Result();

    B2:
        // cmp w0, #3
        if (ArmCondition.NE) goto B4;
        return Result();

    B4:
        // cmp w0, #2
        if (ArmCondition.NE) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public static ResourceType ToResourceType(VirtualLiveCurrencyType self)
    {
        // cmp w0, #1
        if (ArmCondition.GT) goto B10;
        if (w0 == 0) goto B12;
        // cmp w0, #1
        if (ArmCondition.NE) goto B15;
        return Result();

    B10:
        // cmp w0, #2
        if (ArmCondition.NE) goto B13;
        return Result();

    B12:
        return Result();

    B13:
        // cmp w0, #3
        if (ArmCondition.NE) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

}
