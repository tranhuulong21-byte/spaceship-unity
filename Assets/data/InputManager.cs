using System;
using UnityEngine;

public class InputManager : MonoBehaviour
{
    private static InputManager instance;
    public static InputManager Instance { get => instance; }

    [SerializeField] private Vector3 mouseWorldPosition;
    public Vector3 MouseWorldPosition { get => mouseWorldPosition;}

    [SerializeField] protected float onFiring;
    public float OnFiring { get => onFiring; }

    private void Awake()
    {
        if (InputManager.instance != null ) Debug.LogError("only 1 InputManager alow to exist");
        InputManager.instance = this;
    }

    void Update()
    {
        this.GetmouseDown();
    }
    void FixedUpdate()
    {
        this.Getmousepos();
    }

    protected virtual void GetmouseDown()
    {
        this.onFiring = Input.GetAxis("Fire1");
    }
    protected virtual void Getmousepos()
    {
        this.mouseWorldPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

    }
}
