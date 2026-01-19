using UnityEngine;
using System.Collections; // Нужно для корутин (таймеров)

public class Spawner : MonoBehaviour
{
    public GameObject[] itemPrefabs; // Сюда перетащим наши префабы (Красный и Зеленый)
    public Transform spawnPoint;     // Откуда спавнить
    public float spawnInterval = 3f; // Раз в сколько секунд создавать

    private void Start()
    {
        // Запускаем бесконечный цикл спавна
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        while (true) // Бесконечно
        {
            SpawnRandomItem();
            yield return new WaitForSeconds(spawnInterval); // Ждем 3 секунды
        }
    }

    void SpawnRandomItem()
    {
        // Выбираем случайный номер (0 или 1)
        int randomIndex = Random.Range(0, itemPrefabs.Length);

        // Создаем предмет
        Instantiate(itemPrefabs[randomIndex], spawnPoint.position, Quaternion.identity);
    }
}

