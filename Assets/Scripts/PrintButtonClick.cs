using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class PrintButtonClick : MonoBehaviour
{
   [SerializeField] private InputActionProperty actionProperty;
    private void OnEnable()
    {
        PrintButtonClickStatic.onPrintButtonClick += PrintButtonName;
    }

    private void OnDisable()
    {
        PrintButtonClickStatic.onPrintButtonClick -= PrintButtonName;
    }

    private void PrintButtonName(string obj)
    {
        Debug.LogFormat("Button name: {0}", obj);
    }
}
