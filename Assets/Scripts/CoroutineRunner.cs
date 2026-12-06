using ImageCampus.ToolBox.Services;
using System.Collections;
using UnityEngine;

public class CoroutineRunner : MonoBehaviour, IService
{
    public bool IsPersistance => false;

    public Coroutine Run(IEnumerator routine)
    {
        return StartCoroutine(routine);
    }

    public void Stop(Coroutine routine)
    {
        if (routine == null)
            return;

        StopCoroutine(routine);
    }
}
