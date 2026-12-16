using UnityEngine;

public class CubeSorter : MonoBehaviour
{
    public GameObject[] cubes;
    public float spacing = 2.5f;

    void Start()
    {
        if (cubes == null || cubes.Length == 0) return;

        for (int i = 0; i < cubes.Length - 1; i++)
        {
            for (int j = 0; j < cubes.Length - i - 1; j++)
            {
                if (cubes[j].transform.localScale.x < cubes[j + 1].transform.localScale.x)
                {
                    GameObject temp = cubes[j];
                    cubes[j] = cubes[j + 1];
                    cubes[j + 1] = temp;
                }
            }
        }

        Vector3 startPos = transform.position;
        for (int i = 0; i < cubes.Length; i++)
        {
            cubes[i].transform.position = startPos + new Vector3(i * spacing, 0, 0);
        }
    }
}