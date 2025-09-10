using UnityEngine;

public class PartMenu : MonoBehaviour
{
    public GameObject motherboardPrefab;
    public GameObject cpuPrefab;
    public GameObject ramPrefab;
    public GameObject gpuPrefab;
    public GameObject ssdPrefab;
    public GameObject psuPrefab;
    public GameObject coolerPrefab;

    public Transform spawnPoint; // місце спавну копій деталей

    public void SpawnMotherboard()
    {
        SpawnPart(motherboardPrefab, "Motherboard");
    }

    public void SpawnCPU()
    {
        SpawnPart(cpuPrefab, "CPU");
    }

    public void SpawnRAM()
    {
        SpawnPart(ramPrefab, "RAM");
    }

    public void SpawnGPU()
    {
        SpawnPart(gpuPrefab, "GPU");
    }

    public void SpawnSSD()
    {
        SpawnPart(ssdPrefab, "SSD");
    }

    public void SpawnPSU()
    {
        SpawnPart(psuPrefab, "PSU");
    }

    public void SpawnCooler()
    {
        SpawnPart(coolerPrefab, "Cooler");
    }

    private void SpawnPart(GameObject prefab, string tagName)
    {
        GameObject part = Instantiate(prefab, spawnPoint.position, Quaternion.identity);
        part.name = tagName;
        part.tag = tagName;
    }
}
