// Sekai.Core.CharacterAdjuster
namespace Sekai.Core;

class CharacterAdjuster
{
    public CharacterAdjuster()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Adjust(CharacterAdjuster.CharacterAdjustData[] characterAdjustDatas)
    {
        if ((w8 & (1UL << 31)) != 0) goto B8;
        if (x1 == 0) goto B9;
        // cmp w8, w9
        if (ArmCondition.GE) goto B8;
        if (x8 == 0) goto B8;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.Transform.set_localScale);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public static void AdjustGameObjects(GameObject gameObjectRoot, CharacterAdjuster.CharacterAdjustData[] characterAdjustDatas, bool includeInactive = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B8:
        if (x0 == 0) goto B11;
        Core.CharacterAdjuster.Adjust(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B8;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

}
