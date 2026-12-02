using UnityEngine;

public class GameManager : MonoBehaviour
{
    private const int HazardCount = 8;

    [SerializeField] private AsteroidBehavior hazardPrefab;
    [SerializeField] private PlayerBehavior player;
    [SerializeField] private Camera gameCamera;
    private AsteroidBehavior[] hazards;

    private void Start()
    {
        GenerateHazards();
    }

    private void GenerateHazards()
    {
        hazards = new AsteroidBehavior[HazardCount];
        float depth = gameCamera.WorldToViewportPoint(player.transform.position).z;

        for (int index = 0; index < hazards.Length; index++)
        {
            // Give each hazard its own lane, with a random height inside it.
            float laneBottom = 0.24f + index * 0.09f;
            float y = Random.Range(laneBottom, laneBottom + 0.05f);
            bool startsOnLeft = Random.value < 0.5f;
            AsteroidBehavior.MovementMode mode = (AsteroidBehavior.MovementMode)((index + 1) % 3);
            bool isChaser = mode == AsteroidBehavior.MovementMode.Chase;
            // The original scene had one fast patroller and two fast chasers.
            bool fastPatrol = index == 1;
            float speed = isChaser ? (fastPatrol ? 5f : 3f) : Random.Range(3f, 6f);

            float startX = Random.Range(0.05f, 0.35f);
            // Viewport x = 1 is the edge. Looping hazards go past it before resetting.
            float endX = mode == AsteroidBehavior.MovementMode.Loop ? 1.05f : Random.Range(0.65f, 0.95f);

            if (!startsOnLeft)
            {
                startX = 1f - startX;
                endX = 1f - endX;
            }

            Vector3 start = gameCamera.ViewportToWorldPoint(new Vector3(startX, y, depth));
            Vector3 end = gameCamera.ViewportToWorldPoint(new Vector3(endX, y, depth));

            AsteroidBehavior hazard = Instantiate(hazardPrefab, start, Quaternion.identity, transform);
            hazard.name = $"Hazard {index + 1} ({mode})";
            hazard.Initialize(end, speed, mode);
            if (isChaser)
            {
                hazard.SetChaseTarget(player.transform, gameCamera, fastPatrol ? 3f : 5f);
            }

            hazards[index] = hazard;
        }
    }
}
