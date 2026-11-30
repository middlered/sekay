// Sekai.Core.Live.WaterEyePresetTable
namespace Sekai.Core.Live;

class WaterEyePresetTable
{
    public WaterEyePresetTable()
    {
        TailCall(UnityEngine.ScriptableObject..ctor);
    }

    public WaterEyePresetTable.TableItem ElementAt(int index)
    {
        if ((w1 & (1UL << 31)) != 0) goto B4;
        if (x8 == 0) goto B5;
        // cmp w9, w1
        if (ArmCondition.LE) goto B4;
        return Result();

    B4:
        return Result();

    B5:
        UnresolvedCall();
    }

    public IReadOnlyList<WaterEyePresetTable.TableItem> get_Items()
    {
        return Result();
    }

}
