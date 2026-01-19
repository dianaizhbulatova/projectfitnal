using UnityEngine;

public class ZoneChecker : MonoBehaviour
{
    public string targetTag = "RedItem";

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(targetTag))
        {
            Debug.Log("ВЕРНО!");
            // Добавляем 10 очков
            GameManager.Instance.AddScore(10);

            // Удаляем предмет, чтобы он не мешался
            Destroy(other.gameObject);
        }
        else
        {
            Debug.Log("ОШИБКА!");
            // Отнимаем 5 очков
            GameManager.Instance.AddScore(-5);

            // Тоже удаляем (или можно выкидывать обратно)
            Destroy(other.gameObject);
        }
    }
}
