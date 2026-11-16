using UnityEngine;
using UnityEngine.UI;

public class RadialSelectionScript : MonoBehaviour
{

    [Range(2, 10)]
    public int numberOfRadialParts;
    public GameObject radialPartPrefab;
    public Transform radialPartCanvas;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnRadialPart();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void SpawnRadialPart()
    {
        for (int i = 0; i < numberOfRadialParts; i++)
        {
            float angle = i * 360 / numberOfRadialParts;
            Vector3 radialPartEulerAngle = new Vector3(0, 0, angle);

            GameObject spawnedRadialPart = Instantiate(radialPartPrefab, radialPartCanvas);
            spawnedRadialPart.transform.position = radialPartCanvas.position;
            spawnedRadialPart.transform.localEulerAngles = radialPartEulerAngle;

            spawnedRadialPart.GetComponent<Image>().fillAmount = 1 / (float)numberOfRadialParts;
        }
    }
}
