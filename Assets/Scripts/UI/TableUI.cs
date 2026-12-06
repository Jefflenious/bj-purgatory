using UnityEngine;
using UnityEngine.Rendering;

public class TableUI : MonoBehaviour
{
    private TableManager _table;

    public void Bind(TableManager table)
    {
        if (_table != null) _table.TableUpdate -= Refresh;
        _table = table;
        _table.TableUpdate += Refresh;
        Refresh();
    }

    void Refresh()
    {
        
    }
}
