using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class DroneAssemblyAnimation : MonoBehaviour
{
    [System.Serializable]
    public class PartInfo
    {
        public Transform part; // Объект детали
        public Vector3 originalPosition; // Исходная позиция
        public Quaternion originalRotation; // Исходный поворот
    }

    [Header("Настройки")]
    public Transform rootObject; // Корневой объект с target трансформами
    public List<PartInfo> parts = new List<PartInfo>(); // Список деталей
    public float moveSpeed = 2f; // Скорость перемещения
    public float rotationSpeed = 180f; // Скорость вращения
    public float delayBetweenParts = 0.3f; // Задержка между деталями
    public float delayBetweenAssembles = 1f; // Задержка между сборкой / разборкой

    private List<Transform> targetTransforms = new List<Transform>(); // Target трансформы
    private bool isAssembling = false; // Флаг процесса сборки
    private bool isDisassembling = false; // Флаг процесса разборки
    private AudioSource audio;
    [SerializeField] private AudioClip clickSound;
    [SerializeField] private bool playSounds = true;
    [SerializeField] private bool isAutoStart = true;

    private void Update()
    {

        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            ToggleAssembly();
        }

    }
    void Start()
    {
        audio = GetComponent<AudioSource>();
        if (clickSound == null) clickSound = Resources.Load<AudioClip>("Audio/Click");
        // Сохраняем исходные позиции и вращения
        foreach (var partInfo in parts)
        {
            if (partInfo.part != null)
            {
                partInfo.originalPosition = partInfo.part.position;
                partInfo.originalRotation = partInfo.part.rotation;
            }
        }

        // Получаем все target трансформы из дочерних объектов
        if (rootObject != null)
        {
            foreach (Transform child in rootObject)
            {
                targetTransforms.Add(child);
            }
        }

        // Проверяем соответствие количества деталей и target трансформов
        if (parts.Count != targetTransforms.Count)
        {
            Debug.LogWarning($"Количество деталей ({parts.Count}) не совпадает с количеством target трансформов ({targetTransforms.Count})!");
        }
        //if(isAutoStart) ToggleAssembly();
        
    }

    public void StartEndlessAnimation()
    {
        StartAssembly();
    }

    // Метод для начала сборки
    private void StartAssembly()
    {

        if (!isAssembling && !isDisassembling)
        {
        Debug.Log($"Start Assembly {this}");
            StartCoroutine(AssemblyProcess());
        }
        Debug.Log($"Allready Started {this}");
    }

    // Метод для начала разборки
    private void StartDisassembly()
    {
        if (!isAssembling && !isDisassembling)
        {
            StartCoroutine(DisassemblyProcess());
        }
    }

    // Метод для переключения между сборкой и разборкой
    public void ToggleAssembly()
    {

        Debug.Log($"ToggleAssembly {this}");

        if (isAssembling || isDisassembling) return;

        if (Vector3.Distance(parts[0].part.position, targetTransforms[0].position) < 0.1f)
        {
            StartDisassembly();
        }
        else
        {
            StartAssembly();
        }
    }


    // Процесс сборки
    private IEnumerator AssemblyProcess()
    {
        isAssembling = true;

        int minCount = Mathf.Min(parts.Count, targetTransforms.Count);

        for (int i = 0; i < minCount; i++)
        {
            if (parts[i].part == null || targetTransforms[i] == null) continue;

            StartCoroutine(MovePartToTarget(
                parts[i].part,
                targetTransforms[i],
                parts[i].originalRotation
            ));

            yield return new WaitForSeconds(delayBetweenParts);
        }

        // Ждем завершения всех перемещений
        bool allPartsMoved = false;
        while (!allPartsMoved)
        {
            allPartsMoved = true;
            for (int i = 0; i < minCount; i++)
            {
                if (parts[i].part == null || targetTransforms[i] == null) continue;

                float distance = Vector3.Distance(parts[i].part.position, targetTransforms[i].position);
                if (distance > 0.01f)
                {
                    allPartsMoved = false;
                    break;
                }
            }
            yield return null;
        }

        isAssembling = false;
        yield return new WaitForSeconds(delayBetweenAssembles);
        ToggleAssembly();
    }

    // Процесс разборки
    private IEnumerator DisassemblyProcess()
    {
        isDisassembling = true;

        int minCount = Mathf.Min(parts.Count, targetTransforms.Count);

        // Обратный порядок
        for (int i = minCount - 1; i >= 0; i--)
        {
            if (parts[i].part == null) continue;

            StartCoroutine(MovePartToOriginal(
                parts[i].part,
                parts[i].originalPosition,
                parts[i].originalRotation
            ));

            yield return new WaitForSeconds(delayBetweenParts);
        }

        // Ждем завершения всех перемещений
        bool allPartsReturned = false;
        while (!allPartsReturned)
        {
            allPartsReturned = true;
            for (int i = 0; i < minCount; i++)
            {
                if (parts[i].part == null) continue;

                float distance = Vector3.Distance(parts[i].part.position, parts[i].originalPosition);
                if (distance > 0.01f)
                {
                    allPartsReturned = false;
                    break;
                }
            }
            yield return null;
        }

        isDisassembling = false;
        yield return new WaitForSeconds(delayBetweenAssembles/2);
        ToggleAssembly();
    }

    // Перемещение детали к target трансформу
    private IEnumerator MovePartToTarget(Transform part, Transform target, Quaternion originalRotation)
    {
        Vector3 startPosition = part.position;
        Quaternion startRotation = part.rotation;
        float journeyLength = Vector3.Distance(startPosition, target.position);
        float startTime = Time.time;

        while (Vector3.Distance(part.position, target.position) > 0.01f)
        {
            float distanceCovered = (Time.time - startTime) * moveSpeed;
            float fractionOfJourney = distanceCovered / journeyLength;

            part.position = Vector3.Lerp(startPosition, target.position, fractionOfJourney);

            // Плавное вращение
            part.rotation = Quaternion.RotateTowards(
                startRotation,
                target.rotation,
                rotationSpeed * distanceCovered
            );

            yield return null;
        }

        part.position = target.position;
        part.rotation = target.rotation;
        if(playSounds) audio.PlayOneShot(clickSound);
    }

    // Возвращение детали на исходную позицию
    private IEnumerator MovePartToOriginal(Transform part, Vector3 originalPosition, Quaternion originalRotation)
    {
        Vector3 startPosition = part.position;
        Quaternion startRotation = part.rotation;
        float journeyLength = Vector3.Distance(startPosition, originalPosition);
        float startTime = Time.time;

        while (Vector3.Distance(part.position, originalPosition) > 0.01f)
        {
            float distanceCovered = (Time.time - startTime) * moveSpeed;
            float fractionOfJourney = distanceCovered / journeyLength;

            part.position = Vector3.Lerp(startPosition, originalPosition, fractionOfJourney);

            // Плавное вращение
            part.rotation = Quaternion.RotateTowards(
                startRotation,
                originalRotation,
                rotationSpeed * distanceCovered
            );

            yield return null;
        }

        part.position = originalPosition;
        part.rotation = originalRotation;
    }

    // Методы для регулировки скорости из других скриптов или UI
    public void SetMoveSpeed(float speed)
    {
        moveSpeed = Mathf.Max(0.1f, speed);
    }

    public void SetRotationSpeed(float speed)
    {
        rotationSpeed = Mathf.Max(0.1f, speed);
    }

    public void SetDelayBetweenParts(float delay)
    {
        delayBetweenParts = Mathf.Max(0f, delay);
    }

    // Визуализация в редакторе (опционально)
    void OnDrawGizmosSelected()
    {
        if (parts == null || targetTransforms == null) return;

        Gizmos.color = Color.green;
        foreach (var partInfo in parts)
        {
            if (partInfo.part != null)
            {
                Gizmos.DrawWireSphere(partInfo.part.position, 0.1f);
            }
        }

        Gizmos.color = Color.blue;
        foreach (var target in targetTransforms)
        {
            if (target != null)
            {
                Gizmos.DrawWireCube(target.position, Vector3.one * 0.1f);
            }
        }
    }

    public void StopAnimation()
    {
        StopAllCoroutines();
    }
}