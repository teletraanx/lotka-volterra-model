using UnityEngine;
using TMPro;
using System.Collections.Generic;
using System;

public class lvcontroller : MonoBehaviour
{
    public List<GameObject> chickens = new();
    public List<GameObject> wolves = new();
    public GameObject chickenPrefab;
    public GameObject chickensParent;
    public GameObject wolfPrefab;
    public GameObject wolvesParent;

    public float chickenGrowRate = 0.25f;
    public float modelTimePerSecond = 0.7f;
    public float beta = 0.02f; //predation coefficient
    public float delta = 0.004f; //predator growth per prey-predator
    public float gamma = 0.30f; //predator natural death rate

    private float birthCredit = 0f;
    private float killCredit = 0f;
    private float predBirthCredit = 0f;
    private float predDeathCredit = 0f;

    public TMP_Text chickenCountText;
    public TMP_Text wolfCountText;
    public TMP_Text chickenGrowthText;
    public TMP_Text wolfGrowthText;
    public TMP_Text chickenDeathText;
    public TMP_Text wolfDeathText;
    public TMP_Text chickenChangeRateText;
    public TMP_Text wolfChangeRateText;

    [Header("Derived (read-only)")]
    public float birthsRate, killsRate, predBirthsRate, predDeathsRate; // model units / model time
    public float dxdt, dydt;
    public float preyThreshold_yStar, predThreshold_xStar;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        int x = chickens.Count;
        int y = wolves.Count;

        chickenCountText.text = "Chickens = " + x;
        wolfCountText.text = "Wolves = " + y;

        float dt = Time.deltaTime * modelTimePerSecond;

        birthCredit += chickenGrowRate * x * dt; //expected births this frame
        killCredit += beta * x * y * dt; //expected chicken deaths this frame
        predBirthCredit += delta * x * y * dt;
        predDeathCredit += gamma * y * dt;

        //act on whole events, keeping remainders
        while (birthCredit >= 1f)
        {
            SpawnChicken();
            birthCredit -= 1f;
        }

        while (killCredit >= 1f && chickens.Count > 0f) //using live count here just in case, avoiding -1 index
        {
            DespawnChicken();
            killCredit -= 1f;
        }

        while (predBirthCredit >= 1f)
        {
            SpawnWolf();
            predBirthCredit -= 1f;
        }

        while (predDeathCredit >= 1f && wolves.Count > 0) //using live count here just in case, avoiding -1 index
        {
            DespawnWolf();
            predDeathCredit -= 1f;
        }

        if (chickenCountText) chickenCountText.text = "Chickens = " + chickens.Count;
        if (wolfCountText) wolfCountText.text = "Wolves = " + wolves.Count;

        if (wolves.Count < 1)
        {
            SpawnWolf();
        }

    }

    public void DespawnWolf()
    {
        int last = wolves.Count - 1;
        var wolf = wolves[last];
        wolves.RemoveAt(last);
        Destroy(wolf);
        //Debug.Log("wolf eaten");
    }

    public GameObject SpawnWolf()
    {
        // Spawn near origin
        Vector3 p = new Vector3(UnityEngine.Random.Range(-5f, 5f), 0f, UnityEngine.Random.Range(-5f, 5f));
        var wolf = Instantiate(wolfPrefab, p, Quaternion.identity, wolvesParent.transform);
        wolves.Add(wolf);
        return wolf;
    }

    public void DespawnChicken()
    {
        int last = chickens.Count - 1;
        var chicken = chickens[last];
        chickens.RemoveAt(last);
        Destroy( chicken );
        //Debug.Log("chicken eaten");
    }

    public GameObject SpawnChicken()
    {
        // Spawn near origin
        Vector3 p = new Vector3(UnityEngine.Random.Range(-5f, 5f), 0f, UnityEngine.Random.Range(-5f, 5f));
        var chicken = Instantiate(chickenPrefab, p, Quaternion.identity, chickensParent.transform);
        chickens.Add(chicken);
        return chicken;
    }

    void LateUpdate()
    {
        int x = chickens.Count;
        int y = wolves.Count;

        birthsRate = chickenGrowRate * x;   // α x
        killsRate = beta * x * y;          // β x y
        predBirthsRate = delta * x * y;         // δ x y
        predDeathsRate = gamma * y;             // γ y

        dxdt = birthsRate - killsRate;
        dydt = predBirthsRate - predDeathsRate;

        preyThreshold_yStar = chickenGrowRate / beta; // α/β
        predThreshold_xStar = gamma / delta;          // γ/δ

        chickenGrowthText.text = $"Chicken Growth Rate = {birthsRate:F2}";
        wolfGrowthText.text = $"Wolf Growth Rate = {predBirthsRate:F2}";
        chickenDeathText.text = $"Chicken Death Rate = {killsRate:F2}";
        wolfDeathText.text = $"Wolf Death Rate = {predDeathsRate:F2}";
        chickenChangeRateText.text = $"Chicken Rate of Change = {dxdt:F2}";
        wolfChangeRateText.text = $"Wolf Rate of Change = {dydt:F2}";
    }
}
