using UnityEngine;
using UnityEngine.Events;

public class ParticlePoolHandler : MonoBehaviour
{
    public UnityEvent Completed;
    
    public void OnCompleted()
    {
        Completed.Invoke();
    }

    void OnParticleSystemStopped()
    {
        OnCompleted();
    }

    private void OnDisable()
    {
        // Ensure that the event is not invoked when the object is disabled
        Completed.RemoveAllListeners();
    }
}
