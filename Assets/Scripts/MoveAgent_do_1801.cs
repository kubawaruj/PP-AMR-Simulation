using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
using System.Linq;
using Unity.Mathematics;
using Unity.VisualScripting;
using Unity.MLAgents.Policies;
//mlagents-learn train_config.yaml --run-id=test1 --force
//mlagents-learn train_config_1212_2.yaml --run-id=vision8 --resume
//mlagents-learn train_config_1212_2.yaml --run-id=vision8 --env=build/AMR_sim.exe --resume
//mlagents-learn train_config_1212_2.yaml --run-id=vision8 --env="build/BezGrafiki_3012_1/AMR_sim.exe" --resume
//mlagents-learn train_config_1701.yaml --run-id=vision9.4 --resume
//tensorboard --logdir results/vision9.4
public class MoveAgent_1801 : Agent
{

    public const float nodeReachedReward = 2.0f;
    
    public VehiclePathfinder pathfinder;
    public VehicleController controller;
    public GraphManager graphManager;
    
    private NodeBase targetNode;
    private NodeBase currentNode;
    [SerializeField]
    private int lastNodeIdx = 0;

    private float currentMoveInput = 0f;
    private float currentTurnInput = 0f;
    private float previousMoveInput = 0f;
    private float previousTurnInput = 0f;

    private const float chaoticInputThreshhold = 0.4f;
    private float previousTurnSign = 0f;


    private float lastDistanceToEnd = 10f;
    private float lastProgress = 0f;

    private float time = 0f;
    private const float timeProgressLimit = 25f;
    private const float timeRespawnLimit = 50f;

    private float backwardsTimer = 0f;
    private const float backwardsLimit = 5f;

    
    public bool isReady = false;

    private int changePathCounter = 0;
    private bool episodeEnding = false;
    private float corridorHalfWidth = 4f;

    #region Event Subscriptions
    public override void Initialize()
    {
        pathfinder.OnNodeReachedEvent += HandleNodeReached;
        pathfinder.OnPathCompletedEvent += HandlePathCompleted;
        pathfinder.OnPathReady += HandlePathReady;
    }

    public void HandleNodeReached(int travelledNodes)
    {
        AddReward(travelledNodes * nodeReachedReward);
        lastNodeIdx = pathfinder.currentNodeIdx;
        time = 0f;
    }
    public void HandlePathCompleted()
    {
        AddReward(pathfinder.currentPath.Length * nodeReachedReward * 3);
        Debug.Log($"Path completed - episode ended");
        episodeEnding = true;
        EndEpisode();
    }

    public void HandlePathReady()
    {
        isReady = true;
    }
    #endregion

    #region Collisions
    private void OnCollisionEnter(Collision collision)
    {
        HittableObject ho;
        if (collision.gameObject.TryGetComponent<HittableObject>(out ho))
        {
            HitData hd = ho.Hit();
            AddReward(-3f); //hd._points
            Debug.Log($"Collision with {ho.name} - episode ended");
            episodeEnding = true;
            EndEpisode();
        }
    }
    #endregion

    public override void CollectObservations(VectorSensor sensor)
    {
        //if (episodeEnding) return;
        if (!isReady ||
            currentNode == null ||
            targetNode == null ||
            pathfinder.currentPath == null ||
            pathfinder.currentPath.Length < 2 ||
            pathfinder.currentNodeIdx >= pathfinder.currentPath.Length - 1)
        {
            AddDummyObservations(sensor);
            return;
        }
        currentNode = pathfinder.currentNode;
        targetNode = pathfinder.targetNode;

        var A = pathfinder.currentPath[pathfinder.currentNodeIdx].transform.position;
        var B = pathfinder.currentPath[pathfinder.currentNodeIdx + 1].transform.position;
        var P = transform.position;

        Vector3 AB = B - A;
        Vector3 AP = P - A; 

        float distanceToCurrentNode =
            Vector3.Distance(transform.position, currentNode.transform.position)
            / pathfinder.CalculateMaxPathDistance();
        float distanceToTargetNode =
            Vector3.Distance(transform.position, targetNode.transform.position)
            / pathfinder.CalculateMaxPathDistance();

        Vector3 directionToCurrentNode = transform.InverseTransformDirection(
            currentNode.transform.position - transform.position).normalized;
        //Vector3 directionToTargetNode = transform.InverseTransformDirection(
        //    targetNode.transform.position - transform.position).normalized;
        
        //
        //Vector3 globalDirToTarget = (targetNode.transform.position - transform.position).normalized;
        
        Vector3 pathDir = transform.InverseTransformDirection(B - A).normalized;
        float distFromPath = Vector3.Cross(AB.normalized, AP).magnitude;
        sensor.AddObservation(distFromPath / corridorHalfWidth);

        sensor.AddObservation(directionToCurrentNode.x);
        sensor.AddObservation(directionToCurrentNode.z);


        sensor.AddObservation(controller.currentSpeed / controller.maxSpeed);

        //
        sensor.AddObservation(pathDir.x);
        sensor.AddObservation(pathDir.z);

        var distToTarget = Vector3.Distance(transform.position, targetNode.transform.position) / pathfinder.CalculateMaxPathDistance();
        sensor.AddObservation(distToTarget);
    }
    public override void OnActionReceived(ActionBuffers actions)
    {
        controller.SetAgentInputs(actions.ContinuousActions[0], actions.ContinuousActions[1]);
        currentMoveInput = actions.ContinuousActions[0];
        currentTurnInput = actions.ContinuousActions[1];
    }

    public override void OnEpisodeBegin()
    {
        episodeEnding = false;
        //if (!graphManager.bufferingFinished) return;
        //if (!isReady) return;
        if (!graphManager.bufferingFinished || !isReady)
        {
            //EndEpisode(); // anuluj ten epizod
            return;
        }
        ResetParameters();
        RespawnVehicle();
   
    }

    private void FixedUpdate()
    {
        if (episodeEnding) return;
        //if (!graphManager.bufferingFinished) return;
        //if (!isReady) return;
        if (!graphManager.bufferingFinished || !isReady)
        {
            //EndEpisode();
            return;
        }
        if (currentNode == null || targetNode == null)
        {
            Debug.Log("Brother is not even real");
            ResetParameters();
        }
        EvaluateProgress();
        EvaluateTime();
        EvaluateSteering();
        EvaluateControl();
    }

    private void EvaluateProgress()
    {
        if (pathfinder.currentPath == null ||
            pathfinder.currentPath.Length < 2 ||
            pathfinder.currentNodeIdx >= pathfinder.currentPath.Length - 1)
            return;

        var A = pathfinder.currentPath[pathfinder.currentNodeIdx].transform.position;
        var B = pathfinder.currentPath[pathfinder.currentNodeIdx + 1].transform.position;
        var P = transform.position;

        Vector3 AB = B - A;
        Vector3 AP = P - A;

        float segmentLength = AB.magnitude;
        if (segmentLength < 0.01f) return;

        float t = Mathf.Clamp01(Vector3.Dot(AP, AB.normalized) / segmentLength);

        float progress = pathfinder.currentNodeIdx + t;
        float delta = progress - lastProgress;
        if (delta > 0)
        {
            AddReward(delta * 0.04f); // 0.03f
            //time = 0f;
        }
        else if (delta < -0.01f)
        {
            AddReward(delta * 0.001f);
        }
        lastProgress = progress;

        float distanceFromPath = Vector3.Cross(AB.normalized, AP).magnitude;
        float normDist = distanceFromPath / corridorHalfWidth;
        AddReward(-normDist * 0.002f);
        AddReward((1f - Mathf.Clamp01(normDist)) * 0.005f);

        ////distance
        //var dist = Vector3.Distance(targetNode.transform.position, P);
        //float delta_dist = lastDistanceToEnd - dist;
        //lastDistanceToEnd = dist;
        //AddReward(delta_dist * 0.05f); //0.05f

    }

    private void EvaluateTime()
    {
        time += Time.fixedDeltaTime;
        if (time >= timeRespawnLimit)
        {
            if (lastNodeIdx == pathfinder.currentNodeIdx)
            {
                AddReward(-2f);
                Debug.Log($"No progress made - episode ended");
                episodeEnding = true;
                EndEpisode();
            }
        }
        //time < timeRespawnLimit
        if (time >= timeProgressLimit)
        {
            if (lastNodeIdx == pathfinder.currentNodeIdx)
            {
                AddReward(-0.1f);
                time = 0f;
            }
            else
            {
                time = 0f;
                lastNodeIdx = pathfinder.currentNodeIdx;
            }
        }
        
    }
    private void EvaluateSteering()
    {
        //penalty for wiggling - not necessary
        //if (Mathf.Abs(previousMoveInput - currentMoveInput) >= chaoticInputThreshhold)
        //{
        //    AddReward(-0.002f);
        //}
        //else
        //{
        //    AddReward(0.0005f);
        //}
        if((currentTurnInput > 0 && previousTurnInput < 0) || (currentTurnInput < 0 && previousTurnInput > 0))
        {
            AddReward(-0.002f);
        }
        previousMoveInput = currentMoveInput;
        previousTurnInput = currentTurnInput;
    }

    private void EvaluateControl()
    {
        Vector3 velocity = controller.GetComponent<Rigidbody>().linearVelocity;
        if (velocity.sqrMagnitude > 0.01f && Vector3.Dot(controller.transform.forward, velocity.normalized) < -0.5f)
            {
            backwardsTimer += Time.fixedDeltaTime;
            Debug.Log("DRIVING BACKASSWARDS");
            AddReward(-0.0005f);
            if(backwardsTimer >= backwardsLimit)
            {
                AddReward(-0.5f);
                Debug.Log("Driving in the opposite direction for too long - ending episode");
                episodeEnding = true;
                EndEpisode();
            }
        }
        else
        {
            backwardsTimer = 0f;
            //AddReward(0.001f);
        }
    }

    private void ResetParameters()
    {
        changePathCounter++;
        if (changePathCounter < 5)
        {
            pathfinder.ResetPath();
        }
        else
        {
            changePathCounter = 0;
            pathfinder.SetRandomPath();
        }
        lastNodeIdx = pathfinder.currentNodeIdx;
        targetNode = pathfinder.targetNode;
        currentNode = pathfinder.currentNode;
        lastProgress = pathfinder.currentNodeIdx;
        lastDistanceToEnd = Vector3.Distance(transform.position, targetNode.transform.position);
        time = 0f;
        backwardsTimer = 0f;
    }

    private void RespawnVehicle()
    {
        controller.transform.position = pathfinder.currentNode.transform.position;
        Vector3 spawnDirection = pathfinder.currentPath[1].transform.position
            - pathfinder.currentPath[0].transform.position;
        spawnDirection.y = 0;
        controller.transform.rotation = Quaternion.LookRotation(spawnDirection);
        if (controller.TryGetComponent<Rigidbody>(out var rb))
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        
        if (controller.GetComponent<Collider>().bounds.Intersects(
        pathfinder.currentNode.GetComponent<Collider>().bounds))
        {
            pathfinder.ForceNodeReached();
        }
    }
    private void AddDummyObservations(VectorSensor sensor)
    {
        for (int i = 0; i < 7; i++)
        {
            sensor.AddObservation(0f);
        }
    }
}