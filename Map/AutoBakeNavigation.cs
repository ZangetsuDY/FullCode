using NavMeshPlus.Components;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;
using NavMeshSurface = NavMeshPlus.Components.NavMeshSurface;

[DefaultExecutionOrder(1000)]
public class AutoBakeNavigation : MonoBehaviour
{
    public GameObject navSurface;
    void Start()
    {
        if (navSurface != null)
        {
            navSurface.GetComponent<NavMeshSurface>().BuildNavMesh();

        }
        else
        {
            Debug.LogError("NavMeshSurface не назначен");
        }
    }
}