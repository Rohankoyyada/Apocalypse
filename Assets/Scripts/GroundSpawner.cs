using UnityEngine;

public class GroundScroller : MonoBehaviour
{
    public GameObject[] groundTiles; // Assign your two ground tiles in Inspector
    public float scrollSpeed = 5f;    // Adjust as needed
    private float tileWidth;

    void Start()
    {
        // Assumes both tiles have same width
        tileWidth = groundTiles[0].GetComponent<SpriteRenderer>().bounds.size.y; // For vertical scroll, use .y
    }

    void Update()
    {
        for (int i = 0; i < groundTiles.Length; i++)
        {
            // Move tile downward
            groundTiles[i].transform.position += Vector3.down * scrollSpeed * Time.deltaTime;

            // If the tile has entirely moved off the bottom (assuming downward movement)
            if (groundTiles[i].transform.position.y <= -tileWidth)
            {
                int otherTile = (i == 0) ? 1 : 0;
                // Place this one above the other
                groundTiles[i].transform.position = new Vector3(
                    groundTiles[i].transform.position.x,
                    groundTiles[otherTile].transform.position.y + tileWidth,
                    groundTiles[i].transform.position.z
                );
            }
        }
    }

}
