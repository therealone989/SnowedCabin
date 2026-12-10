using System;
using UnityEngine;
using UnityEngine.AI;

public class RabbitAnimation : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private Transform visual;

    [Header("Hop Settings")]
    [SerializeField] private float wanderHopHeight = 0.12f;
    [SerializeField] private float wanderHopFrequency = 2f;

    [SerializeField] private float fleeHopHeight = 0.3f;
    [SerializeField] private float fleeHopFrequency = 3.5f;
    
    [Header("Squash and Stretch")]
    [SerializeField] private float squashAmount = 0.2f;
    [SerializeField] private float stretchAmount = 0.2f;

    private Vector3 defaultScale;
    private Vector3 defaultPosition;
    private float hopTimer;

    private void Awake()
    {
        defaultPosition = visual.localPosition;
        defaultScale = visual.localScale;
    }

    private void Update()
    {
        if (agent.velocity.magnitude > 0.1f)
        {
            bool isFleeing = agent.speed > 3f;

            float hopHeight = isFleeing ? fleeHopHeight : wanderHopHeight;
            float hopFrequency = isFleeing ? fleeHopFrequency : wanderHopFrequency;
            
            hopTimer += Time.deltaTime * hopFrequency;
            
            float hop = Mathf.Abs(Mathf.Sin(hopTimer * Mathf.PI));
            float scaleY = Mathf.Lerp(1f - squashAmount, 1f + stretchAmount, hop);
            float scaleXZ = Mathf.Lerp(1f + squashAmount, 1f - stretchAmount,hop);
            visual.localPosition = defaultPosition + Vector3.up * (hop * hopHeight);
            visual.localScale = new Vector3(defaultScale.x * scaleXZ, defaultScale.y * scaleY, defaultScale.z * scaleXZ);
        }
        else
        {
            visual.localPosition = defaultPosition;
            visual.localScale = defaultScale;
            hopTimer = 0f;
        }
    }
}