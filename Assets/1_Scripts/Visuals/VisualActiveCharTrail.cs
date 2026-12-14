using UnityEngine;

public class VisualActiveCharTrail : MonoBehaviour
{
    [SerializeField] Player player;
    [SerializeField] GameObject trail;
    [SerializeField] float maxTrailTime = 1.0f;

    private float trailTime = 0.0f;

    private void Start()
    {
        player = GetComponentInParent<Player>();
    }

    private void Update()
    {
        if (trail.activeInHierarchy && !player.inCombat)
        {
            trailTime += Time.deltaTime;
            if (trailTime > maxTrailTime)
            {
                trail.SetActive(false);
                trailTime = 0.0f;
            }
        }

        this.transform.position = player.GetActiveCharacter().transform.position;
    }

    public void InternalSwitchChar()
    {
        trail.SetActive(true);
        trailTime = 0.0f;
    }
}
