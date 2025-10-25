using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    private List<Transform> attackTransform = new();
    private List<GameObject> flashGameObjects = new();
    private PlayerInput inputs;

    private float flashingTime = 0.1f;

    [SerializeField] private GameObject stage;
    [SerializeField] private int attackStage = 1;
    [SerializeField] private int maxStage = 3;
    [SerializeField] private GameObject bullet;
    [SerializeField] private GameObject bulletContainer;
    [SerializeField] private float attackRechage = 0.5f;

    private void Awake()
    {
        inputs = new PlayerInput();
        LoadAttageStage();
    }

    private void OnEnable()
    {
        inputs.Enable();
    }

    private void OnDisable()
    {
        inputs.Disable();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(AttackCouroutine());
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void Attack()
    {
        foreach(Transform t in attackTransform)
        {
            GameObject bulletSpawn = PoolingObject.Instance.GetGameObjectToSpawn(bullet);
            bulletSpawn.transform.position = t.position;
            bulletSpawn.transform.parent = bulletContainer.transform;
        }
    }

    private void StartFlashing()
    {
        foreach (GameObject t in flashGameObjects)
        {
            t.SetActive(true);
        }
    }

    private void StopFlashing()
    {
        foreach (GameObject t in flashGameObjects)
        {
            t.SetActive(false);
        }
    }

    private IEnumerator AttackCouroutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(attackRechage);
            Attack();
            StartFlashing();
            yield return new WaitForSeconds(flashingTime);
            StopFlashing();
        }
    }

    public void NextAttackStage()
    {
        attackStage++;

        if (attackStage >= maxStage)
        {
            attackStage = maxStage;
        }

        LoadAttageStage();

        Debug.Log(attackStage);
    }

    private void LoadAttageStage()
    {
        attackTransform.Clear();
        flashGameObjects.Clear();
        stage = transform.Find("AttackStage").Find("Stage" + attackStage).gameObject;
        foreach (Transform t in stage.transform)
        {
            if (t.gameObject.activeSelf)
            {
                attackTransform.Add(t);
            } else
            {
                flashGameObjects.Add(t.gameObject);
            }
        }
    }
}
