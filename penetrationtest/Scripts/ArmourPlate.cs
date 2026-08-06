using Godot;
using System;
using System.Collections.Generic;
using System.ComponentModel;

public partial class ArmourPlate : DamageComponent
{
    static StandardMaterial3D overlayMaterial;
    StandardMaterial3D uniqueMaterial = null;
    static StandardMaterial3D armourImpactOverlayMat;
    StandardMaterial3D impactOverlay = null;
    Color[] colours = [Colors.LightGreen, Colors.Yellow, Colors.Red];

    public override void _Ready()
    {
        base._Ready();

        armourImpactOverlayMat ??= (StandardMaterial3D)ResourceLoader.Load("res://Materials/panelHighlight.tres", "StandardMaterial3D");
        overlayMaterial ??= (StandardMaterial3D)ResourceLoader.Load("res://materials/overlayMaterial.tres", "StandardMaterial3D");

        this.MaterialOverlay = null;
    }

    public void Display(int thickestArmourPlate)
    {
        if (uniqueMaterial == null)
            uniqueMaterial = (StandardMaterial3D)overlayMaterial.Duplicate();

        this.MaterialOverlay = uniqueMaterial;
    }

    public void DisplayImpact()
    {
        if(impactOverlay == null)
            impactOverlay = (StandardMaterial3D)armourImpactOverlayMat.Duplicate();

        this.MaterialOverlay = impactOverlay;
        impactOverlay.AlbedoColor = new Color("e0e0e000");
        Tween tween = GetTree().CreateTween();
        Callable plateHighlight = Callable.From((float range) => InterpolateColour(range));

        tween.TweenMethod(plateHighlight, 0f, 1f, 0.3f);
        tween.TweenInterval(0.05f);
        tween.TweenMethod(plateHighlight, 1f, 0f, 0.5f);
    }

    void InterpolateColour(float val)
    {
        impactOverlay.AlbedoColor = new Color("e0e0e000") * (1 - val) + new Color("e0e0e029") * val;
    }
}
