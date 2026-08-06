using Godot;
using System;

public partial class DamageableComponent : DamageComponent
{
    static StandardMaterial3D outlineMat;
    StandardMaterial3D uniqueOutlineMat;

    public int componentHealth = 100;
    [Export]
    float durability = 1f;
    [Export]
    MeshInstance3D visualMesh;

    Color[] colours = [new Color("81eeffd7"),
    Colors.Yellow,
    Colors.Red];

    public override void _Ready()
    {
        base._Ready();
        visualMesh ??= this;
        outlineMat ??= (StandardMaterial3D)ResourceLoader.Load("res://Materials/ComponentOutline.tres", "StandardMaterial3D");

        StandardMaterial3D material = (StandardMaterial3D)visualMesh.GetSurfaceOverrideMaterial(0).Duplicate();
        visualMesh.SetSurfaceOverrideMaterial(0, material);
    }

    public void TakeDamage(int damage)
    {
        componentHealth -= (int)(damage / durability);
    }

    int lastUpdate = 100;
    public void UpdateColour(int newHealth)
    {
        if (newHealth > lastUpdate)
            return;

        StandardMaterial3D visualMeshMaterial = (StandardMaterial3D)visualMesh.GetSurfaceOverrideMaterial(0);

        if (newHealth <= 0)
        {
            visualMeshMaterial.AlbedoColor = new Color("0c0c0c");

            if(lastUpdate > 0)
            {
                if (uniqueOutlineMat == null)
                    uniqueOutlineMat = (StandardMaterial3D)outlineMat.Duplicate();

                visualMeshMaterial.NextPass = uniqueOutlineMat;

                Tween tween = GetTree().CreateTween();
                Callable outlineChange = Callable.From((float range) => InterpolateColour(uniqueOutlineMat, range));
                Callable clearNextPass = Callable.From(() => { visualMeshMaterial.NextPass = null; });
                tween.TweenMethod(outlineChange, 0f, 1f, 0.3f);
                tween.TweenMethod(outlineChange, 1f, 0f, 0.3f);
                tween.TweenMethod(outlineChange, 0f, 1f, 0.3f);
                tween.TweenMethod(outlineChange, 1f, 0f, 0.3f);
                tween.TweenMethod(outlineChange, 0f, 1f, 0.3f);
                tween.TweenMethod(outlineChange, 1f, 0f, 0.3f);
                tween.TweenCallback(clearNextPass);
            }
        }
        else
        {
            float t = 1 - (newHealth / 100f);
            float delta = 1f / (colours.Length - 1);
            int startIndex = (int)(t / delta);
            if (startIndex == colours.Length - 1)
            {
                visualMeshMaterial.AlbedoColor = colours[colours.Length - 1];
            }

            float localT = (t % delta) / delta;

            visualMeshMaterial.AlbedoColor = (colours[startIndex] * (1f - localT)) +
                    (colours[startIndex + 1] * localT);
        }

        lastUpdate = newHealth;
    }

    void InterpolateColour(StandardMaterial3D material, float val)
    {
        material.AlbedoColor = Colors.Yellow * (1 - val) + Colors.Red * val;
    }
}
