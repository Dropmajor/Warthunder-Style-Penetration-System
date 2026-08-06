using Godot;
using System.Collections.Generic;

public partial class PenetrationSystem : Node3D
{
    public enum ShellType
    {
        AP = 0,
        APHE = 1,
        APCR = 2,
        HEAT = 3,
        Spalling = 4
    }

    public static HitHistory[] RunPenetrationSimulation(Vector3 shellOrigin, Vector3 shellDirection, DamageModel target, Shell shell)
    {
        List<IntersectResult> hitComponents = [.. GetPathOfTravelCollisions(shellOrigin, shellDirection, target)];
        List<HitHistory> hitHistory = new List<HitHistory>();

        bool ended = false;
        for(int i = 0; i < hitComponents.Count && !ended; i++)
        {
            IntersectResult intersection = hitComponents[i];
            HitHistory newStage = new HitHistory(intersection.component, hitComponents[i].hitPoint);
            float effectiveThickness = intersection.component.thickness / Mathf.Cos(intersection.angle);

            float penetration = shell.CalculatePenetration(intersection.angle);

            if (intersection.component is DamageableComponent component)
            {
                newStage.originalHealth = component.componentHealth;
                float kineticEnergy = 0.5f * shell.mass * shell.velocity;
                component.TakeDamage((int)kineticEnergy / 3);
                newStage.newHealth = component.componentHealth;
            }

            bool ricochet = (GD.Randf() < shell.GetRicochetChance(effectiveThickness, intersection.angle));
            if (effectiveThickness < penetration)
            {
                float residualVelocity = shell.CalculateResidualVelocity(intersection.angle, effectiveThickness);
                float volumeDisplaced = Mathf.Pi * Mathf.Pow((shell.caliber) / 2, 2) * effectiveThickness * 0.001f;
                float massDisplaced = volumeDisplaced * 7850;
                int fragmentAmount = (int)(massDisplaced / 0.15f);
                HitHistory[][] shrapnel = new HitHistory[fragmentAmount][];
                for (int j = 0; j < fragmentAmount; j++)
                {
                    Vector3 spallDirection = shellDirection;
                    spallDirection += AddNoiseOnAngle(-40, 40);
                    Shell shrapnelPiece = new Shell(ShellType.Spalling, shell.velocity - residualVelocity, 10, massDisplaced / fragmentAmount);
                    shrapnel[j] = RunPenetrationSimulation(hitComponents[i].hitPoint, spallDirection, target, shrapnelPiece);
                }
                shell.velocity = residualVelocity;
                newStage.Spalling = shrapnel;
                hitHistory.Add(newStage);
                if (shell is APHE aphe)
                {
                    if (effectiveThickness > aphe.fuseSensitivity)
                        aphe.fuseTriggered = true;
                    if (aphe.fuseTriggered && i < hitComponents.Count - 1)
                    {
                        float distanceFused = hitComponents[i + 1].distance - hitComponents[i].distance;
                        if (distanceFused >= aphe.fuseDelay)
                        {
                            ended = true;
                            Vector3 detonationLocation = hitComponents[i].hitPoint.MoveToward(hitComponents[i + 1].hitPoint, aphe.fuseDelay);
                            int spallAmount = (int)(1000 * (aphe.tntFiller / aphe.mass) + aphe.mass + (aphe.tntFiller * 1000) / 2);
                            HitHistory[][] APHEShrapnel = new HitHistory[spallAmount][];
                            for (int j = 0; j < spallAmount; j++)
                            {
                                Vector3 spallDirection = shellDirection;
                                spallDirection += AddNoiseOnAngle(-180, 180);
                                Shell shrapnelPiece = new Shell(ShellType.Spalling, shell.velocity, 5, massDisplaced / spallAmount);
                                APHEShrapnel[j] = RunPenetrationSimulation(detonationLocation, spallDirection, target, shrapnelPiece);
                            }
                            HitHistory detonationResult = new HitHistory(null, detonationLocation);
                            detonationResult.Spalling = APHEShrapnel;
                            hitHistory.Add(detonationResult);
                        }
                        else
                        {
                            aphe.fuseDelay -= distanceFused;
                        }
                    }
                }
            }
            else
            {
                ended = true;
                hitHistory.Add(newStage);
                if (shell.type != ShellType.Spalling && ricochet)
                {
                    Vector3 newDirection = shellDirection - 2 * shellDirection.Dot(intersection.collisionNormal) * intersection.collisionNormal;
                    Vector3 normal = intersection.collisionNormal;
                    float ricochetExtremity = newDirection.Dot(normal);
                    if (ricochetExtremity < 0)
                        normal = -normal;
                    newDirection = newDirection.Lerp(shellDirection, 0.8f * Mathf.Abs(ricochetExtremity));
                    float newVelocity = shell.velocity * 0.7f - (0.5f * (1 - ricochetExtremity));
                    shell.velocity = newVelocity;
                    hitHistory.AddRange(RunPenetrationSimulation(hitComponents[i].hitPoint, newDirection, target, shell));
                }
            }
        }

        if (!ended)
        {
            Vector3 endPoint;
            if(hitComponents.Count != 0)
                endPoint = hitHistory[hitHistory.Count - 1].hitPoint + shellDirection * 2;
            else
                endPoint = shellOrigin + shellDirection * 2;
            HitHistory newStage = new HitHistory(null, endPoint);
            hitHistory.Add(newStage);
        }

        return hitHistory.ToArray();
    }

    public static IntersectResult[] GetPathOfTravelCollisions(Vector3 PathOrigin, Vector3 PathDirection, DamageModel PathTarget)
    {
        List<IntersectResult> hitComponents = new List<IntersectResult>();
        foreach (DamageComponent component in PathTarget.GetAllModelComponents())
        {
            Aabb componentBounds = component.GlobalTransform * component.GetAabb();
            if (RayIntersectsAabb(componentBounds, PathOrigin, PathDirection))
            {
                Vector3[] componentFaces = component.Mesh.GetFaces();
                for (int i = 0; i < componentFaces.Length; i += 3)
                {
                    Vector3 vertex1 = component.GlobalPosition + DamageComponent.ApplyRotation(componentFaces[i], component.GlobalRotation);
                    Vector3 vertex2 = component.GlobalPosition + DamageComponent.ApplyRotation(componentFaces[i + 1], component.GlobalRotation);
                    Vector3 vertex3 = component.GlobalPosition + DamageComponent.ApplyRotation(componentFaces[i + 2], component.GlobalRotation);

                    if (GetRayFaceIntersection(PathOrigin, PathDirection, vertex1, vertex2, vertex3,
                        out Vector3 rayIntersect, out float rayDistance))
                    {
                        Vector3 edge1 = vertex1 - vertex3;
                        Vector3 edge2 = vertex2 - vertex3;
                        Vector3 faceNormal = edge1.Cross(edge2).Normalized();
                        float angle = Mathf.Acos(faceNormal.Dot(PathDirection));
                        if (angle > Mathf.Pi / 2)
                            angle = Mathf.Pi - angle;

                        hitComponents.Add(new IntersectResult(component, rayIntersect, rayDistance, angle, faceNormal));
                        if (!component.allowMultihit)
                            break;
                    }
                }
            }
        }
        hitComponents.Sort((a, b) => a.distance.CompareTo(b.distance));
        return hitComponents.ToArray();
    }

    public static bool RayIntersectsAabb(Aabb aabb, Vector3 rayOrigin, Vector3 rayDir)
    {
        float tMin = float.MinValue;
        float tMax = float.MaxValue;

        // Loop through X, Y, Z
        for (int i = 0; i < 3; i++)
        {
            float origin = rayOrigin[i];
            float direction = rayDir[i];
            float min = aabb.Position[i];
            float max = aabb.Position[i] + aabb.Size[i];

            if (Mathf.Abs(direction) < 1e-8f)
            {
                // Ray is parallel to slab — no hit if origin not within slab
                if (origin < min || origin > max)
                    return false;
            }
            else
            {
                float invD = 1.0f / direction;
                float t1 = (min - origin) * invD;
                float t2 = (max - origin) * invD;

                if (t1 > t2)
                {
                    (t2, t1) = (t1, t2);
                }

                tMin = Mathf.Max(tMin, t1);
                tMax = Mathf.Min(tMax, t2);

                if (tMin > tMax)
                    return false;
            }
        }

        return true;
    }

    static Vector3 AddNoiseOnAngle(double min, double max)
    {
        float xNoise = (float)(GD.RandRange(min, max) + GD.RandRange(min, max)) / 2f;
        float yNoise = (float)(GD.RandRange(min, max) + GD.RandRange(min, max)) / 2f;
        float zNoise = (float)(GD.RandRange(min, max) + GD.RandRange(min, max)) / 2f;

        Vector3 noise = new Vector3(
          Mathf.Sin(2 * Mathf.Pi * xNoise / 360),
          Mathf.Sin(2 * Mathf.Pi * yNoise / 360),
          Mathf.Sin(2 * Mathf.Pi * zNoise / 360)
        );
        return noise;
    }

    public static float CalculateVelocityAtDistance(Shell shell, float distance)
    {
        float k = (1.225f * 0.005f * (Mathf.Pi * Mathf.Pow((shell.caliber * 10) / 2, 2))) / (2 * shell.mass);
        return shell.velocity * Mathf.Exp(-k * distance);
    }

    static bool GetRayFaceIntersection(Vector3 rayOrigin, Vector3 rayDirection, Vector3 v0, Vector3 v1, Vector3 v2, 
        out Vector3 intersectionPoint, out float distance)
    {
        intersectionPoint = Vector3.Zero;
        distance = 0;
        Vector3 edge1 = v1 - v0;
        Vector3 edge2 = v2 - v0;
        Vector3 h = rayDirection.Cross(edge2);
        float a = edge1.Dot(h);

        if (a > -Mathf.Epsilon && a < Mathf.Epsilon)
        {
            return false;
        }

        float f = 1 / a;
        Vector3 s = rayOrigin - v0;
        float u = f * (s.Dot(h));

        if (u < 0.0 || u > 1.0)
        {
            return false;
        }

        Vector3 q = s.Cross(edge1);
        float v = f * rayDirection.Dot(q);

        if (v < 0.0 || u + v > 1.0)
        {
            return false;
        }

        // At this stage we can compute t to find out where the intersection point is on the line.
        float t = f * edge2.Dot(q);
        if (t > Mathf.Epsilon) // ray intersection
        {
            intersectionPoint = rayOrigin + rayDirection * t;
            distance = t;
            return true;
        }
        else // This means that there is a line intersection but not a ray intersection.
        {
            return false;
        }
    }

    public class Shell
    {
        public ShellType type;
        public float velocity;
        public float caliber;
        public float mass;
        public float tntFiller = 0;

        public Shell(ShellType _type, float _velocity, int _caliber, float _mass)
        {
            type = _type;
            velocity = _velocity;
            caliber = _caliber / 1000f; //in m
            mass = _mass; //in kg
        }

        public virtual float CalculatePenetration(float impactAngle)
        {
            float kfbr = 1900;
            float tnt = (tntFiller / mass) * 100;
            float kf_apcbc = 0.9f;
            float knap;
            if (tnt < 0.65f)
                knap = 1;
            else if (tnt < 1.6f)
                knap = 0.93f;
            else if (tnt < 2f)
                knap = 0.9f;
            else if (tnt < 3f)
                knap = 0.85f;
            else
                knap = 0.75f;

            float penetration = ((((Mathf.Pow(velocity, 1.43f) * Mathf.Cos(impactAngle)) * Mathf.Pow(mass, 0.71f))
                / (Mathf.Pow(kfbr, 1.43f) * Mathf.Pow(caliber * 10, 1.07f))) * 100f * knap * kf_apcbc);
            if (type == ShellType.Spalling)
                penetration *= 0.1f;
            return Mathf.Round(penetration * 100) / 100;
        }

        public virtual float CalculateBallisticLimit(float impactAngle, float plateThickness)
        {
            //*NOTE*: There is a real ballistic limit equation, this is just a reversed demarre penetration formula where the penetration is plate thickness
            //https://en.wikipedia.org/wiki/Ballistic_limit
            float kfbr = 1900;
            float tnt = (tntFiller / mass) * 100;
            float kf_apcbc = 0.9f;
            float knap;
            if (tnt < 0.65f)
                knap = 1;
            else if (tnt < 1.6f)
                knap = 0.93f;
            else if (tnt < 2f)
                knap = 0.9f;
            else if (tnt < 3f)
                knap = 0.85f;
            else
                knap = 0.75f;

            float velocity = Mathf.Pow((plateThickness * Mathf.Pow(kfbr, 1.43f) * Mathf.Pow(caliber * 10, 1.07f))
            / (100f * knap * kf_apcbc * Mathf.Cos(impactAngle) * Mathf.Pow(mass, 0.71f)),
            1f / 1.43f);
            return velocity;
        }

        public float CalculateResidualVelocity(float impactAngle, float plateThickness)
        {
            float ballisticLimit = CalculateBallisticLimit(impactAngle, plateThickness);
            float residualVelocity = Mathf.Sqrt(Mathf.Pow(velocity, 2) - Mathf.Pow(ballisticLimit, 2));
            return residualVelocity;
        }

        public float GetRicochetChance(float plateThickness, float impactAngle)
        {
            float chance = 0;

            if (caliber < plateThickness * 7)
            {
                impactAngle = Mathf.RadToDeg(impactAngle);
                chance = Mathf.Clamp((impactAngle - 50) / 25, 0, 1);
            }

            return chance;
        }
    }

    public class APHE : Shell
    {
        public float fuseDelay; //delay in metres
        public int fuseSensitivity; //sensitivity in mm
        public bool fuseTriggered = false;

        public APHE(ShellType _type, float _velocity, int _caliber, float _mass, float _tntFiller, float _fuseDelay, int _fuseSensitivity) 
            : base(_type, _velocity, _caliber, _mass)
        {
            tntFiller = _tntFiller / 1000f;
            fuseDelay = _fuseDelay;
            fuseSensitivity = _fuseSensitivity;
        }
    }

    public class APCR: Shell
    {
        public float coreMass;

        public APCR(ShellType _type, float _velocity, int _caliber, float _mass, float _coreMass)
            : base(_type, _velocity, _caliber, _mass)
        {
            coreMass = _coreMass;
        }

        public override float CalculatePenetration(float impactAngle)
        {
            float pallet_mass = mass - coreMass;
            float kfbr = 3000;
            float partPalletMass = (coreMass / mass) * 100;
            float kf_pallet_mass = (partPalletMass > 36.0f) ? 0.5f : 0.4f;
            float calculated_mass = coreMass + (kf_pallet_mass * pallet_mass);

            return Mathf.Round(((Mathf.Pow(velocity, 1.43f) * Mathf.Cos(impactAngle) * Mathf.Pow(calculated_mass, 0.71f)) 
                / (Mathf.Pow(kfbr, 1.43f) * Mathf.Pow(caliber / 10f, 1.07f))) * 100) / 100f;
        }

        public override float CalculateBallisticLimit(float impactAngle, float plateThickness)
        {
            //*TODO*
            return base.CalculateBallisticLimit(impactAngle, plateThickness);
        }
    }

    public class HitHistory(DamageComponent? _hitComponent, Vector3 _hitPoint)
    {
        public DamageComponent? HitComponent = _hitComponent;
        public Vector3 hitPoint = _hitPoint;
        public int? originalHealth;
        public int? newHealth;
        public HitHistory[][] Spalling = new HitHistory[0][];
    }

    public class IntersectResult(DamageComponent _component, Vector3 _hitPoint, float _distance, float _angle, Vector3 _collisionNormal)
    {
        public DamageComponent component = _component;
        public Vector3 hitPoint = _hitPoint;
        public float distance = _distance;
        public float angle = _angle;
        public Vector3 collisionNormal = _collisionNormal;
    }
}
