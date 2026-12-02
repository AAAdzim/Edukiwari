using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlinkableObject : MonoBehaviour
{
    [Header("Blink ID")]
    public int blinkId = 0;

    private Renderer _rend;
    private Material[] _originalMats;
    private Coroutine _blinkCo;

    void Start()
    {
        _rend = GetComponent<Renderer>();
        if (_rend != null)
            _originalMats = _rend.sharedMaterials;

        if (SimulationGuideSystem.Instance != null)
        {
            SimulationGuideSystem.Instance.blinkables.Add(this);
        }
        else
        {
            Debug.LogWarning("SimulationGuideSystem.Instance masih null di Start()");
        }
    }


    void OnDisable()
    {
        LightenDown();
        if (SimulationGuideSystem.Instance != null)
            SimulationGuideSystem.Instance.blinkables.Remove(this);
    }

    public void LightenUp()
    {
        if (_blinkCo != null) return;
        var mat = SimulationGuideSystem.Instance.emissionMat;
        if (mat == null) return;

        _blinkCo = StartCoroutine(BlinkRoutine(mat));
    }

    public void LightenDown()
    {
        if (_blinkCo != null)
        {
            StopCoroutine(_blinkCo);
            _blinkCo = null;
        }

        if (_rend != null && _originalMats != null)
            _rend.sharedMaterials = _originalMats;
    }

    private IEnumerator BlinkRoutine(Material emissionMat)
    {
        var manager = SimulationGuideSystem.Instance;

        if (_originalMats == null)
        _originalMats = _rend.materials;

        var count = _originalMats.Length;
        var emissionArray = new Material[count];
        for (int i = 0; i < count; i++)
        {
            emissionArray[i] = emissionMat;
        }

        while (true)
        {
            _rend.materials = emissionArray;
            yield return new WaitForSeconds(manager.onDuration);

            _rend.materials = _originalMats;
            yield return new WaitForSeconds(manager.offDuration);
        }
    }

}
