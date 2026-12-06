using UnityEngine;

public class OrbDropper : MonoBehaviour
{
    [Header("Prefabs de orbes")]
    public GameObject ammoOrbPrefab;
    public GameObject healthOrbPrefab;

    [Header("Probabilidades")]
    [Tooltip("Probabilidad de soltar un orbe al morir (0.75 = 75%)")]
    [Range(0f, 1f)] public float dropChance = 0.75f;

    [Tooltip("Probabilidad de que sea de munición (el resto es de vida)")]
    [Range(0f, 1f)] public float ammoChance = 0.5f;

    [Header("Límites")]
    [Tooltip("Máximo de orbes en el mapa al mismo tiempo")]
    public int maxOrbs = 12;

    [Tooltip("Altura sobre el enemigo donde aparece el orbe")]
    public float spawnHeight = 0.8f;

    // Se llama desde el evento On Death del Health
    public void Drop()
    {
        // Límite de orbes para cuidar el rendimiento
        if (Orb.ActiveCount >= maxOrbs) return;

        // ¿Suelta algo?
        if (Random.value > dropChance) return;

        // ¿Munición o vida?
        GameObject prefab = Random.value < ammoChance ? ammoOrbPrefab : healthOrbPrefab;
        if (prefab == null) return;

        Vector3 position = transform.position + Vector3.up * spawnHeight;
        Instantiate(prefab, position, Quaternion.identity);
    }
}