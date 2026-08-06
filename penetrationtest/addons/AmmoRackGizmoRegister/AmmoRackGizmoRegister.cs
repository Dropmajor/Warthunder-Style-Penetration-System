#if TOOLS
using Godot;
using System;

[Tool]
public partial class AmmoRackGizmoRegister : EditorPlugin
{
    private AmmoRackGizmo _gizmoPlugin;

    public override void _EnterTree()
    {
        base._EnterTree();
        _gizmoPlugin = (AmmoRackGizmo)
            GD.Load<CSharpScript>("res://addons/AmmoRackGizmo/AmmoRackGizmo.cs").New(GetUndoRedo());
        AddNode3DGizmoPlugin(_gizmoPlugin);
    }

    public override void _ExitTree()
    {
        base._ExitTree();
        RemoveNode3DGizmoPlugin(_gizmoPlugin);
    }
}
#endif
