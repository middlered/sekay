// Sekai.Mysekai.ObjectShaderModuleSettingsFactory
namespace Sekai.Mysekai;

class ObjectShaderModuleSettingsFactory
{
    static ObjectShaderModuleSettingsFactory()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B5;
        if (w8 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<Mysekai.ObjectShaderModuleSettingsData>(/* … */);
        TailCall(Unresolved);

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
    }

    public static ObjectShaderModuleSettingsData Get(ObjectShaderUsage usage)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w19, #0xf
        if (ArmCondition.HI) goto B35;
        TailJumpIndirect(x10);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        return Result();
        UnresolvedCall();
        goto B26;
        UnresolvedCall();
        goto B26;
        UnresolvedCall();
        goto B26;
        UnresolvedCall();
        goto B26;
        UnresolvedCall();
        if (x0 == 0) goto B34;
        // cmp w8, #1
        if (ArmCondition.LS) goto B33;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B33;
        goto B31;
        UnresolvedCall();
        goto B26;
        UnresolvedCall();
        goto B32;
        UnresolvedCall();
        if (x0 == 0) goto B34;
        // cmp w8, #1
        if (ArmCondition.LS) goto B33;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B33;
        goto B31;
        UnresolvedCall();
        if (x0 == 0) goto B34;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B33;
        goto B32;
        UnresolvedCall();
        goto B26;
        UnresolvedCall();

    B26:
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        goto B32;
        UnresolvedCall();
        if (x0 == 0) goto B34;
        // cmp w8, #1
        if (ArmCondition.LS) goto B33;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B33;

    B31:

    B32:
        UnresolvedCall();
        CallConstructor<Mysekai.ObjectShaderModuleSettingsData>(/* … */);
        return Result();

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

}
