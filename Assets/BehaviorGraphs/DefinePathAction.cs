using System;
using Unity.Behavior;
using Unity.Mathematics;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.Splines;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "definePath", story: "find where to move to next", category: "Action",
    id: "b52e01c3461cde4a1b723f9e4e26092d")]
public partial class DefinePathAction : Action
{
    [SerializeReference] [Tooltip("the AI car")]
    public BlackboardVariable<GameObject> self;

    [SerializeReference] public BlackboardVariable<SplineContainer> splineContainer;
    [SerializeReference] public BlackboardVariable<int> index;
    [SerializeReference] public BlackboardVariable<Vector3> targetPoint;
    [SerializeReference] public BlackboardVariable<float> sight;
    private float _splineLength;
    private float tSight;

    protected override Status OnStart()
    {
        _splineLength = splineContainer.Value.CalculateLength(index.Value);
        tSight = sight.Value / _splineLength;
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        Vector3 position = self.Value.transform.position;
        position = splineContainer.Value.transform.InverseTransformPoint(position);
        SplineUtility.GetNearestPoint(splineContainer.Value.Splines[index.Value], position, out _, out float t);
        float nextT = Mathf.Repeat(t + tSight, 1f);
        splineContainer.Value.Evaluate(index, nextT, out float3 location, out _, out _);
        targetPoint.Value = splineContainer.Value.transform.TransformPoint(location);
        
        return Status.Running;
    }
}