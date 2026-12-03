using UnityEngine;

public class Circle : MonoBehaviour
{
    public GameManager manager;
    public float padding = 1f;

    public void MoveToRandomSpot()
    {
        Camera cam = Camera.main;
        float halfH = cam.orthographicSize - padding;
        float halfW = cam.orthographicSize * cam.aspect - padding;
        transform.position = new Vector2(
            Random.Range(-halfW, halfW),
            Random.Range(-halfH, halfH - 1f)); // Keeps clear of the HUD along the top.
    }

    void OnMouseDown()
    {
        manager.RegisterClick();
    }
}