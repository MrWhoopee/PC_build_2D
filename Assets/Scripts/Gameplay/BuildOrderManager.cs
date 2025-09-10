using UnityEngine;

public class BuildOrderManager : MonoBehaviour
{
    public static BuildOrderManager Instance;

    [Header("Слоти")]
    public SnapSocket2D motherboardSlot;
    public SnapSocket2D cpuSlot;
    public SnapSocket2D ramSlot1;
    public SnapSocket2D ramSlot2;
    public SnapSocket2D gpuSlot;
    public SnapSocket2D ssdSlot;
    public SnapSocket2D psuSlot;
    public SnapSocket2D coolerSlot;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public bool CanPlace(string partType)
    {
        switch (partType)
        {
            case "Motherboard":
                return motherboardSlot.currentPart == null;
            case "CPU":
                return motherboardSlot.currentPart != null && cpuSlot.currentPart == null;
            case "RAM":
                return motherboardSlot.currentPart != null && (ramSlot1.currentPart == null || ramSlot2.currentPart == null);
            case "GPU":
                return motherboardSlot.currentPart != null && ramSlot1.currentPart != null;
            case "SSD":
                return motherboardSlot.currentPart != null;
            case "PSU":
                return motherboardSlot.currentPart != null;
            case "Cooler":
                return motherboardSlot.currentPart != null && cpuSlot.currentPart != null;
            default:
                return false;
        }
    }
}
