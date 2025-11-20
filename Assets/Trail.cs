using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Trail : MonoBehaviour
{
    [SerializeField] private new TrailRenderer renderer;
    [SerializeField] private int time = 5;
    private IEnumerator _coroutine;
    private delegate void Callback();
    private void OnValidate()
    {
        renderer = GetComponent<TrailRenderer>();
    }

    private void Awake()
    {
        _coroutine = StartTimer(time,StopTrail);
        StartCoroutine(_coroutine);
    }

    private void Update()
    {
        transform.Translate(Vector3.forward,Space.World);
    }

    IEnumerator StartTimer(int timer,Callback callback)
    {
        while (timer>0)
        {
            yield return new WaitForSecondsRealtime(1);
            timer -= 1;
        }
        _coroutine = null;
        callback?.Invoke();
    }

    void StopTrail()
    {
        Destroy(gameObject);
    }
}
